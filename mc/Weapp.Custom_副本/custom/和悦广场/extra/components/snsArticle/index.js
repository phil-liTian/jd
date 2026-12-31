import commonBehavior from '../commonBehavior'
import common from '../../../utils/common'
import { dealWidthImage, getQueryParam } from '../../extraUtils/extraUtils'
import { canvas2ImageSrc, checkSaveImage, loadImages, saveImage, drawText, circleImg } from '../../extraUtils/poster'
import { likeArticle, collectionArticle, updateArticleStatus, shareArticle } from '../../apis/sns'
Component({
  behaviors: [commonBehavior],
  properties: {
    item: {
      type: Object,
      observer: 'initItem',
    },
    circleDetail: { type: Object },
    showAll: {
      type: Boolean,
      value: false,
    },
    type: {
      type: String,
    },
    index: {
      type: Number,
      value: -1,
    },
  },
  data: {
    ...(function (){
      const {domain, mallId} = getApp().globalData
      return {
        publishArticle: `${domain}a/custom/${mallId}/sns/publishArticle?id=`,
      }
    }()),
    showToolPanel: false,
    containerStyle: 'line-height: 48rpx;',
    isShowSharePopup: false,
    showShareSelectPanel: false,
    overHeight: false,
    localItem: {},
    currentSwiper: 0,
    videoSize: {
      height: '',
      width: '',
    },
  },
  ready () {
    const { domain, mallId } = getApp().globalData
    this.setData({
      detailUrl: `${domain}a/custom/${mallId}/sns/articleDetail?id=`,
      searchUrl: `${domain}a/custom/${mallId}/sns/searchUrl?type=article&key=`,
    })
  },
  methods: {
    videoPlaying (e) {
      const { currentTime, duration } = e.detail
      if (currentTime > duration / 2) {
        this.triggerEvent('played')
      }
    },
    swiperChange (e) {
      this.setData({
        currentSwiper: e.detail.current,
      })
    },
    linkClickHandler (e) {
      const { item } = e.currentTarget.dataset
      // 类型（0.第三方链接；1.电商；2.活动；3.优惠；4.团购）
      const { Type } = item
      const { domain, mallId } = getApp().globalData
      const url = {
        activityDetailUrl: `${domain}a/hui/${mallId}/activity/detailV2?id=${item.Id}`,
        discountDetailUrl: `${domain}a/hui/${mallId}/promotion/detail?id=${item.Id}`,
        tuanDetailUrl: `${domain}a/tuan/${mallId}/tuan/detail?id=${item.Id}`,
        goodsDetailUrl: `${domain}a/shopping/${mallId}/product/detail?id=${item.Id}`,
      }
      if (Type === 1) {
        common.goRoutePage(url.goodsDetailUrl)
        return
      }
      if (Type === 2) {
        common.goRoutePage(url.activityDetailUrl)
        return
      }
      if (Type === 3) {
        common.goRoutePage(url.discountDetailUrl)
        return
      }
      if (Type === 4) {
        common.goRoutePage(url.tuanDetailUrl)
        return
      }
      common.goRoutePage(item.Url)
    },
    changeArticleStatus (e) {
      const { item } = e.currentTarget.dataset
      updateArticleStatus({
        Type: item.Status === 2 ? 0 : 1,
        ArticleId: item.Id,
        showToolPanel: false,
      }).then(res => {
        if (res.d.bizCode) {
          const status = item.Status === 2 ? 0 : 2
          this.setData({
            ['localItem.Status']: status,
            showToolPanel: false,
          })
          const pageList = getCurrentPages()
          const lastPage = pageList[pageList.length - 2]
          lastPage?.updateList?.( {
            Status: status,
            Id: item.Id,
          })
          common.showToast(item.Status === 2 ? '取消成功': '置顶成功')
          this.triggerEvent('refresh')
        }
      })
    },
    closePanel () {
      this.setData({
        isShowSharePopup: false,
        showShareSelectPanel: false,
        showToolPanel: false,
      })
    },
    shareSelect (showPanel = true) {
      this.setData({
        showShareSelectPanel: showPanel,
      })
      const { detailUrl } = this.data
      const { item } = this.properties
      const pages = getCurrentPages()
      const { isVideo } = this.data
      const firstPath = item?.Pictures?.[0]
      const image = isVideo
        ? getQueryParam(decodeURIComponent(firstPath)?.replace(/;;;;;/g, '.'), 'poster')
        : dealWidthImage(/sp_mall/.test(firstPath) ? firstPath : `sp_mall/${firstPath}`)
      pages[pages.length - 1]?.setShare({
        ...item,
        Pictures: [image],
        path: `${detailUrl}${item.Id}`,
      })
    },
    /* 点赞 */
    likeHandler (e) {
      const { type: Type } = e.currentTarget.dataset
      const {
        localItem: { LikeCount },
      } = this.data
      likeArticle({
        ArticleId: this.properties.item.Id,
        Type,
      }).then(res => {
        if (res.d.bizCode) {
          this.setData({
            ['localItem.hasLike']: +Type === 1,
            ['localItem.LikeCount']: LikeCount + (+Type === 1 ? 1 : -1),
          })
          this.triggerEvent('changeDetail', {
            index: this.properties.index,
            hasLike: +Type === 1,
            LikeCount: LikeCount + (+Type === 1 ? 1 : -1),
            noNeedChange: true,
          }, false)
        }
      })
    },
    collectionArticle (e) {
      const {
        localItem: { CollectionCount },
      } = this.data
      const { type: Type } = e.currentTarget.dataset
      collectionArticle({
        ArticleId: this.properties.item.Id,
        Type,
      }).then(res => {
        if (res.d.bizCode) {
          this.setData({
            ['localItem.hasCollection']: +Type === 1,
            ['localItem.CollectionCount']: CollectionCount + (+Type === 1 ? 1 : -1),
          })
          this.triggerEvent('changeDetail', {
            index: this.properties.index,
            hasCollection: +Type === 1,
            CollectionCount: CollectionCount + (+Type === 1 ? 1 : -1),
            noNeedChange: true,
          })
        }
      })
    },
    setVideoSize ({ width, height }) {
      const maxW = (400 / height) * width
      if (maxW > 640) {
        this.setData({
          videoSize: {
            height: (640 / width) * height,
            width: 640,
          },
        })
        return
      }
      this.setData({
        videoSize: {
          height: 400,
          width: maxW,
        },
      })
    },
    initItem (value) {
      const { type } = this.properties
      let videoSrc = value?.Pictures?.[0]?.replace(/\//g, '')?.replace(/sp_mall/, 'sp_mall/') || ''
      const isVideo = videoSrc && !/(\.png|\.jpg|\.jpeg)/.test(videoSrc)
      if (isVideo) {
        videoSrc = `https://${getApp().globalData.domain?.includes('https://m-t.mallcoo.cn') ? 'v1-t' : 'v1'}.mallcoo.net/${videoSrc}`
        const width = videoSrc?.split('width=')?.[1]?.split('&')?.[0]
        const height = videoSrc?.split('height=')?.[1]?.split('&')?.[0]
        this.setVideoSize({
          width,
          height,
        })
      }
      const time = value.UpdateArticleTime || value.CreateTime
      this.data.pictures = value.Pictures
      this.setData({
        pictures: value.Pictures,
      })

      this.setData({
        articleCreateTime: time ? common.dateFormat(time, 'MM/dd HH:mm') : '',
        localItem: {
          ...value,
          Content: type === 'detail' ? value.Content : value.Content?.replace(/<\/?[^>]+>/g, ''),
        },
        isVideo,
        videoSrc: encodeURI(videoSrc?.split('?')?.[0]),
        ExternalLinks: value?.ExternalLinks?.filter(n => n.Title) || [],
      })
      const { showAll } = this.properties
      if (!showAll) {
        this.setDescHeight()
      }
      this.setImageClass(value?.Pictures?.length)
    },
    setImageClass (length) {
      let imageClass = ''
      let mode = ''
      if (length === 1) {
        imageClass = 'single-picture'
        mode = 'heightFix'
      }
      if (length === 2) {
        imageClass = 'two-picture'
        mode = 'aspectFill'
      }
      if (length === 3) {
        imageClass = 'three-picture'
        mode = 'aspectFill'
      }
      if (length >= 4) {
        imageClass = 'more-then-four-picture'
        mode = 'aspectFill'
      }
      this.setData({
        imageClass,
        imageMode: this.properties.type === 'detail' ? 'aspectFill' : mode,
      })
    },
    async renderPost () {
      shareArticle({ ArticleId: this.properties.item.Id })
      this.setData({
        isShowSharePopup: true,
        showShareSelectPanel: false,
      })
      wx.showLoading({
        title: '正在生成海报',
      })
      await this.createPoster()
      wx.hideLoading()
    },
    setDescHeight () {
      this.createSelectorQuery()
        .select('.item-sub-title.hidden')
        .boundingClientRect()
        .exec(res => {
          this.setData({
            overHeight: res[0]?.height >= 55,
          })
        })
    },
    showSharePopup () {
      this.setData({
        isShowSharePopup: true,
      })
    },
    closePoster () {
      this.setData({
        isShowSharePopup: false,
      })
    },
    getQrCode () {
      const { domain, mallId, appId } = getApp().globalData
      const url = `${domain}a/custom/${mallId}/sns/articleDetail?id=${this.properties.item.Id}`
      return `${domain}a/liteapp/api/WxMiniAppCode/GetWxaShortCode?appId=${appId}&path=${encodeURIComponent(url)}&mallId=${mallId}`
    },
    async savaPoster () {
      await checkSaveImage()
      await saveImage(this.data.posterImgUrl)
      this.closePoster()
      wx.showToast({
        icon: 'none',
        duration: 2000,
        title: '保存成功',
      })
    },
    createSelectorQueryPromise () {
      return new Promise(resolve => {
        this.createSelectorQuery()
          .select('#myCanvas')
          .fields({ node: true, size: true }, async res => {
            const { width, height, node: canvas } = res

            const ctx = canvas.getContext('2d')
            const dpr = wx.getSystemInfoSync().pixelRatio
            canvas.width = width * dpr
            canvas.height = height * dpr
            // ctx.scale(dpr, dpr)
            await this.render(canvas, ctx, dpr)
            resolve()
          })
          .exec()
      })
    },
    async createPoster () {
      await this.createSelectorQueryPromise()
      return false
    },
    async render (canvas, ctx) {
      const {
        item: { Pictures, Title: title, Avatar, NickName },
      } = this.properties
      const { isVideo } = this.data
      const firstPath = Pictures[0]
      const image = isVideo
        ? getQueryParam(decodeURIComponent(firstPath)?.replace(/;;;;;/g, '.'), 'poster')
        : dealWidthImage(/sp_mall/.test(firstPath) ? firstPath : `sp_mall/${firstPath}`)
      this.data.isRendered = true
      try {
        const [bgImage, qrCode, avatar] = await loadImages([image, this.getQrCode(), Avatar], canvas)
        const { width, height } = canvas
        // eslint-disable-next-line no-inner-declarations
        function calc (number) {
          return (width / 308) * number
        }
        ctx.fillStyle = '#fff'
        ctx.fillRect(0, 0, width, height)
        /* 昵称 */
        ctx.font = `${calc(14)}px PingFangSC-Regular,sans-serif`
        ctx.fillStyle = 'rgba(201,172,143,1)'
        ctx.fillStyle = '#333'
        /*  昵称 */
        drawText(ctx, NickName, calc(56), calc(34), calc(236), calc(14), 1)
        /* 头像 */
        circleImg(ctx, avatar, calc(12), calc(12), calc(18))
        ctx.drawImage(bgImage, calc(12), calc(64), calc(284), calc(284))
        ctx.drawImage(qrCode, calc(197), calc(372), calc(98), calc(98))
        ctx.save()
        this.drawLeftBottom(ctx, canvas, title, calc)
        const posterImgUrl = await canvas2ImageSrc(canvas, { destWidth: canvas.width, destHeight: canvas.height, fileType: 'png' })
        this.setData({
          posterImgUrl,
        })
        wx.hideLoading()
      } catch (e) {
        console.error(e)
        common.showToast('图片加载失败')
        wx.hideLoading()
      }
    },
    drawLeftBottom (ctx, canvas, title, calc) {
      ctx.translate(0, calc(372))
      ctx.font = `${calc(14)}px PingFangSC-Regular,sans-serif`

      ctx.fillStyle = 'rgba(201,172,143,1)'
      ctx.fillStyle = '#666666'
      drawText(ctx, title, calc(16), calc(20), calc(168), calc(20), 2)
      ctx.font = `${calc(12)}px PingFangSC-Regular,sans-serif`
      ctx.fillStyle = 'rgba(201,172,143,1)'
      ctx.fillStyle = '#999'
      drawText(ctx, '长按识别右侧小程序码', calc(12), calc(80), calc(236), calc(14), 1)
    },
    commentHandler () {
      const pages = getCurrentPages()
      const { type, item } = this.properties
      const { detailUrl } = this.data
      if (type === 'detail') {
        pages[pages.length - 1]?.commentItem({
          currentTarget: {
            dataset: {
              index: -1,
            },
          },
        })
      } else {
        this.gotoPage({
          currentTarget: {
            dataset: {
              url: `${detailUrl}${item.Id}&toComment=1`,
            },
          },
        })
      }
    },
    shareFriendCircle () {
      this.setData({
        showFriendCircleTip: true,
        showShareSelectPanel: false,
      })
    },
    closeShareFriendCircle () {
      this.setData({
        showFriendCircleTip: false,
      })
    },
    showToolPanelHandler () {
      this.setData({
        showToolPanel: true,
      })
    },
    editContent () {
      const {
        publishArticle,
        item,
      } = this.data
      this.gotoPage({
        currentTarget: {
          dataset: {
            url: `${publishArticle}${item.Id}`,
          },
        },
      })
      this.setData({
        showToolPanel: false,
      })
    },
    removeArticle () {
      this.setData({
        showConfirm: true,
        modalType: 'removeArticle',
        modal: {
          title: '是否删除该帖子', // 是否跳过订阅
          cancelText: '否',
          confirmText: '是', // 继续查看
        },
      })
      this.setData({
        showToolPanel: false,
      })
    },
    removeArticleSubmit () {
      const { item } = this.data
      updateArticleStatus({
        Type: 2,
        ArticleId: item.Id,
      }).then(res => {
        if (res.d.bizCode) {
          const pageList = getCurrentPages()
          const lastPage = pageList[pageList.length - 2]
          lastPage?.removeItem?.(item.Id)
          common.showToast('删除成功')
        }
      })
    },
    confirmHandler () {
      const { modalType } = this.data
      if (modalType === 'removeArticle') {
        this.removeArticleSubmit()
      }
    },
    cancelHandler () {
      this.setData({
        showConfirm: false,
      })
    },
  },
})
