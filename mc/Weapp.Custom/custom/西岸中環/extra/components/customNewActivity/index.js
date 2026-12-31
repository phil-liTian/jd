import commonBehavior from '../commonBehavior'
import getDataByTemplate from '../../extraUtils/getDataByTemplate2'

Component({
  behaviors: [commonBehavior],
  properties: {

  },

  data: {
    list: [],
    ...(function () {
      return {
        current: 0,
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
          moreUrl: list.find(n => n.name==='最新活动')?.url,
        })
      })
    },
    getData () {
      getDataByTemplate( 'homeComponents', '最新活动',  [ 'subName', 'photo'], true).then(res => {
        const {list} = res
        this.setData({
          list,
        })
      })
    },
    changeHandler (e) {
      this.setData({
        current: e.detail.current,
      })
    },
  },
})
