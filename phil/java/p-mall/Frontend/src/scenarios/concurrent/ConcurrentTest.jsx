import { useState, useRef, useCallback } from 'react'
import { concurrentRequest } from '../../api/test'

function formatTime(ms) {
  if (ms < 1000) return ms + ' ms'
  return (ms / 1000).toFixed(2) + ' s'
}

async function runWithPool(tasks, concurrency, onTaskStart, onTaskDone) {
  let cursor = 0
  const results = new Array(tasks.length)
  const runners = Array.from({ length: Math.min(concurrency, tasks.length) }, async () => {
    while (cursor < tasks.length) {
      const idx = cursor++
      const task = tasks[idx]
      onTaskStart?.(idx)
      const t0 = performance.now()
      try {
        const res = await task()
        results[idx] = { ok: true, data: res, duration: performance.now() - t0 }
      } catch (err) {
        results[idx] = { ok: false, error: err.message, duration: performance.now() - t0 }
      }
      onTaskDone?.(idx, results[idx])
    }
  })
  await Promise.all(runners)
  return results
}

export default function ConcurrentTest() {
  const [totalCount, setTotalCount] = useState(10)
  const [concurrency, setConcurrency] = useState(3)
  const [delay, setDelay] = useState(1000)
  const [running, setRunning] = useState(false)
  const [results, setResults] = useState([])
  const [activeCount, setActiveCount] = useState(0)
  const [summary, setSummary] = useState(null)
  const [logs, setLogs] = useState([])
  const activeRef = useRef(0)

  const log = useCallback((msg) => {
    const time = new Date().toLocaleTimeString()
    setLogs((prev) => [...prev, `[${time}] ${msg}`])
  }, [])

  const runTest = async () => {
    setRunning(true)
    setResults([])
    setSummary(null)
    setLogs([])
    activeRef.current = 0
    setActiveCount(0)
    const tasks = Array.from({ length: totalCount }, (_, i) =>
      () => concurrentRequest(`req-${i + 1}`, delay).then((r) => r.data)
    )
    log(`开始测试：总 ${totalCount} 请求，并发 ${concurrency}，单次 delay ${delay}ms`)

    const startTs = performance.now()
    const initialEstimateSerial = totalCount * delay
    log(`串行预估耗时: ${formatTime(initialEstimateSerial)}`)
    const initialEstimateConcurrent = Math.ceil(totalCount / concurrency) * delay
    log(`并发预估耗时: ${formatTime(initialEstimateConcurrent)}`)

    const newResults = await runWithPool(
      tasks,
      concurrency,
      () => {
        activeRef.current += 1
        setActiveCount(activeRef.current)
      },
      () => {
        activeRef.current -= 1
        setActiveCount(activeRef.current)
      },
    )
    const totalDuration = performance.now() - startTs

    setResults(newResults)
    const okCount = newResults.filter((r) => r.ok).length
    const failCount = newResults.length - okCount
    setSummary({
      totalDuration,
      okCount,
      failCount,
      concurrency,
      totalCount,
      delay,
      speedup: (initialEstimateSerial / totalDuration).toFixed(2),
    })
    log(`测试完成：总耗时 ${formatTime(totalDuration)}，成功 ${okCount}，失败 ${failCount}`)
    setRunning(false)
  }

  return (
    <div style={{ maxWidth: 900, margin: '0 auto', padding: 24, fontFamily: 'sans-serif' }}>
      <h2>并发请求池测试</h2>

      <div style={{ background: '#f5f5f5', padding: 16, borderRadius: 8, marginBottom: 16 }}>
        <div style={{ display: 'flex', gap: 16, flexWrap: 'wrap', alignItems: 'flex-end' }}>
          <label>
            总请求数:
            <input
              type="number"
              min="1"
              max="100"
              value={totalCount}
              onChange={(e) => setTotalCount(Number(e.target.value))}
              disabled={running}
              style={inputStyle}
            />
          </label>
          <label>
            并发数:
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
          <label>
            单次 delay(ms):
            <input
              type="number"
              min="0"
              max="10000"
              value={delay}
              onChange={(e) => setDelay(Number(e.target.value))}
              disabled={running}
              style={inputStyle}
            />
          </label>
          <button onClick={runTest} disabled={running} style={btnStyle}>
            {running ? '运行中...' : '开始测试'}
          </button>
        </div>
        {running && (
          <div style={{ marginTop: 12, color: '#666' }}>
            活跃请求数: <strong style={{ color: '#2196f3' }}>{activeCount}</strong> / {concurrency}
          </div>
        )}
      </div>

      {summary && (
        <div style={{ background: '#e3f2fd', padding: 16, borderRadius: 8, marginBottom: 16 }}>
          <h3 style={{ margin: '0 0 12px' }}>测试结果</h3>
          <div style={{ display: 'grid', gridTemplateColumns: 'repeat(3, 1fr)', gap: 12 }}>
            <div>
              <div style={{ fontSize: 12, color: '#666' }}>总耗时</div>
              <div style={{ fontSize: 20, fontWeight: 'bold' }}>{formatTime(summary.totalDuration)}</div>
            </div>
            <div>
              <div style={{ fontSize: 12, color: '#666' }}>成功 / 失败</div>
              <div style={{ fontSize: 20, fontWeight: 'bold' }}>
                {summary.okCount} / {summary.failCount}
              </div>
            </div>
            <div>
              <div style={{ fontSize: 12, color: '#666' }}>加速比</div>
              <div style={{ fontSize: 20, fontWeight: 'bold', color: '#4caf50' }}>
                {summary.speedup}x
              </div>
            </div>
          </div>
          <div style={{ marginTop: 12, fontSize: 13, color: '#666' }}>
            串行预估: {formatTime(summary.totalCount * summary.delay)} |
            并发预估: {formatTime(Math.ceil(summary.totalCount / summary.concurrency) * summary.delay)}
          </div>
        </div>
      )}

      {results.length > 0 && (
        <div style={{ marginBottom: 16 }}>
          <h3 style={{ margin: '0 0 8px' }}>请求明细</h3>
          <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fill, minmax(180px, 1fr))', gap: 8 }}>
            {results.map((r, i) => (
              <div
                key={i}
                style={{
                  padding: 8,
                  borderRadius: 4,
                  background: r.ok ? '#e8f5e9' : '#ffebee',
                  fontSize: 12,
                  border: `1px solid ${r.ok ? '#4caf50' : '#f44336'}`,
                }}
              >
                <div><strong>#{i + 1}</strong> {r.ok ? '✓' : '✗'}</div>
                {r.ok ? (
                  <>
                    <div>耗时: {formatTime(r.duration)}</div>
                    <div style={{ color: '#666' }}>{r.data.thread}</div>
                  </>
                ) : (
                  <div style={{ color: '#c62828' }}>{r.error}</div>
                )}
              </div>
            ))}
          </div>
        </div>
      )}

      <div style={{ background: '#000', color: '#0f0', padding: 16, borderRadius: 8, fontFamily: 'monospace', fontSize: 12, maxHeight: 200, overflow: 'auto' }}>
        {logs.length === 0 ? <div>等待操作...</div> : logs.map((l, i) => <div key={i}>{l}</div>)}
      </div>

      <div style={{ marginTop: 16, padding: 12, background: '#fff3e0', borderRadius: 8, fontSize: 13 }}>
        <strong>说明：</strong>后端接口 <code>/test/concurrent?delay=1000</code> 会 sleep 指定毫秒后返回。
        并发数为 1 时串行执行，总耗时 ≈ 总请求数 × delay；并发数为 N 时总耗时 ≈ ⌈总数/N⌉ × delay。
        加速比 = 串行预估 / 实际总耗时，越接近并发数说明并发池工作得越好。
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
