// ── 并发请求池演示：直连 mall-admin /test/concurrent 接口 ─────────────────────
// 接口签名：GET /test/concurrent?id=xxx&delay=N
// 后端 Thread.sleep(N) 后返回 { id, thread, startMs, endMs, elapsedMs, delay }

function cpFormatTime(ms) {
  if (ms < 1000) return ms + ' ms';
  return (ms / 1000).toFixed(2) + ' s';
}

// ── axios 实例（走 vite proxy → localhost:8089） ──────────────────────────────

const cpHttp = axios.create({ baseURL: '/', timeout: 0 });

cpHttp.interceptors.response.use((res) => {
  const body = res.data;
  if (body && typeof body === 'object' && 'code' in body) {
    if (body.code === 200) return body.data;
    const err = new Error(body.message || ('错误 code=' + body.code));
    err.code = body.code;
    throw err;
  }
  return body;
});

async function cpRequest(id, delay) {
  return cpHttp.get('/test/concurrent', { params: { id, delay } });
}

// ── 并发池核心：N 个 worker 抢占任务队列 ──────────────────────────────────────
// 与 p-mall/Frontend/src/components/ConcurrentTest.jsx runWithPool 同实现
async function cpRunPool(tasks, concurrency, onTaskStart, onTaskDone) {
  let cursor = 0;
  const results = new Array(tasks.length);
  const runners = Array.from(
    { length: Math.min(concurrency, tasks.length) },
    async () => {
      while (cursor < tasks.length) {
        const idx = cursor++;
        const task = tasks[idx];
        onTaskStart?.(idx);
        const t0 = performance.now();
        try {
          const res = await task();
          results[idx] = { ok: true, data: res, duration: performance.now() - t0 };
        } catch (err) {
          results[idx] = { ok: false, error: err.message, duration: performance.now() - t0 };
        }
        onTaskDone?.(idx, results[idx]);
      }
    }
  );
  await Promise.all(runners);
  return results;
}

// ── Demo state ────────────────────────────────────────────────────────────────

const cpState = {
  totalCount: 10,
  concurrency: 3,
  delay: 1000,
  running: false,
  results: [],
  activeCount: 0,
  summary: null,
};

function cpLog(msg) {
  const el = document.getElementById('cp-logs');
  if (!el) return;
  const empty = el.querySelector('.cp-logs-empty');
  if (empty) empty.remove();
  const time = new Date().toLocaleTimeString();
  const line = document.createElement('div');
  line.className = 'cp-log-line';
  line.textContent = `[${time}] ${msg}`;
  el.appendChild(line);
  el.scrollTop = el.scrollHeight;
}

function cpUpdateUI() {
  const $ = (id) => document.getElementById(id);
  if (!$('cp-active')) return;
  $('cp-active').textContent = cpState.activeCount;
  $('cp-active-conc').textContent = cpState.concurrency;
  const startBtn = $('cp-start');
  if (startBtn) {
    startBtn.disabled = cpState.running;
    startBtn.textContent = cpState.running ? '运行中...' : '开始测试';
  }
  ['cp-total', 'cp-conc', 'cp-delay'].forEach((id) => {
    const el = $(id);
    if (el) el.disabled = cpState.running;
  });

  // summary
  const sumEl = $('cp-summary');
  if (sumEl) {
    if (cpState.summary) {
      const s = cpState.summary;
      sumEl.style.display = 'block';
      sumEl.innerHTML = `
        <div class="cp-sum-grid">
          <div class="cp-sum-cell">
            <div class="cp-sum-label">总耗时</div>
            <div class="cp-sum-value">${cpFormatTime(s.totalDuration)}</div>
          </div>
          <div class="cp-sum-cell">
            <div class="cp-sum-label">成功 / 失败</div>
            <div class="cp-sum-value">${s.okCount} / ${s.failCount}</div>
          </div>
          <div class="cp-sum-cell">
            <div class="cp-sum-label">加速比</div>
            <div class="cp-sum-value cp-sum-accent">${s.speedup}x</div>
          </div>
        </div>
        <div class="cp-sum-meta">
          串行预估 ${cpFormatTime(s.totalCount * s.delay)} |
          并发预估 ${cpFormatTime(Math.ceil(s.totalCount / s.concurrency) * s.delay)} |
          实测 ${cpFormatTime(s.totalDuration)}
        </div>`;
    } else {
      sumEl.style.display = 'none';
      sumEl.innerHTML = '';
    }
  }

  // results grid
  const resEl = $('cp-results');
  if (resEl) {
    if (cpState.results.length === 0) {
      resEl.innerHTML = '';
    } else {
      resEl.innerHTML = cpState.results.map((r, i) => {
        if (!r) {
          return `<div class="cp-task cp-task-pending"><div><strong>#${i + 1}</strong></div><div class="cp-task-sub">等待中</div></div>`;
        }
        if (r.ok) {
          return `<div class="cp-task cp-task-ok"><div><strong>#${i + 1}</strong> ✓</div><div class="cp-task-sub">耗时 ${cpFormatTime(r.duration)}</div><div class="cp-task-thread">${escHtml(r.data.thread || '')}</div></div>`;
        }
        return `<div class="cp-task cp-task-fail"><div><strong>#${i + 1}</strong> ✗</div><div class="cp-task-sub cp-task-err">${escHtml(r.error || '')}</div></div>`;
      }).join('');
    }
  }
}

async function cpRunTest() {
  if (cpState.running) return;
  cpState.running = true;
  cpState.results = new Array(cpState.totalCount).fill(null);
  cpState.activeCount = 0;
  cpState.summary = null;
  cpUpdateUI();

  cpLog(`开始测试：总 ${cpState.totalCount} 请求，并发 ${cpState.concurrency}，单次 delay ${cpState.delay}ms`);
  const serialEst = cpState.totalCount * cpState.delay;
  const concEst = Math.ceil(cpState.totalCount / cpState.concurrency) * cpState.delay;
  cpLog(`串行预估耗时: ${cpFormatTime(serialEst)}`);
  cpLog(`并发预估耗时: ${cpFormatTime(concEst)}`);

  const tasks = Array.from({ length: cpState.totalCount }, (_, i) =>
    () => cpRequest(`req-${i + 1}`, cpState.delay)
  );

  const startTs = performance.now();
  try {
    const newResults = await cpRunPool(
      tasks,
      cpState.concurrency,
      () => { cpState.activeCount++; cpUpdateUI(); },
      () => { cpState.activeCount--; cpUpdateUI(); }
    );
    const totalDuration = performance.now() - startTs;
    cpState.results = newResults;
    const okCount = newResults.filter((r) => r.ok).length;
    const failCount = newResults.length - okCount;
    cpState.summary = {
      totalDuration,
      okCount,
      failCount,
      concurrency: cpState.concurrency,
      totalCount: cpState.totalCount,
      delay: cpState.delay,
      speedup: serialEst > 0 ? (serialEst / totalDuration).toFixed(2) : '0',
    };
    cpLog(`测试完成：总耗时 ${cpFormatTime(totalDuration)}，成功 ${okCount}，失败 ${failCount}，加速比 ${cpState.summary.speedup}x`);
  } catch (err) {
    cpLog(`测试异常：${err.message}`);
  }
  cpState.running = false;
  cpUpdateUI();
}

// ── 事件委托 ──────────────────────────────────────────────────────────────────

let _cpBound = false;
function cpBindEvents() {
  if (_cpBound) return;
  _cpBound = true;
  document.addEventListener('click', (e) => {
    const btn = e.target.closest('[data-cp-action]');
    if (!btn) return;
    if (btn.dataset.cpAction === 'start') cpRunTest();
  });
  document.addEventListener('input', (e) => {
    const t = e.target;
    if (t.id === 'cp-total') cpState.totalCount = Math.max(1, Math.min(100, Number(t.value) || 1));
    else if (t.id === 'cp-conc') cpState.concurrency = Math.max(1, Math.min(20, Number(t.value) || 1));
    else if (t.id === 'cp-delay') cpState.delay = Math.max(0, Math.min(10000, Number(t.value) || 0));
  });
}
cpBindEvents();

// ── 注入 demo 专属 CSS（仅一次） ──────────────────────────────────────────────

if (!document.getElementById('cp-demo-style')) {
  const style = document.createElement('style');
  style.id = 'cp-demo-style';
  style.textContent = `
    .cp-demo { border: 1px solid var(--border); border-radius: 8px; padding: 16px; background: var(--bg-overlay); }
    .cp-demo-hint { font-size: 12.5px; color: var(--text-secondary); margin-bottom: 12px; padding: 8px 12px; background: var(--bg); border-left: 3px solid var(--accent-light); border-radius: 4px; line-height: 1.6; }
    .cp-conn-row { font-size: 11px; color: var(--green); margin-bottom: 10px; font-family: var(--font-code); }
    .cp-conn-row::before { content: '● '; }
    .cp-form { display: flex; gap: 16px; flex-wrap: wrap; align-items: flex-end; margin-bottom: 12px; }
    .cp-field { display: flex; flex-direction: column; gap: 4px; font-size: 11px; color: var(--text-secondary); }
    .cp-field input { padding: 6px 8px; border: 1px solid var(--border); border-radius: 4px; background: var(--bg); color: var(--text-primary); font-family: var(--font-code); font-size: 12.5px; width: 90px; }
    .cp-field input:focus { outline: none; border-color: var(--accent-light); }
    .cp-field input:disabled { opacity: 0.5; }
    .cp-active-row { margin-top: 10px; font-size: 12px; color: var(--text-secondary); }
    .cp-active-row strong { color: var(--accent-light); font-family: var(--font-code); }
    .cp-summary { background: rgba(88,166,255,0.08); border: 1px solid rgba(88,166,255,0.3); border-radius: 8px; padding: 14px 16px; margin-bottom: 14px; }
    .cp-sum-grid { display: grid; grid-template-columns: repeat(3, 1fr); gap: 12px; margin-bottom: 8px; }
    .cp-sum-cell { display: flex; flex-direction: column; gap: 2px; }
    .cp-sum-label { font-size: 11px; color: var(--text-secondary); }
    .cp-sum-value { font-size: 20px; font-weight: 700; color: var(--text-primary); font-family: var(--font-code); }
    .cp-sum-accent { color: var(--green); }
    .cp-sum-meta { font-size: 11px; color: var(--text-secondary); font-family: var(--font-code); }
    .cp-results { display: grid; grid-template-columns: repeat(auto-fill, minmax(160px, 1fr)); gap: 8px; margin-bottom: 14px; }
    .cp-task { padding: 8px 10px; border-radius: 4px; font-size: 11.5px; line-height: 1.5; border: 1px solid; }
    .cp-task-ok { background: rgba(63,185,80,0.08); border-color: rgba(63,185,80,0.4); color: var(--text-primary); }
    .cp-task-fail { background: rgba(248,81,73,0.08); border-color: rgba(248,81,73,0.4); color: var(--text-primary); }
    .cp-task-pending { background: var(--bg); border-color: var(--border); color: var(--text-secondary); }
    .cp-task-sub { font-size: 11px; color: var(--text-secondary); font-family: var(--font-code); }
    .cp-task-thread { font-size: 10px; color: var(--text-muted); font-family: var(--font-code); word-break: break-all; }
    .cp-task-err { color: var(--red); }
    .cp-logs { background: #1e1e1e; color: #0f0; padding: 10px 12px; border-radius: 4px; font-family: var(--font-code); font-size: 11px; max-height: 180px; overflow-y: auto; line-height: 1.6; margin-bottom: 12px; }
    .cp-logs-empty { color: #888; }
    .cp-log-line { word-break: break-all; }
    .cp-note { background: rgba(245,158,11,0.08); border: 1px solid rgba(245,158,11,0.3); border-radius: 8px; padding: 12px 14px; font-size: 12.5px; color: var(--text-secondary); line-height: 1.7; }
    .cp-note strong { color: var(--accent-light); }
    .cp-note code { font-family: var(--font-code); font-size: 11.5px; background: var(--bg); padding: 1px 6px; border-radius: 3px; color: var(--accent-light); }
  `;
  document.head.appendChild(style);
}

// ── 渲染函数 ──────────────────────────────────────────────────────────────────

function renderConcurrentPool(t) {

  const scenarioBox = `
    <div class="biz-scenario">
      <div class="biz-scenario-title">📍 场景描述</div>
      <div class="biz-scenario-row">
        <span class="biz-scenario-label">场景</span>
        <span>批量请求 <strong>10~100 个</strong>第三方接口 / 数据库查询 / 远程服务，串行执行太慢，无限制并发会<strong>打爆下游</strong></span>
      </div>
      <div class="biz-problem-row">
        <div class="biz-problem-card">
          <div class="biz-problem-card-title">⚠️ 串行执行</div>
          <div class="biz-problem-card-desc">N 个请求 × 每个 1s = N 秒。10 个请求 10s，用户等不起</div>
        </div>
        <div class="biz-problem-card">
          <div class="biz-problem-card-title">⚠️ 无限并发</div>
          <div class="biz-problem-card-desc">Promise.all 一次性发出 100 个请求 → 下游连接池打满 / 限流 / 雪崩</div>
        </div>
      </div>
      <p style="margin-top:8px;font-size:12px;color:var(--text-secondary)">核心矛盾：<strong style="color:var(--text-primary)">总耗时 vs 并发安全</strong>。并发请求池用固定数量的 worker 抢占任务队列，既快又不打爆下游。下方演示直连 mall-admin 的 <code style="font-family:var(--font-code);font-size:11.5px;background:var(--bg-overlay);border:1px solid var(--border);border-radius:4px;padding:1px 6px;color:var(--accent-light)">/test/concurrent</code> 接口（后端真实 sleep）。</p>
    </div>`;

  // ── 在线演示 ───────────────────────────────────────────────────────────────

  const demoBox = `
    <div class="cp-demo">
      <div class="cp-demo-hint">
        💡 调整参数 → 开始测试，观察"活跃请求数"始终 ≤ 并发数，总耗时接近 ⌈总数/并发⌉ × delay。
      </div>
      <div class="cp-conn-row">已连接 localhost:8089 /test/concurrent</div>
      <div class="cp-form">
        <div class="cp-field">
          <label>总请求数</label>
          <input type="number" id="cp-total" min="1" max="100" value="10">
        </div>
        <div class="cp-field">
          <label>并发数</label>
          <input type="number" id="cp-conc" min="1" max="20" value="3">
        </div>
        <div class="cp-field">
          <label>单次 delay(ms)</label>
          <input type="number" id="cp-delay" min="0" max="10000" value="1000">
        </div>
        <div class="cp-field">
          <label>&nbsp;</label>
          <button id="cp-start" data-cp-action="start" class="ru-btn ru-btn-primary">开始测试</button>
        </div>
      </div>
      <div class="cp-active-row" id="cp-active-row" style="display:none">
        活跃请求数: <strong id="cp-active">0</strong> / <span id="cp-active-conc">3</span>
      </div>
      <div id="cp-summary" class="cp-summary" style="display:none"></div>
      <div id="cp-results" class="cp-results"></div>
      <div class="cp-logs" id="cp-logs"><div class="cp-logs-empty">等待操作...</div></div>
      <div class="cp-note">
        <strong>说明：</strong>后端接口 <code>/test/concurrent?delay=1000</code> 会 <code>Thread.sleep</code> 指定毫秒后返回。
        并发数为 1 时串行执行，总耗时 ≈ 总请求数 × delay；并发数为 N 时总耗时 ≈ ⌈总数/N⌉ × delay。
        加速比 = 串行预估 / 实际总耗时，越接近并发数说明并发池工作得越好。
      </div>
    </div>`;

  // ── Tabs + 方案原理 ─────────────────────────────────────────────────────────

  const tabsBar = `
    <div class="biz-tabs">
      <button class="biz-tab active" data-tab="t1"><span class="biz-tab-num">1</span>Promise.all 一次性</button>
      <button class="biz-tab" data-tab="t2"><span class="biz-tab-num">2</span>串行 await</button>
      <button class="biz-tab" data-tab="t3"><span class="biz-tab-num">3</span>并发池（worker 抢占）</button>
      <button class="biz-tab" data-tab="t4"><span class="biz-tab-num">4</span>生产级增强</button>
    </div>`;

  const tab1 = `
    <div class="biz-tab-panel active" id="t1">
      <div class="biz-split">
        <div class="biz-split-left">
          <div class="biz-layer-title">
            <span class="biz-layer-name">Promise.all 一次性全发</span>
            <span class="biz-layer-tag biz-tag-green">最快</span>
            <span class="biz-layer-tag biz-tag-red">打爆下游</span>
          </div>
          <div class="biz-arch">
            <span class="biz-arch-node biz-arch-user">100 请求</span><span class="biz-arch-arrow">→</span>
            <span class="biz-arch-node biz-arch-api">Promise.all</span><span class="biz-arch-arrow">→</span>
            <span class="biz-arch-node biz-arch-db">下游 100 连接</span>
          </div>
          <p style="font-size:12.5px;color:var(--text-secondary);margin:6px 0"><code style="font-family:var(--font-code);font-size:11.5px;background:var(--bg-overlay);border:1px solid var(--border);border-radius:4px;padding:1px 6px;color:var(--accent-light)">Promise.all(tasks)</code> 一次性把所有任务派发出去，N 个请求同时进行。</p>
          <p style="font-size:12.5px;color:var(--text-secondary);margin:6px 0"><strong style="color:var(--text-primary)">问题：</strong>请求数一多，下游连接池打满 / 被限流 / 触发熔断；浏览器对同域名有 6 个并发上限，多余的排队。</p>
          <div class="biz-pros-cons">
            <div class="biz-pros">
              <div class="biz-pros-title">优势</div>
              <ul><li>代码最简单</li><li>总耗时 = 最慢的一个</li></ul>
            </div>
            <div class="biz-cons">
              <div class="biz-cons-title">问题</div>
              <ul><li>无并发控制，N 个全发</li><li>打爆下游连接池</li><li>触发限流 / 熔断</li><li>浏览器 6 并发上限</li></ul>
            </div>
          </div>
        </div>
        <div class="biz-split-right">
          ${codeBlock('JS · Promise.all 一次性', 'dot-red', 'javascript',
`// 100 个请求一次性全发
const tasks = urls.map(url => fetch(url));

// 所有任务同时进行
// 下游瞬间收到 100 个连接 → 限流 / 雪崩
const results = await Promise.all(tasks);`)}
        </div>
      </div>
    </div>`;

  const tab2 = `
    <div class="biz-tab-panel" id="t2">
      <div class="biz-split">
        <div class="biz-split-left">
          <div class="biz-layer-title">
            <span class="biz-layer-name">for + await 串行执行</span>
            <span class="biz-layer-tag biz-tag-green">最安全</span>
            <span class="biz-layer-tag biz-tag-yellow">最慢</span>
          </div>
          <div class="biz-arch">
            <span class="biz-arch-node biz-arch-user">N 请求</span><span class="biz-arch-arrow">→</span>
            <span class="biz-arch-node biz-arch-api">1 → 2 → 3 → ... → N</span><span class="biz-arch-arrow">→</span>
            <span class="biz-arch-node biz-arch-db">下游 1 连接</span>
          </div>
          <p style="font-size:12.5px;color:var(--text-secondary);margin:6px 0"><code style="font-family:var(--font-code);font-size:11.5px;background:var(--bg-overlay);border:1px solid var(--border);border-radius:4px;padding:1px 6px;color:var(--accent-light)">for (const task of tasks) await task()</code> 一个接一个，前一个完成才发下一个。</p>
          <p style="font-size:12.5px;color:var(--text-secondary);margin:6px 0"><strong style="color:var(--text-primary)">问题：</strong>10 个请求各 1s = 10s，完全没利用并发能力，用户等不起。</p>
          <div class="biz-pros-cons">
            <div class="biz-pros">
              <div class="biz-pros-title">优势</div>
              <ul><li>实现最简单</li><li>下游压力最小</li><li>顺序可控</li></ul>
            </div>
            <div class="biz-cons">
              <div class="biz-cons-title">问题</div>
              <ul><li>总耗时 = 所有任务之和</li><li>10 请求 × 1s = 10s</li><li>完全无并发</li></ul>
            </div>
          </div>
        </div>
        <div class="biz-split-right">
          ${codeBlock('JS · for + await 串行', 'dot-yellow', 'javascript',
`// 一个接一个，串行执行
const results = [];
for (const task of tasks) {
  const r = await task();
  results.push(r);
}
// 10 个请求 × 1s = 10s
// 用户等到花儿也谢了`)}
        </div>
      </div>
    </div>`;

  const tab3 = `
    <div class="biz-tab-panel" id="t3">
      <div class="biz-split">
        <div class="biz-split-left">
          <div class="biz-layer-title">
            <span class="biz-layer-name">N 个 worker 抢占任务队列</span>
            <span class="biz-layer-tag biz-tag-green">既快又稳</span>
            <span class="biz-layer-tag biz-tag-yellow">推荐</span>
          </div>
          <div class="biz-arch">
            <span class="biz-arch-node biz-arch-user">N 请求</span><span class="biz-arch-arrow">→</span>
            <span class="biz-arch-node biz-arch-api">队列 + cursor</span><span class="biz-arch-arrow">→</span>
            <span class="biz-arch-node biz-arch-redis">3 worker 抢占</span><span class="biz-arch-arrow">→</span>
            <span class="biz-arch-node biz-arch-db">下游 3 连接</span>
          </div>
          <p style="font-size:12.5px;color:var(--text-secondary);margin:6px 0">启动固定数量的 worker（如 3 个），每个 worker 循环从共享 <strong style="color:var(--text-primary)">cursor</strong> 抢任务，干完一个抢下一个，直到队列空。</p>
          <p style="font-size:12.5px;color:var(--text-secondary);margin:6px 0"><strong style="color:var(--text-primary)">关键：</strong>并发数 = worker 数，永远不超过；总耗时 ≈ ⌈总数/并发⌉ × 单任务耗时。<strong style="color:var(--text-primary)">上方演示区用的就是这套逻辑</strong>。</p>
          <div class="biz-pros-cons">
            <div class="biz-pros">
              <div class="biz-pros-title">优势</div>
              <ul><li>并发数可控，不打爆下游</li><li>总耗时 ≈ 总数/并发 × 单任务</li><li>任务失败不阻断其他</li><li>支持任务优先级（队列）</li></ul>
            </div>
            <div class="biz-cons">
              <div class="biz-cons-title">问题</div>
              <ul><li>实现稍复杂</li><li>需要错误处理</li><li>cursor 抢占需原子（JS 单线程天然安全）</li></ul>
            </div>
          </div>
        </div>
        <div class="biz-split-right">
          ${codeBlock('JS · 并发池核心（worker 抢占）', 'dot-green', 'javascript',
`async function runPool(tasks, concurrency = 3) {
  let cursor = 0;
  const results = new Array(tasks.length);

  // 启动 N 个 worker
  const workers = Array.from(
    { length: Math.min(concurrency, tasks.length) },
    async () => {
      while (cursor < tasks.length) {
        const idx = cursor++;   // 抢占下一个任务
        try {
          results[idx] = {
            ok: true,
            data: await tasks[idx](),
          };
        } catch (err) {
          results[idx] = { ok: false, error: err.message };
        }
      }
    }
  );

  // 等所有 worker 干完
  await Promise.all(workers);
  return results;
}

// 调用：10 个任务，3 路并发
const results = await runPool(tasks, 3);
// 总耗时 ≈ ⌈10/3⌉ × 1s = 4s`)}
        </div>
      </div>
    </div>`;

  const tab4 = `
    <div class="biz-tab-panel" id="t4">
      <div class="biz-split">
        <div class="biz-split-left">
          <div class="biz-layer-title">
            <span class="biz-layer-name">重试 + 超时 + 动态并发 + 取消</span>
            <span class="biz-layer-tag biz-tag-green">生产级</span>
            <span class="biz-layer-tag biz-tag-red">复杂</span>
          </div>
          <div class="biz-arch">
            <span class="biz-arch-node biz-arch-user">N 请求</span><span class="biz-arch-arrow">→</span>
            <span class="biz-arch-node biz-arch-api">重试 3 次</span><span class="biz-arch-arrow">→</span>
            <span class="biz-arch-node biz-arch-redis">超时 + 取消</span><span class="biz-arch-arrow">→</span>
            <span class="biz-arch-node biz-arch-db">动态调并发</span>
          </div>
          <p style="font-size:12.5px;color:var(--text-secondary);margin:6px 0">在 Tab 3 基础上叠加四层增强：</p>
          <p style="font-size:12.5px;color:var(--text-secondary);margin:6px 0"><strong style="color:var(--text-primary)">① 失败重试</strong> — 单任务失败重试 3 次，指数退避<br>
          <strong style="color:var(--text-primary)">② 超时控制</strong> — Promise.race 包装，超时取消<br>
          <strong style="color:var(--text-primary)">③ 动态并发</strong> — 根据成功率动态调整 worker 数<br>
          <strong style="color:var(--text-primary)">④ 可取消</strong> — AbortController 中途取消整个池</p>
          <div class="biz-pros-cons">
            <div class="biz-pros">
              <div class="biz-pros-title">优势</div>
              <ul><li>网络抖动自动重试</li><li>慢任务不拖垮整体</li><li>自适应下游压力</li><li>用户可取消</li></ul>
            </div>
            <div class="biz-cons">
              <div class="biz-cons-title">代价</div>
              <ul><li>实现复杂</li><li>重试需幂等</li><li>动态调整需观测</li></ul>
            </div>
          </div>
        </div>
        <div class="biz-split-right">
          ${codeBlock('JS · 重试 + 超时 + 取消', 'dot-orange', 'javascript',
`async function runPoolPro(tasks, concurrency = 3, opts = {}) {
  const { retries = 3, timeout = 10000, signal } = opts;
  let cursor = 0;
  const results = new Array(tasks.length);

  async function runOne(idx) {
    let attempt = 0;
    while (attempt <= retries) {
      if (signal?.aborted) throw new Error('cancelled');
      try {
        // 超时控制：Promise.race
        const data = await Promise.race([
          tasks[idx](),
          new Promise((_, rej) =>
            setTimeout(() => rej(new Error('timeout')), timeout)
          ),
        ]);
        results[idx] = { ok: true, data };
        return;
      } catch (err) {
        attempt++;
        if (attempt > retries) {
          results[idx] = { ok: false, error: err.message };
          return;
        }
        // 指数退避：1s, 2s, 4s...
        await new Promise(r => setTimeout(r, 1000 * 2 ** (attempt - 1)));
      }
    }
  }

  const workers = Array.from(
    { length: Math.min(concurrency, tasks.length) },
    async () => {
      while (cursor < tasks.length && !signal?.aborted) {
        await runOne(cursor++);
      }
    }
  );
  await Promise.all(workers);
  return results;
}

// 调用：支持中途取消
const ctrl = new AbortController();
document.getElementById('cancel').onclick = () => ctrl.abort();
const results = await runPoolPro(tasks, 3, {
  retries: 3, timeout: 5000, signal: ctrl.signal,
});`)}
        </div>
      </div>
    </div>`;

  // ── 对比表 ──────────────────────────────────────────────────────────────────

  const compareRows = [
    ['并发数',      'N（全发）',     '1',            '固定 K（可控）',   '固定 K + 动态调整'],
    ['总耗时',      '最慢的一个',    '之和',         '⌈N/K⌉ × 单任务',  '⌈N/K⌉ × 单任务'],
    ['下游压力',    '💥 打爆',       '最小',         '可控',             '可控 + 自适应'],
    ['错误处理',    '一坏全坏',      '单任务处理',   '单任务处理',       '重试 + 降级'],
    ['可取消',      '❌',            '❌',           '❌',               '✅ AbortController'],
    ['实现复杂度',  '极低',          '极低',         '中',               '高'],
    ['适用',        '少量请求',      '顺序依赖',     '批量请求',         '生产环境'],
  ];

  const compareTableHtml = `
    <div class="compare-card" style="grid-template-columns: 1fr 1fr 1fr 1fr 1fr">
      <div class="compare-card-header" style="grid-template-columns: 1fr 1fr 1fr 1fr 1fr">
        <div class="compare-card-header-cell desc">维度</div>
        <div class="compare-card-header-cell frontend">① Promise.all</div>
        <div class="compare-card-header-cell biz">② 串行 await</div>
        <div class="compare-card-header-cell biz">③ 并发池</div>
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

  const conclusionBox = `
    <div class="biz-conclusion">
      <strong>选型建议：</strong>少于 6 个请求且下游能扛，直接 <strong>Promise.all</strong>；请求间有顺序依赖用 <strong>串行 await</strong>；批量请求（10~1000）用 <strong>方案三并发池</strong>（上方演示的实现）；生产环境有重试/超时/取消需求才上 <strong>方案四</strong>。<strong>方案三是性价比最高的选择</strong>——20 行代码换"既快又不打爆下游"，绝大多数批量场景都够用。并发数经验值：HTTP 请求 3~6，数据库查询 5~10，第三方 API 看对方限流。
    </div>`;

  return articleShell(t, `
    ${section('场景描述', scenarioBox)}
    ${section('🚀 在线演示（真实接口）', demoBox)}
    ${section('方案原理', tabsBar + tab1 + tab2 + tab3 + tab4)}
    ${section('方案对比', compareTableHtml)}
    ${section('选型建议', conclusionBox)}`);
}
