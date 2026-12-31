import * as fs from 'fs';
import * as path from 'path';
import nunjucks from 'nunjucks';
import { Plugin } from 'vite';

// 导入状态字典枚举
import * as Dict from './status-dict';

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
            // 渲染模板
            const html = nunjucks.render(templateName, {
              // 这里的内容是根据layout中定义的变量动态生成的
              // 从环境变量获取配置 - 根据appsettings.Development.json映射
              siteDomainRes: envVars.VITE_SITE_DOMAIN_RES || '',
              siteDomainCurrent: envVars.VITE_SITE_DOMAIN_CURRENT || '',
              siteDomainClientUserMP: envVars.VITE_SERVICE_CLIENTUSERMP || '',
              siteDomainHomeUrl: envVars.VITE_SITE_DOMAIN_SPLAPP_HUI || '',
              uploadBasePath: envVars.VITE_UPLOAD_BASE_PATH || '',
              dynamicImagePath: envVars.VITE_DYNAMIC_IMAGE_PATH || '',
              imgFolder: envVars.VITE_DYNAMIC_IMG_FOLDER || '',
              defaultSrc: envVars.VITE_DYNAMIC_DEFAULT_SRC || '',
              videoFilePath: envVars.VITE_VIDEO_FILE_PATH || '',
              domainPortUrl: '/api/hui',
              environmentVersion: envVars.NODE_ENV === 'production' ? '' : '-t',
              mallID: 0,
              SiteDomain_MpRes: envVars.VITE_SiteDomain_mpRes || '',
              siteDomainMpMidend: envVars.VITE_SITE_DOMAIN_MP || '',
              title: '退款订单列表',
              // 注入状态字典枚举
              Dict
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