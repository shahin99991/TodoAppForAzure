using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TodoApp.Data;
using TodoApp.Models;

namespace TodoApp.Pages.Todos;

public class DetailsModel : PageModel
{
	private readonly AppDbContext _db;
	public TodoItem Item { get; private set; } = new();

	public DetailsModel(AppDbContext db) { _db = db; }

	public IActionResult OnGet(int id)
	{
		var item = _db.TodoItems.FirstOrDefault(x => x.Id == id);
		if (item == null) return RedirectToPage("Index");
		Item = item;
		return Page();
	}
}
