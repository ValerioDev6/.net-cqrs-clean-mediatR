using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using CLINICA.Application.Interfaces.Interface;
using CLINICA.Application.Interfaces.Services;
using CLINICA.Application.UseCases.Common.Base;
using CLINICA.Domain.Entities;
using CLINICA.Utilities.Constants;
using MediatR;

namespace CLINICA.Application.UseCases.Results.Command.UpdateCommand;

public class UpdateResultHandler : IRequestHandler<UpdateResultCommand, BaseResponse<bool>>
{
    private readonly IResulsRespository _resulsRespository;
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IFileStorage _fileStorage;

    public UpdateResultHandler(IFileStorage fileStorage, IResulsRespository resulsRespository, IMapper mapper, IUnitOfWork unitOfWork)
    {
        _fileStorage = fileStorage;
        _resulsRespository = resulsRespository;
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }

    public async Task<BaseResponse<bool>> Handle(UpdateResultCommand request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<bool>();

        using var transaction = _unitOfWork.BeginTransaction();

        try
        {
            var result = _mapper.Map<Result>(request);
            await _resulsRespository.EditResult(result);

            foreach (var resultDetail in request.ResultDetails)
            {
                var pathImage = await _resulsRespository
                    .GetResultFile(request.ResultId, resultDetail.ResultDetailId);

                var editResultDetail = new ResultDetail
                {
                    ResultDetailId = resultDetail.ResultDetailId,
                    ResultFile = await _fileStorage
                    .EditFile(FileServerContainer.RESULT_FILES, resultDetail.ResultFile!, pathImage!.ResultFile!),
                    TakeExamDetailId = resultDetail.TakeExamDetailId,
                };

                await _resulsRespository.EditResultDetail(editResultDetail);
            }

            transaction.Complete();
            response.IsSuccess = true;
            response.Message = "Se actualizo correctamente";
        }
        catch (Exception ex)
        {
            response.Message = ex.Message;
        }


        return response;
    }
}
