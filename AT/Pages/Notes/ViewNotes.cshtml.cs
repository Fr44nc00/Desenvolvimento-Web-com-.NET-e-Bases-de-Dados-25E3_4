using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AT.Pages.Notes
{
    public class ViewNotesModel : PageModel
    {
        private readonly IWebHostEnvironment _env;
        private readonly string _filesDir;

        public ViewNotesModel(IWebHostEnvironment env)
        {
            _env = env;
            _filesDir = Path.Combine(_env.WebRootPath, "files");
            Directory.CreateDirectory(_filesDir);
        }

        [BindProperty]
        public string NewNoteTitle { get; set; } = "";

        [BindProperty]
        public string NewNoteContent { get; set; } = "";

        public List<string> AvailableFiles { get; set; } = new();

        public string? SelectedFileName { get; set; }
        public string? SelectedFileContent { get; set; }

        private const int MaxTitleLength = 100;
        private const int MaxContentLength = 20000;

        public void OnGet(string? view)
        {
            LoadAvailableFiles();
            if (!string.IsNullOrWhiteSpace(view))
            {
                TryLoadFile(view);
            }
        }

        public IActionResult OnPostCreate()
        {
            LoadAvailableFiles();

            if (string.IsNullOrWhiteSpace(NewNoteTitle))
            {
                ModelState.AddModelError(nameof(NewNoteTitle), "Título é obrigatório.");
                return Page();
            }
            if (NewNoteTitle.Length > MaxTitleLength)
            {
                ModelState.AddModelError(nameof(NewNoteTitle), $"Título deve ter no máximo {MaxTitleLength} caracteres.");
                return Page();
            }
            if (string.IsNullOrWhiteSpace(NewNoteContent))
            {
                ModelState.AddModelError(nameof(NewNoteContent), "Conteúdo é obrigatório.");
                return Page();
            }
            if (NewNoteContent.Length > MaxContentLength)
            {
                ModelState.AddModelError(nameof(NewNoteContent), "Conteúdo muito grande.");
                return Page();
            }

            var safeTitle = MakeSafeFileName(NewNoteTitle);
            var fileName = $"{safeTitle}_{DateTime.UtcNow:yyyyMMddHHmmss}.txt";
            var filePath = Path.Combine(_filesDir, fileName);

            System.IO.File.WriteAllText(filePath, NewNoteContent, Encoding.UTF8);

            LoadAvailableFiles();
            SelectedFileName = fileName;
            SelectedFileContent = NewNoteContent;

            return RedirectToPage(new { view = fileName });
        }

        public IActionResult OnPostDelete(string filename)
        {
            var safe = Path.GetFileName(filename ?? "");
            if (string.IsNullOrWhiteSpace(safe))
            {
                return BadRequest();
            }
            var filePath = Path.Combine(_filesDir, safe);
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }
            return RedirectToPage();
        }

        private void LoadAvailableFiles()
        {
            try
            {
                AvailableFiles = Directory.EnumerateFiles(_filesDir, "*.txt", SearchOption.TopDirectoryOnly)
                    .Select(Path.GetFileName)
                    .Where(name => !string.IsNullOrEmpty(name))
                    .Select(name => name!)
                    .OrderByDescending(n => n)
                    .ToList();
            }
            catch
            {
                AvailableFiles = new List<string>();
            }
        }

        private void TryLoadFile(string fileParameter)
        {
            var safe = Path.GetFileName(fileParameter ?? "");
            if (string.IsNullOrWhiteSpace(safe)) return;

            var filePath = Path.Combine(_filesDir, safe);
            if (!System.IO.File.Exists(filePath)) return;

            var info = new FileInfo(filePath);
            if (info.Length > MaxContentLength * 5)
            {
                SelectedFileContent = "Arquivo muito grande para exibição.";
                SelectedFileName = safe;
                return;
            }

            try
            {
                SelectedFileContent = System.IO.File.ReadAllText(filePath, Encoding.UTF8);
                SelectedFileName = safe;
            }
            catch
            {
                SelectedFileContent = "Erro ao ler o arquivo.";
                SelectedFileName = safe;
            }
        }

        private string MakeSafeFileName(string title)
        {
            var invalids = Path.GetInvalidFileNameChars();
            var clean = new string(title.Where(c => !invalids.Contains(c)).ToArray()).Trim();
            if (string.IsNullOrWhiteSpace(clean))
            {
                clean = "nota";
            }
            clean = clean.Replace(' ', '_');
            if (clean.Length > 50) clean = clean.Substring(0, 50);
            return clean;
        }
    }
}