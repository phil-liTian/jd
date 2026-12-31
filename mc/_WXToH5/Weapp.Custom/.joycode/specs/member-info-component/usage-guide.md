# 会员信息组件使用说明

## 组件信息
- **组件名称**: userCenterMemberInfo
- **组件路径**: `/extra/components/userCenterMemberInfo/index`
- **适用页面**: 个人中心页面

## 文件结构

```
custom/龙凤PRSCO/
├── extra/components/userCenterMemberInfo/
│   ├── index.js          # 组件逻辑
│   ├── index.json        # 组件配置
│   ├── index.wxml        # 组件模板
│   └── index.wxss        # 组件样式
└── views/user/center_c/
    ├── center.js         # 个人中心页面逻辑
    ├── center.json       # 个人中心页面配置
    ├── center.wxml       # 个人中心页面模板
    └── center.scss       # 个人中心页面样式
```

## 使用方法

### 1. 在页面JSON中引入组件

```json
{
  "usingComponents": {
    "user-center-member-info": "/extra/components/userCenterMemberInfo/index"
  }
}
```

### 2. 在页面WXML中使用组件

```xml
<user-center-member-info type="center"></user-center-member-info>
```

### 3. 组件属性

| 属性名 | 类型 | 默认值 | 说明 |
|--------|------|--------|------|
| type | String | 'user' | 页面类型: 'user' 或 'center' |

## 组件功能

### 1. 会员信息展示
- 会员卡号
- 会员等级
- 会员头像
- 会员码

### 2. 数据统计
- 当前积分
- 优惠券数量
- 未读消息数

### 3. 升级信息
- 当前累计消费
- 升级所需消费
- Canvas进度条展示

### 4. 交互功能
- 点击头像跳转会员资料
- 点击会员码触发事件
- 点击积分跳转积分明细
- 点击优惠券跳转优惠券列表
- 点击消息跳转消息列表
- 点击升等级跳转升级攻略

## 页面路由

个人中心页面路由配置:
```javascript
{
  rule: 'mallcoo.cn/a/user/\\d*/center',
  path: '/views/user/center_c/center',
  auth: false,
}
```

## 注意事项

1. 组件会自动检查登录状态
2. 未登录时会显示"注册/登录"按钮
3. 所有跳转都会先检查登录状态
4. Canvas进度条使用type="2d"的新API
5. 样式采用1px=1rpx规范

## 测试清单

详细测试清单请查看: [test-checklist.md](./test-checklist.md)