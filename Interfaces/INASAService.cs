using ProyectoNASA.Models;
using System;
namespace ProyectoNASA.Services
{
    public interface INASAService
    {
        Task<APOD?> GetAPODAsync(DateOnly? date = null);
        Task<List<APOD>?> GetAPODAsync(int count);
    }
}