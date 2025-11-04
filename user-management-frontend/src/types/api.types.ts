export interface ApiResponse<T> { 
    success: boolean 
    message: string 
    data?: T 
    errors: string[] 
    validationErrors: Record<string, string[]> 
    statusCode: number 
    timestamp: string 
    traceId: string 
}

export interface PagedResponse<T> { 
    items: T[] 
    pageNumber: number 
    pageSize: number 
    totalPages: number 
    totalRecords: number 
    hasPreviousPage: boolean 
    hasNextPage: boolean 
    firstItemIndex: number 
    lastItemIndex: number 
}