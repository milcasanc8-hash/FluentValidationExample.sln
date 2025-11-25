using FluentValidation;

namespace FluentValidationExample
{
    internal class CustomerValidator : AbstractValidator<Customer>
    {
        public CustomerValidator()
        {
            RuleFor(x => x.CustomerId).NotEmpty();
            RuleFor(x => x.FirstName).NotEmpty().WithMessage("El  cammpo Nombre no puede estar vacio");
            RuleFor(x => x.LastName).NotEmpty().WithMessage("el  campo apellido no puede estar vacio");
            RuleFor(x => x.address).NotEmpty().Length(20, 255).WithMessage("comprobar la  direccion");
            RuleFor(x => x.Email).NotEmpty().WithMessage(" el campo de correo electronico  es obligatorio.").EmailAddress().WithMessage(" El correo  no es valido.Debe  contener un `@`.");


        }

    }
}
