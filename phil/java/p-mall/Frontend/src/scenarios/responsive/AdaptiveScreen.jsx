import { useState, useRef, useEffect, useCallback, useMemo } from 'react'
import { Card, Segmented, Statistic, Row, Col, Space, Typography, Tag, Alert, Slider, Radio } from 'antd'

const { Text, Paragraph } = Typography

// ============ 核心：等比例缩放 Hook ============
// 设计稿尺寸（大屏常见 1920x1080）
function useScaleFit(designW, designH, mode = 'fit') {
  const wrapRef = useRef(null)
  const [scale, setScale] = useState(1)
  const [viewport, setViewport] = useState({ w: 0, h: 0, dpr: 1 })

  useEffect(() => {
    const wrap = wrapRef.current
    if (!wrap) return
    const compute = () => {
      const w = wrap.clientWidth
      const h = wrap.clientHeight
      const dpr = window.devicePixelRatio || 1
      setViewport({ w, h, dpr })
      let s
      if (mode === 'fit') {
        // 等比例缩放，留白
        s = Math.min(w / designW, h / designH)
      } else if (mode === 'cover') {
        // 铺满，可能裁剪
        s = Math.max(w / designW, h / designH)
      } else if (mode === 'fill') {
        // 拉伸（X/Y 分别缩放，会变形）
        s = null
      }
      setScale(s)
    }
    compute()
    const ro = new ResizeObserver(compute)
    ro.observe(wrap)
    return () => ro.disconnect()
  }, [designW, designH, mode])

  return { wrapRef, scale, viewport }
}

// ============ 模拟大屏内容 ============
function DashboardContent({ designW, designH }) {
  // 用设计稿尺寸做布局，所有单位用 px（设计稿基准）
  return (
    <div
      style={{
        width: designW,
        height: designH,
        background: 'linear-gradient(135deg, #0a1929 0%, #0d2137 50%, #0a1929 100%)',
        color: '#fff',
        position: 'relative',
        overflow: 'hidden',
        boxSizing: 'border-box',
        padding: 20,
        display: 'grid',
        gridTemplateColumns: '1fr 2fr 1fr',
        gridTemplateRows: '60px 1fr 1fr 1fr',
        gap: 16,
        fontFamily: '-apple-system, "PingFang SC", sans-serif',
      }}
    >
      {/* 顶部标题栏 */}
      <div
        style={{
          gridColumn: '1 / -1',
          display: 'flex',
          alignItems: 'center',
          justifyContent: 'center',
          background: 'linear-gradient(90deg, transparent, rgba(24,144,255,0.3), transparent)',
          borderBottom: '2px solid #1890ff',
          fontSize: 32,
          fontWeight: 700,
          letterSpacing: 4,
        }}
      >
        数据运营中心 — {designW}×{designH}
      </div>

      {/* 左上：关键指标 */}
      <Panel title="关键指标">
        <div style={{ display: 'flex', flexDirection: 'column', gap: 12, fontSize: 14 }}>
          <Metric label="日活用户" value="1,284,392" trend="+12.3%" />
          <Metric label="订单总量" value="89,231" trend="+5.7%" />
          <Metric label="GMV (万)" value="12,847" trend="-2.1%" />
          <Metric label="转化率" value="3.24%" trend="+0.3%" />
        </div>
      </Panel>

      {/* 中上：折线图占位 */}
      <Panel title="趋势分析">
        <MiniChart type="line" />
      </Panel>

      {/* 右上：饼图占位 */}
      <Panel title="渠道占比">
        <MiniChart type="pie" />
      </Panel>

      {/* 中部：柱状图 */}
      <Panel title="区域分布" style={{ gridColumn: '1 / 3' }}>
        <MiniChart type="bar" />
      </Panel>

      {/* 右中：列表 */}
      <Panel title="实时订单" style={{ gridRow: '2 / 4' }}>
        <div style={{ fontSize: 12, lineHeight: 1.8 }}>
          {['#A001 北京 12.3万', '#A002 上海 11.8万', '#A003 深圳 9.7万', '#A004 广州 8.4万', '#A005 杭州 7.2万', '#A006 成都 6.8万', '#A007 武汉 5.9万'].map((t) => (
            <div key={t} style={{ display: 'flex', justifyContent: 'space-between', padding: '4px 0', borderBottom: '1px dashed rgba(255,255,255,0.1)' }}>
              <span>{t.split(' ')[0]} {t.split(' ')[1]}</span>
              <span style={{ color: '#52c41a' }}>{t.split(' ')[2]}</span>
            </div>
          ))}
        </div>
      </Panel>

      {/* 底部：地图占位 */}
      <Panel title="全国热力" style={{ gridColumn: '1 / 3' }}>
        <MiniChart type="map" />
      </Panel>

      {/* 右下：仪表盘 */}
      <Panel title="健康度">
        <MiniChart type="gauge" />
      </Panel>

      {/* 底部时间戳 */}
      <div style={{ position: 'absolute', right: 20, bottom: 8, fontSize: 12, color: 'rgba(255,255,255,0.5)' }}>
        设计稿 {designW}×{designH} · 当前已按比例缩放
      </div>
    </div>
  )
}

function Panel({ title, children, style }) {
  return (
    <div
      style={{
        background: 'rgba(24, 144, 255, 0.08)',
        border: '1px solid rgba(24, 144, 255, 0.3)',
        borderRadius: 4,
        padding: 12,
        display: 'flex',
        flexDirection: 'column',
        overflow: 'hidden',
        ...style,
      }}
    >
      <div style={{ fontSize: 14, fontWeight: 600, marginBottom: 8, color: '#69c0ff', borderBottom: '1px solid rgba(24,144,255,0.2)', paddingBottom: 4 }}>
        {title}
      </div>
      <div style={{ flex: 1, overflow: 'hidden' }}>{children}</div>
    </div>
  )
}

function Metric({ label, value, trend }) {
  const up = trend.startsWith('+')
  return (
    <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'baseline' }}>
      <span style={{ color: 'rgba(255,255,255,0.6)' }}>{label}</span>
      <div>
        <span style={{ fontSize: 20, fontWeight: 700, marginRight: 8 }}>{value}</span>
        <span style={{ color: up ? '#52c41a' : '#ff4d4f', fontSize: 12 }}>{trend}</span>
      </div>
    </div>
  )
}

// 用 SVG 画迷你图，便于缩放时不模糊
function MiniChart({ type }) {
  const rng = useMemo(() => {
    let t = 42
    return () => {
      t = (t + 0x6d2b79f5) | 0
      let r = Math.imul(t ^ (t >>> 15), 1 | t)
      r = (r + Math.imul(r ^ (r >>> 7), 61 | r)) ^ r
      return ((r ^ (r >>> 14)) >>> 0) / 4294967296
    }
  }, [])

  if (type === 'line') {
    const pts = Array.from({ length: 30 }, (_, i) => 20 + rng() * 60)
    const path = pts.map((y, i) => `${i === 0 ? 'M' : 'L'} ${(i / 29) * 100} ${100 - y}`).join(' ')
    return (
      <svg width="100%" height="100%" viewBox="0 0 100 100" preserveAspectRatio="none" style={{ display: 'block' }}>
        <path d={path} fill="none" stroke="#1890ff" strokeWidth="0.6" />
        <path d={`${path} L 100 100 L 0 100 Z`} fill="rgba(24,144,255,0.2)" />
      </svg>
    )
  }
  if (type === 'bar') {
    const bars = Array.from({ length: 12 }, () => 20 + rng() * 70)
    return (
      <svg width="100%" height="100%" viewBox="0 0 120 100" preserveAspectRatio="none" style={{ display: 'block' }}>
        {bars.map((h, i) => (
          <rect key={i} x={i * 10 + 1} y={100 - h} width="8" height={h} fill={`hsl(${200 + i * 5}, 70%, ${40 + h * 0.3}%)`} />
        ))}
      </svg>
    )
  }
  if (type === 'pie') {
    const data = Array.from({ length: 5 }, () => rng() * 100)
    const total = data.reduce((a, b) => a + b, 0)
    let acc = 0
    const colors = ['#1890ff', '#52c41a', '#fa8c16', '#f5222d', '#722ed1']
    return (
      <svg width="100%" height="100%" viewBox="0 0 100 100" style={{ display: 'block' }}>
        {data.map((v, i) => {
          const start = (acc / total) * Math.PI * 2 - Math.PI / 2
          acc += v
          const end = (acc / total) * Math.PI * 2 - Math.PI / 2
          const x1 = 50 + 35 * Math.cos(start)
          const y1 = 50 + 35 * Math.sin(start)
          const x2 = 50 + 35 * Math.cos(end)
          const y2 = 50 + 35 * Math.sin(end)
          const large = end - start > Math.PI ? 1 : 0
          return <path key={i} d={`M 50 50 L ${x1} ${y1} A 35 35 0 ${large} 1 ${x2} ${y2} Z`} fill={colors[i]} />
        })}
      </svg>
    )
  }
  if (type === 'gauge') {
    return (
      <svg width="100%" height="100%" viewBox="0 0 100 100" style={{ display: 'block' }}>
        <path d="M 20 80 A 40 40 0 0 1 80 80" fill="none" stroke="#333" strokeWidth="6" strokeLinecap="round" />
        <path d="M 20 80 A 40 40 0 0 1 75 60" fill="none" stroke="#52c41a" strokeWidth="6" strokeLinecap="round" />
        <text x="50" y="70" textAnchor="middle" fill="#fff" fontSize="16" fontWeight="700">86</text>
        <text x="50" y="85" textAnchor="middle" fill="rgba(255,255,255,0.5)" fontSize="6">健康度</text>
      </svg>
    )
  }
  if (type === 'map') {
    // 简化中国地图轮廓 + 热力点
    const dots = Array.from({ length: 80 }, () => ({
      x: 15 + rng() * 70,
      y: 25 + rng() * 55,
      r: 1 + rng() * 3,
    }))
    return (
      <svg width="100%" height="100%" viewBox="0 0 100 80" preserveAspectRatio="xMidYMid meet" style={{ display: 'block' }}>
        <path
          d="M 20 30 Q 25 20 35 22 L 50 18 Q 65 20 75 25 L 82 35 Q 85 50 80 60 L 70 68 Q 55 72 40 68 L 25 62 Q 18 50 20 30 Z"
          fill="rgba(24,144,255,0.15)"
          stroke="#1890ff"
          strokeWidth="0.3"
        />
        {dots.map((d, i) => (
          <circle key={i} cx={d.x} cy={d.y} r={d.r} fill={`rgba(255,${100 + d.r * 30},0,0.6)`} />
        ))}
      </svg>
    )
  }
  return null
}

// ============ 三种缩放策略演示 ============
const MODES = [
  { label: '等比缩放 (fit)', value: 'fit', desc: '保留宽高比，可能有黑边' },
  { label: '铺满裁剪 (cover)', value: 'cover', desc: '保留宽高比，溢出隐藏' },
  { label: '拉伸变形 (fill)', value: 'fill', desc: 'X/Y 独立缩放，会变形' },
]

const DESIGN_SIZES = [
  { label: '1920×1080', value: '1920x1080', w: 1920, h: 1080 },
  { label: '2560×1440', value: '2560x1440', w: 2560, h: 1440 },
  { label: '1366×768', value: '1366x768', w: 1366, h: 768 },
]

function ScalingDemo() {
  const [mode, setMode] = useState('fit')
  const [designSize, setDesignSize] = useState('1920x1080')
  const [viewportW, setViewportW] = useState(1200)
  const [viewportH, setViewportH] = useState(600)
  const [useDprFix, setUseDprFix] = useState(true)

  const design = DESIGN_SIZES.find((s) => s.value === designSize)
  const { wrapRef, scale, viewport } = useScaleFit(design.w, design.h, mode)

  // 缩放策略对应的 transform
  let transform
  if (mode === 'fill') {
    const sx = viewportW / design.w
    const sy = viewportH / design.h
    transform = `scale(${sx}, ${sy})`
  } else {
    transform = `scale(${scale})`
  }

  // DPR 修正：缩放后实际渲染像素 = scale * dpr
  // 用 transform: scale 时浏览器会自动按 dpr 渲染，但小屏放大看会糊
  // 这里用 transformOrigin 配合 translate 居中
  const scaleX = mode === 'fill' ? viewportW / design.w : scale
  const scaleY = mode === 'fill' ? viewportH / design.h : scale
  const offsetX = mode === 'fit' ? (viewportW - design.w * scale) / 2 : mode === 'cover' ? (viewportW - design.w * scale) / 2 : 0
  const offsetY = mode === 'fit' ? (viewportH - design.h * scale) / 2 : mode === 'cover' ? (viewportH - design.h * scale) / 2 : 0

  return (
    <div>
      <Row gutter={16} style={{ marginBottom: 16 }}>
        <Col>
          <Statistic title="缩放比例" value={scaleX} precision={3} suffix="x" />
        </Col>
        <Col>
          <Statistic title="DPR" value={viewport.dpr} precision={2} />
        </Col>
        <Col>
          <Statistic title="视口尺寸" value={`${viewportW}×${viewportH}`} />
        </Col>
        <Col>
          <Statistic title="设计稿" value={`${design.w}×${design.h}`} />
        </Col>
      </Row>

      <Space direction="vertical" style={{ width: '100%', marginBottom: 16 }}>
        <div>
          <Text strong>缩放策略：</Text>
          <Segmented options={MODES.map((m) => ({ label: m.label, value: m.value }))} value={mode} onChange={setMode} style={{ marginLeft: 12 }} />
        </div>
        <div>
          <Text strong>设计稿尺寸：</Text>
          <Radio.Group options={DESIGN_SIZES.map((s) => ({ label: s.label, value: s.value }))} value={designSize} onChange={(e) => setDesignSize(e.target.value)} style={{ marginLeft: 12 }} />
        </div>
        <Row gutter={24}>
          <Col>
            <Text>模拟视口宽: {viewportW}px</Text>
            <Slider min={800} max={2560} step={20} value={viewportW} onChange={setViewportW} style={{ width: 200 }} />
          </Col>
          <Col>
            <Text>模拟视口高: {viewportH}px</Text>
            <Slider min={400} max={1440} step={20} value={viewportH} onChange={setViewportH} style={{ width: 200 }} />
          </Col>
        </Row>
      </Space>

      <Alert
        type="info"
        showProgress
        style={{ marginBottom: 12 }}
        message={MODES.find((m) => m.value === mode)?.desc}
        description={
          mode === 'fit'
            ? 'scale = min(视口宽/设计宽, 视口高/设计高)。居中显示，留黑边。最常用。'
            : mode === 'cover'
            ? 'scale = max(视口宽/设计宽, 视口高/设计高)。铺满视口，超出部分被裁。'
            : 'X/Y 分别缩放铺满视口，元素会被拉伸变形。除非客户明确要求，否则不推荐。'
        }
      />

      {/* 模拟视口区域 */}
      <div
        style={{
          width: viewportW,
          height: viewportH,
          background: '#000',
          border: '2px dashed #1890ff',
          overflow: 'hidden',
          position: 'relative',
          margin: '0 auto',
          maxWidth: '100%',
        }}
      >
        <div
          style={{
            position: 'absolute',
            top: 0,
            left: 0,
            width: design.w,
            height: design.h,
            transform: `translate(${offsetX}px, ${offsetY}px) scale(${scaleX}, ${scaleY})`,
            transformOrigin: 'top left',
          }}
        >
          <DashboardContent designW={design.w} designH={design.h} />
        </div>
      </div>

      <Alert
        type="warning"
        style={{ marginTop: 16 }}
        message="防模糊关键"
        description={
          <ul style={{ margin: 0, paddingLeft: 16 }}>
            <li><Text strong>字体用偶数 px</Text>：缩放后奇数字号会半像素对齐失败，发虚</li>
            <li><Text strong>1px 边框用 transform: scaleY(0.5) 的伪元素</Text>：直接 border: 0.5px 兼容性差</li>
            <li><Text strong>Canvas 单独处理 DPR</Text>：canvas.width = CSS宽 * dpr，再 ctx.scale(dpr, dpr)，否则缩放后糊</li>
            <li><Text strong>避免 box-shadow 大模糊半径</Text>：缩放后 shadow 偏移和半径都会被放大，可能失真</li>
            <li><Text strong>SVG 用 viewBox</Text>：矢量天然不失真，比 PNG/JPG 适合大屏</li>
          </ul>
        }
      />
    </div>
  )
}

// ============ Canvas DPR 修正对比 ============
function CanvasDprDemo() {
  const [useFix, setUseFix] = useState(true)
  const canvasRef = useRef(null)
  const wrapRef = useRef(null)
  const [size, setSize] = useState({ w: 600, h: 200 })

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

  useEffect(() => {
    const canvas = canvasRef.current
    if (!canvas) return
    const ctx = canvas.getContext('2d')
    const dpr = window.devicePixelRatio || 1
    if (useFix) {
      canvas.width = size.w * dpr
      canvas.height = size.h * dpr
      canvas.style.width = size.w + 'px'
      canvas.style.height = size.h + 'px'
      ctx.setTransform(dpr, 0, 0, dpr, 0, 0)
    } else {
      canvas.width = size.w
      canvas.height = size.h
      canvas.style.width = size.w + 'px'
      canvas.style.height = size.h + 'px'
      ctx.setTransform(1, 0, 0, 1, 0, 0)
    }
    // 画一些细节：细线、小字、圆点
    ctx.clearRect(0, 0, size.w, size.h)
    ctx.fillStyle = '#fafafa'
    ctx.fillRect(0, 0, size.w, size.h)
    ctx.strokeStyle = '#1890ff'
    ctx.lineWidth = 1
    ctx.beginPath()
    ctx.moveTo(0, size.h / 2)
    ctx.lineTo(size.w, size.h / 2)
    ctx.stroke()
    ctx.fillStyle = '#000'
    ctx.font = '12px monospace'
    ctx.fillText('1px 细线 + 12px 文字（仔细看 Retina 屏幕下是否发虚）', 10, 30)
    ctx.fillStyle = '#f5222d'
    for (let i = 0; i < 30; i++) {
      ctx.fillRect(50 + i * 18, 60, 2, 2)
    }
    ctx.font = '10px monospace'
    ctx.fillText('2x2 像素点阵', 50, 90)
    // 画一个 0.5px 边框的方块
    ctx.strokeStyle = '#52c41a'
    ctx.lineWidth = 0.5
    ctx.strokeRect(50, 110, 80, 40)
    ctx.fillText('0.5px 边框（开 DPR 修正才清晰）', 50, 170)
  }, [size, useFix])

  return (
    <div>
      <Space style={{ marginBottom: 12 }}>
        <Text strong>DPR 修正：</Text>
        <Segmented
          options={[
            { label: '开启 (canvas.width = w * dpr)', value: true },
            { label: '关闭 (canvas.width = w)', value: false },
          ]}
          value={useFix}
          onChange={setUseFix}
        />
        <Tag color="blue">当前 DPR: {(window.devicePixelRatio || 1).toFixed(2)}</Tag>
      </Space>
      <div ref={wrapRef} style={{ width: '100%', height: 200, border: '1px solid #e8e8e8' }}>
        <canvas ref={canvasRef} style={{ display: 'block' }} />
      </div>
      <Paragraph type="secondary" style={{ marginTop: 8, fontSize: 12 }}>
        在 Retina/4K 屏（DPR=2+）下对比：关闭时 1px 线和 0.5px 边框会发灰发虚；开启后锐利。这是大屏 Canvas 必须做的处理。
      </Paragraph>
    </div>
  )
}

// ============ 1px 边框方案对比 ============
function Border1pxDemo() {
  const methods = [
    {
      label: 'border: 0.5px',
      desc: '直接写 0.5px',
      style: { border: '0.5px solid #1890ff' },
    },
    {
      label: 'transform: scaleY(0.5)',
      desc: '伪元素 + scale',
      style: { position: 'relative' },
      pseudo: true,
    },
    {
      label: 'box-shadow inset',
      desc: 'box-shadow: inset 0 0 0 0.5px',
      style: { boxShadow: 'inset 0 0 0 0.5px #1890ff' },
    },
    {
      label: 'linear-gradient',
      desc: '背景渐变模拟',
      style: {
        backgroundImage: 'linear-gradient(to bottom, #1890ff 0.5px, transparent 0.5px)',
        backgroundSize: '100% 1px',
        backgroundRepeat: 'no-repeat',
        backgroundPosition: 'top',
      },
    },
  ]

  return (
    <div>
      <Paragraph type="secondary" style={{ marginBottom: 16 }}>
        四种 1px 边框方案对比（在 DPR=2 的屏幕上看效果）：
      </Paragraph>
      <Row gutter={[16, 16]}>
        {methods.map((m) => (
          <Col key={m.label} span={6}>
            <div
              style={{
                height: 80,
                background: '#fafafa',
                borderRadius: 4,
                ...m.style,
              }}
            >
              {m.pseudo && (
                <div
                  style={{
                    position: 'absolute',
                    left: 0,
                    top: 0,
                    width: '200%',
                    height: '200%',
                    borderBottom: '1px solid #1890ff',
                    transformOrigin: '0 0',
                    transform: 'scaleY(0.5)',
                    pointerEvents: 'none',
                  }}
                />
              )}
            </div>
            <div style={{ marginTop: 8, fontSize: 12 }}>
              <div style={{ fontWeight: 600 }}>{m.label}</div>
              <div style={{ color: '#666' }}>{m.desc}</div>
            </div>
          </Col>
        ))}
      </Row>
    </div>
  )
}

// ============ 容器 ============
const TABS = [
  { label: '缩放策略', value: 'scale' },
  { label: 'Canvas DPR 修正', value: 'dpr' },
  { label: '1px 边框方案', value: 'border' },
]

export default function AdaptiveScreen() {
  const [tab, setTab] = useState('scale')

  return (
    <div style={{ maxWidth: 1200, margin: '0 auto', padding: 24 }}>
      <Card>
        <div style={{ marginBottom: 16 }}>
          <Segmented options={TABS} value={tab} onChange={setTab} size="large" />
        </div>

        {tab === 'scale' && <ScalingDemo />}
        {tab === 'dpr' && <CanvasDprDemo />}
        {tab === 'border' && <Border1pxDemo />}
      </Card>
    </div>
  )
}
