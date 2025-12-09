using System.ComponentModel.DataAnnotations;

namespace ProjetoPersonagens.Models
{
    public class Personagem
    {   
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome do personagem é um campo obrigatório")]
        [MaxLength(50, ErrorMessage = "O nome precisa ter no máximo 50 caracteres")]
        public string Nome { get; set; }

       [Required(ErrorMessage = "O tipo do personagem é um campo obrigatório")]
       [MaxLength(50, ErrorMessage = "O tipo precisa ter no máximo 50 caracteres")]
        public string Tipo { get; set; }
    }
}