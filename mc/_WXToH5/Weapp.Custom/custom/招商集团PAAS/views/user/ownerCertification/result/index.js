import master from '../../../../utils/app/master'
import {getPageUrl, goBack} from '../../../../extra/extraUtils/extraUtils'
import {getMallCard } from '../../../../extra/apis/user/index'
Page(master.build({
  data: {
    ...getPageUrl([
      {pre: 'custom', next: 'xtd/Rights', name: 'right'},
      {pre: 'home', next: '', name: 'home'},
      {pre: 'coupon', next: '', name: 'coupon'},
    ]),
  },
  onLoad () {
    const {type,cardTitle,errorTitle,errorTips,successCardTitle,errorType, activityId} = this.options
    this.setData({
      type,
      errorTitle: decodeURIComponent(errorTitle || ''),
      errorTips: decodeURIComponent(errorTips || ''),
      successCardTitle: decodeURIComponent(successCardTitle || ''),
      errorType,
      activityId,
      cardTitle,
    })
    this.getMallCard()
  },
  getMallCard () {
    getMallCard({
    }).then(res => {
      this.setData({
        userInfo: res.d,
      })
    })
  },
  goBack () {
    goBack()
  },
}))
