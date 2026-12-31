// views/user/point_c/index_c/index.js 定制通用积分领取结果页
const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      // 结果展示数据，由 setResult 生成
      resultData: {},
      // 本次实际获得的积分
      point: '',
      jifen: '',
      pageUrl: '',
      isNetwork: false,
      // 开通/绑定会员卡地址
      noCardGotoUrl: `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Identity/MobileUser`,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      let pUrl = ''
      if (options && !common.isNullOrEmpty(options.pageUrl)) {
        try {
          pUrl = decodeURIComponent(options.pageUrl)
        } catch (e) {
          pUrl = options.pageUrl
        }
      }
      this.setData({
        jifen: getApp().globalData.jifen,
        pageUrl: pUrl,
        noCardGotoUrl:
          `${getApp().globalData.domain 
          }a/user/${ 
            getApp().globalData.mallId 
          }/Identity/MobileUser?callbackUrl=${ 
            encodeURIComponent(pUrl)}`,
      })
      this.getBonus()
    },

    /**
     * 领取积分
     */
    getBonus: function () {
      let self = this
      if (self.data.isNetwork) {
        return false
      }
      self.setData({ isNetwork: true })

      let postData = {
        MallID: getApp().globalData.mallId,
        FN: decodeURIComponent(self.getFN('FN') || common.getQueryString(self.data.pageUrl, 'd') || ''),
        CustomType: common.getQueryString(self.data.pageUrl, 'ct') || '',
        Other: common.getQueryString(self.data.pageUrl, 'm') || '',
      }
      common.invokeAPI(`${api.ApiRootUrl_Custom}point/GetBonus`, postData, {
        successCallback: function (res) {
          self.setData({ isNetwork: false })
          self.getUserMemberBehavior()
          if (res.d && typeof res.d.CallBack !== 'undefined' && res.d.CallBack != '') {
            common.goRoutePage(res.d.CallBack)
            return
          }
          let bonus = res.d && !common.isNullOrEmpty(res.d.Bonus) ? res.d.Bonus : ''
          self.setData({ point: bonus })
          self.setResult('success')
        },
        errorCallback: function (res) {
          self.setData({ isNetwork: false })
          self.getUserMemberBehavior()
         
          if (res.m == 403) {
            self.setResult('nocard')
            return
          }
          let errText = common.isNullOrEmpty(res.e) ? res.errMsg : res.e
          self.setResult(self.isRepeatMsg(errText) ? 'repeat' : 'error', errText)
          // m == -1 表示该小票已积分过（重复办理），展示「查看积分」并跳转 list 页
          if (Number(res.m) === -1) {
            self.setResult('repeat')
            return
          }
        },
      })
    },

    /**
     * 判断是否属于「该小票已有积分申请或消费记录」场景
     */
    isRepeatMsg: function (msg) {
      if (common.isNullOrEmpty(msg)) {
        return false
      }
      return /已领|已有|已被|已申请|已核销|已使用|重复/.test(msg)
    },

    /**
     * 根据结果类型生成展示数据
     */
    setResult: function (type, errText) {
      let jifen = this.data.jifen
      let point = this.data.point
      let hasPoint = !common.isNullOrEmpty(point) && Number(point) > 0
      let resultData = {}
      switch (type) {
      // 领取成功
      case 'success':
        resultData = {
          type: 'success',
          enTitle: 'SUCCESS',
          statusText: `${jifen}成功`,
          describeText: `${jifen}已到账，可正常使用`,
          showPoint: hasPoint,
          showPointBtn: true,
          showScanBtn: true,
          showCardBtn: false,
          scanBtnText: '继续扫码',
        }
        break
        // 该小票已有积分申请或消费记录
      case 'repeat':
        resultData = {
          type: 'error',
          enTitle: 'ERROR',
          statusText: `暂未${jifen}`,
          describeText: `该小票已有${jifen}申请或消费记录，请查看${jifen}记录，勿重复办理。`,
          showPoint: false,
          showPointBtn: true,
          showScanBtn: true,
          showCardBtn: false,
          scanBtnText: '重新扫码',
        }
        break
        // 未开通/绑定会员卡
      case 'nocard':
        resultData = {
          type: 'error',
          enTitle: 'ERROR',
          statusText: `暂未${jifen}`,
          describeText: `请先开通或绑定会员卡后再领取${jifen}。`,
          showPoint: false,
          showPointBtn: false,
          showScanBtn: false,
          showCardBtn: true,
          scanBtnText: '重新扫码',
        }
        break
        // 其他失败
      default:
        resultData = {
          type: 'error',
          enTitle: 'ERROR',
          statusText: `暂未${jifen}`,
          describeText: common.isNullOrEmpty(errText) ? '很抱歉，服务器开小差了，请稍后再试。' : errText,
          showPoint: false,
          showPointBtn: false,
          showScanBtn: true,
          showCardBtn: false,
          scanBtnText: '重新扫码',
        }
        break
      }
      this.setData({ resultData: resultData })
    },

    /**
     * 获取会员行为，用于修正开卡地址
     */
    getUserMemberBehavior: function () {
      let self = this
      common.invokeAPI(
        `${api.ApiRootUrl_User}user/MemberBehavior`,
        { MallID: getApp().globalData.mallId },
        {
          successCallback: function (res) {
            if (res.d != null && !common.isNullOrEmpty(res.d.Url)) {
              self.setData({
                noCardGotoUrl: `${res.d.Url}?redirectUrl=${encodeURIComponent(self.data.pageUrl)}`,
              })
            }
          },
        }
      )
    },

    /**
     * 从 pageUrl 中解析指定参数
     */
    getFN: function (name) {
      let url = this.data.pageUrl
      let val = ''
      if (url && url.indexOf('?') > -1) {
        val = url.substring(url.indexOf('?') + 1)
      }
      if (common.isNullOrEmpty(val)) {
        return null
      }
      name = (name || '').toLowerCase()
      let array = val.split('&')
      for (let i = 0; i < array.length; i++) {
        let temp = array[i].split('=')
        if (temp[0].toLowerCase() === name) {
          if (temp.length == 2) {
            return temp[1]
          } else if (temp.length > 2) {
            return array[i].substr(temp[0].length + 1)
          }
          return null
        }
      }
      return null
    },

    /**
     * 查看积分明细
     */
    checkPoint: function () {
      wx.navigateTo({ url: '/views/user/point_c/list/index' })
    },

    /**
     * 继续/重新扫码
     */
    scanCode: function () {
      common.scanQRCode(function (res) {
        common.checkIntegral(res.result, common)
      })
    },

    /**
     * 开通/绑定会员卡
     */
    gotoCard: function () {
      if (common.isNullOrEmpty(this.data.noCardGotoUrl)) {
        return
      }
      common.goRoutePage(this.data.noCardGotoUrl)
    },

    /**
     * 返回自助积分首页
     */
    backSelfIntegral: function () {
      common.goRoutePage(
        `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/selfIntegral`,
        'reLaunch'
      )
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {},
  })
)
