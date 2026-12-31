const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const { getCustomConfig } = require('../../../extra/apis/common')
import { goBack } from '../../../extra/extraUtils/extraUtils'

Page(
  master.build({
    data: {
      statusBarHeight: 20,
      heroHeight: 290,
      contentTop: 182,
      privilegeImage: 'https://i1.mallcoo.cn/sp_mall/86fbb45e-b2e9-4e0d-bb5b-6857290a7db2.jpg',
      privilegeLink: '',
    },

    onLoad () {
      const { statusBarHeight } = getApp().globalData
      this.setData({
        statusBarHeight,
        heroHeight: 290,
        contentTop: 182,
      })
      this.loadPrivilegeConfig()
    },

    // 从配置中心拉取权益图+链接（key: office_privilege）
    loadPrivilegeConfig () {
      getCustomConfig({ key: 'office_privilege' })
        .then(res => {
          const { bizCode, data } = res?.d || {}
          if (bizCode !== 1 || !data?.configValuesJson) return
          const cfg = JSON.parse(data.configValuesJson)
          const patch = {}
          if (cfg.privilegeImage) patch.privilegeImage = cfg.privilegeImage
          if (cfg.privilegeLink) patch.privilegeLink = cfg.privilegeLink
          if (Object.keys(patch).length) this.setData(patch)
        })
        .catch(() => null)
    },

    onPrivilegeTap () {
      const { privilegeLink } = this.data
      const url = typeof privilegeLink === 'object' ? privilegeLink?.Url : privilegeLink
      if (!url) return
      common.goRoutePage(url, 'navigateTo', false, false)
    },

    // @user: Holmes
    handleEnter () {
      const pages = getCurrentPages()
      const previousPage = pages[pages.length - 2]
      if (previousPage?.route === 'views/index/index') {
        wx.navigateBack({ delta: 1 })
        return
      }
      this.goHome()
    },

    goBack () {
      goBack()
    },

    goHome () {
      common.goRoutePage(getApp().globalData.homePageUrl, 'reLaunch')
    },
  })
)
