import common from '../../../utils/common.js';
let { domain, statusBarHeight } = getApp().globalData;
let link_w = 0;
let link_h = 0;

Component({
  data: {
    isHidden: true,
    FloatIcon: { QrCode: 'https://i1.mallcoo.cn/sp_mall/6fn4k507-e7e6-43b9-8c6a-2e48ff02450f_690x360_3_0_100.png' }
  },
  lifetimes: {
    attached() {
      this.getShops();
    }
  },
  methods: {
    getShops() {
      let data = { "Mallid": getApp().globalData.mallId };

      common.invokeAPI(domain + 'api/custom/XCWY/XCHomeConfig', data, {
        successCallback: (res) => {
          if (res && res.m == 1) {
            let { Banners, CircleIcons, FloatIcon, SquareIcons } = res.d;
            Banners.forEach((item) => {
              item.ImageUrl = common.formatImgUrl(item.ImageUrl, 690, 360, 3, 100, '_raw')
            })
            SquareIcons.forEach((item) => {
              item.ImageUrl = common.formatImgUrl(item.ImageUrl, 340, 0, 3, 100, '_raw')
            });

            FloatIcon.ImageUrl = common.formatImgUrl(FloatIcon.ImageUrl, 100, 0, 3, 100, '_raw');
            FloatIcon.QrCode = common.formatImgUrl(FloatIcon.QrCode, 320, 430, 3, 100, '_raw');


            CircleIcons.forEach((item) => {
              item.ImageUrl = common.formatImgUrl(item.ImageUrl, 160, 0, 3, 100, '_raw')
            });

            this.setData({
              Banners,
              CircleIcons,
              FloatIcon,
              SquareIcons
            })
          }
        },
        errorCallback(err) {
        },
      }
      )
    },
    floatNavHandle() {
      let { isHidden } = this.data;
      this.setData({
        isHidden: !isHidden
      })
    },
    saveImgHandle: function () {
      let that = this;

      //判断用户是否授权"保存到相册"
      wx.getSetting({
        success(res) {
          //没有权限，发起授权
          if (!res.authSetting['scope.writePhotosAlbum']) {
            wx.authorize({
              scope: 'scope.writePhotosAlbum',
              success() {
                //用户允许授权，保存图片到相册
                that.saveImage()
              },
              fail() {
                wx.showModal({
                  title: '提示',
                  content: '您未开启保存图片到相册的权限，请点击确定去开启权限.',
                  success: (res) => {
                    res.confirm &&  //用户点击拒绝授权，跳转到设置页，引导用户授权
                      wx.openSetting({
                        success() {
                          wx.authorize({
                            scope: 'scope.writePhotosAlbum',
                            success() {
                              that.saveImage()
                            }
                          })
                        }
                      })
                  }
                })
              }
            })
          } else {
            //用户已授权，保存到相册
            that.saveImage()
          }
        }
      })
    },
    //保存图片
    saveImage: function () {
      let that = this;

      wx.getImageInfo({
        src: that.data.FloatIcon.QrCode,
        fail(err) {
          console.log(err)
        },
        success(res) {
          wx.saveImageToPhotosAlbum({
            filePath: res.path,
            success: function (data) {
              that.setData({
                isHidden: true
              }, () => {
                wx.showToast({
                  icon: 'none',
                  duration: 2000,
                  title: "保存成功"
                });
              })
            }
          })
        },
      })
    },
    gotoWhere(e) {
      let { url } = e.currentTarget.dataset;
      common.saAddEventArg(e.currentTarget.dataset);
      common.goRoutePage(url, '', false, true);

    },
    _imgLoad(e) {
      link_w = e.detail.width;
      link_h = e.detail.height;
      wx.getSystemInfo({
        success: (res) => {
          this.setData({
            _imgStyle: `width:${link_w}px;height:${link_h}px;`
          })
        }
      })
    },
    //关闭
    _closetap(){
      this.setData({
        isHidden:true
      })
    }
  }
})