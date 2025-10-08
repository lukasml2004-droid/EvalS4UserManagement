using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using UserManagement.Core.DTOs.Request;
using UserManagement.Core.DTOs.Response;
using UserManagement.Core.Entities;

namespace UserManagement.Core.Mappings
{
    /// <summary>
    /// Profil AutoMapper pour les conversions Role ↔ DTO
    /// </summary>
    public class RoleMappingProfile : Profile
    {
        public RoleMappingProfile()
        {
            // Role -> RoleResponseDto
            CreateMap<Role, RoleResponseDto>()
                .ForMember(dest => dest.UserCount,
                    opt => opt.MapFrom(src => src.Users != null ? src.Users.Count : 0));

            // CreateRoleDto -> Role
            CreateMap<CreateRoleDto, Role>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.Users, opt => opt.Ignore()); // Ignorer la collection Users
                                                                     // Supprimé : .ForMember(dest => dest.IsActive, ...) car la propriété n'existe pas

            // UpdateRoleDto -> Role
            CreateMap<UpdateRoleDto, Role>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Users, opt => opt.Ignore()) // Ignorer la collection Users
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore()) // Ne pas modifier la date de création
                                                                        // Supprimé : .ForMember(dest => dest.UpdatedAt, ...) car la propriété n'existe pas
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}