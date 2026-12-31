#!/usr/bin/env node

/**
 * Figma 请求缓存索引
 *
 * 用途：维护一个索引文件，记录每次 Figma 请求对应的
 *   - key      : 缓存键（fileKey 或 fileKey#nodeId）
 *   - url      : 来源 Figma URL
 *   - cachePath: 本地缓存文件地址
 * 从而在请求前先按 key/url 命中缓存，避免对同一文件反复调用 API 触发限流。
 *
 * 索引文件默认位置：{project}/temp/figma-cache-index.json
 * 结构：
 * {
 *   "updatedAt": "ISO",
 *   "entries": {
 *     "<key>": { "key", "url", "fileKey", "nodeId", "cachePath", "cachedAt" }
 *   }
 * }
 *
 * 用法：
 *   查询：node figma-cache-index.js get   <indexPath> <key|url>
 *   登记：node figma-cache-index.js set   <indexPath> <fileKey> <nodeId|root> <url> <cachePath>
 *   列表：node figma-cache-index.js list  <indexPath>
 */

const fs = require('fs');
const path = require('path');

const [, , cmd, indexPathArg, ...rest] = process.argv;

if (!cmd || !indexPathArg) {
  console.error('用法:');
  console.error('  get   <indexPath> <key|url>');
  console.error('  set   <indexPath> <fileKey> <nodeId|root> <url> <cachePath>');
  console.error('  list  <indexPath>');
  process.exit(1);
}

const indexPath = path.resolve(process.cwd(), indexPathArg);

// ─── 生成缓存键 ───
function makeKey(fileKey, nodeId) {
  return !nodeId || nodeId === 'root' ? fileKey : `${fileKey}#${nodeId}`;
}

// ─── 从 URL 解析 fileKey / nodeId ───
function parseUrl(url) {
  const fileKey = (url.match(/\/design\/([^/?]+)/) || [])[1] || '';
  let nodeId = (url.match(/node-id=([^&]+)/) || [])[1] || '';
  nodeId = nodeId.replace('-', ':'); // Figma URL 用 -，节点内部用 :
  return { fileKey, nodeId };
}

// ─── 读取索引 ───
function loadIndex() {
  if (!fs.existsSync(indexPath)) return { updatedAt: null, entries: {} };
  try {
    return JSON.parse(fs.readFileSync(indexPath, 'utf8'));
  } catch (e) {
    return { updatedAt: null, entries: {} };
  }
}

// ─── 写入索引 ───
function saveIndex(idx) {
  const dir = path.dirname(indexPath);
  if (!fs.existsSync(dir)) fs.mkdirSync(dir, { recursive: true });
  idx.updatedAt = new Date().toISOString();
  fs.writeFileSync(indexPath, JSON.stringify(idx, null, 2), 'utf8');
}

// ─── 查询：按 key 或 url 命中 ───
function cmdGet(query) {
  const idx = loadIndex();
  let key = query;

  // 若传入的是 URL，先解析出 key
  if (/^https?:\/\//.test(query)) {
    const { fileKey, nodeId } = parseUrl(query);
    key = makeKey(fileKey, nodeId);
  }

  // 精确命中
  let entry = idx.entries[key];

  // 未命中：尝试用 fileKey 前缀命中整份文件缓存（子节点可从整份切片）
  if (!entry) {
    const fileKey = key.split('#')[0];
    entry = idx.entries[fileKey];
  }

  if (entry && fs.existsSync(path.resolve(process.cwd(), entry.cachePath))) {
    console.log('HIT');
    console.log(JSON.stringify(entry, null, 2));
    process.exit(0);
  }

  console.log('MISS');
  if (entry) console.error('索引存在但缓存文件缺失:', entry.cachePath);
  process.exit(2);
}

// ─── 登记：写入一条缓存记录 ───
function cmdSet(fileKey, nodeId, url, cachePath) {
  if (!fileKey || !url || !cachePath) {
    console.error('set 需要: <fileKey> <nodeId|root> <url> <cachePath>');
    process.exit(1);
  }
  const idx = loadIndex();
  const key = makeKey(fileKey, nodeId);
  idx.entries[key] = {
    key,
    url,
    fileKey,
    nodeId: nodeId === 'root' ? null : nodeId,
    cachePath,
    cachedAt: new Date().toISOString(),
  };
  saveIndex(idx);
  console.log('SAVED', key, '->', cachePath);
}

// ─── 列表 ───
function cmdList() {
  const idx = loadIndex();
  const keys = Object.keys(idx.entries);
  console.log(`索引: ${indexPath}`);
  console.log(`共 ${keys.length} 条缓存, 更新于 ${idx.updatedAt || '-'}`);
  keys.forEach((k) => {
    const e = idx.entries[k];
    console.log(`  [${k}] ${e.cachePath}  <- ${e.url}`);
  });
}

if (cmd === 'get') cmdGet(rest[0]);
else if (cmd === 'set') cmdSet(rest[0], rest[1], rest[2], rest[3]);
else if (cmd === 'list') cmdList();
else {
  console.error('未知命令:', cmd);
  process.exit(1);
}