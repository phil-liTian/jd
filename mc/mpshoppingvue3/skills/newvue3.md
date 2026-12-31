# .NET 项目翻译为 Vue 3 完整指南

## 翻译流程

### 步骤1：创建目录结构
在 `src/views` 目录下创建对应的目录结构，例如对于 `net6/ShoppingMall.CMS.WebSite/ShoppingMall.CMS.WebSite/BatchCustomOrder/AgentOrder.cshtml`：
- 创建 `src/views/BatchCustomOrder/AgentOrder` 目录
- 目录中包含：
  - `components/` 目录（用于存放组件以及页面中的弹框）
  - `api.ts`（API接口定义）
  - `etypes.ts`（TypeScript类型和枚举定义）
  - `index.vue`（主要组件文件<template></template><script lang="ts" setup></script><style scoped lang="scss"></style> 尽量不用单独自己写样式,template 中的 <el-card ></el-card> 使用统一样式 class="cardStyle"）
  - `page.ts`（页面配置信息）
  - `a.js`（原始JS文件内容）
  - `a.cshtml`（原始CSHTML文件内容）
- 将 `.cshtml` 内容复制到 `a.cshtml` 中

### 步骤2：复制对应的JS文件
在 `@/net6/ShoppingMall.CMS.WebSite/ShoppingMall.CMS.WebSite/wwwroot/assets/scripts` 目录下找到对应的JS文件（一般为.cshtml名称对应的全小写，例如 `batchcustom/agentorder.js`），并将内容复制到对应的 `a.js` 中。

### 步骤3：选择模板进行翻译
根据页面类型选择对应的模板进行翻译：
- 列表页：使用 `templateVue/listTemp/index.vue` 模板
- 表单页：使用 `templateVue/formTemp/index.vue` 模板

### 步骤4：处理API请求
翻译过程中遇到 `$.post` 或 `$.get` 等请求时：
1. 找到对应的后端方法（在 `@/net6/ShoppingMall.CMS.WebSite/ShoppingMall.CMS.WebSite/Controllers` 目录中）
2. 在 `@/net6/ShoppingMall.CMS.WebSite/ShoppingMall.CMS.WebSite.Core/CMSAPIUrlConfig.cs` 中找到对应的API URL配置
3. 将API URL添加到当前目录的 `api.ts` 文件中
4. 使用Axios进行请求，参考 `@/src/api/template.ts` 中的请求方式
5. 对应的controller 中的 $.get $.post 接口调用 没有拿到真正的接口，需要根据对应的controller 中的 接口调用拿到真正的接口请求 拿到后要去@/src/api/目录下 下去对比 已经存在则直接调用 不存在的则直接放到当前目录下的api.ts下 
6. 多个页面共同使用的接口也可以直接放到@/src/api/general.ts 中

### 步骤5：TypeScript类型和枚举定义
- 将TypeScript类型和枚举定义放到当前目录的 `etypes.ts` 文件中
- **枚举查找与复用**：
  1. 首先检查 `@/src/utils/enum.ts` 文件中是否已存在对应的枚举
  2. 如果存在，直接导入使用
  3. 如果不存在，在当前页面目录的 `types.ts` 文件中定义（与templatevue保持一致）

### 步骤6：特殊组件处理
- 图片上传组件/选择图片组件：使用 `mcCropper` 裁剪组件 示例参考@/src/views/templatevue/formTemp/index.vue
- 系统资源选择逻辑：使用 `System` 组件 示例参考@/src/views/templatevue/formTemp/addDia.vue
- 富文本组件使用 `mcEditor` 这个组件 示例参考 示例参考@src/views/templatevue/formTemp/index.vue
- 选择商户使用 `@/scr/components/ShopSelect`这个组件 示例参考@/src/views/templatevue/formTemp/index.vue
- 选择商场使用 `@/src/components/mallSelect`这个组件 示例参考@/src/views/templatevue/formTemp/index.vue
- 选择券使用 `@/src/components/CouponIfrmae`这个组件 示例参考@/src/views/templatevue/formTemp/addDia.vue
- 选择游戏使用 `@/src/components/GameIframe`这个组件 示例参考@/src/views/templatevue/formTemp/addDia.vue

### 步骤7：权限处理
- **配置权限读取**：直接从接口配置读取权限，如 `shopShowConfig.IsProductChangeOnSale`
- **枚举权限检查**：对于 `CheckLoginUtil.IsHasPermission(ShoppingMall.Enum.PermissionType.TiktokProduct)` 这种形式：
  - 找到对应的枚举值 `TiktokProduct`
  - 替换为 `checkPermission("TiktokProduct")`
  - 如果是页面权限，则直接添加到 `page.ts` 中的 `permission` 数组中

## 页面规范

### 列表搜索规则
- 列表页的搜索头部（包括筛选输入、"搜索"和"重置"按钮）和下方的操作按钮行必须严格遵循 `templatevue/listTemp/index.vue` 的结构和样式
- 如果原始 `.cshtml` 只包含搜索/筛选字段但没有"重置"按钮，必须在"搜索"按钮旁边添加"重置"按钮
- "搜索"和"重置"按钮必须位于同一行，与 `listTemp` 保持一致

### 导出功能
- 页面包含导出功能时，必须严格遵循 `templatevue/listTemp/index.vue` 中的 `handleExport` 方法
- 不允许自定义导出逻辑或替代下载方法

### 正整数输入
- 必须使用 `<el-input-number>` 而非 `<el-input>`
- 直接设置 `:min` 和 `:max` 属性
- 绑定到数字类型的ref
- 示例：
  ```vue
  <el-input-number v-model="form.count" :min="1" :max="100" />
  ```

### 动态下拉选择
- 任何通过API加载选项的 `el-select` 组件必须启用 `filterable`
- 支持用户在下拉列表中搜索

### API响应处理
- 所有后端API响应遵循标准结构：`{ Code: number; Data: object | any[]; Message: string }`
- 消费API时：
  - 始终检查 `response.Code === 1` 再访问 `response.Data`
  - 从不假设响应直接是数据负载，总是通过 `.Data` 解包
  - 如果 `Code !== 1`，使用 `response.Message` 处理错误

## 组件规范

### 按钮样式
- 主要操作（如新增、提交）: `type="primary"`
- 危险操作（如删除）: `type="danger"`
- 默认操作（如查看、编辑、导出）: `type="default"` 或省略
- 表格中的按钮必须是文本按钮: `plain + small`

### 图标映射
- "查询"/"Search" → `Search`
- "刷新"/"Refresh" → `Refresh`
- "重置"/"Reset" → `RefreshLeft`
- "编辑"/"Edit" → `Edit`
- "导出"/"Export" → `Download`
- "删除"/"Delete" → `Delete`
- "查看"/"View" → `View`
- "新增"/"Add"/"Plus" → `Plus`
- "复制"/"Copy" → `CopyDocument`
- "配置"/"Setting" → `Setting`
- "上传"/"Upload" → `Upload`
- "下载"/"Download" → `Download`

### Mall配置和ID
- 访问mall级配置：`store.getters.mallConfig`
- mall ID：`store.getters.mallId`
- group ID：`store.getters.groupId`

### input 宽度限制
- 表单中的input 默认宽度为400px 
- 表单中 label 要展示完整，不能换行
- 表单中的说明性的文字需要使用<el-col><el-text type="info"></el-text></el-col>
  type 可以根据当前说明设置danger/info 
- 底部按钮的label-width 与上面的保持一致
- 遇到  class="drowdown-menu 的翻译过程中翻译为el-dropdown"

### 页面处理逻辑以及对应真实接口
   翻译过程中拿到正确的接口步骤，现在举例获取ShopList 文件下的api的方法，以a.cshtml
   1. 比如a.cshtml 中用到了 MallConfig 这个则不用去找对应的接口直接从store中获取就可以，
   2. 还用到了 canConfigRebate 这个 根据分析则转为 checkPermission(“RebateConfig”),
   3. 接着用到了sharePayAccountList 这个要去对应的Controller中查找，找到ShopConfigController中搜索到sharePayAccountList 找到对应的             List<GetSharePayAccountForDDLModel> sharePayModelList = CMSAPIClient._client.Post<GetSharePayAccountForDDLRequest, Result<List<GetSharePayAccountForDDLModel>>>(CMSAPIUrlConfig.ShopConfig_GetSharePayAccountForDDL, sharePayAccountRequest).Data;
 然后根据CMSAPIUrlConfig.ShopConfig_GetSharePayAccountForDDL 去/net6/ShoppingMall.CMS.WebSite/ShoppingMall.CMS.WebSite.Core/CMSAPIUrlConfig.cs 这个目录文件中找到ShopConfig_GetSharePayAccountForDDL 对应的真实的请求地址ShopConfig/GetSharePayAccountForDDL，然后看CMSAPIClient._client.Post 如果是CMSAPIClient._client.Post 则最终拼接 api/shopping/ShopConfig/GetSharePayAccountForDDL，入参参考GetSharePayAccountForDDLRequest 这个和出参 参考这个GetSharePayAccountForDDLModel，拼接好以后去src/api/general.ts中查找有没有相同的 有的话直接调用 没有的话则放到当前目录下的api.ts中。
 4. 在翻译过程中遇到 获取楼层/获取商场下商户列表/获取集团下所有商场 等要放到公共的general.ts中
 5. 有的接口在.js文件中这种调用方式$.ajax({
            type: "POST",
            data: param,
            url: "/MallConfig/ResetBonusRate/xxxxx”,遇到这种调用方式则把url 拆分为两部分，拿这个为例，拆分为MallConfig和ResetBonusRate/xxxxx,然后去MallConfigController中找到ResetBonusRate/xxxxx,在MallConfigController中找到            var result = CMSAPIClient._client.Post<AdjustBonusRateRequest, Result>(CMSAPIUrlConfig.MallConfig_ResetBonusRate, reques);
然后再去去/net6/ShoppingMall.CMS.WebSite/ShoppingMall.CMS.WebSite.Core/CMSAPIUrlConfig.cs 这个目录文件中找到MallConfig_ResetBonusRate 对应的真实的请求地址MallConfig/ResetBonusRate，然后看CMSAPIClient._client.Post 如果是CMSAPIClient._client.Post 则最终拼接 /api/shopping/MallConfig/ResetBonusRate，入参参考AdjustBonusRateRequest 这个和出参 ，拼接好以后去src/api/general.ts中查找有没有相同的 有的话直接调用 没有的话则放到当前目录下的api.ts中，
6. 遇到弹框内容则单独放到当前目录下的components 下 作为组件调用
7. 继续往下发现table 要加载的id=“divList”。结合.js 文件发现数据源为调用的接口/ShopConfig/ShopListPage 则直接去ShopConfigController中去找到对应的接口
  这个请求中              var getShowShopListResult = CMSAPIClient._client.Post<ShopShowConfigSearch, Result<ShopShowConfigModel>>(CMSAPIUrlConfig.ShopConfig_GetShowListByMallID, search);

ShopListPage 入参数为ShopShowConfigSearch 这个类型 出参数为ShopShowConfigModel，根据 第3个步骤中的描述 要根据CMSAPIUrlConfig 中找到真实的ShopConfig_GetShowListByMallID 对应的接口为ShopConfig/GetShowShopList，则直接拿到接口请求为/api/shopping/ShopConfig/GetShowShopList  入参数ShopShowConfigSearch 出参数ShopShowConfigModel，看到ShoppingController 中ShopListPage 这个方法拿到数据以后处理逻辑为if (getShowShopListResult.Code == CodeEnum.Success
                    && getShowShopListResult.Data.ShopShowListModelList != null && getShowShopListResult.Data.ShopShowListModelList.Count > 0)
                {
                    getShowShopListResult.Data.Page = new Pager().GetJumperPageForAjax(search.PageIndex, search.PageSize, (int)getShowShopListResult.Data.Count, "shoplist.getShowShopList({0})", "shoplist.listPageChange(this)", new List<int>() { 20, 50, 80 });
                }
         return View(getShowShopListResult.Data);
 则对应到 vue3中接口请求后  判断为 if(result?.Code === 1){ const res = result.Data?.ShopShowListModelList} eltabel 加载的内容为 res。 看到他返回的是 return View 则在 @/net6/ShoppingMall.CMS.WebSite/ShoppingMall.CMS.WebSite/Views/ShopConfig 对应的目录下找到对应的 ShopListPage.cshtml 作为 divList 的内容 填充为el-tabel 的整体逻辑。整个数据来源则为接口/api/shopping/ShopConfig/GetShowShopList  入参数ShopShowConfigSearch 出参数ShopShowConfigModel     具体ShopListPage.cshtml 中的内容翻译继续按照以上步骤翻译即可。
 8. 有的目录下有多个cshtml 文件经过严格分析以后 如果不是其他页面引用的页面 则还是按照一个单独功能在这个目录下创建步骤1中的几个文件以@/net6/ShoppingMall.CMS.WebSite/ShoppingMall.CMS.WebSite/Views/CustomerCategory 这个文件为例子 目录下包含了 Add.cshtml,CustomerCategorys.cshtml,CustomerControl.cshtml,Index.cshtml,Upate.cshtml 这个几个文件，查看Index.cshtml 文件的<script></script>部分发现引入的是    <script src="~/assets/scripts/customercategory/customercategory.js?v=@ShoppingMall.CMS.WebSite.Core.WebConfig.JS_VERSION"></script>
则找到对应的assets/scripts/customercategory/customercategory.js， 在这个js中 调用了接口 "/CustomerCategory/CustomerCategorys" 在目录下@/net6/ShoppingMall.CMS.WebSite/ShoppingMall.CMS.WebSite/Controllers/CustomerCategoryController.cs找到对应的CustomerCategoryController.cs 搜索方法 CustomerCategorys 发现返回的是 View 则判断CustomerCategorys.cshtml 与Index.cshtml 有关联就不需要单独创建文件来翻译，Update.cshtml 则与其他不同 没有找到对应的关联 则需要单独在这个目录下创建一个Update 的文件夹 然后按照第一步在这个文件夹下 创建 etype.ts index.vue page.ts,api.ts,etypes.ts 作为一个单独的页面管理
9.对于ShopConfig/ShopListPage.cshtml 文件中对于表头的处理中使用到了 shoplist.sortNumChange(this,@shop.SSLID,@shop.ShopID)" 这种要去对应@/ShoppingMall.CMS.WebSite/ShoppingMall.CMS.WebSite/wwwroot/assets/scripts/shopconfig/shoplist.js 找到方法 sortNumChange var sortNumChange = function (e, sslID, shopID) {
        var postData = {
            SSLID: sslID,
            MallID: $("#MallID").val(),
            ShopID: shopID,
            ContractNo: $(e).parent().parent().find("input[name='ContractNo']").val(),
            CanApproveReturn: $(e).parent().parent().find("input[name='CanApproveReturn']").val() == 1 ? true : false,
            IsConsume: $(e).parent().parent().find("input[name='IsConsume']").val() == 1 ? true : false,
            Status: $(e).parent().parent().find("input[name='status']").val(),
            ShowOnShopListSortNum: $(e).val(),
            IsMallShop: $(e).parent().parent().find("input[name='IsMallShop']").val() == 1 ? true : false,
        };

        save(postData, false);，在去找到对应的save 方法  $.ajax({
            type: "post",
            url: "/ShopConfig/UpdateShopShow",
            data: postData,
            发现这个请求的接口为 /ShopConfig/UpdateShopShow 则按照第5步骤继续查找真实的接口
 ### 表头展示处理
 - 表头设置一定宽度展示不要换行
 - 表头内容如果是纯文字展示超出太多的话使用 <el-tooltip></el-tooltip> 展示过长的内容 可以设置宽300px*400px 可上下滑动展示过长的内容

### 路由跳转问题 
- 遇到  string parentListUrl = string.Format("/CustomerCategory/index?mallID={0}&ctype=2&parentID={1}", customerCategory.MallID, customerCategory.ID);
  <a href="@parentListUrl" target="_blank" class="btn default btn-xs dark">二级分类</a>      
                    }
  直接使用 router.push({
    name:"PCL-CustomerCategory-PCLIndex",
    query:{mallID:store.getters.mallId,ctype:2,parentID:customerCategory.ID}
  })

### 复制功能直接参考使用
-  遇到复制功能直接参考 @src/views/templatevue/listTemp/index.vue 中的handleCopy这个方法

### 遇见模板文件下载/上传
- 遇见模板下载功能时候直接参考
@src/views/templatevue/listTemp/index.vue中的模板下载功能
以及uploadFileHandle 文件上传功能

### 整体布局
- 所有 页面直接给el-card 设置 style="margin: 0 12px" 不需要外面的 <div></div>包裹

### 遇到时间处理的
- 项目中遇到到的所有时间格式以及计算处理统一使用 dayjs 这个第三方库完成

### 图片统一处理 
- 遇到接口返回的图片需要调用 formatImgUrl这个方法统一处理后再展示
### 支付方式
- 遇到支付方式的枚举的可以使用@/utils/payType.ts中的枚举
### 所有枚举的查找 
- 遇到GetDescription 方式根据枚举来获取具体名称的时候 需要到@/net6/ShoppingMall.Shared/ShoppingMall.Enum 目录下找到对应的枚举然后在etypes.ts中添加后 再使用
### 弹框展示变量设置
- 遇到弹框控制弹框展示/关闭的时候参考@/src/views/ShopConfig/ShopList/index.vue 中
addDia 的展示以及关闭的处理方式 在add 中采用了const showProxy = useVModel(props, 'show', emit)
 这种方式来处理弹框的展示/关闭


# 枚举类型获取路径
- 遇到的没有枚举可以在@/net6/ShoppingMall.Shared 目录下找到对应的枚举然后在etypes.ts中添加后 再使用