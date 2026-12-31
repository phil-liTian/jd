// views/ddddd/index.js

const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      id: 0,
      isshowBtn: false,
      img: '',
      usercode: '',
      posterdata: {},
      copyposterdata: {},
      wrapClass: '',
      isShowPoster: false,
      title: '',

    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad(options) {
      this.setData({
        id: options?.id || '',
      })


      Promise.all([this.getuserbasic()]).then(() => {
        this.getartdetail()
      })
    },
    getartdetail() {
      let url = `${getApp().globalData.domain}api/content/article/getdetail`
      common.invokeAPI(
        url,
        { mallid: getApp().globalData.mallId, id: this.data.id, ir: 1, ispreview: null },
        {
          successCallback: res => {
            if (res?.m === 1 && res?.d) {
              const result = res.d
              let isshowBtn = false
              // 生成分销海报按钮展示
              if (result.t === '分享官' || result.t === '用户' || result.t === '分享海报') {
                isshowBtn = true
              }
              this.setData({
                img: common.formatImgUrl(res.d.p),
                isshowBtn,
                title: result.t,
                wrapClass: isshowBtn ? 'prodetail' : 'wrap',
                posterdata: { hwgetimg: result.p, arttit: result.t, invitepic: common.formatImgUrl(result.p), ...this.data.posterdata },
              })
              if (result.t === '分享官') {
                this.getfxConfig()
              }
            }
          },
        }
      )
    },
    // 获取分享官配置
    getfxConfig() {
      let url = `${getApp().globalData.domain}api/distribution/distributor/config`
      common.invokeAPI(
        url,
        { projectId: getApp().globalData.mallId },
        {
          successCallback: res => {
            if (res?.d?.bizCode === 1 && res?.d?.data) {
              let dataend = { invitetxt: res.d.data.inviteIntro, ...this.data.posterdata }
              this.setData({
                posterdata: dataend,
                copyposterdata: dataend,
              })
            } else {
              common.showToast(res?.d?.msg || '申请失败')
            }
          },
        }
      )

    },
    getuserbasic() {
      this.pullDownComponent?.loadingStatus(0, this.data.pageIndex === 1)
      let url = `${getApp().globalData.domain}api/distribution/user/basic`
      common.invokeAPI(
        url,
        { projectId: getApp().globalData.mallId },
        {
          successCallback: res => {
            if (res?.d?.bizCode === 1 && res?.d?.data) {
              let result = res.d.data
              let miniurl = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/shopping/custommade?distributionCode=${result.code}&uid=${common.getCookie('_uid')}` // 跳转路径（带参）
              miniurl = `${api.ApiRootUrl_LiteApp}WxMiniAppCode/GetWxaShortCode?appId=${getApp().globalData.appId}&path=${encodeURIComponent(miniurl)}&mallId=${getApp().globalData.mallId}`
              let cgdata = { uname: result.name, usercode: result.code, userType: result.type, upic: common.formatImgUrl(result.avatar, 40, 40, 0, 100, 'jpg') }
              this.setData({
                posterdata: { ...cgdata, ...this.data.posterdata, qrcode: miniurl },
              })
            }
          },
        }
      )
    },
    imgloaded(e) {
      const { width, height } = e.detail
      this.setData({
        copyposterdata: { ...this.data.posterdata, Imgwh: parseInt(width / 2), Imght: parseInt(height / 2), invitepicnew: common.formatImgUrl(this.data.posterdata.hwgetimg, parseInt(width / 2), parseInt(height / 2), 0, 100, 'jpg') },
      })
    },
    creatposter() {
      this.setData({
        isShowPoster: true,
        wrapClass: 'wrapfixed',
      })
    },
    closepal() {
      this.setData({
        isShowPoster: false,
        wrapClass: '',
      })
      this.getartdetail()
    },

  }))