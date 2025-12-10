using Todo.Models;
using Todo.ModelView.Todo;

namespace Todo.Mapper
{
    public class TodoMapper
    {
       public static todo GetTodoFromTodoAddVM(TodoAddVm vm)
        {
            todo todo = new todo();
            todo.description=vm.description;
            todo.state=vm.state;
            todo.dateLimite = vm.DateLimite;
            todo.libellle=vm.libellle;
            return todo;
        }

        public static TodoAddVm GetTodoAddvmFromTodo(todo t)
        {
            TodoAddVm todoAddVM = new TodoAddVm();
            todoAddVM.description = t.description;
            todoAddVM.state = t.state;
            todoAddVM.DateLimite = t.dateLimite;
            todoAddVM.libellle = t.libellle;
            return todoAddVM;

        }

    }
}
