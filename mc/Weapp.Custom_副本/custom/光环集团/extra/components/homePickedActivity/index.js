import common from '../../../utils/common.js'
import parseTemplate from '../../extraUtils/parseTemplate'
import {getModulesByName} from '../../../extra/apis/common'
Component({
  /**
   * 组件的属性列表
   */
  properties: {
  },
  /**
   * 组件的初始数据
   */
  data: {
    config: {
      width: 312,
      height: 500,
    },
    isLoaded: false,
    brandlist: [],
    brandIndex: 0,
    swiperList: [],
    shoplistUrl: `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/shop/list`,
  },
  pageLifetimes: {

  },
  ready () {
    this.getData()
  },
  /**
   * 组件的方法列表
   */
  methods: {
    // 获取品牌推荐数据
    getData () {
      getModulesByName({
        configNo: '205',
      }).then((res) => {
        if (res?.d) {
          let result = res?.d.data

          let config = result.find((item) => {
            return item.moduleId === 'activity'
          })

          let config2 = result.find((item) => {
            return item.moduleId === 'activityConfig'
          })

          let swiperList = config.elementList
          let isshowswiper = config.show

          // 处理精选活动列表数据
          swiperList = swiperList.map((item) => {
            return {
              url: common.formatImgUrl(item.property.module2ele0.value, null, null, 1, 100, '_raw'),
              linkurl: item?.linkConfig?.url,
            }
          })
          const swiperConfig = parseTemplate(config2?.elementList?.[0], ['width', 'title', 'height', 'titleColor', 'hasTitle'])
          this.setData({
            swiperList,
            isshowswiper,
            config: {
              titleColor: swiperConfig.titleColor,
              title: swiperConfig.title,
              hasTitle: swiperConfig.hasTitle === '1',
              width: +swiperConfig.width,
              height: +swiperConfig.height,
            },
          })
          this.tauchSwiper('swiperList')
        }
      })

    },

    // 跳转
    linktap (e) {
      let url = e.currentTarget.dataset.url
      common.goRoutePage(url)
    },

    acitemclick (e) {
      let url = e.currentTarget.dataset.url
      common.goRoutePage(url)
    },


    // 点击左边翻页
    clickleft () {
      let brandIndex = this.data.brandIndex
      let num = brandIndex - 1 >= 0 ? brandIndex - 1 : 0
      this.setData({
        brandIndex: num,
      })
    },
    clickright () {
      let brandIndex = this.data.brandIndex
      let num = brandIndex + 1 < this.data.brandlist.length ? (brandIndex + 1) : this.data.brandlist.length - 1
      this.setData({
        brandIndex: num,
      })
    },

    // 初始化tauchSwiper
    tauchSwiper (name) {
      let list = this.data[name]
      const mid = list.length % 2 ? Math.floor(list.length / 2) : list.length / 2
      for (let i = 0; i < list.length; i++) {
        // Math.abs(x) 函数返回指定数字 “x“ 的绝对值
        list[i].zIndex = mid - Math.abs(i - mid)
        list[i].mLeft = i - mid
      }
      this.setData({
        swiperList: list,
        isLoaded: true,
        midIndex: mid,
      })
    },
    // tauchSwiper触摸开始
    tauchStart (e) {
      this.setData({
        tauchStart: e.touches[0].pageX,
      })
    },
    // tauchSwiper计算方向
    tauchMove (e) {
      const distance = e.touches[0].pageX - this.data.tauchStart
      this.setData({
        direction: distance > 0 ? 'right' : 'left',
        distance,
      })
    },
    // tauchSwiper计算滚动
    tauchEnd (e) {
      let direction = this.data.direction
      const distance = Math.abs(this.data.distance)
      let list = this.data.swiperList
      this.data.distance = 0
      if (distance < 40) {
        return
      }
      if (direction == 'right') {
        let mLeft = list[0].mLeft
        let zIndex = list[0].zIndex
        for (let i = 1; i < list.length; i++) {
          list[i - 1].mLeft = list[i].mLeft
          list[i - 1].zIndex = list[i].zIndex
        }
        list[list.length - 1].mLeft = mLeft
        list[list.length - 1].zIndex = zIndex
        this.setData({
          swiperList: list,
        })
      } else {
        let mLeft = list[list.length - 1].mLeft
        let zIndex = list[list.length - 1].zIndex
        for (let i = list.length - 1; i > 0; i--) {
          list[i].mLeft = list[i - 1].mLeft
          list[i].zIndex = list[i - 1].zIndex
        }
        list[0].mLeft = mLeft
        list[0].zIndex = zIndex
        this.setData({
          swiperList: list,
        })
      }
    },
  },
})
