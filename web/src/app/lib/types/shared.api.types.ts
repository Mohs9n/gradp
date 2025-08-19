export interface ApiError {
  errorCode: string;
  message: string;
  details?: any;
}

export interface PaginatedResult<T> {
  data: T[],
  paginationInfo: {
    page: number,
    pageSize: number,
    totalCount: number,
    totalPages: number,
  }
}