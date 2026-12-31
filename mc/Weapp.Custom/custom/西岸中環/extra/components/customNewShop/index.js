import commonBehavior from '../commonBehavior'
import getDataByTemplate from '../../extraUtils/getDataByTemplate2'

Component({
  behaviors: [commonBehavior],
  properties: {
    autoplay: {
      type: Boolean,
      value: true
    },
    interval: {
      type: Number,
      value: 3000
    },
    duration: {
      type: Number,
      value: 500
    },
    circular: {
      type: Boolean,
      value: true
    }
  },

  data: {
    list: [],
    moreUrl: '',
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
          moreUrl: list.find(n => n.name==='新店')?.url,
        })
      })
    },
    getData () {
      getDataByTemplate( 'homeComponents', '新店',  ['photo', 'tag'], true).then(res => {
        const {list} = res
        this.setData({
          list,
        })
      })
    },
  },
})
