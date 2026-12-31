const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

Component({
  data: {
    // 是否登录
    isLogin: false,

    // 用户信息
    userInfo: {},

    // 勋章认证信息
    medalCertificationInfo: {
      certificationStatus: -1,
      certificationStatusName: '认证身份',
      jumpStatus: '',
      certificationTips: '认证写字楼员工身份，享受身份特权与更多优质服务',
      failReason: '',
    },

    // 是否展示失败原因
    isShowFailReason: false,
  },
  lifetimes: {
    ready () {
      const isLogin = common.isLogin()
      this.setData({
        isLogin,
      })
      if (isLogin) {
        this.getUserInfo()
        this.getMedalCertificationInfo()
      }
    },
  },
  pageLifetimes: {
    show () {
      if (this.data.isLogin) {
        this.getUserInfo()
        this.getMedalCertificationInfo()
      }
    },
  },
  methods: {
    // 获取用户信息
    getUserInfo () {
      const self = this
      var requestData = { MallID: getApp().globalData.mallId }
      common.invokeAPI(`${api.ApiRootUrl_User}user/GetUserAndMallCard`, requestData, {
        successCallback (res) {
          if (res.m === 1) {
            var data = res.d
            self.setData({
              userInfo: data,
            })
          }
        },
      })
    },

    // 查询用户勋章认证信息
    getMedalCertificationInfo () {
      const that = this
      const requestData = { MallID: getApp().globalData.mallId }
      common.invokeAPI(`${getApp().globalData.domain}api/customv2/YiDiGang/GetUserAuditInfo`, requestData, {
        successCallback (res) {
          if (res.m === 1) {
            const data = res.d
            if (data) {
              that.setData({
                medalCertificationInfo: {
                  certificationStatus: data.auditStatus,
                  certificationStatusName: data.auditStatus === 0 ? '认证审核中' : data.auditStatus === 1 ? '已认证' : '重新认证',
                  jumpStatus: data.auditStatus === 2 ? 3 : data.auditStatus,
                  certificationTips:
                    data.auditStatus === 0
                      ? '认证写字楼员工身份，享受身份特权与更多优质服务'
                      : data.auditStatus === 1
                      ? '认证写字楼员工身份，享受身份特权与更多优质服务'
                      : '失败原因',
                  failReason: data.reason?.tip || '无原因说明',
                },
              })
            }
          }
        },
      })
    },

    // 控制失败原因显示/隐藏
    handleToggleTips (e) {
      const { show } = e.currentTarget.dataset
      this.setData({
        isShowFailReason: show,
      })
    },

    // 跳转页面
    gotoPage (e) {
      const isLogin = this.data.isLogin
      const { url } = e.currentTarget.dataset
      if (isLogin) {
        common.goRoutePage(url)
      } else {
        common.goAuthPage(url)
      }
    },
  },
})
