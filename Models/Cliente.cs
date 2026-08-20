using System.ComponentModel.DataAnnotations;

namespace BancoDigitalAPI.Models;

public class Cliente
{
    public int Id {get;set;}
    [Required(ErrorMessage = " Onome é obrigatorio")]
    [StringLength(100, MinimumLength = 3,
    ErrorMessage = " O nome deve ter entre 3 e 100 caracteres")]
    public string Nome {get; set;} = "";
    [Required(ErrorMessage = " A cidade é obrigatorio")]
    public string Cidade {get; set;} = "";
    [Required(ErrorMessage = " O email é obrigatorio")]
    [EmailAddress(ErrorMessage =" Informe um email valido")]
    public string Email {get; set;} = "";
    [Required(ErrorMessage = " O telefone é obrigatorio")]
    public string Telefone {get; set;} = "";
}