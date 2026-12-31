# Workflow: Create Component

创建配置中心驱动的定制组件。

## 前置确认

- 组件名（camelCase）：如 `customSwiperPeek`
- 配置 key：如 `nanwanSwiperPeekConfig`
- 目标页面：首页 / 个人中心 / 自定义页

## 步骤

1. **读取 `.env.local`** 确认当前 `MALL` 值
2. **创建模板文件** `extra/templates/{name}.wxml`

   ```xml
   <template name="{name}CCode">
     <{name} isLogin="{{isLogin}}"/>
   </template>
   ```

   注意：template 的 `name` 必须是 `{name}CCode`（必须带 CCode 后缀）。
   `Mall/utils/page/getData.js` 第 55/57/60 行会执行 `value + "CCode"` 拼接，
   所以 templateMapping_c.js 的 `value` **不能带** CCode 后缀，写组件名即可。

3. **创建组件四件套** `extra/components/{name}/index.{js,wxml,scss,json}`
   → 参考代码模板：Read `workflows/implementation.md`

4. **配置模板映射** `extra/page/templateMapping_c.js`

   ```js
   module.exports = {
     templates: [{
       key: '{componentKey}',          // 如 "南湾华发商都-小程序-首页-轮播组件"
       value: '{componentName}',        // 如 "customSwiperPeek"，不带 CCode 后缀
       convert: function (data) { return data },
     }],
   }
   ```

   **重要**：`value` 字段不要带 `CCode` 后缀，`getData.js` 会自动拼接。

5. **MCP 注册** → 参考参数：Read `workflows/mcp-params.md`

   调用 `mp-mcp customComponent`，`usedForType=1`（首页）或 `2`（个人中心）

   **`name` 字段必须使用 templateMapping_c.js 中的 `key` 值**，而非组件标签名：

   ```
   ✅ name: "南湾华发商都-小程序-首页-轮播Peek"   ← templateMapping_c.js 的 key
   ❌ name: "customSwiperPeek"                    ← 组件标签名，不应使用
   ```

   商场使用 Mall测试商场（mallId 11916）进行测试注册。

6. **注册到目标页面** → Read `workflows/register-to-pages.md`
