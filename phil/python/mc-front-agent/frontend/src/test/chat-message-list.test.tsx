import { describe, it, expect, beforeAll } from 'vitest'
import { render, screen } from '@testing-library/react'
import ChatMessageList from '../features/chat/ChatMessageList'
import type { ChatMessageView } from '../features/chat/ChatMessageList'

beforeAll(() => {
  // jsdom 未实现 scrollIntoView，ChatMessageList 的 useEffect 用到
  if (!Element.prototype.scrollIntoView) {
    Element.prototype.scrollIntoView = () => {}
  }
})

describe('ChatMessageList', () => {
  it('assistant 流式且无内容时显示思考中 + 三个跳动点', () => {
    const messages: ChatMessageView[] = [
      {
        id: 'm1',
        role: 'assistant',
        content: '',
        streaming: true,
        created_at: '2026-08-05T00:00:00Z',
      },
    ]
    render(<ChatMessageList messages={messages} />)
    expect(screen.getByText('思考中')).toBeInTheDocument()
    expect(document.querySelectorAll('.thinking-dots__dot')).toHaveLength(3)
  })

  it('assistant 有内容时不显示思考中占位', () => {
    const messages: ChatMessageView[] = [
      {
        id: 'm2',
        role: 'assistant',
        content: '你好',
        streaming: true,
        created_at: '2026-08-05T00:00:00Z',
      },
    ]
    render(<ChatMessageList messages={messages} />)
    expect(screen.queryByText('思考中')).not.toBeInTheDocument()
    expect(document.querySelectorAll('.thinking-dots__dot')).toHaveLength(0)
  })

  it('user 消息不显示思考中', () => {
    const messages: ChatMessageView[] = [
      {
        id: 'm3',
        role: 'user',
        content: '',
        streaming: true,
        created_at: '2026-08-05T00:00:00Z',
      },
    ]
    render(<ChatMessageList messages={messages} />)
    expect(screen.queryByText('思考中')).not.toBeInTheDocument()
  })
})
