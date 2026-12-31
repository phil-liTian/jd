const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
var siteCommon = require('../../utils/config/site.js')
var $mid = getApp().globalData.mallId
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      points: '', //分数
      hlType: 0,
      rewardList: [],
      PageIndex: 1,
      maxIndex: 2,
      isAll: false,
      url: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/HL/PointRewardOrderList`,
      categaryList: [{
        RewardDetailTypeName:'全部',
      }],
      giftType: '',
      canExchange: false,
      PointType: [],
      RewardType: '',
      MinPoint: -1,
      MaxPoint: -1,
      activeIndex: 0,
      selfMaxPoint: -1,
      selfMinPoint:-1,
      hasData:true,
    },
    bindPickchange (e) {
      console.log(e)
      const index = e.detail.value
      const categaryList = this.data.categaryList
      const giftType = categaryList[index].RewardDetailTypeName
      const RewardType = categaryList[index].RewardDetailTypeName == '全部' ? null : categaryList[index].RewardDetailTypeName
      this.setData({
        rewardList: [],
        giftType,
        RewardType,
        pageIndex: 1,
      })
      this.getList()
    },
    bindExchange () {
      const canExchange = this.data.canExchange
      this.setData({
        canExchange: !canExchange,
        PageIndex: 1,
      })

      this.handlePoint()
    },
    changePoint (e) {
      const index = e.currentTarget.dataset.index
      const item = e.currentTarget.dataset.item
      const {activeIndex} = this.data
      if (index == activeIndex) {
        return
      }
      wx.showLoading({
        title:'加载中',
        mask:true,
      })
      this.setData({
        activeIndex: index,
        MinPoint: item.MinBonus,
        MaxPoint: item.MaxBonus,
        selfMaxPoint: item.MaxBonus,
        selfMinPoint:item.MinBonus,
        PageIndex: 1,
      })
      this.handlePoint()
    },

    handlePoint () {
      this.setData({
        rewardList: [],
      })
      const points = Number(this.data.points)

      const canExchange = this.data.canExchange
      const MinPoint = this.data.MinPoint
      const MaxPoint = this.data.MaxPoint
      console.log('MinPoint',MinPoint)
      console.log('MaxPoint',MaxPoint)

      if (canExchange) {
        if (MaxPoint == -1 && MinPoint == -1 && points == 0) {
          console.log(11)
          this.setData({
            MaxPoint: points,
            MinPoint: -1,
          })
        } if (MaxPoint == -1 && MinPoint == -1 && points != 0) {
          console.log('100')
          this.setData({
            MaxPoint: points,
            MinPoint: 0,
          })
        } else if (points >= MaxPoint && MaxPoint != -1 && MinPoint != -1) {
          console.log('66')
          this.setData({
            MaxPoint: this.data.MaxPoint,
            MinPoint,
          })
        } else if (points >= MinPoint && MaxPoint == -1) {
          console.log('77')
          this.setData({
            MaxPoint: points,
            MinPoint,
          })
        } else if (points >= MaxPoint && MaxPoint != -1) {
          console.log(22)
          this.setData({
            MaxPoint: this.data.MaxPoint,
            MinPoint: 0,
          })
        } else if (points < MinPoint && MaxPoint == -1) {
          console.log('99')
          this.setData({
            MinPoint,
            MaxPoint: points,
          })
        }  else if (points < MaxPoint) {
          console.log('101')
          this.setData({
            MinPoint,
            MaxPoint: points,
          })
        } else if (points < MinPoint && MaxPoint != -1) {
          console.log(33)
          this.setData({
            MinPoint: 0,
            MaxPoint: points,
          })
        } else if (points < MaxPoint && points >= MinPoint) {
          console.log(44)
          this.setData({
            MaxPoint: points,
          })
        } 
      } else {
        console.log('不可兑换')
        const activeIndex = this.data.activeIndex
        const PointType = this.data.PointType
        if (PointType.length > 0) {
          console.log('有筛选条件')
          const MinPoint = PointType[activeIndex].MinBonus
          const MaxPoint = PointType[activeIndex].MaxBonus
          this.setData({
            MaxPoint,
            MinPoint,
          })
        } else {
          console.log('无筛选条件')
          const MinPoint = -1
          const MaxPoint = -1
          this.setData({
            MaxPoint,
            MinPoint,
          })
        }
       
      }
      setTimeout(() => {
        this.getList()
      }, 10)
    },
    _getConfigType () {
      const requestData = {
        MallID: getApp().globalData.mallId,
        PageIndex: 1,
        PageSize: 100,
        MobileNumber: common.getCookie(siteCommon.Cookie_Mobile),
      }
      common.invokeAPI(`${this.domain}api/custom/hl/GetRewardDetailType`, requestData, {
        successCallback: res => {
          console.log('配置', res)
          if(res.d.RewardDetailTypeList && res.d.RewardDetailTypeList.length > 0) {
            let RewardDetailTypeList = [...this.data.categaryList,...res.d.RewardDetailTypeList]
            this.setData({
              categaryList: RewardDetailTypeList,
            })
          }
        },
      })
    },
    getRewardConfig () {
      const requestData = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${this.domain}api/customv3/HL/GetBonusConfig`, requestData, {
        successCallback: res => {
          if (res.m === 1 && res.d != null && res.d.data != null && res.d.data.searchBandList != null && res.d.data.searchBandList.length > 0) {
            const PointType =  res.d.data.searchBandList
            this.setData({
              PointType: res.d.data.searchBandList,
            })
            const MinPoint = PointType[0].MinBonus
            const MaxPoint = PointType[0].MaxBonus

            this.getList(MinPoint,MaxPoint)
          } else {
            this.getList(-1,-1)
          }
        },
      })

      // const requestData = {
      //   MallID: getApp().globalData.mallId,
      //   ConfigKey: 'HL_RewardList_Config',
      // }
      // common.invokeAPI(`${this.domain}api/custom/MallExtentionConfig/GetMallExtentionConfig`, requestData, {
      //   successCallback: res => {
      //     if (res.m === 1) {
      //       let ConfigValue = res.d.ConfigValue
      //       if (ConfigValue) {
      //         ConfigValue = JSON.parse(ConfigValue)
      //         console.log('配置', ConfigValue)
      //         this.setData({
      //           PointType: ConfigValue.PointType,
      //         })
      //       }
      //     }
      //   },
      // })
    },
    getList (MinPoint = this.data.MinPoint,MaxPoint = this.data.MaxPoint) {
      if (!common.isLogin()) {
        return
      }
      let that = this
      let postData = {
        MallId: getApp().globalData.mallId,
        PageIndex: that.data.PageIndex,
        PageSize: 20,
        RewardUse: 100000001,
        MinPoint,
        MaxPoint,
        RewardDetailTypeName: that.data.RewardType ? [that.data.RewardType] : null,
      }

      console.log('postData', postData)
      common.invokeAPI(`${getApp().globalData.domain}api/custom/hl/GetRewardList`, postData, {
        successCallback (res) {
          wx.hideLoading()
          if (res.d.length == 0) {
            that.setData({
              isAll: true,
            })
          }
          if (res.d) {
            //整理数据
            var data = that.handleData(res.d.RewardList)
            that.setData({
              rewardList: that.data.rewardList.concat(data),
              maxIndex: Math.floor(res.d.RecordCount / 10),
            })
           
            if (that.data.rewardList.length > 0) {
              that.setData({
                hasData: true,
              })
            } else {
              that.setData({
                hasData: false,
              })
            }
          } else {
            that.setData({
              hasData: false,
            })
          }
        },
        errorCallback: () => {
          that.setData({
            hasData: false,
          })
          wx.hideLoading()
        },
      })
    },
    //整理数据
    handleData (data) {
      var that = this
      data.map(item => {
        item.RequestPointsAmount = that.toThousands(item.RequestPointsAmount)
        item.RewardImages.map(res => {
          if (res.ImageApplyto == 100000001 && res.ImageType == 100000000) {
            item.imgObj = res
          }
        })
        // a\\/custom\\/\\d*\\/HL\\/PointGoodsDetail
        item.url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/HL/PointGoodsDetail?id=${item.RewardCode}`
      })
      return data
    },
    toThousands (num) {
      return (num || 0).toString().replace(/(\d)(?=(?:\d{3})+$)/g, '$1,')
    },
    //获取积分
    getTotal () {
      //获取手机号码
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
            let mallid = getApp().globalData.mallId
            if (
              mallid == 10126 ||
              mallid == 10127 ||
              mallid == 10232 ||
              mallid == 10008 ||
              mallid == 10208 ||
              mallid == 10209 ||
              mallid == 10086 ||
              mallid == 10132 ||
              mallid == 10243 ||
              mallid == 10205 ||
              mallid == 10207 ||
              mallid == 10211 ||
              mallid == 11053 ||
              mallid == 10131 ||
              mallid == 10087 ||
              mallid == 11092 ||
              mallid == 10206 ||
              mallid == 10210 ||
              mallid == 10202 ||
              mallid == 10204 ||
              mallid == 11407 ||
              mallid == 13159 ||
              mallid == 11408
            ) {
              if (res.d.MemberProfile && res.d.MemberProfile.TierCode == '000000000') {
                common.goRoutePage(
                  `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/obc?redirectUrl=${encodeURIComponent(that.pageUrl)}`,
                  'reLaunch'
                )
                return
              }
              if (res.d && res.d.MemberProfile && (!res.d.mallcard || res.d.mallcard.ID == 0)) {
                //第三方有会员信息，MallCoo没有会员信息
                common.goRoutePage(
                  `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/changecard?redirectUrl=${encodeURIComponent(that.pageUrl)}`,
                  'reLaunch'
                )
                return
              }
            }
            that.setData({
              userpoints: that.toThousands(res.d.MemberProfile.AvailablePoints),
              points: res.d.MemberProfile.AvailablePoints,
            })
          }
        },
        errorCallback (err) {
          if (err.m != 10050001) {
            common.showToast('系统繁忙中，请五分钟后再试')
            that.setData({
              userpoints: '-',
            })
          }
        },
      })
    },
    //跳转链接
    gotoPage (e) {
      if (e.currentTarget.dataset.url) {
        common.goRoutePage(e.currentTarget.dataset.url)
      }
    },
    Exchangegift (e) {
      if (e.currentTarget.dataset.canredirect) {
        this.gotoPage(e)
      }
    },
    onReachBottom () {
      console.log('到底')
      if (this.data.maxIndex > 0) {
        this.data.PageIndex++
        this.getList()
      }
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function () {
      console.log('pageUrl',this)
      const RewardType = this.options?.categaryName || ''
      this.setData({
        giftType:RewardType,
        RewardType,
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {
      var type = 0
      if (
        getApp().globalData.mallId == 11053 ||
        getApp().globalData.mallId == 11092 ||
        getApp().globalData.mallId == 10211 ||
        getApp().globalData.mallId == 10210 ||
        getApp().globalData.mallId == 10131 ||
        getApp().globalData.mallId == 10132 ||
        getApp().globalData.mallId == 10243 ||
        getApp().globalData.mallId == 10202 ||
        getApp().globalData.mallId == 10207 ||
        getApp().globalData.mallId == 10206 ||
        getApp().globalData.mallId == 10086 ||
        getApp().globalData.mallId == 10087 ||
        getApp().globalData.mallId == 13159 ||
        getApp().globalData.mallId == 10204 ||
        getApp().globalData.mallId == 10205 ||
        getApp().globalData.mallId == 10127 ||
        getApp().globalData.mallId == 10126 ||
        getApp().globalData.mallId == 10208 ||
        getApp().globalData.mallId == 10209 ||
        getApp().globalData.mallId == 11407 ||
        getApp().globalData.mallId == 11408
      ) {
        type = 2 //皇城恒隆 ， 天津恒隆，上海恒隆
      }
      this.setData({
        hlType: type,
      })

      this.getTotal()
      this.getRewardConfig()
      this._getConfigType()
      // this.getList()
    },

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
