using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Core.DTOs.Response
{
    /// <summary>
    /// Réponse paginée pour les listes
    /// Inclut les métadonnées de pagination
    /// </summary>
    public class PagedResponse<T>
    {
        /// <summary>
        /// Les éléments de la page courante
        /// </summary>
        public List<T> Items { get; set; } = new();
        /// <summary>
        /// Numéro de la page courante (commence à 1)
        /// </summary>
        public int PageNumber { get; set; }
        /// <summary>
        /// Nombre d'éléments par page
        /// </summary>
        public int PageSize { get; set; }
        /// <summary>
        /// Nombre total de pages
        /// </summary>
        public int TotalPages { get; set; }
        /// <summary>
        /// Nombre total d'enregistrements
        /// </summary>
        public int TotalRecords { get; set; }
        /// <summary>
        /// Indique s'il y a une page précédente
        /// </summary>
        public bool HasPreviousPage => PageNumber > 1;
        /// <summary>
        /// Indique s'il y a une page suivante
        /// </summary>
        public bool HasNextPage => PageNumber < TotalPages;
        /// <summary>
        /// Index du premier élément de la page
        /// </summary>
        public int FirstItemIndex => (PageNumber - 1) * PageSize +
       1;
        /// <summary>
        /// Index du dernier élément de la page
        /// </summary>
        public int LastItemIndex => Math.Min(PageNumber * PageSize,
       TotalRecords);
        /// <summary>
        /// Constructeur avec calcul automatique
        /// </summary>
        public PagedResponse(List<T> items, int pageNumber, int
       pageSize, int totalRecords)
        {
            Items = items;
            PageNumber = pageNumber;
            PageSize = pageSize;
            TotalRecords = totalRecords;
            TotalPages = (int)Math.Ceiling(totalRecords /
           (double)pageSize);
        }
        /// <summary>
        /// Constructeur par défaut
        /// </summary>
        public PagedResponse()
        {
        }
        /// Crée une réponse vide
        /// </summary>
        public static PagedResponse<T> Empty(int pageNumber = 1, int
       pageSize = 10)
        {
            return new PagedResponse<T>(new List<T>(), pageNumber,
           pageSize, 0);
        }
    }


}
