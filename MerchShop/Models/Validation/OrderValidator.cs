using FluentValidation;
using MerchShop.Models;
using MerchShop.Models.DTO;

namespace MerchShop.Models.Validation;

public class OrderValidator : AbstractValidator<AddOrderItemDTO>
{
    public OrderValidator(MerchApiDb dbContext)
    {
        RuleFor(x => x.ProductId)
            .GreaterThan(0).WithMessage("ProductId must be greater than 0.")
            .CustomAsync(async (productId, context, cancellationToken) =>
            {
                var product = await dbContext.Products.FindAsync(new object[] { productId }, cancellationToken);
                if (product == null || !product.IsAvailable)
                {
                    context.AddFailure("ProductId", $"Product with Id {productId} does not exist or is not available.");
                }
            });

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("Quantity must be greater than 0.");
    }
}