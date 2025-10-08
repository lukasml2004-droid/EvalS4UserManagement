using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Core.Enums
{
    /// <summary>
    /// Énumération des statuts possibles d'un utilisateur
    /// </summary>
    public enum UserStatus
    {
        /// <summary>
        /// Compte en attente de validation (email non confirmé)
        /// </summary>
        [Description("En attente")]
        Pending = 0,

        /// <summary>
        /// Compte actif et fonctionnel
        /// </summary>
        [Description("Actif")]
        Active = 1,

        /// <summary>
        /// Compte désactivé temporairement
        /// </summary>
        [Description("Inactif")]
        Inactive = 2,

        /// <summary>
        /// Compte verrouillé suite à trop de tentatives de connexion
        /// </summary>
        [Description("Verrouillé")]
        Locked = 3,

        /// <summary>
        /// Compte suspendu par un administrateur
        /// </summary>
        [Description("Suspendu")]
        Suspended = 4,

        /// <summary>
        /// Compte supprimé (soft delete)
        /// </summary>
        [Description("Supprimé")]
        Deleted = 5
    }

    /// <summary>
    /// Énumération du type d'authentification
    /// </summary>
    public enum AuthenticationType
    {
        /// <summary>
        /// Authentification locale (username/password)
        /// </summary>
        [Description("Local")]
        Local = 0,

        /// <summary>
        /// Authentification via Google OAuth
        /// </summary>
        [Description("Google")]
        Google = 1,

        /// <summary>
        /// Authentification via Microsoft Azure AD
        /// </summary>
        [Description("Microsoft")]
        Microsoft = 2,

        /// <summary>
        /// Authentification via Facebook
        /// </summary>
        [Description("Facebook")]
        Facebook = 3,

        /// <summary>
        /// Authentification via LDAP/Active Directory
        /// </summary>
        [Description("LDAP")]
        Ldap = 4
    }

    /// <summary>
    /// Énumération de la force du mot de passe
    /// </summary>
    public enum PasswordStrength
    {
        /// <summary>
        /// Mot de passe très faible
        /// </summary>
        [Description("Très faible")]
        VeryWeak = 0,

        /// <summary>
        /// Mot de passe faible
        /// </summary>
        [Description("Faible")]
        Weak = 1,

        /// <summary>
        /// Mot de passe moyen
        /// </summary>
        [Description("Moyen")]
        Medium = 2,

        /// <summary>
        /// Mot de passe fort
        /// </summary>
        [Description("Fort")]
        Strong = 3,

        /// <summary>
        /// Mot de passe très fort
        /// </summary>
        [Description("Très fort")]
        VeryStrong = 4
    }

    /// <summary>
    /// Énumération du niveau de log
    /// </summary>
    public enum LogLevel
    {
        /// <summary>
        /// Information de débogage
        /// </summary>
        [Description("Debug")]
        Debug = 0,

        /// <summary>
        /// Information générale
        /// </summary>
        [Description("Information")]
        Information = 1,

        /// <summary>
        /// Avertissement
        /// </summary>
        [Description("Avertissement")]
        Warning = 2,

        /// <summary>
        /// Erreur
        /// </summary>
        [Description("Erreur")]
        Error = 3,

        /// <summary>
        /// Erreur critique
        /// </summary>
        [Description("Critique")]
        Critical = 4
    }

    /// <summary>
    /// Helper pour les énumérations
    /// </summary>
    public static class EnumExtensions
    {
        /// <summary>
        /// Obtient la description d'une valeur d'énumération
        /// </summary>
        public static string GetDescription(this Enum value)
        {
            var field = value.GetType().GetField(value.ToString());
            if (field == null) return value.ToString();

            var attributes = field.GetCustomAttributes(typeof(DescriptionAttribute), false) as DescriptionAttribute[];
            return attributes != null && attributes.Length > 0
                ? attributes[0].Description
                : value.ToString();
        }

        /// <summary>
        /// Convertit une énumération en dictionnaire (pour les dropdowns)
        /// </summary>
        public static Dictionary<int, string> ToDictionary<T>() where T : Enum
        {
            return Enum.GetValues(typeof(T))
                .Cast<T>()
                .ToDictionary(
                    e => Convert.ToInt32(e),
                    e => e.GetDescription()
                );
        }
    }
}