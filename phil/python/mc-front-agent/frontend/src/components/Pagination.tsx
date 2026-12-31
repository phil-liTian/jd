interface PaginationProps {
  page: number
  totalPages: number
  total: number
  onPageChange: (page: number) => void
}

export default function Pagination({ page, totalPages, total, onPageChange }: PaginationProps) {
  if (totalPages <= 1) {
    return (
      <div className="flex items-center justify-center mt-2 text-[#bbb] text-[11px]">
        共 {total} 条
      </div>
    )
  }

  // 页码过多时只显示首末页 + 当前页前后各 1 页，其余用省略号
  const visible = new Set<number>(
    [1, totalPages, page, page - 1, page + 1].filter((p) => p >= 1 && p <= totalPages),
  )
  const sorted = [...visible].sort((a, b) => a - b)
  const slots: (number | 'ellipsis')[] = []
  for (let i = 0; i < sorted.length; i++) {
    if (i > 0 && sorted[i] - sorted[i - 1] > 1) slots.push('ellipsis')
    slots.push(sorted[i])
  }

  return (
    <div className="flex items-center justify-center gap-1.5 mt-2">
      <button
        aria-label="previous page"
        disabled={page <= 1}
        onClick={() => onPageChange(page - 1)}
        className="px-2 py-1 text-xs text-[#ccc] disabled:opacity-30"
      >
        ‹
      </button>

      {slots.map((s, idx) =>
        s === 'ellipsis' ? (
          <span key={`e${idx}`} className="px-1 text-[#bbb] text-xs">…</span>
        ) : (
          <button
            key={s}
            onClick={() => onPageChange(s)}
            className={`px-2.5 py-1 rounded text-xs ${
              s === page
                ? 'bg-[#ff8c42] text-white'
                : 'text-[#888] hover:bg-[#f0f0f0]'
            }`}
          >
            {s}
          </button>
        ),
      )}

      <button
        aria-label="next page"
        disabled={page >= totalPages}
        onClick={() => onPageChange(page + 1)}
        className="px-2 py-1 text-xs text-[#888] disabled:opacity-30"
      >
        ›
      </button>
    </div>
  )
}
