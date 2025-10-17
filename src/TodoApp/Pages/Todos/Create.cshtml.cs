using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TodoApp.Data;
using TodoApp.Models;

namespace TodoApp.Pages.Todos;

public class CreateModel : PageModel
{
	private readonly AppDbContext _db;
	[BindProperty]
	public TodoItem Item { get; set; } = new();

	public CreateModel(AppDbContext db) { _db = db; }

	public void OnGet() { }

	public IActionResult OnPost()
	{
		if (!ModelState.IsValid)
		{
			return Page();
		}
		_db.TodoItems.Add(Item);
		_db.SaveChanges();
		return RedirectToPage("Index");
	}
}
