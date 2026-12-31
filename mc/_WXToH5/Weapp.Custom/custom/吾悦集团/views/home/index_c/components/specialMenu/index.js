import commonBehavior from '../../../../../extra/components/commonBehavior'
import { getHomeConfig } from '../../../../../extra/apis/home/index'

Component({
  behaviors: [commonBehavior],

  /**
   * 组件的初始数据
   */
  data: {},
  /**
   * 组件的方法列表
   */
  ready () {
    getHomeConfig().then(res => {
      if(res?.d) {
        this.initData(res.d)
      }
    })
  },
  methods: {
    initData (componentsDataList) {
      const [bgItem,...rest] = componentsDataList?.find(n => n.type === 12)?.photoList || [{},{},{},{}]
      this.setData({
        bgItem,
        photoList: rest,
      })

    },
  },
})
