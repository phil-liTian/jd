import master from '../../../utils/app/master'
import { UploadTask } from '../../../extra/extraUtils/uploadTask'
import common from '../../../utils/common'
import styleBehavior from '../behavirs/style'
import { render } from '../utils/drawProcessCircle'
import { getWeRunData } from '../utils/weRunData'
import { getTaskDetail, completeTask, getTaskAssociationList,getTaskProgressList } from '../apis/index'
import { getPageUrl } from '../../../extra/extraUtils/extraUtils'
import getShareData from '../utils/getShareData'
import checkDistance from '../utils/adress'

Page(master.build({
  behaviors: [styleBehavior],
  data: {
    ...getPageUrl([
      { pre: 'custom', next: 'greenEnergyTaskRecord', name: 'greenEnergyTaskRecord' },
      { pre: 'custom', next: 'greenEnergyIndex', name: 'greenEnergyIndex' },
      { pre: 'view', next: 'page/index', name: 'viewPage' },
      { pre: 'hui', next: 'activity/detailV2', name: 'activity' },
    ]),
    ...(function () {
      return {
        stepStatus: false,
        loading: true,
        currentPageCategory: 0,
        pageCategory: [{
          label: '全部',
          value: 0,
        },
        {
          label: '可送绿能',
          value: 1,
        },
        {
          label: '已送绿能',
          value: 2,
        },
        ],
        disabled: false,
        uploading: false,
        successPopup: false,
        examplePopup: false,
        level: 1,
        task: {
        },
      }
    }()),
  },
  async onShow () {
    this.getThemeConfig(1, false, 'baseVar2')
    this.getThemeConfig()
    this.getConfig()
    const { shopName, shopId } = this.options
    this.setData({
      shopName: decodeURIComponent(shopName || ''),
      shopId: shopId || '',
    })
    wx.hideShareMenu()
 
    await this.getTaskDetail()
    if (this.options.cid && !this.isShowClickPoint) { 
      this.clickPointHandler(this.options)
      this.isShowClickPoint = true
    }
  },
  getTaskDetail () {
    return getTaskDetail({
      id: this.options.id,
      shopId: this.options.shopId,
    }).then(res => {
      if (res.bizCode !== 1) {
        return
      }
      const { taskForm: type, hasShare,referencePhotoList,referencePhoto } = res.data

      if(!referencePhotoList?.length) {
        res.data.referencePhotoList = [referencePhoto]
      }
      if (hasShare) {
        wx.showShareMenu({
          withShareTicket: true,
          menus: ['shareAppMessage', 'shareTimeline'],
        })
      }
      if (type === 3) {
        this.getCacheRunData()
      }
      if (type === 6 || type === 7) {
        this.getTaskAssociationList()
      }
      this.getTaskProgressList(type)
      this.setData({
        detail: res.data,
        commonType: type !== 6 && type !== 7,
        task: {
          type,
        },
      })
    })
  },
  getTaskProgressList (taskForm) { 
    getTaskProgressList({
      pageIndex: 1,
      pageSize: 1,
      taskForm,
    }).then(res => {
      if (res.bizCode !== 1) { 
        return
      }
      this.setData({
        taskCount: res.data.totalCount,
      })
    })
  },
  getTaskAssociationList () {
    this.setData({
      loading: true,
    })
    getTaskAssociationList({
      id: this.options.id,
      type: this.data.currentPageCategory,
    }).then(res => {
      if (res.bizCode !== 1) {
        this.setData({
          loading: false,
        })
        return
      }
      const { viewPageUrl, activityUrl, detail: { taskForm, id } } = this.data
      function pageItem (n) {
        return {
          ...n,
          url: `${viewPageUrl}?taskId=${id}&id=${n.id}&energy=${n.taskEnergy}&time=${15}&received=${n.received ? 1: 0}`,
        }
      }
      function activityItem (n) {
        const { startTime, endTime } = n
        return {
          ...n,
          startTime: common.dateFormat(startTime, 'yyyy.MM.dd'),
          endTime: common.dateFormat(endTime, 'yyyy.MM.dd'),
          url: `${activityUrl}?id=${n.id}`,
        }
      }
      this.setData({
        list: res.data?.map(taskForm === 6 ? pageItem : activityItem),
        loading: false,
      })
    }).catch(() => {
      this.setData({
        loading: false,
      })
    })
  },
  autologinCallback () {
    const isLogin = common.isLogin()
    this.setData({
      isLogin,
    })
    if (!isLogin) {
      return
    }
    this.checkBlackList()
  },
  getCacheRunData () {
    const cacheRunData = wx.getStorageSync('greenEnergyWeRunData')
    const date = common.dateFormat(new Date(), 'yyyy-MM-dd')
    if (cacheRunData?.date === date) {
      this.setData({
        weRunData: cacheRunData.weRunData,
      })
    }
  },

  showExamplePopup () {
    this.setData({
      examplePopup: true,
    })
  },
  closeExamplePopup () {
    this.setData({
      examplePopup: false,
    })
  },
  showSuccessPopup () {
    this.setData({
      successPopup: true,
    }, () => {
      if ([8, 10, 12].includes(this.data.detail.taskForm)) {
        this.initCanvas()
      }
    })
  },
  initCanvas () {
    wx.createSelectorQuery()
      .in(this)
      .select('#processCanvas')
      .fields({ node: true, size: true }, res => {
        const { width, height, node: canvas } = res || {}
        if (!canvas) {
          return
        }
        const ctx = canvas.getContext('2d')
        const dpr = wx.getSystemInfoSync().pixelRatio
        canvas.width = width * dpr
        canvas.height = height * dpr
        ctx.scale(dpr, dpr)
        this.data.processCanvas = {
          ctx,
          width,
        }
        this.renderProcess(0)
      })
      .exec()
  },
  renderProcess (process) {
    const { brandGrey3, yellowColor } = this.data.themeConfig.colors
    if (!this.data.processCanvas) {
      return
    }
    const { ctx, width } = this.data.processCanvas
    render.call(this, process, ctx, width / 60, 22, 30, {
      outerColor: brandGrey3,
      innerColor: yellowColor,
    })
  },
  removePhoto () {
    this.setData({
      uploadImg: '',
    })
  },
  selectImg () {
    wx.chooseMedia({
      count: 1,
      mediaType: ['image'],
      sizeType: ['original', 'compressed'],
      sourceType: ['album', 'camera'],
      success: res => {
        const { tempFiles } = res
        this.setData({
          uploadImg: tempFiles[0].tempFilePath,
        })
      },
    })
  },
  async uploadHandler () {
    try {
      await checkDistance.call(this, {
        hasGPS: this.data.detail.hasGPS,
        gpsRadius: this.data.otherConfig.gpsRadius,
      })
    } catch (e) {
      console.log(e)
      return
    }
    const { uploadImg } = this.data
    if (!uploadImg) {
      common.showToast('请选择图片')
      return
    }
    this.setData({
      uploading: true,
    }, () => {
      this.showSuccessPopup()
    })
    this.data.uploadTask = new UploadTask(uploadImg)
    this.data.uploadTask?.promise?.then(res => {
      this.setData({
        uploadImgFullPath: res.fullPath,
        uploadImgFilePath: `sp_mall/${res.filePath}`,
        uploadImg: '',
      })
      this.completeTask({
        imgUrl: `sp_mall/${res.filePath}`,
      })
    })?.catch((res) => {
      setTimeout(() => {
        this.setData({
          errorMsg: res.errorMsg || res.msg || res.e || '网络错误，请重试',
          uploading: false,
        })
      }, 1000)
    })
    this.data.uploadTask.task?.onProgressUpdate(res => {
      this.renderProcess.call(this, res.progress / 100)
    })
  },
  closeSuccessPopup () {
    this.setData({ successPopup: false })
    this.data.uploadTask = null
  },
  clickPointHandler (options) { 
    const { cid, sid } = options
    const currentPoint = this.data.detail.checkInPointList?.find(n => n.pointId === cid)

    if (!cid || !sid || !currentPoint) {
      this.setData({
        successPopup: true,
        errorTips: '该打卡点无效',          
      })
      return
    }
    this.setData({
      currentPoint,
    })

    this.completeTask({
      pointId: cid,
      timeStamp: sid,
    })
  },
  async scanHandler () {
    try{
      await checkDistance.call(this, {
        hasGPS: this.data.detail.hasGPS,
        gpsRadius: this.data.otherConfig.gpsRadius,
      })
    }catch(e) {
      console.log(e)
      return
    }
    common.scanQRCode((res) => {
      if (res.errMsg !== 'scanCode:ok') {
        return
      }
      const { result } = res
      const query = common.queryStringToObj(result.split('?')[1]) || {}
      this.clickPointHandler(query)
    })
  },
  changeCategory ({ detail }) {
    this.setData({
      currentPageCategory: detail,
    })
    this.getTaskAssociationList()
  },
  async getWeRunData () {
    try {
      await checkDistance.call(this, {
        hasGPS: this.data.detail.hasGPS,
        gpsRadius: this.data.otherConfig.gpsRadius,
      })
      getWeRunData.call(this, true, {
        id: this.options.id,
      }).then((res) => {
        const { stepStatus, statusDes } = res
        wx.setStorageSync('greenEnergyWeRunData', {
          weRunData: this.data.weRunData,
          date: common.dateFormat(new Date(), 'yyyy-MM-dd'),
        })
        this.setData({
          stepStatus: stepStatus === 1105 || stepStatus === 1,
          statusDes,
        })
        
        common.showToast('已更新步数')
        // const { taskConditions } = this.data.detail
        // if (weRunData >= taskConditions) {
        //   this.completeTask({
        //     stepNumber: weRunData,
        //   })
        // }
      })
    } catch (e) {
      console.log(e)
    }
  },
  async completeTask (params) {
    try {
      await checkDistance.call(this, {
        hasGPS: this.data.detail.hasGPS,
        gpsRadius: this.data.otherConfig.gpsRadius,
      })
      completeTask({
        id: this.options.id,
        taskForm: this.data.detail.taskForm,
        shopId: this.data.shopId,
        ...params,
      }, {
        noShowError: this.data.detail.taskForm === 9,
      }).then(res => {
        if (res.bizCode !== 1) {
          return
        }
        this.setData({
          successPopup: true,
          uploading: false,
          errorTips: '',
        })
        this.getTaskDetail()
      }).catch((res) => {
        this.setData({
          successPopup: true,
          errorTips: res.msg,          
        })
      })
    } catch (e) {
      console.log(e)
    }


  },
  onShareAppMessage (e) {
    common.saAddEventArg({
      eventarg: e?.form === '1c55cc' ? '8baf81' : 'ae90f8',
    })
    const { shareImage, shareTitle } = this.data.detail
    console.log(shareImage, shareTitle)
    return getShareData({ shareTitle, shareImage })
  },

}))
