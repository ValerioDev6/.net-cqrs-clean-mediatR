namespace CLINICA.Application.UseCases.Common.Base;

public class BaseError
{
    public string PropertyName { get; set; } = string.Empty;
    public string ErrorMessage { get; set; } = string.Empty;
}