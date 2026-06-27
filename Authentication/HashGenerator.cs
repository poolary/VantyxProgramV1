using ECommerce.Dto;
using ECommerce.Model;
using Konscious.Security.Cryptography;
using Microsoft.AspNetCore.Identity;
using System;
using System.Security.Cryptography;
using System.Text;
using DotNetEnv;

namespace ECommerce.Authentication
{
    public class HashGenerator
    {
        public readonly UserEntity _user;
        public UserDto _dto;
        public HashGenerator(UserEntity user, UserDto dto) 
        {
            _user = user; _dto = dto;
        }
        public HashGenerator() { }
        //private byte[] K_SECRET = Encoding.UTF8.GetBytes(Environment.GetEnvironmentVariable("KNOWN_SECRET"));
        private readonly static string KNOWN_SECRET = Environment.GetEnvironmentVariable ("KNOWN_SECRET");
        private readonly static byte[] K_SECRET = Encoding.UTF8.GetBytes(KNOWN_SECRET);
            private byte[] CreateSalt()
            {
                var buffer = new byte[32];

                using (var rng = RandomNumberGenerator.Create()) // Random Number Generator RNG
                { rng.GetBytes(buffer); }
                return buffer;
            }
            public  string HashPassword(string Password, out byte[] salt, Guid uid)
            {
            
            salt = CreateSalt();
                
                using (var argon = new Argon2id(Encoding.UTF8.GetBytes(Password)))
                {
                    argon.Salt = salt;
                    argon.MemorySize = 2097152;
                    argon.Iterations = 3;
                    argon.AssociatedData = uid.ToByteArray();
                    argon.DegreeOfParallelism = 4;
                    argon.KnownSecret = K_SECRET;

                    var hash = argon.GetBytes(64);
                    return Convert.ToBase64String(hash);
                }
                ;
            }

        }
    }
