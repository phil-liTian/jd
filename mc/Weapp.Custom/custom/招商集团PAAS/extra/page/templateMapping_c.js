// 招商集团PAAS 定制模板映射
// 用途: 为首页「新建模板」(PageItemList 含 PageAsse==998 标识) 启用新版 8 组件白名单渲染。
// initPageData.js 会 try-require 本文件, 失败则空数组兜底, 不影响标准流程。
module.exports = {
  templates: [
    {
      key: 998,
      value: 'newHome',
      convert: function (data) {
        return data
      },
    },
  ],
}
