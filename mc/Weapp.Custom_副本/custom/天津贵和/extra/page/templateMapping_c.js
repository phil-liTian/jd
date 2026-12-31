/**
 * 天津贵和 配置中心自定义组件注册表
 *
 * 首页个人信息 / 活动轮播两组件以 template 定义迁入 extra/templates/tghTemplateList.wxml 后，
 * 由后台 pagejson 楼层驱动渲染：楼层 Name 与下列 key 一致时，
 * getData.js 按 `value + 'CCode'` 拼出模板名（tghHomeUserinfoCCode / tghHomeSwipCCode）。
 * key 不区分页面：同一 key 的组件配到首页或个人中心楼层均匹配生效，
 * 页面可用性由各页面 wxml import 模板 + json 注册组件决定（首页 views/home/index、
 * 个人中心 views/user/center 已同步接入），无需按页面重复注册 key。
 *
 * 约束：本文件会被 bin/wxa.js 以 node require 读取做 status/audit，
 * 必须保持纯 CommonJS 数据导出，不要 import 任何小程序侧模块。
 */
const templates = [
  {
    key: '天津贵和-小程序-首页-个人信息',
    value: 'tghHomeUserinfo',
    convert: function (data) {
      return data
    },
  },
  {
    key: '天津贵和-小程序-首页-活动轮播',
    value: 'tghHomeSwip',
    convert: function (data) {
      return data
    },
  },
]

module.exports = { templates }
