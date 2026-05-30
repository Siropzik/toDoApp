namespace ToDo.Core.DTOs
{
    /// <summary>
    /// Универсальный класс для возврата пагинированных результатов
    /// </summary>
    public class PaginatedResult<T>
    {
        /// <summary>
        /// Элементы текущей страницы
        /// </summary>
        public List<T> Items { get; set; } = new();

        /// <summary>
        /// Номер текущей страницы (1-based)
        /// </summary>
        public int PageNumber { get; set; }

        /// <summary>
        /// Размер страницы
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// Общее количество элементов
        /// </summary>
        public int TotalItems { get; set; }

        /// <summary>
        /// Общее количество страниц
        /// </summary>
        public int TotalPages { get; set; }

        /// <summary>
        /// Есть ли следующая страница
        /// </summary>
        public bool HasNextPage => PageNumber < TotalPages;

        /// <summary>
        /// Есть ли предыдущая страница
        /// </summary>
        public bool HasPreviousPage => PageNumber > 1;

        public PaginatedResult()
        {
        }

        public PaginatedResult(List<T> items, int pageNumber, int pageSize, int totalItems)
        {
            Items = items;
            PageNumber = pageNumber;
            PageSize = pageSize;
            TotalItems = totalItems;
            TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
        }
    }
}
