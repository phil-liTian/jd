const common = require('../../../utils/common.js')

Component({
  properties: {
    pageName:{
      type: String,
      value: 'center',
    },
    list: {
      type: Array,
      value: [],
    },
    activityImg: {
      type: String,
      value: '',
    },
    show3D: {
      type: Boolean,
      value: true,
    },
  },
  data: {
    // activityImg: '',
    cards: [{},{},{}],
    cards2: [], // 卡片数据，一个包含所有卡片对象的数组
    current_cursor: {},
    removed_cards: [], // 存放已经移除的卡片的索引数据，如果索引填充了其他卡片，需要将该索引移出
    transition: true, // 是否开启过渡动画
    circling: true, // 是否列表循环
    rotate_deg: 45, // 整个滑动过程旋转角度
    slide_duration: 200, // 手指离开屏幕后滑出界面时长，单位(ms)毫秒
    show_cards: 3, // 显示几张卡片
    thershold: 60, // 松手后滑出界面阈值，单位px
    scale_ratio: 0.07, // 下层卡片收缩力度
    up_height: 40, // 下层卡片下移高度，单位rpx
  },
  lifetimes: {
    attached () {
      setTimeout(() => {
        this.setData({
          cards: this.data.list,
        })
        this.generateCards()
      }, 100)
    },
    ready () {},
  },
  pageLifetimes: {},
  methods: {
    generateCards () {
      const cards = this.data.cards
      if (cards) {
        this.setData({
          current_cursor: cards.findIndex(item => item),
          removed_cards: [],
        })
      }
    },
    gotoPage (e) {
      const { url } = e.currentTarget.dataset
      common.goRoutePage(url)
    },
  },
})
