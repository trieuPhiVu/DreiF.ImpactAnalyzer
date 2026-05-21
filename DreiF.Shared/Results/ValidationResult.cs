using DreiF.ImpactAnalyzer.Api.Application.Interfaces;
using DreiF.ImpactAnalyzer.Api.Domain.Common.Errors;
using DreiF.Shared.Results;

namespace DreiF.ImpactAnalyzer.Api.Domain.Common.Results;

public sealed class ValidationResult : Result, IValidationResult
{
    private ValidationResult(Error[] error) : base(false, IValidationResult.ValidationError)
    {
        this.Errors = error;
    }

    public Error[] Errors { get; }
    
    // -- Factory method -- //
    public static ValidationResult WithErrors(Error[] errors) => new(errors);
}

public sealed class ValidationResult<T> : Result<T>, IValidationResult
{
    public ValidationResult(Error[] error) : base(default, false, IValidationResult.ValidationError)
    {
        this.Errors = error;
    }

    public Error[] Errors { get; }
    public static ValidationResult<T> WithErrors(Error[] errors) => new(errors);
}