/**
 * 后台组件定义名 → 模板名映射。
 *
 * - key   必须与 mp-mcp 注册的组件定义 name、extra/apis/homeConfig.js 的 HOME_KEYS 三处完全一致
 * - value 不带 CCode 后缀（getData.js 会自行拼接），对应 extra/template/{value}CCode.wxml
 * - convert 透传即可，配置解析统一放在各组件 attached 里走 homeConfig.js
 */
module.exports = {
  templates: [
    {
      key: '香港置地-小程序-首页-Banner组件',
      value: 'wbcHomeBanner',
      convert: function (data) {
        return data
      },
    },
    {
      key: '香港置地-小程序-首页-卡片Banner组件',
      value: 'wbcHomeCardBanner',
      convert: function (data) {
        return data
      },
    },
    {
      key: '香港置地-小程序-首页-固底组件',
      value: 'wbcHomeTabbar',
      convert: function (data) {
        return data
      },
    },
    {
      key: '香港置地-小程序-首页-用户信息组件',
      value: 'wbcHomeUserInfo',
      convert: function (data) {
        return data
      },
    },
    {
      key: '香港置地-小程序-首页-快捷功能组件',
      value: 'wbcHomeQuickEntry',
      convert: function (data) {
        return data
      },
    },
    {
      key: '香港置地-小程序-首页-近期热门组件',
      value: 'wbcHomeHotContent',
      convert: function (data) {
        return data
      },
    },
    {
      key: '香港置地-小程序-首页-新店推荐组件',
      value: 'wbcHomeNewStore',
      convert: function (data) {
        return data
      },
    },
    {
      key: '香港置地-小程序-首页-精彩西岸组件',
      value: 'wbcHomeWestBund',
      convert: function (data) {
        return data
      },
    },
    {
      key: '香港置地-小程序-首页-探索更多组件',
      value: 'wbcHomeExplore',
      convert: function (data) {
        return data
      },
    },
    {
      key: '香港置地-小程序-首页-关注更多组件',
      value: 'wbcHomeFollow',
      convert: function (data) {
        return data
      },
    },
    /* ───── 个人中心（usedForType=2，配置走 hklandcenterconfig）───── */
    {
      key: '香港置地-小程序-个人中心-会员信息组件',
      value: 'wbcCenterMemberInfo',
      convert: function (data) {
        return data
      },
    },
    {
      key: '香港置地-小程序-个人中心-会员服务组件',
      value: 'wbcCenterService',
      convert: function (data) {
        return data
      },
    }
  ],
}
