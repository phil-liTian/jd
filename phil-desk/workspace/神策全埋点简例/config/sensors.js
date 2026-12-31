module.exports = {
  // 使用指定上报地址；关联标识沿用原埋点示例。
  serverUrl: 'https://bmp-m1-t.gxyylp.com/api/track/third/party/sensorsdata',
  // 演示用户唯一标识，接入真实登录后替换为稳定的用户 ID。
  userId: '1001067769',
  appName: '金刚图埋点示例',
  mallId: 10365,
  appId: '6a86bc4993f26a2d76aad6b0',
  // 页面路径不带开头的 /。参考定制小程序：详情页不自动采集浏览事件。
  autotrack_exclude_page: {
    pageShow: ['pages/business/index'],
    pageLeave: []
  },
  showLog: true
}
