using AutoMapper;
using CLINICA.Application.Interfaces.Interface;
using CLINICA.Application.UseCases.Common.Base;
using CLINICA.Domain.Entities;
using CLINICA.Utilities.Constants;
using MediatR;

namespace CLINICA.Application.UseCases.patient.Command.CreateCommand;

public class CreatePatinetHandler : IRequestHandler<CreatePatientCommand, BaseResponse<bool>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreatePatinetHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<BaseResponse<bool>> Handle(
        CreatePatientCommand request,
        CancellationToken cancellationToken
    )
    {
        var response = new BaseResponse<bool>();
        try
        {
            var patient = _mapper.Map<Patient>(request);
            var parameters = new
            {
                patient.Names,
                patient.LastName,
                patient.MotherMaidenName,
                patient.DocumentTypeId,
                patient.DocumentNumber,
                patient.TypeAgeId,
                patient.Age,
                patient.GenderId,
                patient.Phone,
            };
            response.Data = await _unitOfWork.Patient.ExecAsync(SP.uspPatientRegister, parameters);
            if (response.Data)
            {
                response.IsSuccess = true;
                response.Message = "Se registro correctamente";
            }
        }
        catch (Exception e)
        {
            response.Message = e.Message;
        }
        return response;
    }
}
