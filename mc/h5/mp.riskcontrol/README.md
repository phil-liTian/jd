# 项目目录结构

## src/views 目录结构

```
src/views/
├── accessList/
│   ├── index.vue
│   ├── page.ts
│   ├── userBlackList/
│   │   └── detail.vue
│   └── userWhiteList/
│       └── detail.vue
├── basicConfig/
│   ├── index.vue
│   └── page.ts
│   └── components/
│       ├── RiskSensitivityTable.vue
├── dashboard/
│   ├── index.vue
│   └── page.ts
├── disposalMethodManage/
│   └── list/
│       ├── index.vue
│       └── page.ts
├── dispositionResult/
│   └── list/
│       ├── index.vue
│       ├── page.ts
│       └── components/
│           ├── AddMobileDialog.vue
│           ├── RiskScoreDetailDialog.vue
│           └── StrategyRiskScoreDetail.vue
├── externalCallRule/
│   ├── index.vue
│   ├── page.ts
│   └── components/
│       └── CallRuleSettingDialog.vue
│       └── RuleItem.vue
├── operationLog/
│   ├── index.vue
│   ├── page.ts
│   └── components/
│       ├── LogCompareDialog.vue
│       └── LogDetailDialog.vue
├── strategy/
│   ├── edit/
│   │   ├── index.vue
│   │   └── page.ts
│   │   └── components/
│   │       └── TrendDialog.vue
│   └── list/
│       ├── index.vue
│       ├── page.ts
│       └── components/
│           └── RuleItem.vue
└──
```

## 目录说明

- **accessList/**: 访问列表管理模块
  - 包含用户黑名单、拦截和白名单的详细信息页面
- **basicConfig/**: 基础配置模块
- **dashboard/**: 仪表板模块
- **disposalMethodManage/**: 处置方法管理模块
- **dispositionResult/**: 处置结果模块
  - 包含多个弹窗组件用于显示风险评分详情等
- **externalCallRule/**: 外部调用规则模块
  - 包含调用规则设置弹窗组件
- **operationLog/**: 操作日志模块
  - 包含日志比较和详情弹窗组件
- **strategy/**: 策略管理模块
  - 包含策略编辑和列表页面，以及趋势弹窗组件
- **userProfile/**: 用户画像模块

## 文件类型说明

- **index.vue**: 各模块的主页面组件
- **page.ts**: 各模块的路由配置文件
- **components/**: 各模块的专用组件目录
- **detail.vue**: 各模块的详情页面

## 权限点配置

风控中心[siteID:135]

[测试](https://mp-t.mallcoo.cn/a/pmsn/permission/list)
[正式](https://mp.mallcoo.cn/a/pmsn/permission/list)

## 菜单配置：

运营层/风控中心
项目层/服务/风控中心

### 新菜单

[测试](https://mp-t.mallcoo.cn/a/pmsn/menu/sysmenu)
[正式](https://mp.mallcoo.cn/a/pmsn/menu/sysmenu)

### 老菜单

#### 运营层

[测试](https://config.mp-t.mallcoo.cn/Menu/Edit/47)
[正式](https://config.mp.mallcoo.cn/Menu/Edit/47)

``` xml
<menuBox title="风控中心" class="icon-list-ul">
  <menuNav title="数据看板" permissionName="" siteID="59" url="dashboard/index/143#/599" target="_self"/>
  <menuNav title="处置事件明细" permissionName="OpEventDetailView" siteID="135" url="dispositionResult/list" target="_self"/>
  <menuNav title="策略编排" permissionName="" siteID="135" url="strategy/list" target="_self"/>
  <menuNav title="外部风控管理" permissionName="OpExternalRiskView" siteID="135" url="externalCallRule" target="_self"/>
  <menuNav title="操作日志" permissionName="OpOperationLogView" siteID="135" url="operationLog" target="_self"/>
</menuBox>
```

#### 项目层 

[测试](https://config.mp-t.mallcoo.cn/Menu/Edit/48)
[正式](https://config.mp.mallcoo.cn/Menu/Edit/48)

``` xml
<menuNav title="风控中心" class="icon-list-ul">
  <subMenuNav title="数据看板" permissionName="PrjDataBoardView" siteID="135" url="dashboard?mallID={mallID}" target="_self"/>
  <subMenuNav title="处置事件明细" permissionName="PrjEventDetailView" siteID="135" url="dispositionResult/list?mallID={mallID}" target="_self"/>
  <subMenuNav title="策略编排" permissionName="PrjStrategyManageView" siteID="135" url="strategy/list?mallID={mallID}" target="_self"/>
  <subMenuNav title="业务处置方式管理" permissionName="PrjDisposeMethodManageView" siteID="135" url="disposalMethodManage/list?mallID={mallID}" target="_self"/>
  <subMenuNav title="名单管理" permissionName="" siteID="135" url="accessList?mallID={mallID}" target="_self"/>
  <subMenuNav title="操作日志" permissionName="PrjOperationLogView" siteID="135" url="operationLog?mallID={mallID}" target="_self"/>
  <subMenuNav title="基础配置" permissionName="" siteID="135" url="basicConfig?mallID={mallID}" target="_self"/>
</menuNav>
```

