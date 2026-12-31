import { defineConfig, loadEnv } from 'vite'
import { readdirSync, readFileSync, statSync } from 'node:fs'
import { join, relative, sep } from 'node:path'

const ROOT = process.cwd()

const TOP_DIRS = [
  '2.0.0',
  'img',
  'libs',
  'map',
  'mc',
  'mobile',
  'mp',
  'mpcustom',
  'mpoa',
  'mpshop',
  'public',
  'util',
]

// 替换映射：env 变量名 → 源文件中待替换的字符串
// 顺序敏感：通配性强的 key（如 mallcoo.cn）必须放在所有具体子域之后，
// 否则子域字符串里的 mallcoo.cn 会被先匹配走，导致替换错误。
const ENV_MAPPING = [
  { from: 'mpres.mallcoo.net', env: 'MPRES_DOMAIN' },
  { from: 'm.mallcoo.cn', env: 'M_DOMAIN' },
  { from: 'mp.mallcoo.cn', env: 'MP_DOMAIN' },
  { from: 'upload3.mallcoo.cn', env: 'UPLOAD3_DOMAIN' },
  { from: 'i1.mallcoo.cn', env: 'I1_DOMAIN' },
  { from: 'track.mallcoo.cn', env: 'TRACK_DOMAIN' },
  { from: 'mallcoo.cn', env: 'MALLOCOO_DOMAIN' },
  { from: "'themeColor'", env: 'THEME_COLOR' },
]

const REPLACE_EXT = new Set(['.js', '.css', '.html', '.htm'])

// 构建输出目录（绝对路径），walk 时跳过避免递归到自己
const DIST_DIR = join(ROOT, 'dist')

function walk(dir, out = []) {
  for (const name of readdirSync(dir)) {
    const p = join(dir, name)
    if (p === DIST_DIR) continue // 只跳过顶层输出目录 dist
    if (name === 'node_modules' || name === '.git') continue
    const s = statSync(p)
    if (s.isDirectory()) {
      walk(p, out)
    } else {
      out.push(p)
    }
  }
  return out
}

function envReplaceStatic() {
  return {
    name: 'env-replace-static',
    apply: 'build',
    generateBundle() {
      const files = []
      for (const d of TOP_DIRS) {
        const dirAbs = join(ROOT, d)
        try {
          statSync(dirAbs)
        } catch {
          continue
        }
        walk(dirAbs, files)
      }

      const rules = []
      const skipped = []
      for (const { from, env } of ENV_MAPPING) {
        const to = process.env[env]
        if (to === undefined || to === '') {
          skipped.push(env)
          continue
        }
        rules.push({ from, to, re: new RegExp(from, 'g') })
      }

      if (rules.length) {
        console.log(`[env-replace-static] applied ${rules.length} rule(s), skipped ${skipped.length}: ${skipped.join(', ') || '(none)'}`)
      } else {
        console.log('[env-replace-static] no env vars set, outputting source files unchanged')
      }

      // 根级 index.html：作为 nginx 默认首页输出到 dist/index.html
      const rootIndex = join(ROOT, 'index.html')
      try {
        if (statSync(rootIndex).isFile()) {
          let content = readFileSync(rootIndex, 'utf8')
          for (const { re, to } of rules) content = content.replace(re, to)
          this.emitFile({ type: 'asset', fileName: 'index.html', source: content })
        }
      } catch {
        // 根目录无 index.html，跳过
      }

      for (const abs of files) {
        const rel = relative(ROOT, abs).split(sep).join('/')
        const dot = rel.lastIndexOf('.')
        const ext = dot >= 0 ? rel.slice(dot) : ''
        if (REPLACE_EXT.has(ext)) {
          let content = readFileSync(abs, 'utf8')
          for (const { re, to } of rules) content = content.replace(re, to)
          this.emitFile({ type: 'asset', fileName: rel, source: content })
        } else {
          // 二进制/其他文件原样拷贝，不做替换
          this.emitFile({ type: 'asset', fileName: rel, source: readFileSync(abs) })
        }
      }
    },
  }
}

export default defineConfig(({ mode }) => {
  // 用 Vite 内置 loadEnv 加载 .env / .env.[mode] 文件（mode=production 时加载 .env.production）
  // 第三参数传空字符串，让所有变量（不限 VITE_ 前缀）都被加载，
  // 再合并到 process.env，供下面的 envReplaceStatic 插件读取
  const env = loadEnv(mode, ROOT, '')
  Object.assign(process.env, env)

  return {
    plugins: [envReplaceStatic()],
    // 禁用 Vite 内置的 public 目录拷贝：它会把 public/ 内容直接拷到 dist/ 根且无法做替换，
    // 与我们插件的 walk 拷贝重复。所有静态资源统一由 envReplaceStatic 处理。
    publicDir: false,
    build: {
      emptyOutDir: true,
      rollupOptions: { input: 'vite-empty-entry.js' },
    },
  }
})
