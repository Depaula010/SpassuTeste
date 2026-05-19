import { useEffect, useState } from 'react';
import type { Book, BookRequest, ReadingStatus } from '../types/book';

interface BookFormProps {
  initial?: Book;
  onSubmit: (data: BookRequest) => Promise<void>;
  onCancel: () => void;
}

const STATUS_OPTIONS: { value: ReadingStatus; label: string }[] = [
  { value: 'NotStarted', label: 'Não Iniciado' },
  { value: 'Reading',    label: 'Lendo'        },
  { value: 'Completed',  label: 'Concluído'    },
];

export function BookForm({ initial, onSubmit, onCancel }: BookFormProps) {
  const [form, setForm] = useState<BookRequest>({
    title:           initial?.title           ?? '',
    author:          initial?.author          ?? '',
    genre:           initial?.genre           ?? '',
    publicationYear: initial?.publicationYear ?? new Date().getFullYear(),
    readingStatus:   initial?.readingStatus   ?? 'NotStarted',
  });
  const [submitting, setSubmitting] = useState(false);
  const [fieldError, setFieldError] = useState<string | null>(null);

  useEffect(() => {
    if (initial) {
      setForm({
        title:           initial.title,
        author:          initial.author,
        genre:           initial.genre,
        publicationYear: initial.publicationYear,
        readingStatus:   initial.readingStatus,
      });
    }
  }, [initial]);

  const set = <K extends keyof BookRequest>(key: K, value: BookRequest[K]) =>
    setForm(f => ({ ...f, [key]: value }));

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!form.title.trim())  return setFieldError('Título é obrigatório.');
    if (!form.author.trim()) return setFieldError('Autor é obrigatório.');
    if (!form.genre.trim())  return setFieldError('Gênero é obrigatório.');
    setFieldError(null);
    setSubmitting(true);
    try   { await onSubmit(form); }
    finally { setSubmitting(false); }
  };

  const inputClass = 'w-full border border-gray-300 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-400';

  return (
    <div className="fixed inset-0 z-40 flex items-center justify-center bg-black/40 backdrop-blur-sm">
      <form onSubmit={handleSubmit} className="bg-white rounded-xl shadow-xl w-full max-w-lg p-6 space-y-4">
        <h2 className="text-lg font-semibold text-gray-800">
          {initial ? 'Editar Livro' : 'Novo Livro'}
        </h2>

        {fieldError && (
          <p className="text-sm text-red-600 bg-red-50 border border-red-200 rounded-md px-3 py-2">
            {fieldError}
          </p>
        )}

        <div>
          <label className="block text-sm font-medium text-gray-700 mb-1">Título</label>
          <input className={inputClass} value={form.title} onChange={e => set('title', e.target.value)} />
        </div>

        <div>
          <label className="block text-sm font-medium text-gray-700 mb-1">Autor</label>
          <input className={inputClass} value={form.author} onChange={e => set('author', e.target.value)} />
        </div>

        <div>
          <label className="block text-sm font-medium text-gray-700 mb-1">Gênero</label>
          <input className={inputClass} value={form.genre} onChange={e => set('genre', e.target.value)} />
        </div>

        <div>
          <label className="block text-sm font-medium text-gray-700 mb-1">Ano de Publicação</label>
          <input
            type="number"
            className={inputClass}
            value={form.publicationYear}
            onChange={e => set('publicationYear', Number(e.target.value))}
          />
        </div>

        <div>
          <label className="block text-sm font-medium text-gray-700 mb-1">Status de Leitura</label>
          <select
            className={inputClass}
            value={form.readingStatus}
            onChange={e => set('readingStatus', e.target.value as ReadingStatus)}
          >
            {STATUS_OPTIONS.map(({ value, label }) => (
              <option key={value} value={value}>{label}</option>
            ))}
          </select>
        </div>

        <div className="flex justify-end gap-3 pt-2">
          <button
            type="button"
            onClick={onCancel}
            className="px-4 py-2 text-sm rounded-lg border border-gray-300 text-gray-700 hover:bg-gray-50 transition-colors"
          >
            Cancelar
          </button>
          <button
            type="submit"
            disabled={submitting}
            className="px-4 py-2 text-sm rounded-lg bg-blue-600 text-white hover:bg-blue-700 disabled:opacity-50 transition-colors"
          >
            {submitting ? 'Salvando…' : 'Salvar'}
          </button>
        </div>
      </form>
    </div>
  );
}
