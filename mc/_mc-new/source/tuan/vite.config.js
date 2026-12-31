import { defineConfig } from 'vite';
import fs from 'fs';
import path from 'path';
import nunjucks from 'nunjucks';
import https from 'https';

/**
 * 加载配置文件（直接读取环境配置）
 * @param {string} env - 环境名称
 * @returns {Object} 配置对象
 */
function loadConfig(env = 'development') {
  const configDir = path.join(process.cwd(), 'config');
  const config = JSON.parse(
    fs.readFileSync(path.join(configDir, `${env}.json`), 'utf-8')
  );
  return config;
}

/**
 * 生成 Nunjucks 模板变量（直接返回配置对象）
 * @param {Object} config - 配置对象
 * @returns {Object} 模板变量
 */
function generateTemplateVars(config) {
  return config;
}
// 公共 Content-Type 映射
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

const staticExts = ['.html', '.css', '.js', '.json', '.png', '.jpg', '.jpeg', '.gif', '.svg', '.ico', '.woff', '.woff2', '.ttf', '.map'];
const proxyConfig = [
  { pattern: /^\/Tuan\/GetCategorys/, target: 'https://tuan.mp-t.mallcoo.cn' },
  { pattern: /^\/Tuan\/TuanListView/, target: 'https://tuan.mp-t.mallcoo.cn' },
  { pattern: /^\/api\//, target: 'https://mp-t.mallcoo.cn' }
];



// Nunjucks 编译插件 - 开发服务器模式
function nunjucksCompilePlugin() {
  let viteServer = null;
  let njkEnv = null;

  return {
    name: 'nunjucks-compile',
    apply: 'serve',

    configureServer(server) {
      viteServer = server;

      // 递归复制目录
      const copyDir = (src, dest) => {
        if (!fs.existsSync(dest)) {
          fs.mkdirSync(dest, { recursive: true });
        }

        const entries = fs.readdirSync(src, { withFileTypes: true });

        for (const entry of entries) {
          const srcPath = path.join(src, entry.name);
          const destPath = path.join(dest, entry.name);

          if (entry.isDirectory()) {
            copyDir(srcPath, destPath);
          } else {
            fs.copyFileSync(srcPath, destPath);
          }
        }
      };

      const copyAssets = () => {
        const publicPath = path.join(process.cwd(), 'public');
        const distPath = path.join(process.cwd(), 'dist');
        
        if (fs.existsSync(publicPath)) {
          const entries = fs.readdirSync(publicPath, { withFileTypes: true });
          
          for (const entry of entries) {
            const srcPath = path.join(publicPath, entry.name);
            const destPath = path.join(distPath, entry.name);
            
            if (entry.isDirectory()) {
              copyDir(srcPath, destPath);
            } else {
              fs.copyFileSync(srcPath, destPath);
            }
          }
        }
      };

      // 编译 Nunjucks 模板
      const compileTemplates = async () => {
        try {
          // 确保输出目录存在
          const distDir = path.join(process.cwd(), 'dist');
          if (!fs.existsSync(distDir)) {
            fs.mkdirSync(distDir, { recursive: true });
          }

          // 初始化 Nunjucks 环境
          if (!njkEnv) {
            njkEnv = nunjucks.configure('src', {
              autoescape: true,
              trimBlocks: true,
              lstripBlocks: true,
              noCache: true
            });
          }

          // 加载配置
          const env = process.env.NODE_ENV || 'development';
          const config = loadConfig(env);
          const templateContext = generateTemplateVars(config);

          // 递归遍历 src 目录，找到所有 .njk 文件
          const srcDir = path.join(process.cwd(), 'src');
          const compileFiles = (dir, baseDir) => {
            const entries = fs.readdirSync(dir, { withFileTypes: true });

            for (const entry of entries) {
              const fullPath = path.join(dir, entry.name);
              const relativePath = path.relative(baseDir, fullPath);

              if (entry.isDirectory()) {
                compileFiles(fullPath, baseDir);
              } else if (entry.name.endsWith('.njk')) {
                // 编译单个模板文件
                const outputDir = path.join(distDir, path.dirname(relativePath));
                if (!fs.existsSync(outputDir)) {
                  fs.mkdirSync(outputDir, { recursive: true });
                }

                const outputFile = path.join(outputDir, entry.name.replace('.njk', '.html'));
                const templatePath = path.relative(path.join(process.cwd(), 'src'), fullPath);

                try {
                  const rendered = njkEnv.render(templatePath, templateContext);
                  fs.writeFileSync(outputFile, rendered);
                  console.log(`  ✓ Compiled: ${templatePath}`);
                } catch (error) {
                  console.error(`  ✗ Error compiling ${templatePath}:`, error.message);
                }
              }
            }
          };

          compileFiles(srcDir, srcDir);

          // 复制静态资源
          copyAssets();

          console.log('[Nunjucks] Compilation completed\n');
        } catch (error) {
          console.error('[Nunjucks] Compilation failed:', error.message);
        }
      };

      // 服务器启动后立即编译
      server.httpServer.once('listening', async () => {
        await compileTemplates();
        if (viteServer) {
          viteServer.ws.send({ type: 'full-reload' });
        }
      });

      // 监听文件变化
      server.watcher.on('change', async (file) => {
        const relativePath = path.relative(process.cwd(), file);
        
        if (file.endsWith('.njk') || file.endsWith('.json')) {
          console.log(`\n[Nunjucks] File changed: ${relativePath}`);
          await compileTemplates();
          if (viteServer) {
            viteServer.ws.send({ type: 'full-reload' });
          }
        } else if (relativePath.startsWith('public')) {
          console.log(`\n[Assets] File changed: ${relativePath}`);
          copyAssets();
          if (viteServer) {
            viteServer.ws.send({ type: 'full-reload' });
          }
        }
      });
    }
  };
}
function apiProxyPlugin() {
  return {
    name: 'api-proxy',
    apply: 'serve',

    configureServer(server) {
      server.middlewares.use((req, res, next) => {
        const url = req.url.split('?')[0];
        const ext = path.extname(url);

        // 静态文件
        if (staticExts.includes(ext)) {
          const filePath = url === '/' || url === ''
            ? path.join(process.cwd(), 'dist', 'index.html')
            : path.join(process.cwd(), 'dist', url.slice(1));

          if (fs.existsSync(filePath) && fs.statSync(filePath).isFile()) {
            res.setHeader('Content-Type', getContentType(ext));
            res.end(fs.readFileSync(filePath));
            return;
          }
        }

        // API 代理
        const target = proxyConfig.find(c => c.pattern.test(url))?.target;
        if (!target) return next();

        console.log(`[Proxy] ${req.method} ${req.url} -> ${target}${req.url}`);
        const proxyReq = https.request(target + req.url, {
          method: req.method,
          headers: { ...req.headers, host: new URL(target).host }
        }, (proxyRes) => {
          res.writeHead(proxyRes.statusCode, proxyRes.headers);
          proxyRes.pipe(res);
        });

        proxyReq.on('error', (err) => {
          console.error('[Proxy Error]', err.message);
          res.statusCode = 502;
          res.end('Bad Gateway');
        });

        req.pipe(proxyReq);
      });
    }
  };
}

export default defineConfig({
  base: '/',

  server: {
    port: 3000,
    host: '0.0.0.0',
  },

  plugins: [
    nunjucksCompilePlugin(),
    apiProxyPlugin()
  ]
});
