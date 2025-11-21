namespace CLINICA.Application.Dtos.Exams.Request;

public class UpdateExamRequest
{
    public int AnalysisId { get; set; }
    public string Name { get; set; } = string.Empty;
}