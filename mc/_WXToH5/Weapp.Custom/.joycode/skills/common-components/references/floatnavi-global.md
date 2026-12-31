# mc-floatnavi-global 全局浮动导航组件

全局浮动导航组件，从接口自动获取配置，支持可拖动的浮动按钮，适用于全站统一的浮动入口。

## 基本用法

### 1. 引入组件

```json
{
  "usingComponents": {
    "mc-floatnavi-global": "/components/mc-floatnavi-global/mc-floatnavi-global"
  }
}
```

### 2. 使用组件

```xml
<mc-floatnavi-global 
  locateid="1"
  ua_page="home"
></mc-floatnavi-global>
```

## 属性说明

| 属性 | 类型 | 默认值 | 必填 | 说明 |
|-----|------|--------|------|------|
| locateid | Number | 无 | 是 | 展示位置ID |
| ua_page | String | '' | 否 | 埋点页面标识 |
| idx | Number | 0 | 否 | 组件索引 |

### locateid 说明

| 值 | 说明 |
|----|------|
| 1 | 微信小程序 |
| 2 | H5 |
| 4 | 支付宝小程序 |

## 使用示例

### 基础用法

```xml
<mc-floatnavi-global 
  locateid="1"
></mc-floatnavi-global>
```

### 首页浮动导航

```xml
<mc-floatnavi-global 
  locateid="1"
  ua_page="home"
></mc-floatnavi-global>
```

### 个人中心浮动导航

```xml
<mc-floatnavi-global 
  locateid="1"
  ua_page="personal"
></mc-floatnavi-global>
```

### 多平台适配

```xml
<!-- 微信小程序 -->
<mc-floatnavi-global 
  locateid="1"
  ua_page="home"
></mc-floatnavi-global>

<!-- H5 -->
<mc-floatnavi-global 
  locateid="2"
  ua_page="home"
></mc-floatnavi-global>

<!-- 支付宝小程序 -->
<mc-floatnavi-global 
  locateid="4"
  ua_page="home"
></mc-floatnavi-global>
```

### 条件显示

```xml
<mc-floatnavi-global 
  locateid="1"
  wx:if="{{showFloatNavi}}"
></mc-floatnavi-global>
```

```javascript
Page({
  data: {
    showFloatNavi: true
  },
  
  onLoad() {
    // 根据业务逻辑控制显示
    if (this.needFloatNavi()) {
      this.setData({ showFloatNavi: true })
    }
  }
})
```

### 结合环境参数

```xml
<mc-floatnavi-global 
  locateid="1"
  ua_page="{{pageName}}"
></mc-floatnavi-global>
```

```javascript
Page({
  data: {
    pageName: 'home'
  },
  
  onLoad(options) {
    // 根据页面类型设置埋点标识
    if (options.type === 'activity') {
      this.setData({ pageName: 'activity' })
    }
  }
})
```

## 工作原理

### 1. 自动获取配置

组件会根据 `locateid` 参数自动调用接口获取浮动导航配置：

```javascript
// 接口: AdsBuoy/AdsBuoyShow
// 参数:
{
  ShowEnvironment: 1,  // 1 首页; 2 团购; 3 优惠; 4 活动; 5 商户; 6 个人中心; 7 停车场; 8 公共设施
  MallID: mallId,
  ShowLocation: locateid  // 1 微信; 2 H5; 4 支付宝
}
```

### 2. 显示逻辑

- 接口返回数据时，显示浮动按钮
- 接口无数据时，自动隐藏浮动按钮
- 支持动态更新配置

### 3. 交互行为

- 支持拖动定位
- 短按跳转链接
- 长按拖动位置
- 自动适配安全区域

## 与 float-navi 的区别

| 特性 | mc-floatnavi-global | mc-floatnavi |
|-----|---------------------|--------------|
| 配置方式 | 自动从接口获取 | 手动传入 buoy 属性 |
| 使用场景 | 全站统一浮动入口 | 特定页面浮动入口 |
| 配置灵活性 | 后台配置，前端无需修改 | 前端灵活控制 |
| 动态更新 | 支持后台实时更新 | 需要前端修改代码 |

## 注意事项

1. 组件会自动调用接口获取配置，无需手动传入图片和链接
2. 当后台未配置浮动导航时，组件会自动隐藏
3. 支持拖动和点击区分：短时间触摸为点击，长时间触摸为拖动
4. 组件自动适配安全区域，不会超出屏幕边界
5. 支持埋点统计，通过 ua_page 参数配置
6. 默认位置在屏幕右下角
7. `locateid` 为必填参数，决定了从哪个平台获取配置

## 相关组件

- [float-navi.md](float-navi.md) - 浮动导航组件
- [navbar.md](navbar.md) - 导航栏组件