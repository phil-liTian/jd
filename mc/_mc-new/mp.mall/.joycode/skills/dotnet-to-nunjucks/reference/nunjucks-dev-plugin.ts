import * as fs from 'fs';
import * as path from 'path';
import nunjucks from 'nunjucks';
import { Plugin } from 'vite';
import * as Dict from './status-dict';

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

        // 移除 /a/tuan/ 前缀以处理基地址
        if (url.startsWith('/a/tuan/')) {
          url = url.substring(7); // 移除 '/a/tuan/' 前缀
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
          templatePath = 'layout.njk';
        }
        if ( templatePath === 'Tuan/TuanCopy.njk' ) {
          templatePath = templatePath.replace('TuanCopy.njk', 'TuanEdit.njk');
        }

        const fullTemplatePath = path.join(templateDir, templatePath);

        if (!fs.existsSync(fullTemplatePath)) {
          return next();
        }
        try {
          // 获取当前日期时间相关的变量
          const now = new Date();
          const sevenDaysAgo = new Date(now.getTime() - 7 * 24 * 60 * 60 * 1000);
          const tomorrow = new Date(now.getTime() + 24 * 60 * 60 * 1000);
          
          const html = nunjucks.render(templatePath, {
            // 域名配置变量 - 与 .env 文件中的变量保持一致
            SiteDomain_Res: env.VITE_SiteDomain_Res || '',
            SiteDomain_MP: env.VITE_SiteDomain_MP || '',
            SiteDomain_PMSN: env.VITE_SiteDomain_PMSN || '',
            SiteDomain_Passport: env.VITE_SiteDomain_Passport || '',
            SiteDomain_Current: env.VITE_SiteDomain_Current || '',
            SiteDomain_MPAuth: env.VITE_SiteDomain_MPAuth || '',
            SiteDomain_CardVoucherMP: env.VITE_SiteDomain_CardVoucherMP || '',
            SiteDomain_SPLapp: env.VITE_SiteDomain_SPLapp || '',
            SiteDomain_UserCenter: env.VITE_SiteDomain_UserCenter || '',
            Site_AppletsUrl: env.VITE_Site_AppletsUrl || '',
            Site_API_Home: env.VITE_Site_API_Home || '',
            SiteDomain_ClientUserMP: env.VITE_SiteDomain_ClientUserMP || '',
            
            // 上传和媒体相关
            UploadBasePath: env.VITE_UploadBasePath || '',
            VideoFilePath: env.VITE_VideoFilePath || '',
            DynamicImagePath: env.VITE_DynamicImagePath || '',
            DynamicImgFolder: env.VITE_DynamicImgFolder || '',
            DynamicDefaultSrc: env.VITE_DynamicDefaultSrc || '',
            
            // App配置
            AppID: env.VITE_TaobaoIsvAppID || '0',
            Dict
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