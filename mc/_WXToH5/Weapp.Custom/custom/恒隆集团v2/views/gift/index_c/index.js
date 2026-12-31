const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
var siteCommon = require('../../../utils/config/site.js')
const api = require('../../../utils/config/api.js')
var $mid = getApp().globalData.mallId
import { getMainMall, getCurrentMall } from '../../../extra/extraUtils/getMall'
import '../../../extra/extraUtils/polyfill'
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      windowHeight: '',
      navigationBarHeight: getApp().globalData.statusBarHeight + 44 + 44 + 47,
      points: '', // 分数
      hlType: 0,
      rewardList: [],
      PageIndex: 1,
      PageSize: 10,
      maxIndex: 2,
      isAll: false,
      url: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/HL/PointRewardOrderList`,
      categaryList: [
        {
          RewardDetailTypeName: '全部',
        },
      ],
      giftType: '',
      canExchange: false,
      sortchange: null, // 默认升序
      PointType: [],
      RewardType: '',
      MinPoint: -1,
      MaxPoint: -1,
      activeIndex: 0,
      selfMaxPoint: -1,
      selfMinPoint: -1,
      hasData: true,  // 是否还有更多数据
      hasLoadingText: true,  // 显示加载提示文案
      loading: true, // 是否开启加载
      tophd: getApp().globalData.statusBarHeight + 44 + 44,
      tophd1: getApp().globalData.statusBarHeight + 44 + 8,
      top: 0,
      isFixed: false, // 筛选部分菜单是否吸顶
      scrollTopht: 0,
      scrollTopht1: 0,
      userpoints: '--',
      showpages: false,
      mainMall: {}, // 所属商场
      refreshLoading: false, // 下拉刷新页面的loading
      ischangemall: false, // 是否显示切换所属商场弹框
      isfirst: true,// 是否是第一次进入页面
      issort: false,// 是都点击了积分排序
    },

    initList: function () {
      this.setData({
        refreshLoading: true,
      })
      this._pullRefresh()

      this.setData({
        refreshLoading: false,
      })
    },

    bindPickchange (e) {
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
      if (!this.data.isfirst) {
        this.getList(1)
      } else {
        this.getList()
      }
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
      const { activeIndex } = this.data
      if (index == activeIndex) {
        return
      }
      wx.showLoading({
        title: '数据加载中',
        mask: true,
      })
      this.setData({
        activeIndex: index,
        MinPoint: item.MinBonus,
        MaxPoint: item.MaxBonus,
        selfMaxPoint: item.MaxBonus,
        selfMinPoint: item.MinBonus,
        PageIndex: 1,
        hasLoadingText: true,
        loading: true,
        isfirst: false,
      })
      if (this.data.scrollTopht) {
        this.setData(
          {
            scrollTopht1: this.data.scrollTopht - 1,
          },
          () => {
            this.setData({
              scrollTopht1: this.data.scrollTopht,
            })
          }
        )
      }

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
      if (canExchange) {
        if (MaxPoint == -1 && MinPoint == -1 && points == 0) {
          this.setData({
            MaxPoint: points,
            MinPoint: -1,
          })
        }
        if (MaxPoint == -1 && MinPoint == -1 && points != 0) {
          this.setData({
            MaxPoint: points,
            MinPoint: 0,
          })
        } else if (points >= MaxPoint && MaxPoint != -1 && MinPoint != -1) {
          this.setData({
            MaxPoint: this.data.MaxPoint,
            MinPoint,
          })
        } else if (points >= MinPoint && MaxPoint == -1) {
          this.setData({
            MaxPoint: points,
            MinPoint,
          })
        } else if (points >= MaxPoint && MaxPoint != -1) {
          this.setData({
            MaxPoint: this.data.MaxPoint,
            MinPoint: 0,
          })
        } else if (points < MinPoint && MaxPoint == -1) {
          this.setData({
            MinPoint,
            MaxPoint: points,
          })
        } else if (points < MaxPoint) {
          this.setData({
            MinPoint,
            MaxPoint: points,
          })
        } else if (points < MinPoint && MaxPoint != -1) {
          this.setData({
            MinPoint: 0,
            MaxPoint: points,
          })
        } else if (points < MaxPoint && points >= MinPoint) {
          this.setData({
            MaxPoint: points,
          })
        }
      } else {
        const activeIndex = this.data.activeIndex
        const PointType = this.data.PointType
        if (PointType.length > 0) {
          const MinPoint = PointType[activeIndex].MinBonus
          const MaxPoint = PointType[activeIndex].MaxBonus
          this.setData({
            MaxPoint,
            MinPoint,
          })
        } else {
          const MinPoint = -1
          const MaxPoint = -1
          this.setData({
            MaxPoint,
            MinPoint,
          })
        }
      }
      if (!this.data.isfirst) {
        this.getList(1)
      } else {
        this.getList()
      }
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
          if (res.d.RewardDetailTypeList && res.d.RewardDetailTypeList.length > 0) {
            let RewardDetailTypeList = [...this.data.categaryList, ...res.d.RewardDetailTypeList]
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
            const PointType = res.d.data.searchBandList
            this.setData({
              PointType,
            })
          }
        },
      })
    },
    getList (num, MinPoint = this.data.MinPoint, MaxPoint = this.data.MaxPoint) {
      if (!common.isLogin()) {
        return
      }
      let that = this
      let postData = {}
      // 页面初始进来时接口入参不传OrderField和OrderType。当积分排序升序只传OrderField: 'RequestPointsAmount'，再点击降序，传：OrderField: 'RequestPointsAmount'，OrderType:'DESC'
      if (num == 1) {
        postData = {
          MallId: getApp().globalData.mallId,
          PageIndex: that.data.PageIndex,
          PageSize: 10,
          RewardUse: 100000001,
          MinPoint,
          MaxPoint,
          RewardDetailTypeName: that.data.RewardType ? [that.data.RewardType] : null,
          OrderType: that.data.sortchange ? 'ASC' : 'DESC',
          OrderField: 'RequestPointsAmount',
          IncludeUnavailable: this.data.canExchange ? 0 : 1,
        }
      } else {
        postData = {
          MallId: getApp().globalData.mallId,
          PageIndex: that.data.PageIndex,
          PageSize: 10,
          RewardUse: 100000001,
          MinPoint,
          MaxPoint,
          RewardDetailTypeName: that.data.RewardType ? [that.data.RewardType] : null,
          IncludeUnavailable: this.data.canExchange ? 0 : 1,
        }
      }
      that.setData({
        showpages: false,
        loading: false,
      })
      common.invokeAPI(`${getApp().globalData.domain}api/custom/hl/GetRewardList`, postData, {
        successCallback (res) {
          that.setData({
            showpages: true,
          })
          wx.hideLoading()
          if (res.m === 0) {
            if (res.e === '访问高峰，请片刻后重试') {
              common.showToast(res.e)
            }
            that.setData({
              hasData: false,
              hasLoadingText: false,
              loading: false,
            })
            return
          }
          if (res.d.length == 0) {
            that.setData({
              isAll: true,
            })
          }
          if (res.d) {
            // 整理数据
            var data = that.handleData(res.d.RewardList, '')
            that.setData({
              rewardList: that.data.rewardList.concat(data),
              maxIndex: Math.floor(res.d.RecordCount / 10),
            })

            if (that.data.rewardList.length > 0) {
              that.setData({
                hasData: true,
                loading: true,
              })
              if (that.data.rewardList.length > 0 && that.data.rewardList.length < that.data.PageSize) {
                that.setData({
                  hasData: false,
                  hasLoadingText: false,
                  loading: false,
                })
              }
            } else {
              that.setData({
                hasData: false,
                hasLoadingText: false,
                loading: false,
              })
            }
          } else {
            that.setData({
              hasData: false,
              hasLoadingText: false,
            })
          }
        },
        errorCallback: (res) => {
          if (res?.e === '访问高峰，请片刻后重试') {
            common.showToast(res?.e)
          }
          that.setData({
            hasData: false,
            loading: false,
            showpages: true,
            maxIndex: 0,
            hasLoadingText: false,
          })
          wx.hideLoading()
        },
      })
    },

    // 获取分类列表
    getsecList (num) {
      if (!common.isLogin()) {
        return
      }
      return new Promise(resolve => {
        let that = this
        let postData = {
          MallID: getApp().globalData.mallId,
          pageIndex: that.data.PageIndex,
          pageSize: 10,
          mainMall: that.data.mainMall.MallId,
          rewardType: 100000010,
          rewardDetailTypeName: [num],
        }

        common.invokeAPI(`${getApp().globalData.domain}api/customv3/HL/getRewardList`, postData, {
          successCallback (res) {
            if (res.d.bizCode == 1 && !common.isNullOrEmpty(res.d.data)) {
              // 整理数据
              let result = res.d.data
              var data = that.handleData(result.RewardList, num)
              if (num == '精选礼品') {
                that.setData(
                  {
                    rewardList1: data,
                  },
                  () => {
                    resolve()
                  }
                )
              } else {
                that.setData(
                  {
                    rewardList2: data,
                  },
                  () => {
                    resolve()
                  }
                )
              }
            }
            wx.hideLoading()
          },
          errorCallback: () => { },
        })
      })
    },
    // 整理数据
    handleData (data, num) {
      var that = this
      data.map(item => {
        item.RequestPointsAmount1 = item.RequestPointsAmount
        item.RequestPointsAmount = that.toThousands(item.RequestPointsAmount)
        // 判断等级够不够,-1就是等级不足
        if (this.data.ischangemall) {
          // 当前用户的homemall商场ID和当前所属商场ID来判断，不一致取SpanMallQualifiedGradeList字段跟tiercode比较；一直取HomeMallQualifiedGradeList比较
          if (!common.isNullOrEmpty(item.SpanMallQualifiedGradeList)) {
            item.iscardlevel = item.SpanMallQualifiedGradeList.findIndex(citem => {
              return citem == that.data.TierCode
            })
          }
        } else {
          if (!common.isNullOrEmpty(item.HomeMallQualifiedGradeList)) {
            item.iscardlevel = item.HomeMallQualifiedGradeList.findIndex(citem => {
              return citem == that.data.TierCode
            })
          }
        }

        if (!common.isNullOrEmpty(item.RewardImages) && item.RewardImages.length > 0) {
          item.RewardImages.map(res => {
            item.imgObj = res || { ImageUrl: 'https://i1.mallcoo.cn/sp_mall/7eib23d0-f6b7-49e2-82af-81aac10b005d.png' }
          })
        } else {
          // 可能不上传图给个默认占位图
          item.imgObj = {
            ImageUrl: 'https://i1.mallcoo.cn/sp_mall/7eib23d0-f6b7-49e2-82af-81aac10b005d.png',
          }
        }
        if (!common.isNullOrEmpty(num)) {
          // 恒享钱和精品活动
          item.url = `${getApp().globalData.domain}a/gift/${getApp().globalData.mallId}/detail?mcid=${item.MallcooRewardCode}`
        } else {
          item.url = `${getApp().globalData.domain}a/gift/${getApp().globalData.mallId}/detail?id=${item.RewardCode}`
        }
      })
      return data
    },
    toThousands (num) {
      return (num || 0).toString().replace(/(\d)(?=(?:\d{3})+$)/g, '$1,')
    },
    // 获取积分
    getTotal () {
      return new Promise(resolve => {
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
              const { TierCode } = res.d.MemberProfile
              let cardLevel = TierCode === '000000000' ? 1 : +TierCode.at(-1) + 1
              that.setData({
                userpoints: that.toThousands(res.d.MemberProfile.AvailablePoints),
                points: res.d.MemberProfile.AvailablePoints,
                cardlevelclass: `cardlevel${cardLevel}`,
                TierCode,
              },
              () => {
                resolve()
              })
            }

          },
          errorCallback (err) {
            if (err.m != 10050001) {
              common.showToast('系统繁忙中，请五分钟后再试')
              that.setData({
                userpoints: '--',
              })
            }
            resolve([])
          },
        })
      })
    },
    // 跳转链接
    gotoPage (e) {
      if (e.currentTarget.dataset.url) {
        common.goRoutePage(e.currentTarget.dataset.url)
      }
    },
    Exchangegift (e) {
      this.gotoPage(e)
    },

    loadMore () {
      if (!this.data.hasData) return
      if (this.data.maxIndex > 0 && this.data.loading) {
        this.data.PageIndex++
        if (!this.data.isfirst) {
          this.getList(1)
        } else {
          this.getList()
        }
      }
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function () {
      const RewardType = this.options?.categaryName || ''
      this.setData({
        giftType: RewardType,
        RewardType,
      })

      this._getConfigType()

      Promise.all([this.setMainMall(), this.getCurrentMall(), this.getTotal()]).then(() => {
        this.handlePoint()
        this.getRewardConfig()
        this.cxmall()

        Promise.all([this.getsecList('精选礼品'), this.getsecList('恒享钱')]).then(() => {
          // 获取顶部的高度
          wx.showLoading({
            title: '数据加载中',
            mask: true,
          })

          wx.pageScrollTo({
            scrollTop: 0,
            duration: 300, // 可选，滚动动画的时长，默认300ms
          })

          // 计算高度
          wx.hideLoading()
          this.getTopHeight()
        })

      })

      // 获取页面高度用于scroll分页加载
      wx.getSystemInfo({
        success: res => {
          this.setData({
            windowHeight: res.windowHeight - getApp().globalData.statusBarHeight - 44 + 90,
          })
        },
      })
    },

    // 获取吸顶元素距离顶部的高度
    getTopHeight () {
      let that = this
      const query = wx.createSelectorQuery(that)
      query
        .select('#d1')
        .boundingClientRect(function (res) {
          that.data.top = res.top
        })
        .exec()
    },
    scrollTopEvent (e) {
      // let { scrollTop } = e.detail
      let scrollTop = e.detail
      let ht = this.data.top - 190
      this.data.scrollTopht = ht
      if (scrollTop >= ht) {
        this.setData({
          isFixed: true,
        })
      } else {
        this.setData({
          isFixed: false,
        })
      }
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () { },

    // 积分排序
    bindsort () {
      let sortchange = this.data.sortchange
      this.setData({
        sortchange: !sortchange,
        rewardList: [],
        PageIndex: 1,
        hasLoadingText: true,
        loading: true,
        isfirst: false,
        issort: true,
      })
      this.getList(1)
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      var type = 0
      let mid = getApp().globalData.mallId
      let midarr = ['11053', '11092', '10211', '10210', '10131', '10132', '10243', '10202', '10207', '10206', '10086', '10087', '10204', '10205', '10127', '10126', '10208', '10209', '11407', '11408', '13159']
      if (midarr.includes(mid)) {
        type = 2 // 皇城恒隆 ， 天津恒隆，上海恒隆
      }
      this.setData({
        hlType: type,
        categaryList: [
          {
            RewardDetailTypeName: '全部',
          },
        ],
      })

      if (!common.isLogin()) {
        let pageUrl = this.pageUrl
        common.goAuthPage(pageUrl, '', '', 'redirectTo')
        return
      }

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

    // 查询当前所在商场是否是所属商场显示引导弹框
    cxmall () {
      let ischangemall = this.data.ischangemall
      ischangemall = this.data.mainMall?.MallName !== this.data.curmallName?.MallName ? true : false
      this.setData({
        ischangemall,
      })
    },

    // 关闭提示弹框
    hideicopop () {
      this.setData({
        ischangemall: false,
      })
    },

    _pullRefresh () {
      wx.stopPullDownRefresh()
      // 数据重置
      this.setData({
        rewardList1: [], // 可用券
        rewardList2: [], // 历史券
        rewardList: [],
        PageIndex: 1,
        loading: true,
        hasLoadingText: true,
        isfirst: true,
        issort: false,
        sortchange: true,
      })
      wx.showLoading({
        title: '数据加载中',
        mask: true,
      })
      // 在这里编写数据更新的逻辑
      this.getTotal()
      this.getList()
      Promise.all([this.getsecList('精选礼品'), this.getsecList('恒享钱')]).then(() => {
        wx.hideLoading()
        this.getTopHeight()
      })
    },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {
      wx.stopPullDownRefresh()
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () { },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () { },
  })
)
