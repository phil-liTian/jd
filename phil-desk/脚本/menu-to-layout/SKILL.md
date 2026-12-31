---
name: layout-v2-migration
description: New layout.njk template integration guide. Use this skill when migrating pages to the new layout architecture using mp-layout component.
---

# 新版 Layout 模板集成指南

## 概述

新版 layout.njk 使用 `<mp-layout>` 组件替代了传统的页面结构，提供更简洁的布局方式。


1. 修改 .env.development 文件，添加
  - VITE_SiteDomain_mpRes=https://mpres-midend-t.mallcoo.net/
2. 修改 .env.production 文件，添加
  - VITE_SiteDomain_mpRes=https://mpres-midend-t.mallcoo.net/
3. layout.njk中
  增加
  - <script src='{{SiteDomain_MpRes}}mp/layout/index1.js'></script>
  移除
  - <script src="/a/mp/assets/js/permissions.js" type="text/javascript"></script>
4. 修改 nunjucks-dev-plugin.ts，nunjucks-build-plugin.ts
    在render中增加变量
    const html = nunjucks.render(templateName, {
        <!-- .... -->
        SiteDomain_MpRes: env.VITE_SiteDomain_mpRes || ''
        <!-- .... -->
    })
5. 将 layout.njk中原
```js
<div id="body_Content">
    <div class="page-container pagelayout" id="pageCon">
        <div id="sideBar" class="msidebar-out">
        </div>
        <div class="mcontainer" id="container">
            <div id="rightTop" class="righttop">
                <div class="fixedheader">
                    <div class="leftmenu" id="leftMenu">
                    </div>
                    <div class="rightmenu" id="rightMenu">
                    </div>
                </div>
            </div>
            <div class="mcontent">
                <div class="mcontent-in">
                    {% block content %}{% endblock %}
                </div>
            </div>
            <div class="footer">
                <div class="footer-tools" title="返回顶部">
                    <span class="go-top">
                        <i class="fa fa-arrow-up"></i> 返回顶部
                    </span>
                </div>
            </div>
        </div>
    </div>
</div>
```
替换成
```
<mp-layout app-id='5' site-id='需调整'>
  {% block content %}{% endblock %}
</mp-layout>
```