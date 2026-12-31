import { useState } from 'react'
import { login, register, wechatQrcode } from '@/api'
import { setToken } from '@/api/auth'

type Tab = 'login' | 'register'

// 登录 / 注册蒙层：半透明遮罩盖在聊天界面之上，登录成功后回调让 App 撤掉蒙层。
export default function AuthOverlay({ onSuccess }: { onSuccess: () => void }) {
  const [tab, setTab] = useState<Tab>('login')
  const [username, setUsername] = useState('')
  const [nickname, setNickname] = useState('')
  const [password, setPassword] = useState('')
  const [code, setCode] = useState('')
  const [qrcode, setQrcode] = useState('')
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState('')
  const [tip, setTip] = useState('')

  const switchTab = (t: Tab) => {
    setTab(t); setError(''); setTip('')
    if (t === 'register' && !qrcode) {
      wechatQrcode().then((r) => setQrcode(r.qrcodeUrl)).catch(() => {})
    }
  }

  const submit = async () => {
    setError(''); setTip('')
    if (!username.trim() || !password.trim()) return setError('请输入用户名和密码')
    if (tab === 'register' && !nickname.trim()) return setError('请输入昵称')
    if (tab === 'register' && !code.trim()) return setError('请输入验证码')
    setLoading(true)
    try {
      if (tab === 'login') {
        const res = await login(username.trim(), password)
        setToken(res.token)
        onSuccess()
      } else {
        await register(username.trim(), nickname.trim(), password, code.trim())
        setTip('注册成功，请登录')
        setTab('login')
        setNickname('')
        setCode('')
        setLoading(false)
      }
    } catch (e) {
      setError(e instanceof Error ? e.message : '操作失败')
      setLoading(false)
    }
  }

  const tabCls = (t: Tab) =>
    `flex-1 cursor-pointer pb-2 text-center font-medium ${
      tab === t ? 'border-b-2 border-brand text-brand' : 'text-gray-400'
    }`

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/50 backdrop-blur-sm">
      <div className="w-[90%] max-w-sm rounded-lg bg-white p-6 text-gray-800 shadow-xl">
        <h1 className="mb-6 text-center text-2xl font-bold text-brand">Chat</h1>

        <div className="mb-5 flex border-b border-gray-200">
          <div className={tabCls('login')} onClick={() => switchTab('login')}>登录</div>
          <div className={tabCls('register')} onClick={() => switchTab('register')}>注册</div>
        </div>

        <input
          value={username}
          onChange={(e) => setUsername(e.target.value)}
          placeholder="用户名"
          className="w-full rounded border border-gray-300 px-3 py-2 outline-none focus:border-brand"
        />
        {tab === 'register' && (
          <input
            value={nickname}
            onChange={(e) => setNickname(e.target.value)}
            placeholder="昵称"
            className="mt-3 w-full rounded border border-gray-300 px-3 py-2 outline-none focus:border-brand"
          />
        )}
        {tab === 'register' && (
          <div className="mt-3 flex flex-col items-center rounded border border-gray-200 bg-gray-50 py-3">
            {qrcode
              ? <img src={qrcode} alt="公众号二维码" className="h-32 w-32" />
              : <div className="flex h-32 w-32 items-center justify-center text-sm text-gray-400">加载中…</div>}
            <p className="mt-2 text-xs text-gray-500">扫码关注公众号，回复获取验证码</p>
          </div>
        )}
        {tab === 'register' && (
          <input
            value={code}
            onChange={(e) => setCode(e.target.value)}
            placeholder="验证码"
            className="mt-3 w-full rounded border border-gray-300 px-3 py-2 outline-none focus:border-brand"
          />
        )}
        <input
          type="password"
          value={password}
          onChange={(e) => setPassword(e.target.value)}
          onKeyDown={(e) => e.key === 'Enter' && submit()}
          placeholder="密码"
          className="mt-3 w-full rounded border border-gray-300 px-3 py-2 outline-none focus:border-brand"
        />

        {error && <p className="mt-3 text-sm text-danger">{error}</p>}
        {tip && <p className="mt-3 text-sm text-online">{tip}</p>}

        <button
          onClick={submit}
          disabled={loading}
          className="mt-5 w-full rounded bg-brand py-2.5 font-medium text-white disabled:opacity-60"
        >
          {loading ? '处理中…' : tab === 'login' ? '登录' : '注册'}
        </button>
      </div>
    </div>
  )
}
