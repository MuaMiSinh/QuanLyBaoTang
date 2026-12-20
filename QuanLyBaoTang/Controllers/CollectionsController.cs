using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyBaoTang.Data;
using QuanLyBaoTang.Models;

namespace QuanLyBaoTang.Controllers;

public class CollectionsController(AppDbContext db) : Controller
{
    private const int PageSize = 5;

    public async Task<IActionResult> Index(string? search, string sort = "asc", int page = 1)
    {
        var q = db.Collections.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(c => c.Name.Contains(search));

        q = sort == "desc"
            ? q.OrderByDescending(c => c.Name).ThenBy(c => c.CollectionId)
            : q.OrderBy(c => c.Name).ThenBy(c => c.CollectionId);

        int totalPages = Math.Max(1, (int)Math.Ceiling(await q.CountAsync() / (double)PageSize));
        page = Math.Clamp(page, 1, totalPages);

        ViewBag.Search = search;
        ViewBag.Sort = sort == "desc" ? "desc" : "asc";
        ViewBag.Page = page;
        ViewBag.TotalPages = totalPages;

        return View(await q.Skip((page - 1) * PageSize).Take(PageSize).ToListAsync());
    }

    public IActionResult Create() => View("Form", new Collection());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Period,Origin")] Collection m)
    {
        if (!ModelState.IsValid) return View("Form", m);
        db.Collections.Add(m);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var m = await db.Collections.FindAsync(id);
        return m == null ? NotFound() : View("Form", m);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Name,Period,Origin")] Collection m)
    {
        var existing = await db.Collections.FindAsync(id);
        if (existing == null) return NotFound();

        if (!ModelState.IsValid)
        {
            m.CollectionId = id;
            return View("Form", m);
        }

        existing.Name = m.Name;
        existing.Period = m.Period;
        existing.Origin = m.Origin;
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var m = await db.Collections.FindAsync(id);
        if (m != null)
        {
            db.Collections.Remove(m);
            await db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
