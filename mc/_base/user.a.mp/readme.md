# Razor 到 Nunjucks 转换提示词说明

## 概述

本目录包含将 .NET Razor (.cshtml) 模板转换为 Nunjucks (.njk) 模板的完整规则和指南。

## config替换

## public创建，另外把prompts下3个js文件复制进去

## 清理多余注释、空行
python3 clean_cshtml.py 文件/目录 --apply
\n\n  替换 \n (多次执行)
\s+\n  替换 \n (多次执行)

## 公共参数
js中的用 Tools.GetParam("MallId")
模版中的 用 MallId注入,  MallId:Tools.GetParam("MallId")

## layout
主要提webconfig
@(WebConfig.SiteDomain)   正则替换：@\(WebConfig\.([^\)]*)\) -》 {{ $1 }}
<!-- 引入njk渲染脚本 -->
<script src="/assets/scripts/nunjucks.min.js"></script>
<!-- 引入分页脚本 -->
<script src="/assets/scripts/mc_Pager.js"></script>
<!-- 引入权限控制脚本 -->
<script src="/assets/scripts/permission.js"></script>

// 引入njk渲染脚本
initPermissionSystem(function () {
    Menu.init();
});

## 列表
采用njk模版 include进来，参考page2.md
主要提示词：base.md、syntax-examples.md

## 表单
文件过大时，拆小文件。采用include引入
动态njk使用 {% raw %}  {% endraw %} 包裹，否则就被vite中gulp直接静态编译了。
主要提示词：base.md、syntax-examples.md