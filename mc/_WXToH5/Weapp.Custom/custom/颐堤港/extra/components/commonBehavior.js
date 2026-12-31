import common from '../../utils/common'
import { requestSubscribeMessage } from '../../utils/page/msgTemplate.js'
export default Behavior({
  ...common,
  methods: {
    loop () {},
    // 跳转链接
    gotoPage (e) {
      const { url } = e.currentTarget.dataset
      if (url) {
        common.goRoutePage(url, e.currentTarget.dataset.type || 'navigateTo')
      }
    },
    tapProxy (e) {
      if (e.currentTarget.dataset) {
        let { eventarg, eventargs, msgkey, tap } = e.currentTarget.dataset
        // 动作埋点
        if (!!eventarg || !!eventargs) {
          try {
            common.saAddEventArg(e.currentTarget.dataset)
          } catch (ex) { }
        }
        // 消息订阅
        if (!!msgkey) {
          try {
            requestSubscribeMessage(e, this)
          } catch (ex) { }
        }
        this[tap]?.call(this, e)
      }
    },
  },
})
