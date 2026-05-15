using DreiF.ImpactAnalyzer.Api.Application.DTOs.DependencyDtos;
using FluentValidation;

namespace DreiF.ImpactAnalyzer.Api.Application.Validators;

public class CreateDependencyRequestValidator : AbstractValidator<CreateDependencyRequest>
{
    public CreateDependencyRequestValidator()
    {
        RuleFor(x => x.QuellAssetId)
            .NotEmpty().WithMessage("QuellAssetId không được để trống.");

        RuleFor(x => x.ZielAssetId)
            .NotEmpty().WithMessage("ZielAssetId không được để trống.");

        // Chặn luồng A -> A ngay từ vòng gửi xe (trước cả khi query DB)
        RuleFor(x => x.QuellAssetId)
            .NotEqual(x => x.ZielAssetId)
            .WithMessage("Một Asset không thể tự tạo liên kết với chính nó.");

        RuleFor(x => x.Nutzungskontext)
            .NotEmpty().WithMessage("Phải ghi rõ bối cảnh kết nối (VD: REST, DB, Event).")
            .MaximumLength(100).WithMessage("Mô tả ngắn gọn thôi, dưới 100 ký tự.");
    }
}