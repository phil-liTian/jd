import type { SessionListItem } from '../../api/types'

interface SessionCardProps {
  session: SessionListItem
  onClick: () => void
}

export default function SessionCard({ session, onClick }: SessionCardProps) {
  const diagnosis = typeof session.diagnosis?.diagnosis === 'string'
    ? session.diagnosis.diagnosis
    : ''

  return (
    <button
      type="button"
      onClick={onClick}
      className="w-full bg-white rounded-lg p-4 shadow-sm flex gap-3 items-start text-left hover:shadow-md transition-shadow"
    >
      <div className="w-1 bg-[#e0e0e0] rounded self-stretch flex-shrink-0" />
      <div className="flex-1 min-w-0">
        <div className="font-mono text-xs text-[#555] truncate mb-1">{session.page_url}</div>
        {session.description && (
          <div className="text-xs text-[#333] mb-1 line-clamp-1">{session.description}</div>
        )}
        {diagnosis && (
          <div className="text-xs text-[#888] line-clamp-2">{diagnosis}</div>
        )}
      </div>
      <div className="text-[#bbb] text-[10px] flex-shrink-0 mt-0.5">
        {new Date(session.created_at).toLocaleString('zh-CN', {
          month: '2-digit',
          day: '2-digit',
          hour: '2-digit',
          minute: '2-digit',
        })}
      </div>
    </button>
  )
}
