import common from '../../../utils/common.js'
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
    brandlist: [],
    brandIndex: 0,
    swiperList: [],
    shoplistUrl:`${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/shop/list`,
  },
  pageLifetimes: {
    async show () {
    },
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
      var postData = {
        MallID: getApp().globalData.mallId,
        configNo: '205',
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/CustomPage/getModulsByName`, postData, {
        successCallback: (res) => {
          if (res?.d) {
            let result = res?.d.data
            let list1 = result.filter((item) => {
              return item.name == '成都光环-小程序-首页-品牌推荐'
            })

            let list2 =  result.filter((item) => {
              return item.name == '成都光环-小程序-首页-精选活动'
            })
            
            let brandlist = list1[0].elementList
            let isshowbrand = list1[0].show
            let swiperList = list2[0].elementList
            let isshowswiper = list2[0].show

            //处理品牌推荐列表数据
            brandlist.forEach((item) => {
              item.p = common.formatImgUrl(item.property.module1ele0.value, 292, 344, 1, 100, '_raw')
              item.s = item.property.module1ele0.name
              item.url = item?.linkConfig?.url
            })
            //处理精选活动列表数据
            swiperList.forEach((item) => {
              item.url = common.formatImgUrl(item.property.module2ele0.value, 311, 420, 1, 100, '_raw')
              item.linkurl = item.linkConfig.url
            })

            this.setData({
              brandlist,
              swiperList,
              isshowbrand,
              isshowswiper,
            })
            this.tauchSwiper('swiperList')
          }
          
        },
        errorCallback: (res) => {
          // that.showError(res);
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },

    //跳转
    linktap(e){
      let url = e.currentTarget.dataset.url
      common.goRoutePage(url)
    },

    acitemclick(e){
      let url = e.currentTarget.dataset.url
      common.goRoutePage(url)
    },

    //品牌推荐滚动
    brandChange (e) {
      let idx = e.detail.current
      this.setData({
        brandIndex: idx,
      })
    },

    //点击左边翻页
    clickleft () {
      let brandIndex = this.data.brandIndex
      let num = brandIndex - 1 >= 0 ? brandIndex - 1 : 0
      this.setData({
        brandIndex: num,
      })
    },
    clickright () {
      let brandIndex = this.data.brandIndex
      let num = brandIndex + 1 < this.data.brandlist.length ? (brandIndex+1) : this.data.brandlist.length-1
      this.setData({
        brandIndex: num,
      })
    },

    // 初始化tauchSwiper
    tauchSwiper (name) {
      let list = this.data[name];
      for (let i = 0; i < list.length; i++) {
        // Math.abs(x) 函数返回指定数字 “x“ 的绝对值
        list[i].zIndex = parseInt(list.length / 2) + 1 - Math.abs(i - parseInt(list.length / 2))
        list[i].mLeft = i - parseInt(list.length / 2)
      }
      this.setData({
        swiperList: list
      })
    },
    // tauchSwiper触摸开始
    tauchStart (e) {
      this.setData({
        tauchStart: e.touches[0].pageX
      })
    },
    // tauchSwiper计算方向
    tauchMove (e) {
      this.setData({
        direction: e.touches[0].pageX - this.data.tauchStart > 0 ? 'right' : 'left'
      })
    },
    // tauchSwiper计算滚动
    tauchEnd (e) {
      let direction = this.data.direction;
      let list = this.data.swiperList;
      if (direction == 'right') {
        let mLeft = list[0].mLeft;
        let zIndex = list[0].zIndex;
        for (let i = 1; i < list.length; i++) {
          list[i - 1].mLeft = list[i].mLeft
          list[i - 1].zIndex = list[i].zIndex
        }
        list[list.length - 1].mLeft = mLeft;
        list[list.length - 1].zIndex = zIndex;
        this.setData({
          swiperList: list
        })
      } else {
        let mLeft = list[list.length - 1].mLeft;
        let zIndex = list[list.length - 1].zIndex;
        for (let i = list.length - 1; i > 0; i--) {
          list[i].mLeft = list[i - 1].mLeft
          list[i].zIndex = list[i - 1].zIndex
        }
        list[0].mLeft = mLeft;
        list[0].zIndex = zIndex;
        this.setData({
          swiperList: list
        })
      }
    }
  },
})
