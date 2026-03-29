namespace Backend.Models
{
    public class Personaje
    {
        public int Id { get; set; } 

        public string Nombre { get; set; } = string.Empty;
        
        public string Raza { get; set; } = string.Empty;
        
        public string Clase { get; set; } = string.Empty;
        
        public int Nivel { get; set; } = 1;
        
        public int PuntosDeGolpeMaximos { get; set; }
        
        public int ClaseArmadura { get; set; }
    }
}