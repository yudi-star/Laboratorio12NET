namespace Laboratorio12NET.Models.Request
{
    public class MatriculaRequest
    {
        public int IdEstudiante { get; set; }
        public int IdCurso { get; set; }
        public string Estado { get; set; }
        public decimal MontoTotal { get; set; }
    }
}
