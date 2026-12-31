import master from '../../../utils/app/master'
import common from '../../../utils/common'
import {getMallExtentionConfig} from '../../../extra/apis/common'

Page(master.build({
  data: {
    mallList: [],
  },
  onLoad () {
    getMallExtentionConfig({
      ConfigKey: 'ltSwitchMallList',
      MallID: 10778,
    }).then(res => {
      this.setData({
        mallList: JSON.parse(res.d.ConfigValue),
      })
    })
  },
  switchMall ({ currentTarget: { dataset: { item } } }) {
    const { mallId } = item
    const {domain} = getApp().globalData
    const {ltToken, activityId} = this.options
    const url = `${domain}a/custom/${mallId}/jointActivity/upLevel?ltToken=${ltToken}&activityId=${activityId}`
    getApp().setMallId(mallId)
    common.setCookie('selectMallId', mallId)
    common.switchMall(() => {
      common.goRoutePage(url,'redirectTo')
    }, url)
  },
}))
