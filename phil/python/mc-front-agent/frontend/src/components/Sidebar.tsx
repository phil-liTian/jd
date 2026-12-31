import { NavLink, useNavigate } from 'react-router-dom'
import { useQuery } from '@tanstack/react-query'
import { clearToken } from '../lib/auth'
import { fetchMe } from '../api/auth'

const NAV_ITEMS = [
  { to: '/knowledge', icon: '📚', label: '知识库' },
  { to: '/sessions', icon: '🕐', label: '诊断历史' },
  { to: '/stats', icon: '📊', label: '数据统计' },
]

export default function Sidebar() {
  const navigate = useNavigate()
  const { data: me } = useQuery({
    queryKey: ['auth', 'me'],
    queryFn: fetchMe,
    retry: false,
  })

  const onLogout = () => {
    clearToken()
    navigate('/login')
  }

  return (
    <aside className="w-[180px] bg-[#1a1a1a] flex flex-col flex-shrink-0 min-h-screen">
      <div className="px-4 py-4 border-b border-[#2a2a2a]">
        <div className="text-[#ff8c42] font-bold text-base">🔍 诊断助手</div>
        <div className="text-[#444] text-xs mt-0.5">Admin Console</div>
      </div>

      <nav className="flex-1 p-2 flex flex-col gap-0.5 mt-2">
        {NAV_ITEMS.map(({ to, icon, label }) => (
          <NavLink
            key={to}
            to={to}
            className={({ isActive }) =>
              `flex items-center gap-2 rounded-md px-3 py-2 text-sm transition-colors ${
                isActive
                  ? 'bg-[#2d1f0e] text-[#ff8c42] font-semibold'
                  : 'text-[#666] hover:bg-[#242424] hover:text-[#999]'
              }`
            }
          >
            <span className="text-base">{icon}</span>
            <span>{label}</span>
          </NavLink>
        ))}
      </nav>

      {me && (
        <div className="px-3 py-2 border-t border-[#2a2a2a]">
          <div className="text-[#bbb] text-sm font-medium truncate" title={me.username}>
            👤 {me.username}
          </div>
        </div>
      )}

      <div className="p-2">
        <button
          onClick={onLogout}
          className="w-full flex items-center gap-2 rounded-md px-3 py-2 text-sm text-[#666] hover:bg-[#242424] hover:text-[#999]"
        >
          <span className="text-base">🚪</span>
          <span>退出登录</span>
        </button>
      </div>
    </aside>
  )
}
