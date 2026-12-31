import fs from 'fs';
import path from 'path';
import nunjucks from 'nunjucks';
import ora from 'ora';

// 创建进度条
const spinner = ora('正在构建项目...').start();

/**
 * 解析 .env 文件
 */
function parseEnvFile(envPath) {
  const content = fs.readFileSync(envPath, 'utf-8');
  const config = {};
  
  // 先提取 CM_DOMAIN_XXX 变量
  const cmDomainVars = {};
  const lines = content.split('\n');
  let inCmSection = false;
  
  for (const line of lines) {
    const trimmed = line.trim();
    if (trimmed.startsWith('# CM域名配置')) {
      inCmSection = true;
      continue;
    }
    if (trimmed === '' || trimmed.startsWith('#')) {
      continue;
    }
    if (inCmSection && trimmed.includes('=')) {
      const [key, ...valueParts] = trimmed.split('=');
      cmDomainVars[key.trim()] = valueParts.join('=').trim();
    }
  }
  
  // 解析所有配置，支持 {CM_DOMAIN_XXX} 格式的替换
  for (const line of lines) {
    const trimmed = line.trim();
    if (trimmed === '' || trimmed.startsWith('#')) {
      continue;
    }
    if (trimmed.startsWith('# CM域名配置')) {
      continue;
    }
    if (trimmed.includes('=')) {
      const [key, ...valueParts] = trimmed.split('=');
      let value = valueParts.join('=').trim();
      
      // 替换 {CM_DOMAIN_XXX} 格式的变量
      value = value.replace(/\{CM_DOMAIN_([^}]+)\}/g, (match, varName) => {
        return cmDomainVars[`CM_DOMAIN_${varName}`] || match;
      });
      
      config[key.trim()] = value;
    }
  }
  
  return config;
}

/**
 * 加载配置文件
 */
function loadConfig(env = 'development') {
  // 优先使用 .env 文件
  const envPath = path.join(process.cwd(), `.env.${env}`);
  if (fs.existsSync(envPath)) {
    return parseEnvFile(envPath);
  }
  
  // 兼容旧的 JSON 配置文件
  const configDir = path.join(process.cwd(), 'config');
  const jsonPath = path.join(configDir, `${env}.json`);
  if (fs.existsSync(jsonPath)) {
    return JSON.parse(fs.readFileSync(jsonPath, 'utf-8'));
  }
  
  throw new Error(`找不到配置文件: ${env}`);
}

/**
 * 编译 Nunjucks 模板
 */
async function compileTemplates(env) {
  const config = loadConfig(env);

  // 初始化 Nunjucks 环境
  const njkEnv = nunjucks.configure('src', {
    autoescape: true,
    trimBlocks: true,
    lstripBlocks: true,
    noCache: true
  });

  // 确保输出目录存在
  const distDir = path.join(process.cwd(), 'dist');
  if (!fs.existsSync(distDir)) {
    fs.mkdirSync(distDir, { recursive: true });
  }

  // 递归编译所有 .njk 文件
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
        const outputDir = path.join(distDir, path.dirname(relativePath));
        if (!fs.existsSync(outputDir)) {
          fs.mkdirSync(outputDir, { recursive: true });
        }

        const outputFile = path.join(outputDir, entry.name.replace('.njk', '.html'));
        const templatePath = path.relative(path.join(process.cwd(), 'src'), fullPath);

        try {
          const rendered = njkEnv.render(templatePath, config);
          fs.writeFileSync(outputFile, rendered);
          spinner.text = `编译: ${templatePath}`;
        } catch (error) {
          console.error(`编译错误 ${templatePath}:`, error.message);
        }
      }
    }
  };

  compileFiles(srcDir, srcDir);
}

/**
 * 复制静态资源
 */
function copyAssets() {
  const publicPath = path.join(process.cwd(), 'public');
  const distPath = path.join(process.cwd(), 'dist');

  // 递归复制目录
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

  if (fs.existsSync(publicPath)) {
    copyDir(publicPath, distPath);
  }
}

/**
 * 主构建函数
 */
async function build() {
  try {
    const env = process.env.NODE_ENV || 'development';
    
    spinner.text = '正在编译模板...';
    await compileTemplates(env);
    
    spinner.text = '正在复制静态资源...';
    copyAssets();
    
    spinner.succeed('构建完成！');
  } catch (error) {
    spinner.fail('构建失败！');
    console.error(error);
    process.exit(1);
  }
}

// 执行构建
build();