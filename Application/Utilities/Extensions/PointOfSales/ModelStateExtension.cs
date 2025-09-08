using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Application.Utilities.Extensions.PointOfSales
{
    public static class ModelStateExtension
    {
        public static bool ProductIsValid(this ModelStateDictionary modelState,
            Guid currencyId,
            Guid productTypeId,
            out List<string> errors)
        {
            errors = modelState
                .Values
                .SelectMany(x => x.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();

            if (currencyId == Guid.Empty)
            {
                errors.Add(ValidationMessages.CurrencyIdIsEmpty);
            }

            if(productTypeId == Guid.Empty)
            {
                errors.Add(ValidationMessages.ProductTypeIdIsEmpty);
            }

            return !errors.Any();
        }
    }
}
