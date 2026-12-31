// ── 断点续传真实演示：直连 mall-admin 后端 5 个接口 ───────────────────────────
// 接口签名对应 p-mall/mall-admin OssController:
//   POST /oss/multipart/init          (form: fileName)
//   POST /oss/multipart/upload        (query: uploadId, partNum; form: file)
//   GET  /oss/multipart/parts         (query: uploadId)
//   POST /oss/multipart/complete      (query: uploadId; body: List<MultipartPart>)
//   DELETE /oss/multipart/abort       (query: uploadId)
// 响应统一包裹：{ code, message, data }，code === 200 视为成功

const RU_PART_SIZE = 5 * 1024 * 1024;  // 5MB（OSS 最小分片限制）

function ruFormatSize(bytes) {
  if (bytes < 1024) return bytes + ' B';
  if (bytes < 1048576) return (bytes / 1024).toFixed(1) + ' KB';
  if (bytes < 1073741824) return (bytes / 1048576).toFixed(2) + ' MB';
  return (bytes / 1073741824).toFixed(2) + ' GB';
}

function ruSleep(ms) { return new Promise(r => setTimeout(r, ms)); }

// ── axios 实例（走 vite proxy → localhost:8089） ──────────────────────────────

const ruHttp = axios.create({
  baseURL: '/',
  timeout: 0,  // 上传大文件不超时
});

// 拦截 CommonResult：code !== 200 转成异常
ruHttp.interceptors.response.use((res) => {
  const body = res.data;
  if (body && typeof body === 'object' && 'code' in body) {
    if (body.code === 200) return body.data;
    const err = new Error(body.message || ('OSS 错误 code=' + body.code));
    err.code = body.code;
    throw err;
  }
  return body;
});

// ── 5 个接口（与 p-mall/Frontend/src/api/oss.js 同签名） ──────────────────────

const ruOSS = {
  async initMultipart(fileName) {
    const fd = new URLSearchParams();
    fd.append('fileName', fileName);
    return ruHttp.post('/oss/multipart/init', fd);
  },
  async uploadPart(uploadId, partNum, chunk, onProgress) {
    const fd = new FormData();
    fd.append('file', chunk);
    return ruHttp.post('/oss/multipart/upload', fd, {
      params: { uploadId, partNum },
      onUploadProgress: (e) => onProgress?.(e.loaded, e.total),
    });
  },
  async listParts(uploadId) {
    return ruHttp.get('/oss/multipart/parts', { params: { uploadId } });
  },
  async completeMultipart(uploadId, parts) {
    return ruHttp.post('/oss/multipart/complete', parts, {
      params: { uploadId },
    });
  },
  async abortMultipart(uploadId) {
    return ruHttp.delete('/oss/multipart/abort', { params: { uploadId } });
  },
};

// ── Demo state ────────────────────────────────────────────────────────────────

const ruState = {
  file: null,
  uploadId: '',
  objectName: '',
  totalParts: 0,
  doneParts: 0,        // 已成功上传的分片数
  currentPart: 0,
  partProgress: 0,
  status: 'idle',      // idle | selected | uploading | paused | completing | done | error | cancelled
  cancelFlag: false,
  resultUrl: '',
  allParts: [],        // [{ partNum, eTag, size }]，用于 complete
};

// ── 平滑进度（参考 p-mall/Frontend ResumableUpload.jsx） ──────────────────────
let ruRealProgress = 0;
let ruDisplayProgress = 0;
let ruTickHandle = null;

// ── localStorage 持久化 uploadId，跨刷新恢复 ──────────────────────────────────

// 文件指纹：name + size + lastModified，作为断点续传的匹配依据
function ruFileFingerprint(file) {
  return `${file.name}::${file.size}::${file.lastModified}`;
}

function ruSaveState() {
  if (!ruState.uploadId || ruState.status === 'done' || ruState.status === 'cancelled') {
    localStorage.removeItem('ru-upload-state');
    return;
  }
  localStorage.setItem('ru-upload-state', JSON.stringify({
    uploadId: ruState.uploadId,
    objectName: ruState.objectName,
    fingerprint: ruState.file ? ruFileFingerprint(ruState.file) : '',
    fileName: ruState.file?.name,
    fileSize: ruState.file?.size,
    fileLastModified: ruState.file?.lastModified,
    fileType: ruState.file?.type,
    totalParts: ruState.totalParts,
  }));
}

function ruLoadState() {
  try {
    const raw = localStorage.getItem('ru-upload-state');
    return raw ? JSON.parse(raw) : null;
  } catch { return null; }
}

function ruClearState() {
  localStorage.removeItem('ru-upload-state');
}

// ── 秒传缓存：fingerprint → { url, size, fileName, time } ─────────────────────
// 成功上传后缓存指纹与 URL，再次选同一文件直接返回 URL，不重新上传
const RU_INSTANT_KEY = 'ru-instant-cache';
const RU_INSTANT_TTL = 7 * 24 * 3600 * 1000;  // 7 天

function ruLoadInstantCache() {
  try {
    const raw = localStorage.getItem(RU_INSTANT_KEY);
    if (!raw) return {};
    const obj = JSON.parse(raw);
    // 清理过期条目
    const now = Date.now();
    const cleaned = {};
    for (const [fp, info] of Object.entries(obj)) {
      if (info && now - info.time < RU_INSTANT_TTL) cleaned[fp] = info;
    }
    return cleaned;
  } catch { return {}; }
}

function ruSaveInstant(fp, url, size, fileName) {
  const cache = ruLoadInstantCache();
  cache[fp] = { url, size, fileName, time: Date.now() };
  localStorage.setItem(RU_INSTANT_KEY, JSON.stringify(cache));
}

function ruLookupInstant(fp) {
  const cache = ruLoadInstantCache();
  return cache[fp] || null;
}

function ruClearInstant() {
  localStorage.removeItem(RU_INSTANT_KEY);
}

// ── 平滑进度计算（参考 p-mall ResumableUpload.jsx 的缓动动画） ─────────────────
function ruComputeRealProgress() {
  if (ruState.totalParts === 0) return 0;
  return (ruState.doneParts + ruState.partProgress / 100) / ruState.totalParts * 100;
}

function ruStartTick() {
  if (ruTickHandle) return;
  ruTickHandle = setInterval(() => {
    const real = ruComputeRealProgress();
    ruRealProgress = real;
    let cur = ruDisplayProgress;
    let next;
    if (ruState.status === 'done') {
      next = 100;
    } else if (cur < real) {
      // 落后真实进度 → 快速追赶（参考 p-mall）
      next = Math.min(real, cur + Math.max(0.3, (real - cur) * 0.3));
    } else {
      // 领先或等于 → 缓慢爬升，保持"一直在走"
      // 上限 = real + 5%（不超过 99），避免脱离真实进度太远
      const ceiling = Math.min(99, real + 5);
      if (cur >= ceiling) return;  // 到顶了，等真实进度追上
      next = Math.min(ceiling, cur + Math.max(0.1, (ceiling - cur) * 0.1));
    }
    ruDisplayProgress = next;
    ruRenderProgress();
  }, 100);
}

function ruStopTick() {
  if (ruTickHandle) {
    clearInterval(ruTickHandle);
    ruTickHandle = null;
  }
}

// 同步真实进度到 display（用于非上传态切换，避免显示值落后）
function ruSyncDisplayToReal() {
  const real = ruComputeRealProgress();
  ruRealProgress = real;
  if (ruDisplayProgress < real) {
    ruDisplayProgress = real;
  }
}

function ruRenderProgress() {
  const bar = document.getElementById('ru-bar');
  const pct = document.getElementById('ru-pct');
  const text = document.getElementById('ru-progress-text');
  const sub = document.getElementById('ru-progress-sub');
  if (!bar || !pct) return;
  const overall = ruState.status === 'done' ? 100 : ruDisplayProgress;
  bar.style.width = overall.toFixed(1) + '%';
  bar.classList.toggle('done', ruState.status === 'done');
  pct.textContent = overall.toFixed(1) + '%';
  if (text) {
    text.textContent = `${overall.toFixed(1)}% (${ruState.doneParts}/${ruState.totalParts || 0} 片完成)`;
  }
  if (sub) {
    let s = '等待开始...';
    if (ruState.status === 'uploading') {
      s = `当前分片 ${ruState.currentPart}/${ruState.totalParts}: ${ruState.partProgress.toFixed(1)}%`;
    } else if (ruState.status === 'completing') {
      s = '正在合并分片，请稍候...';
    } else if (ruState.status === 'done') {
      s = '上传完成 ✅';
    } else if (ruState.status === 'paused') {
      s = `已暂停（已完成 ${ruState.doneParts}/${ruState.totalParts} 片）`;
    } else if (ruState.status === 'error') {
      s = '上传出错，可点击"续传"重试';
    } else if (ruState.status === 'cancelled') {
      s = '已取消，OSS 分片已清理';
    } else if (ruState.status === 'selected') {
      s = `已选文件，${ruState.totalParts} 片待上传`;
    }
    sub.textContent = s;
  }
}

// ── UI 与日志 ─────────────────────────────────────────────────────────────────

function ruLog(msg, type = 'info') {
  const el = document.getElementById('ru-logs');
  if (!el) return;
  const empty = el.querySelector('.ru-logs-empty');
  if (empty) empty.remove();
  const time = new Date().toLocaleTimeString();
  const line = document.createElement('div');
  line.className = 'ru-log-line' + (type === 'error' ? ' ru-log-err' : '');
  line.textContent = `[${time}] ${msg}`;
  el.appendChild(line);
  el.scrollTop = el.scrollHeight;
}

function ruUpdateUI() {
  const $ = (id) => document.getElementById(id);
  if (!$('ru-status')) return;
  $('ru-name').textContent = ruState.file?.name || '-';
  $('ru-size').textContent = ruState.file ? ruFormatSize(ruState.file.size) : '-';
  $('ru-total').textContent = ruState.totalParts || '-';
  $('ru-done').textContent = ruState.doneParts;
  $('ru-status').textContent = ruState.status;
  $('ru-uploadid').textContent = ruState.uploadId || '-';
  $('ru-curpart').textContent = ruState.status === 'uploading'
    ? `${ruState.currentPart}/${ruState.totalParts} (${ruState.partProgress.toFixed(0)}%)`
    : '-';

  // 进度条平滑动画：uploading/completing 跑 tick，其他状态停 tick 并同步真实值
  if (ruState.status === 'uploading' || ruState.status === 'completing') {
    ruStartTick();
  } else {
    ruStopTick();
    if (ruState.status === 'done') {
      ruDisplayProgress = 100;
      ruRealProgress = 100;
    } else if (ruState.status === 'cancelled' || ruState.status === 'idle') {
      ruDisplayProgress = 0;
      ruRealProgress = 0;
    } else {
      // paused / selected / error：同步到真实进度，避免显示落后
      ruSyncDisplayToReal();
    }
    ruRenderProgress();
  }

  const enable = (id, cond) => { const b = $(id); if (b) b.disabled = !cond; };
  enable('ru-start', ruState.file && ['idle', 'selected', 'cancelled', 'error'].includes(ruState.status));
  enable('ru-pause', ruState.status === 'uploading');
  enable('ru-resume', ruState.file && ruState.uploadId && ['paused', 'error'].includes(ruState.status));
  enable('ru-cancel', !!ruState.uploadId && ruState.status !== 'done' && ruState.status !== 'cancelled');
  const res = $('ru-result');
  if (res) {
    if (ruState.resultUrl && ruState.status === 'done') {
      res.innerHTML = `<div class="ru-result-ok">✅ OSS 合并成功（${ruFormatSize(ruState.file.size)}）</div><a class="ru-result-link" href="${ruState.resultUrl}" target="_blank" rel="noreferrer">在 OSS 查看 →</a>`;
    } else {
      res.innerHTML = '';
    }
  }
  const conn = $('ru-conn');
  if (conn) conn.textContent = '已连接 localhost:8089';
  ruSaveState();
}

// ── 核心流程 ──────────────────────────────────────────────────────────────────

async function ruSetFile(file) {
  // 用指纹（name + size + lastModified）匹配
  const fp = ruFileFingerprint(file);

  // ① 秒传：检查是否已成功上传过（指纹命中）
  const instant = ruLookupInstant(fp);
  if (instant && instant.url) {
    ruState.file = file;
    ruState.uploadId = '';
    ruState.objectName = '';
    ruState.totalParts = Math.ceil(file.size / RU_PART_SIZE);
    ruState.doneParts = ruState.totalParts;
    ruState.currentPart = 0;
    ruState.partProgress = 0;
    ruState.allParts = [];
    ruState.status = 'done';
    ruState.resultUrl = instant.url;
    ruRealProgress = 100;
    ruDisplayProgress = 100;
    ruLog(`✅ 秒传命中：指纹 ${fp} 已上传过`);
    ruLog(`直接复用 URL：${instant.url}`);
    ruUpdateUI();
    return;
  }

  // ② 断点续传：检查 localStorage 中未完成的上传
  const saved = ruLoadState();
  if (saved && saved.fingerprint === fp && saved.uploadId) {
    ruState.file = file;
    ruState.uploadId = saved.uploadId;
    ruState.objectName = saved.objectName || '';
    ruState.totalParts = saved.totalParts;
    ruState.allParts = [];
    ruState.doneParts = 0;
    ruState.currentPart = 0;
    ruState.partProgress = 0;
    ruState.status = 'paused';
    ruState.resultUrl = '';
    // 暂停态：显示真实进度 0（续传前 listParts 才知道已传多少）
    ruRealProgress = 0;
    ruDisplayProgress = 0;
    ruLog(`检测到同一文件的未完成上传（指纹匹配）：uploadId=${saved.uploadId.slice(0, 12)}...`);
    ruLog('点击"续传"将调用 listParts 查询 OSS 已传分片，从下一片继续');
    ruUpdateUI();
    return;
  }

  // ③ 全新上传
  ruState.file = file;
  ruState.uploadId = '';
  ruState.objectName = '';
  ruState.totalParts = Math.ceil(file.size / RU_PART_SIZE);
  ruState.doneParts = 0;
  ruState.currentPart = 0;
  ruState.partProgress = 0;
  ruState.allParts = [];
  ruState.status = 'selected';
  ruState.resultUrl = '';
  ruRealProgress = 0;
  ruDisplayProgress = 0;
  ruLog(`已选择文件：${file.name}（${ruFormatSize(file.size)}），将切分为 ${ruState.totalParts} 片`);
  ruLog(`指纹：${fp}`);
  ruUpdateUI();
}

function ruSlice(file, index) {
  const start = index * RU_PART_SIZE;
  const end = Math.min(start + RU_PART_SIZE, file.size);
  return file.slice(start, end);
}

async function ruUploadLoop(startPart) {
  for (let i = startPart; i <= ruState.totalParts; i++) {
    if (ruState.cancelFlag) {
      ruState.status = 'paused';
      ruLog(`已暂停，已完成 ${ruState.doneParts}/${ruState.totalParts} 片`);
      ruUpdateUI();
      return;
    }
    ruState.currentPart = i;
    ruState.partProgress = 0;
    ruUpdateUI();
    const chunk = ruSlice(ruState.file, i - 1);
    ruLog(`上传分片 ${i}/${ruState.totalParts}（${ruFormatSize(chunk.size)}）→ POST /oss/multipart/upload`);
    const data = await ruOSS.uploadPart(ruState.uploadId, i, chunk, (loaded, total) => {
      ruState.partProgress = total > 0 ? (loaded / total) * 100 : 0;
      ruUpdateUI();
    });
    // 后端返回 { partNum, etag, size }
    ruState.allParts.push({
      partNum: data.partNum,
      etag: data.etag,
      size: data.size,
    });
    ruState.doneParts = i;
    ruLog(`分片 ${i} 完成：eTag=${data.etag.slice(0, 16)}...`);
    ruUpdateUI();
  }
  ruState.status = 'completing';
  ruUpdateUI();
  ruLog('所有分片上传完成，调用 complete 合并 → POST /oss/multipart/complete');
  const completeData = await ruOSS.completeMultipart(ruState.uploadId, ruState.allParts);
  ruState.resultUrl = completeData.url;
  ruState.status = 'done';
  ruLog(`合并成功：${completeData.url}`);
  // 写入秒传缓存：指纹 → URL
  if (ruState.file) {
    ruSaveInstant(
      ruFileFingerprint(ruState.file),
      completeData.url,
      completeData.size || ruState.file.size,
      ruState.file.name
    );
    ruLog('已写入秒传缓存，下次选同一文件将直接秒传');
  }
  ruUpdateUI();
  ruClearState();
}

async function ruStart() {
  if (!ruState.file) return;
  ruState.cancelFlag = false;
  ruState.status = 'uploading';
  // 重置进度：开始新上传时，真实进度和显示进度都从 0 开始
  ruRealProgress = 0;
  ruDisplayProgress = 0;
  ruState.doneParts = 0;
  ruState.allParts = [];
  ruUpdateUI();
  try {
    ruLog(`初始化 → POST /oss/multipart/init (fileName=${ruState.file.name})`);
    const initData = await ruOSS.initMultipart(ruState.file.name);
    ruState.uploadId = initData.uploadId;
    ruState.objectName = initData.objectName;
    ruLog(`初始化成功：uploadId=${initData.uploadId.slice(0, 16)}...，objectName=${initData.objectName}`);
    ruUpdateUI();
    await ruUploadLoop(1);
  } catch (err) {
    ruLog(`错误：${err.message}`, 'error');
    ruState.status = 'error';
    ruUpdateUI();
  }
}

async function ruResume() {
  if (!ruState.file || !ruState.uploadId) return;
  ruState.cancelFlag = false;
  ruState.status = 'uploading';
  ruUpdateUI();
  try {
    ruLog(`查询已上传分片 → GET /oss/multipart/parts?uploadId=...`);
    const uploaded = await ruOSS.listParts(ruState.uploadId);
    // 后端返回 [{ partNum, eTag, size }]，按 partNum 升序
    uploaded.sort((a, b) => a.partNum - b.partNum);
    ruState.allParts = uploaded.map(p => ({
      partNum: p.partNum,
      etag: p.etag,
      size: p.size,
    }));
    ruState.doneParts = uploaded.length;
    // listParts 返回后，真实进度立刻更新；显示进度从 0 开始追赶真实进度
    ruRealProgress = ruComputeRealProgress();
    ruDisplayProgress = 0;
    ruLog(`OSS 上已有 ${uploaded.length}/${ruState.totalParts} 片，从第 ${uploaded.length + 1} 片继续`);
    ruUpdateUI();
    await ruUploadLoop(uploaded.length + 1);
  } catch (err) {
    // uploadId 过期或无效
    ruLog(`续传失败：${err.message}`, 'error');
    if (err.code && err.code !== 200) {
      ruLog('uploadId 可能已过期，请重新"开始上传"');
      ruState.uploadId = '';
      ruState.status = 'error';
    } else {
      ruState.status = 'error';
    }
    ruUpdateUI();
  }
}

function ruPause() {
  ruState.cancelFlag = true;
}

async function ruCancel() {
  if (!ruState.uploadId) return;
  ruState.cancelFlag = true;
  try {
    ruLog('取消上传，清理 OSS 上的分片 → DELETE /oss/multipart/abort');
    await ruOSS.abortMultipart(ruState.uploadId);
    ruLog('已取消，OSS 上的分片已清理');
  } catch (err) {
    ruLog(`取消失败：${err.message}`, 'error');
  }
  ruState.status = 'cancelled';
  ruState.uploadId = '';
  ruState.objectName = '';
  ruState.doneParts = 0;
  ruState.currentPart = 0;
  ruState.partProgress = 0;
  ruState.allParts = [];
  ruRealProgress = 0;
  ruDisplayProgress = 0;
  ruClearState();
  ruUpdateUI();
}

// ── 事件委托（脚本加载时注册一次） ────────────────────────────────────────────

let _ruBound = false;
function ruBindEvents() {
  if (_ruBound) return;
  _ruBound = true;
  document.addEventListener('change', (e) => {
    if (e.target.id === 'ru-file') {
      const f = e.target.files?.[0];
      if (f) ruSetFile(f);
    }
  });
  document.addEventListener('click', (e) => {
    const btn = e.target.closest('[data-ru-action]');
    if (!btn) return;
    const action = btn.dataset.ruAction;
    if (action === 'start') ruStart();
    else if (action === 'pause') ruPause();
    else if (action === 'resume') ruResume();
    else if (action === 'cancel') ruCancel();
    else if (action === 'clear-instant') {
      ruClearInstant();
      ruLog('已清空秒传缓存');
    }
  });
}
ruBindEvents();

// ── 注入 demo 专属 CSS（仅一次） ──────────────────────────────────────────────

if (!document.getElementById('ru-demo-style')) {
  const style = document.createElement('style');
  style.id = 'ru-demo-style';
  style.textContent = `
    .ru-demo { border: 1px solid var(--border); border-radius: 8px; padding: 16px; background: var(--bg-overlay); }
    .ru-demo-hint { font-size: 12.5px; color: var(--text-secondary); margin-bottom: 12px; padding: 8px 12px; background: var(--bg); border-left: 3px solid var(--accent-light); border-radius: 4px; line-height: 1.6; }
    .ru-conn-row { font-size: 11px; color: var(--green); margin-bottom: 10px; font-family: var(--font-code); }
    .ru-conn-row::before { content: '● '; }
    .ru-file-row { display: flex; align-items: center; gap: 12px; margin-bottom: 12px; flex-wrap: wrap; }
    .ru-part-hint { font-size: 11px; color: var(--text-secondary); }
    .ru-info-grid { display: grid; grid-template-columns: repeat(3, 1fr); gap: 8px; margin-bottom: 12px; }
    .ru-info-grid > div { display: flex; flex-direction: column; gap: 2px; padding: 6px 10px; background: var(--bg); border-radius: 4px; }
    .ru-info-label { color: var(--text-secondary); font-size: 11px; }
    .ru-info-grid b { font-weight: 500; color: var(--text-primary); font-size: 12.5px; word-break: break-all; }
    .ru-uploadid-row { font-size: 11px; color: var(--text-secondary); margin-bottom: 12px; word-break: break-all; }
    .ru-uploadid-row code { font-family: var(--font-code); font-size: 11px; background: var(--bg); padding: 1px 6px; border-radius: 3px; color: var(--accent-light); }
    .ru-progress { margin-bottom: 8px; }
    .ru-progress-row { display: flex; align-items: center; gap: 12px; margin-bottom: 6px; font-size: 12px; color: var(--text-secondary); }
    .ru-progress-label { font-family: var(--font-code); flex-shrink: 0; }
    .ru-bar-track { flex: 1; height: 20px; background: var(--bg); border-radius: 10px; overflow: hidden; border: 1px solid var(--border); }
    .ru-bar-fill { height: 100%; width: 0%; background: linear-gradient(90deg, #4caf50, #66bb6a); transition: width 0.1s linear; }
    .ru-bar-fill.done { background: #4caf50; }
    .ru-pct { font-family: var(--font-code); font-size: 12px; color: var(--text-primary); min-width: 56px; text-align: right; }
    .ru-progress-sub { font-size: 11px; color: var(--text-secondary); margin: 4px 0 12px; padding-left: 2px; min-height: 16px; }
    .ru-actions { display: flex; gap: 8px; margin-bottom: 12px; flex-wrap: wrap; }
    .ru-btn { padding: 6px 14px; border: 1px solid var(--border); border-radius: 4px; background: var(--bg); color: var(--text-primary); font-family: var(--font-ui); font-size: 12.5px; cursor: pointer; transition: all 0.15s; }
    .ru-btn:hover:not(:disabled) { border-color: var(--accent-light); }
    .ru-btn:disabled { opacity: 0.4; cursor: not-allowed; }
    .ru-btn-primary { background: #4caf50; color: white; border-color: #4caf50; }
    .ru-btn-warn { background: #ff9800; color: white; border-color: #ff9800; }
    .ru-btn-danger { background: #f44336; color: white; border-color: #f44336; }
    .ru-result { margin-bottom: 12px; }
    .ru-result-ok { padding: 8px 12px; background: rgba(76,175,80,0.1); border: 1px solid #4caf50; border-radius: 4px; font-size: 12.5px; color: var(--text-primary); margin-bottom: 6px; }
    .ru-result-link { display: inline-block; padding: 4px 10px; background: var(--accent-light); color: white; border-radius: 4px; text-decoration: none; font-size: 12px; }
    .ru-logs { background: #1e1e1e; color: #0f0; padding: 10px 12px; border-radius: 4px; font-family: var(--font-code); font-size: 11px; max-height: 200px; overflow-y: auto; line-height: 1.6; }
    .ru-logs-empty { color: #888; }
    .ru-log-line { word-break: break-all; }
    .ru-log-err { color: #ff6b6b; }
    @media (max-width: 700px) { .ru-info-grid { grid-template-columns: repeat(2, 1fr); } }
  `;
  document.head.appendChild(style);
}

// ── 渲染函数 ──────────────────────────────────────────────────────────────────

function renderResumableUpload(t) {

  // ── 场景描述 ────────────────────────────────────────────────────────────────

  const scenarioBox = `
    <div class="biz-scenario">
      <div class="biz-scenario-title">📍 场景描述</div>
      <div class="biz-scenario-row">
        <span class="biz-scenario-label">活动</span>
        <span>商家后台上传大促素材 / 用户上传视频，单文件 <strong>500MB~5GB</strong>，网络抖动、手动暂停、页面刷新后<strong>不能从头重传</strong></span>
      </div>
      <div class="biz-problem-row">
        <div class="biz-problem-card">
          <div class="biz-problem-card-title">⚠️ 整体上传的痛点</div>
          <div class="biz-problem-card-desc">大文件 HTTP 超时；网络抖动重传整个文件；刷新页面进度归零；占带宽影响其他业务</div>
        </div>
        <div class="biz-problem-card">
          <div class="biz-problem-card-title">⚠️ 分片但无续传的痛点</div>
          <div class="biz-problem-card-desc">分片解决了大文件，但中断后已传分片丢失，仍要重传所有分片</div>
        </div>
      </div>
      <p style="margin-top:8px;font-size:12px;color:var(--text-secondary)">核心矛盾：<strong style="color:var(--text-primary)">大文件 + 弱网络 + 可中断</strong>。下方演示区直连 mall-admin 的 OSS Multipart 5 个接口，真实分片上传到阿里云 OSS；后面四个 Tab 是方案原理。</p>
    </div>`;

  // ── 在线演示（真实接口） ─────────────────────────────────────────────────────

  const demoBox = `
    <div class="ru-demo">
      <div class="ru-demo-hint">
        💡 真实分片上传到阿里云 OSS（通过 mall-admin 后端 5 个接口）。<br>
        <strong>试这个流程：</strong>选文件 → 开始上传 → 中途暂停 → 刷新页面 → 重新选同一文件 → 续传，listParts 查出 OSS 已传分片，跳过不重传。
      </div>
      <div class="ru-conn-row" id="ru-conn">已连接 localhost:8089</div>
      <div class="ru-file-row">
        <input type="file" id="ru-file">
        <span class="ru-part-hint">每片 ${ruFormatSize(RU_PART_SIZE)}（OSS 最小分片限制）</span>
      </div>
      <div class="ru-info-grid">
        <div><span class="ru-info-label">文件名</span><b id="ru-name">-</b></div>
        <div><span class="ru-info-label">大小</span><b id="ru-size">-</b></div>
        <div><span class="ru-info-label">总分片</span><b id="ru-total">-</b></div>
        <div><span class="ru-info-label">已传片数</span><b id="ru-done">0</b></div>
        <div><span class="ru-info-label">状态</span><b id="ru-status">idle</b></div>
        <div><span class="ru-info-label">当前分片</span><b id="ru-curpart">-</b></div>
      </div>
      <div class="ru-uploadid-row">uploadId: <code id="ru-uploadid">-</code></div>
      <div class="ru-progress">
        <div class="ru-progress-row">
          <span class="ru-progress-label">总进度:</span>
          <span id="ru-progress-text">0.0% (0/0 片完成)</span>
          <span style="flex:1"></span>
          <span class="ru-pct" id="ru-pct">0.0%</span>
        </div>
        <div class="ru-bar-track"><div class="ru-bar-fill" id="ru-bar"></div></div>
        <div class="ru-progress-sub" id="ru-progress-sub">等待开始...</div>
      </div>
      <div class="ru-actions">
        <button id="ru-start" data-ru-action="start" class="ru-btn ru-btn-primary" disabled>开始上传</button>
        <button id="ru-pause" data-ru-action="pause" class="ru-btn" disabled>暂停</button>
        <button id="ru-resume" data-ru-action="resume" class="ru-btn ru-btn-warn" disabled>续传</button>
        <button id="ru-cancel" data-ru-action="cancel" class="ru-btn ru-btn-danger" disabled>取消并清理</button>
        <button id="ru-clear-instant" data-ru-action="clear-instant" class="ru-btn" title="清空秒传缓存">清空秒传缓存</button>
      </div>
      <div id="ru-result" class="ru-result"></div>
      <div class="ru-logs" id="ru-logs"><div class="ru-logs-empty">等待操作...</div></div>
    </div>`;

  // ── Tabs + 四个分屏面板（方案原理） ──────────────────────────────────────────

  const tabsBar = `
    <div class="biz-tabs">
      <button class="biz-tab active" data-tab="t1"><span class="biz-tab-num">1</span>简单上传</button>
      <button class="biz-tab" data-tab="t2"><span class="biz-tab-num">2</span>分片上传</button>
      <button class="biz-tab" data-tab="t3"><span class="biz-tab-num">3</span>断点续传</button>
      <button class="biz-tab" data-tab="t4"><span class="biz-tab-num">4</span>生产级增强</button>
    </div>`;

  // ── Tab 1: 简单上传 ──────────────────────────────────────────────────────────

  const tab1 = `
    <div class="biz-tab-panel active" id="t1">
      <div class="biz-split">
        <div class="biz-split-left">
          <div class="biz-layer-title">
            <span class="biz-layer-name">FormData 整体上传</span>
            <span class="biz-layer-tag biz-tag-green">最简单</span>
            <span class="biz-layer-tag biz-tag-yellow">小文件</span>
          </div>
          <div class="biz-arch">
            <span class="biz-arch-node biz-arch-user">User</span><span class="biz-arch-arrow">→</span>
            <span class="biz-arch-node biz-arch-api">API</span><span class="biz-arch-arrow">→</span>
            <span class="biz-arch-node biz-arch-db">OSS / 存储</span>
          </div>
          <p style="font-size:12.5px;color:var(--text-secondary);margin:6px 0">一个 <code style="font-family:var(--font-code);font-size:11.5px;background:var(--bg-overlay);border:1px solid var(--border);border-radius:4px;padding:1px 6px;color:var(--accent-light)">FormData</code> 把整个文件 POST 给后端。浏览器自带上传进度事件，代码 5 行。</p>
          <p style="font-size:12.5px;color:var(--text-secondary);margin:6px 0"><strong style="color:var(--text-primary)">阈值：</strong>小于 <strong>10MB</strong> 用简单上传完全够用；超过 50MB 就要考虑分片。</p>
          <div class="biz-pros-cons">
            <div class="biz-pros">
              <div class="biz-pros-title">优势</div>
              <ul>
                <li>实现最简单，5 行代码</li>
                <li>后端无需分片逻辑</li>
                <li>小文件性能好</li>
              </ul>
            </div>
            <div class="biz-cons">
              <div class="biz-cons-title">问题</div>
              <ul>
                <li>大文件 HTTP 超时（网关 60s/120s）</li>
                <li>网络抖动 → 整个文件重传</li>
                <li>刷新页面进度归零</li>
                <li>占带宽，影响其他请求</li>
              </ul>
            </div>
          </div>
        </div>
        <div class="biz-split-right">
          ${codeBlock('JS · FormData 整体上传', 'dot-green', 'javascript',
`async function simpleUpload(file, onProgress) {
  const fd = new FormData();
  fd.append('file', file);
  const res = await axios.post('/oss/upload', fd, {
    onUploadProgress: (e) => {
      // 浏览器原生进度事件
      onProgress?.(e.loaded, e.total);
    },
  });
  return res.data;
}

// 调用
simpleUpload(file, (loaded, total) => {
  setProgress((loaded / total * 100).toFixed(1));
});`)}
        </div>
      </div>
    </div>`;

  // ── Tab 2: 分片上传 ──────────────────────────────────────────────────────────

  const tab2 = `
    <div class="biz-tab-panel" id="t2">
      <div class="biz-split">
        <div class="biz-split-left">
          <div class="biz-layer-title">
            <span class="biz-layer-name">File.slice 切片 + 串行上传</span>
            <span class="biz-layer-tag biz-tag-green">支持大文件</span>
            <span class="biz-layer-tag biz-tag-yellow">中断重头</span>
          </div>
          <div class="biz-arch">
            <span class="biz-arch-node biz-arch-user">User</span><span class="biz-arch-arrow">→</span>
            <span class="biz-arch-node biz-arch-api">切片 1→2→...→N</span><span class="biz-arch-arrow">→</span>
            <span class="biz-arch-node biz-arch-db">OSS 合并</span>
          </div>
          <p style="font-size:12.5px;color:var(--text-secondary);margin:6px 0">用 <code style="font-family:var(--font-code);font-size:11.5px;background:var(--bg-overlay);border:1px solid var(--border);border-radius:4px;padding:1px 6px;color:var(--accent-light)">File.slice</code> 把大文件切成 5MB 一片，逐片上传。单片失败只需重传该片，整个文件不被一个 HTTP 请求卡死。</p>
          <p style="font-size:12.5px;color:var(--text-secondary);margin:6px 0"><strong style="color:var(--text-primary)">关键点：</strong>分片大小通常 <strong>5MB</strong>（OSS 最小分片限制）；分片编号从 1 开始；最后调 complete 合并。</p>
          <div class="biz-pros-cons">
            <div class="biz-pros">
              <div class="biz-pros-title">优势</div>
              <ul>
                <li>支持大文件（GB 级）</li>
                <li>单片失败只重传该片</li>
                <li>进度可量化（已传片数）</li>
              </ul>
            </div>
            <div class="biz-cons">
              <div class="biz-cons-title">问题</div>
              <ul>
                <li>刷新页面 / 关浏览器 → 进度丢失</li>
                <li>已传分片信息只在内存里</li>
                <li>串行上传慢，未利用并发</li>
              </ul>
            </div>
          </div>
        </div>
        <div class="biz-split-right">
          ${codeBlock('JS · 切片 + 串行上传', 'dot-yellow', 'javascript',
`const PART_SIZE = 5 * 1024 * 1024;  // 5MB

function sliceFile(file, index) {
  const start = index * PART_SIZE;
  const end = Math.min(start + PART_SIZE, file.size);
  return file.slice(start, end);   // Blob.slice 不读内存
}

async function chunkedUpload(file, onProgress) {
  const total = Math.ceil(file.size / PART_SIZE);
  const parts = [];

  for (let i = 1; i <= total; i++) {
    const chunk = sliceFile(file, i - 1);
    const res = await uploadPart(i, chunk, (loaded, t) => {
      // 单片进度
      const overall = (parts.length + loaded / t) / total * 100;
      onProgress(overall);
    });
    parts.push(res.data);   // { partNumber, etag }
  }

  // 通知后端合并所有分片
  await completeMultipart(parts);
  log('上传完成');
`)}
        </div>
      </div>
    </div>`;

  // ── Tab 3: 断点续传（对应上方演示区） ────────────────────────────────────────

  const tab3 = `
    <div class="biz-tab-panel" id="t3">
      <div class="biz-split">
        <div class="biz-split-left">
          <div class="biz-layer-title">
            <span class="biz-layer-name">OSS Multipart 五步 API</span>
            <span class="biz-layer-tag biz-tag-green">可中断</span>
            <span class="biz-layer-tag biz-tag-yellow">可恢复</span>
          </div>
          <div class="biz-arch">
            <span class="biz-arch-node biz-arch-user">User</span><span class="biz-arch-arrow">→</span>
            <span class="biz-arch-node biz-arch-api">① init</span><span class="biz-arch-arrow">→</span>
            <span class="biz-arch-node biz-arch-redis">② upload (×N)</span><span class="biz-arch-arrow">→</span>
            <span class="biz-arch-node biz-arch-api">③ list</span><span class="biz-arch-arrow">→</span>
            <span class="biz-arch-node biz-arch-api">④ complete</span>
          </div>
          <p style="font-size:12.5px;color:var(--text-secondary);margin:6px 0">在 Tab 2 基础上引入 <strong style="color:var(--text-primary)">uploadId</strong> 作为这次上传的"会话 ID"。中断后用 <code style="font-family:var(--font-code);font-size:11.5px;background:var(--bg-overlay);border:1px solid var(--border);border-radius:4px;padding:1px 6px;color:var(--accent-light)">listParts</code> 查出 OSS 已传分片，跳过已传的，从下一片继续。<strong style="color:var(--text-primary)">上方演示区用的就是这套逻辑</strong>。</p>
          <p style="font-size:12.5px;color:var(--text-secondary);margin:6px 0"><strong style="color:var(--text-primary)">五步 API：</strong>init（拿 uploadId）→ upload（逐片）→ list（查已传）→ complete（合并）→ abort（取消清理）。</p>
          <div class="biz-pros-cons">
            <div class="biz-pros">
              <div class="biz-pros-title">优势</div>
              <ul>
                <li>刷新/关浏览器/断网都能续</li>
                <li>已传分片不重传，省带宽</li>
                <li>abort 主动清理 OSS 残留</li>
              </ul>
            </div>
            <div class="biz-cons">
              <div class="biz-cons-title">问题</div>
              <ul>
                <li>需要后端配合（5 个接口）</li>
                <li>uploadId 要持久化到本地</li>
                <li>串行上传，未并发</li>
              </ul>
            </div>
          </div>
        </div>
        <div class="biz-split-right">
          ${codeBlock('JS · 续传核心：listParts 跳过已传', 'dot-orange', 'javascript',
`async function resumeUpload(file, uploadId, onProgress) {
  // ① 查询 OSS 上已上传的分片
  const listRes = await listParts(uploadId);
  const uploaded = listRes.data || [];
  log('已上传 ' + uploaded.length + ' 片');

  const total = Math.ceil(file.size / PART_SIZE);
  const allParts = [...uploaded];

  // ② 从下一片继续，跳过已传
  const nextNum = uploaded.length + 1;
  for (let i = nextNum; i <= total; i++) {
    const chunk = sliceFile(file, i - 1);
    const res = await uploadPart(uploadId, i, chunk,
      (loaded, t) => onProgress(
        (allParts.length + loaded / t) / total * 100
      )
    );
    allParts.push(res.data);
  }

  // ③ 全部完成，提交合并
  const completeRes = await completeMultipart(uploadId, allParts);
  return completeRes.data.url;
`)}
          <div style="margin-top:10px">
          ${codeBlock('JS · uploadId 持久化（localStorage）', 'dot-green', 'javascript',
`// 中断时把 uploadId 存本地，刷新后读出
function saveUploadId(fileName, uploadId) {
  localStorage.setItem(
    'upload:' + fileName,
    JSON.stringify({ uploadId, time: Date.now() })
  );
}

function loadUploadId(fileName) {
  const raw = localStorage.getItem('upload:' + fileName);
  if (!raw) return null;
  const { uploadId, time } = JSON.parse(raw);
  // 7 天过期（OSS uploadId 有效期）
  if (Date.now() - time > 7 * 24 * 3600 * 1000) {
    localStorage.removeItem('upload:' + fileName);
    return null;
  }
  return uploadId;
`)}
          </div>
        </div>
      </div>
    </div>`;

  // ── Tab 4: 生产级增强 ────────────────────────────────────────────────────────

  const tab4 = `
    <div class="biz-tab-panel" id="t4">
      <div class="biz-split">
        <div class="biz-split-left">
          <div class="biz-layer-title">
            <span class="biz-layer-name">秒传 + 并发 + 重试 + 平滑进度</span>
            <span class="biz-layer-tag biz-tag-green">生产级</span>
            <span class="biz-layer-tag biz-tag-red">复杂</span>
          </div>
          <div class="biz-arch">
            <span class="biz-arch-node biz-arch-user">User</span><span class="biz-arch-arrow">→</span>
            <span class="biz-arch-node biz-arch-api">MD5 秒传?</span><span class="biz-arch-arrow">→</span>
            <span class="biz-arch-node biz-arch-redis">并发池 (3~5)</span><span class="biz-arch-arrow">→</span>
            <span class="biz-arch-node biz-arch-api">重试 3 次</span>
          </div>
          <p style="font-size:12.5px;color:var(--text-secondary);margin:6px 0">面向生产环境。在 Tab 3 基础上叠加四层增强：</p>
          <p style="font-size:12.5px;color:var(--text-secondary);margin:6px 0"><strong style="color:var(--text-primary)">① 秒传</strong> — 上传前先算 MD5，后端查到相同 hash 直接返回 URL<br>
          <strong style="color:var(--text-primary)">② 并发上传</strong> — Promise 池控制 3~5 路并发，吞吐 ×3<br>
          <strong style="color:var(--text-primary)">③ 失败重试</strong> — 单片失败重试 3 次，仍失败才报错<br>
          <strong style="color:var(--text-primary)">④ 进度平滑</strong> — 真实进度 + 缓动动画，避免卡顿跳跃</p>
          <div class="biz-pros-cons">
            <div class="biz-pros">
              <div class="biz-pros-title">优势</div>
              <ul>
                <li>已存在文件秒传完成</li>
                <li>并发上传，吞吐高</li>
                <li>网络抖动自动重试</li>
                <li>进度体验丝滑</li>
              </ul>
            </div>
            <div class="biz-cons">
              <div class="biz-cons-title">代价</div>
              <ul>
                <li>MD5 计算耗时（大文件）</li>
                <li>并发控制复杂</li>
                <li>重试需要幂等保证</li>
              </ul>
            </div>
          </div>
        </div>
        <div class="biz-split-right">
          ${codeBlock('JS · Promise 并发池（3 路）', 'dot-orange', 'javascript',
`async function uploadWithPool(file, uploadId, parts, concurrency = 3) {
  const total = Math.ceil(file.size / PART_SIZE);
  let cursor = parts.length;   // 已传分片数，作为起点

  async function worker() {
    while (cursor < total) {
      const i = ++cursor;       // 抢占下一个分片号
      const chunk = sliceFile(file, i - 1);

      // 单片最多重试 3 次
      let retries = 0;
      while (retries < 3) {
        try {
          const res = await uploadPart(uploadId, i + 1, chunk);
          parts.push(res.data);
          break;
        } catch (err) {
          retries++;
          if (retries >= 3) throw err;
          await sleep(1000 * retries);  // 退避
        }
      }
    }
  }

  // 启动 N 个 worker 并发消费
  await Promise.all(
    Array.from({ length: concurrency }, () => worker())
  );

  return completeMultipart(uploadId, parts);
`)}
          <div style="margin-top:10px">
          ${codeBlock('JS · 秒传：MD5 比对', 'dot-green', 'javascript',
`async function tryInstantUpload(file) {
  // 大文件用 spark-md5 分片计算
  const hash = await computeMD5(file);

  // 问后端：这个 hash 的文件存在吗？
  const res = await checkFileExist(hash);
  if (res.data.exists) {
    return res.data.url;   // 秒传，无需上传
  }
  return null;             // 不存在，走正常分片
}

// 调用：先试秒传，失败再走分片
const url = await tryInstantUpload(file);
if (url) return url;
await chunkedUpload(file, ...);`)}
          </div>
        </div>
      </div>
    </div>`;

  // ── 对比表 ──────────────────────────────────────────────────────────────────

  const compareRows = [
    ['最大文件',    '< 50MB',      'GB 级',         'GB 级',          'GB 级'],
    ['中断恢复',    '❌ 重头',     '❌ 重头',       '✅ 续传',        '✅ 续传'],
    ['上传速度',    '慢',          '中（串行）',    '中（串行）',     '快（并发）'],
    ['失败重试',    '整体重传',    '单片重传',      '单片重传',       '自动重试 3 次'],
    ['后端接口',    '1 个',        '2 个',          '5 个',           '6+ 个'],
    ['实现复杂度',  '极低',        '低',            '中',             '高'],
    ['适用',        '头像/小图',   '中等文件',      '大文件上传',     '视频/素材库'],
  ];

  const compareTableHtml = `
    <div class="compare-card" style="grid-template-columns: 1fr 1fr 1fr 1fr 1fr">
      <div class="compare-card-header" style="grid-template-columns: 1fr 1fr 1fr 1fr 1fr">
        <div class="compare-card-header-cell desc">维度</div>
        <div class="compare-card-header-cell frontend">① 简单上传</div>
        <div class="compare-card-header-cell biz">② 分片上传</div>
        <div class="compare-card-header-cell biz">③ 断点续传</div>
        <div class="compare-card-header-cell biz">④ 生产级</div>
      </div>
      ${compareRows.map(([dim, a, b, c, d]) => `
        <div class="compare-card-row" style="grid-template-columns: 1fr 1fr 1fr 1fr 1fr">
          <div class="compare-card-cell desc" style="font-family:var(--font-ui);font-size:12.5px;color:var(--text-primary);font-weight:500">${escHtml(dim)}</div>
          <div class="compare-card-cell frontend">${escHtml(a)}</div>
          <div class="compare-card-cell biz">${escHtml(b)}</div>
          <div class="compare-card-cell biz">${escHtml(c)}</div>
          <div class="compare-card-cell biz">${escHtml(d)}</div>
        </div>`).join('')}
    </div>`;

  // ── 易混概念辨析 ─────────────────────────────────────────────────────────────

  const confusionBox = `
    <div class="biz-conclusion" style="margin-bottom:10px">
      <strong>易混概念辨析：</strong>
      <strong>分片上传</strong>=把大文件切片，<em>解决大文件传输</em>，但中断仍重头；
      <strong>断点续传</strong>=分片 + uploadId + listParts，<em>解决中断恢复</em>，已传不重传；
      <strong>秒传</strong>=MD5 比对，<em>解决重复上传</em>，文件已存在直接返回 URL。
      三者正交：可只分片、可分片+续传、可分片+续传+秒传。<strong>断点续传 ≠ 秒传</strong>——前者靠 uploadId 续，后者靠 MD5 跳过。
    </div>`;

  // ── 选型建议 ────────────────────────────────────────────────────────────────

  const conclusionBox = `
    <div class="biz-conclusion">
      <strong>选型建议：</strong>小文件（&lt;10MB）直接<strong>方案一</strong>；中等文件且无中断需求上<strong>方案二分片</strong>；大文件 / 弱网络 / 用户可能关闭页面上<strong>方案三断点续传</strong>（即上方演示的实现）；视频网站 / 素材库 / 高并发上传才上<strong>方案四</strong>。<strong>方案三的成本收益比最高</strong>——5 个接口换"中断不重传"，对用户体验提升最明显。秒传和并发是锦上添花，不是必需。
    </div>`;

  return articleShell(t, `
    ${section('场景描述', scenarioBox)}
    ${section('🚀 在线演示（真实 OSS 接口）', demoBox)}
    ${section('方案原理', tabsBar + tab1 + tab2 + tab3 + tab4)}
    ${section('方案对比', compareTableHtml)}
    ${section('易混概念', confusionBox)}
    ${section('选型建议', conclusionBox)}`);
}
