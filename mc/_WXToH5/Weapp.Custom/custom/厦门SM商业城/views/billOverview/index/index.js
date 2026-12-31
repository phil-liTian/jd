import master from '../../../utils/app/master'
import common from '../../../utils/common'
import {preloadImage, payloadImages, images, overviewResult, commercialConfig} from './options'
import {getConsumeStat,sendReward} from '../apis/index'
import animate from './animate'
import {dateDiffInDays} from '../../../extra/extraUtils/date'

Page(master.build({
  behaviors: [animate],
  data: {
    loading: true,
    isShowOverview: false,
    music: 1,
    radio: 0,
    overviewIndex: -1,
    images,
    payloadImages,
    preloadImagesList: [],
    resultBg: '',
    overviewList: [
      {index: 1},
      {index: 2},
      {index: 3},
      {index: 4},
      {index: 5},
      {index: 6},
      {index: 7},
    ],
    favoriteShop: [],
    audioSrc: 'https://v1.mallcoo.net/public/7etdf1db-56f0-470b-8bc0-fba041cd6eae.mp3?alias=SM%e8%b4%a6%e5%8d%95%e8%83%8c%e6%99%af%e9%9f%b3%e4%b9%90Dogs+and+Cats.mp3',
  },

  preLoadImage (images, key) {
    const imagesKeys = Object.keys(images)
    const imagesArr = imagesKeys.map(key => images[key])
    return Promise.all(imagesArr.map(preloadImage))
      .then(() => {
        this.setData({
          [key]: {
            ...images,
            ...this.data[key],
          },
        })
      })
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
      music: music === 1 ? 0: 1,
    })
    if(music === 1) {
      this.data.audioContext.pause()
    }else {
      this.data.audioContext.play()
    }
  },
  changeRadio () {
    const {radio} = this.data
    this.setData({
      radio: radio === 1 ? 0: 1,
    })
  },
  // eslint-disable-next-line @typescript-eslint/no-empty-function
  loop () {},
  getQrCode (url) {
    const { domain, mallId, appId } = getApp().globalData
    return `${domain}a/liteapp/api/WxMiniAppCode/GetWxaShortCode?appId=${appId}&path=${encodeURIComponent(url)}&mallId=${mallId}`
  },
  async overviewChange ({detail: {current}}) {
    const {overviewIndex, overviewList} = this.data
    if(overviewIndex === current) {
      return
    }


    await Promise.all([overviewList.map((n,i) => this.hideAnimate(`#overview${overviewList[i].index} .row`))])

    this.setData({
      overviewIndex: current,
    })
    const {index} = overviewList[current]

    this.tapProxy({
      currentTarget:{
        dataset: {
          tap: 'loop',
          eventarg: 'b41d2f',
          iconname: index,
          iconurl: this.data.payloadImages[`overview${index}`],
        },
      },
    })

    if(index === 3) {
      this.startAnimate(`.overview-content${index} .row`)
    }else {
      this.startAnimate2(`.overview-content${index} .row`)
    }
    if(index === 8) {
      sendReward().then(res => {
        if(res.d.bizCode !== 1) {
          return
        }
        const {data} = res.d
        this.setData({
          qrCode: this.getQrCode(data.LotteryUrl),
          lotteryUrl: data.LotteryUrl,
        })

      })
    }

  },
  setResult (type) {
    this.data.overviewList.push({
      index: 8,
    })
    const resultBg = overviewResult[type]
    this.data.preloadImagesList.push(resultBg)
    this.setData({
      overviewList: this.data.overviewList,
      resultBg,
      preloadImagesList: this.data.preloadImagesList,
    })

  },
  getImages (images) {
    return images ? Object.keys(images).map(key => images[key]) : []
  },
  onLoad () {
    this.setData({
      preloadImagesList: this.getImages(images).concat(this.getImages(payloadImages)),
    })
    this.preLoadImage({
      pageBg: payloadImages.pageBg,
    }, 'images').then(() => {
      this.setData({
        loading: false,
      })
    })
    this.innerMusic()
    this.getConsumeStat()
  },
  getConsumeStat () {
    return getConsumeStat().then(res => {
      if(res.d.bizCode !== 1){
        return
      }

      const {Top3Consume,RegisterTime,CommercialCount,AmountRank,...rest} = res.d.data
      const { overviewList} = this.data
      const date = new Date(RegisterTime.replaceAll('-', '/').replace('T', ' '))
      const year = date.getFullYear()
      const month = date.getMonth() + 1
      const day = date.getDate()


      if(!rest.HasConsume) {
        overviewList.splice(0, 5)
      }else {
        /* 1屏 */
        if(!rest.FirstConsumeShop) {
          overviewList.splice(0, 1)
        }
        /* 2屏 */
        if(!rest.ConsumeCount) {
          overviewList.splice(1, 1)
        }
        /* 3屏 */
        if(!CommercialCount?.length) {
          overviewList.splice(2, 1)
        }
        if(!Top3Consume?.length) {
          overviewList.splice(3, 1)
        }
        if(!rest.BonusExchange && !rest.Bonus && !rest.GiftExchange && !rest.FreeParkDuration) {
          overviewList.splice(4, 1)
        }
      }

      const usedCount = [rest.BonusExchange, rest.Bonus,rest.GiftExchange,rest.FreeParkDuration].filter(Boolean)?.length


      this.setData({
        overviewList,
        favoriteShop: Top3Consume,
        detail: {
          ...res.d.data,
          ...this.calcRank(AmountRank),
          usedCount: usedCount,
          CommercialCount: this.getCommercialCount(CommercialCount || []),
          dateDiffInDays: dateDiffInDays(date, new Date()),
          year,
          month,
          day,
        },
      })
      this.setResult(this.data.detail.TagIndex)

    })
  },
  calcRank (x) {
    if(!x) {
      return  {
        rank: null,
        TagIndex: 1,
      }
    }
    x = (1 - x).toFixed(4)
    let rank
    let TagIndex = 1
    if (x >= 0 && x <= 0.0007) {
      rank = 0.0399 * (0.0007 - x) / 0.0006 + 0.96
      rank = Math.min(0.9999,rank)
      TagIndex = 5
    } else if (x > 0.0007 && x <= 0.0091) {
      rank = 0.1599 * ( 0.0091 - x) / (0.0091 - 0.0007) + 0.8
      TagIndex = 4
    } else if (x > 0.0091 && x <= 0.0832) {
      rank = 0.2999 * (0.0832 - x) / (0.0832 - 0.0091) + 0.5
      TagIndex = 3
    } else if (x > 0.0832 && x <= 1) {
      rank = 0.4999 * ( 0.9999 - x) / (0.9999 - 0.0832) + 0.0001
      TagIndex = 2
    }
    return {
      rank:  (rank * 100).toFixed(2),
      TagIndex,
    }
  },
  getCommercialCount (list) {
    let index = 2
    const baseList = Object.keys(commercialConfig)
    const resultList = []
    baseList?.forEach(item => {
      const n = list.find(n => n.commercial === item)
      if(!n) {
        return
      }
      const config = commercialConfig[n.commercial]
      const count = config.sub ?  2: 1
      const res =  {
        ...n,
        ...config,
        count,
        index,
      }
      index += count
      resultList.push(res)
    })
    return  resultList
  },
  onShow () {
    const {music} = this.data
    if(music === 1) {
      this.data.audioContext.play()
    }
  },
  onHide () {
    this.data.audioContext.destroy()
  }, onUnload () {
    this.data.audioContext.destroy()
  },
  showPreface () {
    if(!common.isLogin()) {
      common.goAuthPage(this.pageUrl)
      return
    }
    if(!this.data.radio) {
      common.showToast('请先阅读并勾选下方活动申明')
      return
    }
    this.setData({
      isShowFace: true,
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
    },600)
    this.overviewChange({detail: {current: 0}})
  },
  onShareAppMessage: function () {
    const {domain,mallId} = getApp().globalData
    return {
      title: '请查收你的SM百万会员账单~',
      imageUrl: 'https://i1.mallcoo.cn/sp_mall/75t1x633-39b3-437f-9866-46ae01f1619b.png',
      path: common.getShareUrl(`${domain}a/custom/${mallId}/billOverview`),
    }
  },
}))
