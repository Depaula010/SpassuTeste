import type { ReadingStatus } from '../types/book';

const styles: Record<ReadingStatus, string> = {
  NotStarted: 'bg-gray-100 text-gray-700',
  Reading:    'bg-blue-100 text-blue-700',
  Completed:  'bg-green-100 text-green-700',
};

const labels: Record<ReadingStatus, string> = {
  NotStarted: 'Não Iniciado',
  Reading:    'Lendo',
  Completed:  'Concluído',
};

export function StatusBadge({ status }: { status: ReadingStatus }) {
  return (
    <span className={`inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium ${styles[status]}`}>
      {labels[status]}
    </span>
  );
}
