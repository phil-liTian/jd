import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { useMutation } from '@tanstack/react-query'
import { Eye, EyeOff } from 'lucide-react'
import { loginRequest } from '../../api/auth'
import { setToken } from '../../lib/auth'

export default function LoginPage() {
  const navigate = useNavigate()
  const [username, setUsername] = useState('')
  const [password, setPassword] = useState('')
  const [showPassword, setShowPassword] = useState(false)
  const [errorMsg, setErrorMsg] = useState('')

  const mutation = useMutation({
    mutationFn: () => loginRequest({ username, password }),
    onSuccess: (data) => {
      setToken(data.access_token)
      navigate('/')
    },
    onError: () => {
      setErrorMsg('用户名或密码错误')
    },
  })

  const onSubmit = (e: React.FormEvent) => {
    e.preventDefault()
    setErrorMsg('')
    mutation.mutate()
  }

  return (
    <div className="flex min-h-screen">
      <aside className="hidden md:flex md:w-1/2 bg-[#1a1a1a] text-white flex-col justify-between p-12">
        <div>
          <div className="text-[#ff8c42] font-bold text-2xl">🔍 前端纠错 Agent</div>
          <div className="text-[#666] text-sm mt-1">Admin Console</div>
        </div>
        <div className="space-y-2">
          <div className="text-xl font-semibold">让前端故障被快速定位与修复</div>
          <div className="text-[#888] text-sm">Diagnosis · Knowledge · Chat</div>
        </div>
        <div className="text-[#444] text-xs">v0.2.0</div>
      </aside>

      <section className="flex-1 flex items-center justify-center p-8 bg-[#f5f5f5]">
        <form onSubmit={onSubmit} className="w-full max-w-sm space-y-5">
          <h1 className="text-2xl font-bold text-[#1a1a1a]">欢迎回来</h1>
          <p className="text-sm text-[#666]">请输入账号登录后台</p>

          <div className="space-y-2">
            <label className="text-xs text-[#444]">用户名</label>
            <input
              type="text"
              placeholder="用户名"
              value={username}
              onChange={(e) => setUsername(e.target.value)}
              className="w-full rounded-md border border-[#ddd] bg-white px-3 py-2 text-sm focus:border-[#ff8c42] focus:outline-none"
            />
          </div>

          <div className="space-y-2">
            <label className="text-xs text-[#444]">密码</label>
            <div className="relative">
              <input
                type={showPassword ? 'text' : 'password'}
                placeholder="密码"
                value={password}
                onChange={(e) => setPassword(e.target.value)}
                className="w-full rounded-md border border-[#ddd] bg-white px-3 py-2 pr-10 text-sm focus:border-[#ff8c42] focus:outline-none"
              />
              <button
                type="button"
                onClick={() => setShowPassword((v) => !v)}
                className="absolute right-2 top-1/2 -translate-y-1/2 text-[#999]"
                aria-label={showPassword ? '隐藏密码' : '显示密码'}
              >
                {showPassword ? <EyeOff size={16} /> : <Eye size={16} />}
              </button>
            </div>
          </div>

          {errorMsg && <div className="text-sm text-red-600">{errorMsg}</div>}

          <button
            type="submit"
            disabled={mutation.isPending}
            className="w-full rounded-md bg-[#ff8c42] px-4 py-2 text-sm font-semibold text-white hover:bg-[#e67a36] disabled:opacity-60"
          >
            {mutation.isPending ? '登录中…' : '登录'}
          </button>
        </form>
      </section>
    </div>
  )
}
