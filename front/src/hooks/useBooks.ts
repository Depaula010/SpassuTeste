import { useCallback, useEffect, useReducer } from 'react';
import { booksApi } from '../services/api';
import type { Book, BookRequest, BooksFilter, PagedResult, ReadingStatus } from '../types/book';

// ── Estado ────────────────────────────────────────────────────────────────

interface State {
  page: PagedResult<Book> | null;
  loading: boolean;
  error: string | null;
  filter: BooksFilter;
}

type Action =
  | { type: 'LOADING' }
  | { type: 'LOADED'; payload: PagedResult<Book> }
  | { type: 'ERROR'; payload: string }
  | { type: 'SET_FILTER'; payload: Partial<BooksFilter> };

const initial: State = {
  page: null,
  loading: false,
  error: null,
  filter: { pageNumber: 1, pageSize: 10 },
};

function reducer(state: State, action: Action): State {
  switch (action.type) {
    case 'LOADING':
      return { ...state, loading: true, error: null };
    case 'LOADED':
      return { ...state, loading: false, page: action.payload };
    case 'ERROR':
      return { ...state, loading: false, error: action.payload };
    case 'SET_FILTER':
      // Qualquer mudança de filtro reinicia na página 1
      return { ...state, filter: { ...state.filter, ...action.payload, pageNumber: 1 } };
  }
}

// ── Hook ──────────────────────────────────────────────────────────────────

export function useBooks() {
  const [state, dispatch] = useReducer(reducer, initial);

  const fetchBooks = useCallback(async (filter: BooksFilter) => {
    dispatch({ type: 'LOADING' });
    try {
      const result = await booksApi.getAll(filter);
      dispatch({ type: 'LOADED', payload: result });
    } catch {
      dispatch({ type: 'ERROR', payload: 'Falha ao carregar os livros.' });
    }
  }, []);

  useEffect(() => {
    fetchBooks(state.filter);
  }, [state.filter, fetchBooks]);

  const setFilter = (partial: Partial<BooksFilter>) =>
    dispatch({ type: 'SET_FILTER', payload: partial });

  const setPage = (pageNumber: number) =>
    dispatch({ type: 'SET_FILTER', payload: { pageNumber } });

  const createBook = async (data: BookRequest): Promise<Book> => {
    const book = await booksApi.create(data);
    fetchBooks(state.filter);
    return book;
  };

  const updateBook = async (id: string, data: BookRequest): Promise<Book> => {
    const book = await booksApi.update(id, data);
    fetchBooks(state.filter);
    return book;
  };

  const updateStatus = async (id: string, status: ReadingStatus): Promise<void> => {
    await booksApi.updateStatus(id, status);
    fetchBooks(state.filter);
  };

  const deleteBook = async (id: string): Promise<void> => {
    await booksApi.delete(id);
    fetchBooks(state.filter);
  };

  return { ...state, setFilter, setPage, createBook, updateBook, updateStatus, deleteBook };
}
