const MAX_ITEMS = 100;
let clipboardHistory = [];

document.addEventListener('DOMContentLoaded', async () => {
  await loadClipboardHistory();
  renderClipboardList();
  setupEventListeners();
});

async function loadClipboardHistory() {
  try {
    const result = await chrome.storage.local.get('clipboardHistory');
    clipboardHistory = result.clipboardHistory || [];
  } catch (error) {
    console.error('Error loading clipboard history:', error);
    clipboardHistory = [];
  }
}

async function saveClipboardHistory() {
  try {
    await chrome.storage.local.set({ clipboardHistory });
  } catch (error) {
    console.error('Error saving clipboard history:', error);
  }
}

function renderClipboardList(searchTerm = '') {
  const listContainer = document.getElementById('clipboardList');
  listContainer.innerHTML = '';

  const filteredHistory = searchTerm
    ? clipboardHistory.filter(item =>
        item.content.toLowerCase().includes(searchTerm.toLowerCase())
      )
    : clipboardHistory;

  if (filteredHistory.length === 0) {
    listContainer.innerHTML = `
      <div class="empty-state">
        <p>${searchTerm ? '未找到匹配的内容' : '暂无剪切板历史'}</p>
      </div>
    `;
    return;
  }

  filteredHistory.forEach((item, index) => {
    const originalIndex = clipboardHistory.indexOf(item);
    const div = document.createElement('div');
    div.className = 'clipboard-item';
    div.dataset.index = originalIndex;

    const contentDiv = document.createElement('div');
    contentDiv.className = 'clipboard-content';
    contentDiv.textContent = item.content;

    const metaDiv = document.createElement('div');
    metaDiv.className = 'clipboard-meta';
    metaDiv.innerHTML = `
      <span class="timestamp">${formatTimestamp(item.timestamp)}</span>
      <div class="item-actions">
        <button class="btn-icon btn-copy" title="复制" data-index="${originalIndex}">📋</button>
        <button class="btn-icon btn-delete" title="删除" data-index="${originalIndex}">🗑️</button>
      </div>
    `;

    div.appendChild(contentDiv);
    div.appendChild(metaDiv);

    div.addEventListener('click', (e) => {
      if (!e.target.classList.contains('btn-delete')) {
        copyToClipboard(item.content);
      }
    });

    listContainer.appendChild(div);
  });

  document.querySelectorAll('.btn-copy').forEach(btn => {
    btn.addEventListener('click', (e) => {
      e.stopPropagation();
      const index = parseInt(e.target.dataset.index);
      copyToClipboard(clipboardHistory[index].content);
    });
  });

  document.querySelectorAll('.btn-delete').forEach(btn => {
    btn.addEventListener('click', (e) => {
      e.stopPropagation();
      const index = parseInt(e.target.dataset.index);
      deleteItem(index);
    });
  });
}

function setupEventListeners() {
  const searchInput = document.getElementById('searchInput');
  const clearAllBtn = document.getElementById('clearAll');

  searchInput.addEventListener('input', (e) => {
    renderClipboardList(e.target.value);
  });

  clearAllBtn.addEventListener('click', clearAllHistory);
}

async function copyToClipboard(content) {
  try {
    await navigator.clipboard.writeText(content);
    showToast('已复制到剪切板');
  } catch (error) {
    console.error('Error copying to clipboard:', error);
    showToast('复制失败', 'error');
  }
}

async function deleteItem(index) {
  clipboardHistory.splice(index, 1);
  await saveClipboardHistory();
  renderClipboardList(document.getElementById('searchInput').value);
}

async function clearAllHistory() {
  if (confirm('确定要清空所有剪切板历史吗？')) {
    clipboardHistory = [];
    await saveClipboardHistory();
    renderClipboardList();
    showToast('已清空所有历史');
  }
}

function formatTimestamp(timestamp) {
  const date = new Date(timestamp);
  const now = new Date();
  const diff = now - date;

  if (diff < 60000) {
    return '刚刚';
  } else if (diff < 3600000) {
    return `${Math.floor(diff / 60000)}分钟前`;
  } else if (diff < 86400000) {
    return `${Math.floor(diff / 3600000)}小时前`;
  } else {
    return date.toLocaleDateString('zh-CN', {
      month: 'short',
      day: 'numeric',
      hour: '2-digit',
      minute: '2-digit'
    });
  }
}

function showToast(message, type = 'success') {
  const toast = document.createElement('div');
  toast.className = `toast toast-${type}`;
  toast.textContent = message;
  document.body.appendChild(toast);

  setTimeout(() => {
    toast.classList.add('show');
  }, 10);

  setTimeout(() => {
    toast.classList.remove('show');
    setTimeout(() => toast.remove(), 300);
  }, 2000);
}

async function addClipboardItem(content) {
  if (!content || content.trim() === '') {
    return;
  }

  const lastItem = clipboardHistory[0];
  if (lastItem && lastItem.content === content) {
    return;
  }

  clipboardHistory.unshift({
    content,
    timestamp: Date.now()
  });

  if (clipboardHistory.length > MAX_ITEMS) {
    clipboardHistory = clipboardHistory.slice(0, MAX_ITEMS);
  }

  await saveClipboardHistory();
}
