import { useEffect, useState } from 'react'
import { Avatar } from '@/components/Avatar'
import { MessageContent } from '@/components/MessageContent'
import { GroupModal } from '@/components/GroupModal'
import { FriendModal } from '@/components/FriendModal'
import {
  getConversations, getFriends, getGroupMessages, getSingleMessages,
} from '@/api'
import type { Conversation, Message } from '@/api/types'

// 桌面版：群组栏 | 会话栏 | 聊天主区 | 成员栏（成员栏此处简化省略，可后接）
export default function DesktopLayout() {
  const [convs, setConvs] = useState<Conversation[]>([])
  const [active, setActive] = useState<Conversation | null>(null)
  const [msgs, setMsgs] = useState<Message[]>([])
  const [groupOpen, setGroupOpen] = useState(false)
  const [friendOpen, setFriendOpen] = useState(false)

  const onGroupCreated = (conv: Conversation) => {
    setConvs((prev) =>
      prev.some((c) => c.type === conv.type && c.id === conv.id) ? prev : [conv, ...prev])
    setActive(conv)
  }

  useEffect(() => {
    getConversations().then((list) => {
      setConvs(list)
      setActive(list[0] ?? null)
    })
    getFriends()
  }, [])

  useEffect(() => {
    if (!active) return
    const p = active.type === 'group'
      ? getGroupMessages(active.id)
      : getSingleMessages(active.id)
    p.then(setMsgs)
  }, [active])

  return (
    <div className="grid h-full text-[#dbdee1]" style={{ gridTemplateColumns: '72px 240px 1fr' }}>
      {/* 群组栏 */}
      <nav className="flex flex-col items-center gap-2 bg-app py-3">
        <div className="flex h-12 w-12 items-center justify-center rounded-2xl bg-brand font-semibold text-white">DM</div>
        <div className="h-0.5 w-8 rounded bg-black/30" />
        <div className="flex h-12 w-12 cursor-pointer items-center justify-center rounded-3xl bg-side hover:rounded-2xl hover:bg-brand hover:text-white">前</div>
        <div onClick={() => setGroupOpen(true)} className="flex h-12 w-12 cursor-pointer items-center justify-center rounded-3xl bg-side text-2xl text-online hover:rounded-2xl hover:bg-online hover:text-white">+</div>
      </nav>

      {/* 会话栏 */}
      <section className="flex flex-col bg-side">
        <div className="flex h-12 items-center justify-between px-4 font-semibold shadow">
          <span>好友 / 会话</span><span onClick={() => setFriendOpen(true)} className="cursor-pointer">＋</span>
        </div>
        <div className="flex-1 overflow-y-auto p-2">
          {convs.map((c) => (
            <div
              key={`${c.type}-${c.id}`}
              onClick={() => setActive(c)}
              className={`flex cursor-pointer items-center gap-2 rounded p-2 ${
                active?.id === c.id && active?.type === c.type ? 'bg-active text-white' : 'text-gray-400 hover:bg-hover hover:text-white'
              }`}
            >
              {c.type === 'group'
                ? <span className="text-gray-500">#</span>
                : <Avatar name={c.name} size={32} round />}
              <span className="truncate">{c.name}</span>
              {c.unread > 0 && <span className="ml-auto rounded-full bg-danger px-1.5 text-xs text-white">{c.unread}</span>}
            </div>
          ))}
        </div>
      </section>

      {/* 聊天主区 */}
      <main className="flex flex-col bg-main">
        <header className="flex h-12 items-center gap-2 px-4 font-semibold shadow">
          {active?.type === 'group' && <span className="text-gray-500">#</span>}
          <span>{active?.name ?? ''}</span>
        </header>
        <div className="flex-1 space-y-4 overflow-y-auto p-4">
          {msgs.map((m) => (
            <div key={m.id} className="flex gap-4">
              <Avatar name={m.senderName} size={40} />
              <div>
                <div className="flex items-baseline gap-2">
                  <span className="font-semibold">{m.senderName}</span>
                  <span className="text-[11px] text-gray-500">{m.createdAt}</span>
                </div>
                <div className="mt-0.5 leading-normal"><MessageContent msg={m} /></div>
              </div>
            </div>
          ))}
        </div>
        <div className="px-4 pb-6">
          <div className="flex items-center rounded-lg bg-input px-4">
            <span className="cursor-pointer p-2 text-xl text-gray-400">＋</span>
            <input className="flex-1 bg-transparent px-2 py-3 text-white outline-none" placeholder={`发消息到 ${active?.name ?? ''}`} />
            <span className="cursor-pointer p-1 text-gray-400">🖼</span>
            <span className="cursor-pointer p-1 text-gray-400">📎</span>
          </div>
        </div>
      </main>

      <GroupModal open={groupOpen} onClose={() => setGroupOpen(false)} onSuccess={onGroupCreated} />
      <FriendModal open={friendOpen} onClose={() => setFriendOpen(false)} />
    </div>
  )
}
