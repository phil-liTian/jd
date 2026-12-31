import commonBehavior from '../../../../../extra/components/commonBehavior'
Component({
  behaviors: [commonBehavior],
  properties: {
    title: {
      type: String,
    },
    subTitle: {
      type: String,
    },
    moreText: {
      type: String,
      value: '查看全部',
    },
    moreUrl: {
      type: String,
    },
    noMore: {
      type: Boolean,
      value: false,
    },
    subTitleType: {
      type: String,
    },
  },
  data: {},
  methods: {
    toMore(e) {
      this.gotoPage(e)
      this.triggerEvent('toMore', {
        url: e.currentTarget.dataset.url,
      })
    },
  },
})
