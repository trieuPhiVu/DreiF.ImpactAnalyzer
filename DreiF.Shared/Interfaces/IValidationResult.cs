using DreiF.ImpactAnalyzer.Api.Domain.Common.Errors;

namespace DreiF.ImpactAnalyzer.Api.Application.Interfaces;

public interface IValidationResult
{
    public static readonly Error ValidationError = Error.ValidationFailed;
    
    Error[] Errors { get; }
}