
const app = getApp()
const common = require('../../../../utils/common.js')
const master = require('../../../../utils/app/master.js')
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
    colorId: 1,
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
  },
  onLoad: async function (options) {
    this.getAhaImgSrc(options)
    this.setData({
      mallInfo: await getMallInfo(),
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
    let { themeColor, colorId, topicId, topicContext, ahaSubmitSrc, ahaImgUrl, isTestPassed, CircleID, CircleName } = this.data
    if (!isTestPassed || !ahaImgUrl) return
    topicContext = topicId != '' ? topicContext : ''
    let urlstr = `ahaSubmitSrc=${encodeURIComponent(ahaSubmitSrc)}&img=${encodeURIComponent(ahaImgUrl)}&themeColor=${themeColor}&colorId=${colorId}&topicId=${topicId}&topicContext=${topicContext}&CircleID=${CircleID}&CircleName=${CircleName}`,
      url = `${domain}a/custom/${getApp().globalData.mallId}/topic/publish/index?${urlstr}`
    common.goRoutePage(url, '', false, true)
  },
}))
