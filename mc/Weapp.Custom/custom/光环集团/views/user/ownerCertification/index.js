import master from '../../../utils/app/master'
import common from '../../../utils/common'
import { getAvailablePrivileges } from '../../../extra/apis/user'
import { getUserAndMallCard,getMallExtentionConfig } from '../../../extra/apis/common'
import { certificationHandler, sendSmSCode,isCheckOwner } from '../../../extra/apis/customv3'
import getDataByTemplate2 from '../../../extra/extraUtils/getDataByTemplate2'
import { getPageUrl } from '../../../extra/extraUtils/extraUtils'

Page(master.build({
  data: {
    ...getPageUrl([
      { pre: 'custom', next: 'ownerCertificationRecord', name: 'ownerCertificationRecord' },
      { pre: 'custom', next: 'ownerCertification', name: 'ownerCertification' },
    ]),
    ...(function () {
      const { statusBarHeight } = getApp().globalData
      return {
        popupType: '',
        isShowPopup: false,
        isCertification: '',
        isCertificationResult: false,
        rightList: [],
        navigationBarHeight: (statusBarHeight + 44),
        mobile: '',
        code: '',
      }
    }()),
  },
  goAuth () {
    common.goAuthPage(this.pageUrl)
  },
  gotoObc () {
    const {domain, mallId} = getApp().globalData
    const url = `${domain}a/user/${mallId}/obc?redirectUrl=${encodeURIComponent(this.data.ownerCertificationUrl)}`
    common.goRoutePage(url, 'reLaunch')
  },
  mallCity (){
    getMallExtentionConfig({
      ConfigKey: 'GH_Owner_Config',
    }).then(res => {
      if(res.m !== 1){
        return
      }
      const cities = res.d.ConfigValue?.split('|')
      this.setData({
        city: cities.length === 1 ? cities[0] : '',
      })
    })
  },
  async onLoad () {
    wx.hideShareMenu()
    this.getRightsConfig()
    this.getShareConfig()
    this.getConfig()
    this.mallCity()
    if (common.isLogin()) {
      const isOwnerRes = await isCheckOwner()
      if(isOwnerRes.d.data) {
        this.setData({
          isCertification: 'success',
          isCertificationResult: true,
        })
      }
      if (this.options.code) {
        this.setData({
          isFormThird: true,
        })
        this.certificationHandler({},true)
      }
      this.canCertification()

    } else {
      this.goAuth()
    }
  },
  canCertification () {
    Promise.all([getUserAndMallCard(), getMallExtentionConfig({
      ConfigKey: 'GH_Owner_CardIds',
    })])
      .then(([res, res2]) => {
        this.setData({
          userInfo: res.d,
        })
        if (res.d.CardNo) {
          this.getRights()
          const ids = JSON.parse(res2.d.ConfigValue)
          this.setData({
            isCanCertification: ids.includes(res.d.CardTypeID),
          })
        } else {
          this.gotoObc()
        }
      })

  },
  isCheckOwner () {
    return isCheckOwner()
  },
  getConfig () { 
    getDataByTemplate2('ownerCertificationRightConfig', 'photoConfig', ['topBg', 'successIcon', 'errorIcon']).then(res => {
      const { topBg, successIcon, errorIcon } = res?.list?.[0] || {}
      this.setData({
        topBg: common.formatImgUrl(topBg,null, null, 1, 100, '_raw'),
        successIcon: common.formatImgUrl(successIcon,null, null, 1, 100, '_raw'),
        errorIcon: common.formatImgUrl(errorIcon,null, null, 1, 100, '_raw'),
      })
    })
  },
  getRightsConfig () {
    getDataByTemplate2('ownerCertificationRightConfig', 'ownerRights', ['SubTitle', 'IconUrl']).then(res => {
      this.setData({
        rightList2: res.list,
      })
    })
  },
  getShareConfig () {
    getDataByTemplate2('ownerCertificationRightConfig', 'shareConfig', ['title', 'image']).then(res => {
      this.setData({
        shareData: res?.list?.[0] || {},
      })
    })
  },
  async getRights () {
    const res = await getMallExtentionConfig({
      ConfigKey: 'GH_Owner',
    })
    if (res.m !== 1) {
      return
    }
    const resValue= res.d.ConfigValue?.split('|')
    const cardId = resValue[0]
    getAvailablePrivileges({
      MemberCardConfigID: cardId,
    }).then(res => {
      if (res.d.bizCode !== 1) {
        return
      }
      this.setData({
        rightList: res.d.data?.map(n => ({
          ...n,
        })),
      })
    })
  },
  goHome () {
    const url = getApp().globalData.homePageUrl
    common.goRoutePage(url, 'reLaunch')
  },
  showPopupHandler () {
    this.setData({
      isShowPopup: true,
    })
  },
  closeHandler () {
    this.setData({
      isShowPopup: false,
      popupType: !this.data.isFormThird ? '' : 'changeMobile',
    })
  },
  changeMobile () {
    this.setData({
      isShowPopup: true,
      popupType: 'changeMobile',
    })
  },
  inputHandler ({ detail: { value }, currentTarget: { dataset: { name } } }) {
    this.setData({
      [name]: value,
    })
  },
  getCode () {
    const {mobile} = this.data
    if (!/1\d{10}/.test(mobile)) {
      common.showToast('请输入正确的手机号')
      return
    }
    sendSmSCode({
      Mobile: mobile,
    }).then(res => {
      if(res.d.bizCode !== 1) {
        return
      }
      this.setCountDown(60)
    })
  },
  setCountDown (countDown) {
    this.setData({
      countDown,
    })
    this.data.timer = setTimeout(() => {
      if (countDown > 0) {
        this.setCountDown(countDown - 1)
      }
    }, 1000)
  },
  certificationHandler (e, isOnLoad) {
    const { mobile, code, popupType } = this.data
    certificationHandler({
      Mobile: popupType === 'changeMobile' ? mobile : '',
      Code: code,
      EncryptMobile: decodeURIComponent(this.options.code || ''),
    }).then(res => {
      if(res.d.bizCode !== 1) {
        return
      }
      this.options.code = ''
      const { IsOwner, Mobile } = res.d.data || {}
      this.setData({
        isCertification: IsOwner ? 'success' : 'error',
        mobile: Mobile,
        isCertificationResult: !isOnLoad,
        isShowPopup: !!isOnLoad,
      })
      if (isOnLoad && !IsOwner) {
        this.setData({
          isShowPopup: true,
          popupType: 'changeMobile',
        })
      }
    })
  },
  reHandler () {
    this.setData({
      isCertificationResult: false,
    })
  },
  onShareAppMessage () {
    const {domain, mallId} = getApp().globalData
    const {userInfo: {NickName}, shareData} = this.data
    const uid = common.getUid()
    return {
      title: shareData.title,
      path: common.getShareUrl(`${domain}a/user/${mallId}/center?InviteUserId=${uid}&InviteUserName=${NickName}`),
      imageUrl: common.formatImgUrl(shareData.image),
    }
  },
}))
