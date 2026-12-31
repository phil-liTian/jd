#!/usr/bin/env node

/**
 * Figma 缓存文件保存脚本
 *
 * 用途：将 Figma MCP 返回的数据直接保存为 JSON 缓存文件，
 * 避免巨大的 JSON 数据进入 AI 对话上下文。
 *
 * 用法：
 *   node figma-cache.js <jsonFilePath> <fileKey> <nodeId> [componentName] [projectDir]
 *
 * 参数：
 *   jsonFilePath  - 要保存的 JSON 缓存文件完整路径
 *   fileKey       - Figma 文件 key
 *   nodeId        - Figma 节点 ID
 *   componentName - 组件名称（可选，默认从 nodeId 推导）
 *   projectDir    - 项目目录（可选，默认当前工作目录）
 *
 * 环境变量：
 *   FIGMA_TOKEN   - Figma API Token（可选，MCP 已内置认证）
 *
 * 示例：
 *   node figma-cache.js \
 *     custom/珠光集团/temp/figma-activity-2043-1839.json \
 *     p6lrJW8iNWB5egnM9kKcED \
 *     2043-1839 \
 *     activity
 */

const fs = require('fs');
const path = require('path');
const https = require('https');

// ─── 参数解析 ───
const args = process.argv.slice(2);
if (args.length < 3) {
  console.error('用法: node figma-cache.js <jsonFilePath> <fileKey> <nodeId> [componentName] [projectDir]');
  process.exit(1);
}

const [jsonFilePath, fileKey, nodeId, componentName, projectDir] = args;
const cwd = projectDir || process.cwd();
const fullPath = path.resolve(cwd, jsonFilePath);

// ─── 从 stdin 读取数据模式 ───
// 如果通过管道传入数据（如 MCP 返回结果），直接读取并保存
function readStdin() {
  return new Promise((resolve, reject) => {
    const chunks = [];
    process.stdin.setEncoding('utf8');
    process.stdin.on('data', chunk => chunks.push(chunk));
    process.stdin.on('end', () => resolve(chunks.join('')));
    process.stdin.on('error', reject);
  });
}

// ─── 通过 Figma REST API 获取数据 ───
function fetchFigmaData(token) {
  return new Promise((resolve, reject) => {
    // 将 nodeId 中的 - 转为 URL 编码的 -
    const encodedNodeId = encodeURIComponent(nodeId);
    const apiPath = `/v1/files/${fileKey}/nodes?ids=${encodedNodeId}&depth=5`;

    const options = {
      hostname: 'api.figma.com',
      path: apiPath,
      method: 'GET',
      headers: {
        'X-Figma-Token': token,
      },
    };

    const req = https.request(options, (res) => {
      let data = '';
      res.on('data', chunk => (data += chunk));
      res.on('end', () => {
        if (res.statusCode === 200) {
          resolve(JSON.parse(data));
        } else {
          reject(new Error(`Figma API 返回 ${res.statusCode}: ${data}`));
        }
      });
    });

    req.on('error', reject);
    req.end();
  });
}

// ─── 构建缓存 JSON 结构 ───
function buildCacheJson(figmaRaw, url) {
  const now = new Date().toISOString();
  const name = componentName || `component-${nodeId}`;

  // 从 Figma 数据中提取设计宽度
  let designWidth = 390; // 默认值
  try {
    const nodeKeys = Object.keys(figmaRaw.nodes || {});
    if (nodeKeys.length > 0) {
      const rootNode = figmaRaw.nodes[nodeKeys[0]].document;
      if (rootNode && rootNode.absoluteRenderBounds) {
        designWidth = rootNode.absoluteRenderBounds.width || 390;
      } else if (rootNode && rootNode.size) {
        designWidth = rootNode.size.x || 390;
      }
    }
  } catch (e) {
    // 使用默认值
  }

  const rpxScale = 750 / designWidth;

  return {
    metadata: {
      name,
      source: 'Figma',
      url,
      fileKey,
      nodeId,
      fetchedAt: now,
    },
    nodes: figmaRaw.nodes || {},
    globalVars: {
      styles: figmaRaw.styles || {},
      designWidth,
    },
    componentConfig: {
      targetPath: '',
      componentName: name,
      description: `从 Figma 节点 ${nodeId} 生成的组件`,
      rpxScale: Math.round(rpxScale * 1000) / 1000,
    },
  };
}

// ─── 主流程 ───
async function main() {
  const url = `https://www.figma.com/design/${fileKey}/?node-id=${nodeId}`;

  // 模式1：从 stdin 读取（管道模式）
  if (!process.stdin.isTTY) {
    console.log('[figma-cache] 从 stdin 读取 Figma 数据...');
    const rawData = await readStdin();
    let figmaData;
    try {
      figmaData = JSON.parse(rawData);
    } catch (e) {
      // 如果不是 JSON，可能是 MCP 的文本输出，直接包装
      figmaData = { nodes: {}, rawText: rawData };
    }
    const cacheJson = buildCacheJson(figmaData, url);
    writeCacheFile(fullPath, cacheJson);
    return;
  }

  // 模式2：通过 Figma REST API 获取（需要 token）
  const token = process.env.FIGMA_TOKEN;
  if (!token) {
    console.error('[figma-cache] 错误: 未提供 FIGMA_TOKEN 环境变量，且无 stdin 输入');
    console.error('[figma-cache] 请通过以下方式之一提供数据:');
    console.error('[figma-cache]   1. 管道: echo <json> | node figma-cache.js ...');
    console.error('[figma-cache]   2. 环境变量: FIGMA_TOKEN=xxx node figma-cache.js ...');
    process.exit(1);
  }

  console.log(`[figma-cache] 从 Figma API 获取数据: fileKey=${fileKey}, nodeId=${nodeId}`);
  const figmaRaw = await fetchFigmaData(token);
  const cacheJson = buildCacheJson(figmaRaw, url);
  writeCacheFile(fullPath, cacheJson);
}

function writeCacheFile(filePath, data) {
  // 确保目录存在
  const dir = path.dirname(filePath);
  if (!fs.existsSync(dir)) {
    fs.mkdirSync(dir, { recursive: true });
  }

  // 写入文件
  fs.writeFileSync(filePath, JSON.stringify(data, null, 2), 'utf8');

  const fileSize = fs.statSync(filePath).size;
  const sizeStr = fileSize > 1024 ? `${(fileSize / 1024).toFixed(1)} KB` : `${fileSize} B`;

  console.log(`[figma-cache] 缓存文件已保存: ${filePath}`);
  console.log(`[figma-cache] 文件大小: ${sizeStr}`);
  console.log(`[figma-cache] 组件名称: ${data.componentConfig.componentName}`);
  console.log(`[figma-cache] 设计宽度: ${data.globalVars.designWidth}px`);
  console.log(`[figma-cache] rpx系数: ${data.componentConfig.rpxScale}`);
}

main().catch(err => {
  console.error('[figma-cache] 错误:', err.message);
  process.exit(1);
});