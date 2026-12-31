import commonBehavior from '../commonBehavior'
import {getPageUrl, getPageObj} from '../../extraUtils/extraUtils'

Component({
  behaviors: [commonBehavior],
  properties: {
    userInfo: {
      type: Object,
    },
    message: {
      type: String,
    },
  },
  observers: {
    userInfo (value){
      this.setData({
        errorMsg: value?.SyncMsg?.replace(/code:\d,message:/, ''),
      })
    },
  },
  ready () {
    this.setData({
      pageUrl: encodeURIComponent(getPageObj(0).pageUrl),
    })
  },
  data: {
    ...getPageUrl([
     {
        pre: 'user',
        next: 'obc?redirectUrl=',
        name: 'obc',
      },
    ]),
    couponCount: 0,
  },
  methods: {
    getUserAndMallCard () {
      this.triggerEvent('getUserAndMallCard')
    },
  },
})
