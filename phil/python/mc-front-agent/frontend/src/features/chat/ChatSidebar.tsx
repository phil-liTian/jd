import { useSessionList, useDeleteSession } from '../../api/sessions'
import { useMallCooAccount } from '../../api/mallcoo'
import { MALLCOO_BASE_URL } from '../../lib/api'
import type { SessionListItem } from '../../api/types'

interface ChatSidebarProps {
  currentId: string | null
  onSelect: (id: string) => void
  onNew: () => void
  onDeletedCurrent: () => void
}

export default function ChatSidebar({ currentId, onSelect, onNew, onDeletedCurrent }: ChatSidebarProps) {
  const { data, isLoading } = useSessionList({ page: 1, page_size: 50 })
  const deleteSession = useDeleteSession()
  const { data: _account, isLoading: accountLoading } = useMallCooAccount()
  const account = _account?.d || {}
  if ( _account?.m === 1001 ) {
    location.href = `${MALLCOO_BASE_URL}/a/passport/login?callbackUrl=${encodeURIComponent(location.href)}`;
  }

  const items =
    data?.items.filter(
      (s) => s.page_url === 'chat' || Object.keys(s.diagnosis ?? {}).length === 0,
    ) ?? []

  const onDelete = (e: React.MouseEvent, id: string) => {
    e.stopPropagation()
    if (!window.confirm('确认删除该会话？')) return
    deleteSession.mutate(id, {
      onSuccess: () => {
        if (id === currentId) onDeletedCurrent()
      },
    })
  }

  return (
    <aside className="w-[240px] bg-[#1a1a1a] flex flex-col flex-shrink-0 h-screen">
      <div className="px-4 py-4 border-b border-[#2a2a2a]">
        <div className="text-[#ff8c42] font-bold text-base">🔍 诊断助手</div>
        <div className="text-[#444] text-xs mt-0.5">Chat</div>
      </div>

      <div className="p-2">
        <button
          onClick={onNew}
          className="w-full flex items-center justify-center gap-2 rounded-md px-3 py-2 text-sm bg-[#ff8c42] text-white hover:bg-[#e07535] transition-colors"
        >
          <span>＋</span>
          <span>新会话</span>
        </button>
      </div>

      <nav className="flex-1 overflow-auto px-2 pb-2 flex flex-col gap-0.5">
        {isLoading && <p className="text-[#666] text-sm px-2 py-4">加载中...</p>}
        {!isLoading && items.length === 0 && (
          <p className="text-[#555] text-sm px-2 py-4 text-center">暂无历史会话</p>
        )}
        {items.map((s) => (
          <SessionEntry
            key={s.id}
            session={s}
            active={s.id === currentId}
            onClick={() => onSelect(s.id)}
            onDelete={(e) => onDelete(e, s.id)}
          />
        ))}
      </nav>

      {/* 左下角用户信息 */}
      <div className="px-3 py-3 border-t border-[#2a2a2a]">
        {accountLoading ? (
          <div className="flex items-center gap-2">
            <div className="w-8 h-8 rounded-full bg-[#2a2a2a] animate-pulse flex-shrink-0" />
            <div className="flex-1 space-y-1">
              <div className="h-3 bg-[#2a2a2a] rounded animate-pulse w-3/4" />
              <div className="h-2.5 bg-[#2a2a2a] rounded animate-pulse w-1/2" />
            </div>
          </div>
        ) : account ? (
          <div className="flex items-center gap-2 min-w-0">
            <div className="w-8 h-8 rounded-full bg-[#ff8c42] flex items-center justify-center text-white text-xs font-bold flex-shrink-0 overflow-hidden">
              {account.avatar ? (
                <img src={account.avatar} alt="avatar" className="w-full h-full object-cover" />
              ) : (
                (account.RealName || '?').charAt(0).toUpperCase()
              )}
            </div>
            <div className="min-w-0 flex-1">
              <div className="text-[#ccc] text-sm truncate leading-tight">
                {account.RealName || '未知用户'}
              </div>
              {account.mobile && account.RealName && (
                <div className="text-[#555] text-xs truncate">{account.mobile}</div>
              )}
            </div>
          </div>
        ) : (
          <div className="text-[#444] text-xs text-center">未获取到用户信息</div>
        )}
      </div>
    </aside>
  )
}

function SessionEntry({
  session,
  active,
  onClick,
  onDelete,
}: {
  session: SessionListItem
  active: boolean
  onClick: () => void
  onDelete: (e: React.MouseEvent) => void
}) {
  const title = session.description || '新对话'
  const time = new Date(session.created_at).toLocaleString('zh-CN', {
    month: '2-digit',
    day: '2-digit',
    hour: '2-digit',
    minute: '2-digit',
  })
  return (
    <div
      role="button"
      tabIndex={0}
      onClick={onClick}
      className={`group rounded-md px-3 py-2 text-sm cursor-pointer transition-colors ${
        active ? 'bg-[#2d1f0e] text-[#ff8c42]' : 'text-[#999] hover:bg-[#242424] hover:text-[#ccc]'
      }`}
    >
      <div className="flex items-center justify-between gap-2">
        <div className="truncate flex-1">{title}</div>
        <button
          type="button"
          onClick={onDelete}
          className="opacity-0 group-hover:opacity-100 text-[#666] hover:text-[#ff8c42] text-sm flex-shrink-0"
          title="删除"
        >
          ✕
        </button>
      </div>
      <div className={`text-xs mt-0.5 ${active ? 'text-[#7a5a3a]' : 'text-[#555]'}`}>{time}</div>
    </div>
  )
}
