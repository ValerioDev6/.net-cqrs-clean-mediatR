using AutoMapper;
using CLINICA.Application.Interfaces.Interface;
using CLINICA.Application.UseCases.Common.Base;
using CLINICA.Domain.Entities;
using CLINICA.Utilities.Constants;
using MediatR;

namespace CLINICA.Application.UseCases.patient.Command.UpdateCommand;

public class UpdatePatientHandler:IRequestHandler<UpdatePatientCommand, BaseResponse<bool>>
{

    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;

    public UpdatePatientHandler(IMapper mapper, IUnitOfWork unitOfWork)
    {
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }

    public async Task<BaseResponse<bool>> Handle(UpdatePatientCommand request, CancellationToken cancellationToken)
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
                patient.Phone
            };
            response.Data = await _unitOfWork.Analysis.ExecAsync(SP.uspPatientEdit, parameters);
            if (response.Data)
            {
                response.IsSuccess = true;
                response.Message = "Examen actulizado exitosamente.";
            }
        }
        catch (Exception e)
        {
            response.Message = e.Message;
        }
        return response;
    }
}