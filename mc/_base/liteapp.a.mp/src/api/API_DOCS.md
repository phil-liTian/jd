# API接口文档

**生成时间**: 2026-03-27 16:47:19

**API版本**: 3.1.0

**服务器地址**: http://mp-midend-t.mallcoo.net

---

## 目录

- [AuthFileApi](AuthFileApi) - 认证文件接口 (4个接口)
- [BasicApi](BasicApi) - 基础接口 (84个接口)
- [ComponentApi](ComponentApi) - 通用组件接口 (3个接口)
- [ConfigApi](ConfigApi) - 配置管理接口 (5个接口)
- [JdMiniAppConfigApi](JdMiniAppConfigApi) - 京东小程序配置接口 (4个接口)
- [LiveRoomApi](LiveRoomApi) - 直播间接口 (2个接口)
- [PermissionControlApi](PermissionControlApi) - 权限控制接口 (4个接口)
- [PluginApi](PluginApi) - 支持插件列表调用的接口 (4个接口)
- [TestApi](TestApi) - 测试接口 (1个接口)
- [WxMiniAppCodeApi](WxMiniAppCodeApi) - 微信小程序代码接口 (1个接口)
- [WxMiniAppCommonDomainApi](WxMiniAppCommonDomainApi) - 通用域名接口 (3个接口)
- [WxMiniAppConfigApi](WxMiniAppConfigApi) - 微信小程序配置接口 (6个接口)
- [WxMiniAppLogApi](WxMiniAppLogApi) - 小程序异常日志接口 (3个接口)
- [WxMiniAppPagePathMappingApi](WxMiniAppPagePathMappingApi) - 页面路径映射接口 (5个接口)
- [示例](示例) -  (1个接口)

---

## AuthFileApi

**描述**: 认证文件接口

**接口数量**: 4

| 方法名 | 描述 | 路径 | HTTP方法 |
|--------|------|------|----------|
| `getAuthFileList` | 获取认证文件列表 | `/AuthFileApi/GetAuthFileList/` | POST |
| `getAuthFile` | 获取认证文件 | `/AuthFileApi/GetAuthFile/` | POST |
| `deleteAuthFile` | 移除认证文件 | `/AuthFileApi/DeleteAuthFile/` | POST |
| `addOrUpdateAuthFile` | 添加或修改认证文件 | `/AuthFileApi/AddOrUpdateAuthFile/` | POST |

---

## BasicApi

**描述**: 基础接口

**接口数量**: 84

| 方法名 | 描述 | 路径 | HTTP方法 |
|--------|------|------|----------|
| `getYunshanfuMiniApps` | 获取小程序列表 | `/YunshanfuMiniAppApi/GetYunshanfuMiniApps/` | POST |
| `getYunshanfuMiniApp` | 获取小程序详情 | `/YunshanfuMiniAppApi/GetYunshanfuMiniApp/` | POST |
| `exportYunshanfuMiniApps` | 导出小程序列表 | `/YunshanfuMiniAppApi/ExportYunshanfuMiniApps/` | POST |
| `deleteMiniApp` | 删除小程序 | `/YunshanfuMiniAppApi/DeleteMiniApp/` | POST |
| `upgradePlugin` | 升级插件 | `/WxMiniAppApi/UpgradePlugin/` | POST |
| `updateMiniAppVisibility` | 修改可见性 | `/WxMiniAppApi/UpdateMiniAppVisibility/` | POST |
| `updateMiniApp` | 修改小程序 | `/WxMiniAppApi/UpdateMiniApp/` | POST |
| `undoCodeAudit` | 撤销审核 | `/WxMiniAppApi/UndoCodeAudit/` | POST |
| `submitExp` | 提交体验版 | `/WxMiniAppApi/SubmitExp/` | POST |
| `submitAudit` | 提交审核 | `/WxMiniAppApi/SubmitAudit/` | POST |
| `speedupRefreshLastState` | 加急审核刷新状态 | `/WxMiniAppApi/SpeedupRefreshLastState/` | POST |
| `speedupAudit` | 加急审核 | `/WxMiniAppApi/SpeedupAudit/` | POST |
| `revert` | 小程序回滚 | `/WxMiniAppApi/Revert/` | POST |
| `releaseLiteApp` | 发布小程序 | `/WxMiniAppApi/ReleaseLiteApp/` | POST |
| `refreshLastState` | 刷新发布状态 | `/WxMiniAppApi/RefreshLastState/` | POST |
| `pluginList` | 插件列表 | `/WxMiniAppApi/PluginList/` | POST |
| `operatingHistory` | 小程序操作历史 | `/WxMiniAppApi/OperatingHistory/` | POST |
| `oneClickUpgradeMiniApp` | 一键升级小程序 | `/WxMiniAppApi/OneClickUpgradeMiniApp/` | POST |
| `getWxMiniApps` | 获取小程序列表 | `/WxMiniAppApi/GetWxMiniApps` | POST |
| `getWxMiniApp` | 获取小程序详情 | `/WxMiniAppApi/GetWxMiniApp` | POST |
| `getQrCodeRuleList` | 获取二维码规则 | `/WxMiniAppApi/GetQrCodeRuleList/` | POST |
| `getLiteAppCustomList` | 获取自定义列表 | `/WxMiniAppApi/GetLiteAppCustomList/` | POST |
| `exportWxMiniApps` | 导出小程序列表 | `/WxMiniAppApi/ExportWxMiniApps/` | POST |
| `deleteMiniApp_1` | 删除小程序 | `/WxMiniAppApi/DeleteMiniApp/` | POST |
| `applyPlugin` | 申请插件 | `/WxMiniAppApi/ApplyPlugin/` | POST |
| `addLiteApp` | 添加小程序 | `/WxMiniAppApi/AddLiteApp/` | POST |
| `updateStabiityAttribute` | 修改模板稳定性 | `/TemplateApi/UpdateStabiityAttribute/` | POST |
| `setAesKey` | 设置AES密钥 | `/TemplateApi/SetAesKey/` | POST |
| `getTemplateList` | 获取模板列表 | `/TemplateApi/GetTemplateList/` | POST |
| `getTemplate` | 获取模板 | `/TemplateApi/GetTemplate/` | POST |
| `getOpTemplateList` | 获取开放平台模板列表 | `/TemplateApi/GetOpTemplateList/` | POST |
| `getNewestTemplate` | 获取最新标准版模板 | `/TemplateApi/GetNewestTemplate/` | POST |
| `getDraftList` | 获取草稿列表 | `/TemplateApi/GetDraftList/` | POST |
| `getAliOpTemplateList` | 获取支付宝开放平台模板列表 | `/TemplateApi/GetAliOpTemplateList/` | POST |
| `getAliDraftList` | 获取支付宝草稿列表 | `/TemplateApi/GetAliDraftList/` | POST |
| `deleteTemplate` | 删除模板 | `/TemplateApi/DeleteTemplate/` | POST |
| `deleteOPTemplate` | 删除开放平台模板 | `/TemplateApi/DeleteOPTemplate/` | POST |
| `addOrUpdateTemplate` | 添加或修改模板 | `/TemplateApi/AddOrUpdateTemplate/` | POST |
| `addDraftToTemplate` | 草稿转模板 | `/TemplateApi/AddDraftToTemplate/` | POST |
| `updateMiniAppCode` | 添加通用码 | `/QRCodeConfigApi/UpdateMiniAppCode/` | POST |
| `setCommonCode2` | 设置平台通用码2.0 | `/QRCodeConfigApi/SetCommonCode2/` | POST |
| `setCommonCode` | 设置平台通用码 | `/QRCodeConfigApi/SetCommonCode/` | POST |
| `setAliCommonCode` | 设置支付宝通用码 | `/QRCodeConfigApi/SetAliCommonCode/` | POST |
| `getUniversalCodeList` | 获取通用码列表 | `/QRCodeConfigApi/GetUniversalCodeList/` | POST |
| `getQrCodeConfigList` | 获取二维码配置列表 | `/QRCodeConfigApi/GetQrCodeConfigList/` | POST |
| `getMiniApps` | 获取小程序列表 | `/QRCodeConfigApi/GetMiniApps/` | POST |
| `delUniversalCode` | 删除通用码 | `/QRCodeConfigApi/DelUniversalCode/` | POST |
| `privacyInterfaceApply` | 重新申请隐私接口能力 | `/PrivacyApi/PrivacyInterfaceApply/` | POST |
| `getPrivacyInterfaceDetail` | 获取隐私接口申请情况 | `/PrivacyApi/GetPrivacyInterfaceDetail/` | POST |
| `experienceManage` | 微信体验者管理 | `/MemberApi/ExperienceManage/` | POST |
| `experienceList` | 查询体验者列表 | `/MemberApi/ExperienceList/` | POST |
| `aliExperienceManage` | 支付宝体验者管理 | `/MemberApi/AliExperienceManage/` | POST |
| `pullVisitDistribution` | 拉取访问分布数据 | `/AnalysisApi/PullVisitDistribution/` | POST |
| `getVisitPage` | 访问页面分析 | `/AnalysisApi/GetVisitPage/` | POST |
| `getVisitDistribution` | 访问分布统计 | `/AnalysisApi/GetVisitDistribution/` | POST |
| `getTimeBehaiverAnalysis` | 时间行为分析 | `/AnalysisApi/GetTimeBehaiverAnalysis/` | POST |
| `getBehaiverAnalysis` | 行为分析 | `/AnalysisApi/GetBehaiverAnalysis/` | POST |
| `versionDelete` | 删除版本 | `/AliMiniAppApi/VersionDelete/` | POST |
| `updateMiniApp_1` | 修改小程序 | `/AliMiniAppApi/UpdateMiniApp/` | POST |
| `updateJumpAttribute` | 修改跳转属性 | `/WxMiniAppApi/UpdateJumpAttribute/` | POST |
| `undoCodeAudit_1` | 撤销审核 | `/AliMiniAppApi/UndoCodeAudit/` | POST |
| `submitExp_1` | 提交体验版 | `/AliMiniAppApi/SubmitExp/` | POST |
| `submitBuild` | 提交构建 | `/AliMiniAppApi/SubmitBuild/` | POST |
| `submitAudit_1` | 提交审核 | `/AliMiniAppApi/SubmitAudit/` | POST |
| `setQrCode` | 设置二维码 | `/AliMiniAppApi/SetQrCode/` | POST |
| `revert_1` | 回滚 | `/AliMiniAppApi/Revert/` | POST |
| `releaseLiteApp_1` | 发布小程序 | `/AliMiniAppApi/ReleaseLiteApp/` | POST |
| `refreshMiniAppAduitState` | 刷新审核状态 | `/AliMiniAppApi/RefreshMiniAppAduitState/` | POST |
| `refreshExp` | 刷新体验版 | `/AliMiniAppApi/RefreshExp/` | POST |
| `refreshBuildState` | 刷新构建状态 | `/AliMiniAppApi/RefreshBuildState/` | POST |
| `operatingHistory_1` | 操作历史 | `/AliMiniAppApi/OperatingHistory/` | POST |
| `opLiteAppList` | 授权小程序列表 | `/AliMiniAppApi/Op_LiteAppList/` | POST |
| `getQrCodeRuleList_1` | 获取二维码规则 | `/AliMiniAppApi/GetQrCodeRuleList/` | POST |
| `getMallList` | 获取项目列表 | `/AliMiniAppApi/GetMallList/` | POST |
| `getLiteAppMalls` | 获取项目列表 | `/AliMiniAppApi/GetLiteAppMalls/` | POST |
| `getAliMiniApps` | 获取小程序列表 | `/AliMiniAppApi/GetAliMiniApps/` | POST |
| `getAliMiniAppBaseInfo` | 查询基础信息 | `/AliMiniAppApi/GetAliMiniAppBaseInfo/` | POST |
| `getAliMiniApp` | 获取小程序详情 | `/AliMiniAppApi/GetAliMiniApp/` | POST |
| `getAliAppVersionList` | 获取版本列表 | `/AliMiniAppApi/GetAliAppVersionList/` | POST |
| `exportAliMiniApps` | 导出小程序列表 | `/AliMiniAppApi/ExportAliMiniApps/` | POST |
| `deleteMiniApp_2` | 删除小程序 | `/AliMiniAppApi/DeleteMiniApp/` | POST |
| `auditedCancel` | 退回开发 | `/AliMiniAppApi/AuditedCancel/` | POST |
| `addLiteApp_1` | 添加小程序 | `/AliMiniAppApi/AddLiteApp/` | POST |
| `updateMiniAppState` | 手动更新状态 | `/WxMiniAppApi/UpdateMiniAppState/` | GET |

---

## ComponentApi

**描述**: 通用组件接口

**接口数量**: 3

| 方法名 | 描述 | 路径 | HTTP方法 |
|--------|------|------|----------|
| `saveBusinessMiniAppDataList` | 批量保存通用码平台数据 | `/ComponentApi/SaveBusinessMiniAppDataList/` | POST |
| `saveBusinessMiniAppData` | 保存通用码平台数据 | `/ComponentApi/SaveBusinessMiniAppData/` | POST |
| `getBusinessMiniAppData` | 获取通用码平台数据 | `/ComponentApi/GetBusinessMiniAppData/` | POST |

---

## ConfigApi

**描述**: 配置管理接口

**接口数量**: 5

| 方法名 | 描述 | 路径 | HTTP方法 |
|--------|------|------|----------|
| `getConfigList` | 获取配置列表 | `/ConfigApi/GetConfigList/` | POST |
| `getConfig` | 获取配置 | `/ConfigApi/GetConfig/` | POST |
| `deleteConfig` | 删除配置 | `/ConfigApi/DeleteConfig/` | POST |
| `analysisConfig` | 解析配置文件 | `/ConfigApi/AnalysisConfig/` | POST |
| `addOrUpdateConfig` | 添加或修改配置 | `/ConfigApi/AddOrUpdateConfig/` | POST |

---

## JdMiniAppConfigApi

**描述**: 京东小程序配置接口

**接口数量**: 4

| 方法名 | 描述 | 路径 | HTTP方法 |
|--------|------|------|----------|
| `getJdMiniAppConfigList` | 获取配置列表 | `/JdMiniAppConfigApi/GetJdMiniAppConfigList/` | POST |
| `getJdMiniAppConfig` | 获取配置 | `/JdMiniAppConfigApi/GetJdMiniAppConfig/` | POST |
| `deleteWxMiniConfig_1` | 删除配置 | `/JdMiniAppConfigApi/DeleteWxMiniConfig/` | POST |
| `addOrUpdateJdMiniAppConfig` | 添加或修改配置 | `/JdMiniAppConfigApi/AddOrUpdateJdMiniAppConfig/` | POST |

---

## LiveRoomApi

**描述**: 直播间接口

**接口数量**: 2

| 方法名 | 描述 | 路径 | HTTP方法 |
|--------|------|------|----------|
| `pageList` | 直播间分页列表 | `/LiveRoomApi/PageList/` | POST |
| `addLiveInfo` | 创建直播间 | `/LiveRoomApi/AddLiveInfo/` | POST |

---

## PermissionControlApi

**描述**: 权限控制接口

**接口数量**: 4

| 方法名 | 描述 | 路径 | HTTP方法 |
|--------|------|------|----------|
| `removeReleasePermissionUser` | 删除发布人 | `/PermissionControlApi/removeReleasePermissionUser/` | POST |
| `removeReleasePermissionAll` | 删除所有发布人 | `/PermissionControlApi/removeReleasePermissionAll/` | POST |
| `getReleasePermission` | 获取有发布权限的人 | `/PermissionControlApi/getReleasePermission/` | POST |
| `addReleasePermissionUser` | 添加发布人 | `/PermissionControlApi/addReleasePermissionUser/` | POST |

---

## PluginApi

**描述**: 支持插件列表调用的接口

**接口数量**: 4

| 方法名 | 描述 | 路径 | HTTP方法 |
|--------|------|------|----------|
| `updatePlugin` | 修改插件 | `/PluginApi/UpdatePlugin/` | POST |
| `getPlugines` | 获取插件列表 | `/PluginApi/GetPlugines/` | POST |
| `getPlugin` | 获取插件详情 | `/PluginApi/GetPlugin/` | POST |
| `addPlugin` | 添加插件 | `/PluginApi/AddPlugin/` | POST |

---

## TestApi

**描述**: 测试接口

**接口数量**: 1

| 方法名 | 描述 | 路径 | HTTP方法 |
|--------|------|------|----------|
| `getInfo` | 获取信息 | `/TestApi/GetInfo/` | GET |

---

## WxMiniAppCodeApi

**描述**: 微信小程序代码接口

**接口数量**: 1

| 方法名 | 描述 | 路径 | HTTP方法 |
|--------|------|------|----------|
| `getCode` | 获取小程序码 | `/WxMiniAppCodeApi/GetCode/` | POST |

---

## WxMiniAppCommonDomainApi

**描述**: 通用域名接口

**接口数量**: 3

| 方法名 | 描述 | 路径 | HTTP方法 |
|--------|------|------|----------|
| `getCommonDomaines` | 获取通用域名信息列表 | `/WxMiniAppCommonDomainApi/GetCommonDomaines/` | POST |
| `deleteCommonDomain` | 删除通用域名 | `/WxMiniAppCommonDomainApi/DeleteCommonDomain/` | POST |
| `addCommonDomain` | 添加通用域名 | `/WxMiniAppCommonDomainApi/AddCommonDomain/` | POST |

---

## WxMiniAppConfigApi

**描述**: 微信小程序配置接口

**接口数量**: 6

| 方法名 | 描述 | 路径 | HTTP方法 |
|--------|------|------|----------|
| `updateIsCanGetToken` | 修改是否开启获取token | `/WxMiniAppConfigApi/UpdateIsCanGetToken/` | POST |
| `getWxMiniAppConfigList` | 获取配置列表 | `/WxMiniAppConfigApi/GetWxMiniAppConfigList/` | POST |
| `getWxMiniAppConfig` | 获取配置 | `/WxMiniAppConfigApi/GetWxMiniAppConfig/` | POST |
| `getAppSecrectIsValidate` | 验证密钥 | `/WxMiniAppConfigApi/GetAppSecrectIsValidate/` | POST |
| `deleteWxMiniConfig` | 删除配置 | `/WxMiniAppConfigApi/DeleteWxMiniConfig/` | POST |
| `addOrUpdateWxMiniAppConfig` | 添加或修改配置 | `/WxMiniAppConfigApi/AddOrUpdateWxMiniAppConfig/` | POST |

---

## WxMiniAppLogApi

**描述**: 小程序异常日志接口

**接口数量**: 3

| 方法名 | 描述 | 路径 | HTTP方法 |
|--------|------|------|----------|
| `wxMiniAppBehaviers` | 获取小程序行为列表 | `/WxMiniAppLogApi/WxMiniAppBehaviers/` | POST |
| `getWxMiniAppLogs` | 获取异常信息列表 | `/WxMiniAppLogApi/GetWxMiniAppLogs/` | POST |
| `getTimesLogs` | 获取Times日志 | `/WxMiniAppLogApi/GetTimesLogs/` | POST |

---

## WxMiniAppPagePathMappingApi

**描述**: 页面路径映射接口

**接口数量**: 5

| 方法名 | 描述 | 路径 | HTTP方法 |
|--------|------|------|----------|
| `updateMiniAppPathMapping` | 修改路径映射 | `/WxMiniAppPagePathMappingApi/UpdateMiniAppPathMapping/` | POST |
| `getWxMiniAppPathMappings` | 获取路径映射列表 | `/WxMiniAppPagePathMappingApi/GetWxMiniAppPathMappings/` | POST |
| `getWxMiniAppPagePathing` | 获取路径映射详情 | `/WxMiniAppPagePathMappingApi/GetWxMiniAppPagePathing/` | POST |
| `deleteMiniAppPathMapping` | 删除路径映射 | `/WxMiniAppPagePathMappingApi/DeleteMiniAppPathMapping/` | POST |
| `addLiteAppPathMapping` | 添加路径映射 | `/WxMiniAppPagePathMappingApi/AddLiteAppPathMapping/` | POST |

---

## 示例

**描述**: 

**接口数量**: 1

| 方法名 | 描述 | 路径 | HTTP方法 |
|--------|------|------|----------|
| `test` | 测试接口 | `/test/invoke` | GET |

---

## 使用示例

### 导入API模块

```javascript
import api from '@/api';
```

### 调用示例

```javascript
// 获取微信小程序列表
const result = await api.BasicApi.getWxMiniApps({
  id: 1,
  MallID: 100,
  page_index: 1,
  page_size: 20
});

// 获取配置列表
const config = await api.WxMiniAppConfigApi.getWxMiniAppConfigList({
  PageIndex: 1,
  PageSize: 20
});
```

### 返回数据格式

所有API调用都返回一个Promise，解析后的数据格式如下：

```javascript
{
  m: 200,        // 状态码
  d: {...},       // 数据
  e: "success"   // 消息
}
```

### 错误处理

```javascript
try {
  const result = await api.BasicApi.getWxMiniApps(data);
  // 处理成功响应
} catch (error) {
  // 处理错误
  console.error('API调用失败:', error);
}
```
