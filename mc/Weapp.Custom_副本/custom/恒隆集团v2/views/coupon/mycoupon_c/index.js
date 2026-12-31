const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const CUtil = require('../utils/CUtil.js')
import rpx2px from '../utils/rpx2px.js'
const app = getApp()
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      rpx2px: rpx2px,

      // 激活的下拉弹窗
      activeSelectPop: '',

      // 券状态
      cuponStatusData: [
        {
          name: '可使用',
          state: 1,
        },
        {
          name: '已使用',
          state: -3,
        },
        {
          name: '已过期',
          state: 3,
        },
      ],
      currentStatus: '0',

      // 领取/过期时间
      couponTimeData: [
        {
          name: '领取/过期时间',
          time: 0,
        },
        {
          name: '领取时间(新至旧)',
          time: 1,
        },
        {
          name: '领取时间(旧至新)',
          time: 2,
        },
        {
          name: '过期时间(新至旧)',
          time: 3,
        },
        {
          name: '过期时间(旧至新)',
          time: 4,
        },
      ],
      currentTime: '0',

      // 券类型
      cuponTypeList: [
        {
          name: '全部',
          val: 0,
        },
        {
          name: '恒享钱',
          val: -1,
        },
        {
          name: '代金券',
          val: 1,
        },
        {
          name: '折扣券',
          val: 2,
        },
        {
          name: '兑换券',
          val: 3,
        },
        {
          name: '优惠券',
          val: 4,
        },
        {
          name: '停车券',
          val: 5,
        },
        {
          name: '入场券',
          val: 7,
        },
      ],
      currentTypeItem: {
        name: '全部',
        val: 0,
      },
      indexNum: 0,
      scrollLeft: 0,

      cuponbagList: [], // 可用券
      cuponbagListHis: [], // 历史券

      // 每页显示的数量
      pageSize: 9999,
      // 最小ID
      minID: 0,
      // 是否有数据
      isData: false,
      // 是否结束加载数据
      isOver: false,
      // 券状态 1：代表可使用 -3：代表已使用 3：代表已过期
      UseState: 1,
      // 领取/过期时间 0：代表未选择
      time: 0,
      // 券类型 0：代表全部
      type: 0,
      // 已加载数据数量
      LoadDataCount: 0,
      // 是否已调用过初始化方法
      isInit: false,
      // 即将过期的券是否有数据
      isAboutToExpireCoupon: false,

      isDataTemp: false,

      // 可使用券正常接口耗尽后，是否已切换到 GetCoupons 补齐模式
      isSupplementing: false,
      // GetCoupons 当前页码
      supplementPageIndex: 1,
      // GetCoupons 每页条数
      supplementPageSize: 10,

      loading: false, // 上拉加载更多的loading
      refreshLoading: false, // 下拉刷新页面的loading
      windowHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44 - 44 - rpx2px(196).toFixed(0),

      // 添加券弹窗是否显示
      addCouponPopIsShow: false,
      // 添加券弹窗表单校验是否通过
      addCouponPopFormValidateIsPass: true,
      // 添加券弹窗表单校验失败文案
      addCouponPopFormValidateFailText: '',
      // 券码输入框的值
      couponCodeValue: '',
      // 券码输入框是否聚焦
      couponCodeIsFocus: false,
      // 确认添加按钮是否禁用
      confirmAddBtnDisabled: true,
      // 确认添加按钮是否loading状态
      confirmAddBtnLoading: false,
      // 页面路径中券码参数code
      code: null,

      // 订阅消息提示栏是否显示
      subscribeMsgIsShow: false,
      // 消息模板数组
      subscribeMessageConfig: [
        {
          msgkey: 1100,
          template: null,
        },
      ],

      // 列表展示的搜索关键字
      listShowSearchKeyword: '',
      // 真实调接口的搜索关键字
      asyncSearchKeyword: '',
      // 搜索面板是否显示
      searchPanelIsShow: false,
      // 导航栏相关
      statusBarHeight: getApp().globalData.statusBarHeight,
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      // 搜索面板中输入框是否聚焦
      searchInputFocus: false,
      // 券历史搜索
      couponHistorySearch: [],

      // 第三方券详情弹窗
      detailPopIsShow: false,
      detailPopData: null,

      // 埋点信息
      _st_data: {
        _cp: 'wsk_coupon/',
        _signid: 0,
        _tit: '',
      },
    },

    initList: function () {
      this.setData({
        refreshLoading: true,
      })
      this._pullRefresh()
      setTimeout(() => {
        this.setData({
          // list: [],
          refreshLoading: false,
        })
      }, 1000)
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.setData({
        mallId: getApp().globalData.mallId,
        scrollHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44,
        href: `${CUtil.mDomain}/${getApp().globalData.mallId}/MyCoupon/Details?couponID=`,
        isIphoneX: getApp().globalData.isIphoneX || false,
        couponHistorySearch: JSON.parse(wx.getStorageSync('couponHistorySearch') || '[]'),
      })
      this.data.isInit = true

      this.Controllers()

      this.setData({
        code: options.code,
      })
      // 如果路径中带有code参数，则自动带入并打开添加券弹窗
      if (options.code) {
        this.setData({
          addCouponPopIsShow: true,
          couponCodeValue: options.code,
          couponCodeIsFocus: true,
        })
        this.handleInputCoupon({
          detail: {
            value: options.code,
          },
        })
      }
    },
    // 阻止滚动的空函数
    preventTouchMove () {},
    changeData () {
      this.setData({
        currentStatus: '0',
        currentTime: '0',
        // 最小ID
        minID: 0,
        // 是否有数据
        isData: false,
        // 是否结束加载数据
        isOver: false,
        isDataTemp: false,
        cuponbagList: [], // 可用券
        cuponbagListHis: [], // 历史券
        // 已加载数据数量
        LoadDataCount: 0,
        // 从详情页返回，修改了记录
        isReturn: true,
      })
    },
    onShow: function () {
      if (this.data.isReturn) {
        this.data.isReturn = false
        this.Controllers()
      }

      // code在onLoad中已使用即立马清掉
      if (this.data.code) {
        this.setData({
          code: null,
        })
      }
      //删除自动输入MQM的券码交互代码2026-11-25

      // 动态设置订阅消息提示栏是否显示
      this.setSubscribeMsgIsShow()
    },
    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {
      wx.stopPullDownRefresh()
    },
    _pullRefresh () {
      wx.stopPullDownRefresh()
      this.setData({
        cuponbagList: [], // 可用券
        cuponbagListHis: [], // 历史券
        // 最小ID
        minID: 0,
        // 是否有数据
        isData: false,
        // 是否结束加载数据
        isOver: false,
      })
      this.data.isInit = true
      this.Controllers()
      // this.GetAboutToExpireCoupon();
    },

    // 设置排序属性
    setSortParams (postData) {
      const index = this.data
      if (index.time === 0 || index.time === 1) {
        postData.ReceiveTimeSort = 2
      }
      if (index.time === 2) {
        postData.ReceiveTimeSort = 1
      }
      if (index.time === 3) {
        postData.OverdueTimeSort = 1
      }
      if (index.time === 4) {
        postData.OverdueTimeSort = 2
      }
    },

    // 获取即将到期的券
    GetAboutToExpireCoupon () {
      let postData = {},
        that = this,
        index = that.data
      postData.MinID = index.minID
      postData.PageSize = 999
      postData.MallID = index.mallId
      postData.Keyword = index.asyncSearchKeyword
      this.setSortParams(postData)
      common.invokeAPI(`${CUtil.apiDomain}/mycoupon/GetAboutToExpireCoupon`, postData, {
        successCallback: function (res) {
          if (res.d != null) {
            index.isDataTemp = true
            let list = res.d
            list.forEach(item => {
              // item.icon = CUtil.GetCouponTypeIcon(item.Type, item.PlatformType)
              // item.TypeDesc = CUtil.GetCouponTypeName(item.Type)
              // 确定恒享钱
              item.Type = item.Type === 1 && item.Subtitle?.includes('恒享钱') ? -1 : item.Type
              item.toExpire = true
              // let defaultLogoName = item.Type == 5?'logo2':'logo', defImg = `${that.domain_res}/mobile/css/1.0.0/images/wx-mini/quan/${defaultLogoName}.png`

              // 商户logo处理
              // item.LogoList = CUtil.GetLogo(item, defImg)
              // 券列表右侧描述
              let descObj = that.GetRightDesc(item)
              item.isSupportMulti = descObj.isSupportMulti
              item.isShowRight = descObj.isShowRight
              item.text = descObj.text
              item.unit = descObj.unit
            })
            console.log(list)

            // 恒享钱优先展示
            list.sort((a, b) => {
              if (a.Type === -1) {
                return -1
              } else if (b.Type === -1) {
                return 1
              } else {
                return list.indexOf(a) - list.indexOf(b)
              }
            })

            // 加载数据
            that.setData({
              cuponbagList: list,
              isData: true,
            })
          }
          index.minID = 0
          that.GetNotAboutToExpireCoupon()
        },
        errorCallback: function (res) {
          console.log(res)
        },
      })
    },
    // 获取非即将到期的券
    GetNotAboutToExpireCoupon: function () {
      let that = this,
        index = that.data,
        $mid = index.mallId
      // 判断是否还需要继续加载数据
      if (index.isOver) {
        return
      }
      index.isOver = true
      let postData = {}
      postData.MinID = index.minID
      postData.PageSize = index.pageSize
      postData.MallID = $mid
      postData.Keyword = index.asyncSearchKeyword
      this.setSortParams(postData)
      common.invokeAPI(`${CUtil.apiDomain}/mycoupon/GetNotAboutToExpireCoupon`, postData, {
        successCallback: function (res) {
          if (!(res.d && res.d.length)) {
            // 正常接口耗尽，尝试切换到 GetCoupons 补齐；补齐未启动且无已加载数据时才显示空态
            that.setData({
              isOver: true,
            })
            if (!that.trySupplement() && index.LoadDataCount === 0) {
              that.setData({
                isData: index.isDataTemp,
                hasNoData: !index.isDataTemp,
              })
            }
            return
          }
          let len = res.d.length,
            list = res.d,
            minid = 0
          // 设置已加载数据的数量
          index.LoadDataCount += len
          list.forEach(item => {
            // item.icon = CUtil.GetCouponTypeIcon(item.Type, item.PlatformType)
            // item.TypeDesc = CUtil.GetCouponTypeName(item.Type)
            // let defaultLogoName = item.Type == 5?'logo2':'logo', defImg = `${that.domain_res}/mobile/css/1.0.0/images/wx-mini/quan/${defaultLogoName}.png`

            // 确定恒享钱
            item.Type = item.Type === 1 && item.Subtitle?.includes('恒享钱') ? -1 : item.Type

            // 商户logo处理
            // item.LogoList = CUtil.GetLogo(item, defImg)
            // 券列表右侧描述
            let descObj = that.GetRightDesc(item)
            item.isSupportMulti = descObj.isSupportMulti
            item.isShowRight = descObj.isShowRight
            item.text = descObj.text
            item.unit = descObj.unit
            // 取得最小ID
            minid = minid == 0 ? item.CouponID : item.CouponID < minid ? item.CouponID : minid
          })
          console.log('---------------------', index.cuponbagList.concat(list))

          // 恒享钱优先展示
          list.sort((a, b) => {
            if (a.Type === -1) {
              return -1
            } else if (b.Type === -1) {
              return 1
            } else {
              return list.indexOf(a) - list.indexOf(b)
            }
          })

          // 加载数据 //是否结束下拉加载数据
          that.setData({
            hasNoData: false,
            isData: true,
            cuponbagList: index.cuponbagList.concat(list),
            isOver: len < index.pageSize,
            minID: minid,
          })
          // 正常数据不足一页时，尝试用 GetCoupons 补齐
          that.trySupplement()
        },
      })
    },
    // 获取历史券
    GetHistoryCoupon: function () {
      let that = this,
        index = that.data,
        $mid = index.mallId
      // 判断是否还需要继续加载数据
      if (index.isOver) {
        return
      }
      index.isOver = true
      var postData = {}
      postData.MinID = index.minID
      postData.PageSize = index.pageSize

      if (index.type !== 0) {
        postData.CouponTypeList = [index.type]
      }
      postData.MallID = $mid
      postData.Keyword = index.asyncSearchKeyword
      this.setSortParams(postData)
      common.invokeAPI(`${CUtil.apiDomain}/mycoupon/GetHistoryCoupon`, postData, {
        successCallback: function (res) {
          let list = res.d || [],
            minid = 0

          list.forEach(item => {
            // item.icon = CUtil.GetCouponTypeIcon(item.Type, item.PlatformType)
            // item.TypeDesc = CUtil.GetCouponTypeName(item.Type)
            // let defaultLogoName = item.Type == 5?'logo2':'logo', defImg = `${that.domain_res}/mobile/css/1.0.0/images/wx-mini/quan/${defaultLogoName}.png`

            // 确定恒享钱
            item.Type = item.Type === 1 && item.Subtitle?.includes('恒享钱') ? -1 : item.Type

            // 商户logo处理
            // item.LogoList = CUtil.GetLogo(item, defImg)

            // 取得最小ID
            minid = minid == 0 ? item.CouponID : item.CouponID < minid ? item.CouponID : minid
          })

          // 查询已使用时，排除已过期
          // 查询已过期时，排除已使用
          list = list.filter(item => {
            if (index.UseState === -3) {
              // 已使用
              return item.UseState === 1
            }
            if (index.UseState === 3) {
              // 已过期
              return item.UseState === 2
            }
          })

          if (!(list && list.length)) {
            // 正常接口耗尽，尝试切换到 GetCoupons 补齐；补齐未启动且无已加载数据时才显示空态
            that.setData({
              isOver: true,
            })
            if (!that.trySupplement() && index.LoadDataCount === 0) {
              that.setData({
                isData: index.isDataTemp,
                hasNoData: !index.isDataTemp,
              })
            }
            return
          }
          index.isData = true
          // 设置已加载数据的数量
          index.LoadDataCount += list.length

          // 加载数据 //是否结束下拉加载数据
          that.setData({
            hasNoData: false,
            isData: true,
            cuponbagListHis: index.cuponbagListHis.concat(list),
            isOver: list.length < index.pageSize,
            minID: minid,
          })
          // 历史券数据不足一页时，尝试用 GetCoupons 补齐
          that.trySupplement()
        },
      })
    },
    // 获取分类下的券
    GetCouponByType: function () {
      let that = this,
        index = that.data,
        $mid = index.mallId
      // 判断是否还需要继续加载数据
      if (index.isOver) {
        return
      }
      index.isOver = true
      var postData = {}
      postData.MinID = index.minID
      postData.PageSize = index.pageSize
      postData.CouponTypeList = [Math.abs(index.type)] // 兼容恒享钱
      postData.SearchType = Math.abs(index.UseState)
      postData.MallID = $mid
      postData.Keyword = index.asyncSearchKeyword
      this.setSortParams(postData)
      common.invokeAPI(`${CUtil.apiDomain}/mycoupon/GetCouponByType`, postData, {
        successCallback: function (res) {
          let list = res.d || [],
            minid = 0

          list.forEach((item, list_i) => {
            // list[list_i].icon = CUtil.GetCouponTypeIcon(item.Type, item.PlatformType)
            // list[list_i].TypeDesc = CUtil.GetCouponTypeName(item.Type)
            // let defaultLogoName = item.Type == 5?'logo2':'logo', defImg = `${that.domain_res}/mobile/css/1.0.0/images/wx-mini/quan/${defaultLogoName}.png`

            // 确定恒享钱
            item.Type = item.Type === 1 && item.Subtitle?.includes('恒享钱') ? -1 : item.Type

            // 商户logo处理
            // list[list_i].LogoList = CUtil.GetLogo(item, defImg)
            // 券列表右侧描述
            let descObj = that.GetRightDesc(item)
            list[list_i].isSupportMulti = descObj.isSupportMulti
            list[list_i].isShowRight = descObj.isShowRight
            list[list_i].text = descObj.text
            list[list_i].unit = descObj.unit

            // 取得最小ID
            minid = minid == 0 ? item.CouponID : item.CouponID < minid ? item.CouponID : minid
          })

          // 查询恒享钱时，排除代金券
          // 查询代金券时，排除恒享钱
          if (index.type === -1 || index.type === 1) {
            list = list.filter(item => {
              return item.Type === index.type
            })
          }

          // 查询已使用时，排除已过期
          // 查询已过期时，排除已使用
          if (index.UseState === -3 || index.UseState === 3) {
            list = list.filter(item => {
              if (index.UseState === -3) {
                // 已使用
                return item.UseState === 1
              }
              if (index.UseState === 3) {
                // 已过期
                return item.UseState === 2
              }
            })
          }

          if (!(list && list.length)) {
            // 正常接口耗尽，尝试切换到 GetCoupons 补齐；补齐未启动且无已加载数据时才显示空态
            that.setData({
              isOver: true,
            })
            if (!that.trySupplement() && index.LoadDataCount === 0) {
              that.setData({
                isData: index.isDataTemp,
                hasNoData: !index.isDataTemp,
              })
            }
            return
          }
          index.isData = true
          // 设置已加载数据的数量
          index.LoadDataCount += list.length

          // 加载数据 //是否结束下拉加载数据
          that.setData({
            hasNoData: false,
            isData: true,
            cuponbagList: index.UseState == 1 ? index.cuponbagList.concat(list) : [],
            cuponbagListHis: Math.abs(index.UseState) == 3 ? index.cuponbagListHis.concat(list) : [],
            isOver: list.length < index.pageSize,
            minID: minid,
          })
          // 可使用 tab 且正常数据不足一页时，尝试用 GetCoupons 补齐
          that.trySupplement()
        },
      })
    },

    // 页面券类型 -> GetCoupons 的 couponModelType 映射
    // 代金券1->'1' 折扣券2->'2' 兑换券3->'3' 停车券5->'4' 全部0->''；恒享钱/优惠券/入场券无映射返回 null
    getCouponModelType (type) {
      switch (type) {
      case 0:
        return ''
      case 1:
        return '1'
      case 2:
        return '2'
      case 3:
        return '3'
      case 5:
        return '4'
      default:
        return null
      }
    },

    // 页面 UseState -> GetCoupons 的 couponStatus 映射
    // 1(可使用)->-3  -3(已使用)->1  3(已过期)->2
    getCouponStatus (useState) {
      switch (useState) {
      case 1:
        return 3
      case -3:
        return 1
      case 3:
        return 2
      default:
        return useState
      }
    },

    // 正常接口耗尽后尝试切换到 GetCoupons 补齐模式，返回是否启动了补齐
    trySupplement () {
      let index = this.data
      // 恒享钱/优惠券/入场券无对应类型，不补齐
      if (this.getCouponModelType(index.type) === null) {
        return false
      }
      // 已在补齐模式则不重复触发
      if (index.isSupplementing) {
        return false
      }
      this.setData({
        isSupplementing: true,
        supplementPageIndex: 1,
        isOver: false,
      })
      this.GetCoupons()
      return true
    },

    // GetCoupons 补齐接口（分页拉取，上拉继续翻页）
    GetCoupons () {
      let that = this,
        index = that.data,
        $mid = index.mallId
      // 判断是否还需要继续加载数据
      if (index.isOver) {
        return
      }
      index.isOver = true
      let postData = {}
      postData.MallID = $mid
      postData.mobileNumber = common.getCookie('_mobile')
      postData.couponModelType = this.getCouponModelType(index.type)
      postData.couponModelName = index.asyncSearchKeyword
      // 状态筛选：1(可使用)->-3 / -3(已使用)->1 / 3(已过期)->2
      postData.couponStatus = this.getCouponStatus(index.UseState)
      postData.pageIndex = index.supplementPageIndex
      postData.pageSize = index.supplementPageSize
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/HL/GetCoupons`, postData, {
        successCallback: function (res) {
          let list = (res.d && res.d.data) || [],
            exhausted = list.length < index.supplementPageSize,
            // 已使用/已过期 tab 补齐 -> 写入历史券列表；可使用 tab -> 写入可用券列表
            isHistory = Math.abs(index.UseState) === 3
          list.forEach(item => {
            // 标记为 GetCoupons 补齐的第三方券，走详情弹窗而非标准详情页
            item.isthridcustom = true
            // 确定恒享钱
            item.Type = item.Type === 1 && item.Subtitle?.includes('恒享钱') ? -1 : item.Type
            // 历史券补齐：补齐接口返回的是 Status，映射到列表渲染用的 UseState，使状态标签正确展示
            if (isHistory) {
              // 已使用 tab -> UseState=1(已使用)；已过期 tab -> UseState=2(已过期)
              item.UseState = index.UseState === -3 ? 1 : 2
            }
            // 券列表右侧描述
            let descObj = that.GetRightDesc(item)
            item.isSupportMulti = descObj.isSupportMulti
            item.isShowRight = descObj.isShowRight
            item.text = descObj.text
            item.unit = descObj.unit
          })

          // 查询恒享钱时，排除代金券；查询代金券时，排除恒享钱
          if (index.type === -1 || index.type === 1) {
            list = list.filter(item => {
              return item.Type === index.type
            })
          }

          // 恒享钱优先展示
          list.sort((a, b) => {
            if (a.Type === -1) {
              return -1
            } else if (b.Type === -1) {
              return 1
            } else {
              return list.indexOf(a) - list.indexOf(b)
            }
          })

          // 补齐耗尽且列表仍空 -> 显示空态
          if (!(list && list.length)) {
            if (isHistory) {
              if (index.cuponbagListHis.length === 0) {
                that.setData({
                  isOver: true,
                  isData: false,
                  hasNoData: true,
                })
              } else {
                that.setData({
                  isOver: true,
                })
              }
            } else if (index.cuponbagList.length === 0) {
              that.setData({
                isOver: true,
                isData: false,
                hasNoData: true,
              })
            } else {
              that.setData({
                isOver: true,
              })
            }
            return
          }

          // 设置已加载数据的数量
          index.LoadDataCount += list.length
          // 下一页
          index.supplementPageIndex++

          // 加载数据 //是否结束下拉加载数据
          that.setData({
            hasNoData: false,
            isData: true,
            cuponbagList: isHistory ? index.cuponbagList : index.cuponbagList.concat(list),
            cuponbagListHis: isHistory ? index.cuponbagListHis.concat(list) : index.cuponbagListHis,
            isOver: exhausted,
          })
        },
        errorCallback: function (res) {
          console.log(res)
        },
      })
    },

    // 打开下拉弹窗
    handleOpenSelectPop (e) {
      const { type } = e.currentTarget.dataset
      this.setData({
        activeSelectPop: type,
      })
    },

    // 关闭下拉弹窗
    handleCloseSelectPop () {
      this.setData({
        activeSelectPop: '',
      })
    },

    // 状态下拉切换
    handleSelectCouponStatus: function (e) {
      this.handleCloseSelectPop()
      if (this.data.currentStatus != e.currentTarget.dataset.index) {
        this.setData({
          currentStatus: e.currentTarget.dataset.index,
        })
        this.GetState(e.currentTarget.dataset.state)
      }
    },

    // 领取/过期时间下拉切换
    handleSelectCouponTime (e) {
      this.handleCloseSelectPop()
      if (this.data.currentTime != e.currentTarget.dataset.index) {
        this.setData({
          currentTime: e.currentTarget.dataset.index,
        })
        this.GetTime(e.currentTarget.dataset.time)
      }
    },

    /**
     * 点击券类型
     */
    handleSelectCouponType (e) {
      var index = e.currentTarget.dataset.index
      this.data.currentTypeItem = this.data.cuponTypeList[index]
      this.setData({
        currentTypeItem: this.data.currentTypeItem,
        indexNum: index,
      })
      this.GetType(this.data.currentTypeItem.val)
      if (index >= 3) {
        this.setData({
          scrollLeft: 300,
        })
      } else {
        this.setData({
          scrollLeft: 0,
        })
      }
    },
    loadMore () {
      let that = this,
        index = that.data
      // 已进入补齐模式 -> 继续翻页 GetCoupons（可使用 / 已使用 / 已过期 tab）
      if (index.isSupplementing) {
        that.GetCoupons()
        return
      }
      if (index.currentTypeItem.name == '全部' && index.currentStatus == 0) {
        if (!index.isInit) {
          return
        }
        that.GetNotAboutToExpireCoupon()
      } else if (index.currentTypeItem.name != '全部' && index.currentStatus == 0) {
        that.GetCouponByType()
      } else if (index.currentStatus === 1 || index.currentStatus === 2) {
        that.GetHistoryCoupon()
      }
    },
    // 通过券类型查询的数据
    GetType: function (type) {
      let that = this,
        index = that.data
      index.type = type
      that.Controllers()
    },
    // 通过券状态查询数据
    GetState: function (state) {
      let that = this,
        index = that.data
      index.UseState = state
      that.Controllers()
    },
    // 通过领取/过期时间查询数据
    GetTime: function (time) {
      let that = this,
        index = that.data
      index.time = time
      that.Controllers()
    },
    // 路由
    Controllers: function () {
      let that = this,
        index = that.data
      index.minID = 0
      index.LoadDataCount = 0
      index.isSupplementing = false
      index.supplementPageIndex = 1

      that.setData({
        isOver: false,
        isData: false,
        isDataTemp: false,
        hasNoData: false,
        cuponbagList: [],
        cuponbagListHis: [],
        isSupplementing: false,
        supplementPageIndex: 1,
      })
      if (index.type == 0 && index.UseState == 1) {
        that.GetAboutToExpireCoupon()
      } else if (index.type == 0 && Math.abs(index.UseState) == 3) {
        that.GetHistoryCoupon()
      } else {
        that.GetCouponByType()
      }
    },

    GetRightDesc: function (item) {
      let text = ''
      let unit = ''
      if (item.Type == -1 || item.Type == 1 || item.Type == 2 || item.Type == 5) {
        switch (item.Type) {
        case -1:
          text = item.ReduceMoney
          unit = '元'
          break
        case 1:
          text = item.ReduceMoney
          unit = '元'
          break
        case 2:
          text = item.DiscountAmount
          unit = '折'
          break
        case 5:
          if (item.InsteadMoney > 0) {
            unit = '元'
            text = item.InsteadMoney
          } else if (item.InsteadTime > 0) {
            text =
                item.InsteadTime % 30 == 0
                  ? item.InsteadTime % 60 == 0
                    ? (item.InsteadTime / 60.0).toFixed(0)
                    : (item.InsteadTime / 60.0).toFixed(1)
                  : item.InsteadTime
            unit = item.InsteadTime % 30 == 0 ? '小时' : '分钟'
          }
          break
        default:
          break
        }
      }
      return {
        isSupportMulti: item.Verification == 3 && item.JoinShopList != undefined && item.JoinShopList != null && item.JoinShopList.length > 1,
        isShowRight: !common.isNullOrEmpty(text),
        text: text,
        unit: unit,
      }
    },

    // 添加券按钮
    handleOpenAddCouponPop () {
      const that = this
      wx.getClipboardData({
        complete: res => {
          if (res.data && res.data.indexOf('MQM') === 0) {
            that.setData({
              addCouponPopIsShow: true,
              couponCodeIsFocus: false,
              couponCodeValue: res.data,
            })
            that.handleInputCoupon({
              detail: {
                value: res.data,
              },
            })
          } else {
            that.setData({
              addCouponPopIsShow: true,
              couponCodeIsFocus: true,
            })
          }
        },
      })
    },

    // 监听添加券弹窗中表单输入事件
    handleInputCoupon (e) {
      const val = e.detail.value.replace(/-/g, '')
      if (val) {
        this.setData({
          confirmAddBtnDisabled: false,
        })
        if (val.indexOf('MQM') === 0) {
          const valArr = val.split('')
          let valStr = ''
          for (let i = 0; i < valArr.length; i++) {
            if ((i + 1) % 4 === 0 && i + 1 !== valArr.length) {
              valStr += `${valArr[i]}-`
            } else {
              valStr += valArr[i]
            }
          }
          this.setData({
            couponCodeValue: valStr,
          })
        } else {
          this.setData({
            couponCodeValue: val,
          })
        }
      } else {
        this.setData({
          couponCodeValue: '',
          confirmAddBtnDisabled: true,
        })
      }
    },

    // 添加券弹窗中清除按钮
    handleClearInput () {
      this.setData({
        couponCodeValue: '',
        couponCodeIsFocus: true,
      })
      this.handleInputCoupon({
        detail: {
          value: '',
        },
      })
    },

    // 添加券弹窗中扫一扫按钮
    handleScan () {
      const that = this
      common.scanQRCode(res => {
        let content = ''
        if (res.result.indexOf('code=') !== -1) {
          // 结果为可扫码券码
          content = res.result.split('code=')[1]
        } else {
          // 结果为券码
          content = res.result
        }
        that.setData({
          couponCodeValue: content,
          couponCodeIsFocus: true,
        })
        that.handleInputCoupon({
          detail: {
            value: content,
          },
        })
      })
    },

    // 添加券弹窗中放弃按钮
    handleCloseAddCouponPop () {
      this.setData({
        addCouponPopIsShow: false,
        addCouponPopFormValidateIsPass: true,
        addCouponPopFormValidateFailText: '',
      })
      this.handleClearInput()
    },

    // 添加券弹窗中确认添加按钮
    handleConfirmAdd () {
      if (this.data.confirmAddBtnLoading) {
        return
      }
      this.setData({
        confirmAddBtnLoading: true,
      })
      let postData = {},
        that = this,
        index = that.data
      postData.Code = index.couponCodeValue.replace(/-/g, '') // 去掉"-"后的值才是真正的提交券码
      postData.MallID = index.mallId
      common.invokeAPI(`${app.globalData.domain}api/couponcodeexport/codeexchange/exchange`, postData, {
        successCallback: function (res) {
          that.setData({
            confirmAddBtnLoading: false,
          })
          if (res.m === 1 && res.d.bizCode === 1) {
            // 添加成功
            const data = common.transformObjectPropertyFirstWordToUpperCase(res.d.data.couponRuleDetailDto) // 这个接口返回的字段首字母不是大写的，需要这个方法转一下才能统一
            data.CouponID = data.CouponId // 统一方法转完之后发现 券ID 这个字段比较特殊，需要CouponID这样子，因此特殊处理下这一个字段

            data.isNew = true // 手动添加的券

            data.icon = CUtil.GetCouponTypeIcon(data.Type, data.PlatformType)
            data.TypeDesc = CUtil.GetCouponTypeName(data.Type)
            const defaultLogoName = data.Type == 5 ? 'logo2' : 'logo',
              defImg = `${that.domain_res}/mobile/css/1.0.0/images/wx-mini/quan/${defaultLogoName}.png`

            data.LogoList = CUtil.GetLogo(data, defImg) // 商户logo处理

            const descObj = that.GetRightDesc(data) // 券列表右侧描述
            data.isSupportMulti = descObj.isSupportMulti
            data.isShowRight = descObj.isShowRight
            data.text = descObj.text
            data.unit = descObj.unit

            that.setData({
              cuponbagList: [data].concat(that.data.cuponbagList),
              isData: true,
              hasNoData: false,
            })
            that.handleCloseAddCouponPop()
          } else {
            // 添加失败
            that.setData({
              addCouponPopFormValidateIsPass: false,
              addCouponPopFormValidateFailText: res.d.msg,
            })
          }
        },
      })
    },

    // 动态设置订阅消息提示栏是否显示
    async setSubscribeMsgIsShow () {
      const needReAuth = await common.getSubscribeMessageAuth({ msgkey: 1100 })
      const subscribeMsgIsShow = needReAuth && this.data.subscribeMessageConfig.find(item => item.msgkey === 1100).template
      this.setData({
        subscribeMsgIsShow,
      })
    },

    // 券列表项点击：第三方券不跳标准详情页，仅靠按钮弹窗查看
    handleCouponTap (e) {
      const ds = e.currentTarget.dataset
      const list = ds.listIndex === '1' ? this.data.cuponbagListHis : this.data.cuponbagList
      const item = list[ds.index]
      if (item && item.isthridcustom) {
        return
      }
      this.gotoPage(e)
    },

    // 打开第三方券详情弹窗（GetCoupons 补齐的券）
    handleOpenDetailPop (e) {
      const ds = e.currentTarget.dataset
      const list = ds.listIndex === '1' ? this.data.cuponbagListHis : this.data.cuponbagList
      const item = list[ds.index]
      if (!item) {
        return
      }
      const gd = getApp().globalData
      // 第三方券二维码内容用 CouponQrCodeContent 字段生成（而非 VCode）
      let qrcodeUrl = ''
      if (item.CouponQrCodeContent) {
        const w = rpx2px(368).toFixed(0)
        qrcodeUrl = `${gd.domain}a/home/${gd.mallId}/service/CreateQrCode?code=${item.CouponQrCodeContent}&w=${w}&h=${w}`
      }
      // 使用条件文案
      let useConditionDesc = ''
      if (item.UseConditionsType === 1) {
        useConditionDesc = `满${item.UseConditionsAmount || 0}元可用`
      } else if (item.UseConditionsType === 2) {
        useConditionDesc = '无门槛'
      }
      // 停车费描述
      let parkingFeeDesc = ''
      if (item.ParkingFeeType === 2) {
        parkingFeeDesc = `${item.ParkingFeeValue || 0}元`
      } else if (item.ParkingFeeType === 1) {
        parkingFeeDesc = `${item.ParkingFeeValue || 0}小时`
      } else if (item.ParkingFeeType === 3) {
        parkingFeeDesc = `${item.ParkingFeeValue || 0}分钟`
      }
      // 券类型文案
      const typeDescMap = { 1: '代金券', 2: '折扣券', 3: '礼品兑换券', 4: '停车券', 5: '第三方礼品券' }
      const typeDesc = typeDescMap[item.CouponModelType] || ''
      // 富文本字段处理
      const couponDiscountDetails = item.CouponDiscountDetails
        ? common.formatRichText(`<div style="word-break: break-word;white-space: pre-wrap;">${item.CouponDiscountDetails}</div>`)
        : ''
      const couponUsageInstructions = item.CouponUsageInstructions
        ? common.formatRichText(`<div style="word-break: break-word;white-space: pre-wrap;">${item.CouponUsageInstructions}</div>`)
        : ''
      // 有效期描述
      let validityDesc = ''
      if (item.EnableTime && item.OverdueTime) {
        validityDesc = `${common.dateFormat(item.EnableTime, 'yyyy-MM-dd')} ~ ${common.dateFormat(item.OverdueTime, 'yyyy-MM-dd')}`
      } else if (item.TimeDesc) {
        validityDesc = item.TimeDesc
      }
      // 券状态文案
      const statusMap = { 1: '可使用', 2: '已使用', 3: '已过期', 4: '已作废', 5: '已冻结' }
      const statusDesc = statusMap[item.Status] || ''
      // 二维码上叠加的状态遮罩：已使用/已过期时盖住二维码（参考 details.wxml status-mask）
      let statusMaskType = ''
      if (item.Status === 2) {
        statusMaskType = 'used'
      } else if (item.Status === 3) {
        statusMaskType = 'expired'
      }

      this.setData({
        detailPopIsShow: true,
        detailPopData: {
          Name: item.CouponModelName || item.Name || '',
          TypeDesc: typeDesc,
          text: item.text,
          unit: item.unit,
          isShowRight: item.isShowRight,
          CouponThumbnailUrl: item.CouponThumbnailUrl || '',
          CouponCode: item.VCode || '',
          qrcodeUrl,
          validityDesc,
          statusDesc,
          statusMaskType,
          useConditionDesc,
          parkingFeeDesc,
          DiscountValueDesc: item.DiscountValueDesc || '',
          CouponDiscountDetails: couponDiscountDetails,
          CouponUsageInstructions: couponUsageInstructions,
        },
      })
    },

    // 关闭第三方券详情弹窗
    handleCloseDetailPop () {
      this.setData({
        detailPopIsShow: false,
      })
    },

    // 订阅消息
    handleSubscribeMsg (e) {
      setTimeout(() => {
        // 动态设置订阅消息提示栏是否显示
        this.setSubscribeMsgIsShow()
      }, 500)
    },

    // 点击搜索栏
    handleSearchPanelOpen () {
      this.setData({
        searchPanelIsShow: true,
        searchInputFocus: true,
        asyncSearchKeyword: this.data.listShowSearchKeyword,
      })
    },

    // 点击搜索栏清除按钮
    handleSearchKeywordDel () {
      const that = this
      this.setData(
        {
          asyncSearchKeyword: '',
        },
        function () {
          that.handleSearchPanelConfirm()
        }
      )
    },

    // 搜索面板返回按钮
    handleSearchPanelClose () {
      this.setData({
        searchPanelIsShow: false,
      })
    },

    // 搜索面板触发input
    handleSearchPanelInput (e) {
      const { value } = e.detail
      this.setData({
        asyncSearchKeyword: value.replace(/(^\s*)|(\s*$)/g, ''),
      })
    },

    // 搜索面板触发搜索
    handleSearchPanelConfirm () {
      this.setData({
        listShowSearchKeyword: this.data.asyncSearchKeyword,
        searchPanelIsShow: false,
      })
      this.Controllers()
      // 缓存历史搜索
      if (this.data.asyncSearchKeyword) {
        this.data.couponHistorySearch.forEach((item, index) => {
          if (item === this.data.asyncSearchKeyword) {
            this.data.couponHistorySearch.splice(index, 1)
          }
        })
        this.data.couponHistorySearch.unshift(this.data.asyncSearchKeyword)
        this.data.couponHistorySearch = this.data.couponHistorySearch.slice(0, 5)
        this.setData({
          couponHistorySearch: this.data.couponHistorySearch,
        })
        wx.setStorageSync('couponHistorySearch', JSON.stringify(this.data.couponHistorySearch))
      }
    },

    // 搜索面板触发历史关键词搜索
    handleSearchPanelHistoryItem (e) {
      const that = this
      const { keyword } = e.target.dataset
      this.setData(
        {
          asyncSearchKeyword: keyword,
        },
        function () {
          that.handleSearchPanelConfirm()
        }
      )
    },

    // 搜索面板触发历史关键词清空
    handleSearchPanelHistoryDel () {
      this.data.couponHistorySearch = []
      this.setData({
        couponHistorySearch: this.data.couponHistorySearch,
      })
      wx.setStorageSync('couponHistorySearch', JSON.stringify(this.data.couponHistorySearch))
    },
  })
)
