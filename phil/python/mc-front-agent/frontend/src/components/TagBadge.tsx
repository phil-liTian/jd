interface TagBadgeProps {
  tag: string
  active: boolean
  onClick?: () => void
}

export default function TagBadge({ tag, active, onClick }: TagBadgeProps) {
  return (
    <button
      type="button"
      onClick={onClick}
      className={`rounded-full px-3 py-0.5 text-[10px] transition-colors ${
        active
          ? 'bg-[#ff8c42] text-white'
          : 'bg-[#f5f5f5] text-[#888] hover:bg-[#ffe8d4] hover:text-[#ff8c42]'
      }`}
    >
      {tag}
    </button>
  )
}
