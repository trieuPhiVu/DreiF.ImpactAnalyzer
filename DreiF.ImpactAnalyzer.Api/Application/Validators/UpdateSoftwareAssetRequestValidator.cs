using DreiF.ImpactAnalyzer.Api.Application.DTOs.SoftwareAssetDtos;
using DreiF.ImpactAnalyzer.Api.Domain.Enums;
using FluentValidation;

namespace DreiF.ImpactAnalyzer.Api.Application.Validators;

public class UpdateSoftwareAssetRequestValidator : AbstractValidator<UpdateSoftwareAssetRequest>
{
    private const string RegexTechnischerPfad = @"^[a-zA-Z0-9\.\-_/:\\]+$";

    public UpdateSoftwareAssetRequestValidator()
    {
        // Định danh Bezeichnung
        RuleFor(s => s.Bezeichnung)
            .NotEmpty().WithMessage("Tên Asset không được để trống")
            .MaximumLength(255).WithMessage("Tên Asset chỉ được tối đa 255 kí tự thôi")
            .MinimumLength(3).WithMessage("Tên gì mà ngắn dữ v sao m tả được Asset");

        // Phân loại & trạng thái
        RuleFor(s => s.Typ)
            .IsInEnum().WithMessage("Loai Asset này không có trong hệ thống");

        RuleFor(s => s.Status)
            .IsInEnum().WithMessage("Trạng thái không hợp lệ");
        RuleFor(s => s.Kritikalitaet)
            .IsInEnum().WithMessage("Trạng thái Asset này không hợp lệ");

        // Thông tin kĩ thuật
        RuleFor(s => s.SystemGruppe)
            .NotEmpty().WithMessage("Tên nhóm hệ thống không được để trống")
            .MaximumLength(100).WithMessage("Tên nhóm hệ thống chỉ chứa tối đa 100 kí tự");
        RuleFor(s => s.TechnischerPfad)
            .NotEmpty().WithMessage("Đường dẫn kỉ thuật là bắt buộc")
            .MaximumLength(255).WithMessage("Đưng dẫn kí thuật tối đa 255 kí tự")
            .Matches(RegexTechnischerPfad)
            .WithMessage(
                "Technischer Pfad hổng hợp lệ. Chỉ dùng chữ, số, dấu chấm (.), gạch ngang (-), gạch dưới (_) và dấu xẹt (/).");

        // Người chịu trách nhiệm
        RuleFor(s => s.Verantwortlicher)
            .NotEmpty().WithMessage("Người chịu trách nhiệm không được phép trống")
            .MaximumLength(100).WithMessage("Tên chỉ được tối đa 100 kí tự");
        RuleFor(s => s.VerantwortlicherEmail)
            .NotEmpty().WithMessage("Email người chịu trách nhiệm không được phép rỗng")
            .MaximumLength(150).WithMessage("Email chỉ tối đa 150 kí tự")
            .EmailAddress().WithMessage("Email không hợp lệ định dạng");

        // Số người bị ảnh hưởng
        RuleFor(s => s.BetroffeneNutzerZahl)
            .GreaterThanOrEqualTo(0).WithMessage("Số người bị ảnh hưởng không được âm")
            .Must((asset, nutzerZahl) =>
            {
                if (asset.Kritikalitaet == AssetKritikalitaet.Kritisch && nutzerZahl == 0)
                {
                    return false;
                }

                return true;
            })
            .WithMessage("Asset mức độ kritisch thì không thể không có người dùng");
        RuleFor(s => s.Kundensegment)
            .NotEmpty().WithMessage("Phân nhóm khách hàng không được để trống")
            .MaximumLength(100).WithMessage("Phân nhóm khách hàng tối đa 100 kí tự");

        // Quan hệ Dependencies
        RuleFor(s => s.DependencyIds)
            .Must(ids => ids == null || ids.Count == ids.Distinct().Count())
            .WithMessage("Trong danh sách phụ thuộc có id bị trùng.")
            .Must(ids => ids == null || !ids.Contains(Guid.Empty))
            .WithMessage("Trong danh sách phụ thuộc không chứa được guid empty")
            .Must((model, ids) => ids == null || !ids.Contains(model.Id))
            .WithMessage("Một Asset không thể phụ thuộc chính nó (vòng lặp cấp độ 0)");
        
        // Khi thay đổi Status hoặc Kritikalitaet thì phải bắt buộc nhập lý do.
        RuleFor(s => s.ChangeReason)
            .NotEmpty()
            .When(s => s.Status != AssetStatus.Aktiv || s.Kritikalitaet == AssetKritikalitaet.Kritisch)
            .WithMessage("Khi thay đổi trạng thái và mức độ quan trọng phải bắt buộc nhập change reason");
    }
}