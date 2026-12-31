const master = require('../../../utils/app/master.js')
import { getMallExtentionConfig } from '../../../extra/apis/common'
let startY = 0
let animateTimer = null
Page(
  master.build({
    data: {
      bgLoaded: false,
      loadPhotoNumber: 0,
      descList: [],
      windowHeight: wx.getSystemInfoSync().windowHeight,
      currentIndex: 0,
      autoPlayEnd: false,
      allLoaded: false,
    },
    timer: null,
    bgLoadhandler() {
      // if (this.data.descList.length > 0) {
      //   this.autoplay()
      // }
      this.data.bgLoaded = true
    },
    onLoad() {
      const { mallId, domain } = getApp().globalData
      this.setData({
        'url.bodegaUrl': `${domain}a/custom/${mallId}/shopping/bodega`,
        'url.custommade': `${domain}a/custom/${mallId}/shopping/custommade`,
        'url.weixinService': `${domain}a/home/${mallId}/Feedback/List`,
      })

      Promise.all([this.getCanvas(), this.getConfig()]).then(() => {
        this.loadImage()
      })
    },
    getCanvas() {
      return new Promise(resolve => {
        this.createSelectorQuery()
          .select('#canvas')
          .fields({
            node: true,
            size: true,
          })
          .exec(info => {
            const { node: canvas } = info[0]
            this.data.canvas = canvas
            resolve()
          })
      })
    },
    callService() {
      wx.makePhoneCall({
        phoneNumber: getApp().globalData.serviceMobile,
      })
    },
    loadImage() {
      wx.showLoading({
        title: '',
      })
      const { descList } = this.data
      const promiseList = []
      const promiseListFirst = []
      descList.forEach((n, i) => {
        /* 默认显示 */
        if (i === 0) {
          promiseListFirst.push(this.imageLoadHandler(n.title))
          promiseListFirst.push(this.imageLoadHandler(n.year))
          promiseListFirst.push(this.imageLoadHandler(n.photo))
          promiseListFirst.push(this.imageLoadHandler(n.desc))
          return
        }
        promiseList.push(this.imageLoadHandler(n.title))
        promiseList.push(this.imageLoadHandler(n.year))
        promiseList.push(this.imageLoadHandler(n.photo))
        promiseList.push(this.imageLoadHandler(n.desc))
      })
      // promiseList.push(this.imageLoadHandler(bgImage))
      Promise.all(promiseList).then(() => {
        this.data.isLoadingEnd = true
        wx.hideLoading()
        if (this.data.isLoadingEnd) {
          this.autoplay()
        }
      })
      Promise.all(promiseListFirst).then(() => {
        this.runAnimateFirst()
      })
    },
    imageLoadHandler(src) {
      const { canvas } = this.data
      return new Promise(resolve => {
        const image = canvas.createImage()
        image.src = src
        image.onload = () => {
          resolve()
        }
      })
    },
    async getConfig() {
      return await getMallExtentionConfig({
        ConfigKey: 'JGJHomeDescImages',
      }).then(res => {
        if (!res.d) {
          return
        }
        const data = JSON.parse(res.d.ConfigValue || '{}')
        this.setData({
          ...data,
          bgImage: data?.bgImage?.replace(/\.png$/, '.jpg'),
        })

        // if (this.data.bgLoaded) {
        //   this.photoLoadHandler(false)
        // }
      })
    },
    loop() {
      return
    },
    animatePromise(...options) {
      return new Promise(resolve => {
        this.animate(
          ...options,
          function() {
            // this.clearAnimation(options[0])
            resolve()
          }.bind(this),
        )
      })
    },
    runAnimateFirst() {
      this.animatePromise('.title-image0', [{ translateY: `0`, opacity: 1 }].filter(Boolean), 0)
      this.animate('.fade-show', [{ opacity: 1 }], 0)
      this.animate('.photo-show', [{ opacity: 1 }], 0)
    },
    async runAnimate(type) {
      const { currentIndex } = this.data
      if (!type && currentIndex === 0) {
        return
      } else {
        type = type || 'up'

        this.animatePromise(
          type === 'up' ? `.title-image${currentIndex - 1}` : `.title-image${currentIndex + 1}`,
          [
            type === 'up' && { translateY: `0`, opacity: 1 },
            type === 'up' && { translateY: `-100%`, opacity: 0 },
            type !== 'up' && { translateY: `0`, opacity: 1 },
            type !== 'up' && { translateY: `100%`, opacity: 0 },
          ].filter(Boolean),
          400,
        )
        this.animatePromise(
          `.title-image${currentIndex}`,
          [
            type === 'up' && { translateY: `100%`, opacity: 0 },
            type === 'up' && { translateY: `0`, opacity: 1 },
            type !== 'up' && { translateY: `-100%`, opacity: 0 },
            type !== 'up' && { translateY: `0`, opacity: 1 },
          ].filter(Boolean),
          400,
        )
      }

      this.animate('.fade-show', [{ opacity: 0.5 }, { opacity: 1 }], 600)
      this.animate(
        '.photo-show',
        [
          { opacity: 0.5, scale3d: [0.85, 0.85, 0.85] },
          { opacity: 1, scale3d: [1, 1, 1] },
        ],
        300,
      )
    },
    autoplay(index = 0) {
      this.setData({
        allLoaded: true,
      })
      const { descList } = this.data
      const next = index + 1
      this.timer = setTimeout(() => {
        this.setData(
          {
            currentIndex: next,
          },
          () => {
            this.runAnimate()
          },
        )

        if (index < descList.length - 2) {
          this.autoplay(next)
        } else {
          clearTimeout(this.timer)
          this.timer = null
          this.setData({
            autoPlayEnd: true,
          })
          this.data.autoPlayEnd = true
        }
      }, 1200)
    },
    touchstart(e) {
      if (!this.data.autoPlayEnd) {
        return
      }
      const { pageY } = e.changedTouches[0]
      startY = pageY
      // lastY = pageY
    },
    touchmove() {
      // const { pageY } = e.changedTouches[0]
      // lastY = pageY
    },
    touchend(e) {
      if (!this.data.autoPlayEnd) {
        return
      }
      const { pageY } = e.changedTouches[0]
      const {
        currentIndex,
        descList: { length },
      } = this.data
      if (startY - pageY > 100) {
        if (currentIndex === length - 1) {
          return
        }
        this.setData({
          currentIndex: Math.min(currentIndex + 1, length - 1),
        })
        clearTimeout(animateTimer)
        animateTimer = setTimeout(() => {
          this.runAnimate('up', currentIndex)
        }, 0)
      }
      if (pageY - startY > 100) {
        if (currentIndex === 0) {
          return
        }
        this.setData({
          currentIndex: Math.max(currentIndex - 1, 0),
        })
        clearTimeout(animateTimer)
        animateTimer = setTimeout(() => {
          this.runAnimate('down', currentIndex)
        }, 0)
      }
    },
    photoLoadHandler(e) {
      const { width, height } = e.detail
      const { index, type, height: h } = e.currentTarget.dataset
      this.setData({
        [`descList[${index}].${type}Width`]: (h / height) * width,
      })
    },
  }),
)
