/**
 * 颐堤港 配置中心自定义组件注册表
 *
 * 轮播与图文模板在首页 / 电商页 / 个人中心 / 自定义页面共用同一个组件，
 * 因此每类只注册一条。具体读哪套配置由组件的 position 参数决定：
 * 后台数据带 position 时以其为准，未带则由组件按当前页面路径自动识别。
 *
 * 约束：本文件会被 bin/wxa.js 以 node require 读取做 status/audit，
 * 必须保持纯 CommonJS 数据导出，不要 import 任何小程序侧模块。
 */
const templates = [
  {
    key: '颐堤港-小程序-首页-轮播组件',
    value: 'ydgCustomBanner',
    convert: function (data) {
      return data
    },
  },
  {
    key: '颐堤港-小程序-首页-图文模板',
    value: 'ydgCustomImgText',
    convert: function (data) {
      return data
    },
  },
]

module.exports = { templates }
