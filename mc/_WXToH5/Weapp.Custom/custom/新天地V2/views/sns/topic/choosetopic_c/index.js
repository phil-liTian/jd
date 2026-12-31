
const app = getApp()
const common = require('../../../../utils/common.js')
const master = require('../../../../utils/app/master.js')
// const { resolveConfig } = require('prettier');
let { domain, statusBarHeight, windowHeight } = app.globalData
import getMallInfo from '../../../../extra/extraUtils/getMallInfo'
Page(master.build({
  data: {
    windowHeight: 0,
    statusBarHeight: 0,
    themeColor: '#fff',
    topicContext: '请选择你的话题',
    topicId: '',
    isShowBackTip: false,
    colorIndex: 0,
    colorId: '',
    over: false,
    PageSize: 10,
    PageIndex: 1,
    showcropper: false,
    cropperImgWidth: 332,
    cropperImgHeight: 361,
    cropperImgSrc: '',
    backgroundValue: 'rgba(51,51,51,1)',
    isTestPassed: false,
    isGoSelectTopic: false,
    ahaImgSrc: '',
    colorlist: [{ id: 1, titcolor: '#ffffff', stylecolor: 'linear-gradient(180deg, #ffffff 0%, #fbf3f3 100%)' }, { id: 2, titcolor: '#9D7458', stylecolor: 'linear-gradient(180deg, #aa907e 0%, #e0bfa9 100%)' }],
    itemList: [],
    waterMaskList: [],
    canvasWidth: '',
    canvasHeight: '',
    canvasTemImg: '',
    ahaImgUrlData: {},
    windowWidth: '',
    showMask: true,
    maskImg: {},
    moveableHidden: false,
    maskImgChange: {},
  },
  onLoad: async  function (options) {
    this.setData({
      mallInfo: await getMallInfo(),
    })
    let _this = this
    this.getAhaImgSrc(options)
    // 初始化图片数据
    wx.getSystemInfo({
      success (res) {
        _this.setData({
          windowWidth: res.windowWidth,
        })
      },
    })
    wx.createSelectorQuery().select('#maskCanvas').boundingClientRect(function (rect) {
      _this.setData({
        canvasWidth: rect.width,
        canvasHeight: rect.height,
      })
      _this.getWatermarks()
    }).exec()
  },
  getWatermarks: function () {
    let _this = this
    let data = { Mallid: getApp().globalData.mallId }
    common.invokeAPI(`${domain}api/custom/Community/GetWatermarks`, data, {
      successCallback: (res) => {
        if (res.d) {
          let waterMaskList = res.d
          for (var i in waterMaskList) {
            waterMaskList[i].OptionPhoto = common.formatImgUrl(waterMaskList[i].OptionPhoto, 114, 56, 3, 100, '_raw')
            waterMaskList[i].Watermark = common.formatImgUrl(waterMaskList[i].Watermark, 590, 250, 3, 100, '_raw')
            if(i == 0){
              waterMaskList[i].active = true
            }else{
              waterMaskList[i].active = false
            } 
          }
          _this.setData({
            waterMaskList,
          })
          this.setDropItem({
            url: waterMaskList[0].Watermark,
          })
        }
      },
      errorCallback: (res) => {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg,
        })
      },
    })
  },
  selectMaskPhoto: function (e) {
    let Watermark = e.currentTarget.dataset.photo
    let index = e.currentTarget.dataset.index
    let waterMaskList = this.data.waterMaskList
    waterMaskList.forEach(element => {
      element.active = false
    })
    this.setData({
      waterMaskList,
      moveableHidden: false,
    })
    this.setData({
      [`waterMaskList[${index}].active`]: true,
    })

    this.setDropItem({
      url: Watermark,
    })
  },
  onReady: function () {
    this.getStatusBarHeight()
  },
  onShow: function () {
    let { isGoSelectTopic } = this.data
    if (!isGoSelectTopic) {
      return
    }
    let topicObj = common.getCookie('selectTopicItem'),
      { id, topicContext } = topicObj ? JSON.parse(topicObj) : { topicId: '', topicContext: '' }

    if (!topicContext) {
      return
    }
    this.setData({
      topicId: id,
      topicContext,
    })
  },
  // 获取选择的图片
  getAhaImgSrc: function (options) {
    let { img: ahaImgSrc = '', CircleID = '', CircleName = '', TopicID: topicId, topicContext } = options
    ahaImgSrc = ahaImgSrc && decodeURIComponent(ahaImgSrc)

    this.setData({
      topicId: topicId ? topicId : '',
      topicContext: topicContext ? topicContext : '请选择你的话题',
      CircleID,
      CircleName,
      cropperImgSrc: ahaImgSrc,
      showcropper: true,
    }, () => {
      this.cropper = this.selectComponent('#image-cropper2')
      // 重置图片角度、缩放、位置
      this.cropper.imgReset()
    })
  },
  cropperload () {
    console.log('cropper初始化完成')
  },
  loadimage (e) {
    this.cropper.imgReset()
    console.log('图片加载完成', e.detail)
  },
  // 取消
  cancelCropper () {
    this.setData({
      showcropper: false,
    })
    wx.navigateBack()
  },
  // 提交裁剪图片
  submitCropper () {
    this.cropper.getImg(res => {
      let ahaImgSrc = res.url
      this.setData({
        ahaImgSrc,
        showcropper: false,
      }, () => {
        this.upLoadImg({ ahaImgSrc })
      })
    })
  },
  // 更换图片
  imgChangeHandle: function () {
    wx.chooseImage({
      count: 1,
      sizeType: ['compressed'],
      sourceType: ['album', 'camera'],
      success: (res) => {
        let url = res.tempFiles[0].path

        this.setData({
          cropperImgSrc: url,
          isTestPassed: false,
          isTestResult: '',
          showcropper: true,
        }, () => {
          this.cropper = this.selectComponent('#image-cropper2')
          // //重置图片角度、缩放、位置
          this.cropper.imgReset()

        })

        // this.setData({
        //   ahaImgSrc: url
        // }, function () {
        //   this.upLoadImg({
        //     ahaImgSrc: url
        //   });
        // });
      },
    })
  },
  // 上传图片
  upLoadImg: function ({ ahaImgSrc }) {
    wx.getFileSystemManager().readFile({
      filePath: ahaImgSrc,// 选择图片返回的相对路径
      encoding: 'base64', // 编码格式
      success: (res) => {
        let base64 = res.data
        // ahaImgSrc = 'data:image/jpg;base64,' + base64;
        common.uploadBase64(null, 'sp_mall', `data:image/jpg;base64,${base64}`, {
          successCallback: (res) => {
            let ahaSubmitSrc = res.filePath ? `sp_mall/${res.filePath}` : ''
            if (!ahaSubmitSrc) {
              this.setData({
                isTestPassed: false,
                isTestResult: '图片上传失败,请重新选择图片',
              })
              return
            }
            let ahaImgUrl = common.formatImgUrl(ahaSubmitSrc, 500, 0, 3, 100, '_raw')

            this.setData({
              ahaSubmitSrc,
              ahaImgUrl,
            }, function () {
              // ahaImgUrl = common.formatImgUrl(ahaImgUrl, 500, 0, 3, 100, '_raw');
              this.ALiImageScan({ ImageUrl: ahaImgUrl })
              this.setAhaImgUrlData()
            })

          },
          errorCallback: function (res) {
            console.log(res)
          },
        })
      },
    })
  },
  // 阿里图片检测
  ALiImageScan: function ({ ImageUrl }) {
    let data = { MallID: getApp().globalData.mallId, ImageUrl }
    common.invokeAPI(`${domain}api/custom/Community/ALiGreenImageScan`, data, {
      successCallback: (res) => {
        let bool = res && res.m == 1
        this.setData({
          isTestPassed: bool ? true : false,
          isTestResult: bool ? '' : res.e || res.errMsg,
        })
      },
      errorCallback: (res) => {
        this.setData({
          isTestPassed: false,
          isTestResult: res.e || res.errMsg,
        })
      },
    })
  },
  // 把背景图片变成本地图片存储
  setAhaImgUrlData: function () {
    let ahaImgUrl = this.data.ahaImgUrl
    let _this = this
    let data = {}
    wx.downloadFile({
      url: ahaImgUrl,
      success (res) {
        data.path = res.tempFilePath
        _this.setData({
          ahaImgUrlData: data,
        })
      },
    })
  },
  // 获取头部状态高度
  getStatusBarHeight: function () {
    this.setData({
      statusBarHeight,
      windowHeight,
    })
  },
  // 选择title主题颜色
  selectTitleColor: function (e) {
    let { titcolor: themeColor, index: colorIndex, id: colorId } = e.currentTarget.dataset
    this.setData({
      themeColor,
      colorId,
      colorIndex: themeColor ? colorIndex : -1,
    })
  },
  // 删除所有水印
  delAllItems: function () {
    items = []
    this.setData({
      itemList: [],
    })
  },
  // 话题返回
  topicBack: function () {
    this.setData({
      isShowBackTip: true,
    })
  },
  // 话题返回弹框里的'下次再说'
  nextSay: function () {
    this.setData({
      isShowBackTip: false,
    }, function () {
      common.removeCookie('textareaInput')
      common.removeCookie('getShopName')
      common.removeCookie('selectCircleItem')
      common.removeCookie('selectTopicItem')
      wx.navigateBack({
        delta: 1,
      })
    })
  },
  // 继续发布
  goOnRelease: function () {
    this.setData({
      isShowBackTip: false,
    })
  },
  // 去选择话题
  goSelectTopic: function () {
    let url = `${domain}a/custom/${getApp().globalData.mallId}/topic/selecttopic/index`
    this.setData({
      isGoSelectTopic: true,
    }, () => {
      common.goRoutePage(url, '', false, true)
    })
  },
  // 下一步
  nextHandle: function () {
    let { themeColor, colorId, topicId, topicContext, canvasSynImgSrc, canvasSynImgUrl,ahaSubmitSrc,ahaImgUrl, isTestPassed, CircleID, CircleName } = this.data
    if (!isTestPassed || !canvasSynImgUrl) return
    topicContext = topicId != '' ? topicContext : ''
    let urlstr = `canvasSynImgSrc=${encodeURIComponent(canvasSynImgSrc)}&canvasSynImgUrl=${encodeURIComponent(canvasSynImgUrl)}&ahaSubmitSrc=${encodeURIComponent(ahaSubmitSrc)}&img=${encodeURIComponent(ahaImgUrl)}&themeColor=${themeColor}&colorId=${colorId}&topicId=${topicId}&topicContext=${topicContext}&CircleID=${CircleID}&CircleName=${CircleName}`,
      url = `${domain}a/custom/${getApp().globalData.mallId}/topic/publish/index?${urlstr}`
    common.goRoutePage(url, '', false, true)
  },

  /**
   * 初始化拖拽图片
   */
  setDropItem (imgData) {
    // let data = {}
    let { canvasWidth, canvasHeight, windowWidth } = this.data
    wx.getImageInfo({
      src: imgData.url,
      success: res => {
        this.setData({
          maskImg: {
            width: res.width/2, // 宽度
            height: res.height/2,// 高度
            image: imgData.url, // 地址
            path: res.path,
            y: 21, // top定位
            x: (canvasWidth - res.width/2) / 2, // left定位
            scale: 1,
          },
          maskImgChange: {
            x: (canvasWidth - res.width/2) / 2,
            y: 21,
            scale: 1,
          },
        })
      },
    })
  },
  // 删除图片
  deleteItem: function (e) {
    let waterMaskList = this.data.waterMaskList
    waterMaskList.forEach(element => {
      element.active = false
    })
    this.setData({
      waterMaskList,
      moveableHidden: true,
    })
  },
  // 生成图片
  createImg: function () {
    let _this = this
    wx.createSelectorQuery()
      .select('#maskCanvas')
      .fields({ node: true, size: true },
        function (res) {

          const width = res.width || 664 / 2,
            height = res.height || 722 / 2,
            canvas = res.node,
            ctx = canvas.getContext('2d')
          // const dpr = wx.getSystemInfoSync().pixelRatio
          const dpr = 2
          canvas.width = width * dpr
          canvas.height = height * dpr
          ctx.scale(dpr, dpr)
          ctx.setTransform(dpr, 0, 0, dpr, 0, 0)
          _this.synthesis(canvas, ctx, dpr)

        }).exec()
  },
  // 合成图片
  async synthesis (canvas, ctx, dpr) { // 合成图片
    let _this = this
    let width = canvas.width / dpr,
      height = canvas.height / dpr
    let ahaImgUrlData = this.data.ahaImgUrlData
    let maskImg = this.data.maskImg
    let maskImgChange = this.data.maskImgChange
    let img = await this.canvasCreateImage(canvas, ahaImgUrlData.path)
    ctx.save()
    ctx.fillStyle = '#fff'
    ctx.fillRect(0, 0, width, height)
    ctx.restore()
    ctx.save()
    ctx.drawImage(img, 0, 0, width, height)
    ctx.restore()


    /*
        num为canvas内背景图占canvas的百分比，若全背景num =1
        prop值为canvas内背景的宽度与可移动区域的宽度的比，如一致，则prop =1;
       */
    // 画组件
    const num = 1,
      prop = 1
    if (!this.data.moveableHidden) {
      let imgMask = await _this.canvasCreateImage(canvas, maskImg.path)
      ctx.save()
      ctx.translate(width * (1 - num) / 2, 0)
      ctx.translate(maskImgChange.x * prop, maskImgChange.y * prop) // 圆心坐标
      // ctx.translate(-(maskImg.width * maskImg.scale * prop / 2), -(maskImg.height  *maskImg.scale * prop / 2))
      ctx.drawImage(imgMask, 0, 0, maskImg.width * maskImgChange.scale * prop, maskImg.height * maskImgChange.scale * prop)
      ctx.restore()
      // console.log("图片合成结束");
    }
    wx.canvasToTempFilePath({
      canvas,
      width: width,
      height: height,
      destWidth: width * dpr,
      destHeight: height * dpr,
      fileType: 'jpg',
      canvasId: 'maskCanvas',
      success: res => {
        let canvasTemImg = res.tempFilePath
        wx.getFileSystemManager().readFile({
          filePath: canvasTemImg,// 选择图片返回的相对路径
          encoding: 'base64', // 编码格式
          success: (res) => {
            let base64 = res.data
            // ahaImgSrc = 'data:image/jpg;base64,' + base64;
            common.uploadBase64(null, 'sp_mall', `data:image/jpg;base64,${base64}`, {
              successCallback: (res) => {
                let canvasSynImgSrc = res.filePath ? `sp_mall/${res.filePath}` : ''
                if (!canvasSynImgSrc) {
                  wx.showToast({
                    icon: 'none',
                    duration: 2000,
                    title: '图片转换失败',
                  })
                  return
                }
                let canvasSynImgUrl = common.formatImgUrl(canvasSynImgSrc, width* dpr, height* dpr, 3, 100, '_raw')
                _this.setData({
                  canvasSynImgSrc,
                  canvasSynImgUrl,
                })
                _this.nextHandle()
              },
              errorCallback: function (res) {
                console.log(res)
              },
            })
          },
        })

      },
      fail (err) {
        console.log(err)
      },
    }, this)

  },
  canvasCreateImage (canvas, url) {
    return new Promise((resolve, reject) => {
      const imgObj = canvas.createImage()
      imgObj.onload = async () => {
        resolve(imgObj)
      }
      imgObj.onerror = async (e) => {
        console.error('err:', e)
        resolve('')
      }
      imgObj.src = url
    })
  },

  handleScrollUpper: function () {
    this.setData({
      showMask: true,
    })
  },
  handleScrollLower: function () {
    this.setData({
      showMask: false,
    })
  },
  handleScale: function (e) {
    let { x, y, scale } = e.detail
    this.setData({
      ['maskImgChange.scale']: scale,
      ['maskImgChange.x']: x,
      ['maskImgChange.y']: y,
    })
  },
  handleChange: function (e) {
    let { x, y, source } = e.detail
    this.setData({
      ['maskImgChange.x']: x,
      ['maskImgChange.y']: y,
    })
  },
}))
