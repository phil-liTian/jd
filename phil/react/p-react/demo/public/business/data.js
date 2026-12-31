const topics = [
  // ── 大促 ────────────────────────────────────────────────────────────
  {
    id: 'oversell',
    name: '大促超卖、少买',
    group: '🎯 大促',
    type: 'accent',
    icon: '🎯',
    tags: [
      { label: '库存扣减', type: 'accent' },
      { label: '乐观锁', type: 'info' },
      { label: 'Redis + Lua', type: 'warning' },
      { label: 'MQ 削峰', type: 'success' },
      { label: '分布式锁', type: 'danger' },
    ],
  },
  {
    id: 'cache-breakdown',
    name: '热点缓存击穿',
    group: '🎯 大促',
    type: 'accent',
    icon: '🔥',
    tags: [
      { label: '缓存击穿', type: 'danger' },
      { label: '互斥锁', type: 'info' },
      { label: '逻辑过期', type: 'warning' },
      { label: '多级缓存', type: 'success' },
      { label: '限流降级', type: 'accent' },
    ],
  },
  {
    id: 'resumable-upload',
    name: '大文件断点续传',
    group: '📤 上传',
    type: 'accent',
    icon: '📤',
    tags: [
      { label: '分片上传', type: 'info' },
      { label: '断点续传', type: 'warning' },
      { label: '秒传', type: 'success' },
      { label: '并发池', type: 'accent' },
      { label: 'MD5', type: 'danger' },
    ],
  },
  {
    id: 'concurrent-pool',
    name: '并发请求池',
    group: '⚡ 并发',
    type: 'accent',
    icon: '⚡',
    tags: [
      { label: '并发池', type: 'accent' },
      { label: 'worker 抢占', type: 'warning' },
      { label: '限流', type: 'info' },
      { label: '重试', type: 'danger' },
      { label: 'AbortController', type: 'success' },
    ],
  },
];

// ── Shared helpers ────────────────────────────────────────────────────────────

function escHtml(str) {
  return String(str)
    .replace(/&/g, '&amp;')
    .replace(/</g, '&lt;')
    .replace(/>/g, '&gt;')
    .replace(/"/g, '&quot;');
}

function tagsHtml(tags) {
  return tags.map(t => `<span class="tag tag-${escHtml(t.type)}">${escHtml(t.label)}</span>`).join('');
}

function codeBlock(label, dotClass, lang, code) {
  return `
    <div class="code-block-wrap">
      <div class="code-block-label">
        <span class="code-block-label-dot ${escHtml(dotClass)}"></span>
        <span class="code-block-label-text">${escHtml(label)}</span>
      </div>
      <pre><code class="language-${lang}">${escHtml(code)}</code></pre>
    </div>`;
}

function codeBlocksRow(blocks) {
  return `<div class="code-blocks-row">${blocks.join('')}</div>`;
}

function ruleBox(type, html) {
  return `<div class="rule-box rule-box-${type}">${html}</div>`;
}

function section(title, bodyHtml) {
  return `
    <div class="section">
      <div class="section-title">${title}</div>
      <div class="section-body">${bodyHtml}</div>
    </div>`;
}

function articleShell(t, innerHtml) {
  return `
    <div class="article-header">
      <div class="article-icon">${t.icon}</div>
      <div class="article-meta">
        <div class="article-title">${t.name}</div>
        <div class="article-tags">${tagsHtml(t.tags)}</div>
      </div>
    </div>
    <div class="article-divider"></div>
    ${innerHtml}`;
}

function compareCard(rows, headers) {
  const [h1, h2] = headers || ['方案 A', '方案 B'];
  const headerHtml = `
    <div class="compare-card-header">
      <div class="compare-card-header-cell frontend">${escHtml(h1)}</div>
      <div class="compare-card-header-cell biz">${escHtml(h2)}</div>
      <div class="compare-card-header-cell desc">说明</div>
    </div>`;

  const rowsHtml = rows.map(([fe, ai, desc]) => `
    <div class="compare-card-row">
      <div class="compare-card-cell frontend">${escHtml(fe)}</div>
      <div class="compare-card-cell biz">${escHtml(ai)}</div>
      <div class="compare-card-cell desc">${escHtml(desc)}</div>
    </div>`).join('');

  return `<div class="compare-card">${headerHtml}${rowsHtml}</div>`;
}
