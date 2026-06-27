using ECommerce.Authentication;
using ECommerce.Dto;
using ECommerce.Model;
using FluentValidation;

namespace ECommerce.Services
{
    public class UserService
    {
        private IValidator<UserDto> _validate;
        private HashGenerator _hash;
        private UserEntity _user;
        public UserService(IValidator<UserDto> validate, HashGenerator hash)
        { _validate = validate; _hash = hash; }

        public async Task<UserEntity> RegisterYourAccount(UserDto dto) 
        {
            var validacao = await _validate.ValidateAsync(dto);
            if (!validacao.IsValid)
            {
                throw new ValidationException(validacao.Errors);
            }
            Guid uid = Guid.NewGuid();
            var generatedHash = _hash.HashPassword(dto.Password, out byte[] salt, uid);
            _user = new(
                uid,
                dto.Nome,
                dto.Sobrenome,
                dto.Email,
                generatedHash,
                dto.Status,
                dto.StatusUser,
                dto.StatusTexto,
                dto.DataDeAniversario,
                dto.TipoDoUser,
                dto.roles
                        );

            return _user;
        }
    }
}
