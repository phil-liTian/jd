import fs from 'fs';
import path from 'path';
import https from 'https';
import { apiProxyConfig, staticProxyConfig } from '../config/proxy/index.js';

/**
 * Content-Type 映射
 */
const getContentType = (ext) => ({
  '.html': 'text/html; charset=utf-8',
  '.css': 'text/css; charset=utf-8',
  '.js': 'application/javascript; charset=utf-8',
  '.json': 'application/json; charset=utf-8',
  '.png': 'image/png',
  '.jpg': 'image/jpeg',
  '.jpeg': 'image/jpeg',
  '.gif': 'image/gif',
  '.svg': 'image/svg+xml',
  '.ico': 'image/x-icon',
  '.woff': 'font/woff',
  '.woff2': 'font/woff2',
  '.ttf': 'font/ttf',
  '.map': 'application/json'
}[ext] || 'application/octet-stream');

/**
 * 静态文件扩展名列表
 */
const staticExts = ['.html', '.css', '.js', '.json', '.png', '.jpg', '.jpeg', '.gif', '.svg', '.ico', '.woff', '.woff2', '.ttf', '.map'];

/**
 * API 代理插件
 * 处理静态文件和 API 请求的代理
 */
export function apiProxyPlugin(sitePath = '/') {
  return {
    name: 'api-proxy',
    apply: 'serve',

    configureServer(server) {
      console.log(`[API Proxy Plugin] Using sitePath: ${sitePath}`);
      
      server.middlewares.use((req, res, next) => {
        const url = req.url.split('?')[0];
        const ext = path.extname(url);

        // 处理静态文件（包括有扩展名和无扩展名的 URL）
        let filePath = null;
        
        if (url === '/' || url === '') {
          // 首页
          filePath = path.join(process.cwd(), 'dist', 'index.html');
        } else if (ext === '') {
          // 没有扩展名的 URL，尝试添加 .html
          // 去掉 VITE_SitePath 前缀（如 /a/liteapp/Template/List -> Template/List）
          const actualPath = url.startsWith(sitePath) ? url.slice(sitePath === '/' ? 1 : sitePath.length) : url.slice(1);
          console.log(`[Debug] url: ${url}, sitePath: ${sitePath}, actualPath: ${actualPath}`);
          
          const urlPathParts = actualPath.split('/');
          const fileName = urlPathParts.pop(); // 取出最后一段作为文件名
          const dirPath = urlPathParts.join('/'); // 其余作为目录路径
          filePath = path.join(process.cwd(), 'dist', dirPath, fileName + '.html');
          console.log(`[Debug] fileName: ${fileName}, dirPath: ${dirPath}, filePath: ${filePath}`);
          
          // 如果 .html 文件不存在，尝试作为目录访问 index.html
          if (!fs.existsSync(filePath)) {
            const indexFilePath = path.join(process.cwd(), 'dist', actualPath, 'index.html');
            console.log(`[Debug] Trying indexFilePath: ${indexFilePath}, exists: ${fs.existsSync(indexFilePath)}`);
            if (fs.existsSync(indexFilePath)) {
              filePath = indexFilePath;
            }
          }
          console.log(`[Debug] Final filePath: ${filePath}, exists: ${fs.existsSync(filePath)}`);
        } else if (staticExts.includes(ext)) {
          // 有扩展名的静态文件，需要去掉 sitePath 前缀
          // 如 /a/liteapp/assets/css/style.css -> dist/assets/css/style.css
          const actualPath = url.startsWith(sitePath) ? url.slice(sitePath.length) : url;
          filePath = path.join(process.cwd(), 'dist', actualPath);
        }

        // 如果找到了文件，直接返回
        if (filePath && fs.existsSync(filePath) && fs.statSync(filePath).isFile()) {
          const fileExt = path.extname(filePath) || '.html';
          res.setHeader('Content-Type', getContentType(fileExt));
          res.end(fs.readFileSync(filePath));
          console.log(`[Static] ${req.url} -> ${filePath}`);
          return;
        }

        // 静态代理：检查是否为静态资源请求，需要加上 VITE_SitePath 前缀
        const staticProxyTarget = staticProxyConfig.rules.find(c => c.pattern.test(url));
        if (staticProxyTarget) {
          // 构造带 VITE_SitePath 前缀的 URL
          const proxyUrl = url.startsWith(sitePath) ? url : sitePath + (sitePath.endsWith('/') ? '' : '/') + url.slice(1);
          const proxyFilePath = path.join(process.cwd(), 'dist', proxyUrl.slice(sitePath === '/' ? 1 : sitePath.length));
          
          if (fs.existsSync(proxyFilePath) && fs.statSync(proxyFilePath).isFile()) {
            const fileExt = path.extname(proxyFilePath);
            res.setHeader('Content-Type', getContentType(fileExt));
            res.end(fs.readFileSync(proxyFilePath));
            console.log(`[Static Proxy] ${req.url} -> ${proxyFilePath} (with SitePath: ${sitePath})`);
            return;
          }
          
          // 静态代理文件不存在，返回 404
          res.statusCode = 404;
          res.end(`Not Found: ${url}`);
          return;
        }

        // 接口代理：API 请求
        const apiProxyTarget = apiProxyConfig.find(c => c.pattern.test(url))?.target;
        if (!apiProxyTarget) {
          // 静态文件不存在且不是 API 请求，返回 404
          res.statusCode = 404;
          res.end(`Not Found: ${url}`);
          return;
        }

        console.log(`[API Proxy] ${req.method} ${req.url} -> ${apiProxyTarget}${req.url}`);
        const proxyReq = https.request(apiProxyTarget + req.url, {
          method: req.method,
          headers: { ...req.headers, host: new URL(apiProxyTarget).host }
        }, (proxyRes) => {
          res.writeHead(proxyRes.statusCode, proxyRes.headers);
          proxyRes.pipe(res);
        });

        proxyReq.on('error', (err) => {
          console.error('[Proxy Error]', req.method, req.url, err.message);
          const body = JSON.stringify({
            m: 0,
            d: {
              data: null,
              bizCode: 'PROXY_ERROR',
              msg: `代理请求失败: ${err.message}`
            }
          });
          res.writeHead(502, { 'Content-Type': 'application/json; charset=utf-8' });
          res.end(body);
        });

        req.pipe(proxyReq);
      });
    }
  };
}