import common from '../../utils/common'
import {getBaseUserInfo, isDoubleMember} from '../apis/user/index'
import {getModulesByName} from '../apis/common'
import getDoubleMemberUrl from '../extraUtils/getDoubleMemberUrl'
import {getBindCarInfoMin} from  '../apis/park'
import siteCommon from '../../utils/config/site'
export default Behavior({
  methods: {
    getOpenId () {
      const options = this.options || {}
      /* 判断是否有openId */
      const mid = getApp().globalData.mallId
      let wxOpenID = common.getWxOpenId(mid) || ''
      if (!wxOpenID) {
        if (options && options._wxOpenID) {
          wxOpenID = options._wxOpenID
          common.setWxOpenId(wxOpenID)
        }else if(!options.fromRedirect) {
          common.goRoutePage(this.getOpenUrl(), 'redirectTo', true)
          return
        }
      }
      this.data.wxOpenID = wxOpenID
    },
    getUserInfo () {
      return getBaseUserInfo({
        openID: this.data.wxOpenID,
      })
    },
    getQrUrl () {
      return getModulesByName({
        templateName: '荟聚集团车场聚合页',
      })
    },
    getOpenUrl () {
      const {domain, mallId} = getApp().globalData
      const callbackUrl =  `/views/park/parkpay_c/index?fromRedirect=1&${common.objToQueryString(this.options)}`
      return `${domain}a/user/${mallId}/MP/AcceptWeiXinOpenID?_wxMiniOpenId=${common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName)}&callbackUrl=${encodeURIComponent(callbackUrl)}`
    },
    cancelHandler () {
      this.setData({
        showDoubleMember: false,
      })
      this.gotoPageLink({
        currentTarget: {
          dataset: {
            ...this.data.currentItem,
          },
        },
      }, true)

    },// 获取用户车辆信息
    getCarNo () {
      if(!this.data.getBindCarInfoMinPromise) {
        this.data.getBindCarInfoMinPromise = getBindCarInfoMin()
      }
      return this.data.getBindCarInfoMinPromise
    },
    confirmHandler () {
      this.setData({
        showDoubleMember: false,
      })
      const {url } = this.data.currentItem || {}
      const doubleMemberUrl = getDoubleMemberUrl({
        callbackUrl: url,
        appName: this.data.currentItem.title,
      })
      common.goRoutePage(`${doubleMemberUrl}${doubleMemberUrl.includes('?') ? '&' : '?'}_wxOpenIDX=${this.data.wxOpenID}`)
    },
    async isDoubleMember () {
      if(!common.isLogin()) {
        return false
      }
      if(!this.data.isDoubleMemberPromise) {
        this.data.isDoubleMemberPromise = isDoubleMember()
      }
      const res = await this.data.isDoubleMemberPromise
      return res.d
    },
    async gotoPageLink (e, noNeedDoubleMember){
      let {type = '', title = '',appid = '', path = '',url='',index = '', jumpType = 'navigateTo', iconname } = e.currentTarget.dataset
      const options = common.queryStringToObj(url?.split('?')?.[1] || '') || {}
      if(options.appId) {
        appid = options.appId
      }
      if(options.path) {
        path = options.path + (options.params || '')
      }
      if(iconname) {
        title = iconname
      }
      if(options.needDoubleMember === '1' && !noNeedDoubleMember) {
        const isDoubleMember = await this.isDoubleMember()
        if(!isDoubleMember) {
          this.setData({
            showDoubleMember: true,
            currentItem: {
              title,type,appid,path,url,index,
            },
          })
          return
        }
      }
      if (+type === 2 || path) {
        let carNo = ''
        
        if (title === '寻车导航') {
          if (common.isLogin()) { 
            const resData = await this.getCarNo()
            carNo = resData?.d?.BindCarInfo?.[0]?.PlateNo
          }
          path += `&plate=${carNo || ''}`
        }
        if (path.includes('车牌')) {
          if (common.isLogin()) { 
            const resData = await this.getCarNo()
            carNo = resData?.d?.BindCarInfo?.[0]?.PlateNo
          }
          path = path.replace('车牌', carNo || '')
        }
        wx.navigateToMiniProgram({
          appId: appid,
          path: path,
          success () {
            console.log('成功跳转第三方小程序')
          },
          fail: function () {
            wx.showModal({
              title: '提示',
              content: '跳转小程序失败',
              showCancel: false,
              confirmText: '确认',
            })
          },
        })
      }else{
        if(!options.subscribe) {
          common.goRoutePage(url,jumpType)
          return
        }
        this.getUserInfo().then((res) => {
          if(res?.data?.Subscribe) {
            common.goRoutePage(url, jumpType)
          }else {
            const link = decodeURIComponent(options.subscribe)
            common.goRoutePage(link, jumpType)
          }
        }).catch(() => {
          common.goRoutePage(url, jumpType)
        })
      }
    },
  },
})
