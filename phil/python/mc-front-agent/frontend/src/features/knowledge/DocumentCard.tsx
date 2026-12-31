import type { DocumentOut } from '../../api/types'

interface DocumentCardProps {
  doc: DocumentOut
  onDelete: (id: string) => void
  onPreview: (id: string) => void
}

const STATUS_LABEL: Record<string, { text: string; color: string }> = {
  pending: { text: '处理中', color: 'text-[#999]' },
  ready: { text: '已就绪', color: 'text-[#34a853]' },
  failed: { text: '失败', color: 'text-red-500' },
}

const MIME_LABEL: Record<string, string> = {
  'application/pdf': 'PDF',
  'application/vnd.openxmlformats-officedocument.wordprocessingml.document': 'Word',
  'text/markdown': 'Markdown',
  'text/plain': 'TXT',
}

export default function DocumentCard({ doc, onDelete, onPreview }: DocumentCardProps) {
  const status = STATUS_LABEL[doc.status] ?? { text: doc.status, color: 'text-[#999]' }
  const mimeLabel = MIME_LABEL[doc.mime] ?? doc.mime

  return (
    <div className="bg-white rounded-lg p-4 shadow-sm flex gap-3 items-start">
      <div className="w-1 bg-[#ff8c42] rounded self-stretch flex-shrink-0" />
      <div className="flex-1 min-w-0">
        <div className="flex justify-between items-start mb-1.5">
          <span className="font-semibold text-[#1a1a1a] text-sm truncate" title={doc.filename}>
            📄 {doc.filename}
          </span>
          <span className={`text-xs font-semibold flex-shrink-0 ml-2 ${status.color}`}>
            {status.text}
          </span>
        </div>
        <div className="flex flex-wrap gap-x-4 gap-y-1 text-xs text-[#999]">
          <span>{mimeLabel}</span>
          <span>{doc.chunk_count} 块</span>
          <span>{new Date(doc.created_at).toLocaleDateString('zh-CN')}</span>
        </div>
        {doc.error && (
          <div className="mt-1 text-xs text-red-500 line-clamp-2">{doc.error}</div>
        )}
      </div>
      <div className="flex flex-col items-end gap-1 flex-shrink-0">
        <button
          onClick={() => onPreview(doc.id)}
          className="text-[#ff8c42] text-xs hover:underline"
        >
          预览
        </button>
        <button
          onClick={() => onDelete(doc.id)}
          className="text-[#ddd] text-xs hover:text-red-400 hover:underline"
        >
          删除
        </button>
      </div>
    </div>
  )
}
