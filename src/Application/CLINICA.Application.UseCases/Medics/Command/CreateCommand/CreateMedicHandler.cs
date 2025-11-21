using AutoMapper;
using CLINICA.Application.Interfaces.Interface;
using CLINICA.Application.UseCases.Common.Base;
using CLINICA.Domain.Entities;
using CLINICA.Utilities.Constants;
using MediatR;

namespace CLINICA.Application.UseCases.Medics.Command.CreateCommand;

public class CreateMedicHandler : IRequestHandler<CreateMedicCommand, BaseResponse<bool>>
{
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;

    public CreateMedicHandler(IMapper mapper, IUnitOfWork unitOfWork)
    {
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }

    public async Task<BaseResponse<bool>> Handle(CreateMedicCommand request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<bool>();
        try
        {
            var medic = _mapper.Map<Medic>(request);
            var parameters = new
            {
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
            response.Data = await _unitOfWork.Analysis.ExecAsync(SP.uspMedicResiter, parameters);

            if (response.Data)
            {
                response.IsSuccess = true;
                response.Message = "Se registro correctamente";
            }

        }
        catch (Exception ex)
        {
            response.Message = ex.Message;
        }
        return response;
    }
}
