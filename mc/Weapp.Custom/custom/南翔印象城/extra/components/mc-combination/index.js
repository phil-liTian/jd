// components/mc-swiper/mc-swiper.js
import common from '../../../utils/common.js'
const add_mini_cookie = '_add_mini'

Component({
  /**
   * 组件的属性列表
   */
  properties: {},

  /**
   * 组件的初始数据
   */
  data: {
    top: getApp().globalData.statusBarHeight,
    tabArr: [],
    currentIdex: 0,
    dataSource: 2,
    domain: getApp().globalData.domain,
    exchangeGiftObj: {
      pageIndex: 1,
      pageSize: 10,
      list: [], //全部数据
    },
    // 团购列表
    tuanObj: {
      pageIndex: 1,
      pageSize: 10,
      list: [], //全部数据
    },
    configObj: {

    },
    type: '', //团购秒杀分类id
    
  },

  /**
   * 组件的方法列表
   */
  methods: {
    gotoPage(e) {
      common.goRoutePage(e.currentTarget.dataset.url)
    },
    getList() {
      let data = { MallID: getApp().globalData.mallId }
      var that = this
      common.invokeAPI(getApp().globalData.domain + 'api/custom/CustomControl/TabModuleConfig', data, {
        successCallback: function (res) {
          if (res.d) {
            let resData = res.d;
            for (let i in resData) {
              resData[i].DefaultIcon = common.formatImgUrl(resData[i].DefaultIcon, 100, 100, 0, 100, '_raw');
            }
            for (let i in resData) {
              resData[i].HighlightIcon = common.formatImgUrl(resData[i].HighlightIcon, 100, 100, 0, 100, '_raw');
            }
            that.setData({
              tabArr: resData
            })
          }
        },
        errorCallback(err) {

        },
      }
      )
    },
    _click(e) {
      let { index } = e.currentTarget.dataset
      this.setData({
        dataSource: index,
      })
      // this.getDataList(index)
    },
    //加载更多
    loadMore() {
      switch (this.data.dataSource) {
        case 2:
          this.selectComponent('#exchangegift').getExchangeGift()
          break;
        case 1:
          this.selectComponent('#tuan1').getList()
          break;
        case 6:
          this.selectComponent('#tuan6').getList()
          break;
        case 7:
          this.selectComponent('#live').getList()
          break;
        case 3:
          this.selectComponent('#promotion').loadMore()
          break;
      }
    },
    //
    // getDataList(index) {
    //   //查询对应的栏目
    //   switch (index) {
    //     case 2:
    //       break;
    //     case 1: 
    //       this.data.tabArr.map(item => {
    //         if(item.DataSource == index) {
    //           this.setData({
    //             type: item.SubDataID
    //           })
    //         }
    //       })
    //       break;
    //     case 6: 
    //       this.data.tabArr.map(item => {
    //         if(item.DataSource == index) {
    //           this.setData({
    //             type: item.SubDataID
    //           })
    //         }
    //       })
    //       break;
    //     case 7: 
    //       console.log('直播');
    //       break;
    //     case 3: 
    //       console.log('活动')
    //       break;
    //   }
    // },
  },

  ready() {
    this.getList()
  },
})
