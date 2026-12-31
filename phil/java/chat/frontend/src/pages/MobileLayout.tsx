import { useEffect, useState } from 'react'
import { Avatar } from '@/components/Avatar'
import { MessageContent } from '@/components/MessageContent'
import { GroupModal } from '@/components/GroupModal'
import { FriendModal } from '@/components/FriendModal'
import {
  getConversations, getFriends, getGroupMessages, getSingleMessages,
} from '@/api'
import type { Conversation, Friend, Message } from '@/api/types'

type Tab = 'chat' | 'contact' | 'me'

// H5 版：单栏 + 底部 Tab（消息/通讯录/我的），点会话进聊天页
export default function MobileLayout() {
  const [tab, setTab] = useState<Tab>('chat')
  const [convs, setConvs] = useState<Conversation[]>([])
  const [friends, setFriends] = useState<Friend[]>([])
  const [chatting, setChatting] = useState<Conversation | null>(null)
  const [groupOpen, setGroupOpen] = useState(false)
  const [friendOpen, setFriendOpen] = useState(false)

  useEffect(() => {
    getConversations().then(setConvs)
    getFriends().then(setFriends)
  }, [])

  const onGroupCreated = (conv: Conversation) => {
    setConvs((prev) =>
      prev.some((c) => c.type === conv.type && c.id === conv.id) ? prev : [conv, ...prev])
    setTab('chat')
    setChatting(conv)
  }

  // 进入了具体聊天页
  if (chatting) return <ChatPage conv={chatting} onBack={() => setChatting(null)} />

  return (
    <div className="flex h-full flex-col bg-wxbg">
      <header className="flex h-12 items-center justify-center border-b border-gray-200 bg-white text-[17px] font-semibold">
        {tab === 'chat' ? '消息' : tab === 'contact' ? '通讯录' : '我的'}
        {tab !== 'me' && <span onClick={() => setFriendOpen(true)} className="absolute right-4 text-2xl font-normal text-brand">＋</span>}
      </header>

      <div className="flex-1 overflow-y-auto">
        {tab === 'chat' && convs.map((c) => (
          <div key={`${c.type}-${c.id}`} onClick={() => setChatting(c)}
            className="flex cursor-pointer items-center gap-3 border-b border-gray-100 bg-white p-3 active:bg-gray-100">
            <Avatar name={c.name} size={48} round={c.type === 'single'} />
            <div className="min-w-0 flex-1">
              <div className="text-base font-medium">{c.name}</div>
              <div className="truncate text-sm text-gray-400">{c.lastMsg}</div>
            </div>
            <div className="shrink-0 text-right">
              <div className="text-xs text-gray-400">{c.lastTime}</div>
              {c.unread > 0 && <span className="mt-1 inline-block rounded-full bg-danger px-1.5 text-xs text-white">{c.unread}</span>}
            </div>
          </div>
        ))}

        {tab === 'contact' && (
          <>
            <div onClick={() => setFriendOpen(true)} className="flex cursor-pointer items-center gap-3 border-b border-gray-100 bg-white p-3 active:bg-gray-100">
              <div className="flex h-8 w-8 items-center justify-center rounded bg-red-500 text-white">➕</div>新的朋友
            </div>
            <div onClick={() => setGroupOpen(true)} className="flex cursor-pointer items-center gap-3 border-b border-gray-100 bg-white p-3 active:bg-gray-100">
              <div className="flex h-8 w-8 items-center justify-center rounded bg-brand text-white">👥</div>我的群组
            </div>
            <div className="px-4 py-2 text-sm text-gray-400">好友</div>
            {friends.map((f) => (
              <div key={f.id} className="flex items-center gap-3 border-b border-gray-100 bg-white p-3">
                <Avatar name={f.nickname} size={36} round />{f.nickname}
              </div>
            ))}
          </>
        )}

        {tab === 'me' && (
          <>
            <div className="flex items-center gap-3 bg-white p-5">
              <Avatar name="我" size={60} color="#07c160" />
              <div><div className="text-xl font-medium">Phil</div><div className="text-sm text-gray-400">ID: phil#1234</div></div>
            </div>
            <div className="mt-3 border-y border-gray-100 bg-white p-3">⚙️ 设置</div>
          </>
        )}
      </div>

      <nav className="flex h-14 border-t border-gray-200 bg-white">
        {([['chat', '💬', '消息'], ['contact', '👥', '通讯录'], ['me', '👤', '我的']] as const).map(([k, icon, label]) => (
          <div key={k} onClick={() => setTab(k)}
            className={`flex flex-1 flex-col items-center justify-center gap-0.5 text-xs ${tab === k ? 'text-wxgreen' : 'text-gray-400'}`}>
            <span className="text-xl">{icon}</span>{label}
          </div>
        ))}
      </nav>

      <GroupModal open={groupOpen} onClose={() => setGroupOpen(false)} onSuccess={onGroupCreated} />
      <FriendModal open={friendOpen} onClose={() => setFriendOpen(false)} />
    </div>
  )
}

// H5 聊天页
function ChatPage({ conv, onBack }: { conv: Conversation; onBack: () => void }) {
  const [msgs, setMsgs] = useState<Message[]>([])
  useEffect(() => {
    const p = conv.type === 'group' ? getGroupMessages(conv.id) : getSingleMessages(conv.id)
    p.then(setMsgs)
  }, [conv])

  return (
    <div className="flex h-full flex-col bg-wxbg">
      <header className="flex h-12 items-center justify-center border-b border-gray-200 bg-white text-[17px] font-semibold">
        <span onClick={onBack} className="absolute left-4 text-2xl font-normal">‹</span>
        {conv.name}
      </header>
      <div className="flex flex-1 flex-col gap-4 overflow-y-auto p-3">
        {msgs.map((m) => {
          const mine = m.senderId === 1
          return (
            <div key={m.id} className={`flex max-w-[80%] gap-2 ${mine ? 'flex-row-reverse self-end' : ''}`}>
              <Avatar name={m.senderName} size={40} />
              <div className={`rounded-lg p-2.5 text-[15px] leading-normal shadow-sm ${mine ? 'bg-wxbubble' : 'bg-white'}`}>
                <MessageContent msg={m} />
              </div>
            </div>
          )
        })}
      </div>
      <div className="flex items-center gap-2 border-t border-gray-200 bg-white p-2">
        <span className="text-2xl text-gray-400">🎙</span>
        <input className="flex-1 rounded-full border border-gray-200 px-3.5 py-2 text-[15px] outline-none" placeholder="发消息…" />
        <span className="text-2xl text-gray-400">😊</span>
        <span className="text-2xl text-gray-400">＋</span>
      </div>
    </div>
  )
}
