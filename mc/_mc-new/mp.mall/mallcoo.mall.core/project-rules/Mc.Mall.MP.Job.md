# Mc.Mall.MP.Job 项目规则

## 项目概述
商场管理平台后台作业项目，处理二维码生成、PDF转换等定时任务。

## 项目类型
- **框架**: .NET 6.0 Worker Service
- **架构**: 后台服务

## 核心职责
- 二维码生成
- PDF文件生成
- HTML转PDF
- 定时任务调度

## 技术栈
- PuppeteerSharp: 浏览器自动化
- iText7: PDF处理
- PdfSharpCore: PDF处理
- HtmlRendererCore: HTML渲染
- GhostScript.NetCore: PDF处理

## 项目依赖
```
Mallcoo.Mall.Job.Service
```

## 集成服务
- Mc.MultiMedia.OSS.Client: OSS客户端
- Mc.OPService.Client: 运营服务
- Mc.MultiMedia.Upload.Client: 上传服务

## 关键组件
- Program.cs: 程序入口
- QrCodeGenerator.cs: 二维码生成器
- ConfigHelper.cs: 配置辅助类
- Util.cs: 工具类
- Models/: 模型目录
- PQRTCode/: PQR二维码相关
- Region/: 区域相关
- QRCodeTemp/: 二维码模板目录
- chrome-linux64.zip: Chrome浏览器压缩包

## 二维码模板
- 50X700.html: 50x700尺寸模板
- 50X900.html: 50x900尺寸模板
- 68X1400.html: 68x1400尺寸模板
- 及其他变体模板

## 配置文件
- appsettings.json: 基础配置
- appsettings.Development.json: 开发环境配置
- appsettings.test.json: 测试环境配置
- appsettings.product.json: 生产环境配置
- NLog.config: 日志配置

## 开发规范
1. 遵循Worker Service模式
2. 定时任务使用BackgroundService
3. 二维码模板统一放在QRCodeTemp目录
4. 生成的文件上传到OSS
5. 使用PuppeteerSharp进行HTML渲染
6. PDF处理优先使用iText7或PdfSharpCore
7. 任务执行要有完善的日志记录
8. 任务失败要有重试机制
9. 资源文件使用CopyToOutputDirectory配置