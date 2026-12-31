import commonBehavior from '../commonBehavior'
import { getProductList } from '../../apis/shopping/index'
import { getBestTradingList } from '../../apis/fashionTrade'
import common from '../../../utils/common'
Component({
  behaviors: [commonBehavior],
  /**
   * 组件的属性列表
   */
  properties: {
    componentData: {
      type: Object,
      value: {},
    },
    listType: {
      type: String,
      value: '',
    },
  },
  data: {
    list: [],
  },
  ready() {
    const { domain, mallId } = getApp().globalData
    const { listType } = this.properties
    this.setData({
      moreUrl: String(listType) === 'cpjh' ? `${domain}a/shopping/${mallId}/Product/List` : `${domain}a/custom/${mallId}/fashion/index`,
    })
    String(listType) === 'cpjh' ? this.getListShoping() : this.getListCp()
  },

  /**
     * 组件的初始数据
    data: {

    },

    /**
     * 组件的方法列表
     */
  methods: {
    getListCp() {
      getBestTradingList({
        pageIndex: 1,
        pageSize: 2,
      }).then(res => {
        if (res?.d?.data) {
          const data = res.d.data?.data || []
          const { domain, mallId } = getApp().globalData
          this.setData({
            list: data?.map(n => {
              const { title: name, price, image } = n
              return {
                photo: common.formatImgUrl(image, 165 * 2, 165 * 2, 1, 80, 'jpg'),
                name,
                price,
                url: `${domain}a/custom/${mallId}/fashion/detail?ID=${n.id}`,
              }
            }),
          })
        }
      })
    },
    getListShoping() {
      getProductList({
        pi: 1,
        ps: 2,
      }).then(res => {
        if (!res.d) {
          return
        }
        const { domain, mallId } = getApp().globalData
        this.setData({
          list:
            res.d?.ProducList?.map(n => {
              let { PhotoDefault: url, Name: name, Bonus: bonus, Price: price, ID } = n
              const urlold = 'i1.mallcoo.cn/'
              if (!common.isNullOrEmpty(url) && url.indexOf(urlold) !== -1) {
                url = url.substring(url.indexOf(urlold) + urlold.length)
              }
              return {
                photo: common.formatImgUrl(url, 165 * 2, 165 * 2, 1, 80, 'jpg'),
                name,
                bonus,
                price,
                url: `${domain}a/shopping/${mallId}/Product/detail?id=${ID}&title=${name}`,
              }
            }) || [],
        })
      })
    },
  },
})
