import { useState, useEffect } from 'react'
import { useQuery } from '@tanstack/react-query'
import type { KnowledgeResponse } from '../../api/types'
import { useCreateKnowledge, useUpdateKnowledge } from '../../api/knowledge'
import { fetchMe } from '../../api/auth'

interface EntryDrawerProps {
  open: boolean
  onClose: () => void
  entry: KnowledgeResponse | null
}

const EMPTY = { symptom: '', cause: '', solution: '', tags: '' }

export default function EntryDrawer({ open, onClose, entry }: EntryDrawerProps) {
  const [form, setForm] = useState(EMPTY)
  const createMutation = useCreateKnowledge()
  const updateMutation = useUpdateKnowledge()
  const { data: me } = useQuery({
    queryKey: ['auth', 'me'],
    queryFn: fetchMe,
    retry: false,
  })

  useEffect(() => {
    if (entry) {
      setForm({
        symptom: entry.symptom,
        cause: entry.cause,
        solution: entry.solution,
        tags: entry.tags.join(', '),
      })
    } else {
      setForm(EMPTY)
    }
  }, [entry, open])

  if (!open) return null

  const isLoading = createMutation.isPending || updateMutation.isPending

  function set(field: keyof typeof EMPTY, value: string) {
    setForm((prev) => ({ ...prev, [field]: value }))
  }

  async function handleSubmit() {
    const tags = form.tags
      .split(',')
      .map((t) => t.trim())
      .filter(Boolean)

    if (entry) {
      await updateMutation.mutateAsync({ id: entry.id, data: { ...form, tags } })
    } else {
      await createMutation.mutateAsync({ ...form, tags, created_by: me?.username ?? '' })
    }
    onClose()
  }

  return (
    <div className="fixed inset-0 bg-black/40 z-50 flex justify-end">
      <div className="w-[420px] bg-white h-full flex flex-col shadow-xl">
        {/* 标题栏 */}
        <div className="px-6 py-4 border-b border-[#eee] flex items-center justify-between flex-shrink-0">
          <h2 className="font-semibold text-[#1a1a1a]">
            {entry ? '编辑条目' : '新增条目'}
          </h2>
          <button onClick={onClose} className="text-[#999] hover:text-[#555] text-lg">✕</button>
        </div>

        {/* 表单 */}
        <div className="flex-1 overflow-auto px-6 py-5 flex flex-col gap-5">
          {[
            { field: 'symptom', label: '症状描述', placeholder: '症状：如「菜单不展示」', multiline: false },
            { field: 'cause', label: '根本原因', placeholder: '原因：如「权限接口 403，roles 字段为空」', multiline: true },
            { field: 'solution', label: '解决方案', placeholder: '解决方案：分步骤描述', multiline: true },
          ].map(({ field, label, placeholder, multiline }) => (
            <div key={field}>
              <label className="block text-xs font-semibold text-[#555] mb-1.5">{label}</label>
              {multiline ? (
                <textarea
                  rows={3}
                  placeholder={placeholder}
                  value={form[field as keyof typeof EMPTY]}
                  onChange={(e) => set(field as keyof typeof EMPTY, e.target.value)}
                  className="w-full border border-[#e0e0e0] rounded-md px-3 py-2 text-xs text-[#333] placeholder:text-[#bbb] outline-none focus:border-[#ff8c42] resize-none"
                />
              ) : (
                <input
                  type="text"
                  placeholder={placeholder}
                  value={form[field as keyof typeof EMPTY]}
                  onChange={(e) => set(field as keyof typeof EMPTY, e.target.value)}
                  className="w-full border border-[#e0e0e0] rounded-md px-3 py-2 text-xs text-[#333] placeholder:text-[#bbb] outline-none focus:border-[#ff8c42]"
                />
              )}
            </div>
          ))}

          <div>
            <label className="block text-xs font-semibold text-[#555] mb-1.5">
              标签 <span className="font-normal text-[#bbb]">（逗号分隔）</span>
            </label>
            <input
              type="text"
              placeholder="如：菜单, 权限, 接口"
              value={form.tags}
              onChange={(e) => set('tags', e.target.value)}
              className="w-full border border-[#e0e0e0] rounded-md px-3 py-2 text-xs text-[#333] placeholder:text-[#bbb] outline-none focus:border-[#ff8c42]"
            />
          </div>
        </div>

        {/* 按钮区 */}
        <div className="px-6 py-4 border-t border-[#eee] flex gap-3 flex-shrink-0">
          <button
            onClick={onClose}
            className="flex-1 border border-[#e0e0e0] rounded-md py-2 text-xs text-[#555] hover:bg-[#f8f8f8]"
          >
            取消
          </button>
          <button
            onClick={handleSubmit}
            disabled={isLoading || !form.symptom.trim()}
            className="flex-1 bg-gradient-to-br from-[#ff8c42] to-[#ff6b1a] text-white rounded-md py-2 text-xs font-semibold disabled:opacity-50"
          >
            {isLoading ? '保存中...' : '保存'}
          </button>
        </div>
      </div>
    </div>
  )
}
