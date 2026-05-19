import type { Book, ReadingStatus } from '../types/book';
import { StatusBadge } from './StatusBadge';

interface BookTableProps {
  books: Book[];
  onEdit:         (book: Book) => void;
  onDelete:       (book: Book) => void;
  onStatusChange: (book: Book, status: ReadingStatus) => void;
}

const STATUS_OPTIONS: { value: ReadingStatus; label: string }[] = [
  { value: 'NotStarted', label: 'Não Iniciado' },
  { value: 'Reading',    label: 'Lendo'        },
  { value: 'Completed',  label: 'Concluído'    },
];

export function BookTable({ books, onEdit, onDelete, onStatusChange }: BookTableProps) {
  if (books.length === 0) {
    return (
      <div className="text-center py-16 text-gray-400">
        Nenhum livro encontrado. Adicione seu primeiro livro!
      </div>
    );
  }

  return (
    <div className="overflow-x-auto rounded-xl border border-gray-200 shadow-sm">
      <table className="min-w-full divide-y divide-gray-200 text-sm">
        <thead className="bg-gray-50">
          <tr>
            {['Título', 'Autor', 'Gênero', 'Ano', 'Status', 'Ações'].map(h => (
              <th key={h} className="px-4 py-3 text-left text-xs font-semibold text-gray-500 uppercase tracking-wider">
                {h}
              </th>
            ))}
          </tr>
        </thead>
        <tbody className="bg-white divide-y divide-gray-100">
          {books.map(book => (
            <tr key={book.id} className="hover:bg-gray-50 transition-colors">
              <td className="px-4 py-3 font-medium text-gray-900 max-w-xs truncate">{book.title}</td>
              <td className="px-4 py-3 text-gray-600">{book.author}</td>
              <td className="px-4 py-3 text-gray-600">{book.genre}</td>
              <td className="px-4 py-3 text-gray-600">{book.publicationYear}</td>
              <td className="px-4 py-3">
                <div className="flex items-center gap-2">
                  <select
                    value={book.readingStatus}
                    onChange={e => onStatusChange(book, e.target.value as ReadingStatus)}
                    className="text-xs border border-gray-200 rounded px-1 py-0.5 focus:outline-none cursor-pointer bg-white"
                  >
                    {STATUS_OPTIONS.map(({ value, label }) => (
                      <option key={value} value={value}>{label}</option>
                    ))}
                  </select>
                  <StatusBadge status={book.readingStatus} />
                </div>
              </td>
              <td className="px-4 py-3">
                <div className="flex gap-3">
                  <button
                    onClick={() => onEdit(book)}
                    className="text-blue-600 hover:text-blue-800 text-xs font-medium"
                  >
                    Editar
                  </button>
                  <button
                    onClick={() => onDelete(book)}
                    className="text-red-600 hover:text-red-800 text-xs font-medium"
                  >
                    Excluir
                  </button>
                </div>
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}
