using AutoMapper;
using CLINICA.Application.Interfaces.Interface;
using CLINICA.Application.UseCases.Common.Base;
using CLINICA.Domain.Entities;
using CLINICA.Utilities.Constants;
using MediatR;
using BC = BCrypt.Net.BCrypt;

namespace CLINICA.Application.UseCases.Users.Command.CreateCommand;

public class CreateUserHandler : IRequestHandler<CreateUserCommand, BaseResponse<bool>>
{
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;

    public CreateUserHandler(IMapper mapper, IUnitOfWork unitOfWork)
    {
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }

    public async Task<BaseResponse<bool>> Handle(
        CreateUserCommand request,
        CancellationToken cancellationToken
    )
    {
        var response = new BaseResponse<bool>();
        try
        {
            var user = _mapper.Map<User>(request);
            user.Password = BC.HashPassword(user.Password);
            var parameters = new
            {
                user.FirstName,
                user.LastName,
                user.Password,
                user.Email,
                user.RoleId,
            };

            response.Data = await _unitOfWork.User.ExecAsync(SP.uspUserRegister, parameters);
            if (response.Data)
            {
                response.IsSuccess = true;
                response.Message = "Se registro con exito";
            }
        }
        catch (Exception ex)
        {
            response.Message = ex.Message;
        }
        return response;
    }
}
