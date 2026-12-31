# MCP 小程序管理工具使用指南

## 新增自定义组件

1. 直接通过 mp-mcp `customComponent` 新增首页组件
   - 示例：银川新华联购物中心-小程序-首页-Banner
   - 无需读取本地文件
2. 参数设置：
   - `html`、`js`、`css`、`template` 入参为空字符串
3. 环境参数：`production`
4. 商场名称：根据实际项目配置

## 新增小程序模版

通过 mp-mcp 创建小程序模版：

### 参数说明

- `env`: 环境参数
  - `production`: 正式环境
  - `dev`: 测试环境
  - 默认：`dev`
- `templateId`: 模版 ID
  - 示例：`DZ.2.74.2.YCXHL.1`
- `versionType`: 版本类型
  - `1`: 定制版
  - `2`: 标准版
  - 默认：`1`
- `isTrial`: 是否体验版
  - `false`: 非体验版
  - `true`: 体验版
  - 默认：`false`
- `configId`: ext 模版 ID
  - 默认：`46`

## 上传小程序、创建模版

### 步骤 1：上传微信小程序版本

通过 mp-mcp `uploadMiniProgramVersion` 上传：

#### 参数说明

- `project`: 项目路径
  - 示例：`/Users/liuyong84/Desktop/weapp/dist`
- `version`: 版本号
  - 示例：`DZ.2.74.2.XSJC.37`
- `desc`: 版本描述
  - 示例：
    ```
    DZ.2.74.2.XSJC.37
    新世界城个人中心调整
    基于2.74.2.ymgl04
    ```
- `port`: 微信开发者工具端口
  - macOS: `~/Library/Application Support/微信开发者工具/<MD5>/Default/.ide`
  - Windows: `~/AppData/Local/微信开发者工具/User Data/<MD5>/Default/.ide`

### 步骤 2：创建小程序模版

通过 mp-mcp `createTemplate` 创建模版：

#### 参数说明

- `env`: `production`
- `templateId`: 刚刚上传的版本号
- `configId`: `46`
