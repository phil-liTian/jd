# MCP Tool Parameters

## mp-mcp: customComponent

```json
{
  "name": "南湾华发商都-小程序-首页-轮播组件",
  "template": "<customSwiperPeek isLogin=\"{{isLogin}}\"/>",
  "usedForType": 1,
  "mallName": "Mall测试商场",
  "html": "",
  "js": "",
  "css": ""
}
```

- `name`: **必须使用 templateMapping_c.js 中的 `key` 值**（如 `南湾华发商都-小程序-首页-轮播组件`），不用组件标签名
- `mallName`: 测试时使用 `Mall测试商场`（mallId 11916，GroupID 2956）
- `usedForType`: `1` = 首页，`2` = 个人中心

---

## shell-mcp: query_projects

```json
{ "keyword": "商场名" }
```

返回 projectID，用于后续 add_track_mark。

---

## shell-mcp: add_track_mark

```json
{
  "marks": [{
    "name": "页面名称",
    "trackType": "page",
    "scope": "CUSTOMIZED",
    "firstModule": 26
  }],
  "projects": [12345]
}
```

---

## shell-mcp: query_track_marks

```json
{
  "keyword": "页面名称",
  "trackType": "Page",
  "scope": "CUSTOMIZED"
}
```

返回 `mrk` 值，填入 `route.js` 的 `meta.mrk`。

---

## weapp-publish-mcp: publish_mini_program

```json
{
  "projectName": "恒隆集团v2",
  "mallId": 12799,
  "submoduleTag": "std2.80.0.dropmobile",
  "version": "DZ.2.80.0.HLJT.366",
  "description": "基于std2.80.0.dropmobile升级",
  "environment": "production"
}
```

- 版本号格式：`DZ.{主}.{次}.{补丁}.{项目缩写}.{构建号}`
- 返回：`"小程序上传成功，环境: production, 版本号: DZ.2.80.0..."`

---

## mp-mcp: createTemplate

```json
{
  "configId": 46,
  "template_id": "DZ.2.80.0.HLJT.366",
  "env": "production",
  "miniAppType": 1,
  "versionType": 1,
  "isTrial": false
}
```

- `template_id` 必须与发布时 `version` 完全一致
- 返回：`{"success": true, "message": "小程序模板创建成功"}`
