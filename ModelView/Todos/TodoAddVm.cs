using System.ComponentModel.DataAnnotations;
using Todo.Enum;

namespace Todo.ModelView.Todo
{
    public class TodoAddVm
    {
        public int Id { get; set; }
        [Required(ErrorMessage ="Le libellé est obligatoire")]
        [StringLength(100,ErrorMessage ="le libellé ne peut pas depasser 100 caractere")]
        public String libellle { get; set; }

        [StringLength(500,ErrorMessage ="la description ne peut depasser 500 caractere")]
        public String description { get; set; }

        [Required(ErrorMessage ="le state est obligatoire")]
        public StateTodo state { get; set; }

        [DataType(DataType.Date)]
        public DateTime DateLimite { get; set; }

    }
}
