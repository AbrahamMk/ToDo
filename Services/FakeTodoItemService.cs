using todo.Models;

namespace todo.Services
{
    public class FakeTodoItemService : ITodoItemService
    {
        public Task<TodoItem[]> GetIncompleteItemAsync()
        {
            var item1 = new TodoItem
            {
                Title = "Do 20 push ups",
                DueAt = DateTimeOffset.Now.AddDays(1)
            };

            var item2 = new TodoItem
            {
                Title = "Do 20 squats",
                DueAt = DateTimeOffset.Now.AddDays(1)
            };

            return Task.FromResult(new[] { item1, item2 });
        }
    }
}
