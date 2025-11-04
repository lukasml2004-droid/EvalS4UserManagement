using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using UserManagement.Core.DTOs.Request;
using UserManagement.Core.DTOs.Response;
using UserManagement.Core.DTOs.Common;
using UserManagement.Core.Entities;
using UserManagement.Core.Constants;

namespace UserManagement.Core.Mappings
{
    /// <summary>
    /// Profil AutoMapper pour les conversions User ↔ DTO
    /// Configure toutes les mappings liées aux utilisateurs
    /// </summary>
    public class UserMappingProfile : Profile
    {
        public UserMappingProfile()
        {
            // ========== Entity vers Response DTOs ==========

            // User -> UserResponseDto
            CreateMap<User, UserResponseDto>()
                // Mapping explicite pour le nom du rôle
                .ForMember(dest => dest.RoleName,
                    opt => opt.MapFrom(src => src.Role != null ? src.Role.Name : "User"))
                // Mapping des permissions
                .ForMember(dest => dest.Permissions,
                    opt => opt.MapFrom(src => src.Role != null && src.Role.Permissions != null
                        ? src.Role.Permissions.Select(p => p.Name).ToList()
                        : new List<string>()))
                // Propriétés calculées (FullName et Initials sont auto-calculées dans le DTO)
                .ForMember(dest => dest.FullName, opt => opt.Ignore())
                .ForMember(dest => dest.Initials, opt => opt.Ignore())
                // Mapping de la vérification email
                .ForMember(dest => dest.EmailVerified,
                    opt => opt.MapFrom(src => src.EmailConfirmed))
                // Mapping de l'authentification à deux facteurs
                .ForMember(dest => dest.TwoFactorEnabled,
                    opt => opt.MapFrom(src => src.TwoFactorEnabled))
                // Mapping conditionnel pour les stats
                .ForMember(dest => dest.Stats, opt => opt.MapFrom(src =>
                    src.AuditLogs != null && src.AuditLogs.Any()
                        ? new UserStatsDto
                        {
                            TotalLogins = src.AuditLogs.Count(log => log.Action == ApiConstants.AuditActions.Login),
                            TotalActions = src.AuditLogs.Count(),
                            LastActivityAt = src.AuditLogs.Max(log => log.Timestamp)
                        }
                        : null));

            // ========== Request DTOs vers Entity ==========

            // RegisterRequestDto -> User
            CreateMap<RegisterRequestDto, User>()
                 .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName))
    .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LastName))
    .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.PhoneNumber))

    // Ignorer les propriétés qui seront définies manuellement
    .ForMember(dest => dest.Id, opt => opt.Ignore())
    .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
    .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => true))
    .ForMember(dest => dest.EmailConfirmed, opt => opt.MapFrom(src => false))
    .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
    .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())

    // Toujours utiliser le rôle par défaut pour les nouvelles inscriptions
    .ForMember(dest => dest.RoleId, opt => opt.MapFrom(src => ApiConstants.Roles.DefaultRoleId))

    // Initialiser les compteurs de sécurité
    .ForMember(dest => dest.FailedLoginAttempts, opt => opt.MapFrom(src => 0))
    .ForMember(dest => dest.LockoutEnd, opt => opt.Ignore())
    .ForMember(dest => dest.TwoFactorEnabled, opt => opt.MapFrom(src => false))

    // Ignorer les tokens
    .ForMember(dest => dest.RefreshToken, opt => opt.Ignore())
    .ForMember(dest => dest.RefreshTokenExpiryTime, opt => opt.Ignore())
    .ForMember(dest => dest.EmailConfirmationToken, opt => opt.Ignore())
    .ForMember(dest => dest.PasswordResetToken, opt => opt.Ignore())

    // Ignorer les propriétés supplémentaires de sécurité et tracking
    .ForMember(dest => dest.TwoFactorSecret, opt => opt.Ignore())
    .ForMember(dest => dest.LastLoginAt, opt => opt.Ignore())
    .ForMember(dest => dest.LastPasswordChangeAt, opt => opt.Ignore())
    .ForMember(dest => dest.PasswordResetExpiry, opt => opt.Ignore())
    .ForMember(dest => dest.RefreshTokenExpiry, opt => opt.Ignore())

    // Ignorer les relations
    .ForMember(dest => dest.Role, opt => opt.Ignore())
    .ForMember(dest => dest.AuditLogs, opt => opt.Ignore());

            // UpdateUserDto -> User (Mise à jour partielle)
            CreateMap<UpdateUserDto, User>()
                // Ignorer l'ID et les dates de création
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                // Mettre à jour la date de modification
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
                // Ignorer les champs de sécurité
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
                .ForMember(dest => dest.RefreshToken, opt => opt.Ignore())
                .ForMember(dest => dest.RefreshTokenExpiryTime, opt => opt.Ignore())
                .ForMember(dest => dest.FailedLoginAttempts, opt => opt.Ignore())
                .ForMember(dest => dest.LockoutEnd, opt => opt.Ignore())
                // Ignorer les relations
                .ForMember(dest => dest.Role, opt => opt.Ignore())
                .ForMember(dest => dest.AuditLogs, opt => opt.Ignore())
                // Appliquer seulement les champs non-null
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            // ========== Mappings spéciaux ==========

            // User -> User (pour clonage)
            CreateMap<User, User>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.RefreshToken, opt => opt.Ignore())
                .ForMember(dest => dest.RefreshTokenExpiryTime, opt => opt.Ignore());

            // ========== Mappings de collections ==========

            // Pour la pagination - Mapping compatible avec votre PagedResponse existant
            CreateMap<PagedList<User>, PagedResponse<UserResponseDto>>()
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.ToList()))
                .ForMember(dest => dest.TotalRecords, opt => opt.MapFrom(src => src.TotalCount))
                .ForMember(dest => dest.PageNumber, opt => opt.MapFrom(src => src.CurrentPage))
                .ForMember(dest => dest.PageSize, opt => opt.MapFrom(src => src.PageSize))
                .ForMember(dest => dest.TotalPages, opt => opt.MapFrom(src => src.TotalPages));

            // ========== Mappings inverses (si nécessaire) ==========

            // UserResponseDto -> User (rarement utilisé)
            CreateMap<UserResponseDto, User>()
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
                .ForMember(dest => dest.RefreshToken, opt => opt.Ignore())
                .ForMember(dest => dest.RefreshTokenExpiryTime, opt => opt.Ignore())
                .ForMember(dest => dest.Role, opt => opt.Ignore())
                .ForMember(dest => dest.AuditLogs, opt => opt.Ignore())
                .ReverseMap();
        }
    }
}