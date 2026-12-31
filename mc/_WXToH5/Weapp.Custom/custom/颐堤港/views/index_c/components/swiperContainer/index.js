import commonBehavior from '../../../../extra/components/commonBehavior'
Component({
  behaviors: [commonBehavior],
  options: {
    multipleSlots: true,
  },
  externalClasses: ['container-class', 'title-class', 'sub-title-class'],
  properties: {
    nextMargin: {
      type: String,
      value: '93rpx',
    },
    previousMargin: {
      type: String,
      value: '93rpx',
    },
    itemHeight: {
      type: String,
      value: '592',
    },
    list: {
      type: Array,
      value: [],
    },
    title: {
      type: String,
    },
    subTitle:{
      type: String,
    },
    imgUrl: {
      type: String,
    },
    primaryColor: {
      type: String,
      value: ' #173C3F',
    },
    moreUrl: {
      type: String,
      value: '',
    },
  },
  data: {},
  methods: {},
})
