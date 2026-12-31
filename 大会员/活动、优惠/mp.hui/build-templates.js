#!/usr/bin/env node

import { fileURLToPath } from 'url';
import { dirname, join } from 'path';
import { loadEnv } from 'vite';
import fs from 'fs';
import nunjucks from 'nunjucks';

const __filename = fileURLToPath(import.meta.url);
const __dirname = dirname(__filename);

// 加载环境变量
const env = loadEnv('production', process.cwd(), '');

// 配置Nunjucks环境
const templateDir = join(process.cwd(), 'src/templates');
const outputDir = join(process.cwd(), 'dist');

console.log('开始编译Nunjucks模板...');
console.log('模板目录:', templateDir);
console.log('输出目录:', outputDir);

// 确保输出目录存在
if (!fs.existsSync(outputDir)) {
  fs.mkdirSync(outputDir, { recursive: true });
}

// 配置Nunjucks环境
const envNunjucks = nunjucks.configure(templateDir, {
  autoescape: true,
  trimBlocks: true,
  lstripBlocks: true,
  watch: false,
});

// 添加状态字典工具函数
const StatusDict = {
  StatusEnum: {
    Normal: 1,
    Freezed: 0,
    Deleted: -1
  },
  StatusDict: {
    '1': '正常',
    '0': '冻结',
    '-1': '删除'
  },
  PromotionPayChannelDict: {
    '1': '支付宝',
    '2': '微信支付',
    '3': '银行卡',
    '4': '现金'
  },
  PromotionOrderStatusDict: {
    '1': '待支付',
    '2': '已支付',
    '3': '已取消',
    '4': '已退款'
  },
  AuditStatusTypeDict: {
    '0': '待审核',
    '1': '审核通过',
    '2': '审核拒绝'
  },
  getStatusName: function(status) {
    return this.StatusDict[status] || '未知状态';
  }
};

// 获取所有模板文件
function getAllTemplateFiles(dir, files = []) {
  const items = fs.readdirSync(dir);
  
  for (const item of items) {
    const fullPath = join(dir, item);
    const stat = fs.statSync(fullPath);
    
    if (stat.isDirectory()) {
      getAllTemplateFiles(fullPath, files);
    } else if (item.endsWith('.njk')) {
      files.push(fullPath);
    }
  }
  
  return files;
}

// 渲染模板
async function renderTemplates() {
  try {
    const templateFiles = getAllTemplateFiles(templateDir);
    console.log(`找到 ${templateFiles.length} 个模板文件`);
    
    for (const templateFile of templateFiles) {
      const relativePath = templateFile.replace(templateDir + '/', '');
      const templateName = relativePath.replace(/\\/g, '/');
      
      try {
        const now = new Date();
        const sevenDaysAgo = new Date(now.getTime() - 7 * 24 * 60 * 60 * 1000);
        const tomorrow = new Date(now.getTime() + 24 * 60 * 60 * 1000);
        
        // 渲染模板
        const html = nunjucks.render(templateName, {
          // 状态字典
          StatusDict,
          // 环境变量配置
          staticJs: env.VITE_Site_JSBasePath + "cms/mp/plugins/",
          mpStaticJs: env.VITE_Site_MpJSBasePath,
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
          environmentVersion: 'production' === 'production' ? '' : '-t',
          mgroupID: 0,
          mallID: 0,
          shopID: 0,
          currentPagesUrl: '',
          appID: 0,
          uploadBaseURL: env.VITE_SITE_UPLOAD || '',
          imgBaseURL: env.VITE_SITE_I1 || '',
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
          // 通用变量
          title: '优惠管理后台',
          orderId: '',
          applyTimeRange: sevenDaysAgo.toLocaleDateString('zh-CN') + ' 00:00 至 ' + tomorrow.toLocaleDateString('zh-CN') + ' 00:00',
          beginCreateTime: sevenDaysAgo.toLocaleDateString('zh-CN') + ' 00:00',
          endCreateTime: tomorrow.toLocaleDateString('zh-CN') + ' 00:00',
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
          }
        });

        // 确定输出文件路径
        let outputFileName = templateName.replace(/\.njk$/, '.html');
        const outputPath = join(outputDir, outputFileName);
        
        // 确保输出目录存在
        const outputFileDir = dirname(outputPath);
        if (!fs.existsSync(outputFileDir)) {
          fs.mkdirSync(outputFileDir, { recursive: true });
        }
        
        // 写入HTML文件
        fs.writeFileSync(outputPath, html, 'utf-8');
        console.log(`✓ 生成静态文件: ${outputFileName}`);
        
      } catch (error) {
        console.error(`✗ 模板渲染失败: ${templateName}`, error);
        throw error;
      }
    }
    
    console.log(`✓ 共生成 ${templateFiles.length} 个静态HTML文件`);
  } catch (error) {
    console.error('✗ 构建过程出错:', error);
    process.exit(1);
  }
}

// 执行构建
renderTemplates().then(() => {
  console.log('✓ 模板构建完成！');
}).catch((error) => {
  console.error('✗ 构建失败:', error);
  process.exit(1);
});