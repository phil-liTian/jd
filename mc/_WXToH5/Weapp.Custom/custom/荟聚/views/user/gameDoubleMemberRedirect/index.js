const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
import {isDoubleMember} from '../../../extra/apis/user/index'
import {getModulesByName} from '../../../extra/apis/common'
import parseTemplate from '../../../extra/extraUtils/parseTemplate'

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      showPopup: false,
      loginStatus: false,
    },
    autologinCallback () {
      this.data.loginStatus = true
    },
    checkHandler () {
      this.setData({
        checked: !this.data.checked,
      })
    },
    onLoad () {
      getModulesByName({
        templateName: '游戏双会员中转页',
      }).then(res => {
        if (res.bizCode !== 1) {
          return
        }
        const pageConfig= res.data?.find(n => n.name === '页面配置')
        const item = pageConfig?.elementList?.[0]
        const agrements = res.data?.find(n => n.name === '协议')?.elementList
        this.setData({
          gameShow: pageConfig.show,
          ...parseTemplate(item, ['bg']),
          agrements: agrements?.map(n => parseTemplate(n, [])),
        })
      })
    },
    joinHandler () {
      this.checkDoubleMember()
    },
    /**
     * 生命周期函数--监听页面加载
     */
    closePop () {
      this.setData({
        showPopup: false,
      })
    },
    upLevelHandler () {
      if(!this.data.checked){
        common.showToast('请先阅读协议')
        return
      }
      this.setData({
        showPopup: false,
      })
      const {domain, mallId} = getApp().globalData
      const url = `${domain}a/custom/${mallId}/member?callbackUrl=${this.options.callbackUrl}&_ops_id=${this.options._ops_id || ''}&origin=947fcf`
      common.goRoutePage(url, 'redirectTo')
    },
    checkDoubleMember () {
      if (!common.isLogin()) {
        // common.goAuthPage(this.pageUrl, 112, null, 'reLaunch')
        this.setData({
          showPopup: true,
        })
        return
      }
      isDoubleMember().then(res => {
        const ismember = res.d
        if (ismember && res.m === 1) {
          common.goRoutePage(decodeURIComponent(this.options.callbackUrl), 'reLaunch')
        } else {
          this.setData({
            showPopup: true,
          })
        }
      })
    },
  })
)
