using FluentValidation;
using TaskFlowAPI.DTOs.Requests;

namespace TaskFlowAPI.Validators;

/// <summary>
/// Week 8 scaffolding: implement validation rules with FluentValidation.
/// </summary>
public class CreateTaskValidator : AbstractValidator<CreateTaskRequest>
{
    public CreateTaskValidator()
    {
        // TODO Week 8: Add real rules (Title required, Priority range, DueDate validations, etc.).
        // Leave empty for now so Week 2-7 assignments can run without validation blocking progress.
    }
}
