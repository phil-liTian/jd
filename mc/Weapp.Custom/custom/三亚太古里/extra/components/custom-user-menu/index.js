// 转发到页面，完整复用标准版跳转、埋点和 NEW 提示处理。
const methods = {}
const pageActions = ['tapProxy', 'setNewTip']

pageActions.forEach(action => {
  methods[action] = function (event) {
    const pages = getCurrentPages()
    const page = pages[pages.length - 1]
    if (page && typeof page[action] === 'function') {
      page[action](event)
    }
  }
})

Component({
  properties: {
    config: { type: Object, value: {} },
    ua_page: { type: String, value: '' },
    idx: { type: Number, value: 0 },
  },
  methods,
})
