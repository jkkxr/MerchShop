using FluentValidation;
using MerchShop.Models.DTO;

namespace MerchShop.Models.Validation;

public class SubOrderItemValidator : AbstractValidator<SubOrderItemDTO>
{
    public SubOrderItemValidator(MerchApiDb dbContext)
    {
        RuleFor(x => x.ProductId)
            .GreaterThan(0).WithMessage("ProductId must be greater than 0.")
            .CustomAsync(async (productId, context, cancellationToken) =>
            {
                var product = await dbContext.Products.FindAsync(new object[] { productId }, cancellationToken);
                if (product == null || !product.IsAvailable)
                {
                    context.AddFailure("ProductId", "Product does not exist or is not available.");
                }
            });

        RuleFor(x => x.Quantity)
            .LessThan(0).WithMessage("Quantity must be less than 0.");
    }
}
