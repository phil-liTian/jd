import { useState } from 'react'
import { Modal } from './Modal'
import { createGroup, joinGroup } from '@/api'
import type { Conversation } from '@/api/types'

type Tab = 'create' | 'join'

// 群组弹窗：创建 / 加入。成功后把新群作为一条会话回传给父组件。
export function GroupModal({
  open, onClose, onSuccess,
}: {
  open: boolean
  onClose: () => void
  onSuccess: (conv: Conversation) => void
}) {
  const [tab, setTab] = useState<Tab>('create')
  const [name, setName] = useState('')
  const [code, setCode] = useState('')
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState('')

  const reset = () => {
    setName(''); setCode(''); setError(''); setLoading(false); setTab('create')
  }
  const close = () => { reset(); onClose() }

  const submit = async () => {
    setError('')
    if (tab === 'create' && !name.trim()) return setError('请输入群名称')
    if (tab === 'join' && !code.trim()) return setError('请输入邀请码')
    setLoading(true)
    try {
      if (tab === 'create') {
        const g = await createGroup(name.trim())
        onSuccess({ type: 'group', id: g.id, name: g.name, lastMsg: '', lastTime: '', unread: 0 })
      } else {
        await joinGroup(code.trim())
        // 加入接口不返回群信息，用邀请码占位命名，真实后端应重拉会话列表
        onSuccess({ type: 'group', id: Date.now(), name: `群(${code.trim()})`, lastMsg: '', lastTime: '', unread: 0 })
      }
      close()
    } catch (e) {
      setError(e instanceof Error ? e.message : '操作失败')
      setLoading(false)
    }
  }

  const tabCls = (t: Tab) =>
    `flex-1 cursor-pointer pb-2 text-center text-sm font-medium ${
      tab === t ? 'border-b-2 border-brand text-brand' : 'text-gray-400'
    }`

  return (
    <Modal title="群组" open={open} onClose={close}>
      <div className="mb-4 flex border-b border-gray-200">
        <div className={tabCls('create')} onClick={() => setTab('create')}>创建群组</div>
        <div className={tabCls('join')} onClick={() => setTab('join')}>加入群组</div>
      </div>

      {tab === 'create' ? (
        <input
          autoFocus
          value={name}
          onChange={(e) => setName(e.target.value)}
          onKeyDown={(e) => e.key === 'Enter' && submit()}
          placeholder="群名称"
          className="w-full rounded border border-gray-300 px-3 py-2 outline-none focus:border-brand"
        />
      ) : (
        <input
          autoFocus
          value={code}
          onChange={(e) => setCode(e.target.value)}
          onKeyDown={(e) => e.key === 'Enter' && submit()}
          placeholder="邀请码"
          className="w-full rounded border border-gray-300 px-3 py-2 outline-none focus:border-brand"
        />
      )}

      {error && <p className="mt-2 text-sm text-danger">{error}</p>}

      <button
        onClick={submit}
        disabled={loading}
        className="mt-4 w-full rounded bg-brand py-2 font-medium text-white disabled:opacity-60"
      >
        {loading ? '处理中…' : tab === 'create' ? '创建' : '加入'}
      </button>
    </Modal>
  )
}
