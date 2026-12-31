import type { KnowledgeResponse } from '../../api/types'
import TagBadge from '../../components/TagBadge'

interface EntryCardProps {
  entry: KnowledgeResponse
  onEdit: (entry: KnowledgeResponse) => void
  onDelete: (id: string) => void
}

export default function EntryCard({ entry, onEdit, onDelete }: EntryCardProps) {
  return (
    <div className="bg-white rounded-lg p-4 shadow-sm flex gap-3 items-start">
      <div className="w-1 bg-[#ff8c42] rounded self-stretch flex-shrink-0" />
      <div className="flex-1 min-w-0">
        <div className="flex justify-between items-start mb-1.5">
          <span className="font-semibold text-[#1a1a1a] text-sm">{entry.symptom}</span>
          <div className="flex gap-1 ml-2 flex-shrink-0">
            {entry.tags.map((t) => (
              <TagBadge key={t} tag={t} active={true} />
            ))}
          </div>
        </div>
        <div className="grid grid-cols-2 gap-4 text-xs">
          <div>
            <div className="text-[#ff8c42] font-semibold text-[10px] mb-0.5">原因</div>
            <div className="text-[#555] line-clamp-2">{entry.cause}</div>
          </div>
          <div>
            <div className="text-[#ff8c42] font-semibold text-[10px] mb-0.5">解决方案</div>
            <div className="text-[#555] line-clamp-2">{entry.solution}</div>
          </div>
        </div>
      </div>
      <div className="flex flex-col items-end gap-1 flex-shrink-0">
        <div className="flex gap-2">
          <button
            onClick={() => onEdit(entry)}
            className="text-[#ff8c42] text-xs hover:underline"
          >
            编辑
          </button>
          <button
            onClick={() => onDelete(entry.id)}
            className="text-[#ddd] text-xs hover:text-red-400 hover:underline"
          >
            删除
          </button>
        </div>
        <div className="text-[#bbb] text-[10px]">
          {new Date(entry.updated_at).toLocaleDateString('zh-CN')}
        </div>
        {entry.created_by && (
          <div className="text-[#bbb] text-[10px]">👤 {entry.created_by}</div>
        )}
      </div>
    </div>
  )
}
