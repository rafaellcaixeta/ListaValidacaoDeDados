using System.ComponentModel.DataAnnotations;

public class Aluno
{
    [Required(ErrorMessage = "Nome é obrigatório")]
    [MinLength(3, ErrorMessage = "Nome deve ter no mínimo 3 caracteres")]
    public string Nome { get; set; }

    [Required(ErrorMessage = "RA é obrigatório")]
    [RegularExpression(@"^RA\d{6}$", ErrorMessage = "RA deve começar com 'RA' seguido de 6 números")]
    public string Ra { get; set; }

    [Required(ErrorMessage = "Email é obrigatório")]
    [EmailAddress(ErrorMessage = "Email inválido")]
    public string Email { get; set; }

    [Required(ErrorMessage = "CPF é obrigatório")]
    [RegularExpression(@"^\d{11}$", ErrorMessage = "CPF deve ter 11 números")]
    public string Cpf { get; set; }

    [Required(ErrorMessage = "Campo Ativo é obrigatório")]
    public bool Ativo { get; set; }
}
