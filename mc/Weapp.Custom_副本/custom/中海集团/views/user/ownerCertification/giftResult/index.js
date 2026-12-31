import master from '../../../../utils/app/master'
import getDataByTemplate from '../../../../extra/extraUtils/getDataByTemplate2'
import {  goBack } from '../../../../extra/extraUtils/extraUtils'
Page(master.build({
  onLoad () {
    this.getReward()
  },
  goBack () {
    goBack()
  },
  getReward () {
    getDataByTemplate('ownerCertificationConfig', 'rewardList', ['subTitle', 'icon']).then(res => {
      this.setData({
        rewardList: res.list,
      })
    })
  },
}))
