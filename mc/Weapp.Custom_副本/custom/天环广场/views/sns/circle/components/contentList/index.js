import commonBehavior from '../../../../../extra/components/commonBehavior'
Component({
  behaviors: [commonBehavior],
  properties: {
    topicList: {
      type: Array,
    },
    contentList: {
      type: Array,
    },
  },
  ready() {
    const { domain, mallId } = getApp().globalData
    const snsBaseUrl = `${domain}a/custom/${mallId}`
    this.setData({
      listUrl: `${snsBaseUrl}/circle/list`,
      contentUrl: `${snsBaseUrl}/topic/aha?ID=`,
      topicUrl: `${snsBaseUrl}/topic/index?TopicID=`,
    })
  },
  data: {},
  methods: {},
})
