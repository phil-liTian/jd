import fs from 'fs';
import path from 'path';
import { glob } from 'glob';
import { fileURLToPath } from 'url';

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

// 处理njk模板转换
function processNjkTemplate(content, templateData) {
  let html = content;
  
  // 替换配置变量
  Object.keys(templateData).forEach(key => {
    const regex = new RegExp(`{{\\s*${key}\\s*}}`, 'g');
    html = html.replace(regex, templateData[key] || '');
  });
  
  // 处理基本的njk语法
  html = html.replace(/{%\s*block\s+(\w+)\s*%}/g, '<!-- block:$1 -->');
  html = html.replace(/{%\s*endblock\s*%}/g, '<!-- endblock -->');
  html = html.replace(/{%\s*extends\s+["']([^"']+)["']\s*%}/g, '<!-- extends:$1 -->');
  
  return html;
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

// 主函数
async function buildNjkFiles() {
  console.log('开始构建njk文件...');
  
  const config = loadConfig();
  const njkFiles = glob.sync('src/**/*.njk');
  
  // 确保dist目录存在
  const distDir = path.join(__dirname, 'dist');
  if (!fs.existsSync(distDir)) {
    fs.mkdirSync(distDir, { recursive: true });
  }
  
  for (const file of njkFiles) {
    try {
      console.log(`处理文件: ${file}`);
      
      // 读取njk文件
      const content = fs.readFileSync(file, 'utf-8');
      
      // 处理模板
      const processed = processNjkTemplate(content, config);
      
      // 生成文件名
      const relativePath = path.relative('src', file);
      const htmlFileName = relativePath.replace('.njk', '.html');
      const outputPath = path.join(distDir, htmlFileName);
      
      // 确保输出目录存在
      const outputDir = path.dirname(outputPath);
      if (!fs.existsSync(outputDir)) {
        fs.mkdirSync(outputDir, { recursive: true });
      }
      
      // 生成完整的HTML
      const fullHtml = createFullHtml(processed, path.basename(file, '.njk'));
      
      // 写入文件
      fs.writeFileSync(outputPath, fullHtml, 'utf-8');
      
      console.log(`生成HTML文件: ${outputPath}`);
    } catch (error) {
      console.error(`处理文件 ${file} 失败:`, error);
    }
  }
  
  console.log('njk文件构建完成！');
}

// 运行构建
buildNjkFiles().catch(console.error);