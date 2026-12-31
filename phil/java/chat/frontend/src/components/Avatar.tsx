import { avatarColor } from '@/utils'

export function Avatar({
  name, size = 40, round = false, color,
}: { name: string; size?: number; round?: boolean; color?: string }) {
  return (
    <div
      className="flex shrink-0 items-center justify-center font-medium text-white"
      style={{
        width: size, height: size, fontSize: size * 0.4,
        borderRadius: round ? '50%' : size * 0.22,
        background: color ?? avatarColor(name),
      }}
    >
      {name.slice(0, 1)}
    </div>
  )
}
