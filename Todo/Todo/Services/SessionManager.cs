using System.Text.Json;
using Todo.Models.ModelTodo;

namespace Todo.Services
{
    public class SessionManager
    {   public void Add(HttpContext Context, List<TodoItem> todos) { 
         
            string json =JsonSerializer.Serialize(todos);
            Context.Session.SetString("todos",json);
        
        
        
        
        }
    }
}
