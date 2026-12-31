import master from '../../../utils/app/master'
import common from '../../../utils/common'
import styleBehavior from '../behavirs/style'
import { getPageUrl } from '../../../extra/extraUtils/extraUtils'
import { certificateInterfacesMK, getExchangeList,getInviteList } from '../apis/index'
Page(master.build({
  behaviors: [styleBehavior],
  data: {
    ...getPageUrl([
      { pre: 'custom', next: 'greenEnergyExchangeRecord', name: 'exchangeRecord' },
      { pre: 'custom', next: 'greenEnergyMyCertificates', name: 'myCertificates' },
      { pre: 'custom', next: 'greenEnergyInviteRecord', name: 'inviteRecord' },
      { pre: 'custom', next: 'greenEnergyCarbonReductionRecord', name: 'carbonReductionRecord' },
      { pre: 'custom', next: 'greenEnergyRecord', name: 'greenEnergyRecord' },
    ]),
    ...(function () {
      return {
        myCertificatesCount: 0,
        isShowExchange: false,
        isShowCertificates: false,
        level: 1,
        bannerList: [],
      }
    }()),
  },
  async onLoad () {
    this.getTemplateConfig()
    this.getThemeConfig(1, false, 'baseVar2')
    await this.getThemeConfig()
    await this.setCurrentLevel()
    const { currentTreeConfig, themeConfig, energySkinType } = this.data
    if (energySkinType === 1) { 
      this.setData({
        themeConfig: {
          ...themeConfig,
          bgTree1: common.formatImgUrl(currentTreeConfig.saplingImage, null, null, 1, 100, '_raw'),
          bgTree2: common.formatImgUrl(currentTreeConfig.youngTreeImage,null, null, 1, 100, '_raw'),
          bgTree3: common.formatImgUrl(currentTreeConfig.treeImage, null, null, 1, 100, '_raw'),
        },
      })
    }

    this.getConfig().then(res => {
      this.setData({
        bannerList: res.centerBanners,
      })
    })
    const {exchangeType} = this.options
    if (exchangeType) {
      const typeShows =  { 
        1: 'isShowDonation',
        2: 'isShowExchangeCarbon',
        3: 'isShowExchange',
        5: 'isShowExchangeLove',
      }
      this.setData({
        [typeShows[exchangeType]]: true,
      })
    }
    
  },
  autologinCallback () {
    const isLogin = common.isLogin()
    if (isLogin) {
      this.getExchangeList(1)
      this.getExchangeList(5)
      this.getInviteList(1)
    }
    this.setData({
      isLogin,
    })

  },
  getInviteList () {
    getInviteList({ pageSize: 1,pageIndex: 1}).then(res => { 
      if (res.bizCode !== 1) {
        return
      }
      this.setData({
        inviteCount: res.data.totalCount,
      })
    })
  },
  getExchangeList (exchangeType) { 
    getExchangeList({
      pageSize: 1,
      pageIndex: 1,
      exchangeType,
    }).then(res => { 
      if (res.bizCode === 1) { 
        this.setData({
          [`myCertificatesCount${exchangeType}`]: res.data.totalCount || 0,
        })
      }
    })
  },

  async getCertificates () {
    const res = await certificateInterfacesMK()
    if (res.bizCode !== 1 || !res.data) {
      common.showToast('您暂未获得证书')
      return false
    } else {
      this.setData({
        certificateImage: res.data?.base64Img,
      })
      return true
    }
  },
  getUserEnergyInfoNoCache () {
    this.getUserEnergyInfo(true)
  },
  donationSuccess ({currentTarget: {dataset: {type}}}) {
    this.setData({
      showDonationSuccess: true,
      donationType: type,
    })
  },
}))