const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    scanType:'',
    recommendData: {},
    orderNo: '',
    pagetype: '',
    infos: null,
    pageLoading: 0,
    jifen: getApp().globalData.jifen || '积分',
    shopId: '',
    questionnaireType: 'photo_scan_points_result',
    ads: [],
    swiperList: [],
    currentAd: 0,
  },
  // 卡片式推荐位轮播
  changeAd (e) {
    this.setData({ currentAd: e.detail.current })
  },
  // OCR 推荐位沿用原插件的页面路径跳转
  gotoMini (e) {
    const url = e.currentTarget.dataset.path
    if (!url) return
    wx.navigateTo({ url })
  },
  //继续积分
  continuepoint: function () {
    let self = this
    // 从插件跳回来的栈是「积分首页 -> 插件拍照页 -> 本页」，返回即“再积一笔”
    const pages = getCurrentPages()
    if (pages && pages.length > 1) {
      wx.navigateBack({ delta: 1 })
      return
    }
    var url = `${self.domain}a/newPoints/${getApp().globalData.mallId}/newPoints/index`// + self.data.scanType;
    common.goRoutePage(url, 'redirectTo')
  },
  // 插件侧只取数，数据通过参数传过来（encodeURIComponent(JSON.stringify(infos))）
  applyInfos (infos) {
    if (!infos) return
    const shopList = infos.shopList || []
    this.setData({
      infos,
      // 问卷入口要传的商户 ID：取消费商户的第一家（⚠️字段若与后端不一致只需改这一处）
      shopId: String((shopList[0] && shopList[0].shopId) || ''),
    })
  },
  goPoint () {
    let self = this
    common.goRoutePage(`${self.domain}a/user/${getApp().globalData.mallId}/Point/List`)
  },
  //获取商场推荐位
  getrecommend: function () {
    var self = this
    common.invokeAPI(`${api.ApiRootUrl_Content}Recommend/GetRecommend`, { 'MallID': getApp().globalData.mallId, ModuleID: 6, RefID: '', SubModuleID: 62 }, {
      successCallback: function (res) {
        if (res != null && res.d != null) {
          var imgUrl = common.formatImgUrl(res.d.Photo)
          res.d.Photo = imgUrl
          if (!common.isNullOrEmpty(res.d.ResUrl)) {
            // var dataHref = res.d.ResUrl.replace("{PPRID}", res.d.ID);
            // res.d.ResUrl = dataHref;
          } else {
            res.d.ResUrl = ''
          }
          self.setData({
            recommendData: res.d,
          })
        }
      },
    })

  },
  //查看申请记录
  seerecord:function (){
    let self = this
    common.goRoutePage(`${self.domain}a/user/${getApp().globalData.mallId}/ApplyRecord`)
  },
  
  handleBonus () {
    const self = this
    common.invokeAPI(
      `${getApp().globalData.domain}api/photobonus/Ticket/ReviewSuccess`,
      {
        mallId: getApp().globalData.mallId,
        orderNo: self.data.orderNo,
      },
      {
        successCallback (res) {
          if(res?.d?.data) {
            const infos = res.d.data
            if(infos.avatar) {
              infos.avatar = common.formatImgUrl(infos.avatar, 70, 70, 3, 100, '_row')
            }
            if(infos.shopList && infos.shopList.length) {
              infos.shopList[0].shopLogo = infos.shopList[0].shopLogo
                ? common.formatImgUrl(infos.shopList[0].shopLogo, 70, 70, 3, 100, '_row')
                : ''
            }
            self.applyInfos(infos)
          }
        }, 
        errorCallback (res) {
          //
        },
      }
    )
  },
  //获取推广 广告数据
  async getMarketingData (){
    const {d:{bizCode,data}} = await common.invokeAPI(`${getApp().globalData.domain}api/paas-custom/MarketingAdConfig/GetMarketingAdConfigByMallAndPageKey`,
      {MallID: getApp().globalData.mallId, pageKey: 'register_success'})
    if(bizCode == 1){
      data.forEach(i=>{
        i.imageUrl = common.formatImgUrl(i.imageUrl, 590, 261, 4, 100, '_raw')
      })
      this.setData({swiperList:data})
    }
  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    // 插件回传分支复用原推荐位；普通提交结果保持原广告查询。
    if (options.pagetype !== 'ocr') this.getMarketingData()
    let ads = []
    if (options.ads) {
      try {
        const parsed = JSON.parse(decodeURIComponent(options.ads))
        if (Array.isArray(parsed)) ads = parsed
      } catch (e) {
        ads = []
      }
    }
    this.setData({
      ads,
      jifen: options.jifen ? decodeURIComponent(options.jifen) : this.data.jifen,
      scanType: options.scanType,
      orderNo: options.orderNo,
      pagetype: options.pagetype,
      // AI 插件明确传入触点；旧拍照/扫码入口保持原类型。
      questionnaireType: options.questionnaireType === 'ai_receipt_points_result'
        ? 'ai_receipt_points_result'
        : 'photo_scan_points_result',
    })
    if (options.data) {
      // 插件（aipj-plugin）取完数后跳回来，数据直接在参数里，无需再请求
      let infos = null
      try {
        infos = JSON.parse(decodeURIComponent(options.data))
      } catch (e) {
        infos = null
      }
      this.applyInfos(infos)
    } else {
      // 兼容老入口：只有 orderNo 时自己请求
      this.getrecommend()
      if (options.orderNo) {
        this.handleBonus()
      }
    }
    this.setData({
      pageLoading: 1,
    })
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {

  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {

  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () {

  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () {

  },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function () {

  },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () {

  },

}))