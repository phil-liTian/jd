import { useState } from 'react'
import { Modal } from './Modal'
import { sendFriendRequest } from '@/api'

// 加好友弹窗：输入对方用户 ID + 留言，发起好友申请
export function FriendModal({
  open, onClose,
}: { open: boolean; onClose: () => void }) {
  const [toId, setToId] = useState('')
  const [message, setMessage] = useState('')
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState('')
  const [done, setDone] = useState(false)

  const reset = () => {
    setToId(''); setMessage(''); setError(''); setLoading(false); setDone(false)
  }
  const close = () => { reset(); onClose() }

  const submit = async () => {
    setError('')
    const id = Number(toId.trim())
    if (!id) return setError('请输入对方用户 ID')
    setLoading(true)
    try {
      await sendFriendRequest(id, message.trim())
      setDone(true)
      setLoading(false)
    } catch (e) {
      setError(e instanceof Error ? e.message : '发送失败')
      setLoading(false)
    }
  }

  return (
    <Modal title="添加好友" open={open} onClose={close}>
      {done ? (
        <div className="py-4 text-center">
          <p className="text-online">好友申请已发送</p>
          <button onClick={close} className="mt-4 w-full rounded bg-brand py-2 font-medium text-white">完成</button>
        </div>
      ) : (
        <>
          <input
            autoFocus
            value={toId}
            onChange={(e) => setToId(e.target.value)}
            placeholder="对方用户 ID"
            inputMode="numeric"
            className="w-full rounded border border-gray-300 px-3 py-2 outline-none focus:border-brand"
          />
          <textarea
            value={message}
            onChange={(e) => setMessage(e.target.value)}
            placeholder="留言（可选）"
            rows={2}
            className="mt-3 w-full resize-none rounded border border-gray-300 px-3 py-2 outline-none focus:border-brand"
          />
          {error && <p className="mt-2 text-sm text-danger">{error}</p>}
          <button
            onClick={submit}
            disabled={loading}
            className="mt-4 w-full rounded bg-brand py-2 font-medium text-white disabled:opacity-60"
          >
            {loading ? '发送中…' : '发送申请'}
          </button>
        </>
      )}
    </Modal>
  )
}
