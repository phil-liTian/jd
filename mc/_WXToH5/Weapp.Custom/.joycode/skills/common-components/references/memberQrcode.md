# memberQrcode 会员二维码组件

> **扩展组件路径**: `custom/定制通用文件夹/extraComponents/memberQrcode`

会员二维码展示组件，用于显示会员码、二维码等信息。

## 基本用法

### 1. 引入组件

```json
{
  "usingComponents": {
    "memberQrcode": "/custom/定制通用文件夹/extraComponents/memberQrcode/index"
  }
}
```

### 2. 使用组件

```xml
<memberQrcode qrcodeUrl="{{qrcodeUrl}}"></memberQrcode>
```

### 3. 数据传递

```javascript
Page({
  data: {
    qrcodeUrl: 'https://example.com/qrcode.png'
  }
})
```

## 属性说明

| 属性 | 类型 | 默认值 | 必填 | 说明 |
|-----|------|--------|------|------|
| qrcodeUrl | String | 无 | 是 | 二维码图片地址 |

## 使用示例

### 基础用法

```xml
<memberQrcode qrcodeUrl="{{qrcodeUrl}}"></memberQrcode>
```

```javascript
Page({
  data: {
    qrcodeUrl: 'https://res.mallcoo.net/qrcode/member_123.png'
  },
  
  onLoad() {
    this.loadMemberQrcode()
  },
  
  async loadMemberQrcode() {
    const res = await common.invokeAPI('getMemberQrcode', {})
    this.setData({ qrcodeUrl: res.data.qrcodeUrl })
  }
})
```

### 动态更新

```xml
<memberQrcode qrcodeUrl="{{qrcodeUrl}}"></memberQrcode>
<button bindtap="refreshQrcode">刷新二维码</button>
```

```javascript
Page({
  data: {
    qrcodeUrl: ''
  },
  
  onLoad() {
    this.loadMemberQrcode()
  },
  
  async loadMemberQrcode() {
    try {
      const res = await common.invokeAPI('getMemberQrcode', {})
      this.setData({ qrcodeUrl: res.data.qrcodeUrl })
    } catch (error) {
      common.showToast('加载失败', 'none')
    }
  },
  
  refreshQrcode() {
    this.loadMemberQrcode()
  }
})
```

### 结合弹窗使用

```xml
<mc-popup isShow="{{showQrcode}}" title="会员码">
  <view slot="content">
    <memberQrcode qrcodeUrl="{{qrcodeUrl}}"></memberQrcode>
    <view class="tip">请向收银员出示此二维码</view>
  </view>
</mc-popup>
```

```javascript
Page({
  data: {
    showQrcode: false,
    qrcodeUrl: ''
  },
  
  showMemberQrcode() {
    this.loadMemberQrcode()
    this.setData({ showQrcode: true })
  },
  
  async loadMemberQrcode() {
    const res = await common.invokeAPI('getMemberQrcode', {})
    this.setData({ qrcodeUrl: res.data.qrcodeUrl })
  }
})
```

## 注意事项

1. 二维码图片地址需要通过接口获取
2. 二维码可能有时效性，需要定期刷新
3. 组件样式简洁，适合在弹窗或卡片中使用
4. 建议结合 `mc-popup` 组件使用，提供更好的用户体验

## 相关组件

- [popup.md](popup.md) - 通用弹窗组件
- [image.md](image.md) - 增强图片组件