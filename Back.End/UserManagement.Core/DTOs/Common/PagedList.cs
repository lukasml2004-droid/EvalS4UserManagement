using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace UserManagement.Core.DTOs.Common
{
    /// <summary>
    /// Classe helper pour la pagination générique
    /// Utilisée dans les repositories pour gérer les résultats paginés
    /// </summary>
    /// <typeparam name="T">Type de l'entité à paginer</typeparam>
    public class PagedList<T> : List<T>
    {
        public int CurrentPage { get; private set; }
        public int TotalPages { get; private set; }
        public int PageSize { get; private set; }
        public int TotalCount { get; private set; }

        public bool HasPrevious => CurrentPage > 1;
        public bool HasNext => CurrentPage < TotalPages;

        /// <summary>
        /// Constructeur pour créer une liste paginée
        /// </summary>
        /// <param name="items">Les éléments de la page courante</param>
        /// <param name="count">Le nombre total d'éléments</param>
        /// <param name="pageNumber">Le numéro de la page courante</param>
        /// <param name="pageSize">La taille de la page</param>
        public PagedList(List<T> items, int count, int pageNumber, int pageSize)
        {
            TotalCount = count;
            PageSize = pageSize;
            CurrentPage = pageNumber;
            TotalPages = (int)Math.Ceiling(count / (double)pageSize);

            AddRange(items);
        }

        /// <summary>
        /// Crée une liste paginée à partir d'un IQueryable
        /// </summary>
        /// <param name="source">La source de données</param>
        /// <param name="pageNumber">Le numéro de page (commence à 1)</param>
        /// <param name="pageSize">La taille de la page</param>
        /// <returns>Une liste paginée</returns>
        public static PagedList<T> Create(IQueryable<T> source, int pageNumber, int pageSize)
        {
            var count = source.Count();
            var items = source
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return new PagedList<T>(items, count, pageNumber, pageSize);
        }

        /// <summary>
        /// Crée une liste paginée de manière asynchrone à partir d'un IQueryable
        /// Utilisé avec Entity Framework Core
        /// </summary>
        public static async Task<PagedList<T>> CreateAsync(IQueryable<T> source, int pageNumber, int pageSize)
        {
            var count = await source.CountAsync();
            var items = await source
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedList<T>(items, count, pageNumber, pageSize);
        }

        /// <summary>
        /// Convertit la liste paginée vers un autre type en utilisant une fonction de mapping
        /// </summary>
        /// <typeparam name="TResult">Le type de destination</typeparam>
        /// <param name="mapper">La fonction de mapping</param>
        /// <returns>Une nouvelle liste paginée du type destination</returns>
        public PagedList<TResult> Map<TResult>(Func<T, TResult> mapper)
        {
            var mappedItems = this.Select(mapper).ToList();
            return new PagedList<TResult>(mappedItems, TotalCount, CurrentPage, PageSize);
        }

        /// <summary>
        /// Obtient les métadonnées de pagination
        /// Utile pour les headers de réponse HTTP
        /// </summary>
        public PaginationMetadata GetMetadata()
        {
            return new PaginationMetadata
            {
                TotalCount = TotalCount,
                PageSize = PageSize,
                CurrentPage = CurrentPage,
                TotalPages = TotalPages,
                HasNext = HasNext,
                HasPrevious = HasPrevious
            };
        }
    }

    /// <summary>
    /// Métadonnées de pagination pour les headers HTTP
    /// </summary>
    public class PaginationMetadata
    {
        public int TotalCount { get; set; }
        public int PageSize { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public bool HasNext { get; set; }
        public bool HasPrevious { get; set; }

        /// <summary>
        /// Convertit les métadonnées en dictionnaire pour les headers
        /// </summary>
        public Dictionary<string, string> ToHeaders()
        {
            return new Dictionary<string, string>
            {
                ["X-Total-Count"] = TotalCount.ToString(),
                ["X-Page-Size"] = PageSize.ToString(),
                ["X-Current-Page"] = CurrentPage.ToString(),
                ["X-Total-Pages"] = TotalPages.ToString(),
                ["X-Has-Next"] = HasNext.ToString(),
                ["X-Has-Previous"] = HasPrevious.ToString()
            };
        }
    }

    /// <summary>
    /// Paramètres de pagination pour les requêtes
    /// </summary>
    public class PaginationParameters
    {
        private int _pageNumber = 1;
        private int _pageSize = 10;

        /// <summary>
        /// Numéro de page (minimum 1)
        /// </summary>
        public int PageNumber
        {
            get => _pageNumber;
            set => _pageNumber = value < 1 ? 1 : value;
        }

        /// <summary>
        /// Taille de la page (entre MinPageSize et MaxPageSize)
        /// </summary>
        public int PageSize
        {
            get => _pageSize;
            set
            {
                if (value < MinPageSize)
                    _pageSize = MinPageSize;
                else if (value > MaxPageSize)
                    _pageSize = MaxPageSize;
                else
                    _pageSize = value;
            }
        }

        /// <summary>
        /// Taille minimale de page
        /// </summary>
        public int MinPageSize { get; set; } = 1;

        /// <summary>
        /// Taille maximale de page
        /// </summary>
        public int MaxPageSize { get; set; } = 100;

        /// <summary>
        /// Ordre de tri (ASC ou DESC)
        /// </summary>
        public string? OrderBy { get; set; }

        /// <summary>
        /// Terme de recherche
        /// </summary>
        public string? SearchTerm { get; set; }

        /// <summary>
        /// Calcule le nombre d'éléments à ignorer
        /// </summary>
        public int Skip => (PageNumber - 1) * PageSize;

        /// <summary>
        /// Valide les paramètres
        /// </summary>
        public bool IsValid()
        {
            return PageNumber >= 1 &&
                   PageSize >= MinPageSize &&
                   PageSize <= MaxPageSize;
        }
    }
}