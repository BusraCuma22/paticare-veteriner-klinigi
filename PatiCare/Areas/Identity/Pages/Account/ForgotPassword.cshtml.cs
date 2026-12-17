// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
#nullable disable

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PatiCare.Areas.Identity.Pages.Account
{
    public class ForgotPasswordModel : PageModel
    {
        // Form verilerinin modele bağlanması
        [BindProperty]
        public InputModel Input { get; set; }

        public class InputModel
        {
            // Kullanıcının e-posta adresi
            [Required(ErrorMessage = "E-posta adresi zorunludur.")]
            [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
            [Display(Name = "E-posta Adresi")]
            public string Email { get; set; }
        }

        // Şifre sıfırlama hizmeti geçici olarak devre dışıdır.
        public IActionResult OnPost()
        {
            // E-posta servisi henüz aktif değildir.
            // 503: Service Unavailable
            return StatusCode(503);
        }
    }
}