# Design Document

## 1. Technical Architecture

### 1.1 Technology Selection

- **Frontend Tech Stack:** 微信小程序原生框架
- **组件类型:** 自定义组件 (Custom Component)
- **数据存储:** 小程序本地存储 + API实时数据
- **Canvas渲染:** Canvas 2D API
- **样式预处理:** WXSS

### 1.2 System Architecture

```plantuml
@startuml
!define RECTANGLE class

package "会员信息组件架构" {
    [userCenterMemberInfo组件] as component
    [数据层] as data
    [视图层] as view
    [Canvas渲染层] as canvas
}

package "API服务" {
    [getUserAndMallCard2] as api1
    [mallCardGet] as api2
    [getUserInfo] as api3
    [getMyCouponCount] as api4
    [getUnreadMessageCount] as api5
    [getMallCardUpCondition] as api6
    [getConsumeAmonutSum] as api7
}

component --> view
component --> data
component --> canvas

data --> api1
data --> api2
data --> api3
data --> api4
data --> api5
data --> api6
data --> api7

@enduml
```

**核心模块描述:**

1. **userCenterMemberInfo组件**: 主组件,负责协调数据获取、视图渲染和交互处理
2. **数据层**: 封装API调用,处理数据格式化和状态管理
3. **视图层**: 渲染会员信息、统计数据、升级信息等UI元素
4. **Canvas渲染层**: 绘制圆弧形进度条,处理进度动画

**技术依赖关系:**

- 组件依赖commonBehavior提供通用行为
- 使用common工具类进行数据格式化和页面跳转
- 使用getPageUrl工具函数生成页面跳转路径

## 2. Detailed Design

### 2.1 Frontend Design

#### UI设计规范

- **设计稿基准:** 750px宽度
- **单位转换:** 1px = 1rpx
- **字体:** PingFang-SC
- **主色调:** rgb(64, 44, 35) - 深棕色
- **背景色:** rgb(255, 251, 245) - 米黄色

#### 组件设计

**组件结构:**

```
userCenterMemberInfo/
├── index.js          # 组件逻辑
├── index.json        # 组件配置
├── index.wxml        # 组件模板
├── index.wxss        # 组件样式
└── index.wxs         # 辅助函数(可选)
```

**组件属性 (properties):**

```javascript
{
  type: {
    type: String,
    value: 'user'  // 'user' | 'center'
  }
}
```

**组件数据 (data):**

```javascript
{
  isLogin: false,              // 登录状态
  userInfo: null,              // 用户信息
  cardInfo: null,              // 会员卡信息
  couponCount: 0,              // 优惠券数量
  UnReadNoticeCount: 0,        // 未读消息数
  upConditionItem: null,       // 升级条件
  NextMemberCardName: '',      // 下一等级名称
  process: 0,                  // 进度百分比
  yearConsumeAmount: 0,        // 年度消费金额
  item1: null,                 // 今日消费条件
  item2: null,                 // 年度消费条件
  type: 1                      // 条件类型(1:升级 2:保级)
}
```

#### 状态管理

- 使用组件内部data管理状态
- 通过API调用更新状态
- 支持页面刷新重新获取数据

#### 路由设计

**页面跳转配置:**

```javascript
{
  centerUrl: 'user/center',           // 个人中心
  infoUrl: 'user/info',               // 会员资料
  cardinfoUrl: 'user/cardinfo',       // 卡片信息
  counponUrl: 'coupon/counpon',       // 优惠券列表
  pointDetailUrl: 'user/Point/List',  // 积分明细
  messageListUrl: 'user/Notice/List', // 消息列表
  raidersUrl: 'user/right/raiders'    // 升级攻略
}
```

### 2.2 Backend Design

#### API接口设计

**1. 获取用户和会员卡信息**

- **接口:** `getUserAndMallCard2()`
- **方法:** GET
- **参数:** 无
- **返回:**
  ```javascript
  {
    d: {
      UserName: String,      // 用户名
      NickName: String,      // 昵称
      CardNo: String,        // 卡号
      CardLevel: Number,     // 卡等级
      CardTitle: String,     // 卡等级名称
      Avatar: String         // 头像URL
    }
  }
  ```

**2. 获取会员卡详情**

- **接口:** `mallCardGet()`
- **方法:** GET
- **参数:** 无
- **返回:**
  ```javascript
  {
    d: {
      CardPhoto: String,     // 卡片背景图
      CardTitle: String,     // 卡片标题
      CardLevel: Number      // 卡片等级
    }
  }
  ```

**3. 获取优惠券数量**

- **接口:** `getMyCouponCount({SearchType: 1})`
- **方法:** GET
- **参数:** SearchType: 1
- **返回:**
  ```javascript
  {
    d: Number  // 优惠券数量
  }
  ```

**4. 获取未读消息数**

- **接口:** `getUnreadMessageCount()`
- **方法:** GET
- **参数:** 无
- **返回:**
  ```javascript
  {
    d: {
      count: Number  // 未读消息数
    }
  }
  ```

**5. 获取会员升级条件**

- **接口:** `getMallCardUpCondition()`
- **方法:** GET
- **参数:** 无
- **返回:**
  ```javascript
  {
    d: {
      GradeConditionList: Array,    // 条件列表
      NextMemberCardName: String    // 下一等级名称
    }
  }
  ```

**6. 获取年度消费金额**

- **接口:** `getConsumeAmonutSum()`
- **方法:** GET
- **参数:** 无
- **返回:**
  ```javascript
  {
    d: {
      ConsumeAmountSum: Number  // 消费金额总和
    }
  }
  ```

#### 数据模型设计

**用户信息模型 (UserInfo):**

```javascript
{
  UserName: String,       // 用户名
  NickName: String,       // 昵称
  CardNo: String,         // 卡号
  CardLevel: Number,      // 卡等级(1-4)
  CardTitle: String,      // 卡等级名称
  Avatar: String,         // 头像URL
  Bonus: Number,          // 积分
  Mobile: String          // 手机号
}
```

**升级条件模型 (UpgradeCondition):**

```javascript
{
  ConditionTitle: String,        // 条件标题
  ConditionNumberValue: Number,  // 目标值
  CurrentValue: Number,          // 当前值
  needValue: Number,             // 需要值
  Remark: String                 // 备注
}
```

### 2.3 Canvas进度条设计

**Canvas配置:**

- **Canvas ID:** processBar
- **Canvas Type:** 2d
- **尺寸:** 动态计算(基于屏幕宽度)
- **DPI缩放:** 支持高清屏

**绘制参数:**

```javascript
{
  lineWidth: 4 * ratio,          // 线宽
  radius: 600 * ratio,            // 半径
  startAngle: -(0.195 + 1/2) * Math.PI,  // 起始角度
  totalAngle: 0.39 * Math.PI,     // 总角度范围
  bgColor: '#f2f2f2',             // 背景色
  progressColor: '#191919'        // 进度色
}
```

**绘制流程:**

1. 初始化Canvas上下文
2. 设置DPI缩放
3. 绘制背景圆弧(100%)
4. 绘制进度圆弧(根据百分比)
5. 设置线条端点样式为round

### 2.4 Security Solution Design

**数据安全:**

1. 登录状态检查:所有数据获取前检查登录状态
2. API权限验证:依赖框架层的登录态验证
3. 敏感数据处理:手机号等敏感信息脱敏显示

**交互安全:**

1. 点击防抖:避免频繁点击触发多次API调用
2. 错误处理:API调用失败时显示友好提示
3. 数据校验:前端对关键数据进行格式校验

### 2.5 Directory Structure Design

**组件目录:**

```
custom/龙凤PRSCO/extra/components/userCenterMemberInfo/
├── index.js          # 组件逻辑
├── index.json        # 组件配置
├── index.wxml        # 组件模板
├── index.wxss        # 组件样式
└── README.md         # 组件说明文档(可选)
```

**依赖文件:**

```
dist/龙凤PRSCO/extra/
├── apis/
│   ├── common.js           # 通用API
│   ├── userApi.js          # 用户相关API
│   ├── coupon.js           # 优惠券API
│   ├── msg.js              # 消息API
│   └── user.js             # 用户业务API
├── components/
│   └── commonBehavior.js   # 通用行为
├── utils/
│   └── common.js           # 工具函数
└── extraUtils/
    └── extraUtils.js       # 扩展工具函数
```

## 3. Quality Assurance

### 3.1 Testing Strategy

**单元测试:**

- Canvas绘制函数测试
- 数据格式化函数测试
- API调用Mock测试

**集成测试:**

- 组件初始化流程测试
- 用户交互流程测试
- 数据更新流程测试

**UI测试:**

- 不同会员等级样式测试
- 登录/未登录状态测试
- 边界数据展示测试

### 3.2 Performance Optimization

**性能优化方案:**

1. **Canvas性能优化:**
   - 使用type="2d"的新Canvas API
   - 合理设置DPI,避免过度绘制
   - 缓存计算结果,减少重复计算

2. **数据加载优化:**
   - 使用Promise.all并行请求多个API
   - 数据缓存,避免重复请求
   - 按需加载,非关键数据延迟加载

3. **渲染优化:**
   - 减少setData调用频率
   - 避免不必要的视图更新
   - 使用wx:if条件渲染优化性能

### 3.3 Security Protection Measures

**安全防护措施:**

1. **XSS防护:**
   - 使用小程序框架自动转义
   - 避免使用富文本渲染用户输入

2. **数据验证:**
   - 前端校验数据格式
   - 后端二次校验关键数据

3. **异常处理:**
   - API调用异常捕获
   - 友好错误提示
   - 异常日志上报

### 3.4 Monitoring and Alerting Plan

**监控指标:**

1. **性能监控:**
   - 组件加载时间
   - API响应时间
   - Canvas渲染时间

2. **业务监控:**
   - 登录转化率
   - 功能点击率
   - 错误率

3. **异常告警:**
   - API调用失败告警
   - Canvas渲染异常告警
   - 数据异常告警