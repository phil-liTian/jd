import { getMyCouponCount } from '../../../extra/apis/user/index'
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common')
import { topTagList, setUrl, greenValuePosition } from './config'
import pageBehaviors from '../../../extra/behaviors/pageBehaviors'
import { getGreenPage, getCanReceiveIntegral, getGreenUserInfo, receiveIntegral } from '../../../extra/apis/greenEnergy/greenEnergy'
import { getMall } from '../../../extra/apis/common'
Page(
  master.build({
    behaviors: [pageBehaviors],
    data: {
      isFirst: true,
      mallName: '',
      topTagList,
      processValue: 0.5,
      fourIcon: [],
      twoIcon: [],
      swiperData: {
        folder: 'png',
        PhotoInfoList: [],
        previousMargin: '44rpx',
        nextMargin: '44rpx',
        DisplayWidth: 750,
        DisplayHeight: 320,
        curMcwxSwiperIdx: 0,
        attr: {},
        swiperHeight: '490rpx',
        auto: false,
        play: false,
        playTime: 0,
      },
      url: setUrl(),
    },
    async getMyCouponCount () {
      await getMyCouponCount({
        UID: common.getUid(),
      }).then(res => {
        if (res.d) {
          this.setData({
            'userInfo.couponCount': res.d,
          })
        }
      })
      return false
    },
    animatePromise (...options) {
      return new Promise(resolve => {
        this.animate(
          ...options,
          function () {
            resolve()
          }.bind(this)
        )
      })
    },
    getEnergy (e) {
      const { index } = e.currentTarget.dataset
      receiveIntegral({
        id: this.data.energyList[index].Id,
      }).then(res => {
        if (res.d?.bizCode) {
          this.getEnergySuccess(index)
          this.getGreenUserInfo()
        } else {
          common.showToast(res.d?.msg)
        }
      })
    },
    getEnergySuccess (index) {
      const positionConfig = greenValuePosition[index]
      const { left, bottom, width, height } = positionConfig
      const itemSelector = `.energy-item${index}`
      this.animatePromise(
        itemSelector,
        [
          { bottom: `${bottom}rpx`, left: `${left}rpx`, opacity: 1, width: '112rpx', height: '198rpx' },
          { bottom: `${323 + width / 2}rpx`, left: `${155 + height / 2}rpx`, opacity: 0, width: 0, height: 0 },
        ],
        300
      ).then(() => {
        const { allEnergyList } = this.data
        if (allEnergyList.length >= 6) {
          allEnergyList[index] = allEnergyList[5]
          allEnergyList.splice(5, 1)
        } else {
          allEnergyList[index] = null
        }
        this.setData({
          energyList: allEnergyList?.slice(0, 5)?.map((n, i) => ({ ...n, ...greenValuePosition[i] })),
          allEnergyList: allEnergyList,
        })
        this.clearAnimation(itemSelector)
      })
    },
    onLoad () {
      this.init()
      this.getMall()
    },
    onShow () {
      if (this.data.isFirst) {
        return
      }
      this.data.isFirst = false
      this.init()
    },
    async init () {
      return await Promise.all([this.getGreenPage(), this.getGreenEnergyList(), this.getGreenUserInfo(), this.getMyCouponCount()])
    },
    getMall () {
      getMall().then(res => {
        this.setData({
          mallName: res?.d?.Name || '',
        })
      })
    },
    async getGreenUserInfo () {
      await getGreenUserInfo().then(res => {
        if (res.d.data) {
          this.setData({
            userInfo: {
              ...this.data.userInfo,
              ...res.d.data,
            },
          })
        }
      })
      return false
    },
    async getGreenEnergyList () {
      return await getCanReceiveIntegral().then(res => {
        if (res.d) {
          const list = res.d.data
          this.setData({
            energyList: list?.slice(0, 5)?.map((n, i) => ({ ...n, ...greenValuePosition[i] })),
            allEnergyList: list,
          })
        }
      })
    },
    async getGreenPage () {
      return await getGreenPage().then(res => {
        if (!res.d?.data) {
          return
        }
        const { banner, upperBuoy, lowerBuoy, ...rest } = res.d.data
        const PhotoInfoList = banner?.map(n => ({
          Photo: n.picture,
          FocusVideo: n.picture,
          Url: n.url,
          isVideo: /\.mp4/.test(n?.picture || ''),
        }))
        this.setData({
          upperBuoy: {
            ...(upperBuoy || {}),
            ...(this.data.upperBuoy || {}),
          },
          lowerBuoy: {
            ...(lowerBuoy || {}),
            ...(this.data.lowerBuoy || {}),
          },
          ['swiperData.PhotoInfoList']: PhotoInfoList,
          ...rest,
        })
      })
    },
    // blockTouchStart(e) {
    //   const { type } = e.currentTarget.dataset
    //   this.data[type].dX = e.changedTouches[0]?.clientX - e.currentTarget?.offsetLeft
    //   this.data[type].dY = e.changedTouches[0]?.clientY - e.currentTarget?.clientY
    // },
    // blockTouchMove(e) {
    //   const { type } = e.currentTarget.dataset
    //   const { dWidth, dSide, dX, dHeight, dY } = this.data[type]
    //   let x, y
    //   const cX = e.changedTouches[0].clientX
    //   const cY = e.changedTouches[0].clientY
    //   const { windowWidth, windowHeight } = wx.getSystemInfoSync()
    //
    //   if (cX >= windowWidth - dWidth - dSide) {
    //     x = windowWidth - dWidth - dSide
    //   } else if (cX <= dSide + dX) {
    //     x = dSide
    //   } else {
    //     x = cX - dX
    //   }
    //
    //   if (cY >= windowHeight - dHeight - dSide) {
    //     y = windowHeight - dHeight - dSide
    //   } else if (cY <= dSide + dY) {
    //     y = dSide
    //   } else {
    //     y = cY - dY
    //   }
    //
    //   this.setData({
    //     [`${type}.dLeft`]: x,
    //     [`${type}.dTop`]: y,
    //   })
    // },
    // blockTouchEnd(e) {
    //   const { type } = e.currentTarget.dataset
    //   const { dLeft, dTop, dWidth, dHeight, dSide } = this.data[type]
    //   const { windowWidth, windowHeight } = wx.getSystemInfoSync()
    //   //初始默认值
    //   var x = dLeft
    //   var y = dTop
    //
    //   //中线x坐标
    //   var o = dLeft + dWidth / 2
    //
    //   //上下左右吸附阈值
    //   var t = dHeight / 2 + dSide
    //   var b = windowHeight - dHeight * 1.5 - dSide
    //   var l = dWidth / 2 + dSide
    //   var r = windowWidth - dWidth / 2 - dSide
    //
    //   if (dLeft <= l) {
    //     x = dSide
    //   } else if (dLeft + dWidth >= r) {
    //     x = windowWidth - dWidth - dSide
    //   } else {
    //     if (dTop < t) {
    //       y = dSide
    //     } else if (dTop >= b) {
    //       y = windowHeight - dHeight - dSide
    //     } else {
    //       //非阈值区域只考虑左右吸附
    //       if (o <= windowWidth / 2) {
    //         x = dSide
    //       } else {
    //         x = windowWidth - dWidth - dSide
    //       }
    //     }
    //   }
    //   this.setData({
    //     [`${type}.dLeft`]: x,
    //     [`${type}.dTop`]: y,
    //   })
    // },
    buoyLoadHandler (e) {
      const { type } = e.currentTarget.dataset
      const { width, height } = e.detail
      this.setData({
        [`${type}.dWidth`]: width,
        [`${type}.dHeight`]: height,
        [`${type}.dSide`]: 5,
        [`${type}.dBottom`]: 128,
      })
      wx.createSelectorQuery()
        .in(this)
        .select(`.${type}`)
        .boundingClientRect(rect => {
          const { windowWidth, windowHeight } = wx.getSystemInfoSync()
          const { dSide, dBottom } = this.data[type]
          const { width, height } = rect
          var left = windowWidth - rect.width - dSide
          var top = windowHeight - rect.height - dBottom

          this.setData({
            dWidth: width,
            dHeight: height,
            dLeft: left,
            dTop: top,
          })
        })
        .exec()
    },
  })
)
