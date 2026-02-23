using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GrcComplianceWeb.Data;
using GrcComplianceWeb.Models;

namespace GrcComplianceWeb.Controllers;

[Authorize]
public class RiskController : Controller
{
    private readonly AppDbContext _context;

    public RiskController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        return View(_context.Risks.ToList());
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Create() => View();

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public IActionResult Create(Risk risk)
    {
        _context.Risks.Add(risk);
        _context.SaveChanges();
        return RedirectToAction("Index");
    }
}