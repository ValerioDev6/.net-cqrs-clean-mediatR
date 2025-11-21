using CLINICA.Application.UseCases.Common.Base;
using MediatR;

namespace CLINICA.Application.UseCases.patient.Command.UpdateCommand;

public class UpdatePatientCommand: IRequest<BaseResponse<bool>>
{
    public int PatientId { get; set; }
    public string Names { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string MotherMaidenName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public int DocumentTypeId  { get; set; }
    public string DocumentNumber { get; set; } = string.Empty;
    public int TypeAgeId { get; set; }
    public int Age { get; set; }
    public int GenderId { get; set; }
    
}