import commonBehavior from '../../../../extra/components/commonBehavior'
import getDataByTemplate from '../../../../extra/extraUtils/getDataByTemplate2'

Component({
  behaviors: [commonBehavior],
  /**
   * 组件的属性列表
   */
  properties: {
    configKey: {
      type: String,
    }, configMainKey: {
      type: String,
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    adList: [],
  },
  ready () {
    this.getAds()
  },
  methods: {
    getAds () {
      getDataByTemplate(this.data.configMainKey || 'parkConfig',this.data.configKey, ['photo']).then((res) => {
        if(!res.show) {
          return
        }
        this.setData({
          adList: res.list || [],
        })
      })
    },
  },
})
