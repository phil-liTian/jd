const common = require('../../../utils/common.js')
import commonBehavior from '../commonBehavior'
import { getTghHomeConfig } from '../../apis/config'

Component({
  behaviors: [commonBehavior],
  properties: {
    IsGrayTheme: {
      type: String,
    },
  },
  data: {
    isLogin: false,
    userInfo: {},
    counponNum: 0,
    medals: [],
    levelImg: '',
    /* 配置中心 tghHomeConfig */
    bgImage: '',
    welcomeTitle1: '加入天津贵和会员',
    welcomeTitle2: '领取新人专享礼',
    loginBtnText: '登录/注册',
    bgStyle: '',
    pointsUrl: `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Point/List`,
    counponUrl: `${getApp().globalData.domain}a/coupon/${getApp().globalData.mallId}`,
  },
  lifetimes: {
    attached () {
      this.loadConfig()
      /* 组件随 pagejson 楼层异步渲染，attached 晚于页面首次 onShow，
         登录态初始化必须在 attached 里做，不能只依赖 pageLifetimes.show */
      this.refreshLoginState()
    },
  },
  pageLifetimes: {
    /* 兜底：从登录页等返回时刷新登录态 */
    show () {
      this.refreshLoginState()
    },
  },
  methods: {
    /* 检查登录态并拉取/清空用户数据 */
    refreshLoginState () {
      const isLogin = common.isLogin()
      /* 登录态与上次一致且已加载过则不重复请求 */
      if (this._loaded && isLogin === this.data.isLogin) return
      this._loaded = true
      this.setData({ isLogin })
      if (isLogin) {
        this.getUserInfo()
        this.getCounponNum()
        this.getMedals()
      } else {
        this.setData({ userInfo: {}, counponNum: 0, medals: [], levelImg: '' })
      }
    },
    /* 读取配置中心配置 */
    loadConfig () {
      getTghHomeConfig()
        .then(cfg => {
          const { bgImage, welcomeTitle1, welcomeTitle2, loginBtnText } = cfg
          this.setData({
            bgImage: bgImage || '',
            welcomeTitle1: welcomeTitle1 || '加入天津贵和会员',
            welcomeTitle2: welcomeTitle2 || '领取新人专享礼',
            loginBtnText: loginBtnText || '登录/注册',
            bgStyle: this.getBgStyle(bgImage),
          })
        })
        .catch(err => console.warn('[tghHomeUserInfo] 配置读取失败', err))
    },
    /* 背景图样式：mallcoo CDN 全链接需先剥域名转短路径再走 formatImgUrl
       （formatImgUrl 对 https 开头的值原样返回、不加缩放后缀，整图原样加载即“显示原图”）；
       宽高必须传真实数值——height 传 0 或 null CDN 均不会缩放
       （null 报 Target width 0 and height 0 must be greater than zero，0/以宽为准对小于目标宽的图不放大），
       这里取容器实际尺寸 750x230，type 1 裁剪保证精确匹配 background-size: cover */
    getBgStyle (bgImage) {
      if (!bgImage) return ''
      let src = bgImage
      if (/^https?:\/\//i.test(src)) {
        /* 仅 mallcoo CDN（i1/i1-t.mallcoo.cn）可剥域名走缩放，其他外链域名无法缩放、原样使用 */
        if (!/^https?:\/\/i1(-t)?\.mallcoo\.cn\//i.test(src)) {
          return `background-image:url('${src.replace(/^http:/i, 'https:')}');`
        }
        src = src.replace(/^https?:\/\/[^/]+\//i, '')
      } else if (!/^\/?sp_/.test(src)) {
        src = `sp_mall/${src}`
      }
      return `background-image:url('${common.formatImgUrl(src, 750, 230, 1, 80, '_raw')}');`
    },
    /* 可用优惠数量 */
    getCounponNum () {
      const requestData = { MallID: getApp().globalData.mallId, searchType: 1 }
      common.invokeAPI(`${getApp().globalData.domain}api/user/Coupon/GetMyCouponCount`, requestData, {
        successCallback: res => {
          this.setData({
            counponNum: res.d,
          })
        },
      })
    },
    /* 勋章（对齐颐堤港：取最新 1 枚） */
    getMedals () {
      const MEDAL_ICONS = {
        mall: 'https://i1.mallcoo.cn/sp_mall/786fh922-8959-43fc-9cea-033359434463.png',
        friend: 'https://i1.mallcoo.cn/sp_mall/77sftc6e-2f10-4a86-b141-b3ff8a1ae045.png',
        other: 'https://i1.mallcoo.cn/sp_mall/75pbta2f-64b3-43c0-b1cf-c4636e84548b.png',
      }
      const requestData = { mallId: getApp().globalData.mallId }
      common.invokeAPI(`${getApp().globalData.domain}api/medal/medal/getWinListByUserID`, requestData, {
        successCallback: res => {
          const allmedals = Array.isArray(res.d) ? res.d.reverse() : []
          if (!allmedals.length) return
          const medals = allmedals.slice(0, 1).map(item => {
            const medalName = item.medalName || ''
            const isMallMedal = medalName.includes('写字楼')
            const isFriendMedal = medalName.includes('群友')
            const medalIcon = isMallMedal ? MEDAL_ICONS.mall : (isFriendMedal ? MEDAL_ICONS.friend : MEDAL_ICONS.other)
            return { medalName, isMallMedal, isFriendMedal, medalIcon }
          })
          this.setData({ medals })
        },
      })
    },
    /* 获取用户信息 */
    getUserInfo () {
      /* 等级牌图：CardLevel 1-5 映射（对齐颐堤港） */
      const levelImgs = [
        { level: 1, img: 'https://i1.mallcoo.cn/sp_mall/786768c2-3fdd-414f-a34b-f488fe3fcb52.png' },
        { level: 2, img: 'https://i1.mallcoo.cn/sp_mall/75626306-2910-4c9a-8322-a5ad1139ca6d.png' },
        { level: 3, img: 'https://i1.mallcoo.cn/sp_mall/7a666323-c2cf-45c8-bd94-171e7d138154.png' },
        { level: 4, img: 'https://i1.mallcoo.cn/sp_mall/786f6685-fc9e-498b-8257-faf80c31bc16.png' },
        { level: 5, img: 'https://i1.mallcoo.cn/sp_mall/716e6883-8930-41ef-95a9-b79b4d8d0286.png' },
      ]
      const requestData = { MallID: getApp().globalData.mallId }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/common/GetUserAndMallCard`, requestData, {
        successCallback: res => {
          if (res.m !== 1) return
          const data = res.d
          if (common.isNullOrEmpty(data.Avatar)) {
            data.Avatar = 'https://i1.mallcoo.cn/sp_mall/64gdy208-0058-4630-a986-8cc32ebb1a12.png'
          } else {
            data.Avatar = common.getAvatar(data.Avatar, 320, 320)
          }
          const curLevel = levelImgs.find(ele => ele.level === data.CardLevel)
          this.setData({
            userInfo: data,
            levelImg: curLevel ? curLevel.img : '',
          })
        },
      })
    },
    /* 点击头像昵称 */
    gotoUserInfo () {
      const userinfoUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/center`
      common.goRoutePage(userinfoUrl)
    },
    /* 登录 */
    gotoLogin () {
      common.goAuthPage()
    },
  },
})
