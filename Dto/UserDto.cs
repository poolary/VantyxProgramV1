using ECommerce.Model;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace ECommerce.Dto
{
    public class UserDto
    {
        public UserDto () { }
        public bool Status { get; set; }
        public string StatusTexto => Status ? "Online" : "Offline";
        public string Nome { get; set; }
        public string Sobrenome { get; set; }
        [EmailAddress] public string Email { get; set; }
        [JsonPropertyName("password")] public string Password { get; set; }
        public DateOnly DataDeAniversario { get; init; } = new DateOnly(2007, 08, 10);
        [JsonConverter(typeof(JsonStringEnumConverter))]public UserType TipoDoUser { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]public UserStatus StatusUser { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]public Roles roles { get; set; }
    }
}
