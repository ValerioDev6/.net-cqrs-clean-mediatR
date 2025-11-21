using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using CLINICA.Application.Interfaces.Interface;
using CLINICA.Application.UseCases.Common.Base;
using CLINICA.Domain.Entities;
using CLINICA.Utilities.Constants;
using MediatR;

namespace CLINICA.Application.UseCases.Medics.Command.UpdateCommand;

public class UpdateMedicHandler : IRequestHandler<UpdateMedicCommand, BaseResponse<bool>>
{
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateMedicHandler(IMapper mapper, IUnitOfWork unitOfWork)
    {
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }

    public async Task<BaseResponse<bool>> Handle(UpdateMedicCommand request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<bool>();
        try
        {
            var medic = _mapper.Map<Medic>(request);
            var parameters = new
            {
                medic.MedicId,
                medic.Names,
                medic.LastName,
                medic.MotherMaidenName,
                medic.Address,
                medic.Phone,
                medic.BirthDate,
                medic.DocumentTypeId,
                medic.DocumentNumber,
                medic.SpecialtyId
            };
            response.Data = await _unitOfWork.Analysis.ExecAsync(SP.uspMedicEdit, parameters);
            if (response.Data)
            {
                response.IsSuccess = true;
                response.Message = "Se actualizo correctamente!";
            }
        }
        catch (Exception ex)
        {
            response.Message = ex.Message;
        }
        return response;
    }
}
