import { useRef, useState } from 'react'
import { useDocumentList, useUploadDocument, useDeleteDocument } from '../../api/documents'
import DocumentCard from './DocumentCard'
import DocumentDrawer from './DocumentDrawer'
import Pagination from '../../components/Pagination'

const ACCEPT = '.pdf,.docx,.md,.txt'

export default function DocumentList() {
  const [page, setPage] = useState(1)
  const [previewId, setPreviewId] = useState<string | null>(null)
  const { data, isLoading } = useDocumentList({ page, page_size: 20 })
  const upload = useUploadDocument()
  const del = useDeleteDocument()
  const inputRef = useRef<HTMLInputElement>(null)

  const totalPages = data ? Math.ceil(data.total / data.page_size) : 1

  function onPickFile(e: React.ChangeEvent<HTMLInputElement>) {
    const file = e.target.files?.[0]
    if (!file) return
    upload.mutate(file, {
      onSettled: () => {
        if (inputRef.current) inputRef.current.value = ''
      },
    })
  }

  function onDelete(id: string) {
    if (confirm('确认删除该文档？相关切片将一并移除。')) {
      del.mutate(id)
    }
  }

  return (
    <div className="flex flex-col flex-1 overflow-hidden">
      <div className="bg-white px-6 py-2.5 border-b border-[#eee] flex items-center justify-between flex-shrink-0">
        <p className="text-[#999] text-[11px]">共 {data?.total ?? '—'} 篇文档</p>
        <div className="flex items-center gap-2">
          {upload.isPending && (
            <span className="text-[#999] text-[11px]">上传中…</span>
          )}
          {upload.isError && (
            <span className="text-red-500 text-[11px]">
              {(upload.error as Error).message.slice(0, 60)}
            </span>
          )}
          <input
            ref={inputRef}
            type="file"
            accept={ACCEPT}
            onChange={onPickFile}
            className="hidden"
          />
          <button
            onClick={() => inputRef.current?.click()}
            disabled={upload.isPending}
            className="bg-gradient-to-br from-[#ff8c42] to-[#ff6b1a] text-white rounded-md px-4 py-1.5 text-xs font-semibold disabled:opacity-50"
          >
            📎 上传文档
          </button>
        </div>
      </div>

      <div className="flex-1 overflow-auto px-6 py-4 flex flex-col gap-2">
        {isLoading && <p className="text-[#999] text-sm">加载中...</p>}
        {data?.items.map((d) => (
          <DocumentCard
            key={d.id}
            doc={d}
            onDelete={onDelete}
            onPreview={(id) => setPreviewId(id)}
          />
        ))}
        {data && data.items.length === 0 && !isLoading && (
          <p className="text-[#bbb] text-sm text-center mt-8">暂无文档</p>
        )}
        <Pagination page={page} totalPages={totalPages} total={data?.total ?? 0} onPageChange={setPage} />
      </div>

      <DocumentDrawer
        open={previewId !== null}
        docId={previewId}
        onClose={() => setPreviewId(null)}
      />
    </div>
  )
}
