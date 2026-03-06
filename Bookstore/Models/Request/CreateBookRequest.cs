using Bookstore.Models.Entities;
using System.ComponentModel.DataAnnotations;
using static Bookstore.Models.Entities.Genre;

namespace Bookstore.Models.Request;

public class CreateBookRequest
{

    [Required(ErrorMessage = "O título é obrigatório")]
    [StringLength(120, MinimumLength = 2, ErrorMessage = "O título deve ter entre 2 e 120 caracteres")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "O autor é obrigatório")]
    [StringLength(120,MinimumLength = 2, ErrorMessage = "O nome do autor deve ter no máximo 60 caracteres")]
    public string Author { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "O gênero é obrigatório")]
    public Genre? Genre {  get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "O preço deve ser maior que zero")]
    public decimal Price {  get; set; }

    [Range(1, double.MaxValue, ErrorMessage = "O estoque deve ser maior que zero")]
    public int Stock {  get; set; }



}
