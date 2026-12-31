/*
 * @Author: phil
 * @Date: 2026-07-24
 */
/**
 * jd-richText 静态资源服务插件
 *
 * xhEditor 1.1.14 运行时按 editorRoot 相对加载 skin/emot/plugin/上传页等静态资源，
 * 这些资源位于 src/components/jd-business/jd-richText/source/（共 270+ 文件）。
 * 本插件在 dev 与 build 两个阶段都将其暴露到稳定的 URL：
 *   import.meta.env.BASE_URL + 'jd-richText/source/'
 * 即 /a/base/jd-richText/source/，保证 dev 与 prod 路径一致。
 *
 * - dev：通过 configureServer 中间件直接从 src 目录读取返回
 * - build：通过 generateBundle 把整树 emit 到产物 dist/jd-richText/source/
 *
 * 此外：对 upload.html / upload2.html 做运行时域名替换——把字面量 `//i0.mallcoo.net`
 * 替换为 .env 的 VITE_APP_CDN_URL，使 CDN 域名受 env 控制（保持静态 <script src> 标签，
 * 不用 document.write，避免浏览器拦截跨源 document.write 注入的脚本）。
 *
 * 采用自写插件而非 vite-plugin-static-copy，零新增依赖。
 */
import fs from 'fs';
import path from 'path';
import { loadEnv, type Plugin, type ResolvedConfig } from 'vite';

const SOURCE_ROOT = path.resolve(
  __dirname,
  'src/components/jd-business/jd-richText/source',
);
const MOUNT = 'jd-richText/source';

// upload 页中待替换的 CDN 字面量（静态 <script src> 标签里的基址）
const CDN_PLACEHOLDER = '//i0.mallcoo.net';

// 极简 mime 映射（覆盖 source 树中出现的扩展名）
const MIME_MAP: Record<string, string> = {
  '.css': 'text/css; charset=utf-8',
  '.js': 'text/javascript; charset=utf-8',
  '.html': 'text/html; charset=utf-8',
  '.htm': 'text/html; charset=utf-8',
  '.gif': 'image/gif',
  '.png': 'image/png',
  '.jpg': 'image/jpeg',
  '.jpeg': 'image/jpeg',
  '.swf': 'application/x-shockwave-flash',
  '.txt': 'text/plain; charset=utf-8',
};

function mimeOf(p: string): string {
  return MIME_MAP[path.extname(p).toLowerCase()] || 'application/octet-stream';
}

function walkFiles(dir: string, acc: string[] = []): string[] {
  for (const entry of fs.readdirSync(dir, { withFileTypes: true })) {
    const full = path.join(dir, entry.name);
    if (entry.isDirectory()) walkFiles(full, acc);
    else if (entry.isFile()) acc.push(full);
  }
  return acc;
}

/** upload.html / upload2.html 需要 env 域名替换 */
function needsCdnReplace(rel: string): boolean {
  return rel === 'upload.html' || rel === 'upload2.html';
}

export function jdRichTextStatic(): Plugin {
  let config: ResolvedConfig;
  let cdnUrl = CDN_PLACEHOLDER;
  return {
    name: 'jd-richtext-static',
    apply: () => true, // dev 与 build 都生效
    configResolved(resolved) {
      config = resolved;
      // 从 .env 读取 VITE_APP_CDN_URL（与组件侧 env.ts 同源）
      const env = loadEnv(resolved.mode, resolved.root, '');
      cdnUrl = env.VITE_APP_CDN_URL || CDN_PLACEHOLDER;
    },
    configureServer(server) {
      // Vite 在 dev 下 req.url 已包含 base 前缀
      const prefix = (config.base || '/') + MOUNT;
      server.middlewares.use((req, res, next) => {
        const rawUrl = req.url || '';
        const qIdx = rawUrl.indexOf('?');
        const p = decodeURIComponent(qIdx >= 0 ? rawUrl.slice(0, qIdx) : rawUrl);
        if (!p.startsWith(prefix)) return next();
        const rel = p.slice(prefix.length).replace(/^\//, '');
        if (!rel) return next();
        const file = path.resolve(SOURCE_ROOT, rel);
        // path-traversal 守卫
        if (file !== SOURCE_ROOT && !file.startsWith(SOURCE_ROOT + path.sep)) {
          return next();
        }
        if (!fs.existsSync(file) || !fs.statSync(file).isFile()) return next();
        res.setHeader('Content-Type', mimeOf(file));
        // upload 页做 CDN 域名替换
        if (needsCdnReplace(rel) && cdnUrl !== CDN_PLACEHOLDER) {
          let body = fs.readFileSync(file, 'utf8');
          body = body.split(CDN_PLACEHOLDER).join(cdnUrl);
          res.end(body);
          return;
        }
        fs.createReadStream(file).pipe(res);
      });
    },
    generateBundle() {
      const files = walkFiles(SOURCE_ROOT);
      for (const abs of files) {
        const rel = path.relative(SOURCE_ROOT, abs).split(path.sep).join('/');
        let source: string | Buffer = fs.readFileSync(abs);
        // upload 页做 CDN 域名替换
        if (needsCdnReplace(rel) && cdnUrl !== CDN_PLACEHOLDER) {
          source = String(source).split(CDN_PLACEHOLDER).join(cdnUrl);
        }
        this.emitFile({
          type: 'asset',
          // 产物相对路径，部署在 base 下后即为 /a/base/jd-richText/source/<rel>
          fileName: `${MOUNT}/${rel}`,
          source,
        });
      }
    },
  };
}
