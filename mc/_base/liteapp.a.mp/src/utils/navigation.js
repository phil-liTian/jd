/**
 * 路径规范化工具函数
 * 提供统一的路径处理方法,自动添加 publicPath 前缀
 */

/**
 * 规范化路径,自动添加 publicPath 前缀
 * @param {string} path - 目标路径
 * @returns {string} 规范化后的路径
 * 
 * 处理规则:
 * - 外部链接(http:// 或 https:// 开头): 不处理,直接返回
 * - 协议相对路径(// 开头): 不处理,直接返回
 * - 哈希路由(# 开头): 不处理,直接返回
 * - 相对路径: 移除开头的斜杠,避免重复,然后添加 publicPath 前缀
 */
function normalizePath(path) {
  if (!path) return '';
  
  // 外部链接不处理
  if (path.startsWith('http://') || path.startsWith('https://')) {
    return path;
  }
  
  // 协议相对路径不处理 (如 //cdn.example.com/file.js)
  if (path.startsWith('//')) {
    return path;
  }
  
  // 哈希路由不处理
  if (path.startsWith('#')) {
    return path;
  }
  
  // 空字符串不处理
  if (path === '') {
    return window.publicPath || '/';
  }
  
  // 移除开头的斜杠,避免重复
  const cleanPath = path.startsWith('/') ? path.slice(1) : path;
  
  // 返回带 publicPath 的完整路径
  const publicPath = window.publicPath || '/';
  return publicPath + cleanPath;
}

/**
 * 规范化 URL,自动添加 publicPath 前缀
 * @param {string} url - 目标 URL
 * @returns {string} 规范化后的 URL
 * 
 * @example
 * normalizeUrl('/page/path') // 返回 '/page/path' (假设 publicPath 为 '/')
 * normalizeUrl('https://example.com') // 返回 'https://example.com'
 * normalizeUrl('#section') // 返回 '#section'
 */
function normalizeUrl(url) {
  return normalizePath(url);
}

/**
 * 跳转到指定页面
 * @param {string} url - 目标 URL
 * 
 * @example
 * navigateTo('/page/path') // 跳转到 /page/path
 * navigateTo('https://example.com') // 跳转到外部链接
 */
function navigateTo(url) {
  window.location.href = normalizePath(url);
}

/**
 * 在新窗口打开页面
 * @param {string} url - 目标 URL
 * @param {string} target - 打开方式 (默认: _blank)
 * 
 * @example
 * openWindow('/page/path') // 在新窗口打开 /page/path
 * openWindow('/page/path', '_self') // 在当前窗口打开 /page/path
 */
function openWindow(url, target = '_blank') {
  window.open(normalizePath(url), target);
}

/**
 * 获取静态资源路径
 * @param {string} path - 资源路径
 * @returns {string} 完整的静态资源路径
 * 
 * @example
 * getAssetPath('/assets/css/style.css') // 返回 '/assets/css/style.css' (假设 publicPath 为 '/')
 * getAssetPath('assets/images/logo.png') // 返回 '/assets/images/logo.png'
 */
function getAssetPath(path) {
  return normalizePath(path);
}

/**
 * 获取 API 基础路径 (如果需要的话)
 * @returns {string} API 基础路径
 */
function getApiPath() {
  return '/api';
}

// 导出所有工具函数供其他模块使用
export {
  normalizePath,
  normalizeUrl,
  navigateTo,
  openWindow,
  getAssetPath,
  getApiPath
};