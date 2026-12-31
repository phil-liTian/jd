// views/activity/list/index.js
const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
import {thousandSeparator} from '../../extra/extraUtils/extraUtils.js'
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      animationData: {},
      thousandSevenStep:0,
      lastSevenStep:0,
      progressWidth:0,
      showModal:false,
      detailInfo:{},
      skMarketingRuleConfigs:[],
      todayInfo:{}, 
      localDaySteps:0,
      amount:0,
      appId:getApp().globalData.appId,
      recordUrl: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/longstreet/reveiverecord`,
    },
    hideModal () {
      this.setData({
        showModal:false,
      })
    },

    gotLottery () {
      this.setData({
        showModal:true,
      })
    },
    /**
     * 
     * 生命周期函数--监听页面加载
     */
    onLoad: function () {
      
      this.openWxsetting()
      
    },
    openWxsetting () {
      wx.getSetting({
        withSubscriptions: true,
        success:res => {
          const authsetting = res.authSetting
          if (!authsetting['scope.werun']) {
            this.getTodaySteps()
          } else {
            this.getTodaySteps()
          }
        },
      })
    },
    getTodaySteps () {
      wx.login({
        success:ret => {
          wx.getWeRunData({
            success: (result) => {
              const encryptedData = result.encryptedData
              const iv = result.iv
              this.getWxStepInfo(ret.code,encryptedData,iv)
            },

          })
        },
      })
      // wx.authorize({
      //   scope:'scope.werun',
      //   success:(e) => {
      //
      //   },
      //   fail:() => {
      //     wx.showModal({
      //       title:'温馨提示',
      //       content:'拒绝微信运动授权将不能使用该功能',
      //       success:(res) => {
      //         if (res.confirm) {
      //           wx.openSetting({
      //             success:res => {
      //               if (res.authSetting['scope.werun']) {
      //                 this.getTodaySteps()
      //               }
      //             },
      //           })
      //         }
      //       },
      //     })
      //
      //   },
      //
      // })
    },
    getWxStepInfo (code,encryptedData,iv) {
      const params = {
        MallID: getApp().globalData.mallId,
        appId:getApp().globalData.appId,
        code,
        encryptedData,
        iv,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/SKLongStreet/weChatStep`,params,{
        successCallback:res => {
          const lastSevenStep = res.d.data
          const thousandSevenStep = thousandSeparator(res.d.data)
          this.setData({
            lastSevenStep,
            thousandSevenStep,
          })
          setTimeout(() => {
            this.getTodayStepAndamount()

          }, 200)
        },
      })
    },
    // 当天步数和消费
    getTodayStepAndamount () {
      const params = {
        'MallID':getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/SKLongStreet/stepTotal`,params,{
        successCallback:res => {
          const data = res?.d?.data || {}
          this.setData({
            localDaySteps:thousandSeparator(data.localDaySteps),
            amount:thousandSeparator(data.amount),
            todayInfo:data,
          })
          this.getConfig()
        },
      })
    },
    getConfig () {
      const todayAmount =  this.data.todayInfo.amount
      const lastSevenStep = this.data.lastSevenStep
      const params = {
        'MallID':getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/SKLongStreet/getConfig`,params,{
        successCallback: res=> {
          const detailInfo  = res?.d?.data
          const skMarketingRuleConfigs = detailInfo.skMarketingRuleConfigs

          const maxStep = Math.max.apply(
              Math,
              skMarketingRuleConfigs.map(function (o) {
                return o.steps
              })
            )
          const progressWidth = lastSevenStep / maxStep * 100
          for (const item of skMarketingRuleConfigs) {
            item.left = item.steps / maxStep * 100
            if (detailInfo.type === 1) {
              item.step = `${parseFloat(item.steps / 1000)}`
            } else {
              item.step = `${parseFloat(item.steps / 10000)}`
            }
            if (detailInfo.type === 0) {   // 只有步数  没有消费
              item.btnStatus = lastSevenStep >= item.steps ? true : false
            } else {
              item.btnStatus = (lastSevenStep >= item.steps) && (todayAmount >= item.amount) ? true : false
            }
          }
          this.setData({
            progressWidth,
            detailInfo,
            skMarketingRuleConfigs,
          })
        },
      })
    },

    receiveGift (e) {
      const {item} = e.currentTarget.dataset
      console.log(item)
      if (!item.btnStatus) {
        common.showToast('未达到领取条件')
        return
      }
      const params = {
        MallID:getApp().globalData.mallId,
        configId:this.data.detailInfo.id,
        ruleId:item.ruleId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/SKLongStreet/receive`,params,{
        successCallback:res => {
          if (!res.d.data) {
            common.showToast(res.d.msg)
          } else {
            this.setData({
              showModal:true,
            })
            this.getConfig()
          }
        },
      })
      
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () { },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () { },


  }))
