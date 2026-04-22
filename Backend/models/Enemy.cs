namespace Backend.Models
{
    public class Enemy
    {
        public int Id {get; set;}
        public string Nombre { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public int PuntosDeGolpe { get; set; }
        public int ClaseArmadura { get; set; }
        public float ValorDesafio { get; set; }
    }
}

