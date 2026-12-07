# Validation rules live only in the domain

Field rules (required, maximum lengths) are written once, in the domain entities and value objects, which throw a validation exception listing every failed field; one global exception handler in the API turns it into a `400` ValidationProblemDetails. We deliberately do not put `[Required]`/`[MaxLength]` attributes on request DTOs, the usual ASP.NET MVC approach, because the domain must check anyway and two copies of each rule drift apart. Don't "fix" this by adding data annotations.

Checks the domain can't make itself, such as whether a linked Company exists, live in the Application layer and report through the same exception, together with the domain's own field errors, so every `400` has one shape.
