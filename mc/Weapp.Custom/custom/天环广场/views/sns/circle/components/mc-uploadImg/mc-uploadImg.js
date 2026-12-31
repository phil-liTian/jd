// components/mc-uploadimg/mc-uploadimg.js
const common = require('../../../../../utils/common.js')

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    // 单次可选择图片数量
    imgCount: {
      type: [Number, String],
      value: 5,
    },
    /**
     * 选择图片之后是否立即上传
     * true，则每次上传完可通过uploadevent回调函数直接获取上传结果，无须最后一次调用getImgUrl
     * false, 则最后一次需要调用getImgUrl获取图片结果
     * */
    autoUpload: {
      type: Boolean,
      value: true,
    },
    // 是否需要校验图片
    needCheck: {
      type: Boolean,
      value: true,
    },
    // 短路劲前缀目录
    folder: {
      type: String,
      value: common.img_folder,
    },
    /**
     * 设置图片初始数据
     * [{
     *    path: '',         // 图片全地址
     *    filePath: '',     // 图片短地址
     * }]
     */
    initImgs: {
      type: Array,
      value: [],
      observer: function(val) {
        this.setData({
          pics: val,
        })
      },
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    popupShow: false,
    pics: [],
    regeneratorRuntime: require('../../../../../lib/runtime'),
  },

  /**
   * 组件的方法列表
   */
  methods: {
    closeHandler() {
      this.setData({ popupShow: false })
    },
    checkUser: function() {
      return new Promise((resolve, rejected) => {
        let postData = {
          Mallid: getApp().globalData.mallId,
        }
        common.invokeAPI(getApp().globalData.domain + 'api/custom/Community/CheckUser', postData, {
          successCallback: function(res) {
            if (res.d) {
              let IsUser = res.d.IsUser
              resolve({ IsUser })
            }
          },
          errorCallback: function(res) {
            wx.showToast({
              icon: 'none',
              duration: 2000,
              title: res.e ? res.e : res.errMsg,
            })
            rejected(res)
          },
        })
      })
    },
    startCamera(e) {
      const { type } = e.currentTarget.dataset
      const { pics } = this.data
      this.checkUser().then(
        res => {
          let isUser = res.IsUser
          if (!isUser) {
            this.setData({
              isShowNoUser: true,
            })
          } else {
            if (common.isLogin()) {
              const { imgCount, initImgs } = this.properties
              wx.chooseImage({
                sizeType: ['original', 'compressed'],
                count: imgCount - initImgs.length,
                sourceType: [type],
                success: res => {
                  this.setData({
                    pics: pics.concat(
                      res.tempFiles?.map(n => ({
                        ...n,
                        show: n.path,
                      })),
                    ),
                  })
                  this.handleChange(this.data.pics)
                  this.setData({
                    popupShow: false,
                  })
                },
              })
            } else {
              this.triggerEvent('gotoLogin')
            }
          }
        },
        err => {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: err.e ? err.e : err.errMsg,
          })
        },
      )
    },
    /**
     * 通过方法设置图片初始数据
     * @params pics
     * [{
     *    path: '',         // 图片全地址
     *    filePath: '',     // 图片短地址
     * }]
     */
    initImg(option) {
      const { pics } = option
      this.setImgData(pics, true)
    },
    handleChange(pics) {
      this.triggerEvent('uploadevent', { pics })
    },
    deleteImg(e) {
      const { index } = e.target.dataset
      let { pics } = this.data
      pics.splice(index, 1)
      this.setData({ pics })
      this.handleChange(pics)
    },
    selectImg() {
      let { imgCount, pics } = this.data
      let count = imgCount - pics.length
      if (count === 0) {
        return
      }
      this.setData({
        popupShow: true,
      })
    },
    imgPreview(e) {
      common.imgPreview(e)
    },
  },
})
