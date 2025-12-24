using System.ComponentModel.DataAnnotations;

namespace HotelManagementSystem.Models;

public enum StaffRole
{
    [Display(Name = "Admin")] 
    Admin = 0,
    [Display(Name = "Réceptionniste")] 
    Receptionniste = 1,
    [Display(Name = "Concierge")] 
    Concierge = 2,
    [Display(Name = "Entretien")] 
    Entretien = 3,
    [Display(Name = "Maintenance")] 
    Maintenance = 4,
    [Display(Name = "Cuisinier")] 
    Cuisinier = 5,
    [Display(Name = "Autre")] 
    Autre = 6,
    [Display(Name = "Housekeeping")] 
    Housekeeping = 7,
    [Display(Name = "Sécurité")] 
    Securite = 8,
    [Display(Name = "Commercial / Ventes")] 
    Sales = 9,
    [Display(Name = "Comptabilité")] 
    Accounting = 10,
    [Display(Name = "IT / Support")] 
    ITSupport = 11
}

public class Staff
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom complet est obligatoire")]
    [Display(Name = "Nom complet")]
    public string FullName { get; set; }

    [Required(ErrorMessage = "L\'email est obligatoire")]
    [EmailAddress(ErrorMessage = "Email invalide")]
    [Display(Name = "Email")]
    public string Email { get; set; }

    [Display(Name = "Téléphone")]
    public string Phone { get; set; }

    [Required(ErrorMessage = "Le rôle est requis")]
    [Display(Name = "Rôle")]
    public StaffRole Role { get; set; }

    [Display(Name = "Date d'embauche")]
    [DataType(DataType.Date)]
    public DateTime HireDate { get; set; } = DateTime.UtcNow;

    [Display(Name = "Actif")]
    public bool IsActive { get; set; } = true;

    [Display(Name = "Notes")]
    public string? Notes { get; set; }
}