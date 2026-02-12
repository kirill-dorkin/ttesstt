using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Sibers.ProjectManager.Data.Entities;
using Sibers.ProjectManager.Logic.Common;
using Sibers.ProjectManager.Logic.Documents;
using Sibers.ProjectManager.Logic.Projects;

namespace Sibers.ProjectManager.Web.Controllers;

[Authorize]
[Route("projects/{projectId:int}/documents")]
public sealed class ProjectDocumentsController : BaseController
{
    private const long MaxFileSizeBytes = 25L * 1024 * 1024;

    private readonly IWebHostEnvironment _env;
    private readonly IProjectDocumentService _documents;
    private readonly IProjectService _projects;
    private readonly UserManager<ApplicationUser> _userManager;

    public ProjectDocumentsController(
        IWebHostEnvironment env,
        IProjectDocumentService documents,
        IProjectService projects,
        UserManager<ApplicationUser> userManager)
    {
        _env = env;
        _documents = documents;
        _projects = projects;
        _userManager = userManager;
    }

    [HttpPost("upload")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Upload(int projectId, List<IFormFile> files, CancellationToken cancellationToken)
    {
        var user = await GetUserContextAsync(_userManager);
        var project = await _projects.GetForDetailsAsync(projectId, cancellationToken);
        if (project == null) return NotFound();

        if (!user.IsAdmin && project.ProjectManagerId != user.EmployeeId) return Forbid();

        if (files.Count == 0)
        {
            return BadRequest(new { error = "No files were provided." });
        }

        var projectDir = GetProjectUploadsDirectory(projectId);
        Directory.CreateDirectory(projectDir);

        var createdDocs = new List<object>();

        foreach (var file in files)
        {
            if (file.Length <= 0)
            {
                continue;
            }

            if (file.Length > MaxFileSizeBytes)
            {
                return BadRequest(new { error = $"File '{file.FileName}' exceeds the {MaxFileSizeBytes / (1024 * 1024)}MB limit." });
            }

            var originalFileName = Path.GetFileName(file.FileName);
            var extension = Path.GetExtension(originalFileName);
            var storedFileName = $"{Guid.NewGuid():N}{extension}";

            var storedPath = Path.Combine(projectDir, storedFileName);
            await using (var stream = System.IO.File.Create(storedPath))
            {
                await file.CopyToAsync(stream, cancellationToken);
            }

            var addResult = await _documents.AddAsync(new ProjectDocumentCreateModel(
                projectId,
                originalFileName,
                storedFileName,
                file.ContentType,
                file.Length
            ), cancellationToken);

            if (!addResult.IsSuccess || addResult.Value is null)
            {
                // Try to remove the file if DB write failed.
                System.IO.File.Delete(storedPath);
                return BadRequest(new { error = addResult.Error ?? "Unable to save document metadata." });
            }

            createdDocs.Add(new
            {
                id = addResult.Value.Id,
                originalFileName = addResult.Value.OriginalFileName,
                sizeBytes = addResult.Value.SizeBytes,
                uploadedAtUtc = addResult.Value.UploadedAtUtc,
            });
        }

        return Json(new { created = createdDocs });
    }

    [HttpPost("{documentId:int}/delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int projectId, int documentId, CancellationToken cancellationToken)
    {
        var user = await GetUserContextAsync(_userManager);
        var project = await _projects.GetForDetailsAsync(projectId, cancellationToken);
        if (project == null) return NotFound();

        if (!user.IsAdmin && project.ProjectManagerId != user.EmployeeId) return Forbid();

        var doc = await _documents.GetByIdAsync(documentId, cancellationToken);
        if (doc is null)
        {
            return BadRequest(new { error = "Document not found." });
        }

        if (doc.ProjectId != projectId)
        {
            return BadRequest(new { error = "Document does not belong to the given project." });
        }

        var result = await _documents.DeleteAsync(documentId, cancellationToken);
        if (!result.IsSuccess || result.Value is null)
        {
            return BadRequest(new { error = result.Error ?? "Unable to delete document." });
        }

        var storedFileName = doc.StoredFileName;
        if (storedFileName.IndexOfAny(new[] { Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar }) >= 0)
        {
            return BadRequest(new { error = "Invalid stored file name." });
        }

        var storedPath = Path.Combine(GetProjectUploadsDirectory(projectId), storedFileName);
        if (System.IO.File.Exists(storedPath))
        {
            System.IO.File.Delete(storedPath);
        }

        return Json(new { deleted = documentId });
    }

    private string GetProjectUploadsDirectory(int projectId)
    {
        return Path.Combine(_env.ContentRootPath, "App_Data", "uploads", projectId.ToString());
    }
}
