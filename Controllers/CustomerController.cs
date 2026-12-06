
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CinemaMvc.Data;
using CinemaMvc.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CinemaMvc.Controllers;

public class CustomerController : Controller
{
    private readonly RentalDbContext _db;

    public CustomerController(RentalDbContext db)
    {
        _db = db;
    }

    // READ : afficher tous les clients
    public async Task<IActionResult> Index()
    {
        var customers = await _db.Customers
            .AsNoTracking()
            .Include(c => c.MembershipType)
            .OrderBy(c => c.Name)
            .ToListAsync();

        return View(customers);
    }

    // CREATE : enregistrer le client
    [HttpGet]
  
    public IActionResult Create()
    {
        LoadMemberships();
        return View();
    }
    [HttpPost]
[ValidateAntiForgeryToken]
public IActionResult Create(Customer c)
{
    if (!ModelState.IsValid)
    {
        ViewBag.Errors = ModelState.Values
            .SelectMany(v => v.Errors)
            .Select(e => e.ErrorMessage)
            .ToList();

        LoadMemberships();
        return View(c);
    }

    _db.Customers.Add(c);
    _db.SaveChanges();
    return RedirectToAction(nameof(Index));
}
    private void LoadMemberships()
    {
    ViewBag.Memberships = _db.MembershipTypes
    .AsNoTracking()
    .Select(m => new SelectListItem { Text = m.Name, Value = m.Id.ToString() })
    .ToList();
    }
    // EDIT : afficher le formulaire de modification
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
            return NotFound();

        var customer = await _db.Customers.FindAsync(id);

        if (customer == null)
            return NotFound();
        await LoadMembershipsAsync(customer.MembershipTypeId);
        return View(customer);
    }

    // EDIT : enregistrer les modifications
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Customer customer)
    {
        if (id != customer.Id)
            return NotFound();

        if (ModelState.IsValid)
        {
            _db.Customers.Update(customer);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        await LoadMembershipsAsync(customer.MembershipTypeId);
        return View(customer);
    }

    // DELETE : afficher la confirmation
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
            return NotFound();

        var customer = await _db.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        if (customer == null)
            return NotFound();

        return View(customer);
    }

    // DELETE : supprimer le client
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var customer = await _db.Customers.FindAsync(id);

        if (customer != null)
        {
            _db.Customers.Remove(customer);
            await _db.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task LoadMembershipsAsync(int? selectedId = null)
    {
        ViewBag.Memberships = await _db.MembershipTypes
            .AsNoTracking()
            .OrderBy(membership => membership.Name)
            .Select(membership => new SelectListItem
            {
                Text = membership.Name,
                Value = membership.Id.ToString(),
                Selected = membership.Id == selectedId
            })
            .ToListAsync();
    }
}

