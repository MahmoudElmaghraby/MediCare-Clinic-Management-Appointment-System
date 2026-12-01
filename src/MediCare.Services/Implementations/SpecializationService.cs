using MediCare.Data.Entities;
using MediCare.Data.Interfaces;
using MediCare.Services.Factories;
using MediCare.Services.Interfaces;

namespace MediCare.Services.Implementations;

/// <summary>
/// Specialization use cases. Talks to the database only through <see cref="IUnitOfWork"/>.
/// </summary>
public class SpecializationService : ISpecializationService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly SpecializationFactory _factory;

    public SpecializationService(IUnitOfWork unitOfWork, SpecializationFactory factory)
    {
        _unitOfWork = unitOfWork;
        _factory = factory;
    }

    public Task<List<Specialization>> ListAsync()
    {
        return _unitOfWork.Specializations.ListAsync();
    }

    public async Task<Specialization> CreateAsync(string name, string? description)
    {
        var specialization = _factory.Create(name, description);

        var existing = await _unitOfWork.Specializations.GetByNameAsync(specialization.Name);
        if (existing is not null)
        {
            throw new InvalidOperationException(
                "A specialization with this name already exists.");
        }

        await _unitOfWork.Specializations.AddAsync(specialization);
        await _unitOfWork.SaveChangesAsync();

        return specialization;
    }

    public Task<Specialization?> GetByIdAsync(int id)
    {
        return _unitOfWork.Specializations.GetByIdAsync(id);
    }

    public async Task UpdateAsync(int id, string name, string? description)
    {
        var specialization = _factory.Create(name, description);
        var current = await _unitOfWork.Specializations.GetByIdAsync(id)
            ?? throw new InvalidOperationException("Specialization not found.");

        var duplicate = await _unitOfWork.Specializations.GetByNameAsync(specialization.Name);
        if (duplicate is not null && duplicate.Id != id)
        {
            throw new InvalidOperationException(
                "A specialization with this name already exists.");
        }

        current.Name = specialization.Name;
        current.Description = specialization.Description;
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var specialization = await _unitOfWork.Specializations.GetByIdAsync(id)
            ?? throw new InvalidOperationException("Specialization not found.");

        var inUse = await _unitOfWork.Doctors.FindAsync(d => d.SpecializationId == id);
        if (inUse.Count > 0)
        {
            throw new InvalidOperationException(
                "This specialization cannot be deleted because doctors use it.");
        }

        _unitOfWork.Specializations.Remove(specialization);
        await _unitOfWork.SaveChangesAsync();
    }
}
