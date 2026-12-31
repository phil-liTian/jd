const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
var siteCommon = require('../../../utils/config/site.js')
const obj = require('../../../extra/utils.js')
const app = getApp()
var $mid = getApp().globalData.mallId
import { getMainMall, getCurrentMall } from '../../../extra/extraUtils/getMall'
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      data: {},
      points: '--',
      url: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/HL/PointRewardOrderConfim`,
      maxnum: 1,
      isshowPop: false,
      isShowCardPop: false,
      islimite: false,
      isdisabled: false,
      disableStatus: 0,
      showBtn: false,
      isInputFocus: false,
      btmBTStyle: '',
      mainMall: {}, // 所属商场
      curmallName: {}, // 当前所在商场
      isshowshops: false, // 更多商户弹框
      isExchanging: false, // 是否正在兑换中，防止重复点击
    },

    // 获取所属商场
    setMainMall () {
      return new Promise((resolve, reject) => {
        getMainMall()
          .then(mainMall => {
            this.setData(
              {
                mainMall,
              },
              () => {
                resolve()
              }
            )
          })
          .catch(res => {
            common.showToast(res?.e || '网络错误，请稍后重试')
          })
      })
    },

    getCurrentMall () {
      return new Promise((resolve, reject) => {
        // 获取当前所在商场
        getCurrentMall().then(MallName => {
          this.setData(
            {
              curmallName: MallName,
            },
            () => {
              resolve()
            }
          )
        })
      })
    },

    getList () {
      return new Promise(resolve => {
        let that = this
        let postData1 = {
          MallId: getApp().globalData.mallId,
          RewardCode: that.data.RewardCode,
        }
        let postData2 = {
          MallID: getApp().globalData.mallId,
          MallcooRewardCode: that.data.mcRewardCode,
        }
        let url1 = `${getApp().globalData.domain}api/custom/hl/GetRewardItem`
        let url2 = `${getApp().globalData.domain}api/custom/HL/GetRewardItem`
        let url = !common.isNullOrEmpty(that.data.mcRewardCode) ? url2 : url1
        let postData = !common.isNullOrEmpty(that.data.mcRewardCode) ? postData2 : postData1
        // that.data.mcRewardCode有值说明是恒享钱和精选礼品跳过来的
        common.invokeAPI(url, postData, {
          successCallback (res) {
            if (res.d) {
              var RewardItem = that.handleData(res.d.RewardItem)
              RewardItem.pointsShow = obj.toThousands(RewardItem.RequestPointsAmount)
              RewardItem.date1 = common.dateFormat(RewardItem.RedempBeginDate, 'yyyy年MM月dd日')
              RewardItem.date2 = common.dateFormat(RewardItem.RedempEndDate, 'yyyy年MM月dd日')
              RewardItem.dateperiod = `${RewardItem.date1} - ${RewardItem.date2}`
              that.setData(
                {
                  data: RewardItem,
                  maxnum: RewardItem.InventoryQuantity,
                  islimite: RewardItem.InventoryQuantity <= 1 ? true : false,
                },
                () => {
                  resolve()
                }
              )
            }
          },
        })
      })
    },
    // 数量获取
    callbackA (e) {
      let addnum = parseInt(e.detail.count)
      let data = this.data.data
      if (JSON.stringify(this.data.data) === '{}') {
        return
      }
      // 判断值是否改变，执行
      if (addnum !== 1) {
        let totalpoint = data.RequestPointsAmount * addnum
        if (totalpoint > this.data.points_o) {
          // 如果购买积分大于当前用户的积分，则按钮置灰
          let a = Number(this.data.points)
          let b = a / data.RequestPointsAmount
          let c = Math.ceil(b) - 1
          data.addnum = c
          this.setData({
            maxnum: c,
          })
        } else {
          data.addnum = addnum
        }
      } else {
        data.addnum = 1
      }
      data.pointsShow = data.RequestPointsAmount * data.addnum
      this.setData({
        data,
      })
    },
    onInputBlur () {
      // input失去焦点
      this.setData({
        btmBTStyle: '',
      })
    },
    onInputFocus () {
      // input聚焦
      this.setData({
        btmBTStyle: 'btm',
      })
    },
    handleData (data) {
      var imgObj = {}
      if (!data.RewardImages || data.RewardImages.length == 0) {
        data.imgObj = {
          ImageUrl: 'https://i1.mallcoo.cn/sp_mall/7eib23d0-f6b7-49e2-82af-81aac10b005d.png',
        }
      } else {
        data.RewardImages.map(item => {
          if (item && item.ImageApplyto == 100000001 && item.ImageType == 100000001) {
            data.imgObj = item
            data._type = true
          }
        })
        if (!data._type) {
          data.imgObj = {
            ImageUrl: 'https://i1.mallcoo.cn/sp_mall/7eib23d0-f6b7-49e2-82af-81aac10b005d.png',
          }
        }
      }
      return data
    },
    // 获取积分
    getTotal () {
      // 获取手机号码
      let mobile = common.getCookie('_mobile')
      let that = this
      if (common.isNullOrEmpty(mobile)) {
        let url = this.data.pageUrl
        common.goAuthPage(url)
        return false
      }

      let data = {
        MallId: getApp().globalData.mallId,
        CheckMemberKey: mobile,
      }

      common.invokeAPI(`${getApp().globalData.domain}api/custom/HL/GetMemberProfile`, data, {
        successCallback (res) {
          if (res.d) {
            let isdisabled = that.data.isdisabled
            let disableStatus = 0
            let islimite = that.data.islimite
            let maxnum = that.data.maxnum

            // 判断等级够不够,-1就是等级不足
            let ischangemall = that.data.mainMall?.MallName !== that.data.curmallName?.MallName ? true : false
            if (ischangemall) {
              //当前用户的homemall商场ID和当前所属商场ID来判断，不一致取SpanMallQualifiedGradeList字段跟tiercode比较；一直取HomeMallQualifiedGradeList比较
              if (!common.isNullOrEmpty(that.data.data.SpanMallQualifiedGradeList)) {
                that.data.data.iscardlevel = that.data.data.SpanMallQualifiedGradeList.findIndex(citem => {
                  return citem == res.d.MemberProfile.TierCode
                })
              }
            } else {
              if (!common.isNullOrEmpty(that.data.data.HomeMallQualifiedGradeList)) {
                that.data.data.iscardlevel = that.data.data.HomeMallQualifiedGradeList.findIndex(citem => {
                  return citem == res.d.MemberProfile.TierCode
                })
              }
            }

            if (that.data.data.InventoryQuantity == 0) {
              // 库存不足已售罄
              isdisabled = true
              disableStatus = 1
            } else if (that.data.data.iscardlevel == -1) {
              // 等级不足
              isdisabled = true
              disableStatus = 2
            } else if (that.data.data.RequestPointsAmount > res.d.MemberProfile.AvailablePoints) {
              // 如果礼品单价大于当前用户的积分，则按钮置灰,且不能再加了
              isdisabled = true
              islimite = true
              disableStatus = 0
              maxnum = 1
            }else if (that.data.data.RequestPointsAmount * 2 > res.d.MemberProfile.AvailablePoints) {
              // 如果礼品单价只够买1个不够买2个的，则＋按钮置灰
              islimite = true
              maxnum = 1
            } else {
              isdisabled = false
            }
            // if (that.data.data.RequestPointsAmount > res.d.MemberProfile.AvailablePoints) {
            //   // 如果礼品单价大于当前用户的积分，则按钮置灰,且不能再加了
            //   isdisabled = true
            //   islimite = true
            //   disableStatus = 0
            //   maxnum = 1
            // } else if (that.data.data.RequestPointsAmount * 2 > res.d.MemberProfile.AvailablePoints) {
            //   // 如果礼品单价只够买1个不够买2个的，则＋按钮置灰
            //   islimite = true
            //   maxnum = 1
            // } else if (that.data.data.InventoryQuantity == 0) {
            //   // 库存不足已售罄
            //   isdisabled = true
            //   disableStatus = 1
            // } else if (that.data.data.iscardlevel == -1) {
            //   // 等级不足
            //   isdisabled = true
            //   disableStatus = 2
            // } else {
            //   isdisabled = false
            // }

            let AvailablePoints = res.d.MemberProfile.AvailablePoints

            // 最大输入值应该是库存和可购买值和单次购买值取最小值
            let a = AvailablePoints / that.data.data.RequestPointsAmount
            let count = a > 1 ? Math.ceil(a) - 1 : 1
            let num1 = Math.min(count, maxnum)
            let num = Math.min(that.data.data.MaxRedemptionPerTime, num1)
            console.log('----num', num)
            that.setData({
              points: obj.toThousands(AvailablePoints),
              points_o: AvailablePoints,
              isdisabled,
              disableStatus,
              islimite,
              maxnum: num,
              IsComplete: res.d.MemberProfile.IsComplete,
              showBtn: true,
            })
          }
        },
        errorCallback () {
          that.setData({
            showBtn: true,
          })
        },
      })
    },
    // 跳转链接
    gotoPage (e) {
      if (e.currentTarget.dataset.url) {
        common.goRoutePage(e.currentTarget.dataset.url)
      }
    },
    exchange () {
      if (this.data.isdisabled || this.data.isExchanging) return
      this.judgesetting()
    },

    // 关闭弹框
    closepop () {
      this.setData({
        isshowPop: false,
      })
    },

    /**
     * 获取商场信息（商场名称、Logo等）
     */
    getMall: function () {
      var that = this
      common.invokeAPI(
        api.LiteAppGetMall,
        {
          ID: app.globalData.mallId,
        },
        {
          successCallback: function (res) {
            that.setData({
              mallName: res.d.Name,
            })
          },
          errorCallback: function (err) {
            console.log(err)
          },
        }
      )
    },

    // 获取核销商户
    getshops: function () {
      var that = this
      let postData = {
        MallID: app.globalData.mallId,
        ruleNo: that.data.data.MallcooCouponId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/HL/GetShopByCVRIDV2`, postData, {
        successCallback: (res)=> {
          if (res.d.bizCode == 1 && !common.isNullOrEmpty(res.d.data)) {
            let result = res.d.data
            let onlyshop = this.data.onlyshop
            let onlyshopname = this.data.onlyshopname
            if(!common.isNullOrEmpty(result)){
              if(result.length == 1){
                if(!common.isNullOrEmpty(result[0]?.shopList)){
                  if(result[0].shopList.length == 1){
                    onlyshop = true
                    onlyshopname = result[0].shopList[0].shopName
                  } 
                }
              }else{
                onlyshop = false
              }
            }
            this.setData({
              mallshops:result,
              onlyshop,
              onlyshopname,
            })
          }
        },
        errorCallback: function (err) {
          console.log(err)
        },
      })
    },

    // 判断是否需要完善信息
    judgesetting () {
      // if (!this.data.IsComplete) {
      //   // 没有完善过资料且今天没有弹过则弹，如果今天弹过了则不必再弹
      //   let d0 = Date.parse(new Date().toLocaleDateString()) / 1000
      //   let now = wx.getStorageSync('cardpop')
      //   if (now > d0) {
      //     //缓存时间大于今天0点，说明显示过了
      //     this.setData({
      //       isShowCardPop: false,
      //     })
      //     this.exchangeend()
      //   } else {
      //     wx.setStorageSync('cardpop', Date.parse(new Date()) / 1000)
      //     this.setData({
      //       isShowCardPop: true,
      //     })
      //   }
      // } else {
      this.exchangeend()
      // }
    },

    // 立即兑换
    exchangeend () {
      let that = this
      // 设置正在兑换标志，防止重复点击
      that.setData({
        isExchanging: true,
      })
      
      let code = ''
      if(!common.isNullOrEmpty(that.data.mcRewardCode)){
        code = that.data.data.RewardCode
      }else{
        code = that.data.RewardCode
      }
      let postData = {
        MallID: getApp().globalData.mallId,
        RewardCode: code,
        RewardQuantity: Number(that.data.data.addnum),
      }
      console.log('postData',postData)
      wx.showLoading({
        title: '兑换中',
        mask: true,
      })
      common.invokeAPI(`${getApp().globalData.domain}api/custom/hl/GetRewardRedemption`, postData, {
        successCallback (res) {
          wx.hideToast()
          // 重置兑换状态标志
          that.setData({
            isExchanging: false,
          })
          // 只要进入 successCallback 即代表服务端已扣分成功，必须跳转，
          // 不能再用 res.d 做判空（部分礼品/实物兑换返回的 d 为空，会出现“loading 消失但毫无反应”）
          that.next()
        },
        errorCallback (err) {
          wx.hideToast()
          // 重置兑换状态标志
          that.setData({
            isExchanging: false,
          })
          wx.showToast({
            title: err.e,
            icon: 'none',
            duration: 2000,
          })
        },
      })
    },
    // 兑换成功
    // 注意：积分已由服务端扣除，这里必须保证「要么跳成功页、要么给可见兜底」，
    // 因此全程不走 common.goRoutePage（其内部 await 隐私校验可能永不 resolve，导致静默卡死），
    // 只用本地页面路径 wx.navigateTo，并按 成功页 → 兑换记录页 → 弹框 逐级降级
    next () {
      let data = this.data.data || {}
      let code = !common.isNullOrEmpty(this.data.mcRewardCode) ? this.data.mcRewardCode : this.data.RewardCode
      // 成功页只渲染结果与按钮，这里只传必要参数，且全部 encode，避免超长/特殊字符导致跳转失败
      let name = encodeURIComponent(data.RewardName || '')
      let imgUrl = encodeURIComponent((data.imgObj && data.imgObj.ImageUrl) || '')
      let points = this.data.points_o === undefined || this.data.points_o === null ? '' : this.data.points_o
      let num = data.addnum || 1
      let rewardType = data.RewardType || ''
      let query = `name=${name}&points=${points}&img=${imgUrl}&id=${code}&num=${num}&RewardType=${rewardType}`
      this.jumpAfterSuccess(query)
    },
    getTopRoute () {
      let pages = getCurrentPages() || []
      let top = pages[pages.length - 1]
      return (top && top.route) || ''
    },
    jumpAfterSuccess (query) {
      let that = this
      let beforeTop = that.getTopRoute()
      let targetList = `/views/gift/list-exchange/list-exchange`
      let targetSuccess = `/views/gift/success-exchange/success-exchange?${query}`
      let step = 0
      let goList = () => {
        wx.navigateTo({
          url: targetList,
          fail () {
            that.showSuccessTip()
          },
        })
      }
      let goSuccess = () => {
        step = 1
        wx.navigateTo({
          url: targetSuccess,
          fail: goList,
        })
      }
      goSuccess()
      // 看门狗：navigateTo 既不成功也不回调 fail（或被路由层吞掉）时，1s 后强制走兑换记录页
      setTimeout(() => {
        if (step === 1 && that.getTopRoute() === beforeTop) {
          goList()
        }
      }, 1000)
    },
    showSuccessTip () {
      wx.showModal({
        title: '兑换成功',
        content: '积分已扣除，可在「兑换记录」中查看订单',
        showCancel: false,
        confirmText: '查看记录',
        success () {
          wx.navigateTo({
            url: '/views/gift/list-exchange/list-exchange',
          })
        },
      })
    },

    // 关闭引导完善信息弹框
    closepop1 () {
      this.setData({
        isShowCardPop: false,
      })
      if (this.data.data.pointsShow > this.data.points_o) {
        // 积分不足弹框
        this.setData({
          isshowPop: true,
        })
        return
      } else {
        this.exchangeend()
      }
    },

    // 跳转完善信息页
    gotoCardinfo () {
      let url = `${this.domain}a/user/${getApp().globalData.mallId}/cardinfo`
      common.goRoutePage(url)
    },

    //关闭更多商户弹框
    closeshops () {
      this.setData({
        isshowshops: false,
      })
    },

    //展示更多商户弹框
    showmoreshops (){
      this.setData({
        isshowshops: true,
      })
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.data.RewardCode = options.id
      this.data.mcRewardCode = options.mcid
      this.getMall()
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      Promise.all([this.setMainMall(), this.getCurrentMall(), this.getList()]).then(() => {
        if (!common.isNullOrEmpty(this.data.data.MallcooCouponId)) {
          this.getshops()
        }
        this.getTotal()
      })
    },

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
