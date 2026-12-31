---
name: project-structure-analyzer
description: Use when users need to understand project organization, technical choices, project architecture, build system workflow, file merging strategy, or have configuration-related questions about the WeChat mini-program build merge system
---

# Project Structure Analyzer

## Overview

Analyze WeChat mini-program project structure, including build merge system, directory organization, and configuration management.

## When to Use

```
Need to understand project?
├─ New to project? → Analyze Structure
├─ Build system questions? → Explain Architecture  
├─ File merging logic? → Explain Merge Strategy
└─ Configuration issues? → Review Config Setup
```

**Use this skill when:**
- Users need to understand overall project architecture and organization
- Questions about build merge system workflow
- Need to know purpose of key files and directories
- Configuration-related issues need troubleshooting
- New team members need project structure overview
- Questions about technical choices and dependencies

**NOT for:**
- Specific feature implementation code analysis
- Debugging specific functionality issues
- Performance optimization recommendations
- Code refactoring planning

## Core Analysis Areas

### 1. Build & Merge System Analysis

**Configuration Management:**
- Read `.env.local` for environment variables
- Identify project name and paths configuration
- Understand build configuration in `package.json`

**File Merging Strategy:**
```
Priority Order:
1. custom/{projectName}/ (highest priority)
2. custom/定制通用文件夹/
3. Mall/ (lowest priority)
```

**Build Tools:**
- Gulp-based build system (`gulpfile.js`)
- File watchers with chokidar
- Path resolution utilities

### 2. Directory Structure Analysis

```
weapp/
├── .env.local                    # Environment configuration
├── gulpfile.js                   # Build pipeline
├── package.json                  # Dependencies & scripts
├── .joycode/                     # JoyCode tooling
│   ├── rules/                    # Coding rules
│   ├── skills/                   # AI skills
│   └── specs/                    # Specifications
├── custom/                       # Custom projects
│   ├── {projectName}/           # Specific project overrides
│   └── 定制通用文件夹/           # Shared custom components
├── Mall/                         # Base mall system
│   ├── components/              # Base components
│   ├── pages/                   # Base pages
│   ├── views/                   # Views
│   └── lib/                     # Utilities
├── bin/                          # Build utilities
├── config/                       # Configuration files
└── dist/                         # Build output (generated)
```

### 3. Key Components Identification

**Essential Files:**
| File | Purpose | Key Features |
|------|---------|--------------|
| `.env.local` | Environment config | MALL name, paths |
| `gulpfile.js` | Build pipeline | File merging, watching |
| `package.json` | Dependencies | Build scripts, tools |
| `app.json` | Mini-program config | Pages, subpackages |
| `project.config.json` | Project config | Project ID, settings |

**Important Directories:**
| Directory | Content | Merge Priority |
|-----------|---------|----------------|
| `custom/{project}/` | Project-specific | 1 (highest) |
| `custom/定制通用/` | Shared custom | 2 |
| `Mall/` | Base system | 3 (lowest) |

### 4. Technical Stack Analysis

**Build Tools:**
- Gulp (task runner)
- Node.js (runtime)
- chokidar (file watching)
- dotenv (env config)

**Mini-program Stack:**
- WeChat Mini-program (native)
- Custom component system
- Modular architecture

**Utilities:**
- Path resolution (`bin/utils.js`)
- SVG processing (`bin/svg.js`)
- TypeScript support

### 5. Workflow Analysis

**Development Workflow:**
```
1. Read .env.local → Get project config
2. Modify source files → custom/ or Mall/
3. Run build → gulp watches & merges
4. Output → dist/ directory
5. Test in mini-program tools
```

**Build Process:**
1. Scan source directories by priority
2. Merge files to dist/ directory
3. Resolve import paths
4. Watch for changes
5. Trigger rebuild on modification

**Configuration Management:**
- Environment variables in `.env.local`
- Build scripts in `gulpfile.js`
- Project settings in `project.config.json`
- Routing configuration in `config/route.js`

## Analysis Commands

### Quick Structure Overview
```bash
# List top-level structure
ls -la

# Show build configuration
cat package.json | grep -A 10 "scripts"

# Check environment config
cat .env.local

# View gulp tasks
cat gulpfile.js
```

### Directory Deep Dive
```bash
# Analyze custom projects
ls -la custom/

# Check Mall structure
ls -la Mall/

# Find configuration files
find . -name "*.json" -o -name "*.config.*" | head -20
```

### Dependencies & Tools
```bash
# View dependencies
cat package.json | grep -A 50 "dependencies"

# Check build tools
npm list --depth=0
```

## Common Questions & Answers

### Q: How does the file merging work?
**A:** Files are merged based on priority. `custom/{project}/` files override `custom/定制通用/` which override `Mall/`. The build system scans these directories and copies files to `dist/` with the highest priority taking precedence.

### Q: Where should I add new code?
**A:** Depends on the scope:
- Project-specific: `custom/{projectName}/`
- Shared across multiple projects: `custom/定制通用文件夹/`
- Base functionality: `Mall/`

### Q: How do I configure a new project?
**A:** 
1. Create directory in `custom/{newProject}/`
2. Update `.env.local` with MALL variable
3. Copy necessary files from template or `Mall/`
4. Update `app.json` and `project.config.json`

### Q: What triggers the build process?
**A:** The build process is triggered by:
- Running gulp commands (`npm run dev`, `npm run build`)
- File watcher detects changes (when running dev mode)
- Manual rebuild commands

## Integration with Other Skills

This skill works well with:
- **weapp-developer-tools**: For creating components/pages after understanding structure
- **file-finder**: For locating specific files within the structure
- **git-test-deploy**: For deploying changes made to the project

## ⚠️ 常见错误 (Red Flags)

**如果你发现自己正在做以下事情,立即停止:**

### 🚫 错误1: 不理解文件合并优先级
```javascript
// ❌ 错误 - 在 Mall/ 中修改文件，期望特定项目使用
Mall/components/mc-dialog/mc-dialog.js

// ✅ 正确 - 在项目目录中覆盖
custom/myProject/components/mc-dialog/mc-dialog.js
```

**合并优先级:**
```
1. custom/{projectName}/ (最高优先级)
2. custom/定制通用文件夹/
3. Mall/ (最低优先级)
```

### 🚫 错误2: 忽略 .env.local 配置
```bash
# ❌ 错误 - 不知道当前项目配置
直接开始修改文件

# ✅ 正确 - 先读取环境配置
cat .env.local
# 确认 MALL=myProject
```

**为什么重要:** .env.local 决定了构建时使用哪个项目目录。

### 🚫 错误3: 在错误的位置添加代码
```bash
# ❌ 错误 - 全局代码放在项目目录
custom/myProject/utils/common.js  # 工具函数应该在哪里？

# ✅ 正确 - 根据作用域决定位置
custom/myProject/views/...        # 项目特定页面
custom/定制通用文件夹/extra/...    # 多项目共享
Mall/utils/...                    # 基础系统
```

**决策流程:**
```
是否所有项目都需要?
├─ 是 → Mall/
└─ 否
    └─ 是否多个项目需要?
        ├─ 是 → custom/定制通用文件夹/
        └─ 否 → custom/{projectName}/
```

### 🚫 错误4: 不验证构建输出
```bash
# ❌ 错误 - 修改源文件后不检查
修改 custom/myProject/... 后直接提交

# ✅ 正确 - 验证构建结果
修改源文件
运行构建 (npm run dev)
检查 dist/ 目录
确认文件正确合并
```

### 🚫 错误5: 直接修改 dist/ 目录
```bash
# ❌ 错误 - 修改构建输出
dist/components/mc-dialog/mc-dialog.js

# ✅ 正确 - 修改源文件
Mall/components/mc-dialog/mc-dialog.js
或 custom/myProject/components/mc-dialog/mc-dialog.js
```

**为什么:** dist/ 是构建输出，会被下次构建覆盖。

## Best Practices

1. **Always read `.env.local` first** - Understand current project context
2. **Check merge priority** - Know where your code will end up
3. **Verify build output** - Check `dist/` directory after changes
4. **Monitor build logs** - Watch for file merging warnings
5. **Follow directory conventions** - Keep structure consistent
6. **Never modify dist/ directly** - Always modify source files

## Error Resolution

### File Not Found Issues
- Check file exists in source directory (custom/, Mall/)
- Verify merge priority didn't override your file
- Check import paths are correctly resolved

### Build Failures
- Review `.env.local` configuration
- Check gulpfile.js for task errors
- Verify all dependencies are installed
- Check file permissions

### Path Resolution Problems
- Ensure relative paths are correct
- Check dist directory structure
- Verify import/export statements
- Review path resolution in build scripts