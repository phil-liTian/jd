import { useState } from 'react'
import { useSessionList } from '../../api/sessions'
import SessionCard from './SessionCard'
import SessionDetailModal from './SessionDetailModal'
import Pagination from '../../components/Pagination'

export default function SessionsPage() {
  const [page, setPage] = useState(1)
  const [selectedId, setSelectedId] = useState<string | null>(null)

  const { data, isLoading } = useSessionList({ page, page_size: 20 })
  const totalPages = data ? Math.ceil(data.total / data.page_size) : 1

  return (
    <div className="flex flex-col h-screen overflow-hidden">
      {/* 页头 */}
      <div className="bg-white px-6 py-4 border-b border-[#eee] flex-shrink-0">
        <h1 className="text-base font-bold text-[#1a1a1a]">诊断历史</h1>
        <p className="text-[#999] text-[11px] mt-0.5">
          共 {data?.total ?? '—'} 条记录
        </p>
      </div>

      {/* 列表 */}
      <div className="flex-1 overflow-auto px-6 py-4 flex flex-col gap-2">
        {isLoading && <p className="text-[#999] text-sm">加载中...</p>}
        {data?.items.map((s) => (
          <SessionCard key={s.id} session={s} onClick={() => setSelectedId(s.id)} />
        ))}
        {data && data.items.length === 0 && !isLoading && (
          <p className="text-[#bbb] text-sm text-center mt-8">暂无诊断记录</p>
        )}
        <Pagination page={page} totalPages={totalPages} total={data?.total ?? 0} onPageChange={setPage} />
      </div>

      <SessionDetailModal sessionId={selectedId} onClose={() => setSelectedId(null)} />
    </div>
  )
}
