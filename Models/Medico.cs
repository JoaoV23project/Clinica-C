using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace CORE_Clinica.Models
{
    public class Medico
    {
        [Key]
        [DisplayName("ID")]
        public Guid medico_ID { get; set; }
        [DisplayName("nome")]
        public string medico_nome { get; set; }
        [DisplayName("CRM")]
        public string medico_CRM { get; set; }
        [DisplayName("especialidade")]
        public string medico_especialidade { get; set; }
    }
}
