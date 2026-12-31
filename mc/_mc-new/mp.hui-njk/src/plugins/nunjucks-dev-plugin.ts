/*
 * @Author: phil
 * @Date: 2026-02-27 15:28:21
 */
/**
 * Nunjucks 开发环境配置
 * 为 Vite 开发服务器提供 Nunjucks 渲染支持
 */

import * as fs from 'fs';
import * as path from 'path';
import { Plugin } from 'vite';

// 导入状态字典枚举
import * as Dict from './status-dict';

// 延迟加载 nunjucks 模块
let nunjucks: any;

interface NunjucksPluginOptions {
  templateDir?: string;
  dataDir?: string;
}

export default function nunjucksDevPlugin(options: NunjucksPluginOptions = {}, env: Record<string, string> = {}): Plugin {
  const {
    templateDir = path.join(process.cwd(), 'src/templates'),
    dataDir = path.join(process.cwd(), 'src/config'),
  } = options;

  // 延迟配置 nunjucks，在插件初始化时完成
  let nunjucksConfigured = false;

  const configureNunjucks = async () => {
    if (!nunjucksConfigured) {
      if (!nunjucks) {
        const nunjucksModule = await import('nunjucks');
        nunjucks = nunjucksModule.default || nunjucksModule;
      }
      nunjucks.configure(templateDir, {
        autoescape: true,
        trimBlocks: true,
        lstripBlocks: true,
        watch: true,
      });
      nunjucksConfigured = true;
    }
  };

  return {
    name: 'vite-plugin-nunjucks-dev',
    async configureServer(server) {
      // 确保 nunjucks 已配置
      await configureNunjucks();
      
      const assetsDir = path.join(process.cwd(), 'src/assets');

      server.middlewares.use(async (req, res, next) => {
        if (req.method !== 'GET') {
          return next();
        }

        let url = req.url!;

        // 移除 /a/hui/ 前缀以处理基地址
        if (url.startsWith('/a/hui/')) {
          url = url.substring(7); // 移除 '/a/hui/' 前缀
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
          // 确保 nunjucks 已配置
          await configureNunjucks();
          const html = nunjucks.render(templatePath, {
            ...getDevData(dataDir),
            // 从环境变量获取配置 - 根据appsettings.Development.json映射
            siteDomainRes: process.env.VITE_SITE_DOMAIN_RES || 'https://res-t.mallcoo.net/',
            siteDomainCurrent: process.env.VITE_SITE_DOMAIN_CURRENT || 'http://localhost:5173/',
            siteDomainClientUserMP: process.env.VITE_SITE_DOMAIN_CLIENT_USER_MP || '//user.mp-t.mallcoo.cn/',
            siteDomainHomeUrl: process.env.VITE_SITE_DOMAIN_SPLAPP_HUI || 'https://m-t.mallcoo.cn/a/hui/',
            uploadBasePath: process.env.VITE_UPLOAD_BASE_PATH || 'https://upload3-t.mallcoo.cn/',
            dynamicImagePath: process.env.VITE_DYNAMIC_IMAGE_PATH || 'https://i1-midend-t.mallcoo.net/',
            imgFolder: process.env.VITE_DYNAMIC_IMG_FOLDER || 'sp_mall',
            defaultSrc: process.env.VITE_DYNAMIC_DEFAULT_SRC || '/82de37a0-db14-4c23-aca9-58900758c2e7_500x1_3_0_0.jpg',
            videoFilePath: process.env.VITE_VIDEO_FILE_PATH || 'https://v1-t.mallcoo.net/',
            domainPortUrl: '/api/hui',
            environmentVersion: process.env.NODE_ENV === 'production' ? '' : '-t',
            version: Date.now(),
            mallID: 0,
            SiteDomain_MpRes: process.env.VITE_SiteDomain_mpRes || '',
            siteDomainMpMidend: process.env.VITE_SITE_DOMAIN_MP || 'https://mp-midend-t.mallcoo.net/',
            // 注入状态字典枚举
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

function getDevData(dataDir: string): Record<string, any> {
  const dataPath = path.join(dataDir, 'pages.ts');
  if (fs.existsSync(dataPath)) {
    try {
      delete require.cache[require.resolve(dataPath)];
      const pages = require(dataPath);
      return pages;
    } catch (error) {
      console.error('Error loading dev data:', error);
    }
  }
  return {};
}
