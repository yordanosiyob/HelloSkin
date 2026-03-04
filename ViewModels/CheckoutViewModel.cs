// =====================================================
// CHECKOUT VIEWMODEL - Kombinerar kundinfo + varukorg för checkout-sidan
// Används av CheckoutController och checkout-vyn
// =====================================================
using System.ComponentModel.DataAnnotations;  // För validering [Required]
using CustomUserManagement.Models;           // För CartItem

namespace CustomUserManagement.ViewModels
{
    // ViewModel som binder formuläret OCH visar varukorgsinnehåll
    public class CheckoutViewModel
    {
        // ========================================
        // KUDUPPGIFTER - Fylls i av kund i formuläret
        // ========================================
        [Required(ErrorMessage = "Fullt namn är obligatoriskt")]
        [Display(Name = "Fullt namn")]
        public string CustomerName { get; set; } = string.Empty;

        // ✅ NY: EMAIL-FÄLT!
        [Required(ErrorMessage = "Email är obligatorisk")]
        [EmailAddress(ErrorMessage = "Ogiltig email-adress")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Gatuadress är obligatorisk")]
        [Display(Name = "Adress")]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "Stad är obligatorisk")]
        [Display(Name = "Stad")]
        public string City { get; set; } = string.Empty;

        [Required(ErrorMessage = "Postnummer är obligatoriskt")]
        [Display(Name = "Postnummer")]
        [RegularExpression(@"^\d{3,5}$", ErrorMessage = "Postnummer måste vara 3-5 siffror")]
        public string ZipCode { get; set; } = string.Empty;

        // ========================================
        // VARUKORG - Hämtas automatiskt från session
        // Används BARA för visning, skickas INTE i formuläret
        // ========================================
        [Display(Name = "Varukorg")]
        public List<CartItem> CartItems { get; set; } = new List<CartItem>();  // Alla produkter

        [Display(Name = "Totalbelopp")]
        public decimal TotalAmount { get; set; }  // Beräknas: pris × antal för alla rader
    }
}
