import { useState, useRef, useCallback, useEffect } from 'react'
import {
  initMultipart,
  uploadPart,
  listParts,
  completeMultipart,
  abortMultipart,
} from '../../api/oss'

const PART_SIZE = 5 * 1024 * 1024

function formatSize(bytes) {
  if (bytes < 1024) return bytes + ' B'
  if (bytes < 1024 * 1024) return (bytes / 1024).toFixed(1) + ' KB'
  if (bytes < 1024 * 1024 * 1024) return (bytes / 1024 / 1024).toFixed(2) + ' MB'
  return (bytes / 1024 / 1024 / 1024).toFixed(2) + ' GB'
}

export default function ResumableUpload() {
  const [file, setFile] = useState(null)
  const [uploadId, setUploadId] = useState('')
  const [objectName, setObjectName] = useState('')
  const [parts, setParts] = useState([])
  const [totalParts, setTotalParts] = useState(0)
  const [currentPart, setCurrentPart] = useState(0)
  const [partProgress, setPartProgress] = useState(0)
  const [status, setStatus] = useState('idle')
  const [resultUrl, setResultUrl] = useState('')
  const [logs, setLogs] = useState([])
  const [displayProgress, setDisplayProgress] = useState(0)
  const uploadIdRef = useRef('')
  const cancelRef = useRef(false)
  const realProgressRef = useRef(0)
  const displayProgressRef = useRef(0)
  const tickRef = useRef(null)

  const log = useCallback((msg) => {
    const time = new Date().toLocaleTimeString()
    setLogs((prev) => [...prev, `[${time}] ${msg}`])
  }, [])

  const computeRealProgress = useCallback(() => {
    if (totalParts === 0) return 0
    return (parts.length + partProgress / 100) / totalParts * 100
  }, [parts.length, partProgress, totalParts])

  useEffect(() => {
    realProgressRef.current = computeRealProgress()
  }, [computeRealProgress])

  useEffect(() => {
    if (status === 'done') {
      if (tickRef.current) {
        clearInterval(tickRef.current)
        tickRef.current = null
      }
      displayProgressRef.current = 100
      setDisplayProgress(100)
      return
    }
    if (status !== 'uploading' && status !== 'completing') {
      if (tickRef.current) {
        clearInterval(tickRef.current)
        tickRef.current = null
      }
      if (realProgressRef.current > displayProgressRef.current) {
        displayProgressRef.current = realProgressRef.current
        setDisplayProgress(realProgressRef.current)
      }
      return
    }
    if (tickRef.current) return
    tickRef.current = setInterval(() => {
      const real = realProgressRef.current
      const cur = displayProgressRef.current
      if (cur >= real) {
        if (cur >= 99) return
        const next = Math.min(99, cur + Math.max(0.1, (100 - cur) * 0.02))
        displayProgressRef.current = next
        setDisplayProgress(next)
      } else {
        const next = Math.min(real, cur + Math.max(0.3, (real - cur) * 0.3))
        displayProgressRef.current = next
        setDisplayProgress(next)
      }
    }, 100)
    return () => {
      if (tickRef.current) {
        clearInterval(tickRef.current)
        tickRef.current = null
      }
    }
  }, [status])

  useEffect(() => {
    return () => {
      if (tickRef.current) clearInterval(tickRef.current)
    }
  }, [])

  const handleFileChange = (e) => {
    const f = e.target.files?.[0]
    if (!f) return
    setFile(f)
    setUploadId('')
    setObjectName('')
    setParts([])
    setTotalParts(Math.ceil(f.size / PART_SIZE))
    setCurrentPart(0)
    setPartProgress(0)
    setStatus('selected')
    setResultUrl('')
    setDisplayProgress(0)
    realProgressRef.current = 0
    displayProgressRef.current = 0
    log(`已选择文件: ${f.name} (${formatSize(f.size)})，将切分为 ${Math.ceil(f.size / PART_SIZE)} 片`)
  }

  const sliceFile = (file, index, size) => {
    const start = index * size
    const end = Math.min(start + size, file.size)
    return file.slice(start, end)
  }

  const startUpload = async () => {
    if (!file) return
    cancelRef.current = false
    setStatus('uploading')
    try {
      const initRes = await initMultipart(file.name)
      const uid = initRes.data.uploadId
      const objName = initRes.data.objectName
      uploadIdRef.current = uid
      setUploadId(uid)
      setObjectName(objName)
      log(`初始化成功: uploadId=${uid}, objectName=${objName}`)

      const total = Math.ceil(file.size / PART_SIZE)
      setTotalParts(total)

      const uploadedParts = []

      for (let i = 1; i <= total; i++) {
        if (cancelRef.current) {
          log('用户主动中断上传')
          setStatus('paused')
          return
        }
        setCurrentPart(i)
        setPartProgress(0)
        const chunk = sliceFile(file, i - 1, PART_SIZE)
        log(`上传分片 ${i}/${total}，大小 ${formatSize(chunk.size)}`)
        const res = await uploadPart(uid, i, chunk, (loaded, total) => {
          setPartProgress(total > 0 ? (loaded / total) * 100 : 0)
        })
        uploadedParts.push(res.data)
        setParts([...uploadedParts])
        log(`分片 ${i} 完成: eTag=${res.data.etag}`)
      }

      log('所有分片上传完成，提交合并...')
      setStatus('completing')
      const completeRes = await completeMultipart(uid, uploadedParts)
      setResultUrl(completeRes.data.url)
      setStatus('done')
      log(`合并成功: ${completeRes.data.url}`)
    } catch (err) {
      log(`错误: ${err.message}`)
      setStatus('error')
    }
  }

  const pauseUpload = () => {
    cancelRef.current = true
  }

  const resumeUpload = async () => {
    if (!file || !uploadIdRef.current) return
    cancelRef.current = false
    setStatus('uploading')
    try {
      log('查询已上传分片...')
      const listRes = await listParts(uploadIdRef.current)
      const uploadedParts = listRes.data || []
      setParts(uploadedParts)
      log(`已上传 ${uploadedParts.length} 片`)

      const total = Math.ceil(file.size / PART_SIZE)
      setTotalParts(total)

      const nextPartNum = uploadedParts.length + 1
      const allParts = [...uploadedParts]

      for (let i = nextPartNum; i <= total; i++) {
        if (cancelRef.current) {
          log('用户再次中断上传')
          setStatus('paused')
          return
        }
        setCurrentPart(i)
        setPartProgress(0)
        const chunk = sliceFile(file, i - 1, PART_SIZE)
        log(`续传分片 ${i}/${total}，大小 ${formatSize(chunk.size)}`)
        const res = await uploadPart(uploadIdRef.current, i, chunk, (loaded, total) => {
          setPartProgress(total > 0 ? (loaded / total) * 100 : 0)
        })
        allParts.push(res.data)
        setParts([...allParts])
        log(`分片 ${i} 完成: eTag=${res.data.etag}`)
      }

      log('所有分片上传完成，提交合并...')
      setStatus('completing')
      const completeRes = await completeMultipart(uploadIdRef.current, allParts)
      setResultUrl(completeRes.data.url)
      setStatus('done')
      log(`合并成功: ${completeRes.data.url}`)
    } catch (err) {
      log(`错误: ${err.message}`)
      setStatus('error')
    }
  }

  const cancelUpload = async () => {
    if (!uploadIdRef.current) return
    try {
      await abortMultipart(uploadIdRef.current)
      log('已取消上传，OSS 上的分片已清理')
      setStatus('cancelled')
      setUploadId('')
      uploadIdRef.current = ''
    } catch (err) {
      log(`取消失败: ${err.message}`)
    }
  }

  const overallProgress = displayProgress.toFixed(1)

  return (
    <div style={{ maxWidth: 800, margin: '0 auto', padding: 24, fontFamily: 'sans-serif' }}>
      <h2>断点续传测试</h2>

      <div style={{ marginBottom: 16 }}>
        <input
          type="file"
          onChange={handleFileChange}
          disabled={status === 'uploading' || status === 'completing'}
        />
      </div>

      {file && (
        <div style={{ background: '#f5f5f5', padding: 16, borderRadius: 8, marginBottom: 16 }}>
          <div><strong>文件名:</strong> {file.name}</div>
          <div><strong>大小:</strong> {formatSize(file.size)}</div>
          <div><strong>总分片数:</strong> {totalParts}（每片 {formatSize(PART_SIZE)}）</div>
          <div><strong>uploadId:</strong> {uploadId || '-'}</div>
          <div><strong>状态:</strong> {status}</div>
        </div>
      )}

      {totalParts > 0 && (
        <div style={{ marginBottom: 16 }}>
          <div style={{ marginBottom: 8 }}>
            总进度: {overallProgress}% ({parts.length}/{totalParts} 片完成)
          </div>
          <div style={{ background: '#e0e0e0', height: 20, borderRadius: 10, overflow: 'hidden' }}>
            <div
              style={{
                background: status === 'done' ? '#4caf50' : 'linear-gradient(90deg, #4caf50, #66bb6a)',
                height: '100%',
                width: `${overallProgress}%`,
                transition: 'width 0.1s linear',
              }}
            />
          </div>
          {status === 'uploading' && (
            <div style={{ marginTop: 8, fontSize: 12, color: '#666' }}>
              当前分片 {currentPart}/{totalParts}: {partProgress.toFixed(1)}%
            </div>
          )}
          {status === 'completing' && (
            <div style={{ marginTop: 8, fontSize: 12, color: '#666' }}>
              正在合并分片，请稍候...
            </div>
          )}
        </div>
      )}

      <div style={{ display: 'flex', gap: 8, marginBottom: 16, flexWrap: 'wrap' }}>
        <button
          onClick={startUpload}
          disabled={!file || status === 'uploading' || status === 'completing' || status === 'done'}
          style={btnStyle}
        >
          开始上传
        </button>
        <button
          onClick={pauseUpload}
          disabled={status !== 'uploading'}
          style={btnStyle}
        >
          暂停（模拟中断）
        </button>
        <button
          onClick={resumeUpload}
          disabled={status !== 'paused' && status !== 'error'}
          style={btnStyle}
        >
          续传
        </button>
        <button
          onClick={cancelUpload}
          disabled={!uploadId || status === 'done' || status === 'cancelled'}
          style={{ ...btnStyle, background: '#f44336', color: 'white' }}
        >
          取消并清理
        </button>
      </div>

      {resultUrl && (
        <div style={{ background: '#e8f5e9', padding: 16, borderRadius: 8, marginBottom: 16 }}>
          <strong>上传成功:</strong>
          <div style={{ wordBreak: 'break-all', marginTop: 8 }}>
            <a href={resultUrl} target="_blank" rel="noreferrer">{resultUrl}</a>
          </div>
        </div>
      )}

      <div style={{ background: '#000', color: '#0f0', padding: 16, borderRadius: 8, fontFamily: 'monospace', fontSize: 12, maxHeight: 300, overflow: 'auto' }}>
        {logs.length === 0 ? <div>等待操作...</div> : logs.map((l, i) => <div key={i}>{l}</div>)}
      </div>
    </div>
  )
}

const btnStyle = {
  padding: '8px 16px',
  border: 'none',
  borderRadius: 4,
  background: '#2196f3',
  color: 'white',
  cursor: 'pointer',
}
