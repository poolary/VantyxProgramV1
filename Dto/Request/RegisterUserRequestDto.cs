using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Identity;
using ECommerce.Model.Identity;
using ECommerce.Enums;

namespace ECommerce.Dto.Request
{
    public class RegisterUserRequestDto 
    {
        public string UserName { get; set; }
        public string Nome { get; set; } 
        public string Sobrenome { get; set; } 
        public Gender Genero { get; set; }
        [EmailAddress] public string Email { get; set; } 
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
        public DateOnly DataDeAniversario { get; init; }
        [JsonIgnore]public byte Idade
        {
            get
            {
                var hoje = DateOnly.FromDateTime(DateTime.Now);
                var idade = hoje.Year - DataDeAniversario.Year;
                if (DataDeAniversario > hoje.AddYears(-idade))
                {
                    idade--;
                }

                return (byte)idade;
            }
            set
            {
                Idade = value;
            }
        }
    }
}