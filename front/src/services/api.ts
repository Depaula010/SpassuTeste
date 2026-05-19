import axios from 'axios';
import type { Book, BookRequest, BooksFilter, PagedResult } from '../types/book';

const http = axios.create({
  baseURL: import.meta.env.VITE_API_URL + '/api',
  headers: { 'Content-Type': 'application/json' },
});

export const booksApi = {
  getAll(filter: BooksFilter = {}): Promise<PagedResult<Book>> {
    const params: Record<string, unknown> = {
      pageNumber: filter.pageNumber ?? 1,
      pageSize:   filter.pageSize   ?? 10,
    };
    if (filter.genre)  params['genre']  = filter.genre;
    if (filter.status) params['status'] = filter.status;
    return http.get<PagedResult<Book>>('/books', { params }).then(r => r.data);
  },

  getById(id: string): Promise<Book> {
    return http.get<Book>(`/books/${id}`).then(r => r.data);
  },

  create(data: BookRequest): Promise<Book> {
    return http.post<Book>('/books', data).then(r => r.data);
  },

  update(id: string, data: BookRequest): Promise<Book> {
    return http.put<Book>(`/books/${id}`, data).then(r => r.data);
  },

  // O body é enviado como string JSON simples (ex: "Completed") para o PATCH
  updateStatus(id: string, status: string): Promise<void> {
    return http.patch(`/books/${id}/status`, JSON.stringify(status)).then(() => undefined);
  },

  delete(id: string): Promise<void> {
    return http.delete(`/books/${id}`).then(() => undefined);
  },
};
