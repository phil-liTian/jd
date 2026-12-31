# Workflow: Create Project

从标准模板初始化新商场项目。

## ⚠️ 禁止创建

`app.json`、`project.config.json` — 由构建系统管理，手动创建会导致冲突。

## 文件合并优先级

```
custom/{商场}/          ← 最高（覆盖同名文件）
custom/定制通用文件夹/  ← 中等（不覆盖已有）
Mall/                   ← 最低（标准版基础）
```

## 定制通用文件夹已有的文件（无需复制）

```bash
ls custom/定制通用文件夹/extra/apis/
ls custom/定制通用文件夹/extra/components/
ls custom/定制通用文件夹/extra/extraUtils/
ls custom/定制通用文件夹/extraComponents/
```

常见已有文件：`extra/components/mc-image/`、`extra/extraUtils/getDataByTemplate2.js`、`extra/apis/common.js`

## 步骤

1. 读取 `.env.local` 确认 `MALL` 值，或更新为新商场名
2. 创建目录 `custom/{newProject}/{config,extra,views/home/index_c}`
3. 从 `custom/定制模版/config/*` 复制配置文件
4. **检查定制通用文件夹**，只复制项目特有文件到 `extra/`
5. 创建 `extra/_variables.scss`（主题色变量，必须有）
6. 更新 `.env.local`：`{ "MALL": "新商场名" }`

## 检查清单

- [ ] 未创建 `app.json` 或 `project.config.json`
- [ ] `_variables.scss` 已创建
- [ ] 只有定制通用文件夹没有的文件才放到 `extra/`
- [ ] `.env.local` 已更新
