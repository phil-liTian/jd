# 组件快速参考

常用组件的快速查阅手册,包含引入方式、核心属性和基本用法。

## 基础组件

### mc-dialog 对话框

```json
// 引入
"mc-dialog": "/components/mc-dialog/mc-dialog"
```

```xml
<!-- 使用 -->
<mc-dialog isShow="{{show}}" content="{{content}}" bind:HandleConfirm="confirm">
  对话框内容
</mc-dialog>
```

```javascript
// 配置
content: {
  tit: '标题',
  cancleBtn: '取消',
  confirmBtn: '确认'
}
```

### mc-loading 加载提示

```json
// 引入
"mc-loading": "/components/mc-loading/mc-loading"
```

```xml
<!-- 使用 -->
<mc-loading show="{{loading}}"></mc-loading>
```

### mc-empty 空状态

```json
// 引入
"mc-empty": "/components/mc-empty/mc-empty"
```

```xml
<!-- 使用 -->
<mc-empty text="暂无数据" marginTop="100"></mc-empty>
```

## 表单组件

### mc-search 搜索框

```json
// 引入
"mc-search": "/components/mc-search/mc-search"
```

```xml
<!-- 使用 -->
<mc-search 
  placeholder="搜索" 
  value="{{keyword}}"
  bind:search="handleSearch"
  bind:input="handleInput"
></mc-search>
```

### mc-delinput 带删除按钮输入框

```json
// 引入
"mc-delinput": "/components/mc-delinput/mc-delinput"
```

```xml
<!-- 使用 -->
<mc-delinput 
  placeholder="请输入" 
  value="{{inputValue}}"
  bind:input="handleInput"
></mc-delinput>
```

### mc-uploadImg 图片上传

```json
// 引入
"mc-uploadImg": "/components/mc-uploadImg/mc-uploadImg"
```

```xml
<!-- 使用 -->
<mc-uploadImg 
  count="3" 
  list="{{imgList}}"
  bind:upload="handleUpload"
  bind:delete="handleDelete"
></mc-uploadImg>
```

## 导航组件

### mc-navbar 导航栏

```json
// 引入
"mc-navbar": "/components/mc-navbar/mc-navbar"
```

```xml
<!-- 使用 -->
<mc-navbar 
  title="页面标题" 
  background="#fff"
  showBack="{{true}}"
  bind:back="handleBack"
></mc-navbar>
```

## 展示组件

### mc-swiper 轮播图

```json
// 引入
"mc-swiper": "/components/mc-swiper/mc-swiper"
```

```xml
<!-- 使用 -->
<mc-swiper 
  list="{{bannerList}}"
  indicator-dots="{{true}}"
  autoplay="{{true}}"
></mc-swiper>
```

### mc-countdown 倒计时

```json
// 引入
"mc-countdown": "/components/mc-countdown/mc-countdown"
```

```xml
<!-- 使用 -->
<mc-countdown 
  endTime="{{endTime}}"
  format="dd天hh:mm:ss"
  bind:end="handleEnd"
></mc-countdown>
```

## 扩展组件 ⭐

> **推荐优先使用扩展组件，功能更完善、维护更及时**

### mc-popup 通用弹窗

```json
// 引入
"mc-popup": "/custom/定制通用文件夹/extraComponents/mc-popup/index"
```

```xml
<!-- 使用 -->
<mc-popup 
  isShow="{{show}}" 
  title="弹窗标题"
  bind:close="handleClose"
>
  <view slot="content">弹窗内容</view>
</mc-popup>
```

### mc-image 增强图片组件

```json
// 引入
"mc-image": "/custom/定制通用文件夹/extra/components/mc-image/index"
```

```xml
<!-- 使用 -->
<mc-image 
  src="{{imgUrl}}"
  mode="aspectFill"
  height="200rpx"
></mc-image>
```

### mc-confirm 增强确认框

```json
// 引入
"mc-confirm": "/custom/定制通用文件夹/extra/components/mc-confirm/mc-confirm"
```

```xml
<!-- 使用 -->
<mc-confirm 
  isShow="{{show}}" 
  title="提示"
  content="确认删除吗?"
  bind:confirm="handleConfirm"
  bind:cancel="handleCancel"
></mc-confirm>
```

### memberQrcode 会员二维码

```json
// 引入
"memberQrcode": "/custom/定制通用文件夹/extraComponents/memberQrcode/index"
```

```xml
<!-- 使用 -->
<memberQrcode qrcodeUrl="{{qrcodeUrl}}"></memberQrcode>
```

## 使用建议

1. **按需引入**: 只在需要的页面引入组件,避免全局引入
2. **属性绑定**: 使用 `{{}}` 绑定动态数据,避免直接写字符串
3. **事件处理**: 使用 `bind:eventName` 语法绑定事件
4. **查阅文档**: 详细属性和事件请查看对应的 reference 文档