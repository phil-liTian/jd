---
name: replace-new-menu
description: 为 Mallcoo 管理后台更换新版 PMSN 菜单，将 layout.js 升级为 layout1.js，并将配套 mphamberger.css 统一迁移到按环境切换的 mpres 域名。用户提出“更换新版菜单”“使用新版 pmsn 菜单”“升级后台菜单”，或要求同步新版菜单脚本与汉堡菜单样式时使用；默认处理 Mallcoo.Promotion 的 source-net6，也可用于用户明确指定且采用相同 Razor 布局的项目。
---

# 更换新版菜单

将菜单脚本和配套样式一起迁移到 `mpres@(environmentVersion).mallcoo.net`，复用项目现有环境配置。按当前源码实施最小改动；已完成迁移时只验证，不重复修改。

## 1. 定位目标与现状

读取目标项目的 `AGENTS.md` 并检查 Git 工作区。默认在 `Mallcoo.Promotion` 仓库根执行以下命令；只维护 `source-net6`，不读取或修改旧 `source` 目录。

```bash
git status --short
rg -n 'layout1?\.js|mphamberger\.css|environmentVersion|EnvironmentDomainFlag' source-net6 -g '*.cshtml' -g '*.cs'
```

优先检查 `source-net6/Mc.Promotion.MP/Mc.Promotion.MP.WebSite/Views/Shared/` 下的：

- `_Layout.cshtml`：正常脚本引用及 Razor 注释中的 `loadScript(...)` 示例。
- `_ActivityCategoryLayout.cshtml`：分类页面使用的菜单脚本及样式。

继续检查搜索命中的其他布局，按用户指定的项目范围处理。区分有效代码、Razor 注释和普通文字，避免遗漏有效引用或误改无关文字。

## 2. 复用环境变量

在两个布局顶部的 Razor 代码块中复用：

```cshtml
@{
    var environmentVersion = WebConfig.EnvironmentDomainFlag;
}
```

变量已存在时不重复声明。保留现有 `version` 变量和资源版本参数。

检查 `Util/WebConfig.cs` 中的 `EnvironmentDomainFlag`；本项目已有如下映射：

| EnvironmentType | 环境后缀 | 资源域名 |
|---|---|---|
| `1` | `-p` | `mpres-p.mallcoo.net` |
| `2` | 空字符串 | `mpres.mallcoo.net` |
| 其他值（默认） | `-t` | `mpres-t.mallcoo.net` |

JS 和 CSS 必须使用同一个环境变量，不写死 `mpres-t`，不修改全局 `SiteDomain_Res`。在其他项目使用本技能时，先核实其环境配置；仅在缺少等价能力时按该项目约定补齐，不能直接套用未经核实的配置值。

## 3. 成对迁移资源

将以下旧菜单引用：

```cshtml
<script src="@(WebConfig.SiteDomain_Res)mp/js/layout.js?v=@version"></script>
```

替换为：

```cshtml
<script src="https://mpres@(environmentVersion).mallcoo.net/mp/js/layout1.js?v=@version"></script>
```

将 `mphamberger.css` 的 `SiteDomain_Res` 引用或写死域名引用替换为：

```cshtml
<link href="https://mpres@(environmentVersion).mallcoo.net/mp/css/mphamberger.css?v=@version" rel="stylesheet" />
```

同步现有动态加载示例，包括 Razor 注释中的示例：

```cshtml
loadScript('https://mpres@(environmentVersion).mallcoo.net/mp/js/layout1.js?v=@version', function () {});
```

保留注释状态；不得为了迁移资源启用注释中的脚本、重复加载菜单或改写 Qiankun 生命周期。保留菜单配置对象、DOM 容器、脚本加载顺序、RenderSection 和其他资源引用。已使用上述目标地址的引用保持原样；发现不同的新版资源文件时先判断其用途，不将未知版本降级为 `layout1.js`。

## 4. 验证结果

```bash
rg -n 'layout1?\.js|mphamberger\.css|environmentVersion' source-net6 -g '*.cshtml'
git diff --check
git diff -- source-net6
```

确认受影响布局中的有效菜单引用均指向 `layout1.js`，CSS 与 JS 使用同一环境变量，顶部变量在使用前已定义，动态加载示例一致且注释状态不变。正常引用与动态加载示例不得造成同一页面重复执行菜单脚本。

有页面运行环境时检查普通页面与分类页面：资源请求成功、菜单及汉堡按钮正常、控制台无新增错误。按实际环境拼出具体域名，可用 `curl --head --location --max-time 20` 检查 JS 和 CSS 地址；单个环境的 HTTP 200 仅说明资源可访问，不代表页面功能或其他环境已验证。

纯资源地址替换完成静态检查即可；若新增环境配置或 Razor 声明，则运行目标 WebSite 的适当编译检查。在最终回复中说明修改文件、环境切换方式以及实际完成的验证，未运行的页面检查需明确说明。

## 提交依据

以下提交用于追溯原始改动，按当前源码适配，不直接 cherry-pick：

- `923577bf4255425151ce74c55d7d34bf058b159d`（`feat(layout): 菜单迭代 使用新版pmsn菜单`）：两个布局的菜单脚本及 `_Layout.cshtml` 注释中的动态加载示例迁移至新版 `layout1.js`。
- `ca08b5357fba079c428b08631ad7a04ea63cee2f`（`fix(布局): 更新mp汉堡菜单的CSS链接以使用环境版本`）：两个布局中的 `mphamberger.css` 使用与新版菜单脚本一致的环境域名。
