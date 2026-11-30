using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace CORE_Clinica.Models
{
    public class Consulta
    {
        [Key]
        [DisplayName("ID")]
        public Guid consulta_ID { get; set; }
        [DisplayName("ID Paciente")]
        public string consulta_paciente_ID { get; set; }
        [DisplayName("ID Medico")]
        public string consulta__medico_ID { get; set; }
        [DisplayName("data e hora")]
        public DateTime consulta_data_hora { get; set; }
        public enum consulta_status { Agendada, realizada, cancelada }
    }
}
