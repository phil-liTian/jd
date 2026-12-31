import commonBehavior from '../commonBehavior'
import getDataByTemplate from '../../extraUtils/getDataByTemplate2'
import {getGiftInfoList} from '../../apis/gift'
Component({
  behaviors: [commonBehavior],
  properties: {

  },

  data: {
    list: [],
    ...(function () {
      const {domain, mallId} = getApp().globalData
      return {
        giftDetailUrl: `${domain}a/gift/${mallId}/detail?gid=`,
      }
    })(),
  },
  ready () {
    this.getData()
    this.getMoreUrl()
  },
  methods: {
    getMoreUrl () {
      getDataByTemplate( 'homeComponents', '全部链接',  [], true).then(res => {
        const {list} = res
        this.setData({
          moreUrl: list.find(n => n.name==='积分兑礼')?.url,
        })
      })
    },
    getData () {
      getDataByTemplate( 'homeComponents', '积分兑礼',  ['id'], true).then(res => {
        const {list} = res
        this.getList(list[0]?.id)
      })
    },
    getList (id = 0) {
      getGiftInfoList({
        pi: 1,
        ps: 6,
        cid: id ,
      }).then(res => {
        this.setData({
          list: res.d || [],
        })
      })
    },
  },
})
