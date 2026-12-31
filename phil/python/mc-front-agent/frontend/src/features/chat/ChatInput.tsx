import { useState } from 'react'

interface ChatInputProps {
  disabled: boolean
  onSend: (text: string) => void
}

export default function ChatInput({ disabled, onSend }: ChatInputProps) {
  const [text, setText] = useState('')

  const submit = () => {
    const t = text.trim()
    if (!t || disabled) return
    onSend(t)
    setText('')
  }

  const onKeyDown = (e: React.KeyboardEvent<HTMLTextAreaElement>) => {
    if (e.key === 'Enter' && !e.shiftKey && !e.nativeEvent.isComposing) {
      e.preventDefault()
      submit()
    }
  }

  return (
    <div className="px-6 py-3 border-t border-[#eee] bg-white flex-shrink-0">
      <div className="flex gap-2 items-end">
        <textarea
          value={text}
          onChange={(e) => setText(e.target.value)}
          onKeyDown={onKeyDown}
          disabled={disabled}
          rows={2}
          placeholder="输入消息，Enter 发送，Shift+Enter 换行"
          className="flex-1 resize-y rounded-md border border-[#ddd] px-3 py-2 text-sm focus:outline-none focus:border-[#ff8c42] disabled:bg-[#f5f5f5] max-h-64"
        />
        <button
          onClick={submit}
          disabled={disabled || !text.trim()}
          className="rounded-md bg-[#ff8c42] text-white px-4 py-2 text-sm hover:bg-[#e07535] disabled:bg-[#ccc] disabled:cursor-not-allowed transition-colors"
        >
          发送
        </button>
      </div>
    </div>
  )
}
