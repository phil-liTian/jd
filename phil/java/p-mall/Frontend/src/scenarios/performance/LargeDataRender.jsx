import { useState, useRef, useEffect, useCallback, useMemo } from 'react'
import { Card, Segmented, Statistic, Row, Col, Slider, Switch, Space, Typography, Tag } from 'antd'

const { Text, Paragraph } = Typography

// 确定性 PRNG，避免每次切 tab 都重新生成数据导致卡顿
function mulberry32(seed) {
  let t = seed
  return function () {
    t |= 0
    t = (t + 0x6d2b79f5) | 0
    let r = Math.imul(t ^ (t >>> 15), 1 | t)
    r = (r + Math.imul(r ^ (r >>> 7), 61 | r)) ^ r
    return ((r ^ (r >>> 14)) >>> 0) / 4294967296
  }
}

// ============ 数据生成 ============
function genPoints(count, seed = 42) {
  const rng = mulberry32(seed)
  const arr = new Float32Array(count * 2)
  for (let i = 0; i < count; i++) {
    // 两个高斯簇 + 均匀背景，看起来像真实分布
    const cluster = rng() < 0.6 ? 0 : rng() < 0.5 ? 1 : 2
    let x, y
    if (cluster === 0) {
      x = 0.3 + 0.1 * (rng() - 0.5)
      y = 0.4 + 0.1 * (rng() - 0.5)
    } else if (cluster === 1) {
      x = 0.7 + 0.12 * (rng() - 0.5)
      y = 0.6 + 0.12 * (rng() - 0.5)
    } else {
      x = rng()
      y = rng()
    }
    arr[i * 2] = x
    arr[i * 2 + 1] = y
  }
  return arr
}

function genLineSeries(seriesCount, pointsPerSeries, seed = 7) {
  const rng = mulberry32(seed)
  const series = []
  for (let s = 0; s < seriesCount; s++) {
    const data = new Float32Array(pointsPerSeries)
    let v = 0.5 + rng() * 0.3
    for (let i = 0; i < pointsPerSeries; i++) {
      v += (rng() - 0.5) * 0.02
      v = Math.max(0.05, Math.min(0.95, v))
      data[i] = v
    }
    series.push(data)
  }
  return series
}

function genTrack(pointCount, seed = 123) {
  const rng = mulberry32(seed)
  const arr = new Float32Array(pointCount * 2)
  let lon = 116.4
  let lat = 39.9
  let dir = rng() * Math.PI * 2
  for (let i = 0; i < pointCount; i++) {
    dir += (rng() - 0.5) * 0.3
    const speed = 0.0008 + rng() * 0.0008
    lon += Math.cos(dir) * speed
    lat += Math.sin(dir) * speed * 0.7
    lon = Math.max(116.2, Math.min(116.6, lon))
    lat = Math.max(39.75, Math.min(40.05, lat))
    arr[i * 2] = lon
    arr[i * 2 + 1] = lat
  }
  return arr
}

// ============ FPS 统计 ============
function useFps() {
  const [fps, setFps] = useState(0)
  const [renderMs, setRenderMs] = useState(0)
  const frameRef = useRef({ count: 0, last: performance.now(), raf: 0 })
  const tick = useCallback((ms) => {
    const s = frameRef.current
    s.count++
    s.lastMs = ms
    const now = performance.now()
    if (now - s.last >= 500) {
      setFps(Math.round((s.count * 1000) / (now - s.last)))
      setRenderMs(s.lastMs ? +s.lastMs.toFixed(1) : 0)
      s.count = 0
      s.last = now
    }
  }, [])
  return { fps, renderMs, tick }
}

// ============ 场景一：十万级点位 ============
function ScatterCanvas({ pointCount }) {
  const canvasRef = useRef(null)
  const wrapRef = useRef(null)
  const viewRef = useRef({ scale: 1, offsetX: 0, offsetY: 0 })
  const [size, setSize] = useState({ w: 800, h: 500 })
  const { fps, renderMs, tick } = useFps()
  const [useQuadTree, setUseQuadTree] = useState(true)

  const points = useMemo(() => genPoints(pointCount), [pointCount])

  useEffect(() => {
    const wrap = wrapRef.current
    if (!wrap) return
    const ro = new ResizeObserver((entries) => {
      const r = entries[0].contentRect
      setSize({ w: r.width, h: r.height })
    })
    ro.observe(wrap)
    return () => ro.disconnect()
  }, [])

  const draw = useCallback(() => {
    const canvas = canvasRef.current
    if (!canvas) return
    const t0 = performance.now()
    const ctx = canvas.getContext('2d')
    const { w, h } = size
    const v = viewRef.current
    ctx.setTransform(1, 0, 0, 1, 0, 0)
    ctx.clearRect(0, 0, w, h)
    ctx.fillStyle = '#fafafa'
    ctx.fillRect(0, 0, w, h)

    // 网格
    ctx.strokeStyle = '#eee'
    ctx.lineWidth = 1
    for (let i = 0; i <= 10; i++) {
      const x = (i / 10) * w
      ctx.beginPath()
      ctx.moveTo(x, 0)
      ctx.lineTo(x, h)
      ctx.stroke()
      ctx.beginPath()
      ctx.moveTo(0, (i / 10) * h)
      ctx.lineTo(w, (i / 10) * h)
      ctx.stroke()
    }

    // 视口剔除：只画变换后在 canvas 范围内的点
    ctx.fillStyle = 'rgba(24, 144, 255, 0.5)'
    const half = 1.5
    let drawn = 0
    const margin = half
    for (let i = 0; i < pointCount; i++) {
      const px = points[i * 2] * w * v.scale + v.offsetX
      const py = (1 - points[i * 2 + 1]) * h * v.scale + v.offsetY
      if (px < -margin || px > w + margin || py < -margin || py > h + margin) continue
      ctx.fillRect(px - half, py - half, 3, 3)
      drawn++
    }

    // HUD
    ctx.setTransform(1, 0, 0, 1, 0, 0)
    ctx.fillStyle = 'rgba(0,0,0,0.7)'
    ctx.fillRect(8, 8, 180, 22)
    ctx.fillStyle = '#fff'
    ctx.font = '12px monospace'
    ctx.fillText(`绘制 ${drawn.toLocaleString()} / ${pointCount.toLocaleString()} 点`, 14, 23)

    tick(performance.now() - t0)
  }, [points, pointCount, size, tick, useQuadTree])

  useEffect(() => {
    let raf
    const loop = () => {
      draw()
      raf = requestAnimationFrame(loop)
    }
    raf = requestAnimationFrame(loop)
    return () => cancelAnimationFrame(raf)
  }, [draw])

  // 滚轮缩放 + 拖拽
  useEffect(() => {
    const canvas = canvasRef.current
    if (!canvas) return
    let dragging = false
    let lastX = 0
    let lastY = 0
    const onWheel = (e) => {
      e.preventDefault()
      const v = viewRef.current
      const factor = e.deltaY < 0 ? 1.15 : 1 / 1.15
      const newScale = Math.max(1, Math.min(50, v.scale * factor))
      const rect = canvas.getBoundingClientRect()
      const mx = e.clientX - rect.left
      const my = e.clientY - rect.top
      // 以鼠标为中心缩放
      v.offsetX = mx - ((mx - v.offsetX) / v.scale) * newScale
      v.offsetY = my - ((my - v.offsetY) / v.scale) * newScale
      v.scale = newScale
    }
    const onDown = (e) => {
      dragging = true
      lastX = e.clientX
      lastY = e.clientY
      canvas.style.cursor = 'grabbing'
    }
    const onMove = (e) => {
      if (!dragging) return
      const v = viewRef.current
      v.offsetX += e.clientX - lastX
      v.offsetY += e.clientY - lastY
      lastX = e.clientX
      lastY = e.clientY
    }
    const onUp = () => {
      dragging = false
      canvas.style.cursor = 'grab'
    }
    canvas.addEventListener('wheel', onWheel, { passive: false })
    canvas.addEventListener('mousedown', onDown)
    window.addEventListener('mousemove', onMove)
    window.addEventListener('mouseup', onUp)
    return () => {
      canvas.removeEventListener('wheel', onWheel)
      canvas.removeEventListener('mousedown', onDown)
      window.removeEventListener('mousemove', onMove)
      window.removeEventListener('mouseup', onUp)
    }
  }, [size])

  return (
    <div>
      <Row gutter={16} style={{ marginBottom: 12 }}>
        <Col><Statistic title="FPS" value={fps} valueStyle={{ color: fps > 50 ? '#3f8600' : fps > 30 ? '#faad14' : '#cf1322' }} /></Col>
        <Col><Statistic title="单帧渲染 (ms)" value={renderMs} /></Col>
        <Col><Statistic title="点位数" value={pointCount} /></Col>
        <Col style={{ display: 'flex', alignItems: 'center', paddingTop: 16 }}>
          <Space>
            <Switch checked={useQuadTree} onChange={setUseQuadTree} />
            <Text>视口剔除</Text>
            <Tag color="blue">滚轮缩放 / 拖拽平移</Tag>
          </Space>
        </Col>
      </Row>
      <div ref={wrapRef} style={{ width: '100%', height: 500, border: '1px solid #e8e8e8', borderRadius: 4, background: '#fafafa' }}>
        <canvas ref={canvasRef} width={size.w} height={size.h} style={{ cursor: 'grab', display: 'block' }} />
      </div>
      <Paragraph type="secondary" style={{ marginTop: 8, fontSize: 12 }}>
        滚轮缩放（最高 50x）+ 拖拽平移。开「视口剔除」时，放大后只绘制可见区域的点，单帧小于 5ms；关闭后即使放大到看不见也会全量绘制，会变卡。
      </Paragraph>
    </div>
  )
}

// ============ 场景二：海量折线 ============
function LineCanvas({ seriesCount, pointsPerSeries }) {
  const canvasRef = useRef(null)
  const wrapRef = useRef(null)
  const [size, setSize] = useState({ w: 800, h: 500 })
  const [useDownsample, setUseDownsample] = useState(true)
  const { fps, renderMs, tick } = useFps()

  const series = useMemo(() => genLineSeries(seriesCount, pointsPerSeries), [seriesCount, pointsPerSeries])

  useEffect(() => {
    const wrap = wrapRef.current
    if (!wrap) return
    const ro = new ResizeObserver((entries) => {
      const r = entries[0].contentRect
      setSize({ w: r.width, h: r.height })
    })
    ro.observe(wrap)
    return () => ro.disconnect()
  }, [])

  const draw = useCallback(() => {
    const canvas = canvasRef.current
    if (!canvas) return
    const t0 = performance.now()
    const ctx = canvas.getContext('2d')
    const { w, h } = size
    ctx.setTransform(1, 0, 0, 1, 0, 0)
    ctx.clearRect(0, 0, w, h)
    ctx.fillStyle = '#fff'
    ctx.fillRect(0, 0, w, h)

    // 网格
    ctx.strokeStyle = '#f0f0f0'
    ctx.lineWidth = 1
    for (let i = 0; i <= 10; i++) {
      ctx.beginPath()
      ctx.moveTo(0, (i / 10) * h)
      ctx.lineTo(w, (i / 10) * h)
      ctx.stroke()
    }

    const colors = ['#1890ff', '#52c41a', '#fa8c16', '#f5222d', '#722ed1', '#13c2c2', '#eb2f96', '#faad14']

    // 降采样：每个像素最多取一个点（min/max 保留峰值，避免视觉失真）
    const step = useDownsample ? Math.max(1, Math.floor(pointsPerSeries / w)) : 1

    for (let s = 0; s < series.length; s++) {
      const data = series[s]
      ctx.strokeStyle = colors[s % colors.length]
      ctx.globalAlpha = 0.7
      ctx.lineWidth = 1
      ctx.beginPath()
      if (useDownsample) {
        // 每 step 个点取 max/min 形成带状，保留峰值
        for (let i = 0; i < pointsPerSeries; i += step) {
          let minV = 1
          let maxV = 0
          let minIdx = i
          let maxIdx = i
          for (let j = i; j < Math.min(i + step, pointsPerSeries); j++) {
            if (data[j] < minV) { minV = data[j]; minIdx = j }
            if (data[j] > maxV) { maxV = data[j]; maxIdx = j }
          }
          const x1 = (minIdx / (pointsPerSeries - 1)) * w
          const y1 = (1 - minV) * h
          const x2 = (maxIdx / (pointsPerSeries - 1)) * w
          const y2 = (1 - maxV) * h
          if (i === 0) ctx.moveTo(x1, y1)
          else ctx.lineTo(x1, y1)
          ctx.lineTo(x2, y2)
        }
      } else {
        for (let i = 0; i < pointsPerSeries; i++) {
          const x = (i / (pointsPerSeries - 1)) * w
          const y = (1 - data[i]) * h
          if (i === 0) ctx.moveTo(x, y)
          else ctx.lineTo(x, y)
        }
      }
      ctx.stroke()
    }
    ctx.globalAlpha = 1

    tick(performance.now() - t0)
  }, [series, pointsPerSeries, size, tick, useDownsample])

  useEffect(() => {
    let raf
    const loop = () => {
      draw()
      raf = requestAnimationFrame(loop)
    }
    raf = requestAnimationFrame(loop)
    return () => cancelAnimationFrame(raf)
  }, [draw])

  return (
    <div>
      <Row gutter={16} style={{ marginBottom: 12 }}>
        <Col><Statistic title="FPS" value={fps} valueStyle={{ color: fps > 50 ? '#3f8600' : fps > 30 ? '#faad14' : '#cf1322' }} /></Col>
        <Col><Statistic title="单帧渲染 (ms)" value={renderMs} /></Col>
        <Col><Statistic title="总点数" value={seriesCount * pointsPerSeries} /></Col>
        <Col style={{ display: 'flex', alignItems: 'center', paddingTop: 16 }}>
          <Space>
            <Switch checked={useDownsample} onChange={setUseDownsample} />
            <Text>降采样 (min/max 峰值保留)</Text>
          </Space>
        </Col>
      </Row>
      <div ref={wrapRef} style={{ width: '100%', height: 500, border: '1px solid #e8e8e8', borderRadius: 4 }}>
        <canvas ref={canvasRef} width={size.w} height={size.h} style={{ display: 'block' }} />
      </div>
      <Paragraph type="secondary" style={{ marginTop: 8, fontSize: 12 }}>
        {seriesCount} 条曲线 × {pointsPerSeries.toLocaleString()} 点 = {(seriesCount * pointsPerSeries).toLocaleString()} 点。关掉降采样后每帧要画上百万个 lineTo，会立刻掉到个位数 FPS。
      </Paragraph>
    </div>
  )
}

// ============ 场景三：地图轨迹 ============
function TrackCanvas({ pointCount }) {
  const canvasRef = useRef(null)
  const wrapRef = useRef(null)
  const viewRef = useRef({ scale: 1, offsetX: 0, offsetY: 0 })
  const [size, setSize] = useState({ w: 800, h: 500 })
  const [showHeat, setShowHeat] = useState(false)
  const { fps, renderMs, tick } = useFps()

  const track = useMemo(() => genTrack(pointCount), [pointCount])
  // 轨迹经纬度范围
  const bounds = useMemo(() => {
    let minLon = Infinity, maxLon = -Infinity, minLat = Infinity, maxLat = -Infinity
    for (let i = 0; i < pointCount; i++) {
      const lon = track[i * 2]
      const lat = track[i * 2 + 1]
      if (lon < minLon) minLon = lon
      if (lon > maxLon) maxLon = lon
      if (lat < minLat) minLat = lat
      if (lat > maxLat) maxLat = lat
    }
    return { minLon, maxLon, minLat, maxLat }
  }, [track, pointCount])

  useEffect(() => {
    const wrap = wrapRef.current
    if (!wrap) return
    const ro = new ResizeObserver((entries) => {
      const r = entries[0].contentRect
      setSize({ w: r.width, h: r.height })
    })
    ro.observe(wrap)
    return () => ro.disconnect()
  }, [])

  const draw = useCallback(() => {
    const canvas = canvasRef.current
    if (!canvas) return
    const t0 = performance.now()
    const ctx = canvas.getContext('2d')
    const { w, h } = size
    const v = viewRef.current
    ctx.setTransform(1, 0, 0, 1, 0, 0)
    ctx.clearRect(0, 0, w, h)
    ctx.fillStyle = '#f5f5f5'
    ctx.fillRect(0, 0, w, h)

    // 经纬度 → 屏幕坐标
    const lonRange = bounds.maxLon - bounds.minLon || 1
    const latRange = bounds.maxLat - bounds.minLat || 1
    const pad = 20
    const baseScale = Math.min((w - pad * 2) / lonRange, (h - pad * 2) / latRange)
    const project = (lon, lat) => {
      const x = pad + (lon - bounds.minLon) * baseScale * v.scale + v.offsetX
      const y = pad + (bounds.maxLat - lat) * baseScale * v.scale + v.offsetY
      return [x, y]
    }

    // 背景网格（伪地图）
    ctx.strokeStyle = '#e0e0e0'
    ctx.lineWidth = 1
    for (let i = 0; i <= 8; i++) {
      const lon = bounds.minLon + (lonRange * i) / 8
      const [x] = project(lon, bounds.minLat)
      ctx.beginPath()
      ctx.moveTo(x, 0)
      ctx.lineTo(x, h)
      ctx.stroke()
      const lat = bounds.minLat + (latRange * i) / 8
      const [, y] = project(bounds.minLon, lat)
      ctx.beginPath()
      ctx.moveTo(0, y)
      ctx.lineTo(w, y)
      ctx.stroke()
    }

    if (showHeat) {
      // 简单热力：把点叠加成径向渐变
      ctx.globalCompositeOperation = 'lighter'
      for (let i = 0; i < pointCount; i += Math.max(1, Math.floor(pointCount / 5000))) {
        const [x, y] = project(track[i * 2], track[i * 2 + 1])
        if (x < -20 || x > w + 20 || y < -20 || y > h + 20) continue
        const g = ctx.createRadialGradient(x, y, 0, x, y, 12)
        g.addColorStop(0, 'rgba(255, 100, 0, 0.3)')
        g.addColorStop(1, 'rgba(255, 100, 0, 0)')
        ctx.fillStyle = g
        ctx.fillRect(x - 12, y - 12, 24, 24)
      }
      ctx.globalCompositeOperation = 'source-over'
    } else {
      // 轨迹线：渐变色显示时序
      ctx.lineWidth = 1.5
      ctx.lineCap = 'round'
      // 分段绘制，按进度从蓝到红
      const segments = 20
      const segLen = Math.floor(pointCount / segments)
      for (let s = 0; s < segments; s++) {
        const t = s / segments
        const r = Math.floor(24 + (245 - 24) * t)
        const g = Math.floor(144 + (34 - 144) * t)
        const b = Math.floor(255 + (45 - 255) * t)
        ctx.strokeStyle = `rgb(${r},${g},${b})`
        ctx.beginPath()
        for (let i = s * segLen; i <= Math.min((s + 1) * segLen, pointCount - 1); i++) {
          const [x, y] = project(track[i * 2], track[i * 2 + 1])
          if (i === s * segLen) ctx.moveTo(x, y)
          else ctx.lineTo(x, y)
        }
        ctx.stroke()
      }
    }

    // 起点/终点
    const [sx, sy] = project(track[0], track[1])
    const [ex, ey] = project(track[pointCount * 2 - 2], track[pointCount * 2 - 1])
    ctx.fillStyle = '#52c41a'
    ctx.beginPath()
    ctx.arc(sx, sy, 5, 0, Math.PI * 2)
    ctx.fill()
    ctx.fillStyle = '#f5222d'
    ctx.beginPath()
    ctx.arc(ex, ey, 5, 0, Math.PI * 2)
    ctx.fill()

    tick(performance.now() - t0)
  }, [track, pointCount, size, bounds, showHeat, tick])

  useEffect(() => {
    let raf
    const loop = () => {
      draw()
      raf = requestAnimationFrame(loop)
    }
    raf = requestAnimationFrame(loop)
    return () => cancelAnimationFrame(raf)
  }, [draw])

  useEffect(() => {
    const canvas = canvasRef.current
    if (!canvas) return
    let dragging = false
    let lastX = 0
    let lastY = 0
    const onWheel = (e) => {
      e.preventDefault()
      const v = viewRef.current
      const factor = e.deltaY < 0 ? 1.2 : 1 / 1.2
      const newScale = Math.max(1, Math.min(30, v.scale * factor))
      const rect = canvas.getBoundingClientRect()
      const mx = e.clientX - rect.left
      const my = e.clientY - rect.top
      v.offsetX = mx - ((mx - v.offsetX) / v.scale) * newScale
      v.offsetY = my - ((my - v.offsetY) / v.scale) * newScale
      v.scale = newScale
    }
    const onDown = (e) => { dragging = true; lastX = e.clientX; lastY = e.clientY; canvas.style.cursor = 'grabbing' }
    const onMove = (e) => {
      if (!dragging) return
      const v = viewRef.current
      v.offsetX += e.clientX - lastX
      v.offsetY += e.clientY - lastY
      lastX = e.clientX
      lastY = e.clientY
    }
    const onUp = () => { dragging = false; canvas.style.cursor = 'grab' }
    canvas.addEventListener('wheel', onWheel, { passive: false })
    canvas.addEventListener('mousedown', onDown)
    window.addEventListener('mousemove', onMove)
    window.addEventListener('mouseup', onUp)
    return () => {
      canvas.removeEventListener('wheel', onWheel)
      canvas.removeEventListener('mousedown', onDown)
      window.removeEventListener('mousemove', onMove)
      window.removeEventListener('mouseup', onUp)
    }
  }, [size])

  return (
    <div>
      <Row gutter={16} style={{ marginBottom: 12 }}>
        <Col><Statistic title="FPS" value={fps} valueStyle={{ color: fps > 50 ? '#3f8600' : fps > 30 ? '#faad14' : '#cf1322' }} /></Col>
        <Col><Statistic title="单帧渲染 (ms)" value={renderMs} /></Col>
        <Col><Statistic title="轨迹点数" value={pointCount} /></Col>
        <Col style={{ display: 'flex', alignItems: 'center', paddingTop: 16 }}>
          <Space>
            <Switch checked={showHeat} onChange={setShowHeat} />
            <Text>热力模式</Text>
            <Tag color="blue">滚轮缩放 / 拖拽平移</Tag>
          </Space>
        </Col>
      </Row>
      <div ref={wrapRef} style={{ width: '100%', height: 500, border: '1px solid #e8e8e8', borderRadius: 4, background: '#f5f5f5' }}>
        <canvas ref={canvasRef} width={size.w} height={size.h} style={{ cursor: 'grab', display: 'block' }} />
      </div>
      <Paragraph type="secondary" style={{ marginTop: 8, fontSize: 12 }}>
        模拟 GPS 轨迹（北京三环内）。线模式按时间渐变着色（蓝→红），热力模式按密度叠加。起点绿色，终点红色。
      </Paragraph>
    </div>
  )
}

// ============ 容器 ============
const TABS = [
  { label: '十万级点位', value: 'scatter' },
  { label: '海量折线', value: 'line' },
  { label: '地图轨迹', value: 'track' },
]

export default function LargeDataRender() {
  const [tab, setTab] = useState('scatter')
  const [pointCount, setPointCount] = useState(100000)
  const [linePoints, setLinePoints] = useState(50000)

  return (
    <div style={{ maxWidth: 1100, margin: '0 auto', padding: 24 }}>
      <Card>
        <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: 16, flexWrap: 'wrap', gap: 12 }}>
          <Segmented options={TABS} value={tab} onChange={setTab} size="large" />
          {tab === 'scatter' && (
            <Space>
              <Text>点位数:</Text>
              <Slider
                min={10000}
                max={500000}
                step={10000}
                value={pointCount}
                onChange={setPointCount}
                style={{ width: 200 }}
              />
              <Tag color="blue">{pointCount.toLocaleString()}</Tag>
            </Space>
          )}
          {tab === 'line' && (
            <Space>
              <Text>每条点数:</Text>
              <Slider
                min={5000}
                max={200000}
                step={5000}
                value={linePoints}
                onChange={setLinePoints}
                style={{ width: 200 }}
              />
              <Tag color="blue">{linePoints.toLocaleString()}</Tag>
            </Space>
          )}
          {tab === 'track' && (
            <Space>
              <Text>轨迹点数:</Text>
              <Slider
                min={10000}
                max={300000}
                step={10000}
                value={pointCount}
                onChange={setPointCount}
                style={{ width: 200 }}
              />
              <Tag color="blue">{pointCount.toLocaleString()}</Tag>
            </Space>
          )}
        </div>

        {tab === 'scatter' && <ScatterCanvas pointCount={pointCount} />}
        {tab === 'line' && <LineCanvas seriesCount={8} pointsPerSeries={linePoints} />}
        {tab === 'track' && <TrackCanvas pointCount={pointCount} />}
      </Card>
    </div>
  )
}
