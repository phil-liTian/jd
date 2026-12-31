/*
 * @Author: your name
 * @Date: 2022-01-24 15:45:49
 * @LastEditTime: 2022-01-27 11:27:06
 * @LastEditors: Please set LastEditors
 * @Description: 打开koroFileHeader查看配置 进行设置: https://github.com/OBKoro1/koro1FileHeader/wiki/%E9%85%8D%E7%BD%AE
 * @FilePath: \Weapp.Custom\custom\吾悦月租车\extra\components\common.js
 */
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
      if (e.currentTarget.dataset) {
        //动作埋点
        if (e.currentTarget.dataset.eventarg) {
          try {
            common.saAddEventArg(e.currentTarget.dataset)
          } catch (ex) {
            console.log(ex)
          }
        }
        var tap = e.currentTarget.dataset.tap || 'gotoPage'
        this[tap].call(this, e)
      }
    },
  },
}
