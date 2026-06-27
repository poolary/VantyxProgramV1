using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json.Serialization;

namespace ECommerce.Model
{
    public class UserEntity : IdentityUser
    {
        [Key] public Guid Uid { get; set; } // User Identify
        public bool Status { get; set; } // On-Line, Off-Line
        public string StatusOnOrOff { get; set; }
        public UserStatus StatusUser { get; set; } 
        public string Nome { get; set; }
        public string Sobrenome { get; set; }
        public string Email { get; private set; }
        public string PasswordHash { get; private set; }
        public DateOnly DataDeAniversario { get; init; } // Para definir idade
        public DateTimeOffset PrimeiraAssinaturaEm { get; init; } // Caso pare de assinar
        public DateTimeOffset ReasssinaturaEm { get; private set; } // Volte reativar
        public UserType TipoDoUsuario { get; set; }
        public Roles Role { get; set; }

        public UserEntity() { }

        public UserEntity(
            Guid uid,
            string nome,
            string sobrenome,
            string email,
            string passwordHash,
            bool status,
            UserStatus userStatus,
            string statusOnOrOFf,
            DateOnly dataNascimento,
            UserType tipoDeUsuário,
            Roles role)
        {
           uid = Uid = Guid.NewGuid();
            Status = status; StatusOnOrOff = statusOnOrOFf;
            Nome = nome = UserName; Sobrenome = sobrenome = ;
            Email = email.ToLower().Trim(); PasswordHash = passwordHash;
            TipoDoUsuario = tipoDeUsuário; Role = role; StatusUser = userStatus;
            DataDeAniversario = dataNascimento; PrimeiraAssinaturaEm = DateTime.Now;
        }
    }
    public enum UserType
    {
        Customer,
        Developer,
        Management
    }
    public enum Roles
    {
        Cliente, // cliente comum
        Junior,
        Pleno,
        Senior,
        Lead, // Lider dos devs
        Manager,
        Diretor,
        CLevel // cto, ceo, cfo..
    }
    public enum UserStatus 
    {
        Active, // recorrentemente presente
        Ausente, // Muito tempo fora 
        Suspended, // Temporário
        Banned // Permanente
    }
} 
