import * as fs from 'fs';
import * as path from 'path';
import nunjucks from 'nunjucks';
import { Plugin } from 'vite';

interface NunjucksPluginOptions {
  templateDir?: string;
  dataDir?: string;
}

export default function nunjucksDevPlugin(options: NunjucksPluginOptions = {}, env): Plugin {
  const {
    templateDir = path.join(process.cwd(), 'src/templates'),
    dataDir = path.join(process.cwd(), 'src/config'),
  } = options;

  nunjucks.configure(templateDir, {
    autoescape: true,
    trimBlocks: true,
    lstripBlocks: true,
    watch: true,
  });

  return {
    name: 'vite-plugin-nunjucks-dev',
    configureServer(server) {

      const assetsDir = path.join(process.cwd(), 'src/assets');

      server.middlewares.use((req, res, next) => {
        if (req.method !== 'GET') {
          return next();
        }

        let url = req.url!;

        // 移除 /a/vip/ 前缀以处理基地址
        if (url.startsWith('/a/vip/')) {
          url = url.substring(7); // 移除 '/a/vip/' 前缀
        }
        

        // 直接提供 assets 文件
        if (url.startsWith('/assets/')) {
          const filePath = path.join(process.cwd(), url);
          if (fs.existsSync(filePath)) {
            const ext = path.extname(filePath);
            const mimeTypes: Record<string, string> = {
              '.css': 'text/css',
              '.js': 'application/javascript',
              '.png': 'image/png',
              '.jpg': 'image/jpeg',
              '.jpeg': 'image/jpeg',
              '.gif': 'image/gif',
              '.svg': 'image/svg+xml',
              '.woff': 'font/woff',
              '.woff2': 'font/woff2',
              '.ttf': 'font/ttf',
              '.eot': 'application/vnd.ms-fontobject',
            };
            const contentType = mimeTypes[ext] || 'application/octet-stream';

            try {
              const content = fs.readFileSync(filePath);
              res.setHeader('Content-Type', `${contentType}; charset=utf-8`);
              res.end(content);
              return;
            } catch (error) {
              console.error('Error serving asset:', error);
            }
          }
        }
        // 跳过其他静态资源和 API 请求
        if (
          url.startsWith('/@') ||
          url.startsWith('/node_modules') ||
          url.startsWith('/api')
        ) {
          return next();
        }

        // 处理 HTML 请求 - 移除查询参数
        let templatePath = url.replace(/\?.*$/, '').replace(/^\//, '');
        

        // 如果没有 .html 或 .njk 扩展名，尝试添加 .html 再转换为 .njk
        if (!templatePath.endsWith('.html') && !templatePath.endsWith('.njk')) {
          templatePath = templatePath + '.html';
        }

        // 转换为 .njk 模板路径
        templatePath = templatePath.replace(/\.html$/, '.njk');

        // 处理根路径和index.html
        if (!templatePath || templatePath === '' || templatePath === 'index' || templatePath === 'index.njk') {
          templatePath = 'home.njk';
        }

        const fullTemplatePath = path.join(templateDir, templatePath);

        if (!fs.existsSync(fullTemplatePath)) {
          return next();
        }
        try {
          const html = nunjucks.render(templatePath, {
            // 基础环境变量
            NODE_ENV: process.env.NODE_ENV || 'development',
            // 核心8个变量（对应_Layout.cshtml中的变量）
            staticJs: env.VITE_SITE_JSBASEPATH + "cms/mp/plugins/",
            mpStaticJs: env.VITE_SITE_MpJSBasePath || '',
            version: Date.now(),
            resCss: env.VITE_SITE_Res + "css/",
            resJS: env.VITE_SITE_Res + "js/",
            resLibs: env.VITE_SITE_Res + "libs/",
            // 核心域名配置（对应_Layout.cshtml中的WebConfig变量）
            siteDomainRes: env.VITE_SITE_DOMAIN_RES,
            siteDomainMP: env.VITE_SITE_DOMAIN_MP,
            siteDomainPassport: env.VITE_SITE_DOMAIN_PASSPORT,
            siteDomainPMSN: env.VITE_SITE_DOMAIN_PMSN,
            siteDomain: env.VITE_SITEDomain
          });

          res.setHeader('Content-Type', 'text/html; charset=utf-8');
          res.end(html);
        } catch (error) {
          console.error('Error rendering template:', error);
          next(error);
        }
      });
    },
  };
}