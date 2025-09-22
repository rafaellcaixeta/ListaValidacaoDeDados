using System.ComponentModel.DataAnnotations;

public class Produto
{
    [Required(ErrorMessage = "Descrição é obrigatória")]
    [MinLength(3, ErrorMessage = "Descrição deve ter no mínimo 3 caracteres")]
    public string Descricao { get; set; }

    [Required(ErrorMessage = "Preço é obrigatório")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Preço deve ser maior que 0")]
    public double Preco { get; set; }

    [Required(ErrorMessage = "Estoque é obrigatório")]
    [Range(0, int.MaxValue, ErrorMessage = "Estoque não pode ser negativo")]
    public int Estoque { get; set; }

    [Required(ErrorMessage = "Código do produto é obrigatório")]
    [RegularExpression(@"^[A-Z]{3}-\d{4}$", ErrorMessage = "Código deve seguir o formato 'AAA-1234'")]
    public string CodigoProduto { get; set; }
}
