import commonBehavior from '../commonBehavior'
import { getHomeComponentConfig } from '../../apis/home'
Component({
  behaviors: [commonBehavior],
  /**
   * 组件的属性列表
   */
  properties: {},
  data: {
    autoplay: true,
    list: [],
    swiperList: [],
    swiperIndex: 0,
    categoryIndex: 0,
    swiperCurrent: 0,
  },
  ready() {
    this.getHomeComponentConfig()
  },
  methods: {
    getHomeComponentConfig() {
      getHomeComponentConfig().then(res => {
        if (res.d.data) {
          const list = res.d.data.combinedBanners || []
          this.setData({
            list: list,
            swiperList: list?.reduce((result, n, i) => {
              /* 扁平化并赋予第几个 */
              return [...result, ...n.banners?.map(m => ({ ...m, categoryIndex: i }))]
            }, []),
          })
        }
      })
    },
    changeCategory(e) {
      const { index } = e.currentTarget.dataset
      const { list } = this.data
      const nextCateSwiperIndex = list?.filter((n, i) => i < index)?.reduce((result, n) => result + (n?.banners.length || 0), 0)
      this.setData({
        categoryIndex: index,
        swiperCurrent: nextCateSwiperIndex,
      })
    },
    changeSwiperIndex(e) {
      const { type } = e.currentTarget.dataset
      const swiperIndex = this.data.swiperIndex + (type === 'left' ? -1 : 1) * 1
      this.setData({
        swiperIndex: swiperIndex,
        swiperCurrent: swiperIndex,
      })
    },
    swiperChange(e) {
      const { current } = e.detail
      this.setData({
        categoryIndex: this.data.swiperList[current]?.categoryIndex,
        swiperIndex: current,
      })
    },
  },
})
