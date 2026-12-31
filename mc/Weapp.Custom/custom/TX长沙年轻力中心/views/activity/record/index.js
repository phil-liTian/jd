// views/activity/record/index.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

const app = getApp()

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    navList:[{
      name:'全部',
      type: 0,
    },{
      name:'待支付',
      type: 4,
    },{
      name:'已报名',
      type: 2,
    },{
      name:'已取消',
      type: 3,
    },{
      name:'待审核',
      type: 1,
    }],
    currentTab:'0',
    searchType: 0,//类型
    pageIndex: 1,//页数
    pageSize: 10,//数量
    over: false,//是否结束加载数据（正常）
    loading: false,//加载状态
    list: [],
    hasLoadingText: false,
    hasNoDataText: false,
    loadText: '',
    currentTime: '',
    setTimeInterval:'',
    timer: 0,
    timeDiff: 0,
    isSupportBilling: false,
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({ jifen: getApp().globalData.jifen })
    this.getSignList()
    this.read()
  },

  read () {
    common.invokeAPI(`${api.ApiRootUrl_Hui_Activity}Read`, { MallID: getApp().globalData.mallId }, {})
  },

  getSignList: function (){
    let over = this.data.over
    let loadText = this.data.loadText
    let hasLoadingText = this.data.hasLoadingText
    let hasNoDataText = this.data.hasNoDataText
    let pageIndex = this.data.pageIndex
    let currentTime = this.data.currentTime
    let timer = this.data.timer
    let timeDiff = this.data.timeDiff
    let list = this.data.list
    let that = this
    if (over) { return }
    this.setData({
      loading: true,
      loadText: '正在加载中..',
      hasLoadingText: true,
    })
    wx.showLoading({
      mask: true,
      title: '加载中...',
    })
    var postData = {
      MallID: getApp().globalData.mallId,
      SearchType: this.data.searchType,
      PageIndex: pageIndex,
      PageSize: this.data.pageSize,
      Version: 1,
    }
    common.invokeAPI(`${api.ApiRootUrl_Hui_Activity}GetSignListV2`, postData, {
      successCallback: async function (res) {
        if (res != null) {
          var result = res.d.SignList
          if (result.length < that.data.pageSize) {
            over = true
            loadText = '以上为全部'
            hasLoadingText = true
            that.setData({
              over: over,
              loadText: loadText,
              hasLoadingText: hasLoadingText,
              hasNoDataText: false,
            })
            if (result.length == 0) {
              if (pageIndex == 1) {
                hasLoadingText = false
                hasNoDataText = true
                that.setData({
                  hasNoDataText: hasNoDataText,
                  hasLoadingText: hasLoadingText,
                })
              }
              wx.hideLoading()
              return
            }
          }
          pageIndex += 1
          
          if (result.length > 0) {
            clearInterval(that.data.setTimeInterval)
            timer = 0
            that.setData({
              timer: timer,
            })
            for (var i = 0; i < result.length; i++) {
              if (i == 0) {
                currentTime = result[i].CurrentTime
                let now = Date.now()
                timeDiff = now - (+new Date(currentTime))                     
              }

              result[i].Photo = common.formatImgUrl(result[i].Photo, 750, 1234, 0, 80, '_raw')

              // const url = await that.cropImageFromUrl(result[i].Photo, {
              //   x: 0,
              //   y: 0,
              //   width: 750,
              //   height: 1234,
              // })
              // result[i].Photo = url

              // result[i].Photo = common.formatImgUrl(result[i].Photo, 180, 360, 1, 80, 'jpg')
              result[i].OperationTime = common.dateFormat(result[i].OperationTime, 'yyyy-MM-dd HH:mm:ss')
              let href = ''
              if (result[i].Version == 2){
                href = `${that.domain}a/hui/${getApp().globalData.mallId}/activity/SignUpDetail?id=${result[i].PromotionID}&oid=${result[i].OrderID}&sessionid=${result[i].SessionID}`
              }else{
                href = `${that.domain}a/hui/${getApp().globalData.mallId}/activity/Detail?id=${result[i].PromotionID}`
              }
              result[i].href = href
              list.push(result[i])
            }  
            that.timeInterval()
          }
          console.log('*****')
          that.setData({
            list: list,
            pageIndex: pageIndex,
            currentTime: currentTime,
            timeDiff: timeDiff,
            loading: false,
            isSupportBilling: res.d.IsSupportBilling,
          })
        }
        wx.hideLoading()
      }, errorCallback: function (res) {
        wx.hideLoading()
        wx.showToast({ icon: 'none', duration: 2000, title: res.e ? res.e : res.errMsg })
        wx.hideLoading()
      },
    })
  },

  cropImageFromUrl (imageUrl, cropBox) {
    return new Promise((resolve, reject) => {
      wx.nextTick(() => {
        const query = wx.createSelectorQuery().in(this)
        query
          .select('#cropCanvas')
          .fields({ node: true, size: true })
          .exec((res) => {
            if (!res || !res[0] || !res[0].node) {
              return reject(new Error('未找到 Canvas 元素'))
            }
            const canvas = res[0].node
            const ctx = canvas.getContext('2d')

            const dpr = wx.getSystemInfoSync().pixelRatio || 1

            // 对坐标和尺寸取整，避免小数像素产生缝隙
            const sx = Math.max(0, Math.round(cropBox.x))
            const sy = Math.max(0, Math.round(cropBox.y))
            const sWidth = Math.max(1, Math.round(cropBox.width))
            const sHeight = Math.max(1, Math.round(cropBox.height))

            // 将画布放大到物理像素尺寸，并在 context 上缩放回逻辑像素
            canvas.width = sWidth * dpr
            canvas.height = sHeight * dpr
            ctx.scale(dpr, dpr)

            // 可根据需要调整抗锯齿
            // if (typeof ctx.imageSmoothingEnabled !== 'undefined') {
            //   ctx.imageSmoothingEnabled = true
            // }

            const img = canvas.createImage()
            img.onload = () => {
              // 确保裁剪区域在源图内
              const srcW = Math.min(sWidth, img.width - sx)
              const srcH = Math.min(sHeight, img.height - sy)

              ctx.clearRect(0, 0, sWidth, sHeight)
              ctx.drawImage(img, sx, sy, srcW, srcH, 0, 0, sWidth, sHeight)

              // 导出时用物理像素尺寸，避免缩放引入缝隙
              wx.canvasToTempFilePath({
                canvas,
                destWidth: canvas.width,
                destHeight: canvas.height,
                success: (canvasRes) => {
                  resolve(canvasRes.tempFilePath)
                },
                fail: (err) => {
                  reject(err)
                },
              }, this)
            }
            img.onerror = () => {
              reject(new Error('图片加载失败'))
            }
            img.src = imageUrl
          })
      })
    })
  },

  timeInterval: function () {
    var self = this
    var setTimeInterval = setInterval(function () {
      self.countDown()
    }, 1000)
    self.setData({
      setTimeInterval: setTimeInterval,
    })
  },

  countDown: function () {
    let list = this.data.list
    if(list.length == 0){return}
    let timer = this.data.timer
    let currentTime = this.data.currentTime
    for(var i in list){
      let expire = list[i].ExpireTime
      if (!common.isNullOrEmpty(expire)){
        let operation = list[i].OperationTime
        let nowTimw = new Date(currentTime)//当前时间
        let expireTime = new Date(expire)//过期时间
        let timeDifference = expireTime.getTime() - nowTimw.getTime() - timer  //时间差的毫秒数
        let leave1 = timeDifference % (24 * 3600 * 1000)
        //计算相差分钟数          
        let leave2 = leave1 % (3600 * 1000)        //计算小时数后剩余的毫秒数
        let minutes = Math.floor(leave2 / (60 * 1000))
        //计算相差秒数
        let leave3 = leave2 % (60 * 1000)      //计算分钟数后剩余的毫秒数
        let seconds = Math.round(leave3 / 1000)
        if (minutes <= 0) {
          minutes = 0
        }
        if (seconds == 60) {
          minutes += 1
          seconds = 0
        }
        if (minutes == 0 && seconds <= 0) {
          seconds = 0
        }
        list[i].times = `${minutes}分${seconds}秒`
        if (minutes == 0 && seconds == 0){
          list[i].OrderStatus = 6
        }
      }
    }
    timer += 1000
    this.setData({
      list: list,
      timer: timer,
    })
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {
  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
    if (this.data.list != null && this.data.list.length > 0) {
      let timeDiff = this.data.timeDiff
      let dateNow = Date.now() - timeDiff
      let currentTime = `${new Date(dateNow).toLocaleDateString()} ${new Date(dateNow).getHours()}:${new Date(dateNow).getMinutes()}:${new Date(dateNow).getSeconds()}`
      this.setData({
        currentTime: currentTime,
      })
      this.timeInterval()
    }
  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () {
    this.setData({
      timer: 0,
    })
    clearInterval(this.data.setTimeInterval)
  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () {
    this.setData({
      timer: 0,
    })
    clearInterval(this.data.setTimeInterval)
  },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function () {
    wx.stopPullDownRefresh()
    if (this.data.loading){ return }
    this.setData({
      pageIndex: 1,
      over: false,
      list: [],
      hasLoadingText: false,
      hasNoDataText: false,
    })
    this.getSignList()
  },
  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () {
    if (this.data.loading){ return }
    this.getSignList()
  },

  //tab切换
  checkednav:function (e){
    let index = e.currentTarget.dataset.index
    if (this.data.currentTab != index) {
      let searchType = this.data.navList[index].type
      this.setData({
        currentTab: index,
        searchType: searchType,
        pageIndex: 1,
        over: false,
        list: [],
        hasLoadingText: false,
        hasNoDataText: false,
      })
      this.getSignList(true)
    }
  },
  invoice: function () {
    let myActivity = `${this.domain}a/hui/${getApp().globalData.mallId}/activity/invoice`
    common.goRoutePage(myActivity)
  },
  invoiceRecord: function () {
    let myActivity = `${this.domain}a/invoicecenter/${getApp().globalData.mallId}/invoice/list/index`
    common.goRoutePage(myActivity)
  },
}))