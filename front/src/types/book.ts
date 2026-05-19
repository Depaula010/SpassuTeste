export type ReadingStatus = 'NotStarted' | 'Reading' | 'Completed';

export interface Book {
  id: string;
  title: string;
  author: string;
  genre: string;
  publicationYear: number;
  readingStatus: ReadingStatus;
  createdAt: string;
  updatedAt: string;
}

export interface BookRequest {
  title: string;
  author: string;
  genre: string;
  publicationYear: number;
  readingStatus: ReadingStatus;
}

export interface PagedResult<T> {
  data: T[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
}

export interface BooksFilter {
  pageNumber?: number;
  pageSize?: number;
  genre?: string;
  status?: ReadingStatus | '';
}
