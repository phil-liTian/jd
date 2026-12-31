import commonBehavior from '../commonBehavior'
import {getGiftInfoList} from '../../apis/gift'
Component({
  behaviors: [commonBehavior],
  properties: {

  },
  data: {
    list: [],
    jifen: getApp().globalData.jifen,

  },
  methods: {
    getList () {
      getGiftInfoList({
        pi: 1,
        ps: 9,
        cid: 0,
        bs: '',
      }).then(res => {
        if(res.d) {
          this.setData({
            list: res.d,
          })
        }
      })
    },
  },
  ready () {
    this.getList()
    const {domain,mallId} = getApp().globalData
    this.setData({
      giftDetailUrl: `${domain}a/gift/${mallId}/detail?gid=`,
    })
  },
})
