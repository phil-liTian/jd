/**
 * 静态文件代理配置
 * 定义所有静态资源的代理规则
 */

// 静态文件扩展名列表
export const staticExtensions = [
  '.html', '.css', '.js', '.json',
  '.png', '.jpg', '.jpeg', '.gif',
  '.svg', '.ico', '.woff', '.woff2', '.ttf', '.map'
];

// 静态文件代理规则列表
export const staticProxyRules = [
  {
    // 匹配模式：以 /assets/ 开头的请求
    pattern: /^\/assets\//,
    // 目标：本地 dist/assets/ 目录
    target: '',
    // 描述
    description: '静态资源目录'
  },
  {
    // 匹配模式：以 /images/ 开头的请求
    pattern: /^\/images\//,
    // 目标：本地 dist/images/ 目录
    target: '',
    // 描述
    description: '图片资源目录'
  },
  {
    // 匹配模式：以 /css/ 开头的请求
    pattern: /^\/css\//,
    // 目标：本地 dist/css/ 目录
    target: '',
    // 描述
    description: 'CSS 资源目录'
  },
  {
    // 匹配模式：以 /js/ 开头的请求
    pattern: /^\/js\//,
    // 目标：本地 dist/js/ 目录
    target: '',
    // 描述
    description: 'JS 资源目录'
  },
  {
    // 匹配模式：以 /fonts/ 开头的请求
    pattern: /^\/fonts\//,
    // 目标：本地 dist/fonts/ 目录
    target: '',
    // 描述
    description: '字体资源目录'
  }
];

// 默认导出
export default {
  extensions: staticExtensions,
  rules: staticProxyRules
};