# Custom 定制目录

## OVERVIEW

180+商场定制实现目录。每个商场一个子目录，包含独立的配置、页面覆盖、组件扩展。构建时合并到 dist/覆盖标准版。

## STRUCTURE

```
custom/
├── {商场名}/               # 如: 三里屯太古里, 银泰, 大悦城
│   ├── config/
│   │   ├── route.js       # 路由覆盖规则
│   │   ├── ext.json       # 商场配置 (mallId/appId)
│   │   └── package_config.json
│   ├── extra/             # 共享资源
│   │   ├── _variables.scss  # 主题变量
│   │   ├── extra.scss      # 扩展样式
│   │   ├── components/     # 定制组件
│   │   ├── apis/          # API层
│   │   ├── behaviors/     # Behavior混入
│   │   └── templates/     # WXML模板
│   ├── views/             # 页面覆盖/新增
│   │   └── {module}/
│   │       ├── xxx_c/     # 定制版本 (_c后缀)
│   │       └── components/
│   ├── pages/             # 根页面覆盖
│   ├── newPackage/        # 自建分包
│   └── utils/             # 定制工具
├── 定制通用文件夹/         # 模板目录
├── aibee_sdk/            # VR导航SDK共享
├── 社群/                  # 非商场功能模块
└── 埋点/                  # 埋点配置共享
```

## WHERE TO LOOK

| 任务          | 位置                    |
| ------------- | ----------------------- |
| 新建商场      | 复制`定制通用文件夹/`   |
| 路由覆盖      | `config/route.js`       |
| 商场 ID 配置  | `config/ext.json`       |
| 主题颜色      | `extra/_variables.scss` |
| 扩展组件      | `extra/components/`     |
| API 定义      | `extra/apis/`           |
| Behavior 混入 | `extra/behaviors/`      |

## ROUTE OVERRIDE

```javascript
// custom/{商场}/config/route.js
module.exports = [
  // 替换首页
  {
    rule: "mallcoo.cn\\/a\\/home\\/\\d*$",
    path: "/custom/home/index/index",
    isHome: true,
  },
  // 新增页面
  {
    rule: "mallcoo.cn\\/a\\/newpage\\/\\d*$",
    path: "/newpage/index",
    isNew: true,
    subpackage: "newPackage",
  },
  // 定制页面
  {
    rule: "mallcoo.cn\\/a\\/user\\/\\d*\\/center",
    path: "/center_c/center",
    subpackage: "views/user",
    auth: true,
  },
]
```

## NAMING CONVENTIONS

| 模式          | 说明              |
| ------------- | ----------------- |
| `*_c`         | 定制版本文件/目录 |
| `xxx_c/`      | 定制版本页面      |
| `newPackage/` | 自建分包          |

## EXTRA DIRECTORY

### components/

定制组件，优先级高于 Mall/components/

### apis/

API 封装:

```
apis/
├── instance.js    # 请求封装
├── common.js      # 通用API
├── user.js        # 用户API
└── sns/           # 社交API
```

### behaviors/

Behavior 混入:

- `paginationBehaviors.js` - 分页
- `pageBehaviors.js` - 页面生命周期

### templates/

WXML 模板片段:

- `userCenterUserInfo.wxml` - 用户卡片
- `customHomeWeather.wxml` - 天气组件

## THEME VARIABLES

```scss
// extra/_variables.scss
$primary-color: #1890ff;
$text-color: #333;
$bg-color: #f5f5f5;
```

## BUILD INTEGRATION

1. `.env.local`设置商场名
2. `npm run gulp`触发合并
3. Mall/复制到 dist/
4. custom/{商场}/覆盖 dist/
5. 路由合并生成 app.json

## EXAMPLES

| 商场         | 特点              |
| ------------ | ----------------- |
| 三里屯太古里 | 完整定制，VR 导航 |
| 银泰         | extra.scss 主题   |
| 大悦城       | 会员系统定制      |
| 吾悦集团     | 多项目共享        |

## NOTES

- 目录名使用中文商场名
- mallId 和 appId 在 ext.json 配置
- 定制代码不会提交到 Mall 子模块
