using AutoMapper;
using CLINICA.Application.Interfaces.Interface;
using CLINICA.Application.UseCases.Common.Base; 
using BC = BCrypt.Net.BCrypt; 
using MediatR;
using CLINICA.Domain.Entities;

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

    public async Task<BaseResponse<bool>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<bool>();

        try
        {

            var user = _mapper.Map<User>(request);
            user.Password = BC.HashPassword(user.Password);
            var parameters = new
            {
                
            };

            // response.Data = await _unitOfWork.User.ExecASync(SByte.USerasd, parameters);
            
        }
        catch (Exception ex)
        {
            response.Message = ex.Message;
        }
        return response;
    }
}
