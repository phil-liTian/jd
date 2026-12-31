// views/shopping/address/index.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
var siteCommon = require('../../../utils/config/site.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      tips: '',
      gohomeURL: '',
      detailURL: '',
      detailData: {},
      code: '',
      btmHeight: '220rpx',
      showinfoPopConten: {
        tit: '存酒指导价说明',
        subtit: '',
        cancleBtn: '', //为空时候不显示
        confirmBtn: '知道了',
        isShowBottomBtn: true, //显示底部按钮
        isShowClose: true, //是否展示X 关闭
        height: '40%',
        isShow: false,
        RuleDesc:
          '<p>平台根据每批次酒的存酒率变化，计算存酒指导价，每日24:00更新本批次酒的存酒指导价：</p><p>存酒指导价 =该批次零售价*(1+1.5*(1-该批次存酒率))</p><p>该批次存酒率= 该批次昨日累计存酒量/该批次昨日累计销售量</p>',
      },
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad(options) {
      this.setData({
        detailURL: `${this.domain}a/custom/${getApp().globalData.mallId}/shopping/coupon/detail?code=${options?.code || '864b15618f33481b8b9fa03546939856'}`,
        gohomeURL: `${this.domain}a/home/${getApp().globalData.mallId}`,
        code: options?.code || '',
      })
      if (!common.isLogin()) {
        common.goRoutePage(
          `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Login?_ops_id=28899&_ops_data=${JSON.stringify({
            InviterCode: this.data.code,
          })}&redirectUrl=${options.pageUrl}`,
        )
      } else {
        this.getdata()
      }
      this.getbtmHeight()
    },

    handleInfoDialog() {
      this.setData({
        ['showinfoPopConten.isShow']: true,
      })
    },
    closeinfopop() {
      this.setData({
        ['showinfoPopConten.isShow']: false,
      })
    },
    getbtmHeight() {
      wx.createSelectorQuery()
        .in(this)
        .select('.fixb_btn')
        .boundingClientRect(rect => {
          this.setData({
            btmHeight: rect?.height + 5 || '220rpx',
          })
        })
        .exec()
    },
    getdata() {
      let url = `${api.ApiRootUrl_Shopping}QRCodeActivity/GetQRProductInfo`
      let postData = {
        MallID: getApp().globalData.mallId,
        code: this.data.code,
        OpenID: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName) || '',
      }
      common.invokeAPI(url, postData, {
        successCallback: res => {
          if (res?.m == 1 && res?.d) {
            const result = res.d
            result.ProductImg = common.formatImgUrl(result.ProductImg, 345 * 2, 1200, 0, 100, 'jpg')
            const overData = res.d.OverView
            if (overData) {
              overData.GuidePrice = this.handleNullData(overData.GuidePrice)
              overData.GuideIncRate = overData.GuideIncRate < 0 ? `${overData.GuideIncRate}%` : `+${this.handleNullData(overData.GuideIncRate)}`
              overData.GuideInc = overData.GuideInc < 0 ? `${overData.GuideInc}` : `+${this.handleNullData(overData.GuideInc)}`
              result.chartsdata = { code: overData.BarCode, pagetype: 1 }
              result.priceList = [
                { tit: '原价', con: this.handleNullData(overData.SalePrice), class: '', unit: '元' },
                { tit: '限量', con: this.handleNullData(overData.BatchQty), class: '', unit: '瓶' },
                { tit: '存酒量', con: this.handleNullData(overData.DepositQty), class: '', unit: '瓶' },
                { tit: '涨幅', con: `${this.handleNullData(overData.SalePriceIncRate)}%`, class: 'red', unit: '' },
                { tit: '已售', con: this.handleNullData(overData.SaleQty), class: '', unit: '瓶' },
                { tit: '存酒率', con: `${this.handleNullData(overData.DepositRate)}%`, class: '', unit: '' },
                {
                  tit: '购买日期',
                  con: overData.OrderDate,
                  class: '',
                  unit: '',
                },
                { tit: '批次', con: overData.Batch, class: '', unit: '' },
                { tit: '身份码', con: overData.BarCode, class: 'red', unit: '' },
              ]
            }
            result.ttitle = `${result.WineBody}-${overData.Batch}`
            result.infoArr = [
              { tit: '酒体：', value: result.WineBody },
              { tit: '风格：', value: result.WineRelish },
              { tit: '酒标：', value: result.WineLabel },
              { tit: '寄语：', value: `${result.WishTitle}:${result.WishContent}` },
            ]
            this.setData({
              detailData: result,
            })
          }
        },
        errorCallback: err => {
          common.showToast(err?.e || '请求失败请重试')
        },
      })
    },
    handleNullData(value) {
      if (common.isNullOrEmpty(value)) {
        return '0'
      }
      return value
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload() {},
  }),
)
