// components/mc-share/mc-share.js
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
const pageViewSA = require('../../../utils/statistics/pageViewSA.js')
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    shareData: {
      type: Object,
      value: {},
      observer: function(newVal, oldVal) {
        this.setData({
          viewData: newVal,
        })
      },
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    isOnlyGetImgURL: false, //只生成画好的图片地址
    //海报数据
    viewData: Object,

    //分享图片
    sharesImg: '',
  },

  /**
   * 组件的方法列表
   */
  methods: {
    //只返回分享图片
    getCanvasImgOnly(status) {
      let that = this
      that.setData({
        isOnlyGetImgURL: true,
      })
      wx.showLoading({
        title: '祝福生成中',
      })
      that.getCanvasImgOnlyC(function() {
        wx.canvasToTempFilePath(
          {
            x: 0,
            y: 0,
            width: 422,
            height: 337,
            destWidth: 844,
            fileType: 'jpg',
            destHeight: 674,
            canvasId: 'myCanvas',
            success(res) {
              that.setData({
                isOnlyGetImgURL: false,
              })
              that.triggerEvent('shareImgeSuccess', res.tempFilePath)
            },
            complete(res) {
              wx.hideLoading()
            },
            fail(err) {
              console.log(err)
            },
          },
          that,
        )
      })
    },

    getCanvasImgOnlyC: function(successCallback) {
      let that = this

      let funArray = []
      //分享图片
      let img = new Promise(function(resolve, reject) {
        wx.downloadFile({
          url: 'https://i1.mallcoo.cn/sp_mall/7db0ib9e-fb4c-46d9-b2fc-2f0b36ca312e.png',
          success(res) {
            console.log('分享图片', res)
            that.setData(
              {
                sharesImg: res.tempFilePath,
              },
              () => {
                resolve()
              },
            )
          },
          fail(res) {},
        })
      }).catch(err => {
        console.log('分享图片错误', res)
        console.log(err)
      })
      funArray = [img]
      Promise.all(funArray)
        .then(function(res) {
          that.drawImageOnly(function() {
            successCallback()
          })
        })
        .catch(function(e) {
          console.log('错误！', e)
        })
    },

    drawImageOnly(successCallback) {
      let that = this
      let ctx = wx.createCanvasContext('myCanvas', this)

      ctx.drawImage(that.data.sharesImg, 0, 0, 422, 337)

      ctx.setFontSize(28)
      ctx.setFillStyle('#FADFB3')
      let namewh = ctx.measureText(that.data.viewData.Name).width
      console.log('名称长度', namewh)
      if (namewh > 156) {
        //名字过长放2行
        ctx.fillText(that.data.viewData.Name, 422 - namewh - 25, 190)
        ctx.fillText('给您的', 312, 228)
      } else {
        //名字短放1行
        ctx.fillText(that.data.viewData.Name + ' 给您的', 422 - namewh - 116, 230)
      }

      ctx.fillText('真诚祝福', 285, 265)

      ctx.draw(false, function(e) {
        setTimeout(function() {
          console.log('分享图片画好了')
          successCallback()
        }, 500)
      })
    },
  },
})
