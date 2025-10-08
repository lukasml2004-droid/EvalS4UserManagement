using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Core.DTOs.Response
{
    /// <summary>
    /// DTO pour retourner les informations d'un utilisateur
    /// IMPORTANT : Ne jamais inclure le mot de passe ou les données sensibles
    /// </summary>
    public class UserResponseDto
    {
        /// <summary>
        /// Identifiant unique de l'utilisateur
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Nom d'utilisateur unique
        /// </summary>
        public string Username { get; set; } = string.Empty;

        /// <summary>
        /// Adresse email
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Prénom
        /// </summary>
        public string FirstName { get; set; } = string.Empty;

        /// <summary>
        /// Nom de famille
        /// </summary>
        public string LastName { get; set; } = string.Empty;

        /// <summary>
        /// Nom complet calculé (propriété en lecture seule)
        /// </summary>
        public string FullName => $"{FirstName} {LastName}".Trim();

        /// <summary>
        /// Initiales de l'utilisateur pour les avatars
        /// </summary>
        public string Initials =>
            $"{(FirstName.Length > 0 ? FirstName[0].ToString() : string.Empty)}" +
            $"{(LastName.Length > 0 ? LastName[0].ToString() : string.Empty)}".ToUpper();

        /// <summary>
        /// Numéro de téléphone (peut être masqué partiellement)
        /// </summary>
        public string? PhoneNumber { get; set; }

        /// <summary>
        /// URL de la photo de profil
        /// </summary>
        public string? ProfilePictureUrl { get; set; }

        /// <summary>
        /// Statut actif/inactif du compte
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Nom du rôle de l'utilisateur
        /// </summary>
        public string RoleName { get; set; } = string.Empty;

        /// <summary>
        /// Permissions associées au rôle
        /// </summary>
        public List<string> Permissions { get; set; } = new();

        /// <summary>
        /// Date de création du compte
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Date de dernière modification
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Date de dernière connexion
        /// </summary>
        public DateTime? LastLoginAt { get; set; }

        /// <summary>
        /// Indique si l'email a été vérifié
        /// </summary>
        public bool EmailVerified { get; set; }

        /// <summary>
        /// Indique si l'authentification à deux facteurs est activée
        /// </summary>
        public bool TwoFactorEnabled { get; set; }

        /// <summary>
        /// Statistiques utilisateur (optionnel)
        /// </summary>
        public UserStatsDto? Stats { get; set; }
    }

    /// <summary>
    /// DTO pour les statistiques utilisateur
    /// </summary>
    public class UserStatsDto
    {
        public int TotalLogins { get; set; }
        public int TotalActions { get; set; }
        public DateTime? LastActivityAt { get; set; }
    }
}