const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
import {getMallExtentionConfig} from '../../../extra/apis/common'

const app = getApp()

Page(
  master.build({
    data: {
      RefreshTime:'',
      isShow: false,
      bottom: '-100%',
      shopdata:[],
      shophidenum:0,// 隐藏商户
      shoplistUrl:'',
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad (options) {
      this.data.cardLever = options?.cardLever
      this.data.cardNo = options?.cardno
      this.data.cardName = !common.isNullOrEmpty(options?.cardName) ? options?.cardName : 'COCO卡包'
      this.data.cardActivityID = options?.cardActivityID
      this.setData({
        cardName: this.data.cardName,
        cardsigle:options?.cardsigle,
      })
    },

    // 点击出支付顺序弹框
    // showrule () {
    //   this.setData({
    //     isShow: true,
    //     bottom: 0,
    //   })
    // },

    // 关闭
    closepal () {
      this.setData({
        isShow: false,
        bottom: '-100%',
      })
    },

    // 支付顺序弹框
    getpayrule () {
      let postData = {
        MallID: getApp().globalData.mallId,
        type: 2,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/XingHe/ShoppingCardConfig`, postData, {
        successCallback: res => {
          if (res.d.bizCode == 1) {
            let result = res.d.data
            this.setData({
              ruletext: result,
            })
          }
        },
      })
    },

    // 获取付款码
    getcardcode () {
      let postData={}
      if(this.data.cardNo){
        postData = {
          MallID: getApp().globalData.mallId,
          cardNos: [this.data.cardNo],
        }
      }else{
        postData = {
          MallID: getApp().globalData.mallId,
        }
      }
      common.invokeAPI(this.remitpostUrl, postData, {
        successCallback: res => {
          if (res.d.bizCode == 1) {
            let result = res.d.data
            this.setData({
              detaildata: result,
              RefreshTime: result.expires,
            })
            this.getMallCard(()=>{
              this.handlerefresh()
            })
          }
        },
      })
    },

    // 展示二维码、条形码
    getMallCard (callback) {
      this.setData({
        ['detaildata.qrCodeShowLoading']: true,
      })
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/user/MallCard/Get`, postData, {
        successCallback: res => {
          let result = res.d
          let detaildata = this.data.detaildata
          if (!common.isNullOrEmpty(result)) {
            detaildata.qrCodeShowLoading = false
            let qrCode = encodeURIComponent(detaildata.qrCode)
            if (!common.isNullOrEmpty(qrCode)) {
              detaildata.qrCodeUrl = `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/service/CreateQrCode?code=${qrCode}&w=440&h=440`
            }
          }
          this.setData({
            detaildata,
          })
          callback()
        },
      })
    },

    // 每30秒自动刷新
    handlerefresh () {
      let RefreshTime = this.data.RefreshTime
      var setListInterval = setInterval(() => {
        if (RefreshTime > 1) {
          RefreshTime--
          this.setData({
            RefreshTime,
          })
        } else {
          // 30秒自动刷新
          clearInterval(this.data.setListInterval)
          this.getcardcode(()=>{})
        }
      }, 1000)

      this.setData({
        setListInterval,
      })
    },

    // 二维码刷新
    HandleRefreshCardCode () {
      this.setData({
        ['detaildata.qrCodeShowLoading']: true,
      })
      setTimeout(() => {
        this.getMallCard()
      }, 500)
    },

    // 适用商家
    getshoplist (){
      let postData = {
        MallID: getApp().globalData.mallId,
        cardActivityID: this.data.cardActivityID,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/XingHe/GetShopList`, postData, {
        successCallback: res => {
          if (res.d.bizCode == 1) {
            let result = res.d.data
            let shophidenum = this.data.shophidenum
            if(!common.isNullOrEmpty(result)){
              result.map((item)=>{
                item.logo = common.formatImgUrl(item.logo, 80, 80, 1, 100, '_raw')
              })
              if(result.length>5){
                shophidenum = result.length - 5
              }
              let shopdatanew = result.length>5?result.slice(0,5):result
              this.setData({
                shopdata: result,
                shopdatanew,
                shophidenum,
              })
            }
          }
        },
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      getMallExtentionConfig({
        ConfigKey: 'XingHe_payCode',
      }).then(res => {
        if (res.d) {
          let codeapi = res.d.ConfigValue
          this.remitpostUrl = `${getApp().globalData.domain}api/customv3/XingHe/${codeapi}`
          this.getcardcode()
        }else{
          //如果没有配置，则默认读非V2版本
          this.remitpostUrl = `${getApp().globalData.domain}api/customv3/XingHe/BarcodeCreation`
          this.getcardcode()
        }
      })
      this.getpayrule()
      this.getshoplist()
      
      let shoplistUrl = this.data.shoplistUrl
      if(this.data.cardLever=='P'){
        shoplistUrl = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/suitshop?cardActivityID=0`
      }else{
        shoplistUrl = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/suitshop?cardActivityID=${this.data.cardActivityID}`
      }
      this.setData({
        shoplistUrl,
      })
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {
      clearInterval(this.data.setListInterval)
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {
      clearInterval(this.data.setListInterval)
    },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {},
  })
)
