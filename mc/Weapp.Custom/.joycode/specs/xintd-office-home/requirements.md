# Requirements Document

## Introduction

新天地V3 办公业态首页定制组件开发。基于现有 `custom/新天地V3/` 项目，开发一套用于首页（`views/home/index/`）的办公业态定制组件，通过 `templateMapping_c.js` 注册并由后台配置中心驱动渲染。

UI 设计参考：`custom/新天地V3/temp/办公业态UI代码.vue`、`custom/新天地V3/temp/社交业态UI代码.vue`、`custom/新天地V3/temp/生活业态UI代码.vue`

产品逻辑参考：`custom/新天地V3/temp/产品逻辑梳理_文本提取.md`

---

## Requirements

### Requirement 1 - 首页框架搭建

**User Story:** 作为开发者，需要搭建新天地V3首页基础框架，以便各定制组件能正确注册并在首页渲染。

#### Acceptance Criteria

1. 当首页加载时，`views/home/index/index.wxml` 正确 import 所有自定义 template 文件，且 `index.json` 注册所有自定义组件。
2. `extra/page/templateMapping_c.js` 包含所有自定义组件的 key/value 映射配置。
3. `views/home/index/index.js` 正确继承基础 master.build 逻辑。

---

### Requirement 2 - 头部Banner组件（customOfficeBanner）

**User Story:** 作为运营人员，需要配置首页头部Banner，以便展示黑金卡专属皮肤或统一皮肤背景及轮播图。

#### Acceptance Criteria

1. 当用户卡级为黑金卡时，展示满屏定制皮肤背景图。
2. 当用户为其他卡级时，展示统一皮肤背景图。
3. 后台可上传多张 banner 图片，C端按上传数量动态展示轮播指示条。
4. 每张 banner 支持配置独立跳转链接，点击后跳转对应页面。
5. 组件通过 `templateMapping_c.js` 以 key `新天地V3-小程序-首页-头部Banner` 注册。

---

### Requirement 3 - 浮标组件（customOfficeFloat）

**User Story:** 作为运营人员，需要配置首页浮标入口，以便快捷引导用户进入指定页面。

#### Acceptance Criteria

1. 支持配置 1~3 个浮标入口（少于3个时布局自适应）。
2. 每个浮标支持配置自定义图片和跳转链接。
3. 浮标悬浮展示于首页固定位置（右侧或底部区域）。
4. 组件通过 `templateMapping_c.js` 以 key `新天地V3-小程序-首页-浮标` 注册。

---

### Requirement 4 - 会员卡片组件（customOfficeMemberCard）

**User Story:** 作为会员用户，需要在首页查看自己的会员信息和权益概览，以便快速了解个人状态。

#### Acceptance Criteria

1. 展示用户头像、昵称、卡级名称。
2. 展示当前积分数值、绿心值数值、可用优惠券数量。
3. 卡片背景色/背景图随用户卡级动态变化（后台配置各卡级皮肤）。
4. 底部显示【探索更多权益】按钮，点击跳转至我的权益页面。
5. 未登录时展示游客态，点击引导登录。
6. 组件通过 `templateMapping_c.js` 以 key `新天地V3-小程序-首页-会员卡片` 注册。

---

### Requirement 5 - 办公服务组件（customOfficeServices）

**User Story:** 作为办公楼用户，需要在首页快捷访问办公服务入口，以便提升日常办公效率。

#### Acceptance Criteria

1. 默认展示前 3 个服务图标+名称，超过 3 个时底部显示展开按钮。
2. 点击展开按钮，平滑展示全部服务列表（动画过渡）。
3. 再次点击收起，恢复默认三个展示状态。
4. 后台可配置：服务 icon 图片 URL、服务名称、跳转链接，支持增删排序。
5. 组件通过 `templateMapping_c.js` 以 key `新天地V3-小程序-首页-办公服务` 注册。

---

### Requirement 6 - 专属权益组件（customOfficePrivilege）

**User Story:** 作为会员用户，需要在首页直接入口访问积分兑换、领券、绿心社区，以便高效使用会员权益。

#### Acceptance Criteria

1. 固定展示三个入口：积分兑换、会员领券、绿心社区。
2. 积分兑换入口：优先加载并展示当前商场办公业态分类下的积分换礼数据（礼品图片+名称+积分价）。
3. 会员领券入口：优先展示办公业态分类下的优惠活动数据（封面+标题）。
4. 绿心社区入口：展示当前定制模块配置的活动数据点击进入绿心社区页。
5. 组件通过 `templateMapping_c.js` 以 key `新天地V3-小程序-首页-专属权益` 注册。

---

### Requirement 7 - 最新资讯组件（customOfficeNews）

**User Story:** 作为用户，需要在首页浏览最新资讯，以便了解新天地办公区动态。

#### Acceptance Criteria

1. 横向 swiper 滚动展示多条图文资讯（封面图+标题+时间）。
2. 部显示【更多】按钮，点击进入资讯聚合列表页。
3. 点击单条资讯，跳转至对应详情页。
4. 数据来源：内容管理系统中配置的指定【分类】下的文章。
5. 组件通过 `templateMapping_c.js` 以 key `新天地V3-小程序-首页-最新资讯` 注册。

---

### Requirement 8 - 必吃榜单组件（customOfficeFood）

**User Story:** 作为用户，需要在首页浏览推荐餐饮榜单，以便发现优质餐厅。

#### Acceptance Criteria

1. 以卡片列表形式展示餐饮推荐（左右横向滚动）。
2. 每张卡片展示：餐厅封面图、餐厅名称、特色标签、营业时间。
3. 点击卡片跳转至商户详情页。
4. 数据来源：后台指定【必吃榜单】分类或标签下的商户。
5. 组件通过 `templateMapping_c.js` 以 key `新天地V3-小程序-首页-必吃榜单` 注册。

---

### Requirement 9 - 通勤好物推荐组件（customOfficeGoods）

**User Story:** 作为办公楼用户，需要浏览通勤好物推荐，以便发现适合兑换的礼品商品。

#### Acceptance Criteria

1. 横向卡片滚动展示通勤好物推荐（封面图+商品名+积分价格）。
2. 数据来源：积分换礼中办公业态独立分类下的礼品数据。
3. 点击卡片跳转至对应礼品兑换详情页。
4. 组件通过 `templateMapping_c.js` 以 key `新天地V3-小程序-首页-通勤好物` 注册。

---

### Requirement 10 - 探索新天地组件（customOfficeExplore）

**User Story:** 作为用户，需要在首页探索新天地的活动、美食、品牌等内容，以便快速发现感兴趣的内容。

#### Acceptance Criteria

1. 顶部展示多个 tab（活动/美食/品牌等），可左右切换。
2. 每个 tab 下以卡片形式展示内容列表（图片+标题+标签）。
3. 内容数据来源：按业态分类筛选（对应办公业态独立分类）。
4. 底部显示【更多】按钮，点击进入对应板块列表页。
5. 组件通过 `templateMapping_c.js` 以 key `新天地V3-小程序-首页-探索新天地` 注册。