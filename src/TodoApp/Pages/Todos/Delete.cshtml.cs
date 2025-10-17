using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TodoApp.Data;
using TodoApp.Models;

namespace TodoApp.Pages.Todos;

public class DeleteModel : PageModel
{
	private readonly AppDbContext _db;
	[BindProperty]
	public TodoItem Item { get; set; } = new();

	public DeleteModel(AppDbContext db) { _db = db; }

	public IActionResult OnGet(int id)
	{
		var item = _db.TodoItems.FirstOrDefault(x => x.Id == id);
		if (item == null) return RedirectToPage("Index");
		Item = item;
		return Page();
	}

	public IActionResult OnPost()
	{
		var found = _db.TodoItems.Find(Item.Id);
		if (found != null)
		{
			_db.TodoItems.Remove(found);
			_db.SaveChanges();
		}
		return RedirectToPage("Index");
	}
}
