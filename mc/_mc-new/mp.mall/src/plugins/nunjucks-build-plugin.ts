import * as fs from 'fs';
import * as path from 'path';
import nunjucks from 'nunjucks';
import { Plugin } from 'vite';
import * as Dict from './status-dict';

interface NunjucksBuildPluginOptions {
  templateDir?: string;
  outputDir?: string;
  env?: Record<string, any>;
}

export default function nunjucksBuildPlugin(options: NunjucksBuildPluginOptions = {}): Plugin {
  const {
    templateDir = path.join(process.cwd(), 'src/templates'),
    outputDir = path.join(process.cwd(), 'dist'),
    env = {}
  } = options;

  // 调试信息：打印可用的环境变量

  // 配置Nunjucks环境
  nunjucks.configure(templateDir, {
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
            const sevenDaysAgo = new Date(now.getTime() - 7 * 24 * 60 * 60 * 1000);
            const tomorrow = new Date(now.getTime() + 24 * 60 * 60 * 1000);
            // 渲染模板
            const html = nunjucks.render(templateName, {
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
              shopID: 0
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
            console.log(`✓ 生成静态文件: ${outputFileName}`);

            // PageEdit 编辑类 action 别名产物：
            // 源码里 IndexPageEdit / AliIndexPageEdit / WeixinMiniIndexPageEdit /
            // WxMiniLoginIndexPageEdit / UserCenterSettingEdit 都是 Controller 的 action，
            // 方法体统统 return View("PageEdit") 复用同一视图。前后端分离后无路由层，
            // 故在此把 PageEdit.njk 的渲染结果额外多输出为这些 action 同名 HTML，
            if (templateName === 'Page/PageEdit.njk') {
              const pageEditAliases = [
                // 'Page/IndexPageEdit.html',
                // 'Page/AliIndexPageEdit.html',
                // 'Page/WeixinMiniIndexPageEdit.html',
                'Page/WxMiniLoginIndexPageEdit.html',
                // 'Page/UserCenterSettingEdit.html',
              ];
              for (const aliasName of pageEditAliases) {
                const aliasPath = path.join(outputDir, aliasName);
                const aliasDir = path.dirname(aliasPath);
                if (!fs.existsSync(aliasDir)) {
                  fs.mkdirSync(aliasDir, { recursive: true });
                }
                fs.writeFileSync(aliasPath, html, 'utf-8');
              }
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