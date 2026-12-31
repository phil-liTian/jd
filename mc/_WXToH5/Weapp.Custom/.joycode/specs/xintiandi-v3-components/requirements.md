# Requirements Document

## Introduction

为新天地V3（mallId=10232）小程序新增首页业态Banner组件和个人中心会员信息组件。数据通过配置中心（CustomPage配置驱动）管理，注册到测试环境10232。遵循 weapp-developer-tools skill 规范，参考南湾华发商都项目组件结构。

## Requirements

### Requirement 1 - 首页业态Banner组件（customHomeHeader）

**User Story:** 作为运营人员，需要在配置中心后台分别配置「新·社交」「新·办公」「新·生活」三种业态的轮播图，以便各业态独立展示不同的Banner内容

#### Acceptance Criteria

1. 当组件挂载时，通过 `lifetimes.attached()` 异步读取配置中心 key=`xintiandiV3HomeConfig`，加载三种业态的图片列表。
2. 当组件接收到业态类型属性（`industryType`：social/office/life）时，展示对应业态的图片列表。
3. 当图片列表有多张时，下方指示条数量与图片数量保持一致，滑动时高亮当前对应条目。
4. 当用户点击轮播图时，若配置了跳转链接（`link`字段）则调用 `gotoPage` 跳转。
5. 当配置中心读取失败时，组件不报错、不白屏，降级显示空列表（`console.warn` 记录日志）。
6. 当图片列表为空时，整个组件不渲染（`wx:if="{{list.length}}"`）。

### Requirement 2 - 个人中心会员信息组件（customUserCenter）

**User Story:** 作为会员用户，需要在个人中心页看到头像、昵称、卡级、积分、卡券数量，以便快速了解账户状态并跳转功能页面

#### Acceptance Criteria

1. 当用户已登录时，展示头像、昵称、卡级标签（CardTitle）、积分数量（Bonus）、卡券数量。
2. 当用户未登录时，展示「注册/登录」提示文字，点击触发 `common.goAuthPage()`。
3. 当 `isLogin` 属性从 false 变为 true 时，自动调用 `getUserAndMallCard` 和 `getMyCouponCount` 接口刷新数据。
4. 当用户点击积分数值区域时，跳转积分明细页（`/a/user/{mallId}/Point/List`）。
5. 当用户点击卡券数值区域时，跳转优惠券列表页（`/a/coupon/{mallId}`）。
6. 当接口请求失败时，组件不崩溃，数据显示 `-` 作为兜底。

### Requirement 3 - 配置中心Key注册（xintiandiV3HomeConfig）

**User Story:** 作为开发人员，需要在测试环境 mallId=10232 注册配置中心 key，以便运营通过后台配置界面维护组件数据

#### Acceptance Criteria

1. 执行 `custom/新天地V3/temp/center/init-all.py` 后，配置中心接口返回 `bizCode=1`。
2. key `xintiandiV3HomeConfig` 在 mallId=10232 测试环境（HOST=mp-t.mallcoo.cn）可正常读写。
3. 配置结构含三个业态的图片列表：`socialList`、`officeList`、`lifeList`，每条记录含 `photo`（图片URL）和 `link`（跳转链接）字段。
4. 脚本中 HOST 使用 `mp-t.mallcoo.cn`，MALL_ID 为`10232`。

### Requirement 4 - MCP自定义组件注册

**User Story:** 作为运营人员，需要在管理后台将组件添加到首页/个人中心页面配置中

#### Acceptance Criteria

1. 首页Banner组件以 name=`新天地V3-小程序-首页-业态Banner组件`、value=`customHomeHeader` 注册，`usedForType=1`，`env=dev`。
2. 个人中心组件以 name=`新天地V3-小程序-个人中心-会员信息组件`、value=`customUserCenter` 注册，`usedForType=2`，`env=dev`。
3. 注册后在对应商场自定义组件列表中可查到这两个组件。