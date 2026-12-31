
## 项目初始化步骤

1. **复制静态资源**
   将 `source/Mc.MemberPro.MP/Mc.MemberPro.MP.WebSite/wwwroot` 目录下的所有文件拷贝至 `public` 目录。

2. **初始化 JS 工具库**
   在 `public/assets` 目录下新建 JS 文件，并将 `.joycode/reference` 中的 JS 文件放入该目录。

3. **配置构建工具**
   在项目根目录创建 `vite.config.ts` 文件, 将reference/vite.config.ts文件中的内容拷贝到其中

4. **安装插件**
   在 `src` 目录下新建 `plugins` 文件夹，并将 `.joycode/reference` 中的两个插件文件放入该文件夹。

5. **启动项目**
   在 JoyCode 中执行 `/njk 项目初始化` 命令，完成项目初始化。