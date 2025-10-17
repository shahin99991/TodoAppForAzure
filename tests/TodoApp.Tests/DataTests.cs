using Microsoft.EntityFrameworkCore;
using TodoApp.Data;
using TodoApp.Models;

public class DataTests
{
	[Fact]
	public void Can_Add_And_Read_TodoItem()
	{
		var options = new DbContextOptionsBuilder<AppDbContext>()
			.UseSqlite("Data Source=:memory:")
			.Options;

		using var db = new AppDbContext(options);
		// open SQLite in-memory and ensure schema
		db.Database.OpenConnection();
		db.Database.EnsureCreated();

		db.TodoItems.Add(new TodoItem { Title = "Test" });
		db.SaveChanges();

		var saved = db.TodoItems.Single(x => x.Title == "Test");
		Assert.False(saved.IsDone);
	}
}
