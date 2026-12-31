import master from '../../../../utils/app/master'
import common from '../../../../utils/common'
import getDataByTemplate from '../../../../extra/extraUtils/getDataByTemplate2'
import {getMall, receiveOwnerReward} from '../apis/index'
import {getPageUrl} from '../../../../extra/extraUtils/extraUtils'

Page(master.build({
  data: {
    ...getPageUrl([
      {pre:'custom', next: 'ownerCertification/giftResult', name: 'giftResult'},
      {pre:'custom', next: 'ownerCertification/giftReceived', name: 'giftReceived'},
    ]),
  },
  onLoad () {
    this.setData({
      isToActivityPage: this.options.isToActivityPage,
    })
    if(this.options.isToActivityPage === '1') {
      
      getDataByTemplate('ownerCertificationConfig', 'pageConfig', []).then(res => {
        const item = res.list[0] || {}
        common.goRoutePage(item.url, 'redirectTo')
      })
      return 
    }
    this.getMall()
  },
  getMall () {
    getMall().then(res => {
      this.setData({
        mallConfig: res.d,
      })
    })
  },
  receiveOwnerReward () {
    if(this.data.loading) {
      return
    }
    this.data.loading = true
    receiveOwnerReward({
      RoomId: this.options.roomId,
    }).then(res => {
      this.data.loading = false
      if(res.d.bizCode === 1) {
        common.goRoutePage(this.data.giftResultUrl, 'redirectTo')
      } else if(res.d.bizCode === 10002) {
        common.goRoutePage(this.data.giftReceivedUrl,'redirectTo')
      }else{
        common.showToast(res.d.msg)
      }
    }).catch(() => {
    
      this.data.loading = false
    })
  },
}))
