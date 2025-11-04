using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Core.DTOs.Response
{
    /// <summary>
    /// Force du mot de passe
    /// </summary>
    public class PasswordStrengthDto
    {
        public int Score { get; set; } // 0-4
        public string Strength { get; set; } = string.Empty; // VeryWeak, Weak, Fair, Strong, VeryStrong
        public List<string> Suggestions { get; set; } = new();
    }
}
