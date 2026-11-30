using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace CORE_Clinica.Models
{
    public class Paciente
    {
        [Key]
        [DisplayName("ID")]
        public Guid paciente_ID { get; set; }
        [DisplayName("nome")]
        public string paciente_nome { get; set; }
        [DisplayName("CPF")]
        public string paciente_CPF { get; set; }
        [DisplayName("telefone")]
        public string paciente_telefone { get; set; }
        [DisplayName("nascimento")]
        public DateTime paciente_nascimento { get; set; }

    }
}
