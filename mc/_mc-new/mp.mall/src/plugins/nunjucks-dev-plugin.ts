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
        if (url.startsWith('/a/mp/')) {
          url = url.substring(6); // 移除 '/a/tuan/' 前缀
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
        // 直接提供 public 下的静态模板/资源文件（html/Json/htmlV2/cms/Templet/css/js/lib 等）
        // 背景：旧版 loadDotEjs 用 $.load('/a/mp/html/PageEjs/*.html') 加载 dot/ejs 模板，
        //       前缀被 strip 后这些路径若走 next() 会因原始 req.url 带 /a/mp/ 而 404，
        //       导致 #divEjs 内 <script id=ejsRow> 等模板缺失、左侧手机区组件渲染为空。
        //       这里对 public 下真实存在的文件直接以 fs 读取返回。
        if (/\.(html|json|css|js|png|jpe?g|gif|svg|woff2?|ttf|eot)$/i.test(url)) {
          const publicFilePath = path.join(process.cwd(), 'public', url);
          if (fs.existsSync(publicFilePath) && fs.statSync(publicFilePath).isFile()) {
            const ext = path.extname(publicFilePath);
            const mimeTypes: Record<string, string> = {
              '.html': 'text/html',
              '.json': 'application/json',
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
              const content = fs.readFileSync(publicFilePath);
              res.setHeader('Content-Type', `${contentType}; charset=utf-8`);
              res.end(content);
              return;
            } catch (error) {
              console.error('Error serving public file:', error);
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

        // Page 编辑类 action 别名映射到唯一视图 PageEdit.njk。
        // 背景：源码里 IndexPageEdit / AliIndexPageEdit / WeixinMiniIndexPageEdit /
        //       WxMiniLoginIndexPageEdit / UserCenterSettingEdit 都是 Controller 方法(action)，
        //       方法体最终统统 return View("PageEdit") 复用同一视图；前后端分离后无路由层，
        //       dev 插件是「URL 路径=njk 文件名」直映射，这些 action 名没有对应 .njk 文件会 404。
        //       故在此把它们全部重定向到 Page/PageEdit.njk，复刻源码「多 action 复用单视图」语义。
        //       真实场景由 URL query 的 platForm/pageType 注入(见下方 render ctx)区分。
        const pageEditActionAlias = [
          'Page/IndexPageEdit.njk',
          'Page/AliIndexPageEdit.njk',
          'Page/WeixinMiniIndexPageEdit.njk',
          'Page/WxMiniLoginIndexPageEdit.njk',
          'Page/UserCenterSettingEdit.njk',
        ];
        if (pageEditActionAlias.includes(templatePath)) {
          templatePath = 'Page/PageEdit.njk';
        }

        const fullTemplatePath = path.join(templateDir, templatePath);

        if (!fs.existsSync(fullTemplatePath)) {
          return next();
        }
        try {
          // 解析 URL query，注入模板 ctx。
          // 复刻源码：pageType/platForm 原由 Controller 按不同 action 硬编码传入；前后端分离后
          // 改由入口 URL 的 query 携带(如 /Page/WxMiniLoginIndexPageEdit?platForm=11&pageType=3)，
          // 使同一 PageEdit.njk 能按真实场景动态渲染，njk 内 default() 仅作兜底。
          const queryStr = (req.url!.split('?')[1]) || '';
          const query = new URLSearchParams(queryStr);
          const queryCtx: Record<string, string | number> = {};
          // platForm/pageType/ID 必须以数字注入：njk 内大量 pageType==2/3、platForm==11 是数值比较，
          // 若注入字符串 "3"，nunjucks 中 "3"==3 为 false 会导致整页 if 分支错乱。
          const numericKeys = ['platForm', 'pageType', 'ID'];
          for (const key of ['platForm', 'pageType', 'mallID', 'groupID', 'ID']) {
            const val = query.get(key) ?? query.get(key.toLowerCase());
            if (val !== null && val !== undefined && val !== '') {
              queryCtx[key] = numericKeys.includes(key) ? Number(val) : val;
            }
          }

          // 获取当前日期时间相关的变量
          const now = new Date();
          const sevenDaysAgo = new Date(now.getTime() - 7 * 24 * 60 * 60 * 1000);
          const tomorrow = new Date(now.getTime() + 24 * 60 * 60 * 1000);
          
          const html = nunjucks.render(templatePath, {
            // 布局文件变量 - 根据 _Layout.cshtml 中的变量映射
            title: env.VITE_TITLE || '互动项目管理系统',
            isMall: env.VITE_IS_MALL === 'true' || false,
            isIndex: env.VITE_IS_INDEX === 'true' || false,
            version: Math.floor(Math.random() * 1000000), // 随机版本号
            environmentVersion: env.NODE_ENV === 'production' ? '' : '-t',
            
            // 域名配置变量 - 与 .env 文件中的变量保持一致
            SiteDomain_Res: env.VITE_SiteDomain_Res || '',
            SiteDomain_MpRes: env.VITE_SiteDomain_mpRes || '',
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
            AlipayMiniAuthorizationUrl: env.VITE_AlipayMiniAuthorizationUrl || '',
            
            // 页面相关变量
            currentPagesUrl: '',
            mgroupID: 0,
            mallID: 0,
            shopID: 0,

            // URL query 注入(platForm/pageType/mallID/groupID/ID)，置于末尾以覆盖上方默认值。
            // 使 PageEdit.njk 等能按 URL 携带的真实场景渲染；无 query 时保持 njk 内 default() 兜底。
            ...queryCtx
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