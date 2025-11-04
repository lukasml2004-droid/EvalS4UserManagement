using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Core.Entities;


    namespace UserManagement.Data.Context
    {
        public class ApplicationDbContext : DbContext
        {
            // Constructeur avec injection des options
            public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
                : base(options)
            {
            }

            // DbSet : représente une table dans la BD
            public DbSet<User> Users { get; set; }
            public DbSet<Role> Roles { get; set; }
            public DbSet<AuditLog> AuditLogs { get; set; }
            public DbSet<Comment> Comments { get; set; }

            // Configuration du modèle avec Fluent API
            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                base.OnModelCreating(modelBuilder);

                // Appel des méthodes de configuration
                ConfigureUser(modelBuilder);
                ConfigureRole(modelBuilder);
                ConfigureAuditLog(modelBuilder);
                ConfigureComment(modelBuilder);

                // Insertion de données initiales
                SeedData(modelBuilder);
            }

            private void ConfigureUser(ModelBuilder modelBuilder)
            {
                modelBuilder.Entity<User>(entity =>
                {
                    // Créer un index unique sur Username
                    entity.HasIndex(u => u.Username)
                        .IsUnique()
                        .HasDatabaseName("IX_Users_Username");

                    // Créer un index unique sur Email
                    entity.HasIndex(u => u.Email)
                        .IsUnique()
                        .HasDatabaseName("IX_Users_Email");

                    // Configurer la relation avec Role
                    entity.HasOne(u => u.Role)           // Un User a un Role
                        .WithMany(r => r.Users)          // Un Role a plusieurs Users
                        .HasForeignKey(u => u.RoleId)    // Via RoleId
                        .OnDelete(DeleteBehavior.Restrict); // Empêcher la suppression en cascade

                    // Valeur par défaut pour CreatedAt
                    entity.Property(u => u.CreatedAt)
                        .HasDefaultValueSql("GETUTCDATE()");

                    entity.Property(u => u.IsActive)
                        .HasDefaultValue(true);
                });
            }

            private void ConfigureRole(ModelBuilder modelBuilder)
            {
                modelBuilder.Entity<Role>(entity =>
                {
                    entity.HasIndex(r => r.Name)
                        .IsUnique()
                        .HasDatabaseName("IX_Roles_Name");

                    entity.Property(r => r.CreatedAt)
                        .HasDefaultValueSql("GETUTCDATE()");
                });
            }

            private void ConfigureAuditLog(ModelBuilder modelBuilder)
            {
                modelBuilder.Entity<AuditLog>(entity =>
                {
                    // Index pour améliorer les performances de recherche
                    entity.HasIndex(a => a.EntityName)
                        .HasDatabaseName("IX_AuditLogs_EntityName");

                    entity.HasIndex(a => a.Timestamp)
                        .HasDatabaseName("IX_AuditLogs_Timestamp");

                    entity.Property(a => a.Timestamp)
                        .HasDefaultValueSql("GETUTCDATE()");
                });
            }

            private void ConfigureComment(ModelBuilder modelBuilder)
            {
                modelBuilder.Entity<Comment>(entity =>
                {
                    // Créer un index unique sur CommentSpace
                    entity.HasIndex(c => c.Content)
                        .IsUnique()
                        .HasDatabaseName("IX_Comments_Contenu");

                    // Créer un index unique sur CommentDate
                    entity.HasIndex(c => c.CommentDate)
                        .HasDatabaseName("IX_Comments_CommentDate");

                    // Configurer la relation avec Comment
                    entity.HasOne(c => c.User)           // Un Commentaire a un User
                        .WithMany(u => u.Comment)          // Un User a plusieurs Commentaires
                        .HasForeignKey(u => u.CommentId);    // Via CommentId

                    // Valeur par défaut pour CreatedAt
                    entity.Property(c => c.CommentDate)
                        .HasDefaultValueSql("GETUTCDATE()");

                    entity.Property(c => c.Approve)
                        .HasDefaultValue(true);
            });
        }

        private void SeedData(ModelBuilder modelBuilder)
            {
                // Insérer des rôles par défaut
                modelBuilder.Entity<Role>().HasData(
                    new Role
                    {
                        Id = 1,
                        Name = "Admin",
                        Description = "Administrator with full access",
                        CreatedAt = DateTime.UtcNow
                    },
                    new Role
                    {
                        Id = 2,
                        Name = "User",
                        Description = "Standard user with limited access",
                        CreatedAt = DateTime.UtcNow
                    },
                    new Role
                    {
                        Id = 3,
                        Name = "Manager",
                        Description = "Manager with elevated privileges",
                        CreatedAt = DateTime.UtcNow
                    }
                );

                // Insérer un utilisateur admin par défaut
                modelBuilder.Entity<User>().HasData(
                    new User
                    {
                        Id = 1,
                        Username = "admin",
                        Email = "admin@example.com",
                        // Note: En production, utiliser BCrypt pour hasher
                        PasswordHash = "hashed_password_here", // Remplacer par BCrypt.Net.BCrypt.HashPassword("Admin@123")
                        FirstName = "System",
                        LastName = "Administrator",
                        RoleId = 1,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    }
                );
            }

            // Override SaveChanges pour mettre à jour automatiquement les timestamps
            public override int SaveChanges()
            {
                UpdateTimestamps();
                return base.SaveChanges();
            }

            public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
            {
                UpdateTimestamps();
                return await base.SaveChangesAsync(cancellationToken);
            }

            private void UpdateTimestamps()
            {
                var entries = ChangeTracker.Entries()
                    .Where(e => e.Entity is User &&
                               (e.State == EntityState.Added || e.State == EntityState.Modified));

                foreach (var entry in entries)
                {
                    var entity = (User)entry.Entity;

                    if (entry.State == EntityState.Added)
                    {
                        entity.CreatedAt = DateTime.UtcNow;
                    }
                    else
                    {
                        entity.UpdatedAt = DateTime.UtcNow;
                    }
                }
            }
        }
    }

