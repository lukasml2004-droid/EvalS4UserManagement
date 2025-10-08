using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UserManagement.Core.Entities
{
    /// <summary>
    /// Entité représentant un utilisateur dans le système
    /// </summary>
    [Table("Users")]
    public class User
    {
        #region Propriétés de base

        /// <summary>
        /// Identifiant unique de l'utilisateur
        /// </summary>
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// Nom d'utilisateur unique
        /// </summary>
        [Required]
        [StringLength(50)]
        public string Username { get; set; } = string.Empty;

        /// <summary>
        /// Adresse email unique
        /// </summary>
        [Required]
        [StringLength(100)]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Hash du mot de passe (BCrypt)
        /// </summary>
        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        /// <summary>
        /// Prénom de l'utilisateur
        /// </summary>
        [StringLength(50)]
        public string? FirstName { get; set; }

        /// <summary>
        /// Nom de famille de l'utilisateur
        /// </summary>
        [StringLength(50)]
        public string? LastName { get; set; }

        /// <summary>
        /// Numéro de téléphone
        /// </summary>
        [StringLength(20)]
        public string? PhoneNumber { get; set; }

        #endregion

        #region Sécurité et Authentification

        /// <summary>
        /// Token de rafraîchissement pour JWT
        /// </summary>
        public string? RefreshToken { get; set; }

        /// <summary>
        /// Date d'expiration du refresh token
        /// </summary>
        public DateTime? RefreshTokenExpiryTime { get; set; }

        /// <summary>
        /// Alias pour RefreshTokenExpiryTime (pour compatibilité)
        /// </summary>
        public DateTime? RefreshTokenExpiry
        {
            get => RefreshTokenExpiryTime;
            set => RefreshTokenExpiryTime = value;
        }

        /// <summary>
        /// Nombre de tentatives de connexion échouées
        /// </summary>
        public int? FailedLoginAttempts { get; set; }

        /// <summary>
        /// Date de fin de verrouillage du compte
        /// </summary>
        public DateTime? LockoutEnd { get; set; }

        /// <summary>
        /// Indique si l'email est confirmé
        /// </summary>
        public bool EmailConfirmed { get; set; }

        /// <summary>
        /// Token de confirmation d'email
        /// </summary>
        public string? EmailConfirmationToken { get; set; }

        /// <summary>
        /// Token de réinitialisation du mot de passe
        /// </summary>
        public string? PasswordResetToken { get; set; }

        /// <summary>
        /// Date d'expiration du token de réinitialisation
        /// </summary>
        public DateTime? PasswordResetExpiry { get; set; }

        #endregion

        #region Authentification à deux facteurs

        /// <summary>
        /// Indique si l'authentification à deux facteurs est activée
        /// </summary>
        public bool TwoFactorEnabled { get; set; }

        /// <summary>
        /// Clé secrète pour l'authentification à deux facteurs
        /// </summary>
        public string? TwoFactorSecret { get; set; }

        #endregion

        #region Tracking et état

        /// <summary>
        /// Indique si le compte est actif
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Date de création du compte
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Date de dernière mise à jour
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Date de dernière connexion
        /// </summary>
        public DateTime? LastLoginAt { get; set; }

        /// <summary>
        /// Date du dernier changement de mot de passe
        /// </summary>
        public DateTime? LastPasswordChangeAt { get; set; }

        #endregion

        #region Relations

        /// <summary>
        /// ID du rôle de l'utilisateur
        /// </summary>
        [Required]
        public int RoleId { get; set; }

        /// <summary>
        /// Navigation property vers le rôle
        /// </summary>
        [ForeignKey(nameof(RoleId))]
        public virtual Role? Role { get; set; }

        /// <summary>
        /// Collection des logs d'audit de cet utilisateur
        /// </summary>
        public virtual ICollection<AuditLog>? AuditLogs { get; set; }

        #endregion

        #region Constructeur

        public User()
        {
            CreatedAt = DateTime.UtcNow;
            IsActive = true;
            EmailConfirmed = false;
            TwoFactorEnabled = false;
            FailedLoginAttempts = 0;
        }

        #endregion

        #region Méthodes utilitaires

        /// <summary>
        /// Obtient le nom complet de l'utilisateur
        /// </summary>
        public string GetFullName()
        {
            if (string.IsNullOrWhiteSpace(FirstName) && string.IsNullOrWhiteSpace(LastName))
                return Username;

            return $"{FirstName} {LastName}".Trim();
        }

        /// <summary>
        /// Vérifie si le compte est verrouillé
        /// </summary>
        public bool IsLocked()
        {
            return LockoutEnd.HasValue && LockoutEnd.Value > DateTime.UtcNow;
        }

        /// <summary>
        /// Réinitialise les tentatives de connexion échouées
        /// </summary>
        public void ResetFailedAttempts()
        {
            FailedLoginAttempts = 0;
            LockoutEnd = null;
        }

        /// <summary>
        /// Incrémente les tentatives de connexion échouées
        /// </summary>
        public void IncrementFailedAttempts(int maxAttempts = 5, int lockoutMinutes = 30)
        {
            FailedLoginAttempts = (FailedLoginAttempts ?? 0) + 1;

            if (FailedLoginAttempts >= maxAttempts)
            {
                LockoutEnd = DateTime.UtcNow.AddMinutes(lockoutMinutes);
            }
        }

        #endregion
    }
}