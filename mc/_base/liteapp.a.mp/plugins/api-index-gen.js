import fs from 'fs';
import path from 'path';
import { minify } from 'terser';

/**
 * API 索引生成插件
 * 自动生成 API 模块索引文件
 */
export function apiIndexGenPlugin() {
  const apiDir = path.join(process.cwd(), 'src', 'api');
  const indexPath = path.join(apiDir, 'index.js');
  const exportDir = path.join(process.cwd(), 'public', 'assets', 'export');

  function generateIndex() {
    const files = fs.readdirSync(apiDir).filter(f => {
      return f.endsWith('.js') && f !== 'index.js' && f !== '示例.js';
    });

    const imports = files.map(f => {
      const name = f.replace('.js', '');
      return `import ${name} from './${f}';`;
    });
    const exports = files.map(f => f.replace('.js', ''));

    const content = `${imports.join('\n')}

export {
  ${exports.join(',\n  ')}
};
`;

    fs.writeFileSync(indexPath, content);
    console.log(`[API] Generated ${indexPath} (${files.length} modules)`);
  }

  async function minifyCode(code, filename, isDev) {
    const result = await minify(code, {
      compress: {
        drop_console: !isDev,
        passes: 2,
      },
      mangle: true,
      output: {
        comments: false,
      },
      sourceMap: isDev ? {
        filename,
        url: filename + '.map',
      } : false,
    });

    if (isDev && result.map) {
      fs.writeFileSync(path.join(exportDir, filename + '.map'), result.map);
    }

    return result.code;
  }

  async function generateExport(isDev = true) {
    if (!fs.existsSync(exportDir)) {
      fs.mkdirSync(exportDir, { recursive: true });
    }

    const files = fs.readdirSync(apiDir).filter(f => {
      return f.endsWith('.js') && f !== 'index.js' && f !== '示例.js';
    });

    const requestPath = path.join(process.cwd(), 'src', 'utils', 'request.js');
    let httpCode = fs.readFileSync(requestPath, 'utf-8');
    httpCode = httpCode.replace('export default {', 'var http = {');

    const parts = [];
    const windowExports = [];

    for (const f of files) {
      const modName = f.replace('.js', '');
      let content = fs.readFileSync(path.join(apiDir, f), 'utf-8');
      content = content.replace(/^import\s+.+;$/gm, '');
      const exportMatch = content.match(/export\s+default\s*\{([^}]+)\}/s);
      const names = exportMatch ? exportMatch[1].split(',').map(s => s.trim()) : [];
      content = content.replace(/export\s+default\s*\{[^}]+\};?\s*$/s, '');
      parts.push(content.trim());
      windowExports.push(`  window.${modName} = { ${names.join(', ')} };`);
    }

    const apiOutput = `(function() {
${httpCode.trim()}

${parts.join('\n\n')}

${windowExports.join('\n')}
})();`;

    const apiMinified = await minifyCode(apiOutput, 'api.js', isDev);
    fs.writeFileSync(path.join(exportDir, 'api.js'), apiMinified);
    console.log(`[Export] Generated public/assets/export/api.js${isDev ? ' (with sourceMap)' : ' (production)'}`);

    const enumPath = path.join(process.cwd(), 'src', 'enum', 'index.js');
    let enumCode = fs.readFileSync(enumPath, 'utf-8');
    enumCode = enumCode.replace(/^export\s+/gm, '');
    const enumMinified = await minifyCode(enumCode, 'enum.js', isDev);
    fs.writeFileSync(path.join(exportDir, 'enum.js'), enumMinified);
    console.log(`[Export] Generated public/assets/export/enum.js${isDev ? ' (with sourceMap)' : ' (production)'}`);
  }

  return {
    name: 'api-index-gen',

    configureServer(server) {
      generateIndex();
      generateExport(true);
      server.watcher.on('add', (file) => {
        if (file.startsWith(apiDir) && file.endsWith('.js') && path.basename(file) !== 'index.js') {
          generateIndex();
          generateExport(true);
        }
      });
      server.watcher.on('unlink', (file) => {
        if (file.startsWith(apiDir) && file.endsWith('.js') && path.basename(file) !== 'index.js') {
          generateIndex();
          generateExport(true);
        }
      });
      server.watcher.on('change', (file) => {
        if (file.includes('src/api/') || file.includes('src/enum/') || file.includes('src/utils/request.js')) {
          generateExport(true);
        }
      });
    },

    buildStart() {
      const isDev = process.env.NODE_ENV !== 'production';
      generateIndex();
      generateExport(isDev);
    }
  };
}