import common from '../../../utils/common.js'
import baseBehavior from '../../../utils/behavior/baseBehavior'
Component({
  behaviors: [baseBehavior],
  /**
   * 组件的属性列表
   */
  properties: {},

  /**
   * 组件的初始数据
   */
  data: {
    isShow: false,
    isShowCard: false, // 展示储值卡组件
    cardCount: 0, // 卡包数量
    cardList: [
      {
        id: 1,
        url: '',
        imgUrl: 'https://i1.mallcoo.cn/sp_mall/70kdr680-6f55-454c-990e-9820d123e3a9.png',
        name: '付款码',
      },
      {
        id: 2,
        url: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/cardbind`, // 储值卡绑卡
        imgUrl: 'https://i1.mallcoo.cn/sp_mall/7dk5r09d-4196-4501-b919-ffd603d9491b.png',
        name: '绑卡',
      },
      {
        id: 3,
        url: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/mycardbag`, // 储值卡卡包
        imgUrl: 'https://i1.mallcoo.cn/sp_mall/7ak5r862-595e-4596-b18e-02a478574e3f.png',
        name: '我的卡包',
      },
    ], // 储值卡
  },
  ready () {
    if (common.isLogin()) {
      this.setData({
        isShowCard: true,
      })
      this.getMyCard()
    } else {
      this.setData({
        isShowCard: false,
      })
    }
  },
  /**
   * 组件的方法列表
   */
  methods: {
    gotoLogin () {
      let currentPage = getCurrentPages().length ? getCurrentPages()[getCurrentPages().length - 1] : ''
      common.goAuthPage(currentPage.pageUrl)
    },
    gotoPage (e) {
      common.goRoutePage(e.currentTarget.dataset.url, 'navigateTo', false, true)
    },
    showpaypop () {
      //要先查询用户是否已经开通过储值卡，如果未开通则跳去储值卡首页开通
      if(this.data.cardCount==0){
         //跳去储值卡首页去开通
         let url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/giftcardIndex`
         common.goRoutePage(url)
      }else{
        this.setData({
          isShow: true,
        })
      }
    },
    closepal () {
      this.setData({
        isShow: false,
      })
    },

    getMyCard () {
      common.invokeAPI(
        `${getApp().globalData.domain}api/customv3/XingHe/GetMyCard`,
        {
          MallID: getApp().globalData.mallId,
        },
        {
          successCallback: res => {
            if (res?.m === 1 && res.d?.bizCode === 1 && res.d?.data) {
              const cardCount = res.d.data.count || 0
              this.setData({
                cardCount,
                activate:res.d.data.activate
              })
            }
          },
          errorCallback: () => {
            this.setData({
              cardCount: 0,
            })
          },
          tokenInvalid: () => {},
        }
      )
    },

    //跳转
    gotomenu(e){
      if(!this.data.activate){
        //跳去储值卡首页去开通
        let url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/giftcardIndex`
        common.goRoutePage(url)
      }else{
        let url = e.currentTarget.dataset.url
        common.goRoutePage(url)
      }
    }
  },
})
