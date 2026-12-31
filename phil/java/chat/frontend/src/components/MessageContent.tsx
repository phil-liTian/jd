import type { Message } from '@/api/types'
import { humanSize } from '@/utils'

// 渲染一条消息的正文（文本/图片/文件），桌面与 H5 共用
export function MessageContent({ msg }: { msg: Message }) {
  if (msg.type === 2 && msg.attachments?.[0]) {
    return (
      <img
        src={msg.attachments[0].fileUrl}
        alt=""
        className="block max-w-[220px] rounded-md"
      />
    )
  }
  if (msg.type === 3 && msg.attachments?.[0]) {
    const f = msg.attachments[0]
    return (
      <div className="flex min-w-[200px] items-center gap-3">
        <div className="flex h-9 w-9 shrink-0 items-center justify-center rounded bg-brand text-[11px] font-semibold text-white">
          {(f.fileName.split('.').pop() || 'FILE').toUpperCase().slice(0, 4)}
        </div>
        <div className="min-w-0">
          <div className="truncate text-sm font-medium text-sky-500">{f.fileName}</div>
          <div className="text-xs text-gray-400">{humanSize(f.fileSize)}</div>
        </div>
      </div>
    )
  }
  return <span className="whitespace-pre-wrap break-words">{msg.content}</span>
}
