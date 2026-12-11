using TokoKita.Core.DTOs;
using TokoKita.Core.Models;

namespace TokoKita.Core.Services;

public interface IPricingService
{
    PricingResult Calculate(Product product, int quantity);
}