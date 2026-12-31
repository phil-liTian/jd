import common from '../../../../utils/common.js'

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    userType: {
      type: String,
      default: '',
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    list: [],
    utype: '',
    urlData: {
      12317: {
        1: 'https://m.mallcoo.cn/v/home/custom/index?mid=12317&id=21431',
        2: 'https://m.mallcoo.cn/v/home/custom/index?mid=12317&id=21407',
        3: 'https://m.mallcoo.cn/v/home/custom/index?mid=12317&id=21386',
        4: 'https://m.mallcoo.cn/v/home/custom/index?mid=12317&id=21384',
        6: 'https://m.mallcoo.cn/v/home/custom/index?mid=12317&id=21429',
        7: 'https://m.mallcoo.cn/v/home/custom/index?mid=12317&id=21430',
      },
      12450: {
        1: 'https://m.mallcoo.cn/v/home/custom/index?mid=12450&id=21493',
        2: 'https://m.mallcoo.cn/v/home/custom/index?mid=12450&id=21489',
        3: 'https://m.mallcoo.cn/v/home/custom/index?mid=12450&id=21490',
        4: 'https://m.mallcoo.cn/v/home/custom/index?mid=12450&id=21248',
        6: 'https://m.mallcoo.cn/v/home/custom/index?mid=12450&id=21492',
        7: 'https://m.mallcoo.cn/v/home/custom/index?mid=12450&id=21491',
      },
    },
  },
  watch: {
    userType: {
      handler(newValue) {
        this.setData({
          utype: newValue,
        })
      },
      immediate: true,
    },
  }, created() {
    this.show()
  },
  methods: {
    show() {
      this.getMallExtentionConfig('hometemp1')
      setTimeout(() => {
        this.getMallExtentionConfig('hometemp2')
      }, 500)
    },
    handleURL(e) {
      const item = e.currentTarget.dataset.item
      if (item.FuncCode === 'hometemp1') {
        let ulrparamets = item.Url?.split('?')
        let url = `${getApp().globalData.domain}a/roles/${getApp().globalData.mallId}/productdetail/index?${ulrparamets[1]}`
        common.goRoutePage(url)
      } else {
        if (!!this.data.urlData[getApp().globalData.mallId] && !common.isNullOrEmpty(this.data.urlData[getApp().globalData.mallId][this.data.utype])) {
          common.goRoutePage(this.data.urlData[getApp().globalData.mallId][this.data.utype])
        } else {
          common.goRoutePage(item.Url)
        }
      }
    },
    getMallExtentionConfig(code) {
      let url = `${getApp().globalData.domain}api/custom/YDYun/GetFocusPhotos`
      common.invokeAPI(
        url,
        {
          MallID: getApp().globalData.mallId,
          Code: code,
        },
        {
          successCallback: res => {
            if (res?.m === 1 && res?.d?.length) {
              const result = res.d
              if (code === 'hometemp1') {
                result[0].Photo = common.formatImgUrl(result[0].Photo, 670, 320, 1, 100)
              } else {
                result[0].Photo = common.formatImgUrl(result[0].Photo, 670, 640, 1, 100)
              }
              this.data.list.push(result[0])
              this.setData({
                list: this.data.list,
              })
            }
          },
        }
      )
    },
  },

})
