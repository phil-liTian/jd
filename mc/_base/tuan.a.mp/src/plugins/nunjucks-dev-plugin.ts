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
          const sevenDaysAgo = new Date(now.getTime() - 6 * 24 * 60 * 60 * 1000);
          const tomorrow = new Date(now.getTime() + 24 * 60 * 60 * 1000);
          
          const html = nunjucks.render(templatePath, {
            // 这里的内容是根据layout中定义的变量动态生成的
            // 从环境变量获取配置 - 根据appsettings.Development.json映射
            // 静态资源路径变量
            staticJs: env.VITE_Site_JSBasePath + "cms/mp/plugins/",
            mpStaticJs: env.VITE_Site_MpJSBasePath,
            // 域名配置变量
            siteDomain: env.VITE_SITE_DOMAIN || '',
            siteDomainRes: env.VITE_SITE_DOMAIN_RES || '',
            siteDomainMP: env.VITE_SITE_DOMAIN_MP || '',
            siteDomainCurrent: env.VITE_SITE_DOMAIN_CURRENT || '',
            siteDomainPassport: env.VITE_SITE_DOMAIN_PASSPORT || '',
            siteDomainPMSN: env.VITE_SITE_DOMAIN_PMSN || '',
            siteDomainMPAuth: env.VITE_SITE_DOMAIN_MPAUTH || '',
            siteDomainCardVoucherMP: env.VITE_SITE_DOMAIN_CARD_VOUCHER_MP || '',
            siteDomainClientUserMP: env.VITE_SERVICE_CLIENTUSERMP || '',
            siteDomainConfig: env.VITE_SITE_CONFIG || '',
            siteDomainAppletsUrl: env.VITE_SITE_DOMAIN_SPLAPP || '',
            siteDomainHomeUrl: env.VITE_SITE_DOMAIN_SPLAPP_HUI || '',
            siteDomainUserCenterUrl: env.VITE_SITE_DOMAIN_USERCENTER || '',
            siteAPIHome: env.VITE_API_BASE_URL || '',
            uploadBasePath: env.VITE_UPLOAD_BASE_PATH || '',
            dynamicImagePath: env.VITE_DYNAMIC_IMAGE_PATH || '',
            imgFolder: env.VITE_DYNAMIC_IMG_FOLDER || '',
            defaultSrc: env.VITE_DYNAMIC_DEFAULT_SRC || '',
            videoFilePath: env.VITE_VIDEO_FILE_PATH || '',
            domainPortUrl: '',
            environmentVersion: process.env.NODE_ENV === 'production' ? '' : '-t',
            mgroupID: 0,
            mallID: 0,
            shopID: 0,
            currentPagesUrl: '',
            appID: 0,
            uploadBaseURL: env.VITE_SITE_UPLOAD || '',
            imgBaseURL: env.VITE_SITE_i1 || '',
            siteAppletsUrl: env.VITE_SITE_APPLETSURL || '',
            siteHomeUrl: env.VITE_SITE_HOME_URL || '',
            siteUserCenterUrl: env.VITE_SITE_USERCENTER_URL || '',
            siteDomainCardVoucherService: env.VITE_SITE_DOMAIN_CARD_VOUCHER_SERVICE || '',
            siteDomainClientUserService: env.VITE_SITE_DOMAIN_CLIENT_USER_SERVICE || '',
            siteDomainLotteryService: env.VITE_SITE_DOMAIN_LOTTERY_SERVICE || '',
            siteDomainFunService: env.VITE_SITE_DOMAIN_FUN_SERVICE || '',
            siteDomainMallService: env.VITE_SITE_DOMAIN_MALL_SERVICE || '',
            siteDomainContentAPI: env.VITE_SITE_DOMAIN_CONTENT_API || '',
            siteDomainContentMP: env.VITE_SITE_DOMAIN_CONTENT_MP || '',
            siteDomainLappContent: env.VITE_SITE_DOMAIN_LAPP_CONTENT || '',
            siteDomainOpenPlatform: env.VITE_SITE_DOMAIN_OPEN_PLATFORM || '',
            siteDomainEyes: env.VITE_SITE_DOMAIN_EYES || '',
            mallcoo_api: env.VITE_MALLCOO_API || '',
            siteDomainCMS_XMB: env.VITE_SITE_DOMAIN_CMS_XMB || '',
            siteDomainLottery: env.VITE_SITE_DOMAIN_LOTTERY || '',
            service_MessageCenter: env.VITE_SERVICE_MESSAGE_CENTER || '',
            service_MessageCenter2: env.VITE_SERVICE_MESSAGE_CENTER2 || '',
            siteDomainIncentive: env.VITE_SITE_DOMAIN_INCENTIVE || '',
            service_VIP: env.VITE_SERVICE_VIP || '',
            MP_VIP: env.VITE_MP_VIP || '',
            siteDomainServiceMarket: env.VITE_SITE_DOMAIN_SERVICE_MARKET || '',
            service_ServiceMarket: env.VITE_SERVICE_SERVICEMARKET || '',
            siteDomainExt_Coupon: env.VITE_SITE_DOMAIN_EXT_COUPON || '',
            couponthird_Service: env.VITE_COUPONTHIRD_SERVICE || '',
            siteDomainCustomService: env.VITE_SITE_DOMAIN_CUSTOM_SERVICE || '',
            siteDomainMeiTuanService: env.VITE_SITE_DOMAIN_MEITUAN_SERVICE || '',
            siteDomainCatering: env.VITE_SITE_DOMAIN_CATERING || '',
            gift_Api: env.VITE_GIFT_API || '',
            BI_MP: env.VITE_BI_MP || '',
            siteDomainOSS: env.VITE_SITE_DOMAIN_OSS || '',
            uploadFile_OSS: env.VITE_UPLOAD_FILE_OSS || '',
            downloadUrl_OSS: env.VITE_DOWNLOAD_URL_OSS || '',
            siteDomainCatering_API: env.VITE_SITE_DOMAIN_CATERING_API || '',
            liteapp_Service: env.VITE_LITEAPP_SERVICE || '',
            rabbitMQ_BzLog: env.VITE_RABBITMQ_BZLOG || '',
            service_Pay: env.VITE_SERVICE_PAY || '',
            shopping_Service: env.VITE_SHOPPING_SERVICE || '',
            site_Plugin: env.VITE_SITE_PLUGIN || '',
            site_AppletsUrl: env.VITE_SITE_APPLETSURL || '',
            site_API_Home: env.VITE_SITE_API_HOME || '',
            callUrl: {
              clientUserUrl: env.VITE_SITE_DOMAIN_CLIENT_USER_MP || '',
              payCenterUrl: env.VITE_SITE_DOMAIN_PAYCENTER || ''
            },
            // 退款订单列表页面特定变量
            title: '退款订单列表',
            orderId: '',
            // 时间范围变量
            applyTimeRange: sevenDaysAgo.toLocaleDateString('zh-CN') + ' ' + now.toLocaleTimeString('zh-CN', {hour: '2-digit', minute: '2-digit', hour12: false}) + ' 至 ' + tomorrow.toLocaleDateString('zh-CN') + ' ' + now.toLocaleTimeString('zh-CN', {hour: '2-digit', minute: '2-digit', hour12: false}),
            beginCreateTime: sevenDaysAgo.toLocaleDateString('zh-CN') + ' ' + now.toLocaleTimeString('zh-CN', {hour: '2-digit', minute: '2-digit', hour12: false}),
            endCreateTime: tomorrow.toLocaleDateString('zh-CN') + ' ' + now.toLocaleTimeString('zh-CN', {hour: '2-digit', minute: '2-digit', hour12: false}),
            beginRefundTime: '',
            endRefundTime: '',
            // 下拉列表数据
            channelInfoList: [
              { Channel: 1, ChannelName: '支付宝' },
              { Channel: 2, ChannelName: '微信支付' },
              { Channel: 3, ChannelName: '银行卡' },
              { Channel: 4, ChannelName: '现金' }
            ],
            tuanList: [],
            tuanTypeDict: [
              { Key: 1, Value: '团购' },
              { Key: 2, Value: '拼团' },
              { Key: 3, Value: '秒杀' },
            ],
            // 权限变量
            hasRefundOrderEditPermission: true,
            hasRefundOrderListPermission: true,
            // 其他变量
            siteDomainPayCenter: env.VITE_SITE_DOMAIN_PAYCENTER || '',
            desensitizationModel: {
              IsNickName: true,
              IsSMobile: true
            },
            SiteDomain_MpRes: env.VITE_SiteDomain_mpRes || ''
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