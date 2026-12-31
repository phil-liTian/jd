import fs from 'fs';
import path from 'path';
import nunjucks from 'nunjucks';
import { loadEnv } from 'vite';

/**
 * 加载配置文件（从环境变量读取）
 * @param {string} envName - 环境名称
 * @returns {Object} 配置对象
 */
function loadConfig(envName = 'development') {
  // 使用 Vite 的 loadEnv 加载环境变量
  const env = loadEnv(envName, process.cwd(), '');
  
  // 从加载的环境变量中构建配置对象
  return {
    // 部署路径
    Site_JSBasePath: env.VITE_Site_JSBasePath,
    staticJs: env.VITE_Site_JSBasePath,
    staticJsPath: env.VITE_Site_JSBasePath,
    
    // 资源域名
    Domain_ResUrl: env.VITE_Domain_ResUrl,
    domainResUrl: env.VITE_Domain_ResUrl,
    
    // 站点相关
    Site_LiteApp: env.VITE_Site_LiteApp,
    SiteUrl: env.VITE_Site_LiteApp,
    SiteDomain_MP: env.VITE_SiteDomain_MP,
    
    // 上传和图片服务
    Site_Upload: env.VITE_Site_Upload,
    UploadBaseURL: env.VITE_Site_Upload,
    ImgBaseURL: env.VITE_Site_Upload3,
    Site_i1: env.VITE_Site_i1,
    SiteI1: env.VITE_Site_i1,
    
    // 其他服务域名
    Site_PMSN: env.VITE_Site_PMSN,
    Site_Passport: env.VITE_Site_Passport,
    Site_Config: env.VITE_Site_Config,
    SiteConfig: env.VITE_Site_Config,
    
    // 版本号
    version: '1.0.0',
    
    // API 基础路径
    ApiBase: '/api/liteapp',
    
    // 下载 URL
    DownloadUrl: env.VITE_DownloadExportSiteUrl,
    
    // mp 资源域名
    SiteDomain_MpRes: env.VITE_SiteDomain_mpRes
  };
}

/**
 * 生成 Nunjucks 模板变量（从环境变量和配置文件生成）
 * @param {Object} config - 配置对象
 * @param {Object} env - 环境变量对象
 * @returns {Object} 模板变量
 */
function generateTemplateVars(config, env, publicPath) {
  // 从配置对象中获取值，配置对象已经包含了从环境变量加载的值
  return {
    // 部署路径 (publicPath)
    publicPath: publicPath || '/',
    
    // 静态资源路径
    Site_JSBasePath: config.Site_JSBasePath || '',
    staticJs: config.staticJs || '',
    staticJsPath: config.staticJsPath || '',
    
    // 资源域名
    Domain_ResUrl: config.Domain_ResUrl || '',
    domainResUrl: config.domainResUrl || '',
    
    // 站点相关
    Site_LiteApp: config.Site_LiteApp || '',
    SiteUrl: config.SiteUrl || '',
    SiteDomain_MP: config.SiteDomain_MP || '',
    
    // 上传和图片服务
    Site_Upload: config.Site_Upload || '',
    UploadBaseURL: config.UploadBaseURL || '',
    ImgBaseURL: config.ImgBaseURL || '',
    Site_i1: config.Site_i1 || '',
    SiteI1: config.SiteI1 || '',
    
    // 其他服务域名
    Site_PMSN: config.Site_PMSN || '',
    Site_Passport: config.Site_Passport || '',
    Site_Config: config.Site_Config || '',
    SiteConfig: config.SiteConfig || '',
    
    // 版本号
    version: config.version || '1.0.0',
    
    // API 基础路径
    ApiBase: config.ApiBase || '/api/liteapp',
    
    // 下载 URL
    DownloadUrl: config.DownloadUrl || '',
    
    // mp 资源域名
    SiteDomain_MpRes: config.SiteDomain_MpRes || ''
  };
}

/**
 * Nunjucks 编译插件 - 支持开发和构建模式
 */
export function nunjucksCompilePlugin(sitePath) {
  let viteServer = null;
  let njkEnv = null;

  // 公共的编译函数
  const compileTemplates = async (buildMode) => {
    let hasError = false;
    
    try {
      // 确保输出目录存在
      const distDir = path.join(process.cwd(), 'dist');
      if (!fs.existsSync(distDir)) {
        fs.mkdirSync(distDir, { recursive: true });
      }

      // 初始化 Nunjucks 环境
      if (!njkEnv) {
        njkEnv = nunjucks.configure('src', {
          autoescape: true,
          trimBlocks: true,
          lstripBlocks: true,
          noCache: true
        });

        // 添加 withPublicPath 过滤器
        njkEnv.addFilter('withPublicPath', function(path) {
          const publicPath = this.lookup('publicPath') || '/';
          if (!path) return '';
          
          // 如果路径已经是完整URL,直接返回
          if (/^https?:\/\//.test(path) || /^\/\//.test(path)) {
            return path;
          }
          
          // 如果路径已经以 / 开头,拼接 publicPath
          if (path.startsWith('/')) {
            return publicPath === '/' ? path : publicPath.slice(0, -1) + path;
          }
          
          // 如果是相对路径,添加 publicPath
          return publicPath === '/' ? '/' + path : publicPath + path;
        });
      }

      // 获取 Vite 的 mode（development 或 production）
      // 使用传入的 buildMode 参数获取当前构建模式
      const mode = buildMode || 'production';
      console.log('[Nunjucks] Build mode:', mode);
      
      // 加载配置
      const config = loadConfig(mode);
      
      // 加载环境变量
      const env = loadEnv(mode, process.cwd(), '');
      console.log('[Nunjucks] Loaded environment variables, publicPath:', env.VITE_SitePath);
      
      const templateContext = generateTemplateVars(config, env, sitePath);

      // 递归遍历 src 目录，找到所有 .njk 文件
      const srcDir = path.join(process.cwd(), 'src');
      const compileFiles = (dir, baseDir) => {
        const entries = fs.readdirSync(dir, { withFileTypes: true });

        for (const entry of entries) {
          const fullPath = path.join(dir, entry.name);
          const relativePath = path.relative(baseDir, fullPath);

          if (entry.isDirectory()) {
            compileFiles(fullPath, baseDir);
          } else if (entry.name.endsWith('.njk')) {
            // 编译单个模板文件
            let outputRelativePath = path.dirname(relativePath);
            const fileName = entry.name.replace('.njk', '.html');
            
            // 如果是 views 目录下的文件，去掉 views 层级
            if (relativePath.startsWith('views/')) {
              outputRelativePath = relativePath.substring(6);
              outputRelativePath = path.dirname(outputRelativePath);
              if (outputRelativePath === '.') {
                outputRelativePath = '';
              }
            }
            
            let outputFile;
            if (outputRelativePath === '' || outputRelativePath === '.') {
              outputFile = path.join(distDir, fileName);
            } else {
              const outputDir = path.join(distDir, outputRelativePath);
              if (!fs.existsSync(outputDir)) {
                fs.mkdirSync(outputDir, { recursive: true });
              }
              outputFile = path.join(outputDir, fileName);
            }
            
            const templatePath = path.relative(path.join(process.cwd(), 'src'), fullPath);

            try {
              const rendered = njkEnv.render(templatePath, templateContext);
              console.log(`  ✓ Writing to: ${outputFile}`);
              fs.writeFileSync(outputFile, rendered);
              console.log(`  ✓ Compiled: ${templatePath} -> ${path.relative(distDir, outputFile)}`);
              console.log(`  ✓ File size: ${rendered.length} bytes`);
            } catch (error) {
              console.error(`  ✗ Error compiling ${templatePath}:`, error.message);
              hasError = true;
            }
          }
        }
      };

      compileFiles(srcDir, srcDir);

      // 复制静态资源
      const copyDir = (src, dest) => {
        if (!fs.existsSync(dest)) {
          fs.mkdirSync(dest, { recursive: true });
        }
        const entries = fs.readdirSync(src, { withFileTypes: true });
        for (const entry of entries) {
          const srcPath = path.join(src, entry.name);
          const destPath = path.join(dest, entry.name);
          if (entry.isDirectory()) {
            copyDir(srcPath, destPath);
          } else {
            fs.copyFileSync(srcPath, destPath);
          }
        }
      };

      const publicPath = path.join(process.cwd(), 'public');
      if (fs.existsSync(publicPath)) {
        const entries = fs.readdirSync(publicPath, { withFileTypes: true });
        for (const entry of entries) {
          const srcPath = path.join(publicPath, entry.name);
          const destPath = path.join(distDir, entry.name);
          if (entry.isDirectory()) {
            copyDir(srcPath, destPath);
          } else {
            fs.copyFileSync(srcPath, destPath);
          }
        }
      }

      if (!hasError) {
        console.log('[Nunjucks] Compilation completed\n');
      }
    } catch (error) {
      console.error('[Nunjucks] Compilation failed:', error.message);
      hasError = true;
    }

    // 编译失败时直接退出进程
    if (hasError) {
      process.exit(1);
    }
  };

  return {
    name: 'nunjucks-compile',

    configureServer(server) {
      viteServer = server;

      const copyAssets = () => {
        const publicPath = path.join(process.cwd(), 'public');
        const distPath = path.join(process.cwd(), 'dist');
        
        // 递归复制目录的函数
        const copyDir = (src, dest) => {
          if (!fs.existsSync(dest)) {
            fs.mkdirSync(dest, { recursive: true });
          }
          const items = fs.readdirSync(src, { withFileTypes: true });
          for (const item of items) {
            const s = path.join(src, item.name);
            const d = path.join(dest, item.name);
            if (item.isDirectory()) {
              copyDir(s, d);
            } else {
              fs.copyFileSync(s, d);
            }
          }
        };
        
        if (fs.existsSync(publicPath)) {
          const entries = fs.readdirSync(publicPath, { withFileTypes: true });
          
          for (const entry of entries) {
            const srcPath = path.join(publicPath, entry.name);
            const destPath = path.join(distPath, entry.name);
            
            if (entry.isDirectory()) {
              copyDir(srcPath, destPath);
            } else {
              fs.copyFileSync(srcPath, destPath);
            }
          }
        }
      };

      // 服务器启动后立即编译
      server.httpServer.once('listening', async () => {
        await compileTemplates(server.config.mode);
        if (viteServer) {
          viteServer.ws.send({ type: 'full-reload' });
        }
      });

      // 监听文件变化
      server.watcher.on('change', async (file) => {
        const relativePath = path.relative(process.cwd(), file);
        
        if (file.endsWith('.njk') || file.endsWith('.json')) {
          console.log(`\n[Nunjucks] File changed: ${relativePath}`);
          await compileTemplates(server.config.mode);
          if (viteServer) {
            viteServer.ws.send({ type: 'full-reload' });
          }
        } else if (relativePath.startsWith('public')) {
          console.log(`\n[Assets] File changed: ${relativePath}`);
          copyAssets();
          if (viteServer) {
            viteServer.ws.send({ type: 'full-reload' });
          }
        }
      });
    },

    // 构建开始钩子
    buildStart(options) {
      console.log('[Nunjucks] buildStart hook triggered, watchMode:', this.meta.watchMode);
      console.log('[Nunjucks] build options:', options);
      // 在构建开始时执行编译
      if (this.meta.watchMode === false) {
        console.log('[Nunjucks] Starting template compilation...');
        compileTemplates(this.env || options?.mode || 'production');
      } else {
        console.log('[Nunjucks] Skipping compilation in watch mode');
      }
    },

    // 构建结束钩子
    closeBundle() {
      // 确保所有文件都已生成
      const distDir = path.join(process.cwd(), 'dist');
      if (fs.existsSync(distDir)) {
        const files = fs.readdirSync(distDir, { recursive: true });
        console.log(`[Nunjucks] Output files: ${files.length} items`);
      }
    }
  };
}