const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    canUserCamera: true,
    applyRecordUrl: `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/ApplyRecord`,  // 拍照申请记录
    tempFilePaths: [],
    originalpics:[],
    ticketPics:[],// 小票图片
    voucherPics:[],// 凭证图片
    chosedata: [{
      index: 0,
      name: '选择小票',
      isshowphoto: false,
      choseUrl: '',
    },
    {
      index: 1,
      name: '支付凭证',
      isshowphoto: false,
      choseUrl: '',
    }],   // 选择块数据
    isdisabled: true,
    pageDes:'',
    alertDes:'',
    isshowrule:false, // 规则
  },
  // 实时计算上传图片个数
  countlgh: function () {
    var arr = []
    this.data.chosedata.forEach((i) => {
      if (i.choseUrl) {
        arr.push(i.choseUrl)
      }
      return arr
    })

    if (arr.length == 2) {
      this.data.isdisabled = false
    } else {
      this.data.isdisabled = true
    }
    this.setData({
      isdisabled: this.data.isdisabled,
    })
  },
  // 确认跳转拍照记录页
  gotorecordUrl: function () {
    if (!this.data.isdisabled) {
      // 如果返回值为就跳去拍照记录页
      let self = this
      var photoPics = self.data.ticketPics.concat(self.data.voucherPics)
      debugger
      common.invokeAPI(`${api.ApiRootUrl_User}user/RegisterPosTicket`, {
        MallID: getApp().globalData.mallId,
        PosTicketPhotoList: photoPics,// self.data.originalpics,
      }, {
        successCallback: function (res) {
          wx.hideLoading()
          if (res.m == 1) {
            var url =self.data.applyRecordUrl
            common.goRoutePage(url, 'reLaunch')
          }
        },
        errorCallback: function (res) {
          wx.hideLoading()
          // 如果没有会员卡的话，就跳转到开卡页面
          if (res.m == 403) {
            let localurl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/selfintegral`
            var url = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/obc?redirectUrl=${encodeURIComponent(localurl)}`
            common.goRoutePage(url, 'reLaunch')
          } else {
            common.showToast(common.errMsg(res.e))
          }
        },
      })
    }
  },
  // 删除
  deleteImg: function (e) {
    var idx = e.currentTarget.dataset.index
    debugger
    this.data.chosedata[idx].isshowphoto = false
    this.data.chosedata[idx].choseUrl = ''
    if(idx == 0){
      this.setData({
        chosedata: this.data.chosedata,
        ticketPics:[],
      })
    }else{
      this.setData({
        chosedata: this.data.chosedata,
        voucherPics:[],
      })
    }
    // this.data.originalpics.splice(idx,1);
    // this.setData({
    //   chosedata: this.data.chosedata,
    //   // originalpics:this.data.originalpics
    // })
    this.countlgh()
  },
  showRulePopup ({currentTarget: {dataset: {index}}}) {
    this.setData({
      currentIndex: index,
      isShowSelectedPopup: true,
    })
  },
  closeExplainImage () {
    this.setData({
      isShowExplainImage: false,
    })
  },
  showExplainImage () {
    this.setData({
      isShowExplainImage: true,
    })
  },
  closeRulePopup (){
    this.setData({
      isShowExplainImage: false,
      isShowSelectedPopup: false,
    })
  },
  // 上传图片
  selectImage ({currentTarget: {dataset: {source}}}) {
    this.uploadImg({
      currentTarget: {
        dataset: {
          index: this.data.currentIndex,
        },
      },
    }, [source])
  },
  takePhoto () {
    const ctx = wx.createCameraContext()
    ctx.takePhoto({
      quality: 'high',
      success: (res) => {
        const idx = this.data.currentIndex
        if(idx === 1){
          this.data.voucherPics = []
        }else {
          this.data.ticketPics = []
        }
        const {tempImagePath} = res
        wx.showLoading({
          title: '上传中',
          mask: true,
        })
        try {

          this.uploadHandler(tempImagePath, idx, 0, 1)
        }catch (e) {
          console.error(e)
          common.showToast('上传失败，请稍后重试')
        }
        wx.hideLoading()

        this.setData({
          isShowSelectedPopup: false,
        })
      },
    })
  },
  uploadImg (e, sourceType) {
    var idx = e.currentTarget.dataset.index
    var photoCount = 1
    if(idx === 1){
      photoCount = 3
      this.data.voucherPics = []
    }else {
      this.data.ticketPics = []
    }
    wx.chooseImage({
      count: photoCount,
      sizeType: ['original', 'compressed'],
      sourceType: sourceType || ['album', 'camera'],
      success:  async (res) =>  {
        wx.showLoading({
          title: '上传中',
          mask: true,
        })
        try {
          await Promise.all(res.tempFilePaths.map((item, index) => this.uploadHandler(item, idx,index, res.tempFilePaths.length)))
          this.setData({
            isShowSelectedPopup: false,
          })
        }catch (e){
          wx.hideLoading()

        }
      },
    })
  },
  uploadHandler (tempFilePath,idx,index) {
    return new Promise((resolve) => {
      let base64 = [`data:image/jpg;base64,${wx.getFileSystemManager().readFileSync(tempFilePath, 'base64')}`]
      common.uploadBase64('1.jpg', common.img_folder, base64, {
        successCallback:  (res1) => {
          if(idx === 0){
            this.data.ticketPics.push(res1.filePath)
            let picurl = common.formatImgUrl(`sp_mall/${res1.filePath}`, 256, 356, 3, 100)
            this.data.chosedata[idx].choseUrl = picurl
            this.data.chosedata[idx].isshowphoto = true
            this.setData({
              chosedata: this.data.chosedata,
              ticketPics:this.data.ticketPics,
            })
            this.countlgh()
          }else{
            if(index === 0){
              this.data.voucherPics.push(res1.filePath)
              let picurl = common.formatImgUrl(`sp_mall/${res1.filePath}`, 256, 356, 3, 100)
              this.data.chosedata[idx].choseUrl = picurl
              this.data.chosedata[idx].isshowphoto = true
              this.setData({
                chosedata: this.data.chosedata,
                voucherPics: this.data.voucherPics,
              })
              this.countlgh()
            }else{
              this.data.voucherPics.push(res1.filePath)
              this.setData({
                voucherPics: this.data.voucherPics,
              })
            }
          }
          resolve()
        },
      })
    })
  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      jifen: getApp().globalData.jifen,
    })
    this.GetMallExtentionConfig()
  },

  // 获取配置
  GetMallExtentionConfig: function () {
    var that = this
    let postData = {
      MallID: getApp().globalData.mallId,
      ConfigKey: 'THGC_SelfPoint_Description',
    }
    common.invokeAPI(`${getApp().globalData.domain}api/custom/MallExtentionConfig/GetMallExtentionConfig`, postData, {
      successCallback (res) {
        if (res.d) {
          var ConfigValue = res.d.ConfigValue
          if (ConfigValue != null) {
            var config = JSON.parse(ConfigValue)
            if(config.PageDesID && config.PageDesID > 0){
                that.GetPageDes(config.PageDesID, 1)
            }
            if(config.AlertDesID && config.AlertDesID > 0){
              that.GetPageDes(config.AlertDesID, 2)
            }
          }
        }
      },
      errorCallback (err) { },
    })
  },

  GetPageDes:function (aid, type){
    var self = this
    var postData = {
      MallID: getApp().globalData.mallId,
      ID: aid,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/content/Article/GetDetail`, postData, {
      successCallback: function (res) {
        var article = res.d
        if(type == 1){
          self.setData({
            pageDes: article.c,
          })
        }else{
          self.setData({
            alertDes: article.c,
          })
        }
      },
      errorCallback: function (err) {
      },
    })
  },

  // 规则弹框
  showrule (){
    this.setData({
      isshowrule:true,
    })
  },
  hiderule (){
    this.setData({
      isshowrule:false,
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
  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () {

  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () {

  },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function () {

  },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () {

  },
  cameraRefuse () {
    this.setData({
      canUserCamera: false,
    })
  },
  cameraReady () {
    this.setData({
      isCameraReady: true,
    })
  },
  openSetting () {
    wx.openSetting({
      success: ()=> {
        wx.authorize({
          scope: 'scope.camera',
          success: ()=> {
            this.setData({
              canUserCamera: true,
            })
          },
        })
      },
    })
  },
}))
