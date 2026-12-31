import { useState, useRef, useEffect, useCallback } from 'react'
import { Card, Button, Input, Space, Tag, Statistic, Row, Col, Alert, Typography, Divider, message } from 'antd'
import { ThunderboltOutlined, ApiOutlined, ReloadOutlined, DisconnectOutlined } from '@ant-design/icons'
import axios from 'axios'

const { Text, Paragraph } = Typography
const { TextArea } = Input

const WS_BASE = `ws://${window.location.host}/ws/`
const HTTP_BASE = '/'

const http = axios.create({ baseURL: HTTP_BASE, timeout: 0 })

function formatTime(ts) {
  const d = new Date(ts)
  return d.toLocaleTimeString() + '.' + String(d.getMilliseconds()).padStart(3, '0')
}

export default function WebSocketDemo() {
  const [userId, setUserId] = useState('user-' + Math.floor(Math.random() * 1000))
  const [targetUserId, setTargetUserId] = useState('user-1')
  const [inputMsg, setInputMsg] = useState('')
  const [broadcastMsg, setBroadcastMsg] = useState('大家好，这是群发消息')
  const [logs, setLogs] = useState([])
  const [connected, setConnected] = useState(false)
  const [reconnectAttempt, setReconnectAttempt] = useState(0)
  const [latency, setLatency] = useState(0)
  const [onlineCount, setOnlineCount] = useState(0)

  const wsRef = useRef(null)
  const reconnectRef = useRef(0)
  const heartbeatRef = useRef(null)
  const heartbeatTimerRef = useRef(null)
  const missedPongsRef = useRef(0)
  const shouldReconnectRef = useRef(true)
  const logRef = useCallback((entry) => {
    setLogs((prev) => [...prev.slice(-200), { ...entry, id: Date.now() + Math.random() }])
  }, [])

  // ============ 心跳 ============
  const startHeartbeat = useCallback(() => {
    if (heartbeatTimerRef.current) clearInterval(heartbeatTimerRef.current)
    missedPongsRef.current = 0
    heartbeatTimerRef.current = setInterval(() => {
      if (!wsRef.current || wsRef.current.readyState !== WebSocket.OPEN) return
      const sentAt = Date.now()
      heartbeatRef.current = sentAt
      wsRef.current.send('ping')
      missedPongsRef.current += 1
      if (missedPongsRef.current >= 3) {
        logRef({ type: 'warn', msg: '连续 3 次未收到 pong，主动断开触发重连' })
        wsRef.current.close()
      }
    }, 10000)
  }, [logRef])

  const stopHeartbeat = useCallback(() => {
    if (heartbeatTimerRef.current) {
      clearInterval(heartbeatTimerRef.current)
      heartbeatTimerRef.current = null
    }
  }, [])

  // ============ 重连 ============
  const connect = useCallback(() => {
    if (wsRef.current) {
      try { wsRef.current.close() } catch (e) {}
    }
    shouldReconnectRef.current = true
    const url = WS_BASE + userId
    logRef({ type: 'info', msg: `连接中: ${url}（第 ${reconnectRef.current + 1} 次）` })
    const ws = new WebSocket(url)
    wsRef.current = ws

    ws.onopen = () => {
      setConnected(true)
      setReconnectAttempt(0)
      reconnectRef.current = 0
      logRef({ type: 'success', msg: `连接已建立` })
      startHeartbeat()
    }

    ws.onmessage = (event) => {
      const raw = event.data
      // 心跳响应
      if (raw === 'pong') {
        missedPongsRef.current = 0
        if (heartbeatRef.current) {
          setLatency(Date.now() - heartbeatRef.current)
          heartbeatRef.current = null
        }
        return
      }
      // 其他消息
      try {
        const msg = JSON.parse(raw)
        if (msg.type === 'connect' || msg.type === 'online' || msg.type === 'offline') {
          if (msg.type === 'online' || msg.type === 'offline') {
            setOnlineCount(msg.data?.onlineCount ?? 0)
          }
          logRef({ type: 'system', msg: `[${msg.type}] ${JSON.stringify(msg.data)}`, raw })
        } else if (msg.type === 'echo') {
          logRef({ type: 'echo', msg: `[echo from ${msg.from}] ${msg.msg}`, raw })
        } else if (msg.type === 'broadcast') {
          logRef({ type: 'broadcast', msg: `[群发] ${msg.message}`, raw })
        } else if (msg.type === 'push') {
          logRef({ type: 'push', msg: `[私信] ${msg.message}`, raw })
        } else {
          logRef({ type: 'unknown', msg: raw, raw })
        }
      } catch (e) {
        logRef({ type: 'text', msg: raw })
      }
    }

    ws.onerror = (e) => {
      logRef({ type: 'error', msg: '连接错误' })
    }

    ws.onclose = () => {
      setConnected(false)
      stopHeartbeat()
      logRef({ type: 'warn', msg: '连接已关闭' })
      if (shouldReconnectRef.current) {
        reconnectRef.current += 1
        const attempt = reconnectRef.current
        setReconnectAttempt(attempt)
        const delay = Math.min(30000, 1000 * Math.pow(2, attempt) + Math.random() * 1000)
        logRef({ type: 'info', msg: `${delay.toFixed(0)}ms 后重连（第 ${attempt + 1} 次）` })
        setTimeout(() => {
          if (shouldReconnectRef.current) connect()
        }, delay)
      }
    }
  }, [userId, logRef, startHeartbeat, stopHeartbeat])

  const disconnect = useCallback(() => {
    shouldReconnectRef.current = false
    stopHeartbeat()
    if (wsRef.current) {
      try { wsRef.current.close() } catch (e) {}
      wsRef.current = null
    }
    setConnected(false)
    logRef({ type: 'info', msg: '已主动断开' })
  }, [logRef, stopHeartbeat])

  // 组件卸载清理
  useEffect(() => {
    return () => {
      shouldReconnectRef.current = false
      stopHeartbeat()
      if (wsRef.current) {
        try { wsRef.current.close() } catch (e) {}
      }
    }
  }, [stopHeartbeat])

  // ============ 发送 ============
  const sendEcho = useCallback(() => {
    if (!wsRef.current || wsRef.current.readyState !== WebSocket.OPEN) {
      message.warning('未连接')
      return
    }
    wsRef.current.send(inputMsg || 'hello')
    logRef({ type: 'sent', msg: `[发送] ${inputMsg || 'hello'}` })
  }, [inputMsg, logRef])

  const sendBroadcast = useCallback(async () => {
    try {
      await http.post('/ws/broadcast', { message: broadcastMsg })
      logRef({ type: 'sent', msg: `[HTTP 群发触发] ${broadcastMsg}` })
    } catch (e) {
      message.error('群发失败: ' + e.message)
    }
  }, [broadcastMsg, logRef])

  const sendToUser = useCallback(async () => {
    try {
      const res = await http.post(`/ws/send?userId=${targetUserId}`, { message: inputMsg })
      logRef({ type: 'sent', msg: `[HTTP 私信触发] to=${targetUserId} msg=${inputMsg} delivered=${res.data?.data?.delivered}` })
    } catch (e) {
      message.error('私信失败: ' + e.message)
    }
  }, [targetUserId, inputMsg, logRef])

  const refreshOnline = useCallback(async () => {
    try {
      const res = await http.get('/ws/online')
      setOnlineCount(res.data?.data?.onlineCount ?? 0)
      logRef({ type: 'info', msg: `在线用户: ${JSON.stringify(res.data?.data?.users)}` })
    } catch (e) {
      message.error('查询失败: ' + e.message)
    }
  }, [logRef])

  return (
    <div style={{ maxWidth: 1100, margin: '0 auto', padding: 24 }}>
      <Card>
        <Row gutter={16} style={{ marginBottom: 16 }}>
          <Col>
            <Statistic
              title="连接状态"
              valueRender={() =>
                connected ? <Tag color="green">已连接</Tag> : <Tag color="red">未连接</Tag>
              }
            />
          </Col>
          <Col><Statistic title="心跳延迟" value={latency} suffix="ms" /></Col>
          <Col><Statistic title="重连次数" value={reconnectAttempt} /></Col>
          <Col><Statistic title="在线人数" value={onlineCount} /></Col>
        </Row>

        <Alert
          type="info"
          showProgress
          style={{ marginBottom: 16 }}
          message="服务端路径: ws://host:8089/ws/{userId}"
          description="多端登录同 userId 会踢下线旧连接。每 10s 心跳一次，连续 3 次未收到 pong 主动断开重连。重连用指数退避（1s → 2s → 4s → ... → 30s 封顶）+ 抖动。"
        />

        <Space style={{ marginBottom: 16, flexWrap: 'wrap' }}>
          <Text>userId:</Text>
          <Input value={userId} onChange={(e) => setUserId(e.target.value)} style={{ width: 180 }} disabled={connected} />
          <Button type="primary" icon={<ThunderboltOutlined />} onClick={connect} disabled={connected}>
            连接
          </Button>
          <Button danger icon={<DisconnectOutlined />} onClick={disconnect} disabled={!connected}>
            断开
          </Button>
          <Button icon={<ReloadOutlined />} onClick={refreshOnline}>
            刷新在线
          </Button>
        </Space>

        <Divider orientation="left">消息收发</Divider>

        <Space direction="vertical" style={{ width: '100%', marginBottom: 16 }}>
          <Space style={{ width: '100%' }}>
            <Text>发送消息（echo 回显）：</Text>
            <Input value={inputMsg} onChange={(e) => setInputMsg(e.target.value)} style={{ width: 320 }} placeholder="输入文本发送给服务端" onPressEnter={sendEcho} />
            <Button onClick={sendEcho} disabled={!connected}>发送</Button>
          </Space>
          <Space style={{ width: '100%' }}>
            <Text>群发消息（HTTP 触发）：</Text>
            <Input value={broadcastMsg} onChange={(e) => setBroadcastMsg(e.target.value)} style={{ width: 320 }} />
            <Button onClick={sendBroadcast} icon={<ApiOutlined />}>群发</Button>
          </Space>
          <Space style={{ width: '100%' }}>
            <Text>私信给用户：</Text>
            <Input value={targetUserId} onChange={(e) => setTargetUserId(e.target.value)} style={{ width: 160 }} placeholder="目标 userId" />
            <Button onClick={sendToUser} disabled={!connected}>发送私信</Button>
          </Space>
        </Space>

        <Divider orientation="left">消息日志</Divider>
        <div
          style={{
            background: '#1e1e1e',
            color: '#d4d4d4',
            padding: 12,
            borderRadius: 4,
            fontFamily: 'ui-monospace, Consolas, monospace',
            fontSize: 12,
            height: 360,
            overflow: 'auto',
          }}
        >
          {logs.length === 0 ? (
            <div style={{ color: '#888' }}>等待消息...</div>
          ) : (
            logs.map((l) => {
              const colorMap = {
                success: '#52c41a',
                info: '#69c0ff',
                warn: '#faad14',
                error: '#ff4d4f',
                sent: '#b37feb',
                system: '#73d13d',
                echo: '#5cdbd3',
                broadcast: '#ff9c6e',
                push: '#ffc53d',
                text: '#d4d4d4',
                unknown: '#888',
              }
              return (
                <div key={l.id} style={{ color: colorMap[l.type] || '#d4d4d4', lineHeight: '20px' }}>
                  <span style={{ color: '#888' }}>[{formatTime(l.id)}]</span>{' '}
                  <span style={{ display: 'inline-block', minWidth: 70, fontWeight: 600 }}>{l.type.toUpperCase()}</span>{' '}
                  {l.msg}
                </div>
              )
            })
          )}
        </div>

        <Paragraph type="secondary" style={{ marginTop: 12, fontSize: 12 }}>
          <strong>测试步骤：</strong>
          1) 点「连接」；2) 在「发送消息」输入文字回车，看 echo；3) 点「群发」打开多 tab 都能收到；
          4) 用两个不同 userId 连接，在 A 输入 B 的 userId 点「发送私信」，B 收到推送；
          5) 关掉服务端，看自动重连（指数退避）；6) 服务端恢复后自动重连成功。
        </Paragraph>
      </Card>
    </div>
  )
}
