import commonBehavior from '../commonBehavior'
import {getMemberTagByUserID} from '../../apis/user'
import getDataByTemplate from '../../extraUtils/getDataByTemplate2'
import tagFilter from '../../extraUtils/tagFilter'
Component({
  behaviors: [commonBehavior],
  properties: {
    hasGetLoginStatus: {
      type: Boolean,
    },
    list: {
      type: Array,
      value: [],
    },
    
  },
  observers: {
    hasGetLoginStatus (){
      this.getData()
    },
  },
  data: {
    current: 0,
    ...(function () {
      const {statusBarHeight} = getApp().globalData
      return {
        navigationBarHeight: statusBarHeight + 44,
      }
    })(),
  },
  methods: {
    getData () {
      Promise.all([getDataByTemplate( 'homeComponents', 'Banner',  ['photo', 'tag'],  true), getMemberTagByUserID()]).then(([res, tagRes]) => {
        this.setData({
          list: tagFilter(tagRes, res.list),
        })
      })
    },
    changeHandler (e) {
      this.setData({
        current: e.detail.current,
      })
    },
    changeIndex ({currentTarget: {dataset: {type}}}) {
      const num = type === 'plus' ? 1: -1
      this.setData({
        current: this.data.current + num,
      })
      console.log('%c ===>', 'font-size:20px;color:#5c5c;', this.data.current,type)
    },
  },
})
