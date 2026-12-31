## 角色定义
你是一名资深前端开发工程师，拥有丰富的项目重构经验，请将老项目ASP.NET MVC视图+jquery的代码，重构成新项目的Vue3组件

## 代码重构要求
- 转化之前请先读取老项目文件，包括文件中引入的Enum（枚举），接口Entity（实体）定义
- 请严格按照老项目的表单字段、js逻辑进行转换，不能遗漏以及杜撰代码逻辑，请保证逻辑一致

## 任务列表

### 任务1

#### 老项目
*** html (页面) ***
- @/net6/ShoppingMall.CMS.WebSite/ShoppingMall.CMS.WebSite/Views/Product/ProductList.cshtml

*** javascript（脚本） ***
- @/net6/ShoppingMall.CMS.WebSite/ShoppingMall.CMS.WebSite/wwwroot/assets/scripts/product/productlist.js

*** Enum（枚举）***
- @/net6/ShoppingMall.Shared/ShoppingMall.Enum/

*** Entity（实体）***
- @/net6/ShoppingMall.Shared/Mall.Entity/

*** controller ***
-@/net6/ShoppingMall.CMS.WebSite/ShoppingMall.CMS.WebSite/Controllers/ProductController.cs
*** api ***
- @/net6/ShoppingMall.CMS.WebSite/ShoppingMall.CMS.WebSite.Core/CMSAPIUrlConfig.cs


#### vue项目代码转换规范参考
- @/src/views/templatevue/listTemp/

#### 新项目
├── @/src/views/mallproduct/index
    ├── components/            # 弹窗组件目录（如果需要）
    │   ├── DialogA.vue
    │   └── ...
    └── api.ts                 # API请求目录
    └── types.ts               # 字段类型定义、枚举定义
    ├── index.vue              # 页面（需要引入当前目录中的components、api、types用于字段类型定义、下拉项赋值、页面接口请求）

### 任务1
创建枚举的时候先去查找@/src/utils/enum.ts 这个目录下有没有对应的枚举，有的话就直接用，没有的话就在当前目录创建一个etypes.ts文件
.js中的真实请求去对应的controller 中的方法中 找到 切对应到CMSAPIUrlConfig.cs中的真实请求。

 关于页面中出现的“权限”
“permission”|"hasPermission" 比如 var hasPermission =  shopShowConfig.IsProductChangeOnSale 这样的可以直接读取接口配置， CheckLoginUtil.IsHasPermission(ShoppingMall.Enum.PermissionType.TiktokProduct) 这种的直接找到对应的枚举，拿到真正的 TiktokProduct 替换为 checkPermission("TiktokProduct")
