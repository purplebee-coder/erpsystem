using FluentValidation;
using ERP.Shared.DTOs;

namespace ERP.Application.Validations
{
    public class CustomerValidator : AbstractValidator<CustomerDto>
    {
        public CustomerValidator()
        {
            RuleFor(x => x.CustomerName).NotEmpty().WithMessage("Customer Name is required.");
            RuleFor(x => x.CustomerCode).NotEmpty().WithMessage("Customer Code is required.");
            RuleFor(x => x.Email).EmailAddress().When(x => !string.IsNullOrEmpty(x.Email)).WithMessage("Invalid Email Address.");
            RuleFor(x => x.Phone).NotEmpty().WithMessage("Phone is required.");
            RuleFor(x => x.CreditLimit).GreaterThanOrEqualTo(0).WithMessage("Credit Limit must be 0 or more.");
        }
    }

    public class ProductValidator : AbstractValidator<ProductDto>
    {
        public ProductValidator()
        {
            RuleFor(x => x.SKU).NotEmpty().WithMessage("SKU is required.");
            RuleFor(x => x.Name).NotEmpty().WithMessage("Product Name is required.");
            RuleFor(x => x.PurchasePrice).GreaterThan(0).WithMessage("Purchase Price must be greater than 0.");
            RuleFor(x => x.SellingPrice).GreaterThan(0).WithMessage("Selling Price must be greater than 0.");
        }
    }

    public class LoginValidator : AbstractValidator<LoginDto>
    {
        public LoginValidator()
        {
            RuleFor(x => x.Email).NotEmpty().EmailAddress().WithMessage("Valid Email is required.");
            RuleFor(x => x.Password).NotEmpty().WithMessage("Password is required.");
        }
    }
}
