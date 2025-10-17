using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TodoApp.Data;
using TodoApp.Models;

namespace TodoApp.Pages.Todos;

public class EditModel : PageModel
{
	private readonly AppDbContext _db;
	[BindProperty]
	public TodoItem Item { get; set; } = new();

	public EditModel(AppDbContext db) { _db = db; }

	public IActionResult OnGet(int id)
	{
		var item = _db.TodoItems.FirstOrDefault(x => x.Id == id);
		if (item == null) return RedirectToPage("Index");
		Item = item;
		return Page();
	}

	public IActionResult OnPost()
	{
		if (!ModelState.IsValid) return Page();
		_db.Attach(Item).State = EntityState.Modified;
		_db.SaveChanges();
		return RedirectToPage("Index");
	}
}
