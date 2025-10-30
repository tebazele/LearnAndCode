using FluentValidation;
using TaskFlowAPI.DTOs.Requests;

namespace TaskFlowAPI.Validators;

/// <summary>
/// Week 8 scaffolding: Students implement update-specific validation rules here.
/// </summary>
public class UpdateTaskValidator : AbstractValidator<UpdateTaskRequest>
{
    public UpdateTaskValidator()
    {
        // TODO Week 8: Require at least one property to change, validate transitions, etc.
    }
}
