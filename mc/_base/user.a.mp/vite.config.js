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
  // 兼容新版 layout mp-layout 组件所需变量
  vars['SiteDomain_MpRes'] = env.VITE_SiteDomain_mpRes || env.VITE_SiteDomain_MPRes || ''
  return vars
}
// 公共 Content-Type 映射
const getContentType = (ext) =>
  ({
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
    '.map': 'application/json',
    '.zip': 'application/zip',
    '.pdf': 'application/pdf',
    '.doc': 'application/msword',
    '.docx': 'application/vnd.openxmlformats-officedocument.wordprocessingml.document',
    '.xls': 'application/vnd.ms-excel',
    '.xlsx': 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet',
    '.xml': 'application/xml',
    '.txt': 'text/plain; charset=utf-8',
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
  '.zip',
  '.pdf',
  '.doc',
  '.docx',
  '.xls',
  '.xlsx',
  '.xml',
  '.txt',
]
const proxyConfig = [
  {
    pattern: /^\/api\//,
    target: 'https://mp-midend-t.mallcoo.net',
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
            
            // 注册自定义过滤器
            registerNunjucksFilters(njkEnv)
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

        // 解码 URL，避免中文等非 ASCII 字符路径找不到文件
        let decodedUrl = normalizedUrl
        try {
          decodedUrl = decodeURIComponent(normalizedUrl)
        } catch (e) {
          // 解码失败时使用原始路径
          decodedUrl = normalizedUrl
        }

        // 静态文件（包括没有 .html 扩展名的情况）
        if (staticExts.includes(ext)) {
          const filePath =
            decodedUrl === '/' || decodedUrl === ''
              ? path.join(process.cwd(), 'dist', 'index.html')
              : path.join(process.cwd(), 'dist', decodedUrl.slice(1))

          if (fs.existsSync(filePath) && fs.statSync(filePath).isFile()) {
            res.setHeader('Content-Type', getContentType(ext))
            // 对于压缩包等需要下载的文件，添加 Content-Disposition 提示浏览器下载
            const downloadExts = ['.zip', '.pdf', '.doc', '.docx', '.xls', '.xlsx']
            if (downloadExts.includes(ext)) {
              const fileName = path.basename(filePath)
              const encodedName = encodeURIComponent(fileName)
              res.setHeader(
                'Content-Disposition',
                `attachment; filename="${encodedName}"; filename*=UTF-8''${encodedName}`,
              )
            }
            res.end(fs.readFileSync(filePath))
            return
          }
        } else {
          // 没有扩展名时，尝试查找对应的 .html 文件
          let requestPath = decodedUrl
          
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
        const target = proxyConfig.find((c) => c.pattern.test(url))?.target
        if (!target) return next()

        console.log(`[Proxy] ${req.method} ${req.url} -> ${target}${req.url}`)
        const proxyReq = https.request(
          target + req.url,
          {
            method: req.method,
            headers: {
              ...Object.fromEntries(
                Object.entries(req.headers).filter(([k]) => !k.startsWith(':'))
              ),
              host: new URL(target).host,
            },
          },
          (proxyRes) => {
            const headers = { ...proxyRes.headers }
            delete headers['connection']
            delete headers['keep-alive']
            delete headers['transfer-encoding']
            res.writeHead(proxyRes.statusCode, headers)
            proxyRes.pipe(res)
          },
        )

        proxyReq.on('error', (err) => {
          console.error('[Proxy Error]', err.message)
          res.statusCode = 502
          res.end('Bad Gateway')
        })

        req.pipe(proxyReq)
      })
    },
  }
}

/**
 * 注册Nunjucks自定义过滤器
 * @param {Object} njkEnv - Nunjucks环境对象
 */
function registerNunjucksFilters(njkEnv) {
  /**
   * 使用特殊字符替换字符串中间部分
   * @param {string} value - 原始字符串
   * @param {number} startLen - 开始保留长度
   * @param {number} endLen - 结尾保留长度
   * @param {boolean} isReplace - 是否执行替换
   * @param {string} specialChar - 特殊字符（默认为 '*'）
   * @returns {string} 处理后的字符串
   */
  njkEnv.addFilter('replaceWithSpecialChars', function(value, startLen, endLen, isReplace, specialChar = '*') {
    try {
      // 参数校验
      if (value === null || value === undefined || value === '') {
        return value || ''
      }
      
      // 转换为字符串
      const strValue = String(value)
      
      // 如果不需要替换，直接返回原值
      if (!isReplace) {
        return strValue
      }
      
      // 计算需要替换的长度
      const length = strValue.length - startLen - endLen
      if (length <= 0) {
        return strValue
      }
      
      // 生成特殊字符字符串
      const specialStr = specialChar.repeat(length)
      
      // 拼接结果
      return strValue.substring(0, startLen) + specialStr + strValue.substring(startLen + length)
    } catch (e) {
      console.error('replaceWithSpecialChars过滤器执行失败:', e)
      return value || ''
    }
  })
}

function getNunjucksEnv() {
  const njkEnv = nunjucks.configure(path.join(__dirname, 'src'), {
    autoescape: true,
    trimBlocks: true,
    lstripBlocks: true,
    noCache: true,
  })
  
  // 注册自定义过滤器
  registerNunjucksFilters(njkEnv)
  
  return njkEnv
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
      port: 3000,
      host: 'f.mp-midend-t.mallcoo.net', // 0.0.0.0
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
