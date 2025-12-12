using Microsoft.AspNetCore.Mvc;
using Todo.Enums;
using Todo.Mappers;
using Todo.Models.ModelTodo;
using Todo.Services;
using TodoAddVm.ViewModels;

namespace Todo.Controllers
{
    public class TodoAddController : Controller
    {
       

        public IActionResult Index()
        {
            
            return View();
        }

        public IActionResult Add()
        {
            
            return View();
        }
        


        [HttpPost]
        
        public IActionResult Add(TodoAddVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }


            List<TodoItem> todos = new List<TodoItem>();
            TodoMapper mapper = new TodoMapper();
            TodoItem todoItem = mapper.GetTodoItemFromTodoAddVm(vm);
            todos.Add(todoItem);


            SessionManager sessionManager = new SessionManager();
            sessionManager.Add(HttpContext, todos);
            int count =todos.Count();





            return RedirectToAction(nameof(Index));
        }
    }
}