import { useState, useCallback } from 'react'
import {
  createOrderNoIdempotent,
  applyIdempotentToken,
  submitOrderWithToken,
  resetOrders,
} from '../../api/test'

function formatTime() {
  return new Date().toLocaleTimeString()
}

export default function IdempotentTest() {
  const [businessKey, setBusinessKey] = useState('order-2026-001')
  const [concurrency, setConcurrency] = useState(5)
  const [logs, setLogs] = useState([])
  const [running, setRunning] = useState(false)
  const [results, setResults] = useState([])

  const log = useCallback((msg) => {
    setLogs((prev) => [...prev, `[${formatTime()}] ${msg}`])
  }, [])

  const reset = async () => {
    try {
      await resetOrders()
      setResults([])
      setLogs([])
      log('已清空服务端 token / 业务键存储')
    } catch (err) {
      log(`清空失败: ${err.message}`)
    }
  }

  const runNoIdempotent = async () => {
    setRunning(true)
    setResults([])
    log(`=== 无幂等：并发 ${concurrency} 次，businessKey=${businessKey} ===`)
    const tasks = Array.from({ length: concurrency }, (_, i) =>
      createOrderNoIdempotent(businessKey)
        .then((r) => ({ idx: i + 1, ok: true, data: r.data }))
        .catch((err) => ({ idx: i + 1, ok: false, error: err.response?.data?.message || err.message }))
    )
    const t0 = performance.now()
    const res = await Promise.all(tasks)
    const total = performance.now() - t0
    setResults(res)
    const orderIds = res.filter((r) => r.ok).map((r) => r.data.orderId)
    log(`完成：生成 ${orderIds.length} 个订单，耗时 ${total.toFixed(0)}ms`)
    log(`订单号: ${orderIds.join(', ')}`)
    log(`结论: 同一 businessKey 被创建了 ${orderIds.length} 个订单 → 重复创建`)
    setRunning(false)
  }

  const runWithIdempotent = async () => {
    setRunning(true)
    setResults([])
    log(`=== 带幂等：先申请 token，再并发 ${concurrency} 次提交 ===`)
    try {
      const tokenRes = await applyIdempotentToken(businessKey)
      const token = tokenRes.data.token
      log(`申请 token 成功: ${token}（TTL ${tokenRes.data.ttlMs}ms）`)
      const tasks = Array.from({ length: concurrency }, (_, i) =>
        submitOrderWithToken(token, { businessKey })
          .then((r) => ({ idx: i + 1, ok: true, data: r.data }))
          .catch((err) => ({ idx: i + 1, ok: false, error: err.response?.data?.message || err.message }))
      )
      const t0 = performance.now()
      const res = await Promise.all(tasks)
      const total = performance.now() - t0
      setResults(res)
      const success = res.filter((r) => r.ok)
      const firstCount = success.filter((r) => r.data.first).length
      const dupCount = success.length - firstCount
      const orderIds = [...new Set(success.map((r) => r.data.orderId))]
      log(`完成：${success.length} 成功，${firstCount} 首次，${dupCount} 重复`)
      log(`唯一订单号: ${orderIds.join(', ')}`)
      log(`结论: ${firstCount} 个首次创建 + ${dupCount} 个被去重 → 实际只生成 ${orderIds.length} 个订单`)
      log(`总耗时 ${total.toFixed(0)}ms`)
    } catch (err) {
      log(`错误: ${err.message}`)
    }
    setRunning(false)
  }

  const runBusinessKeyOnly = async () => {
    setRunning(true)
    setResults([])
    log(`=== 业务键幂等：每个请求用不同 token，相同 businessKey=${businessKey} ===`)
    try {
      const tokens = []
      for (let i = 0; i < concurrency; i++) {
        const tr = await applyIdempotentToken(businessKey)
        tokens.push(tr.data.token)
      }
      log(`申请了 ${tokens.length} 个 token（相同 businessKey）`)
      const tasks = tokens.map((token, i) =>
        submitOrderWithToken(token, { businessKey })
          .then((r) => ({ idx: i + 1, ok: true, data: r.data }))
          .catch((err) => ({ idx: i + 1, ok: false, error: err.response?.data?.message || err.message }))
      )
      const t0 = performance.now()
      const res = await Promise.all(tasks)
      const total = performance.now() - t0
      setResults(res)
      const success = res.filter((r) => r.ok)
      const firstCount = success.filter((r) => r.data.first).length
      const dupCount = success.length - firstCount
      const orderIds = [...new Set(success.map((r) => r.data.orderId))]
      log(`完成：${firstCount} 首次，${dupCount} 重复`)
      log(`唯一订单号: ${orderIds.join(', ')}`)
      log(`结论: 即使 token 不同，businessKey 相同也被去重 → 业务键幂等生效`)
      log(`总耗时 ${total.toFixed(0)}ms`)
    } catch (err) {
      log(`错误: ${err.message}`)
    }
    setRunning(false)
  }

  return (
    <div style={{ maxWidth: 900, margin: '0 auto', padding: 24, fontFamily: 'sans-serif' }}>
      <h2>幂等方案测试</h2>

      <div style={{ background: '#f5f5f5', padding: 16, borderRadius: 8, marginBottom: 16 }}>
        <div style={{ display: 'flex', gap: 16, flexWrap: 'wrap', alignItems: 'flex-end' }}>
          <label>
            businessKey:
            <input
              type="text"
              value={businessKey}
              onChange={(e) => setBusinessKey(e.target.value)}
              disabled={running}
              style={{ ...inputStyle, width: 200 }}
            />
          </label>
          <label>
            并发请求数:
            <input
              type="number"
              min="1"
              max="20"
              value={concurrency}
              onChange={(e) => setConcurrency(Number(e.target.value))}
              disabled={running}
              style={inputStyle}
            />
          </label>
          <button onClick={reset} disabled={running} style={btnStyle}>
            重置存储
          </button>
        </div>
      </div>

      <div style={{ display: 'flex', gap: 8, marginBottom: 16, flexWrap: 'wrap' }}>
        <button
          onClick={runNoIdempotent}
          disabled={running}
          style={{ ...btnStyle, background: '#f44336' }}
        >
          1. 无幂等（对照组）
        </button>
        <button
          onClick={runWithIdempotent}
          disabled={running}
          style={{ ...btnStyle, background: '#4caf50' }}
        >
          2. Token 幂等
        </button>
        <button
          onClick={runBusinessKeyOnly}
          disabled={running}
          style={{ ...btnStyle, background: '#2196f3' }}
        >
          3. 业务键幂等
        </button>
      </div>

      {results.length > 0 && (
        <div style={{ marginBottom: 16 }}>
          <h3 style={{ margin: '0 0 8px' }}>请求结果</h3>
          <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fill, minmax(240px, 1fr))', gap: 8 }}>
            {results.map((r) => (
              <div
                key={r.idx}
                style={{
                  padding: 8,
                  borderRadius: 4,
                  background: r.ok ? (r.data.first ? '#e8f5e9' : '#fff3e0') : '#ffebee',
                  fontSize: 12,
                  border: `1px solid ${r.ok ? (r.data.first ? '#4caf50' : '#ff9800') : '#f44336'}`,
                }}
              >
                <div><strong>#{r.idx}</strong> {r.ok ? (r.data.first ? '首次' : '去重') : '失败'}</div>
                {r.ok ? (
                  <>
                    <div>orderId: {r.data.orderId}</div>
                    <div style={{ color: '#666' }}>{r.data.reason || 'created'}</div>
                  </>
                ) : (
                  <div style={{ color: '#c62828' }}>{r.error}</div>
                )}
              </div>
            ))}
          </div>
        </div>
      )}

      <div style={{ background: '#000', color: '#0f0', padding: 16, borderRadius: 8, fontFamily: 'monospace', fontSize: 12, maxHeight: 250, overflow: 'auto', whiteSpace: 'pre-wrap' }}>
        {logs.length === 0 ? <div>等待操作...</div> : logs.map((l, i) => <div key={i}>{l}</div>)}
      </div>

      <div style={{ marginTop: 16, padding: 12, background: '#fff3e0', borderRadius: 8, fontSize: 13, lineHeight: 1.6 }}>
        <strong>三种方案对比：</strong><br />
        1. <strong>无幂等</strong>：每次请求都创建新订单，并发 N 次生成 N 个订单（重复创建）<br />
        2. <strong>Token 幂等</strong>：同一 token 复用结果，N 次请求只生成 1 个订单（防御重复提交）<br />
        3. <strong>业务键幂等</strong>：不同 token 但相同 businessKey 也去重，N 次请求只生成 1 个订单（防外部系统重试）
      </div>
    </div>
  )
}

const inputStyle = {
  marginLeft: 8,
  padding: '6px 8px',
  border: '1px solid #ccc',
  borderRadius: 4,
  width: 80,
}

const btnStyle = {
  padding: '8px 16px',
  border: 'none',
  borderRadius: 4,
  background: '#2196f3',
  color: 'white',
  cursor: 'pointer',
}
