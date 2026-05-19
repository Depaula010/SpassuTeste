import { useState } from 'react';
import { BookForm } from './components/BookForm';
import { BookTable } from './components/BookTable';
import { DeleteModal } from './components/DeleteModal';
import { Spinner } from './components/Spinner';
import { Toast } from './components/Toast';
import { useBooks } from './hooks/useBooks';
import type { Book, BookRequest, ReadingStatus } from './types/book';

type ToastState = { message: string; type: 'success' | 'error' } | null;

const STATUS_FILTER_OPTIONS: { value: ReadingStatus | ''; label: string }[] = [
  { value: '',            label: 'Todos os Status'  },
  { value: 'NotStarted',  label: 'Não Iniciado'     },
  { value: 'Reading',     label: 'Lendo'            },
  { value: 'Completed',   label: 'Concluído'        },
];

export default function App() {
  const {
    page, loading, error, filter,
    setFilter, setPage,
    createBook, updateBook, updateStatus, deleteBook,
  } = useBooks();

  const [formBook, setFormBook]         = useState<Book | 'new' | null>(null);
  const [deleteTarget, setDeleteTarget] = useState<Book | null>(null);
  const [toast, setToast]               = useState<ToastState>(null);

  const notify = (message: string, type: 'success' | 'error' = 'success') =>
    setToast({ message, type });

  const handleSubmit = async (data: BookRequest) => {
    try {
      if (formBook === 'new') {
        await createBook(data);
        notify('Livro criado com sucesso!');
      } else if (formBook) {
        await updateBook(formBook.id, data);
        notify('Livro atualizado com sucesso!');
      }
      setFormBook(null);
    } catch {
      notify('Falha ao salvar o livro.', 'error');
    }
  };

  const handleStatusChange = async (book: Book, status: ReadingStatus) => {
    try {
      await updateStatus(book.id, status);
      notify('Status atualizado!');
    } catch {
      notify('Falha ao atualizar o status.', 'error');
    }
  };

  const handleDelete = async () => {
    if (!deleteTarget) return;
    try {
      await deleteBook(deleteTarget.id);
      notify('Livro excluído.');
    } catch {
      notify('Falha ao excluir o livro.', 'error');
    } finally {
      setDeleteTarget(null);
    }
  };

  const inputClass = 'border border-gray-300 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-400';

  return (
    <div className="min-h-screen bg-gray-50">
      {/* Header */}
      <header className="bg-white border-b border-gray-200 shadow-sm">
        <div className="max-w-6xl mx-auto px-4 py-4 flex items-center justify-between">
          <h1 className="text-xl font-bold text-gray-900">📚 Biblioteca Pessoal</h1>
          <button
            onClick={() => setFormBook('new')}
            className="px-4 py-2 bg-blue-600 text-white text-sm font-medium rounded-lg hover:bg-blue-700 transition-colors"
          >
            + Novo Livro
          </button>
        </div>
      </header>

      <main className="max-w-6xl mx-auto px-4 py-6 space-y-4">
        {/* Filtros */}
        <div className="flex flex-wrap gap-3">
          <input
            placeholder="Filtrar por gênero..."
            className={inputClass}
            value={filter.genre ?? ''}
            onChange={e => setFilter({ genre: e.target.value || undefined })}
          />
          <select
            className={inputClass}
            value={filter.status ?? ''}
            onChange={e => setFilter({ status: (e.target.value as ReadingStatus) || undefined })}
          >
            {STATUS_FILTER_OPTIONS.map(({ value, label }) => (
              <option key={value} value={value}>{label}</option>
            ))}
          </select>
        </div>

        {/* Conteúdo principal */}
        {loading && <Spinner />}
        {error   && <p className="text-red-600 text-sm bg-red-50 border border-red-200 rounded-lg px-4 py-3">{error}</p>}

        {!loading && page && (
          <>
            <BookTable
              books={page.data}
              onEdit={setFormBook}
              onDelete={setDeleteTarget}
              onStatusChange={handleStatusChange}
            />

            {/* Paginação */}
            <div className="flex items-center justify-between text-sm text-gray-600">
              <span>
                Exibindo {((page.pageNumber - 1) * page.pageSize) + 1}–
                {Math.min(page.pageNumber * page.pageSize, page.totalCount)} de {page.totalCount}
              </span>
              <div className="flex gap-2">
                <button
                  onClick={() => setPage(page.pageNumber - 1)}
                  disabled={page.pageNumber === 1}
                  className="px-3 py-1 rounded border border-gray-300 hover:bg-gray-100 disabled:opacity-40 disabled:cursor-not-allowed transition-colors"
                >
                  Anterior
                </button>
                <button
                  onClick={() => setPage(page.pageNumber + 1)}
                  disabled={page.pageNumber >= page.totalPages}
                  className="px-3 py-1 rounded border border-gray-300 hover:bg-gray-100 disabled:opacity-40 disabled:cursor-not-allowed transition-colors"
                >
                  Próxima
                </button>
              </div>
            </div>
          </>
        )}
      </main>

      {/* Modal de formulário */}
      {formBook !== null && (
        <BookForm
          initial={formBook === 'new' ? undefined : formBook}
          onSubmit={handleSubmit}
          onCancel={() => setFormBook(null)}
        />
      )}

      {/* Modal de confirmação de exclusão */}
      {deleteTarget && (
        <DeleteModal
          bookTitle={deleteTarget.title}
          onConfirm={handleDelete}
          onCancel={() => setDeleteTarget(null)}
        />
      )}

      {/* Toast de feedback */}
      {toast && (
        <Toast message={toast.message} type={toast.type} onClose={() => setToast(null)} />
      )}
    </div>
  );
}
