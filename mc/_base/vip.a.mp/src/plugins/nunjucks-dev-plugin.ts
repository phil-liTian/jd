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
            // 从环境变量获取配置 - 参考nunjucks-build-plugin.ts的实现
            staticJs: env.VITE_Site_JSBasePath + "cms/mp/plugins/",
            mpStaticJs: env.VITE_Site_MpRes || '',
            version: Date.now(),
            resCss: env.VITE_Site_MpRes + "mp/css/",
            resJS: env.VITE_Site_MpRes + "mp/js/",
            resLibs: env.VITE_Site_MpRes + "libs/",
            // 核心域名配置
            siteDomainRes: env.VITE_Site_MpRes,
            siteDomainImg: env.VITE_Site_i1,
            siteDomainMP: env.VITE_Site_MP,
            siteDomainCurrent: env.VITE_SiteDomain_CURRENT || env.VITE_SiteDomain,
            siteDomainPassport: env.VITE_SiteDomain_PASSPORT,
            siteDomainPMSN: env.VITE_SiteDomain_PMSN,
            siteDomainMPAuth: env.VITE_Service_MPAuth,
            siteDomainCardVoucherMP: env.VITE_SiteDomain_CARD_VOUCHER_MP,
            siteDomainClientUserMP: env.VITE_SiteDomain_CLIENT_USER_MP,
            siteDomainAppletsUrl: env.VITE_SiteDomain_SPLAPP,
            siteDomainHomeUrl: env.VITE_SiteDomain_SPLAPP_HUI,
            siteDomainUpload: env.VITE_Site_Upload || '',
            siteDomainUserCenterUrl: env.VITE_SiteDomain_USERCENTER,
            siteAPIHome: env.VITE_API_Base_URL,
            uploadBasePath: env.VITE_Upload_Base_Path,
            dynamicImagePath: env.VITE_Dynamic_Image_Path,
            imgFolder: env.VITE_Dynamic_Img_Folder,
            defaultSrc: env.VITE_DynamicDefaultSrc,
            videoFilePath: env.VITE_Video_File_Path,
            domainPortUrl: '',
            environmentVersion: process.env.NODE_ENV === 'production' ? '' : '-t',
            mgroupID: 0,
            mallID: 0,
            shopID: 0,
            currentPagesUrl: '',
            siteAppletsUrl: env.VITE_Site_APPLETSURL,
            siteHomeUrl: env.VITE_Site_HOME_URL,
            siteUserCenterUrl: env.VITE_Site_USERCENTER_URL,
            siteDomainCardVoucherService: env.VITE_SiteDomain_CARD_VOUCHER_SERVICE,
            siteDomainClientUserService: env.VITE_SiteDomain_CLIENT_USER_SERVICE,
            siteDomainLotteryService: env.VITE_SiteDomain_LOTTERY_SERVICE,
            siteDomainFunService: env.VITE_SiteDomain_FUN_SERVICE,
            siteDomainMallService: env.VITE_Service_Mall,
            siteDomainContentAPI: env.VITE_SiteDomain_CONTENT_API,
            siteDomainContentMP: env.VITE_SiteDomain_CONTENT_MP,
            siteDomainLappContent: env.VITE_SiteDomain_LAPP_CONTENT,
            siteDomainOpenPlatform: env.VITE_SiteDomain_OPEN_PLATFORM,
            siteDomainEyes: env.VITE_SiteDomain_EYES,
            mallcoo_api: env.VITE_MALLCOO_API,
            siteDomainCMS_XMB: env.VITE_SiteDomain_CMS_XMB,
            siteDomainLottery: env.VITE_SiteDomain_LOTTERY,
            service_MessageCenter: env.VITE_Service_MessageCenter,
            service_MessageCenter2: env.VITE_Service_MessageCenter2,
            siteDomainIncentive: env.VITE_SiteDomain_INCENTIVE,
            service_VIP: env.VITE_Service_VIP,
            MP_VIP: env.VITE_MP_VIP,
            siteDomainServiceMarket: env.VITE_SiteDomain_SERVICE_MARKET,
            service_ServiceMarket: env.VITE_Service_ServiceMarket,
            siteDomainExt_Coupon: env.VITE_SiteDomain_EXT_COUPON,
            couponthird_Service: env.VITE_COUPONTHIRD_SERVICE,
            siteDomainCustomService: env.VITE_SiteDomain_CUSTOM_SERVICE,
            siteDomainMeiTuanService: env.VITE_SiteDomain_MEITUAN_SERVICE,
            siteDomainCatering: env.VITE_SiteDomain_CATERING,
            gift_Api: env.VITE_GIFT_API,
            BI_MP: env.VITE_BI_MP,
            siteDomainOSS: env.VITE_SiteDomain_OSS,
            uploadFile_OSS: env.VITE_Upload_File_OSS,
            downloadUrl_OSS: env.VITE_Download_URL_OSS,
            siteDomainCatering_API: env.VITE_SiteDomain_CATERING_API,
            liteapp_Service: env.VITE_LITEAPP_SERVICE,
            rabbitMQ_BzLog: env.VITE_RABBITMQ_BzLog,
            service_Pay: env.VITE_Service_Pay,
            shopping_Service: env.VITE_SHOPPING_SERVICE,
            site_Plugin: env.VITE_SITE_PLUGIN,
            site_AppletsUrl: env.VITE_SITE_APPLETSURL,
            site_API_Home: env.VITE_SITE_API_HOME,
            callUrl: {
              clientUserUrl: env.VITE_SiteDomain_CLIENT_USER_MP
            },
            memberRightSiteUrl:env.VITE_MemberRightSiteUrl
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