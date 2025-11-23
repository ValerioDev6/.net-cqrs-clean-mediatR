using CLINICA.Application.Interfaces.Authentication;
using CLINICA.Application.Interfaces.Interface;
using CLINICA.Application.UseCases.Common.Base;
using CLINICA.Utilities.Constants;
using MediatR;
using BC = BCrypt.Net.BCrypt;

namespace CLINICA.Application.UseCases.Users.Queries.LoginQuery;

public class LoginUserHandler : IRequestHandler<LoginUserQuery, BaseResponse<string>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public LoginUserHandler(IUnitOfWork unitOfWork, IJwtTokenGenerator jwtTokenGenerator)
    {
        _jwtTokenGenerator = jwtTokenGenerator;
        _unitOfWork = unitOfWork;
    }

    public async Task<BaseResponse<string>> Handle(
        LoginUserQuery request,
        CancellationToken cancellationToken
    )
    {
        var response = new BaseResponse<string>();
        try
        {
            var user = await _unitOfWork.User.GetUserByEmailAsync(SP.uspUserByEmail, request.Email);
            if (user is null)
            {
                response.IsSuccess = false;
                response.Message = "Usuario no encontrado";
                return response;
            }

            if (!BC.Verify(request.Password, user.Password))
            {
                response.IsSuccess = false;
                response.Message = "Contraseña incorrecta";
                return response;
            }

            response.IsSuccess = true;
            response.Message = "Inicio de sesión exitoso";
            response.Data = _jwtTokenGenerator.GenerateToken(user);
        }
        catch (Exception ex)
        {
            response.Message = ex.Message;
        }
        return response;
    }
}
