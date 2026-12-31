# huiju-welcome 组件

荟聚首页欢迎语组件，展示用户信息、新店入驻、快讯、活动四个区块。

---

## 接口

**地址：** `POST https://m-t.mallcoo.cn/api/assistant2/mini/huiju/home/carousel`

**入参：**
```json
{ "mallId": 808 }
```

> `mallId` 当前 demo 阶段写死为 808，后续迁移时改为从外部传入。

**出参关键字段：**

| 字段路径 | 说明 |
|---|---|
| `data.userInfo.nickName` | 用户昵称 |
| `data.userInfo.bonus` | 积分 |
| `data.userInfo.cardTitle` | 会员卡等级名称 |
| `data.welcome` | 欢迎语文案 |
| `data.newArrivals.list[]` | 新店入驻列表 |
| `data.newArrivals.list[].merchantName` | 商户名称 |
| `data.newArrivals.list[].logo` | 商户 logo |
| `data.newArrivals.list[].floor` | 楼层名称 |
| `data.newArrivals.list[].doorNo` | 门牌号 |
| `data.news.list[]` | 快讯列表 |
| `data.news.list[].photo` | 封面图 |
| `data.news.list[].title` | 标题 |
| `data.news.list[].publishTime` | 发布时间 |
| `data.activities.list[]` | 活动列表 |
| `data.activities.list[].photo` | 活动封面图 |
| `data.activities.list[].name` | 活动名称 |
| `data.activities.list[].startTime` | 开始时间 |
| `data.activities.list[].endTime` | 结束时间 |

---

## 使用方式

在页面 `json` 中注册：

```json
{
  "usingComponents": {
    "huiju-welcome": "/components/huiju-welcome/huiju-welcome"
  }
}
```

在 wxml 中使用：

```xml
<huiju-welcome
  bindmemberTap="onMemberTap"
  bindstoreMoreTap="onStoreMoreTap"
  bindnewsMoreTap="onNewsMoreTap"
  bindactivityMoreTap="onActivityMoreTap"
  bindinviteTap="onInviteTap"
/>
```

组件挂载后自动发起请求，无需外部传入数据。

---

## Properties（装饰图片）

以下 property 均为静态装饰图片，有默认值，通常不需要外部传入：

| Property | 说明 |
|---|---|
| `cardBg` | 用户信息卡背景 |
| `avatarImg` | 头像占位图 |
| `pointsIcon` | 积分图标 |
| `memberCardIcon` | 会员卡图标 |
| `store` | 新店入驻卡装饰图集合（bgLayer1/2、pinIcon、headerBg 系列、quoteLeft/Right、arrowIcon、locationIcon） |
| `news` | 快讯卡装饰图集合（bgLayer1/2、pinIcon、headerBg 系列、headerStroke、titleIcon1/2、arrowIcon、dateIcon） |
| `activity` | 活动卡装饰图集合（bgLayer1/2、headerBg 系列、headerDynamic、titleIcon1/2、arrowIcon、dateIcon） |

---

## 对外事件

| 事件名 | 触发时机 |
|---|---|
| `memberTap` | 点击会员等级标签 |
| `storeMoreTap` | 点击新店入驻"更多"按钮 |
| `newsMoreTap` | 点击快讯"更多"按钮 |
| `activityMoreTap` | 点击活动"更多"按钮 |
| `inviteTap` | 点击底部"邀请成为联名会员"横幅 |
