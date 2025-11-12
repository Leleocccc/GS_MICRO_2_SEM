using System;

namespace GS_Micro.Models
{
    public class Prompt
    {
        public int Id { get; set; }
        public string Texto { get; set; }
        public string Versao { get; set; }
        public DateTime DataCriacao { get; set; }
    }
}
