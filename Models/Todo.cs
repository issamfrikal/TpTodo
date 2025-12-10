using Todo.Enum;
using Todo.ModelView.Todo;

namespace Todo.Models
{
    public class todo

    {
        private static int counter = 0;
        public int Id { get; set; }
        public String libellle { get; set; }
        public String description { get; set; }
        public StateTodo state { get; set; }

        public DateTime dateLimite { get; set; }

       

   


    }

}
