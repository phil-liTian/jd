const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const CUtil = require('../utils/CUtil.js')
const app = getApp()
import {queryCouponList} from '../../../extra/apis/coupon'
import {goBack} from '../../../extra/extraUtils/extraUtils'

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      cuponTabsData: [
        {
          name: '可用券',
          state: 1,
        },
        {
          name: '历史券',
          state: 3,
        },
      ],
      currentTab: '0',
      cuponTypeList: [
        {
          name: '所有券',
          val: 0,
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
        name: '所有券',
        val: 0,
      },
      checkTypeItem: {},
      showTypePicker: true,

      // cuponTypes: ['所有券', '代金券', '折扣券', '兑换券', '优惠券', '停车券', '入场券'],
      // index: 0,
      // currentType: ['所有券'],
      // checkType: [],

      cuponbagList: [], //可用券
      cuponbagListHis: [], //历史券

      //每页显示的数量
      pageSize: 20,
      //第一页
      pageIndex: 1,
      //最小ID
      minID: 0,
      //是否有数据
      isData: false,
      //是否结束加载数据
      isOver: false,
      //券类型 0：代表全部
      type: 0,
      //券状态 1：代表可用券 3：代表历史券
      UseState: 1,
      //已加载数据数量
      LoadDataCount: 0,
      //是否已调用过初始化方法
      isInit: false,
      //即将过期的券是否有数据
      isAboutToExpireCoupon: false,

      isScroll: false,
      isDataTemp: false,
      isShowX: false,
      isShow: false,
      isShowD: false,

      loading: false, //上拉加载更多的loading
      refreshLoading: false, //下拉刷新页面的loading
      windowHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44,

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

      //埋点信息
      _st_data: {
        _cp: 'wsk_coupon/',
        _signid: 0,
        _tit: '',
      },
      currentGetCoupon: [], //最新获取的券
    },
    headBackEvent () {
      if(this.data.UseState === 1){
        goBack()
      }else{
        this.setData({
          UseState: 1,
          currentTab: 0,
        })
      }
    },
    initList: function () {
      this.setData({
        refreshLoading: true,
      })
      this._pullRefresh()
      setTimeout(() => {
        this.setData({
          //list: [],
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
        longagoUrl: `${CUtil.mDomain}/${getApp().globalData.mallId}/mycoupon/longAgo`,
        isIphoneX: getApp().globalData.isIphoneX || false,
        couponHistorySearch: JSON.parse(wx.getStorageSync('couponHistorySearch') || '[]'),
      })
      this.data.isInit = true
      this.data.checkTypeItem = this.data.cuponTypeList[0]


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
    //阻止滚动的空函数
    preventTouchMove () {},
    changeData () {
      this.setData({
        currentTab: '0',
        //最小ID
        minID: 0,
        //是否有数据
        isData: false,
        //是否结束加载数据
        isOver: false,
        isScroll: false,
        isDataTemp: false,
        cuponbagList: [], //可用券
        cuponbagListHis: [], //历史券
        //已加载数据数量
        LoadDataCount: 0,
        //从详情页返回，修改了记录
        isReturn: true,
      })
    },
    onShow: function () {
      if (this.data.isReturn) {
        this.data.isReturn = false
        this.Controllers()
      }

      // code在onLoad中已使用即立马清掉
      // 路径中没有code则读取用户剪切板中的信息是否为MNM开头的字符串，是的话自动带入并打开添加券弹窗
      if (this.data.code) {
        this.setData({
          code: null,
        })
      }
      //删除自动输入MQM的券码交互代码zzk2024-05-09

      // 动态设置订阅消息提示栏是否显示
      this.setSubscribeMsgIsShow()
      //获取最近获取的券
      this.getCurrentCoupon()
    },
    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    // onPullDownRefresh: function () {
    //   this._pullRefresh();
    // },
    _pullRefresh () {
      wx.stopPullDownRefresh()
      this.setData({
        //currentTab: '0',
        cuponbagList: [], //可用券
        cuponbagListHis: [], //历史券
        //最小ID
        minID: 0,
        //是否有数据
        isData: false,
        //是否结束加载数据
        isOver: false,
        pageIndex: 1,
        //券类型 0：代表全部
        // type: 0,
        // //券状态 1：代表可用券 3：代表历史券
        // UseState: 1,
        // //已加载数据数量
        // LoadDataCount: 0,
        // checkTypeItem: this.data.cuponTypeList[0],
        // currentTypeItem: {
        //   name: '所有券',
        //   val: 0
        // }
      })
      this.data.isInit = true
      this.Controllers()
    },
    //获取即将到期的券
    GetAboutToExpireCoupon () {
      let postData = {},
        that = this,
        index = that.data
      postData.PageSize = 999
      postData.PageType = 2
      postData.PageIndex = 1
      postData.MallID = index.mallId
      postData.Keyword = index.asyncSearchKeyword
      common.invokeAPI(`${CUtil.apiDomain}/mycoupon/GetAboutToExpireCoupon`, postData, {
        successCallback: function (res) {
          if (res.d != null) {
            index.isDataTemp = true
            let list = res.d
            list.forEach(item => {
              item.icon = CUtil.GetCouponTypeIcon(item.Type, item.PlatformType)
              item.TypeDesc = CUtil.GetCouponTypeName(item.Type)
              item.toExpire = true
              let defaultLogoName = item.Type == 5 ? 'logo2' : 'logo',
                defImg = `${that.domain_res}/mobile/css/1.0.0/images/wx-mini/quan/${defaultLogoName}.png`

              //商户logo处理
              item.LogoList = CUtil.GetLogo(item, defImg)
              //券列表右侧描述
              let descObj = CUtil.GetRightDesc(item)
              item.isSupportMulti = descObj.isSupportMulti
              item.isShowRight = descObj.isShowRight
              item.text = descObj.text
              item.unit = descObj.unit
            })
            console.log(list)

            //加载数据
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
    //获取非即将到期的券
    GetNotAboutToExpireCoupon: function () {
      let that = this,
        index = that.data,
        $mid = index.mallId
      //判断是否还需要继续加载数据
      if (index.isOver) {
        return
      }
      index.isOver = true
      let postData = {}
      postData.PageType = 2
      postData.PageIndex = index.pageIndex
      postData.PageSize = index.pageSize
      postData.MallID = $mid
      postData.Keyword = index.asyncSearchKeyword
      common.invokeAPI(`${CUtil.apiDomain}/mycoupon/GetAboutCoupon`, postData, {
        successCallback: function (res) {
          if (!(res.d && res.d.length)) {
            let opt = {
              isOver: true,
            }
            if (index.LoadDataCount == 0) {
              (opt.isData = index.isDataTemp), (opt.hasNoData = !index.isDataTemp)
            }
            that.setData(opt)
            return
          }
          let len = res.d.length,
            list = res.d,
            minid = 0
          //设置已加载数据的数量
          index.LoadDataCount += len
          list.forEach(item => {
            item.icon = CUtil.GetCouponTypeIcon(item.Type, item.PlatformType)
            item.TypeDesc = CUtil.GetCouponTypeName(item.Type)
            let defaultLogoName = item.Type == 5 ? 'logo2' : 'logo',
              defImg = `${that.domain_res}/mobile/css/1.0.0/images/wx-mini/quan/${defaultLogoName}.png`

            //商户logo处理
            item.LogoList = CUtil.GetLogo(item, defImg)
            //券列表右侧描述
            let descObj = CUtil.GetRightDesc(item)
            item.isSupportMulti = descObj.isSupportMulti
            item.isShowRight = descObj.isShowRight
            item.text = descObj.text
            item.unit = descObj.unit
            //取得最小ID
            minid = minid == 0 ? item.CouponID : item.CouponID < minid ? item.CouponID : minid
          })
          console.log('---------------------', index.cuponbagList.concat(list))
          //加载数据 //是否结束下拉加载数据
          that.setData({
            hasNoData: false,
            isData: true,
            cuponbagList: index.cuponbagList.concat(list),
            isOver: len < index.pageSize,
            minID: minid,
            pageIndex: ++index.pageIndex,
          })
        },
      })
    },
    //获取历史券
    GetHistoryCoupon: function () {
      let that = this,
        index = that.data,
        $mid = index.mallId
      //判断是否还需要继续加载数据
      if (index.isOver) {
        return
      }
      index.isOver = true
      var postData = {}
      postData.PageSize = index.pageSize
      postData.PageType = 2
      postData.PageIndex = index.pageIndex

      if (index.type > 0) {
        postData.CouponTypeList = [index.type]
      }
      postData.MallID = $mid
      postData.Keyword = index.asyncSearchKeyword
      common.invokeAPI(`${CUtil.apiDomain}/mycoupon/GetHistoryCoupon`, postData, {
        successCallback: function (res) {
          if (!(res.d && res.d.length)) {
            let opt = {
              isOver: true,
            }
            if (index.LoadDataCount == 0) {
              (opt.isData = index.isDataTemp), (opt.hasNoData = !index.isDataTemp)
            }
            that.setData(opt)
            return
          }
          index.isData = true
          let len = res.d.length,
            list = res.d,
            minid = 0
          //设置已加载数据的数量
          index.LoadDataCount += len
          list.forEach(item => {
            item.icon = CUtil.GetCouponTypeIcon(item.Type, item.PlatformType)
            item.TypeDesc = CUtil.GetCouponTypeName(item.Type)
            let defaultLogoName = item.Type == 5 ? 'logo2' : 'logo',
              defImg = `${that.domain_res}/mobile/css/1.0.0/images/wx-mini/quan/${defaultLogoName}.png`

            //商户logo处理
            item.LogoList = CUtil.GetLogo(item, defImg)

            //取得最小ID
            minid = minid == 0 ? item.CouponID : item.CouponID < minid ? item.CouponID : minid
          })
          //加载数据 //是否结束下拉加载数据
          that.setData({
            hasNoData: false,
            isData: true,
            cuponbagListHis: index.cuponbagListHis.concat(list),
            isOver: len < index.pageSize,
            minID: minid,
            pageIndex: ++index.pageIndex,
          })
        },
      })
    },
    //获取分类下的券
    GetCouponByType: function () {
      let that = this,
        index = that.data,
        $mid = index.mallId
      //判断是否还需要继续加载数据
      if (index.isOver) {
        return
      }
      index.isOver = true
      var postData = {}
      postData.PageType = 2
      postData.PageIndex = index.pageIndex
      postData.PageSize = index.pageSize
      postData.CouponTypeList = [index.type]
      postData.SearchType = index.UseState
      postData.MallID = $mid
      postData.Keyword = index.asyncSearchKeyword
      common.invokeAPI(`${CUtil.apiDomain}/mycoupon/GetCouponByType`, postData, {
        successCallback: function (res) {
          if (!(res.d && res.d.length)) {
            let opt = {
              isOver: true,
            }
            if (index.LoadDataCount == 0) {
              (opt.isData = index.isDataTemp), (opt.hasNoData = !index.isDataTemp)
            }
            that.setData(opt)
            return
          }
          index.isData = true
          let len = res.d.length,
            list = res.d,
            minid = 0
          //设置已加载数据的数量
          index.LoadDataCount += len
          list.forEach((item, list_i) => {
            list[list_i].icon = CUtil.GetCouponTypeIcon(item.Type, item.PlatformType)
            list[list_i].TypeDesc = CUtil.GetCouponTypeName(item.Type)
            let defaultLogoName = item.Type == 5 ? 'logo2' : 'logo',
              defImg = `${that.domain_res}/mobile/css/1.0.0/images/wx-mini/quan/${defaultLogoName}.png`
            //商户logo处理
            list[list_i].LogoList = CUtil.GetLogo(item, defImg)
            //券列表右侧描述
            let descObj = CUtil.GetRightDesc(item)
            list[list_i].isSupportMulti = descObj.isSupportMulti
            list[list_i].isShowRight = descObj.isShowRight
            list[list_i].text = descObj.text
            list[list_i].unit = descObj.unit

            //取得最小ID
            minid = minid == 0 ? item.CouponID : item.CouponID < minid ? item.CouponID : minid
          })

          //加载数据 //是否结束下拉加载数据
          that.setData({
            hasNoData: false,
            isData: true,
            cuponbagList: index.UseState == 1 ? index.cuponbagList.concat(list) : [],
            cuponbagListHis: index.UseState == 3 ? index.cuponbagListHis.concat(list) : [],
            isOver: len < index.pageSize,
            minID: minid,
            pageIndex: ++index.pageIndex,
          })
        },
      })
    },
    hidePick (e) {
      this.changetype(false)
    },
    //tab切换
    checkedTypenav: function (e) {
      if (this.data.currentTab != e.currentTarget.dataset.index) {
        this.setData({
          currentTab: e.currentTarget.dataset.index,
          UseState: e.currentTarget.dataset.state,
        })
        console.log(e.currentTarget.dataset.state)
        this.GetState(e.currentTarget.dataset.state)
      }
    },
    changetypeT (e) {
      this.changetype(true)
    },
    /**
     * 选择券类型
     */
    changetype (isShow) {
      // this.setData({
      //   showTypePicker: !this.data.showTypePicker
      // })
      const that = this
      if (isShow) {
        that.setData({
          showTypePicker: false,
          isShowX: isShow,
          pageIndex: 1,
          isShowD: false,
        })
        setTimeout(function () {
          that.setData({
            isShow: isShow,
          })
        }, 100)
      } else {
        that.setData({
          isShowX: isShow,
          isShowD: true,
        })
        setTimeout(function () {
          that.setData({
            showTypePicker: true,
            isShowD: false,
            isShow: isShow,
          })
        }, 250)
      }
    },

    /**
     * 滑动获取当前券
     */
    bindChange (e) {
      const val = e.detail.value
      this.setData({
        //checkType: this.data.cuponTypes[val[0]],
        checkTypeItem: this.data.cuponTypeList[val[0]],
      })
    },

    /**
     * 取消
     */
    cancelfuc () {
      // this.setData({
      //   showTypePicker: !this.data.showTypePicker
      // })
      this.changetype(false)
    },

    /**
     * 确定
     */
    submitfuc () {
      if (this.data.isScroll) {
        return
      }
      this.setData({
        showTypePicker: !this.data.showTypePicker,
        //currentType: this.data.checkType,
        currentTypeItem: this.data.checkTypeItem,
      })
      this.GetType(this.data.currentTypeItem.val)
    },
    loadMore () {
      // let that = this,
      //   index = that.data
      // if (index.currentTypeItem.name == '所有券' && index.currentTab == 0) {
      //   if (!index.isInit) {
      //     return
      //   }
      //   that.GetNotAboutToExpireCoupon()
      // } else if (index.currentTypeItem.name != '所有券' && index.currentTab == 0) {
      //   that.GetCouponByType()
      // } else if (index.currentTab == 1) {
      //   that.GetHistoryCoupon()
      // }
      if(this.data.isOver) {
        return
      }

      this.data.pageIndex += 1
      this.Controllers()
    },
    //通过券类型查询的数据
    GetType: function (type) {
      let that = this,
        index = that.data
      index.type = type
      that.Controllers()
    },
    //通过券状态查询数据
    GetState: function (state) {
      let that = this,
        index = that.data
      index.UseState = state
      that.Controllers()
    },
    tabChagne ({detail : {categoryId, subCategoryId}}) {
      this.setData({
        categoryId,
        subCategoryId,
      })
      this.Controllers()
    },
    Controllers () {
      const {categoryId, subCategoryId, listShowSearchKeyword } = this.data
      queryCouponList({
        couponName:this.data.UseState === 1 ? listShowSearchKeyword : '',
        itemId: !listShowSearchKeyword && this.data.UseState === 1 ? (subCategoryId || categoryId ) : '', 
        status: this.data.UseState === 1 ? 0 : 1,
        pageIndex: this.data.pageIndex,
        pageSize: this.data.pageSize,
      }).then(res => {
        if(res.d.bizCode !== 1){
          return
        }
        const couponList = res.d.data || []
        const now = new Date()
        this.setData({
          couponList: couponList?.map(n => {
            const {enableTime, overdueTime} = n
            const enableTimeDate = new Date(enableTime)
            const overdueTimeDate = new Date(overdueTime)
            
            // 计算48小时的时间差（毫秒）
            const fortyEightHours = 24 * 7 * 60 * 60 * 1000
            const timeUntilExpiry = overdueTimeDate.getTime() - now.getTime()
            
            let timeDesc
            if (n.useState === 1) {
              timeDesc = '已使用'
            } else if (now < enableTimeDate) {
              timeDesc = `将于${common.dateFormat(enableTimeDate, 'yyyy-MM-dd')}生效`
            } else if (now > overdueTimeDate) {
              timeDesc = '已过期'
            } else if (timeUntilExpiry <= fortyEightHours) {
              // 48小时内将要过期
              timeDesc = `将于${common.dateFormat(overdueTime, 'yyyy-MM-dd')}到期`
            } else {
              // 超过48小时，显示有效期至
              timeDesc = `有效期至 ${common.dateFormat(overdueTime, 'yyyy-MM-dd')}`
            }
            
            return {
              ...n,
              rightDesc: this.GetRightDesc(n),
              buttonText: n.useState === 1 ? '已使用' : now < enableTimeDate ? '待生效' : now > overdueTimeDate ? '已过期' : '去使用',
              historyIcon: this.data.UseState !== 1 ? 'https://i1.mallcoo.cn/sp_mall/8c63b626-3e57-4da6-8d39-4d013a2051ef.png' : '',
              timeDesc,
            }
          }),
          isData: couponList.length > 0,
          isOver: couponList.length < this.data.pageSize,
          hasNoData:  couponList.length === 0,
        })
      })
    },
    GetRightDesc: function (item) {
      let text = ''
      let unit = ''
      if (item.type == 1 || item.type == 2 || item.type == 5) {
        switch (item.type) {
        case 1:
          text = item.reduceMoney
          unit = '元'
          break
        case 2:
          text = item.discountAmount
          unit = '折'
          break
        case 5:
          if (item.insteadMoney > 0) {
            unit = '元'
            text = item.insteadMoney
          } else if (item.insteadTime > 0) {
            text = (item.insteadTime % 30 == 0 ? (item.insteadTime % 60 == 0 ? (item.insteadTime / 60.0).toFixed(0) : (item.insteadTime / 60.0).toFixed(1)) : item.insteadTime)
            unit = (item.insteadTime % 30 == 0 ? '小时' : '分钟')
          }
          break
        default: ''
        }
      }
      return {
        isSupportMulti: (item.Verification == 3 && item.JoinShopList != undefined && item.JoinShopList != null && item.JoinShopList.length > 1),
        isShowRight: !common.isNullOrEmpty(text),
        text: text,
        unit: unit,
      }
    },
    //路由
    // Controllers: function () {
    //   let that = this,
    //     index = that.data
    //   index.minID = 0
    //   index.LoadDataCount = 0

    //   that.setData({
    //     isOver: false,
    //     isData: false,
    //     isDataTemp: false,
    //     hasNoData: false,
    //     cuponbagList: [],
    //     cuponbagListHis: [],
    //     pageIndex: 1,
    //   })
    //   if (index.type == 0 && index.UseState == 1) {
    //     that.GetNotAboutToExpireCoupon()
    //   } else if (index.type == 0 && index.UseState == 3) {
    //     that.GetHistoryCoupon()
    //   } else {
    //     that.GetCouponByType()
    //   }
    // },
    start (e) {
      this.setData({
        isScroll: true,
      })
    },
    end (e) {
      this.setData({
        isScroll: false,
      })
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

            data.LogoList = CUtil.GetLogo(data, defImg) //商户logo处理

            const descObj = CUtil.GetRightDesc(data) //券列表右侧描述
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
      const templist = this.data.subscribeMessageConfig.find(item => item.msgkey === 1100).template
      const subscribeMsgIsShow = needReAuth && templist?.templateList?.length > 0
      this.setData({
        subscribeMsgIsShow,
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
    //获取最近获取的券
    getCurrentCoupon () {
      this.setData({
        currentGetCoupon: [],
      })
      common.invokeAPI(
        `${CUtil.mDomain}/api/MyCoupon/GetMyCouponLatestRuleList`,
        {
          mallID: this.data.mallId,
          userId: '',
          platformTypeList: [],
        },
        {
          successCallback: res => {
            console.log('resdddd', res)
            if (res?.m === 1 && res?.d?.length) {
              res.d.forEach(item=>{
                item.showName = item.Name?.length > 20 ? `${item.Name.slice(0, 20)}...` : item.Name         
              })
              this.setData({
                currentGetCoupon: res.d,
              })
            }
          },
        }
      )
    },
  })
)
