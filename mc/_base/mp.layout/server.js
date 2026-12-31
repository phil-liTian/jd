const express = require('express');
const path = require('path');
const fs = require('fs');

const app = express();
const PORT = process.env.PORT || 3001;

// 提供src目录下的静态文件访问
app.use('/src', express.static(path.join(__dirname, 'src')));

// 提供根目录下的静态文件访问
app.use(express.static(__dirname));

// 添加CORS支持
app.use((req, res, next) => {
  res.header('Access-Control-Allow-Origin', '*');
  res.header('Access-Control-Allow-Headers', 'Origin, X-Requested-With, Content-Type, Accept');
  res.header('Access-Control-Allow-Methods', 'GET, POST, PUT, DELETE, OPTIONS');
  next();
});

// 列出src目录下的所有文件
app.get('/api/files', (req, res) => {
  try {
    const files = fs.readdirSync(path.join(__dirname, 'src'));
    res.json({
      success: true,
      files: files.filter(file => file.endsWith('.js')),
      path: '/src'
    });
  } catch (error) {
    res.status(500).json({
      success: false,
      error: error.message
    });
  }
});

// 获取特定JS文件的内容
app.get('/api/file-content/:filename', (req, res) => {
  try {
    const filename = req.params.filename;
    if (!filename.endsWith('.js')) {
      return res.status(400).json({
        success: false,
        error: 'Only JS files are allowed'
      });
    }
    
    const filePath = path.join(__dirname, 'src', filename);
    
    // 安全检查：确保文件在src目录内
    const resolvedPath = path.resolve(filePath);
    const srcDir = path.resolve(path.join(__dirname, 'src'));
    
    if (!resolvedPath.startsWith(srcDir)) {
      return res.status(403).json({
        success: false,
        error: 'Access denied'
      });
    }
    
    if (!fs.existsSync(filePath)) {
      return res.status(404).json({
        success: false,
        error: 'File not found'
      });
    }
    
    const content = fs.readFileSync(filePath, 'utf8');
    res.json({
      success: true,
      filename: filename,
      content: content,
      size: content.length
    });
  } catch (error) {
    res.status(500).json({
      success: false,
      error: error.message
    });
  }
});

// 健康检查接口
app.get('/api/health', (req, res) => {
  res.json({
    success: true,
    message: 'Node server is running',
    timestamp: new Date().toISOString(),
    srcFiles: fs.readdirSync(path.join(__dirname, 'src')).filter(file => file.endsWith('.js'))
  });
});

// 根路径返回简单的HTML页面
app.get('/', (req, res) => {
  res.send(`
    <!DOCTYPE html>
    <html>
    <head>
        <title>Node Server - MP Layout</title>
        <style>
            body { font-family: Arial, sans-serif; margin: 40px; }
            .container { max-width: 800px; margin: 0 auto; }
            .file-list { background: #f5f5f5; padding: 20px; border-radius: 5px; }
            .api-info { background: #e8f4f8; padding: 20px; border-radius: 5px; margin-top: 20px; }
            code { background: #333; color: #fff; padding: 2px 6px; border-radius: 3px; }
        </style>
    </head>
    <body>
        <div class="container">
            <h1>Node Server for MP Layout</h1>
            <p>服务器正在运行，端口: ${PORT}</p>
            
            <div class="file-list">
                <h3>可用的JS文件 (在 /src 目录下):</h3>
                <ul>
                    ${fs.readdirSync(path.join(__dirname, 'src')).filter(file => file.endsWith('.js')).map(file => 
                      `<li><a href="/src/${file}" target="_blank">${file}</a> - <a href="/api/file-content/${file}">查看内容</a></li>`
                    ).join('')}
                </ul>
            </div>
            
            <div class="api-info">
                <h3>API 接口:</h3>
                <ul>
                    <li><code>GET /api/health</code> - 健康检查</li>
                    <li><code>GET /api/files</code> - 获取所有JS文件列表</li>
                    <li><code>GET /api/file-content/:filename</code> - 获取指定文件内容</li>
                    <li><code>GET /src/:filename</code> - 直接访问JS文件</li>
                </ul>
            </div>
        </div>
    </body>
    </html>
  `);
});

// 启动服务器
app.listen(PORT, () => {
  console.log(`Node服务器已启动`);
  console.log(`访问地址: http://localhost:${PORT}`);
  console.log(`直接访问src文件: http://localhost:${PORT}/src/`);
  console.log(`API接口: http://localhost:${PORT}/api/health`);
  console.log(`可用文件:`);
  
  const srcFiles = fs.readdirSync(path.join(__dirname, 'src')).filter(file => file.endsWith('.js'));
  srcFiles.forEach(file => {
    console.log(`  - ${file}: http://localhost:${PORT}/src/${file}`);
  });
});

module.exports = app;