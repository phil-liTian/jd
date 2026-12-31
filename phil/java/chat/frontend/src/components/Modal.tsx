import { useEffect, type ReactNode } from 'react'

// 轻量弹窗：遮罩 + 居中卡片，支持 ESC / 点遮罩关闭
export function Modal({
  title, open, onClose, children,
}: { title: string; open: boolean; onClose: () => void; children: ReactNode }) {
  useEffect(() => {
    if (!open) return
    const onKey = (e: KeyboardEvent) => e.key === 'Escape' && onClose()
    document.addEventListener('keydown', onKey)
    return () => document.removeEventListener('keydown', onKey)
  }, [open, onClose])

  if (!open) return null

  return (
    <div
      className="fixed inset-0 z-50 flex items-center justify-center bg-black/50"
      onClick={onClose}
    >
      <div
        className="w-[90%] max-w-sm rounded-lg bg-white p-5 text-gray-800 shadow-xl"
        onClick={(e) => e.stopPropagation()}
      >
        <div className="mb-4 flex items-center justify-between">
          <h3 className="text-lg font-semibold">{title}</h3>
          <span onClick={onClose} className="cursor-pointer text-2xl leading-none text-gray-400 hover:text-gray-600">×</span>
        </div>
        {children}
      </div>
    </div>
  )
}
