using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using System.Text.Json;
using Todo.Mapper;
using Todo.Models;
using Todo.ModelView.Todo;
using Todo.Service;
using JsonSerializer = System.Text.Json.JsonSerializer;


namespace Todo.Controllers
{
    public class TodoController : Controller
    {
        private const string key = "todo";
        ISessionManager session;
        public TodoController(ISessionManager session)
        {
            this.session = session;
        }

        public IActionResult Index()
        {
            var model = session.DeserialiserSesssion(key, HttpContext);
            return View(model);
        }
        public IActionResult add()
        {
            return View();
        }

        [HttpPost]
        public IActionResult add(TodoAddVm vm)
        {
            if (!ModelState.IsValid) 
            {
               return View();
            }
            List<todo> list;
            if (HttpContext.Session.GetString(key) == null)
            {
                list = new List<todo>();
            }
            else
            {
                list = JsonSerializer.Deserialize<List<todo>>(HttpContext.Session.GetString(key));
            }
            
     
            var to = TodoMapper.GetTodoFromTodoAddVM(vm);
            int newId = list.Count > 0 ? list.Max(t => t.Id) + 1 : 1;
            to.Id = newId;

            list.Add(to);
            session.addSession(key, list, HttpContext);

            return RedirectToAction(nameof(Index));
            

        }
        public IActionResult update(int id)
        {
            var list = session.DeserialiserSesssion(key, HttpContext);
            var item = list.FirstOrDefault(t => t.Id == id);

            if (item == null)
            {
                return NotFound();
            }
            var to = TodoMapper.GetTodoAddvmFromTodo(item);
            to.Id = id;
            return View(to);
        }
        [HttpPost]
        public IActionResult update(int id ,TodoAddVm vm)
        {
            if (!ModelState.IsValid) {
                vm.Id = id;
            return View(vm);
            }
            var list = session.DeserialiserSesssion(key, HttpContext);
            var item = list.FindIndex(t => t.Id == id);

            if (item == -1)
            {
                return NotFound();
            }
            var to = TodoMapper.GetTodoFromTodoAddVM(vm);
            to.Id = id; // Conserver l'ID original

            list[item] = to;
            
            session.addSession(key, list, HttpContext);
            return RedirectToAction("Index");
            
        }
        public IActionResult Delete(int id)
        {
            var list = session.DeserialiserSesssion(key, HttpContext);
            var item = list.FirstOrDefault(t => t.Id == id);
            if (item!=null)
            {
                list.Remove(item); 
                session.addSession(key, list, HttpContext);
            }
           
            return RedirectToAction(nameof(Index));
        }
    }
}
