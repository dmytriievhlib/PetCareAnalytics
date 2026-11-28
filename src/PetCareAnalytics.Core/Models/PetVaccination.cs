namespace PetCareAnalytics.Core.Models;

public class PetVaccination
{
    public int Id { get; set; }

    public int PetId { get; set; }

    public DateOnly VaccinationDate { get; set; }

    public string VaccineName { get; set; } = string.Empty;

    public string? BatchNumber { get; set; }

    public string? ClinicName { get; set; }

    public string? DoctorName { get; set; }

    public string? Notes { get; set; }
}