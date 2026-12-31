import common from '../../utils/common'

export default {
  ...common,
  methods: {
    //跳转链接
    gotoPage(e) {
      if (e.currentTarget.dataset.url) {
        common.goRoutePage(e.currentTarget.dataset.url, e.currentTarget.dataset.type || 'navigateTo')
      }
    },
    tapProxy(e) {
      if (e.currentTarget.dataset.eventargs) {
        try {
          common.saAddEventArg(e.currentTarget.dataset.eventargs)
        } catch (ex) {}
      }
      var tap = e.currentTarget.dataset.tap
      this[tap].call(this, e)
    },
  },
}
