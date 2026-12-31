import express from 'express';
import fs from 'fs';
import path from 'path';
import { glob } from 'glob';
import { fileURLToPath } from 'url';
import { configureNunjucks, loadConfig } from './nunjucks-builder.js';

const __filename = fileURLToPath(import.meta.url);
const __dirname = path.dirname(__filename);

const app = express();
const PORT = 3002;

// 配置Nunjucks环境
const env = configureNunjucks();
const config = loadConfig();

// 提供静态文件服务
app.use('/assets', express.static(path.join(__dirname, 'public/assets')));
app.use('/css', express.static(path.join(__dirname, 'public/assets/css')));
app.use('/img', express.static(path.join(__dirname, 'public/assets/img')));
app.use('/fancybox', express.static(path.join(__dirname, 'public/assets/fancybox')));

// 动态路由处理
app.get('*.html', (req, res) => {
  const htmlPath = req.path;
  const njkPath = htmlPath.replace('.html', '.njk');
  const templatePath = path.join(__dirname, 'src', njkPath);
  
  if (fs.existsSync(templatePath)) {
    try {
      // 使用Nunjucks渲染模板
      const content = fs.readFileSync(templatePath, 'utf-8');
      const rendered = env.renderString(content, config);
      res.send(rendered);
    } catch (error) {
      console.error(`渲染模板失败: ${templatePath}`, error);
      res.status(500).send(`
        <h1>模板渲染错误</h1>
        <p>文件: ${templatePath}</p>
        <p>错误: ${error.message}</p>
        <pre>${error.stack}</pre>
      `);
    }
  } else {
    res.status(404).send(`
      <h1>页面未找到</h1>
      <p>模板文件不存在: ${templatePath}</p>
      <p>请求路径: ${htmlPath}</p>
    `);
  }
});

// 根路径重定向到第一个可用页面
app.get('/', (req, res) => {
  const njkFiles = glob.sync('src/**/*.njk');
  if (njkFiles.length > 0) {
    const firstFile = njkFiles[0];
    const relativePath = path.relative('src', firstFile);
    const htmlPath = relativePath.replace('.njk', '.html');
    res.redirect(`/${htmlPath}`);
  } else {
    res.send('<h1>没有可用的页面</h1>');
  }
});

// 启动服务器
app.listen(PORT, () => {
  console.log(`开发服务器运行在: http://localhost:${PORT}`);
  console.log('可用页面:');
  
  const njkFiles = glob.sync('src/**/*.njk');
  njkFiles.forEach(file => {
    const relativePath = path.relative('src', file);
    const htmlPath = relativePath.replace('.njk', '.html');
    console.log(`  http://localhost:${PORT}/${htmlPath}`);
  });
});