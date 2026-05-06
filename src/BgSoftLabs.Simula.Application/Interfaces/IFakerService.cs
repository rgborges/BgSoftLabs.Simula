using BgSoftLabs.Simula.Application.DTOs;

namespace BgSoftLabs.Simula.Application.Interfaces;

public interface IFakerService
{
    GenerateResponse<UserDto> GenerateUsers(GenerateRequest request);
    GenerateResponse<BookDto> GenerateBooks(GenerateRequest request);
    GenerateResponse<ProductDto> GenerateProducts(GenerateRequest request);
    GenerateResponse<OrderDto> GenerateOrders(GenerateRequest request);
}
