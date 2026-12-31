import { defineConfig, loadEnv } from 'vite'
import fs from 'fs'
import path from 'path'
import nunjucks from 'nunjucks'
import https from 'https'
import { fileURLToPath } from 'url'
import basicSsl from '@vitejs/plugin-basic-ssl'

const __dirname = path.dirname(fileURLToPath(import.meta.url))

function generateTemplateVars(env) {
  const vars = {}
  for (const [key, value] of Object.entries(env)) {
    if (key.startsWith('VITE_')) {
      vars[key.slice(5)] = value
    }
  }
  return vars
}
// 公共 Content-Type 映射
const getContentType = (ext) =>
  ({
    '.html': 'text/html; charset=utf-8',
    '.css': 'text/css; charset=utf-8',
    '.js': 'application/javascript; charset=utf-8',
    '.json': 'application/json;charset=UTF-8',
    '.png': 'image/png',
    '.jpg': 'image/jpeg',
    '.jpeg': 'image/jpeg',
    '.gif': 'image/gif',
    '.svg': 'image/svg+xml',
    '.ico': 'image/x-icon',
    '.woff': 'font/woff',
    '.woff2': 'font/woff2',
    '.ttf': 'font/ttf',
    '.map': 'application/json',
  })[ext] || 'application/octet-stream'

const staticExts = [
  '.html',
  '.css',
  '.js',
  '.json',
  '.png',
  '.jpg',
  '.jpeg',
  '.gif',
  '.svg',
  '.ico',
  '.woff',
  '.woff2',
  '.ttf',
  '.map',
]
const proxyConfig = [
  {
    pattern: /^\/api\//,
    target: 'https://mp-midend-t.mallcoo.net',
    changeOrigin: true,
    secure: false
  },
]

// Nunjucks 编译插件 - 开发服务器模式
function nunjucksCompilePlugin() {
  let viteServer = null
  let njkEnv = null

  return {
    name: 'nunjucks-compile',
    apply: 'serve',

    configureServer(server) {
      viteServer = server

      // 递归复制目录
      const copyDir = (src, dest) => {
        if (!fs.existsSync(dest)) {
          fs.mkdirSync(dest, { recursive: true })
        }

        const entries = fs.readdirSync(src, {
          withFileTypes: true,
        })

        for (const entry of entries) {
          const srcPath = path.join(src, entry.name)
          const destPath = path.join(dest, entry.name)

          if (entry.isDirectory()) {
            copyDir(srcPath, destPath)
          } else {
            fs.copyFileSync(srcPath, destPath)
          }
        }
      }

      const copyAssets = () => {
        const publicPath = path.join(process.cwd(), 'public')
        const distPath = path.join(process.cwd(), 'dist')

        if (fs.existsSync(publicPath)) {
          const entries = fs.readdirSync(publicPath, { withFileTypes: true })

          for (const entry of entries) {
            const srcPath = path.join(publicPath, entry.name)
            const destPath = path.join(distPath, entry.name)

            if (entry.isDirectory()) {
              copyDir(srcPath, destPath)
            } else {
              fs.copyFileSync(srcPath, destPath)
            }
          }
        }
      }

      // 编译 Nunjucks 模板
      const compileTemplates = async () => {
        try {
          // 确保输出目录存在
          const distDir = path.join(process.cwd(), 'dist')
          if (!fs.existsSync(distDir)) {
            fs.mkdirSync(distDir, {
              recursive: true,
            })
          }

          // 初始化 Nunjucks 环境
          if (!njkEnv) {
            njkEnv = nunjucks.configure('src', {
              autoescape: true,
              trimBlocks: true,
              lstripBlocks: true,
              noCache: true,
            })
          }

          const mode = process.env.NODE_ENV || 'development'
          const env = loadEnv(mode, process.cwd(), 'VITE_')
          const templateContext = generateTemplateVars(env)

          // 递归遍历 src 目录，找到所有 .njk 文件
          const srcDir = path.join(process.cwd(), 'src')
          const compileFiles = (dir, baseDir) => {
            const entries = fs.readdirSync(dir, {
              withFileTypes: true,
            })

            for (const entry of entries) {
              const fullPath = path.join(dir, entry.name)
              const relativePath = path.relative(baseDir, fullPath)

              if (entry.isDirectory()) {
                compileFiles(fullPath, baseDir)
              } else if (entry.name.endsWith('.njk')) {
                // 编译单个模板文件
                const outputDir = path.join(distDir, path.dirname(relativePath))
                if (!fs.existsSync(outputDir)) {
                  fs.mkdirSync(outputDir, {
                    recursive: true,
                  })
                }

                const outputFile = path.join(outputDir, entry.name.replace('.njk', '.html'))
                const templatePath = path.relative(path.join(process.cwd(), 'src'), fullPath)

                try {
                  const rendered = njkEnv.render(templatePath, templateContext)
                  fs.writeFileSync(outputFile, rendered)
                  console.log(`  ✓ Compiled: ${templatePath}`)
                } catch (error) {
                  console.error(`  ✗ Error compiling ${templatePath}:`, error.message)
                }
              }
            }
          }

          compileFiles(srcDir, srcDir)

          // 复制静态资源
          copyAssets()

          console.log('[Nunjucks] Compilation completed\n')
        } catch (error) {
          console.error('[Nunjucks] Compilation failed:', error.message)
        }
      }

      // 服务器启动后立即编译
      server.httpServer.once('listening', async () => {
        await compileTemplates()
        if (viteServer) {
          viteServer.ws.send({
            type: 'full-reload',
          })
        }
      })

      // 监听文件变化
      server.watcher.on('change', async (file) => {
        const relativePath = path.relative(process.cwd(), file)

        if (file.endsWith('.njk') || file.endsWith('.json')) {
          console.log(`\n[Nunjucks] File changed: ${relativePath}`)
          await compileTemplates()
          if (viteServer) {
            viteServer.ws.send({
              type: 'full-reload',
            })
          }
        } else if (relativePath.startsWith('public')) {
          console.log(`\n[Assets] File changed: ${relativePath}`)
          copyAssets()
          if (viteServer) {
            viteServer.ws.send({
              type: 'full-reload',
            })
          }
        }
      })
    },
  }
}
function apiProxyPlugin() {
  const mode = process.env.NODE_ENV || 'development'
  const env = loadEnv(mode, process.cwd(), 'VITE_')

  return {
    name: 'api-proxy',
    apply: 'serve',

    configureServer(server) {
      server.middlewares.use((req, res, next) => {
        const url = req.url.split('?')[0]
        const ext = path.extname(url)

        // 处理代理路径
        let normalizedUrl = url
        if (url.startsWith(`${env.VITE_SitePath}/`)) {
          normalizedUrl = url.slice(`${env.VITE_SitePath}`.length)
        }

        // 静态文件（包括没有 .html 扩展名的情况）
        if (staticExts.includes(ext)) {
          const filePath =
            normalizedUrl === '/' || normalizedUrl === ''
              ? path.join(process.cwd(), 'dist', 'index.html')
              : path.join(process.cwd(), 'dist', normalizedUrl.slice(1))

          if (fs.existsSync(filePath) && fs.statSync(filePath).isFile()) {
            res.setHeader('Content-Type', getContentType(ext))
            res.end(fs.readFileSync(filePath))
            return
          }
        } else {
          // 没有扩展名时，尝试查找对应的 .html 文件
          let requestPath = normalizedUrl
          
          // 如果路径以 / 结尾，移除末尾的 /
          if (requestPath.endsWith('/')) {
            requestPath = requestPath.slice(0, -1)
          }
          
          const filePath =
            requestPath === '/' || requestPath === ''
              ? path.join(process.cwd(), 'dist', 'index.html')
              : path.join(process.cwd(), 'dist', requestPath.slice(1) + '.html')

          if (fs.existsSync(filePath) && fs.statSync(filePath).isFile()) {
            res.setHeader('Content-Type', getContentType('.html'))
            res.end(fs.readFileSync(filePath))
            return
          }
        }

        // API 代理
        const proxyItem = proxyConfig.find((c) => c.pattern.test(url))
        if (!proxyItem) return next()

        const target = proxyItem.target
        const targetUrl = new URL(target)
        console.log(`[Proxy] ${req.method} ${req.url} -> ${target}${req.url}`)

        // 收集请求体
        const chunks = []
        req.on('data', (chunk) => chunks.push(chunk))
        req.on('end', () => {
          const body = Buffer.concat(chunks)

          // 只保留必要的请求头，避免透传 hop-by-hop 头部和 HTTP/2 伪头部
          const headers = {}
          for (const [key, val] of Object.entries(req.headers)) {
            // 跳过 HTTP/2 伪头部（以 : 开头）和 hop-by-hop 头部
            if (key.startsWith(':')) continue
            if (['connection', 'accept-encoding', 'content-length', 'transfer-encoding', 'keep-alive', 'upgrade', 'proxy-connection'].includes(key)) continue
            headers[key] = val
          }
          // 设置正确的 host 和 content-length
          headers['host'] = targetUrl.host
          headers['content-length'] = Buffer.byteLength(body)

          const proxyReq = https.request(
            {
              hostname: targetUrl.hostname,
              port: targetUrl.port || 443,
              path: req.url,
              method: req.method,
              headers,
              rejectUnauthorized: false, // 忽略自签名证书
            },
            (proxyRes) => {
              // 移除可能导致问题的响应头（HTTP/2 禁止连接特定头部）
              const respHeaders = {}
              for (const [key, val] of Object.entries(proxyRes.headers)) {
                if (key.startsWith(':')) continue // 跳过 HTTP/2 伪头部
                if (['content-length', 'transfer-encoding', 'connection', 'keep-alive', 'upgrade', 'proxy-connection'].includes(key)) continue
                respHeaders[key] = val
              }
              res.writeHead(proxyRes.statusCode, respHeaders)
              proxyRes.pipe(res)
            },
          )

          proxyReq.on('error', (err) => {
            console.error('[Proxy Error]', err.message)
            res.statusCode = 502
            res.end('Bad Gateway')
          })

          if (body.length > 0) {
            proxyReq.write(body)
          }
          proxyReq.end()
        })
      })
    },
  }
}

function getNunjucksEnv() {
  return nunjucks.configure(path.join(__dirname, 'src'), {
    autoescape: true,
    trimBlocks: true,
    lstripBlocks: true,
    noCache: true,
  })
}

// 收集所有 Nunjucks 模板作为 MPA 入口
function collectNunjucksEntries() {
  const srcDir = path.join(__dirname, 'src')
  const entries = {}

  const scanDir = (dir) => {
    if (!fs.existsSync(dir)) return

    const entries = fs.readdirSync(dir, {
      withFileTypes: true,
    })
    for (const entry of entries) {
      const fullPath = path.join(dir, entry.name)
      if (entry.isDirectory()) {
        scanDir(fullPath)
      } else if (entry.name.endsWith('.njk')) {
        const relativePath = path.relative(srcDir, fullPath)
        const outputName = relativePath.replace('.njk', '')
        entries[outputName] = fullPath
      }
    }
  }

  scanDir(srcDir)
  return entries
}

// 替换 assets 路径：开发环境保持 /assets/，生产环境替换为 /a/liteapp/assets/
function replaceAssetsPath(content, isProduction, env) {
  if (isProduction) {
    // 匹配 href="/assets/ 或 src="/assets/ 带有引号前缀的路径
    return content.replace(/["']\/assets\//g, (match) => match.replace('/assets/', `${env.VITE_SitePath}/assets/`))
  }
  return content
}

// MPA 构建插件
function nunjucksBuildPlugin() {
  return {
    name: 'nunjucks-build',
    apply: 'build',

    async writeBundle() {
      const njkEnv = getNunjucksEnv()
      const mode = process.env.NODE_ENV || 'production'
      const env = loadEnv(mode, process.cwd(), 'VITE_')
      const templateContext = generateTemplateVars(env)
      const isProduction = mode === 'production'

      const srcDir = path.join(__dirname, 'src')
      const distDir = path.join(__dirname, 'dist')

      // 递归编译所有 njk 文件
      const compileFiles = (dir) => {
        const entries = fs.readdirSync(dir, {
          withFileTypes: true,
        })

        for (const entry of entries) {
          const fullPath = path.join(dir, entry.name)

          if (entry.isDirectory()) {
            compileFiles(fullPath)
          } else if (entry.name.endsWith('.njk')) {
            const relativePath = path.relative(srcDir, fullPath)
            const outputDir = path.join(distDir, path.dirname(relativePath))
            const outputFile = path.join(outputDir, entry.name.replace('.njk', '.html'))

            if (!fs.existsSync(outputDir)) {
              fs.mkdirSync(outputDir, {
                recursive: true,
              })
            }

            try {
              let rendered = njkEnv.render(relativePath, templateContext)
              // 生产环境替换 assets 路径
              rendered = replaceAssetsPath(rendered, isProduction, env)
              fs.writeFileSync(outputFile, rendered)
              console.log(`  ✓ Built: ${relativePath}${isProduction ? ' (assets path replaced)' : ''}`)
            } catch (error) {
              console.error(`  ✗ Error building ${relativePath}:`, error.message)
            }
          }
        }
      }

      console.log('[Nunjucks] Building MPA pages...\n')
      compileFiles(srcDir)

      // 复制 public 目录到 dist
      const publicPath = path.join(__dirname, 'public')
      if (fs.existsSync(publicPath)) {
        const copyDir = (src, dest) => {
          if (!fs.existsSync(dest)) {
            fs.mkdirSync(dest, {
              recursive: true,
            })
          }
          const items = fs.readdirSync(src, {
            withFileTypes: true,
          })
          for (const item of items) {
            const srcPath = path.join(src, item.name)
            const destPath = path.join(dest, item.name)
            if (item.isDirectory()) {
              copyDir(srcPath, destPath)
            } else {
              fs.copyFileSync(srcPath, destPath)
            }
          }
        }
        copyDir(publicPath, distDir)
        console.log('  ✓ Copied public assets')
      }

      console.log('[Nunjucks] Build completed\n')
    },
  }
}

export default defineConfig(({ mode }) => {
  const env = loadEnv(mode, process.cwd(), 'VITE_')
  const base = mode === 'development' ? env.VITE_SitePath : '/'

  return {
    base,

    server: {
      https: true,
      port: 3000,
      host: '0.0.0.0',
    },
    build: {
      outDir: 'dist',
      assetsDir: 'assets',
      emptyOutDir: true,
      rollupOptions: {
        input: path.join(__dirname, 'index.html'),
      },
    },

    plugins: [basicSsl(), nunjucksCompilePlugin(), nunjucksBuildPlugin(), apiProxyPlugin()],
  }
})
