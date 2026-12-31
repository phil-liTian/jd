import master from '../../../utils/app/master'
import common from '../../../utils/common'
import getDataByTemplate from '../../../extra/extraUtils/getDataByTemplate2'
import {preloadImage} from './options'
import {getConsumeStat, sendReward} from '../apis/index'
import animate from './animate'
import {dateDiffInDays, dateDiffInYears} from '../../../extra/extraUtils/date'
import {setOnlyImages} from '../../../extra/extraUtils/setImageTemplate'
import {getPageUrl} from '../../../extra/extraUtils/extraUtils'
import {getUserAndMallCard2} from '../../../extra/apis/common'

Page(master.build({
  behaviors: [animate],
  data: {
    ...getPageUrl([
      {pre: 'home', next: 'general/wxBusinessCircle', name: 'wxBusiness'},
      {pre: 'custom', next: 'annualAccount', name: 'annualAccount'},
    ]),
    loading: true,
    isShowOverview: false,
    music: 1,
    radio: 0,
    overviewIndex: -1,
    images: {},
    payloadImages: {},
    preloadImagesList: [],
    resultBg: '',
    overviewList: [
      {index: 1},
      {index: 2},
      {index: 3},
      {index: 4},
      {index: 5}, // 无账单
    ],
    favoriteShop: [],
    audioSrc: '',
  },

  preLoadImage (images) {
    return Promise.all(images.map(preloadImage))
  },
  innerMusic () {
    const audioContext = wx.createInnerAudioContext({
      // useWebAudioImplement: true,
    })
    this.data.audioContext = audioContext
    audioContext.src = this.data.audioSrc
  },
  changeMusic () {
    const {music} = this.data
    this.setData({
      music: music === 1 ? 0 : 1,
    })
    if (music === 1) {
      this.data.audioContext.pause()
    } else {
      this.data.audioContext.play()
    }
  },
  changeRadio () {
    const {radio} = this.data
    this.setData({
      radio: radio === 1 ? 0 : 1,
    })
  },
  // eslint-disable-next-line @typescript-eslint/no-empty-function
  loop () {
  },
  getQrCode (url) {
    const {domain, mallId, appId} = getApp().globalData
    return `${domain}a/liteapp/api/WxMiniAppCode/GetWxaShortCode?appId=${appId}&path=${encodeURIComponent(url)}&mallId=${mallId}`
  },
  async overviewChange ({detail: {current}}) {
    const {overviewIndex, overviewList} = this.data
    if (overviewIndex === current) {
      return
    }
    await Promise.all([overviewList.map((n, i) => this.hideAnimate(`#overview${overviewList[i].index} .row`))])

    this.setData({
      overviewIndex: current,
    })
    const {index} = overviewList[current]

    this.tapProxy({
      currentTarget: {
        dataset: {
          tap: 'loop',
          eventarg: 'b41d2f',
          iconname: index,
          iconurl: this.data.payloadImages[`overview${index}`],
        },
      },
    })

    if (index === 3) {
      this.startAnimate(`.overview-content${index} .row`)
    } else {
      this.startAnimate2(`.overview-content${index} .row`)
    }
    if (index === 6) {
      sendReward().then(res => {
        if (res.d.bizCode !== 1) {
          return
        }
        const {data} = res.d
        this.setData({
          qrCode: this.getQrCode(this.data.annualAccountUrl),
          lotteryUrl: data.LotteryUrl,
        })

      })
    }

  },
  setResult (type) {
    this.data.overviewList.push({
      index: 6,
    })
    const resultBg = this.data.overviewResult[`result${type}`]
    this.setData({
      ['payloadImages.overview6']: resultBg,
    })
  },
  getImages (images) {
    return images ? Object.keys(images).map(key => images[key]) : []
  },
  getPhotoConfig () {
    const imagesKey = ['pageBg', 'overview1', 'overview2', 'overview3', 'overview4', 'overview5']
    return getDataByTemplate('annualAccount', 'photoConfig', imagesKey).then(res => {
      this.setData({
        payloadImages: {
          ...setOnlyImages(res.list[0], imagesKey),
        },
      })
    })
  },
  getResultConfig () {
    const imagesKey = ['result1', 'result2', 'result3', 'result4', 'result5', 'result6']
    return getDataByTemplate('annualAccount', 'resultPhoto', imagesKey).then(res => {
      this.setData({
        overviewResult: {
          ...setOnlyImages(res.list[0], imagesKey),
        },
      })
    })
  },
  getOtherImageConfig () {
    const imagesKey = ['musicOpenBg', 'musicCloseBg', 'radio1', 'radio2', 'btnBg', 'loadingImage', 'noAmountBtn', 'resultBtn']
    return getDataByTemplate('annualAccount', 'otherImageConfig', [...imagesKey, 'music', 'title', 'protocol', 'loadingText', 'year', 'preYear']).then(res => {
      const {title, protocol, loadingText, year, preYear, music} = res.list[0] || {}
      this.setData({
        audioSrc: music,
        images: {
          ...setOnlyImages(res.list[0], imagesKey),
        },
        title,
        protocol,
        loadingText,
        year,
        preYear,
      })
    })
  },
  async onLoad () {
    await Promise.all([this.getPhotoConfig(), this.getOtherImageConfig(), this.getResultConfig()])
    this.innerMusic()
    const {images, payloadImages} = this.data
    this.setData({
      preloadImagesList: this.getImages(images),
    })
    this.preLoadImage([payloadImages.pageBg]).then(() => {
      this.setData({
        loading: false,
      })
    })
  },
  loadImage () {
    const {payloadImages, overviewList} = this.data
    const overviewImages = overviewList.map(n => payloadImages[`overview${n.index}`])
    this.data.loadImagePromise = this.preLoadImage(overviewImages)
  },
  getConsumeStat () {
    return getConsumeStat().then(res => {
      if (res.d.bizCode !== 1) {
        return
      }
      const {Top3Consume, RegisterTime, AmountCompare, Amount, ...rest} = res.d.data
      const {overviewList} = this.data
      const date = new Date(RegisterTime.replaceAll('-', '/').replace('T', ' '))
      const year = date.getFullYear()
      const month = date.getMonth() + 1
      const day = date.getDate()
      const hasConsume = rest.ConsumeCount > 0

      if (!hasConsume) {
        overviewList.splice(0, 4)
      } else {
        overviewList.splice(4, 1)
        if (!rest.ParkCount) {
          overviewList.splice(3, 1)
        }
      }
      this.data.overviewList = overviewList
      this.setResult(rest.TagIndex + 1 || 1)
      const usedCount = [rest.BonusExchange, rest.Bonus, rest.GiftExchange, rest.FreeParkDuration].filter(Boolean)?.length

      this.setData({
        overviewList: this.data.overviewList,
        favoriteShop: Top3Consume,
        detail: {
          ...res.d.data,
          usedCount: usedCount,
          isMore: AmountCompare >= 0,
          AmountCompare: AmountCompare === 0 ? Amount : Math.abs(Amount / (1 + AmountCompare) * AmountCompare).toFixed(2),
          dateDiffInDays: dateDiffInDays(date, new Date()),
          RegisterYear: dateDiffInYears(date, new Date()),
          year,
          month,
          day,
        },
      })

    })
  },
  onShow () {
    const {music} = this.data
    if (music === 1) {
      this.data.audioContext?.play()
    }
  },
  goObc () {
    wx.showModal({
      content: '未开通会员卡，是否去开通？',
      success (res) {
        if (res.confirm) { // 这里是
          const {domain, mallId} = getApp().globalData
          const {annualAccountUrl} = this.data
          common.goRoutePage(`${domain}a/user/${mallId}/obc?redirectUrl=${encodeURIComponent(annualAccountUrl)}`, 'redirectTo')
        } else {
        }
      },
    })
  },
  onHide () {
    this.data.audioContext.destroy()
  }, onUnload () {
    this.data.audioContext.destroy()
  },
  async showPreface () {
    if (!common.isLogin()) {
      common.goAuthPage(this.data.annualAccountUrl)
      return
    }
    const res = await getUserAndMallCard2({}, {noShowLoading: true})
    if (!res.d.CardNo) {
      this.goObc()
      return
    }

    if (!this.data.radio) {
      common.showToast('请先阅读并勾选下方活动申明')
      return
    }
    this.setData({
      isShowFace: true,
    })
    await this.getConsumeStat()

    this.loadImage()
    const time = Date.now()
    this.data.loadImagePromise.then(() => {
      setTimeout(() => {
        this.hiddenPreFace()
        this.setData({
          isShowFace: false,
        })
      }, 2000 - (Date.now() - time))
    }).catch((error) => {
      console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', error)
    })
  },
  hiddenPreFace () {
    this.setData({
      isShowOverview: true,
    })
    wx.pageScrollTo({
      scrollTop: 0,
    })
    setTimeout(() => {
      this.setData({
        hiddenFirstPage: true,
      })
    }, 600)
    this.overviewChange({detail: {current: 0}})
  },
  onShareAppMessage: function () {
    const {domain, mallId} = getApp().globalData
    return {
      title: '2024世界城年度账单',
      imageUrl: 'https://i1.mallcoo.cn/sp_mall/7ev6yfcb-1352-4041-a185-eb7fa26709f6.png',
      path: common.getShareUrl(`${domain}a/custom/${mallId}/annualAccount`),
    }
  },
}))
