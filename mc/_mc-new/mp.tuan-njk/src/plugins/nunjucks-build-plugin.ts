import * as fs from 'fs';
import * as path from 'path';
import nunjucks from 'nunjucks';
import { Plugin } from 'vite';

interface NunjucksBuildPluginOptions {
  templateDir?: string;
  outputDir?: string;
  envVars?: Record<string, any>;
}

export default function nunjucksBuildPlugin(options: NunjucksBuildPluginOptions = {}): Plugin {
  const {
    templateDir = path.join(process.cwd(), 'src/templates'),
    outputDir = path.join(process.cwd(), 'dist'),
    envVars = {}
  } = options;

  // 调试信息：打印可用的环境变量

  // 配置Nunjucks环境
  const env = nunjucks.configure(templateDir, {
    autoescape: true,
    trimBlocks: true,
    lstripBlocks: true,
    watch: false, // 生产环境不需要监听
  });

  return {
    name: 'vite-plugin-nunjucks-build',
    apply: 'build', // 只在构建时应用
    
    async buildStart() {
      console.log('开始编译Nunjucks模板...');
      
      // 确保输出目录存在
      if (!fs.existsSync(outputDir)) {
        fs.mkdirSync(outputDir, { recursive: true });
      }
    },

    async generateBundle(options, bundle) {
      console.log('生成静态HTML文件...');
      
      try {
        // 获取所有模板文件
        const templateFiles = getAllTemplateFiles(templateDir);
        
        
        for (const templateFile of templateFiles) {
          const relativePath = path.relative(templateDir, templateFile);
          const templateName = relativePath.replace(/\\/g, '/'); // Windows兼容
          
          try {

            const now = new Date();
            const sevenDaysAgo = new Date(now.getTime() - 6 * 24 * 60 * 60 * 1000);
            const tomorrow = new Date(now.getTime() + 24 * 60 * 60 * 1000);
            // 渲染模板
            const html = nunjucks.render(templateName, {
              // 这里的内容是根据layout中定义的变量动态生成的
              // 从环境变量获取配置 - 根据appsettings.Development.json映射
              // 静态资源路径变量
              staticJs: envVars.VITE_Site_JSBasePath + "cms/mp/plugins/",
              mpStaticJs: envVars.VITE_Site_MpJSBasePath,
              // 域名配置变量
              siteDomain: envVars.VITE_SITE_DOMAIN || '',
              siteDomainRes: envVars.VITE_SITE_DOMAIN_RES || '',
              siteDomainMP: envVars.VITE_SITE_DOMAIN_MP || '',
              siteDomainCurrent: envVars.VITE_SITE_DOMAIN_CURRENT || '',
              siteDomainPassport: envVars.VITE_SITE_DOMAIN_PASSPORT || '',
              siteDomainPMSN: envVars.VITE_SITE_DOMAIN_PMSN || '',
              siteDomainMPAuth: envVars.VITE_SITE_DOMAIN_MPAUTH || '',
              siteDomainCardVoucherMP: envVars.VITE_SITE_DOMAIN_CARD_VOUCHER_MP || '',
              siteDomainClientUserMP: envVars.VITE_SERVICE_CLIENTUSERMP || '',
              siteDomainConfig: envVars.VITE_SITE_CONFIG || '',
              siteDomainAppletsUrl: envVars.VITE_SITE_DOMAIN_SPLAPP || '',
              siteDomainHomeUrl: envVars.VITE_SITE_DOMAIN_SPLAPP_HUI || '',
              siteDomainUserCenterUrl: envVars.VITE_SITE_DOMAIN_USERCENTER || '',
              siteAPIHome: envVars.VITE_API_BASE_URL || '',
              uploadBasePath: envVars.VITE_UPLOAD_BASE_PATH || '',
              dynamicImagePath: envVars.VITE_DYNAMIC_IMAGE_PATH || '',
              imgFolder: envVars.VITE_DYNAMIC_IMG_FOLDER || '',
              defaultSrc: envVars.VITE_DYNAMIC_DEFAULT_SRC || '',
              videoFilePath: envVars.VITE_VIDEO_FILE_PATH || '',
              domainPortUrl: '',
              environmentVersion: envVars.NODE_ENV === 'production' ? '' : '-t',
              mgroupID: 0,
              mallID: 0,
              shopID: 0,
              currentPagesUrl: '',
              appID: 0,
              uploadBaseURL: envVars.VITE_SITE_UPLOAD || '',
              imgBaseURL: envVars.VITE_SITE_i1 || '',
              siteAppletsUrl: envVars.VITE_SITE_APPLETSURL || '',
              siteHomeUrl: envVars.VITE_SITE_HOME_URL || '',
              siteUserCenterUrl: envVars.VITE_SITE_USERCENTER_URL || '',
              siteDomainCardVoucherService: envVars.VITE_SITE_DOMAIN_CARD_VOUCHER_SERVICE || '',
              siteDomainClientUserService: envVars.VITE_SITE_DOMAIN_CLIENT_USER_SERVICE || '',
              siteDomainLotteryService: envVars.VITE_SITE_DOMAIN_LOTTERY_SERVICE || '',
              siteDomainFunService: envVars.VITE_SITE_DOMAIN_FUN_SERVICE || '',
              siteDomainMallService: envVars.VITE_SITE_DOMAIN_MALL_SERVICE || '',
              siteDomainContentAPI: envVars.VITE_SITE_DOMAIN_CONTENT_API || '',
              siteDomainContentMP: envVars.VITE_SITE_DOMAIN_CONTENT_MP || '',
              siteDomainLappContent: envVars.VITE_SITE_DOMAIN_LAPP_CONTENT || '',
              siteDomainOpenPlatform: envVars.VITE_SITE_DOMAIN_OPEN_PLATFORM || '',
              siteDomainEyes: envVars.VITE_SITE_DOMAIN_EYES || '',
              mallcoo_api: envVars.VITE_MALLCOO_API || '',
              siteDomainCMS_XMB: envVars.VITE_SITE_DOMAIN_CMS_XMB || '',
              siteDomainLottery: envVars.VITE_SITE_DOMAIN_LOTTERY || '',
              service_MessageCenter: envVars.VITE_SERVICE_MESSAGE_CENTER || '',
              service_MessageCenter2: envVars.VITE_SERVICE_MESSAGE_CENTER2 || '',
              siteDomainIncentive: envVars.VITE_SITE_DOMAIN_INCENTIVE || '',
              service_VIP: envVars.VITE_SERVICE_VIP || '',
              MP_VIP: envVars.VITE_MP_VIP || '',
              siteDomainServiceMarket: envVars.VITE_SITE_DOMAIN_SERVICE_MARKET || '',
              service_ServiceMarket: envVars.VITE_SERVICE_SERVICEMARKET || '',
              siteDomainExt_Coupon: envVars.VITE_SITE_DOMAIN_EXT_COUPON || '',
              couponthird_Service: envVars.VITE_COUPONTHIRD_SERVICE || '',
              siteDomainCustomService: envVars.VITE_SITE_DOMAIN_CUSTOM_SERVICE || '',
              siteDomainMeiTuanService: envVars.VITE_SITE_DOMAIN_MEITUAN_SERVICE || '',
              siteDomainCatering: envVars.VITE_SITE_DOMAIN_CATERING || '',
              gift_Api: envVars.VITE_GIFT_API || '',
              BI_MP: envVars.VITE_BI_MP || '',
              siteDomainOSS: envVars.VITE_SITE_DOMAIN_OSS || '',
              uploadFile_OSS: envVars.VITE_UPLOAD_FILE_OSS || '',
              downloadUrl_OSS: envVars.VITE_DOWNLOAD_URL_OSS || '',
              siteDomainCatering_API: envVars.VITE_SITE_DOMAIN_CATERING_API || '',
              liteapp_Service: envVars.VITE_LITEAPP_SERVICE || '',
              rabbitMQ_BzLog: envVars.VITE_RABBITMQ_BZLOG || '',
              service_Pay: envVars.VITE_SERVICE_PAY || '',
              shopping_Service: envVars.VITE_SHOPPING_SERVICE || '',
              site_Plugin: envVars.VITE_SITE_PLUGIN || '',
              site_AppletsUrl: envVars.VITE_SITE_APPLETSURL || '',
              site_API_Home: envVars.VITE_SITE_API_HOME || '',
              callUrl: {
                clientUserUrl: envVars.VITE_SITE_DOMAIN_CLIENT_USER_MP || '',
                payCenterUrl: envVars.VITE_SITE_DOMAIN_PAYCENTER || ''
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
              SiteDomain_MpRes: envVars.VITE_SiteDomain_mpRes || ''
            });

            // 确定输出文件路径
            let outputFileName = templateName.replace(/\.njk$/, '.html');
            
            // 特殊处理：home.njk -> index.html
            // if (outputFileName === 'home.html') {
            //   outputFileName = 'index.html';
            // }
            
            const outputPath = path.join(outputDir, outputFileName);
            
            // 确保输出目录存在
            const outputFileDir = path.dirname(outputPath);
            if (!fs.existsSync(outputFileDir)) {
              fs.mkdirSync(outputFileDir, { recursive: true });
            }
            
            // 写入HTML文件
            fs.writeFileSync(outputPath, html, 'utf-8');
            
            // 特殊处理：如果生成的是Tuan/TuanEdit.html，则额外生成Tuan/TuanCopy.html
            if (outputFileName === 'Tuan/TuanEdit.html') {
              const copyOutputPath = path.join(outputDir, 'Tuan/TuanCopy.html');
              const copyOutputFileDir = path.dirname(copyOutputPath);
              if (!fs.existsSync(copyOutputFileDir)) {
                fs.mkdirSync(copyOutputFileDir, { recursive: true });
              }
              fs.writeFileSync(copyOutputPath, html, 'utf-8');
            }
            
          } catch (error) {
            console.error(`✗ 模板渲染失败: ${templateName}`, error);
            throw error;
          }
        }
        
        console.log(`✓ 共生成 ${templateFiles.length} 个静态HTML文件`);
      } catch (error) {
        console.error('✗ 构建过程出错:', error);
        throw error;
      }
    }
  };
}

/**
 * 递归获取所有模板文件
 */
function getAllTemplateFiles(dir: string, files: string[] = []): string[] {
  const items = fs.readdirSync(dir);
  
  for (const item of items) {
    const fullPath = path.join(dir, item);
    const stat = fs.statSync(fullPath);
    
    if (stat.isDirectory()) {
      getAllTemplateFiles(fullPath, files);
    } else if (item.endsWith('.njk')) {
      files.push(fullPath);
    }
  }
  
  return files;
}