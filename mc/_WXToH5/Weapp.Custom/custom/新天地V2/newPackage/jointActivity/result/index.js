import master from '../../../utils/app/master'
import {getMallCard } from '../../../extra/apis/user/index'
import {getPageUrl} from '../../../extra/extraUtils/extraUtils'
Page(master.build({
  data: {
    ...getPageUrl([
      {pre: 'custom', next: 'xtd/Rights', name: 'right'},
      {pre: 'home', next: '', name: 'home'},
      {pre: 'coupon', next: '', name: 'coupon'},
      {pre: 'custom', next: 'jointActivity/index?activityId=', name: 'activityIndex'},
    ]),
  },
  getMallCard () {
    getMallCard().then(res => {
      this.setData({
        userInfo: res.d,
      })
    })
  },
  onLoad () {
    const {type,errorTitle,errorTips,successCardTitle,errorType, activityId} = this.options
    this.setData({
      type,
      errorTitle: decodeURIComponent(errorTitle || ''),
      errorTips: decodeURIComponent(errorTips || ''),
      successCardTitle: decodeURIComponent(successCardTitle || ''),
      errorType,
      activityId,
    })
    this.getMallCard()
  },
}))
