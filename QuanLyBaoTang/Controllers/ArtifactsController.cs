using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLyBaoTang.Data;
using QuanLyBaoTang.Models;

namespace QuanLyBaoTang.Controllers;

public class ArtifactsController(AppDbContext db) : Controller
{
    private const int PageSize = 5;

    public async Task<IActionResult> Index(string? search, string sort = "asc", int page = 1)
    {
        var q = db.Artifacts.AsNoTracking().Select(a => new CollectionArtifactViewModel
        {
            ArtifactId = a.ArtifactId,
            ArtifactName = a.Name,
            Age = a.Age,
            Value = a.Value,
            CollectionId = a.CollectionId,
            CollectionName = a.Collection != null ? a.Collection.Name : "",
            Period = a.Collection != null ? a.Collection.Period : "",
            Origin = a.Collection != null ? a.Collection.Origin : ""
        });

        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(x => x.ArtifactName.Contains(search));

        q = sort == "desc"
            ? q.OrderByDescending(x => x.ArtifactName).ThenBy(x => x.ArtifactId)
            : q.OrderBy(x => x.ArtifactName).ThenBy(x => x.ArtifactId);

        int totalPages = Math.Max(1, (int)Math.Ceiling(await q.CountAsync() / (double)PageSize));
        page = Math.Clamp(page, 1, totalPages);

        ViewBag.Search = search;
        ViewBag.Sort = sort == "desc" ? "desc" : "asc";
        ViewBag.Page = page;
        ViewBag.TotalPages = totalPages;

        return View(await q.Skip((page - 1) * PageSize).Take(PageSize).ToListAsync());
    }

    public async Task<IActionResult> Create() => await FormView(new Artifact());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Age,Value,CollectionId")] Artifact m)
    {
        if (m.CollectionId > 0 && !await db.Collections.AnyAsync(c => c.CollectionId == m.CollectionId))
            ModelState.AddModelError(nameof(Artifact.CollectionId), "Bộ sưu tập không tồn tại.");

        if (!ModelState.IsValid) return await FormView(m);
        db.Artifacts.Add(m);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var m = await db.Artifacts.FindAsync(id);
        return m == null ? NotFound() : await FormView(m);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Name,Age,Value,CollectionId")] Artifact m)
    {
        var existing = await db.Artifacts.FindAsync(id);
        if (existing == null) return NotFound();

        if (m.CollectionId > 0 && !await db.Collections.AnyAsync(c => c.CollectionId == m.CollectionId))
            ModelState.AddModelError(nameof(Artifact.CollectionId), "Bộ sưu tập không tồn tại.");

        if (!ModelState.IsValid)
        {
            m.ArtifactId = id;
            return await FormView(m);
        }

        existing.Name = m.Name;
        existing.Age = m.Age;
        existing.Value = m.Value;
        existing.CollectionId = m.CollectionId;
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var m = await db.Artifacts.FindAsync(id);
        if (m != null)
        {
            db.Artifacts.Remove(m);
            await db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> FormView(Artifact m)
    {
        ViewBag.Collections = new SelectList(
            await db.Collections.AsNoTracking().OrderBy(c => c.Name).ToListAsync(),
            nameof(Collection.CollectionId),
            nameof(Collection.Name),
            m.CollectionId);
        return View("Form", m);
    }
}
