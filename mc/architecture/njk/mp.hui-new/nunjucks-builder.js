import fs from 'fs';
import path from 'path';
import { glob } from 'glob';
import { fileURLToPath } from 'url';
import nunjucks from 'nunjucks';

const __filename = fileURLToPath(import.meta.url);
const __dirname = path.dirname(__filename);

// 读取配置文件
function loadConfig() {
  try {
    const configPath = process.env.NODE_ENV === 'development' ? './config/development.json' : './config/product.json';
    return JSON.parse(fs.readFileSync(configPath, 'utf-8'));
  } catch (error) {
    console.warn('无法读取配置文件，使用默认配置');
    return {};
  }
}

// 配置Nunjucks环境
function configureNunjucks() {
  const templatesPath = path.join(__dirname, 'src');
  const env = nunjucks.configure(templatesPath, {
    autoescape: true,
    noCache: true,
    watch: false
  });
  
  // 添加自定义过滤器
  env.addFilter('default', function(val, defaultVal) {
    return val || defaultVal;
  });
  
  return env;
}

// 处理单个Nunjucks模板文件
function processTemplate(filePath, env, templateData) {
  try {
    const content = fs.readFileSync(filePath, 'utf-8');
    const rendered = env.renderString(content, templateData);
    return rendered;
  } catch (error) {
    console.error(`处理模板文件失败: ${filePath}`, error);
    throw error;
  }
}

// 添加完整的HTML结构
function createFullHtml(content, title = '页面') {
  return `<!DOCTYPE html>
<html lang="zh-CN">
<head>
  <meta charset="UTF-8">
  <meta name="viewport" content="width=device-width, initial-scale=1.0">
  <meta http-equiv="X-UA-Compatible" content="IE=edge">
  <title>${title}</title>
  <script>
    // URL参数获取函数
    function getUrlParam(name) {
      var reg = new RegExp("(^|&)" + name + "=([^&]*)(&|$)");
      var r = window.location.search.substr(1).match(reg);
      if (r != null) return unescape(r[2]);
      return null;
    }
  </script>
</head>
<body>
  ${content}
</body>
</html>`;
}

// 主构建函数
async function buildNjkFiles() {
  console.log('开始构建Nunjucks模板文件...');
  
  const config = loadConfig();
  const env = configureNunjucks();
  const njkFiles = glob.sync('src/**/*.njk');
  
  // 确保dist目录存在
  const distDir = path.join(__dirname, 'dist');
  if (!fs.existsSync(distDir)) {
    fs.mkdirSync(distDir, { recursive: true });
  }
  
  for (const file of njkFiles) {
    try {
      console.log(`处理文件: ${file}`);
      
      // 处理模板
      const rendered = processTemplate(file, env, config);
      
      // 生成文件名
      const relativePath = path.relative('src', file);
      const htmlFileName = relativePath.replace('.njk', '.html');
      const outputPath = path.join(distDir, htmlFileName);
      
      // 确保输出目录存在
      const outputDir = path.dirname(outputPath);
      if (!fs.existsSync(outputDir)) {
        fs.mkdirSync(outputDir, { recursive: true });
      }
      
      // 写入文件
      fs.writeFileSync(outputPath, rendered, 'utf-8');
      
      console.log(`生成HTML文件: ${outputPath}`);
    } catch (error) {
      console.error(`处理文件 ${file} 失败:`, error);
    }
  }
  
  console.log('Nunjucks模板构建完成！');
}

// 运行构建
if (import.meta.url === `file://${process.argv[1]}`) {
  buildNjkFiles().catch(console.error);
}

export { configureNunjucks, processTemplate, loadConfig };