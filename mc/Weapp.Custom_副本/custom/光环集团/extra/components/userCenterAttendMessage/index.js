import commonBehavior from '../commonBehavior'
import { getPageUrl } from '../../extraUtils/extraUtils'
import { getInviteRecord, isCheckOwner } from '../../apis/customv3'

Component({
  behaviors: [commonBehavior],
  properties: {
    isLogin: {
      type: Boolean,
    },
  },
  observers: {
    isLogin (value) {
      if(value) {
        this.getInviteRecord()
        this.isCheckOwner()
      }
    },
  },
  data: {
    isOwner: false,
    ...getPageUrl([
      { pre: 'custom', next: 'ownerCertificationRecord', name: 'ownerCertificationRecord'},
    ]),
  },
  methods: {
    getInviteRecord () {
      getInviteRecord().then(res => {
        if (res.d.bizCode !== 1) {
          return
        }
        const { totalCount } = res.d.data
        this.setData({
          inviteCount: totalCount,
          remainder: 2 - totalCount,
        })
      })
    },
    isCheckOwner () {
      isCheckOwner().then(res => {
        if (res.d.bizCode !== 1) {
          return
        }
        this.setData({
          isOwner: res.d.data,
        })
      })
    },
  },
  
})