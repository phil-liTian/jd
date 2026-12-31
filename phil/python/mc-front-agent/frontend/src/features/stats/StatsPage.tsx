import { useSessionList } from '../../api/sessions'
import { useKnowledgeList } from '../../api/knowledge'

interface StatCardProps {
  label: string
  value: string | number
  sub?: string
}

function StatCard({ label, value, sub }: StatCardProps) {
  return (
    <div className="bg-white rounded-xl p-5 shadow-sm">
      <div className="text-[#999] text-xs mb-1">{label}</div>
      <div className="text-2xl font-bold text-[#1a1a1a]">{value}</div>
      {sub && <div className="text-[#bbb] text-[10px] mt-0.5">{sub}</div>}
    </div>
  )
}

export default function StatsPage() {
  const { data: sessionsData } = useSessionList({ page: 1, page_size: 100 })
  const { data: knowledgeData } = useKnowledgeList({ page: 1, page_size: 100 })

  const totalSessions = sessionsData?.total ?? 0

  const hitCount = sessionsData?.items.filter(
    (s) => Array.isArray((s as unknown as { matched_entries: unknown[] }).matched_entries)
      && (s as unknown as { matched_entries: unknown[] }).matched_entries.length > 0,
  ).length ?? 0

  const hitRate = totalSessions > 0 ? Math.round((hitCount / totalSessions) * 100) + '%' : '—'

  // Count per tag
  const tagCounts: Record<string, number> = {}
  knowledgeData?.items.forEach((entry) => {
    entry.tags.forEach((tag) => {
      tagCounts[tag] = (tagCounts[tag] ?? 0) + 1
    })
  })
  const sortedTags = Object.entries(tagCounts).sort((a, b) => b[1] - a[1])
  const maxCount = sortedTags[0]?.[1] ?? 1

  return (
    <div className="p-6">
      <div className="mb-6">
        <h1 className="text-base font-bold text-[#1a1a1a]">数据统计</h1>
        <p className="text-[#999] text-[11px] mt-0.5">知识库与诊断活跃情况</p>
      </div>

      {/* 指标卡片 */}
      <div className="grid grid-cols-3 gap-4 mb-8">
        <StatCard label="总诊断次数" value={totalSessions} sub="由插件发起" />
        <StatCard label="知识库命中率" value={hitRate} sub="RAG 匹配成功" />
        <StatCard label="知识库条目数" value={knowledgeData?.total ?? '—'} sub="已录入经验" />
      </div>

      {/* 标签频次 */}
      {sortedTags.length > 0 && (
        <div className="bg-white rounded-xl p-5 shadow-sm">
          <h2 className="text-sm font-semibold text-[#1a1a1a] mb-4">标签知识覆盖</h2>
          <div className="space-y-3">
            {sortedTags.map(([tag, count]) => (
              <div key={tag} className="flex items-center gap-3">
                <div className="w-12 text-xs text-[#555] text-right flex-shrink-0">{tag}</div>
                <div className="flex-1 bg-[#f5f5f5] rounded-full h-2 overflow-hidden">
                  <div
                    className="h-full bg-[#ff8c42] rounded-full"
                    style={{ width: `${(count / maxCount) * 100}%` }}
                  />
                </div>
                <div className="w-6 text-xs text-[#bbb] flex-shrink-0">{count}</div>
              </div>
            ))}
          </div>
        </div>
      )}
    </div>
  )
}
