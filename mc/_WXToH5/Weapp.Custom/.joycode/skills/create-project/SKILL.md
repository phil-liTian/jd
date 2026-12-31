---
name: create-project
description: 从标准模板初始化新商场项目，创建 custom/{商场名} 目录结构、配置文件、主题变量。
---

# Create Project

## ⚠️ 禁止创建

`app.json`、`project.config.json` — 由构建系统管理，手动创建会导致冲突。

## 两个易混目录（必分清）

| 目录 | 用途 | 操作 |
|---|---|---|
| `custom/定制模版/` | **初始化骨架模板源**：含空 `route.js`/`bin.js` + `_variables.scss` 模板（**无 ext.json**） | 初始化时复制一次，之后自管 |
| `custom/定制通用文件夹/` | **运行时共享层**：含 `mc-image`/`commonBehavior`/`getDataByTemplate2` 等共享组件 | 构建时自动合并，**不要复制** |

## 文件合并优先级

```
custom/{商场}/          ← 最高（覆盖同名文件）
custom/定制通用文件夹/  ← 中等（不覆盖已有）
Mall/                   ← 最低（标准版基础）
```

构建时三层自动合并，`custom/定制通用文件夹/` 已有的文件**无需复制到项目目录**。

## 步骤

1. **确认商场名与 mallId**，更新 `.env.local`：`{ "MALL": "新商场名" }`（mallId 向运营/后台获取，下一步用）

2. **创建目录结构**（参考 `custom/定制模版/` 骨架）

   ```
   custom/{商场名}/
   ├── config/
   │   ├── ext.json        ← 见步骤 3，用 npm run ext 拉取（不要手写）
   │   ├── route.js        ← 从 custom/定制模版/config/route.js 复制（空数组模板）
   │   └── bin.js          ← 从 custom/定制模版/config/bin.js 复制
   ├── extra/
   │   └── _variables.scss ← 从 custom/定制模版/extra/_variables.scss 复制后改主题色（必须有）
   └── views/
       └── home/
           └── index_c/    ← 首页定制（如需）
   ```

3. **生成 ext.json** — 不要手写/手复制（定制模版里也没有），用项目命令从服务端拉取：

   ```bash
   npm run ext {mallId}     # 如 npm run ext 10232，写入 custom/{商场}/config/ext.json
   ```

   拉取后确认 `ext` 对象核心字段：

   | ext 字段 | 说明 | 来源 |
   |---|---|---|
   | `mallId` | 商场 ID | 运营提供 |
   | `appId` | 小程序 appid | 微信公众平台 |
   | `domain` | 接口域名 | 通常 `https://m.mallcoo.cn/` |
   | `appName` | 小程序名 | 运营提供 |
   | `homePageUrl` / `homePageRoute` | 首页地址 / 路由 | 默认或定制 |
   | `domain_res` / `domain_dynamicImagePath` | 资源 / 图片域名 | 默认 |

   > 拉取失败（mallId 未注册）需先在 mallcoo 后台创建商场。

4. **检查定制通用文件夹后，按需复制 extra 文件**（只复制共享层没有的项目特有文件）

   ```bash
   node bin/wxa.js status   # 输出含 sharedComponents（共享层已有组件），据此判断无需复制项
   ```

   常见已有（无需复制）：`mc-image`、`commonBehavior`、`getDataByTemplate2`、`apis/common.js`。

5. **改 `extra/_variables.scss`** 主题色（从定制模版复制的是默认值）

## 检查清单

- [ ] 未创建 `app.json` 或 `project.config.json`
- [ ] 样式文件用 `.scss`，不是 `.wxss`
- [ ] `_variables.scss` 已创建并改主题色
- [ ] `ext.json` 用 `npm run ext {mallId}` 拉取，非手写
- [ ] extra 文件按需复制，无与定制通用文件夹重复项
- [ ] `.env.local` 已更新为新商场名
