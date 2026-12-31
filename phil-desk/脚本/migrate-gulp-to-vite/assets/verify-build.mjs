// 构建产物全量对比脚本：dist 中每个文件 vs 源文件应用替换规则后的期望内容
// 用法: node verify-build.mjs
import { loadEnv } from 'vite'
import { readdirSync, readFileSync, statSync } from 'node:fs'
import { join, relative, sep } from 'node:path'

const ROOT = process.cwd()
const env = loadEnv('production', ROOT, '')

// 替换映射，与 vite.config.js 保持一致；顺序敏感
const MAPPING = [
  ['mpres.mallcoo.net', 'MPRES_DOMAIN'],
  ['m.mallcoo.cn', 'M_DOMAIN'],
  ['mp.mallcoo.cn', 'MP_DOMAIN'],
  ['upload3.mallcoo.cn', 'UPLOAD3_DOMAIN'],
  ['i1.mallcoo.cn', 'I1_DOMAIN'],
  ['track.mallcoo.cn', 'TRACK_DOMAIN'],
  ['mallcoo.cn', 'MALLOCOO_DOMAIN'],
  ["'themeColor'", 'THEME_COLOR'],
]

const rules = []
for (const [from, k] of MAPPING) {
  const to = env[k]
  if (to !== undefined && to !== '') rules.push({ from, to, re: new RegExp(from, 'g') })
}
console.log(`[verify] rules applied: ${rules.length}`)

const TOP_DIRS = ['2.0.0', 'img', 'libs', 'map', 'mc', 'mobile', 'mp', 'mpcustom', 'mpoa', 'mpshop', 'public', 'util']
const REPLACE_EXT = new Set(['js', 'css', 'html', 'htm'])
const DIST_DIR = join(ROOT, 'dist')

function walk(dir, out = []) {
  for (const name of readdirSync(dir)) {
    const p = join(dir, name)
    if (p === DIST_DIR) continue
    if (name === 'node_modules' || name === '.git') continue
    const s = statSync(p)
    if (s.isDirectory()) walk(p, out)
    else out.push(p)
  }
  return out
}

// 收集源文件
const srcAbs = []
for (const d of TOP_DIRS) walk(join(ROOT, d), srcAbs)
const srcRels = srcAbs.map(abs => relative(ROOT, abs).split(sep).join('/')).sort()

// 收集 dist 文件（排除 vite assets 副产物）
const distAbs = []
walk(DIST_DIR, distAbs)
const distRels = distAbs
  .map(abs => relative(DIST_DIR, abs).split(sep).join('/'))
  .filter(r => !r.startsWith('assets/'))
  .sort()

console.log(`[verify] src files: ${srcRels.length}`)
console.log(`[verify] dist files (excl vite assets): ${distRels.length}`)

// 1. 清单对比
const srcSet = new Set(srcRels)
const distSet = new Set(distRels)
let onlySrc = 0, onlyDist = 0
for (const r of srcRels) if (!distSet.has(r)) { console.log(`ONLY in src: ${r}`); onlySrc++ }
for (const r of distRels) if (!srcSet.has(r)) { console.log(`ONLY in dist: ${r}`); onlyDist++ }
console.log(`[verify] only in src: ${onlySrc}, only in dist: ${onlyDist}`)

// 2. 内容对比
let match = 0, mismatch = 0, binMatch = 0, binMismatch = 0
for (const rel of srcRels) {
  const srcPath = join(ROOT, rel)
  const distPath = join(DIST_DIR, rel)
  const ext = rel.slice(rel.lastIndexOf('.') + 1).toLowerCase()
  if (REPLACE_EXT.has(ext)) {
    let expected = readFileSync(srcPath, 'utf8')
    for (const { re, to } of rules) expected = expected.replace(re, to)
    const actual = readFileSync(distPath, 'utf8')
    if (expected === actual) match++
    else { mismatch++; console.log(`TEXT MISMATCH: ${rel}`) }
  } else {
    const a = readFileSync(srcPath)
    const b = readFileSync(distPath)
    if (a.equals(b)) binMatch++
    else { binMismatch++; console.log(`BINARY MISMATCH: ${rel}`) }
  }
}

console.log(`[verify] text match: ${match}, text mismatch: ${mismatch}`)
console.log(`[verify] binary match: ${binMatch}, binary mismatch: ${binMismatch}`)

const total = match + mismatch + binMatch + binMismatch
const ok = mismatch === 0 && binMismatch === 0 && onlySrc === 0 && onlyDist === 0
console.log(`[verify] total compared: ${total}`)
console.log(ok ? '[verify] ALL GOOD ✓' : '[verify] HAS DIFF ✗')
