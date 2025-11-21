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

namespace CLINICA.Application.UseCases.Results.Command.CreateCommad;

public class CreateResultHandler : IRequestHandler<CreateResultCommand, BaseResponse<bool>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IResulsRespository _resultRespository;

    private readonly IFileStorage _fileStorage;
    public CreateResultHandler(IUnitOfWork unitOfWork, IMapper mapper, IResulsRespository resultRespository, IFileStorage fileStorage)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _resultRespository = resultRespository;
        _fileStorage = fileStorage;
    }

    public async Task<BaseResponse<bool>> Handle(CreateResultCommand request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<bool>();
        using var transaction = _unitOfWork.BeginTransaction();

        try
        {
            var result = _mapper.Map<Result>(request);
            var resultReg = await _resultRespository.RegisterResult(result);

            foreach (var resultFile in request.ResultDetails)
            {
                var newResultDetail = new ResultDetail
                {
                    ResultId = resultReg.ResultId,
                    ResultFile = await _fileStorage
                        .SaveFile(FileServerContainer.RESULT_FILES, resultFile.ResultFile!),
                    TakeExamDetailId = resultFile.TakeExamDetailId
                };

                await _resultRespository.RegisterResultDetail(newResultDetail);
            }

            transaction.Complete();
            response.IsSuccess = true;
            response.Message = "Se guardo con exito!";
        }
        catch (Exception ex)
        {
            response.Message = ex.Message;
        }

        return response;
    }
}
