import { useState } from 'react'
import { useKnowledgeList, useTags, useDeleteKnowledge } from '../../api/knowledge'
import type { KnowledgeResponse } from '../../api/types'
import EntryCard from './EntryCard'
import TagBadge from '../../components/TagBadge'
import Pagination from '../../components/Pagination'
import EntryDrawer from './EntryDrawer'
import DocumentList from './DocumentList'

type Tab = 'entries' | 'documents'

export default function KnowledgePage() {
  const [tab, setTab] = useState<Tab>('entries')
  const [q, setQ] = useState('')
  const [activeTag, setActiveTag] = useState('')
  const [page, setPage] = useState(1)
  const [drawerOpen, setDrawerOpen] = useState(false)
  const [editing, setEditing] = useState<KnowledgeResponse | null>(null)

  const { data: tagsData } = useTags()
  const { data, isLoading } = useKnowledgeList({ q, tag: activeTag, page, page_size: 20 })
  const deleteEntry = useDeleteKnowledge()

  const totalPages = data ? Math.ceil(data.total / data.page_size) : 1

  function handleEdit(entry: KnowledgeResponse) {
    setEditing(entry)
    setDrawerOpen(true)
  }

  function handleDelete(id: string) {
    if (confirm('确认删除该条目？')) {
      deleteEntry.mutate(id)
    }
  }

  function handleCreate() {
    setEditing(null)
    setDrawerOpen(true)
  }

  return (
    <div className="flex flex-col h-screen overflow-hidden">
      {/* 页头 */}
      <div className="bg-white px-6 py-4 border-b border-[#eee] flex items-center justify-between flex-shrink-0">
        <div>
          <h1 className="text-base font-bold text-[#1a1a1a]">知识库</h1>
          <p className="text-[#999] text-[11px] mt-0.5">
            {tab === 'entries'
              ? `共 ${data?.total ?? '—'} 条 · 按症状 + 解决方案沉淀经验`
              : '上传 PDF / Word / Markdown / 纯文本，对话时自动检索相关片段'}
          </p>
        </div>
        {tab === 'entries' && (
          <button
            onClick={handleCreate}
            className="bg-gradient-to-br from-[#ff8c42] to-[#ff6b1a] text-white rounded-md px-4 py-1.5 text-xs font-semibold"
          >
            + 新增条目
          </button>
        )}
      </div>

      {/* Tab 切换 */}
      <div className="bg-white px-6 border-b border-[#eee] flex gap-4 flex-shrink-0">
        {([
          { key: 'entries', label: '经验条目' },
          { key: 'documents', label: '文档' },
        ] as const).map((t) => (
          <button
            key={t.key}
            onClick={() => setTab(t.key)}
            className={`py-2.5 text-xs font-semibold border-b-2 transition-colors ${
              tab === t.key
                ? 'border-[#ff8c42] text-[#ff8c42]'
                : 'border-transparent text-[#999] hover:text-[#666]'
            }`}
          >
            {t.label}
          </button>
        ))}
      </div>

      {tab === 'documents' ? (
        <DocumentList />
      ) : (
        <>
          {/* 搜索栏 */}
          <div className="bg-white px-6 py-2.5 border-b border-[#eee] flex-shrink-0">
            <input
              type="text"
              placeholder="搜索症状、原因关键词..."
              value={q}
              onChange={(e) => { setQ(e.target.value); setPage(1) }}
              className="w-full bg-[#f8f8f8] border border-[#e8e8e8] rounded-md px-3 py-1.5 text-xs text-[#333] placeholder:text-[#999] outline-none focus:border-[#ff8c42]"
            />
          </div>

          {/* 标签快捷筛选 */}
          <div className="bg-white px-6 py-2 border-b border-[#eee] flex gap-1.5 flex-wrap flex-shrink-0">
            <TagBadge
              tag={`全部 ${data?.total ?? ''}`}
              active={activeTag === ''}
              onClick={() => { setActiveTag(''); setPage(1) }}
            />
            {tagsData?.tags.map((t) => (
              <TagBadge
                key={t}
                tag={t}
                active={activeTag === t}
                onClick={() => { setActiveTag(activeTag === t ? '' : t); setPage(1) }}
              />
            ))}
          </div>

          {/* 条目列表 */}
          <div className="flex-1 overflow-auto px-6 py-4 flex flex-col gap-2">
            {isLoading && <p className="text-[#999] text-sm">加载中...</p>}
            {data?.items.map((entry) => (
              <EntryCard
                key={entry.id}
                entry={entry}
                onEdit={handleEdit}
                onDelete={handleDelete}
              />
            ))}
            {data && data.items.length === 0 && !isLoading && (
              <p className="text-[#bbb] text-sm text-center mt-8">暂无条目</p>
            )}
            <Pagination page={page} totalPages={totalPages} total={data?.total ?? 0} onPageChange={setPage} />
          </div>
        </>
      )}

      <EntryDrawer
        open={drawerOpen}
        onClose={() => setDrawerOpen(false)}
        entry={editing}
      />
    </div>
  )
}
