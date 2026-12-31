import {getCouponCenterRuleList} from '../apis/couponCenter'
import {getRuleByPutIDs} from '../apis/coupon'
import common from '../../utils/common'
import api from '../../utils/config/api'
function getLogo (item) {
  const {domain_res : domainRes} = getApp().globalData
  const {Type: cvrType,Verification :verification,MallLogo: mallLogo, JoinShopList:joinShopList} = item
  let defaultLogoName = cvrType === 5 ? 'logo2' : 'logo'
  let defImg = `${domainRes}/mobile/css/1.0.0/images/wx-mini/quan/${defaultLogoName}.png`

  if (cvrType !== 5) {
    if (verification === 2 || (verification === 3 && (!joinShopList || joinShopList.length > 1))) {
      return mallLogo || defImg
    } else {
      console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', joinShopList)
      return joinShopList?.length > 0 ? joinShopList[0].Logo : defImg
    }
  }
  return defImg
}




export default Behavior({
  data: {
    captchkeyData: {
      isShow: false,
      captch: '',
      captchkey: '',
      inputText: '',
      itemData: '',
      title: '输入验证码',
    },
  },
  methods: {
    getRuleByPutIDsApi (ids) {
      if(ids.length === 0) {
        return
      }
      getRuleByPutIDs({
        PICMIDList: ids,
      }).then(res => {
        if(!res.d) {
          return
        }
        const list = res.d
        const {couponList} = this.data
        list.forEach((n) => {
          let index = couponList.findIndex(m => n.PICMID === m.putInId)
          if(index !== -1) {
            couponList[index] = {
              ...n,
              logoImg: getLogo(n),
              ...(couponList[index] || {}),
              JoinShopList: n.JoinShopList || [],
            }
          }
        })
        this.setData({
          couponList,
        })
      })
    },
    resetCouponModal () {
      this.data.toastData = {}
      this.setData({
        toastData: {},
      })
    },
    getCouponList (clearList, shopId) {

      if(clearList) {
        this.data.couponList = []
      }
      const { pageIndex, pageSize, subCategorySelected, subCategoryList, couponList } = this.data
      getCouponCenterRuleList({
        pageIndex,
        pageSize,
        tagId: subCategoryList?.[subCategorySelected]?.id,
        shopId,
      }).then(res => {
        this.setGetDataProcess(false)
        wx.stopPullDownRefresh()
        if(res.d.bizCode !== 1) {
          return
        }
        const addList = res.d?.data?.ruleList?.map(n => ({
          ...n,
          endTime: common.dateFormat(n.endTime, 'yyyy.MM.dd'),
          startTime: common.dateFormat(n.startTime, 'yyyy.MM.dd'),
        })) || []
        this.getRuleByPutIDsApi(addList.map(n => n.putInId))
        this.setData({
          isLoadedAll: addList?.length < pageSize,
          couponList: couponList.concat(addList),
          primaryCategorySelected: this.data.primaryCategorySelected,
        })
      }).catch(() => {
        wx.stopPullDownRefresh()
        this.setGetDataProcess(false)
      })
    },
    clickReceive: function (e) {
      let item = e.detail
      if (item.disabled) {
        return
      }
      this.setData({
        ['captchkeyData.itemData']: item,
      })
      if (this.openHighVerify) {
        this.setData({
          ['captchkeyData.isShow']: true,
        })
        this.refreshCaptch()
        return
      }
      this.handleSubmitFn(item)

    },
    handleSubmitFn (item) {
      let self = this
      let ruleID = item.id
      let postData = {
        mallId: getApp().globalData.mallId,
        ruleId: ruleID,
        graphicVCode: self.data.captchkeyData.inputText,
        keyWord: self.data.captchkeyData.captchkey,
        graphicType: 2,
        scene: 7,
      }
      var url = `${api.ApiRootUrl_Cougethub}order/submit`
      common.invokeAPI(url, postData, {
        successCallback: function (res) {
          self.setData({
            ['captchkeyData.inputText']: '',
            ['captchkeyData.captchkey']: '',
          })
          if (res?.m === 1 && res?.d?.bizCode === 1) {
            self.setData({
              isReceivePop: true,
            })
            self.setData({
              pageIndex: 1,
              loadmsg: '加载中',
              dataNone: 'none',
              _loadlist: true, // 是否加载列表，如果列表已到达尾部，不需要再加载
              loading: false,// 加载状态
              listdata: [], // 清空列表
              customQuanData: {},
            })
            self.getList(true)
          } else if (res?.d.bizCode === 9) {
            // 没有输入验证码
            self.setData({
              ['captchkeyData.isShow']: true,
            })
            self.refreshCaptch()
          } else if (res?.d.bizCode === 10) {
            // 验证码错误
            self.setData({
              ['captchkeyData.isShow']: true,
              ['captchkeyData.title']: '验证码输入错误，请重新输入',
            })
            self.refreshCaptch()
          } else {
            common.showToast(res.d.msg)
          }
        },
        errorCallback (res) {
          self.setData({
            ['captchkeyData.inputText']: '',
            ['captchkeyData.captchkey']: '',
          })
          common.showToast(res.e)
        },
      })
    },
    // 图形验证码
    CaptchTextarea: function (e) {
      let self = this
      var msg = e.detail.value
      self.setData({
        ['captchkeyData.inputText']: msg,
      })
    },
    cancel: function () {
      let self = this
      self.setData({
        captchkeyData: {
          isShow: false,
          captch: '',
          captchkey: '',
          inputText: '',
          itemData: {},
          title:'请输入验证码',
        },
      })
    },
    confirm: function (e) {
      let self = this
      self.setData({
        ['captchkeyData.isShow']: false,
      })
      self.handleSubmitFn(self.data.captchkeyData.itemData)

    },
    refreshCaptch: function () {
      var self = this
      var postData = {
        MallId: getApp().globalData.mallId,
        type: 2,
        Scene: 7,
        width: 60,
        Height: 30,
      }
      common.invokeAPI(`${api.ApiRootUrl_User}GraphicVcode/Get`, postData, {
        successCallback: function (res) {
          if (res != null && res.d != null) {
            self.setData({
              ['captchkeyData.captchkey']: res.d.Keyword,
              ['captchkeyData.captch']: res.d.Image,
            })
          }
        },
      })
    },
    closeReceivePop: function () {
      this.setData({
        isReceivePop: false,
      })
    },
    // 领取记录
    recordsBtn: function () {
      this.setData({
        isReceivePop: false,
      })
      const {domain, mallId} = getApp().globalData
      let url = `${domain}a/hui/${mallId}/promotion/prizelist?pageType=couponCenter`
      common.goRoutePage(url)
    },

    showToastCoupon: function (e) {
      const {item} = e.currentTarget.dataset
      this.setData({
        toastData: {
          quanExtData: {
            text: '立即领取',
            isShowGetCouponBtn: true,
            ...item,
          },
          toastType: 1,
          id: item.CouponRuleID,
        },
      })
    },
  },
})
