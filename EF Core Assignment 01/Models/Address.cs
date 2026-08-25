using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace EF_Core_Assignment_01.Models;

[Owned]
public class Address
{
    [Required]
    [MaxLength(200)]
    public string Street { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string City { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Country { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string PostalCode { get; set; } = string.Empty;
}
