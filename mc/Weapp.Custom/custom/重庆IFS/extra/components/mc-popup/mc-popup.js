const common = require('../../../utils/common.js')
const app = getApp()
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    isShow: {
      type: Boolean,
      value: false,
      observer: function (newVal, oldVal) {
        if (newVal) {
          this._showDialog()
        } else {
          this._hideDialog()
        }
      },
    },
    showShare:{
      type:Boolean,
    },
    allGotMedals:{
      type:Array,
      value:[],
    },

    Avatar:{
      type:String,
    },
    NickName:{
      type:String,
    },
    CardTitle:{
      type:String,
    },
    medalInfo:{
      type:Object,
      value:{},
    },
    btnDescs:{
      type:Array,
      value:[],
    },
    btnDontasks:{
      type:Array,
      value:[],
    },
    beforeMedals:{
      type:Array,
      value:[],
    },
    btnAfterMedals:{
      type:Array,
      value:[],
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    _isShow: false,
    showCustMask:true,
    beginShare:false,
    showModalCustom:true,
    showShareModal:false,
    isQrShow:false,
    imgUrl:'',
    qrImg:'',
    medalImage:'',
    logoImg:'',
    current:0,
    shareMedalInfo:{},
  },
  lifetimes: {
    attached: function () {
      // 在组件实例进入页面节点树时执行
    },
    detached: function () {
      // 在组件实例被从页面节点树移除时执行
    },
    ready:function () {
      this.setData({
        shareMedalInfo:this.data.allGotMedals[0],
      })
    },
  },
  /**
   * 组件的方法列表
   */
  methods: {
    sharePoster () {
      this.setData({
        beginShare: false,
      })
      this.createBill()
    },
    closeQrSharePop () {
      this.setData({
        isQrShow: false,
      })
      this.triggerEvent('closeModal')
    },
    swipChange (e) {
      console.log(e)
      const index = e.detail.current
      const allGotMedals = this.data.allGotMedals
      this.setData({
        current:index,
        shareMedalInfo:allGotMedals[index],
      })
      // this.triggerEvent('shareMedal',allGotMedals[index].id)
    },
    _sharePage () {
      this.setData({
        showShareModal:false,
        beginShare:true,
      })
      const current = this.data.current
      const id = this.data.allGotMedals[current].id
      var postData = {
        MallId: getApp().globalData.mallId,
        Value:id,
      }
      const api = `${getApp().globalData.domain}api/customv2/IFS/ShareRewards`
      common.invokeAPI(api,postData,{
        successCallback:(res) => {
         
        },
      })
      // this.triggerEvent('shareMedal',this.data.allGotMedals[current].id)

    },
    hideShare () {
      this.setData({
        showModalCustom: false,
        showShareModal:false,
      })
      this.triggerEvent('closeModal')
    },

    createBill () {
      if (this.data.imgUrl) {
        this.setData({
          isQrShow: true,
        })
        return
      }
      var that = this
      wx.showLoading({
        title: '海报生成中',
      })
      that.getCanvasImg(function (){
        wx.canvasToTempFilePath({
          x: 0,
          y: 0,
          width: 750,
          height: 1204,
          destWidth: 1125,
          fileType: 'jpg',
          destHeight: 1806,
          canvasId: 'myCanvas',
          success (res) {
            console.log('res = ', res.tempFilePath)
            that.setData({
              imgUrl: res.tempFilePath,
              isQrShow: true,
            })
          },
          complete (res) {
            console.log('comp')
            wx.hideLoading()
          },
          fail (err) {
            console.log('err',err)
          },
        },that)
      })

    },
    getCanvasImg:function (successCallback) {
      var that = this
      // 二维码
      let qr = new Promise(function (resolve, reject) {
        wx.downloadFile({
          url: 'https://i1.mallcoo.cn/sp_mall/63x3cfd6-f7e1-426d-b429-0e9bc138f782.png',
          success (res) {
            that.setData({
              qrImg: res.tempFilePath,
            })
            resolve()
          },
        })
      }).catch(err => {
        console.log(err)
      })

      // 勋章图片
      let img = new Promise(function (resolve, reject) {
        let url = that.data.shareMedalInfo.lightLogo
        wx.downloadFile({
          url: url,
          success (res) {
            that.setData({
              medalImage: res.tempFilePath,
            })
            resolve()
          },
        })
      }).catch(err => {
        console.log(err)
      })
      // 头像
      let logo = new Promise((resolve, reject) => {
        wx.downloadFile({
          url:common.formatImgUrl(that.data.Avatar, 80, 80),
          success (res) {
            that.setData({
              logoImg: res.tempFilePath,
            })
            resolve()
          },
          fail (error) {
            console.log('头像',error)
          },
        })
      }).catch(err => {
        console.log(err)
      })

      Promise.all([qr, img,logo]).then(function (res) {
        console.log('2222222')
        that.drawImg(function () {
          successCallback()
        })
      })
        .catch(function (e) {
          console.log('错误！')
        })

    },
    circleImg (ctx, img, x, y, r) {
      var d = 2 * r
      var cx = x + r
      var cy = y + r
      ctx.save()
      ctx.beginPath()
      ctx.arc(cx, cy, r, 0, 2 * Math.PI)
      ctx.clip()
      console.log(img)
      ctx.drawImage(img, x, y, d, d)
      ctx.restore()
    },
    drawImg (successCallback) {
      let that = this
      var ctx = wx.createCanvasContext('myCanvas',this)
      var bdColor = '#B59F88'
      var bdBackground = 'transparent'
      that.roundRect(ctx,0,0,750,1130,20,bdBackground)
      ctx.setFillStyle('#B59F88')
      ctx.fillRect(0, 0, 750, 1130)
   

      ctx.setFontSize(40)
      ctx.setFillStyle('#fff')
      ctx.fillText(that.data.NickName, 244,106) // 名字传入

      ctx.setFontSize(30)
      ctx.setFillStyle('#fff')
      ctx.fillText(that.data.CardTitle, 244,156) // 名字传入

      this.circleImg(ctx, that.data.logoImg, 48, 48, 76) // 画头像
      const medalImage_x = (750 - 180) / 2
      ctx.drawImage(that.data.medalImage, medalImage_x, 200, 200, 200) // 勋章图片
      ctx.setFontSize(40)
      ctx.setFillStyle('#fff')
      const name_w = ctx.measureText(that.data.shareMedalInfo.name).width
      const name_x = (750 - name_w) / 2
      ctx.fillText(that.data.shareMedalInfo.name, name_x,460) // 名字传入

     
      ctx.setFillStyle('#DCDBDD')
      ctx.setFontSize(30)
      const str = `${that.data.NickName} 已获得 ${that.data.shareMedalInfo.rewardDescribe}`
      const str_w =  ctx.measureText(str).width
      const str_x =  (750 - str_w) / 2
      ctx.fillText(str, str_x,540) 

      ctx.setFillStyle('#FFF')
      ctx.setFontSize(40)
      const str2 = '邀请你加入重庆IFS THE TOP VIP,'
      const str2_w =  ctx.measureText(str2).width
      const str2_x =  (750 - str2_w) / 2
      ctx.fillText(str2, str2_x,620)

      const str3 = '参与徽章奖赏，获取丰富优惠礼遇'
      const str3_w =  ctx.measureText(str3).width
      const str3_x =  (750 - str3_w) / 2

      ctx.fillText(str3, str3_x,680)


      const qr_x = (750 - 228) / 2
      ctx.drawImage(that.data.qrImg, qr_x, 760, 228, 228) // 二维码

      ctx.setFillStyle('#FFF')
      ctx.setFontSize(26)
      const str4 = '长按识别图中二维码'
      ctx.fillText(str4, qr_x-10,1030) 
   

      ctx.draw(true, function (e) {
        console.log('e = ', e)
        setTimeout(function () {
          console.log('图片画好了')
          successCallback()
        }, 500)
      })
    },

    /**
 *
 * @param {CanvasContext} ctx canvas上下文
 * @param {number} x 圆角矩形选区的左上角 x坐标
 * @param {number} y 圆角矩形选区的左上角 y坐标
 * @param {number} w 圆角矩形选区的宽度
 * @param {number} h 圆角矩形选区的高度
 * @param {number} r 圆角的半径
 */
    roundRect (ctx, x, y, w, h, r, fillColor, strokeColor) {
      // 画圆角 ctx、x起点、y起点、w宽度、y高度、r圆角半径、fillColor填充颜色、strokeColor边框颜色
      // 开始绘制
      ctx.beginPath()
   
      // 绘制左上角圆弧 Math.PI = 180度
      // 圆心x起点、圆心y起点、半径、以3点钟方向顺时针旋转后确认的起始弧度、以3点钟方向顺时针旋转后确认的终止弧度
      ctx.arc(x + r, y + r, r, Math.PI, Math.PI * 1.5)
   
      // 绘制border-top
      // 移动起点位置 x终点、y终点
      ctx.moveTo(x + r, y)
      // 画一条线 x终点、y终点
      ctx.lineTo(x + w - r, y)
      // ctx.lineTo(x + w, y + r)
   
      // 绘制右上角圆弧
      ctx.arc(x + w - r, y + r, r, Math.PI * 1.5, Math.PI * 2)
   
      // 绘制border-right
      ctx.lineTo(x + w, y + h - r)
      // ctx.lineTo(x + w - r, y + h)
   
      // 绘制右下角圆弧
      ctx.arc(x + w - r, y + h - r, r, 0, Math.PI * 0.5)
   
      // 绘制border-bottom
      ctx.lineTo(x + r, y + h)
      // ctx.lineTo(x, y + h - r)
   
      // 绘制左下角圆弧
      ctx.arc(x + r, y + h - r, r, Math.PI * 0.5, Math.PI)
   
      // 绘制border-left
      ctx.lineTo(x, y + r)
      // ctx.lineTo(x + r, y)
   
      if (fillColor) {
        // 因为边缘描边存在锯齿，最好指定使用 transparent 填充
        ctx.setFillStyle(fillColor)
        // 对绘画区域填充
        ctx.fill()
      }
   
      if (strokeColor) {
        // 因为边缘描边存在锯齿，最好指定使用 transparent 填充
        ctx.setStrokeStyle(strokeColor)
        // 画出当前路径的边框
        ctx.stroke()
      }
      // 关闭一个路径
      // ctx.closePath()
   
      // 剪切，剪切之后的绘画绘制剪切区域内进行，需要save与restore
      ctx.clip()
    },
    canvasT () {
      var that = this
      // 判断用户是否授权"保存到相册"
      wx.getSetting({
        success (res) {
          // 没有权限，发起授权
          if (!res.authSetting['scope.writePhotosAlbum']) {
            wx.authorize({
              scope: 'scope.writePhotosAlbum',
              success () {
                // 用户允许授权，保存图片到相册
                that.saveFile()
              },
              fail () {
                // 用户点击拒绝授权，跳转到设置页，引导用户授权
                common.showToast('图片保存失败，请开启图片保存权限')

                wx.openSetting({
                  success () {
                    wx.authorize({
                      scope: 'scope.writePhotosAlbum',
                      success () {
                        that.saveFile()
                      },
                    })
                  },
                })
              },
            })
          } else {
            // 用户已授权，保存到相册
            that.saveFile()
          }
        },
      })
      // that.saveFile()
    },
    saveFile () {
      var that = this
      // console.log(that.data.imgUrl);
      wx.getImageInfo({
        src: that.data.imgUrl,
        fail (err) {
          console.log(err)
        },
        success (res) {
          console.log(res)
          wx.saveImageToPhotosAlbum({
            filePath: res.path,
            success: function (data) {
              wx.showToast({
                title: '保存成功',
                icon: 'success',
                duration: 2000,
              })
            },
            fail: function (err) {
              console.log(err)
              if (err.errMsg === 'saveImageToPhotosAlbum:fail auth deny') {
                console.log('当初用户拒绝，再次发起授权')
                common.showToast('图片保存失败，请开启图片保存权限')

                wx.openSetting({
                  success (settingdata) {
                    console.log(settingdata)
                    if (settingdata.authSetting['scope.writePhotosAlbum']) {
                      console.log(
                        '获取权限成功，给出再次点击图片保存到相册的提示。'
                      )
                    } else {
                      console.log(
                        '获取权限失败，给出不给权限就无法正常使用的提示'
                      )
                    }
                  },
                })
              }
            },
            complete (res) {
              console.log(res)
            },
          })
        },
      })
    },
    preventTouchMove () {
      // 空函数，阻止页面滚动
    },
    bindTouch () {
      return
    },
    close () {
      this.setData({
        showModalCustom:false,
      })
      this.triggerEvent('closeModal')
    },
    goLink (e) {
      console.log(e)
      const url = e.currentTarget.dataset.url
      // common.goRoutePage(url,'navigateTo',true,false)
      common.goRoutePage(url)

    },
    _showDialog () {
      this.setData({
        _isShow: true,
      })
    },
    _hideDialog () {
      this.setData({
        _isShow: false,
        isShow:false,
      })
    },
    hideMask () {
      this.setData({
        showModalCustom:false,
        showShareModal:false,
      })
      this.triggerEvent('closeModal')
    },
    shareThis () {
      this.setData({
        showModalCustom: false,
        showShareModal:true,
      })
    },
   
    closepal () {
      this.setData({
        showCustMask:false,
        beginShare: false,
      })
      this.triggerEvent('closeModal')
    },

  },
})
