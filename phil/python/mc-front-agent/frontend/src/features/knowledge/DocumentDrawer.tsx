import { useEffect, useState } from 'react'
import { useDocument, useUpdateDocument } from '../../api/documents'

interface DocumentDrawerProps {
  open: boolean
  docId: string | null
  onClose: () => void
}

export default function DocumentDrawer({ open, docId, onClose }: DocumentDrawerProps) {
  const { data: doc, isLoading } = useDocument(open ? docId : null)
  const update = useUpdateDocument()
  const [content, setContent] = useState('')
  const [editing, setEditing] = useState(false)

  useEffect(() => {
    if (doc) {
      setContent(doc.content)
      setEditing(false)
    }
  }, [doc?.id])

  if (!open) return null

  const editable = !!doc?.editable
  const dirty = editing && content !== (doc?.content ?? '')

  async function handleSave() {
    if (!doc) return
    await update.mutateAsync({ id: doc.id, content })
    setEditing(false)
  }

  function handleClose() {
    if (dirty && !confirm('有未保存的修改，确定关闭？')) return
    onClose()
  }

  return (
    <div className="fixed inset-0 bg-black/40 z-50 flex items-center justify-center p-6">
      <div className="bg-white w-full max-w-4xl h-[85vh] rounded-lg flex flex-col shadow-xl overflow-hidden">
        <div className="px-6 py-3.5 border-b border-[#eee] flex items-center justify-between flex-shrink-0">
          <div className="min-w-0">
            <h2 className="font-semibold text-[#1a1a1a] text-sm truncate" title={doc?.filename}>
              📄 {doc?.filename ?? '加载中...'}
            </h2>
            {doc && (
              <p className="text-[#999] text-[11px] mt-0.5">
                {doc.chunk_count} 块 · {new Date(doc.created_at).toLocaleString('zh-CN')}
                {editable ? ' · 可编辑' : ' · 只读'}
              </p>
            )}
          </div>
          <div className="flex items-center gap-2 flex-shrink-0">
            {editable && !editing && (
              <button
                onClick={() => setEditing(true)}
                className="border border-[#e0e0e0] rounded-md px-3 py-1.5 text-xs text-[#555] hover:bg-[#f8f8f8]"
              >
                编辑
              </button>
            )}
            {editing && (
              <>
                <button
                  onClick={() => {
                    setContent(doc?.content ?? '')
                    setEditing(false)
                  }}
                  disabled={update.isPending}
                  className="border border-[#e0e0e0] rounded-md px-3 py-1.5 text-xs text-[#555] hover:bg-[#f8f8f8] disabled:opacity-50"
                >
                  取消
                </button>
                <button
                  onClick={handleSave}
                  disabled={update.isPending || !dirty}
                  className="bg-gradient-to-br from-[#ff8c42] to-[#ff6b1a] text-white rounded-md px-4 py-1.5 text-xs font-semibold disabled:opacity-50"
                >
                  {update.isPending ? '保存中...' : '保存'}
                </button>
              </>
            )}
            <button onClick={handleClose} className="text-[#999] hover:text-[#555] text-lg px-2">
              ✕
            </button>
          </div>
        </div>

        {update.isError && (
          <div className="px-6 py-2 bg-red-50 text-red-600 text-xs border-b border-red-100">
            保存失败：{(update.error as Error).message.slice(0, 120)}
          </div>
        )}

        <div className="flex-1 overflow-hidden">
          {isLoading || !doc ? (
            <div className="h-full flex items-center justify-center text-[#999] text-sm">
              加载中...
            </div>
          ) : doc.status === 'failed' ? (
            <div className="h-full flex items-center justify-center text-red-500 text-sm p-6 text-center">
              文档解析失败：{doc.error}
            </div>
          ) : editing ? (
            <textarea
              value={content}
              onChange={(e) => setContent(e.target.value)}
              className="w-full h-full px-6 py-4 text-xs text-[#333] outline-none resize-none font-mono leading-relaxed"
              placeholder="文档内容..."
            />
          ) : (
            <div className="h-full overflow-auto px-6 py-4">
              <pre className="text-xs text-[#333] whitespace-pre-wrap break-words font-mono leading-relaxed">
                {doc.content || '（空文档）'}
              </pre>
            </div>
          )}
        </div>
      </div>
    </div>
  )
}
