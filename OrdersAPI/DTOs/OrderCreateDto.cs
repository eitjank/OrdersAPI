using System.ComponentModel.DataAnnotations;

namespace OrdersAPI.DTOs
{
    public class OrderCreateDto : IValidatableObject
    {
        [Required(ErrorMessage = "CustomerName is required.")]
        [StringLength(200, ErrorMessage = "CustomerName is too long.")]
        public string CustomerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Items are required.")]
        [MinLength(1, ErrorMessage = "Order must contain at least one item.")]
        public List<OrderItemDto> Items { get; set; } = new();

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (Items == null || Items.Count == 0)
            {
                yield return new ValidationResult("Order must contain at least one item.", new[] { nameof(Items) });
                yield break;
            }

            for (int i = 0; i < Items.Count; i++)
            {
                var item = Items[i];
                if (item == null)
                {
                    yield return new ValidationResult($"Item at index {i} is null.", new[] { $"{nameof(Items)}[{i}]" });
                    continue;
                }

                if (item.ProductId <= 0)
                    yield return new ValidationResult($"Items[{i}].ProductId must be a positive integer.", new[] { $"{nameof(Items)}[{i}].ProductId" });

                if (item.Quantity <= 0)
                    yield return new ValidationResult($"Items[{i}].Quantity must be at least 1.", new[] { $"{nameof(Items)}[{i}].Quantity" });
            }
        }
    }
}
