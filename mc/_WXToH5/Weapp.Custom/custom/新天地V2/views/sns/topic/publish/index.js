
const app = getApp()
const common = require('../../../../utils/common.js')
const master = require('../../../../utils/app/master.js')
let { appId, mallId, domain, homePageUrl } = app.globalData
import getMallInfo from '../../../../extra/extraUtils/getMallInfo'
Page(master.build({
  data: {
    backgroundValue: 'rgba(51,51,51,1)',
    statusBarHeight: 0,
    isPosterShow: false,
    isShowTextarea: false,
    isShowReleaseTip: false,// 发布没填写提示
    isShowReleaseSuccess: false,// 发布成功
    isShowSavePosterSuccess: false,// 保存明星片成功
    shoppingText: '选择',
    isHideTopic: true,
    topiclist: [],
    shopId: '',
    shopName: '选择你的打卡门店',
    isShowJoinCircleConfirm: false,
    circleId: '',// 圈子id
    circleName: '选择圈子',
    isHideCircle: true,// 是否隐藏圈子列表
    circlelist: [],
    over: false,
    isNotJoin: true,
    PageIndex: 1,
    PageSize: 5,
    themeColor: '#fff',
    ahaImgUrl: '',
    isSubmiting: false,
    projectNameArr: {
      '10743': '虹桥天地',
      '10764': '上海新天地',
      '10775': '瑞虹天地',
      '10778': '岭南天地',
      '10780': '武汉天地',
      '10782': '重庆天地',
      '11176': 'INNO创智',
      '10776': '创智天地',
      '10015': '瑞安集团测试',
      '10763': '瑞安集团测试',
    },
    tipText: '填写正文才能发布哦~',
    isShowPlaceHolder: true,
    canvasImg: [{ name: 'ahaImg', url: '' }, { name: 'addImg', url: 'https://i1.mallcoo.cn/sp_mall/62m6e08b-47c1-4e9b-a62b-5ecb94b7c90c.png' }, { name: 'quImg', url: '' }],
    isShowNoUser: false,
  },
  onLoad: async function (options) {
    this.getAhaPrevData(options)
    this.getQrCode()
    this.setData({
      mallInfo: await getMallInfo(),
    })
  },
  onUnload: function () {
    this.setData({
      ahaImgUrl: '',
    })
  },
  onShow: function () {
    this.getShopName()
    this.getOverData()
  },
  onReady: function () {
    this.getStatusBarHeight()
    this.getCircleList()
  },
  checkUser: function () {
    return new Promise((resolve, rejected) => {
      let postData = {
        Mallid: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/Community/CheckUser`, postData, {
        successCallback: function (res) {
          if (res.d) {
            let IsUser = res.d.IsUser
            resolve({ IsUser })
          }
        },
        errorCallback: function (res) {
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
  cancelIsUser: function () {
    this.setData({
      isShowNoUser: false,
    })
  },
  gotoFeedback: function () {
    this.setData({
      isShowNoUser: false,
    })
    let mallid = getApp().globalData.mallId
    let url = `${getApp().globalData.domain}a/home/${mallid}/Feedback/List`
    common.goRoutePage(url)
  },
  // 获取二维码图片路径
  getQrCode: function () {
    this.setData({
      miniQrcode:
        `${domain 
        }a/liteapp/api/WxMiniAppCode/GetWxaCodeUnlimit2?appid=${ 
        appId 
        }&path=${ 
        encodeURIComponent(
          `/${ 
          getApp().globalData.mallId 
          }/circle/index`
        )}`,
    })
  },
  // 获取圈子列表
  getCircleList: function () {
    let { PageIndex, PageSize, circlelist, over, isNotJoin } = this.data
    if (over && isNotJoin) return
    let data = { MallID: getApp().globalData.mallId, UID: common.getUid(), PageSize, PageIndex }

    common.invokeAPI(`${domain}api/custom/Community/GetSelectCircleList`, data, {
      successCallback: (res) => {
        if (res && res.d) {
          let contentlist = res.d
          contentlist.forEach((item, index, arr) => {
            arr[index].BackGroundImage = common.formatImgUrl(item.BackGroundImage)
          })

          circlelist.push(...contentlist)
          PageIndex++
          this.setData({
            circlelist,
            PageIndex,
            over: contentlist.length < PageSize ? true : false,
          })
        }
      },
      errorCallback: function (res) {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg,
        })
      },
    })
  },
  // 获取商铺门店
  getShopName: function () {
    let { id: shopId, name: shopName } = common.getCookie('getShopName') ? JSON.parse(common.getCookie('getShopName')) : { id: '', name: '选择你的打卡门店' }
    this.setData({
      shopId,
      shopName,
    })
  },
  // 已填写的数据
  getOverData: function () {
    let releaseText = common.getCookie('textareaInput'),
      { circleId, circleName } = common.getCookie('selectCircleItem') ? JSON.parse(common.getCookie('selectCircleItem')) : { circleId: '', circleName: '选择圈子' },
      { CircleID, CircleName } = this.data// 其他页面传过来的圈子id和圈子名称
    let isShowPlaceHolder = true
    if (releaseText) {
      releaseText = common.getCookie('textareaInput')
      isShowPlaceHolder = false
    } else {
      releaseText = '',
        isShowPlaceHolder = true
    }
    if (!circleId && CircleID) {
      circleId = CircleID
      circleName = CircleName
    }

    this.setData({
      releaseText,
      isShowPlaceHolder,
      circleId,
      circleName,
    })
  },
  // 获取上一步选择的数据
  getAhaPrevData: function (options) {
    let { canvasSynImgSrc, canvasSynImgUrl, ahaSubmitSrc, img: ahaImgUrl, colorId, themeColor = this.data.themeColor, topicId = '', topicContext = '', CircleID, CircleName } = options
    ahaImgUrl = ahaImgUrl && decodeURIComponent(ahaImgUrl)
    ahaSubmitSrc = ahaSubmitSrc && decodeURIComponent(ahaSubmitSrc)
    canvasSynImgUrl = canvasSynImgUrl && decodeURIComponent(canvasSynImgUrl)
    canvasSynImgSrc = canvasSynImgSrc && decodeURIComponent(canvasSynImgSrc)
    let { canvasImg } = this.data
    canvasImg[0].url = canvasSynImgUrl
    this.setData({ canvasSynImgSrc, canvasSynImgUrl, ahaSubmitSrc, ahaImgUrl, canvasImg, colorId, themeColor, topicId, topicContext, CircleID, CircleName })
  },
  // 获取头部状态高度
  getStatusBarHeight: function () {
    let statusBarHeight = app.globalData.statusBarHeight
    this.setData({
      statusBarHeight,
    })
  },
  // 选择门店
  chooseShop: function () {
    let url = `${domain}a/home/${getApp().globalData.mallId}/shop/list?ahaRelease=true`
    common.goRoutePage(url, '', false, true)
  },
  // 显示圈子
  chooseCircle: function () {
    this.setData({
      isHideCircle: false,
    })
  },
  // 点击页面隐藏圈子
  pageTap: function () {
    this.setData({
      isHideCircle: true,
    })
  },
  // 选择圈子
  selectCircleItem: function (e) {
    let { isJoin, circleId, circleName } = e.currentTarget.dataset
    if (isJoin) {
      this.setData({
        circleId,
        circleName,
        isHideCircle: true,
      })
      common.setCookie('selectCircleItem', JSON.stringify({ circleId, circleName }))
    } else {
      this.setData({
        _circleId: circleId,
        _circleName: circleName,
        isShowJoinCircleConfirm: true,
      })
    }
  },
  // 取消加入圈子
  cancelJoinCircle: function () {
    this.setData({
      isShowJoinCircleConfirm: false,
    })
  },
  // 加入圈子
  joinCircle: function () {
    let { _circleId: circleId, _circleName: circleName } = this.data,
      data = { CircleID: circleId, MallID: getApp().globalData.mallId, UID: common.getUid() }

    common.invokeAPI(`${domain}api/custom/Community/JoinCircle`, data, {
      successCallback: (res) => {
        if (res && res.m == 1) {
          this.setData({
            circleId,
            circleName,
            isShowJoinCircleConfirm: false,
            isHideCircle: true,
            isNotJoin: false,// 说明有新加入圈子
            PageIndex: 1,
            circlelist: [],
          }, () => {
            this.releaseHandle()
          })
          common.setCookie('selectCircleItem', JSON.stringify({ circleId, circleName }))
          this.getCircleList()
        }
      },
      errorCallback: function (res) {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg,
        })
      },
    })

  },
  // 填写正文
  textareaInput: function (e) {
    let releaseText = e.detail.value
    this.setData({
      releaseText,
      isShowPlaceHolder: false,
    }, () => {
      let { releaseText } = this.data
      this.setData({
        isShowPlaceHolder: releaseText ? false : true,
      })

    })
    common.setCookie('textareaInput', releaseText)
  },
  // 生成海报
  createPoster: function (res) {
    let that = this
    wx.createSelectorQuery()
      .select('#myCanvas')
      .fields({ node: true, size: true },
        function (res) {
          const width = res.width || 332,
            height = res.height || 500,
            canvas = res.node,
            ctx = canvas.getContext('2d')
          const dpr = wx.getSystemInfoSync().pixelRatio
          canvas.width = width * dpr
          canvas.height = height * dpr
          ctx.scale(dpr, dpr)
          ctx.setTransform(dpr, 0, 0, dpr, 0, 0)
          let { canvasImg, miniQrcode, colorId } = that.data
          wx.downloadFile({
            url: miniQrcode,
            fail (res) {
              wx.showToast({
                icon: 'none',
                duration: 2000,
                title: '获取二维码图片失败',
              })
            },
            success (res) {
              let codeFilePath = res.tempFilePath
              if (codeFilePath) {
                canvasImg[2].url = codeFilePath

                canvasImg.splice(3)
                if (colorId == 1) {
                  canvasImg.push({ name: 'logoImg', url: 'https://i1.mallcoo.cn/sp_mall/6cmfsa47-7561-425b-a7a5-5b25e0e9ffe1.png' })
                } else if (colorId == 2) {
                  canvasImg.push({ name: 'logoImg', url: 'https://i1.mallcoo.cn/sp_mall/67mes013-c5dc-4ba9-bc33-67d8bb6c9a29.png' })
                }

                wx.showLoading({
                  title: '海报生成中',
                })
                that.drawCanvasImg(canvas, ctx, dpr)
              } else {
                wx.showToast({
                  icon: 'none',
                  duration: 2000,
                  title: '获取二维码图片失败',
                })
              }
            },
          })
        }
      )
      .exec()
  },
  closePoster: function () {
    this.setData({
      isPosterShow: false,
    })
  },
  openSetting: function (res) {
    console.log(res)
  },
  savePoster: function () {
    let that = this

    // 判断用户是否授权"保存到相册"
    wx.getSetting({
      success (res) {
        // 没有权限，发起授权
        if (!res.authSetting['scope.writePhotosAlbum']) {

          wx.authorize({
            scope: 'scope.writePhotosAlbum',
            success () {
              // 用户允许授权，保存图片到相册
              that.saveImage()
            },
            fail () {
              wx.showModal({
                title: '提示',
                content: '您未开启保存图片到相册的权限，请点击确定去开启权限.',
                success: (res) => {
                  res.confirm &&  // 用户点击拒绝授权，跳转到设置页，引导用户授权
                    wx.openSetting({
                      success () {
                        wx.authorize({
                          scope: 'scope.writePhotosAlbum',
                          success () {
                            that.saveImage()
                          },
                        })
                      },
                    })
                },
              })
            },
          })
        } else {
          // 用户已授权，保存到相册
          that.saveImage()
        }
      },
    })
  },
  // 保存图片
  saveImage: function () {
    let that = this

    wx.getImageInfo({
      src: that.data.posterImgUrl,
      fail (err) {
        console.log(err)
      },
      success (res) {
        wx.saveImageToPhotosAlbum({
          filePath: res.path,
          success: function (data) {
            that.setData({
              isPosterShow: false,
              isShowSavePosterSuccess: true,
            })
          },
          fail: function (res) {
            console.log(res, '保存失败')
          },
        })
      },
    })
  },
  // 画图
  drawCanvasImg: function (canvas, ctx, dpr) {
    let { themeColor, canvasImg, topicContext = '', shopId, shopName = '', projectNameArr } = this.data,
      that = this,
      width = canvas.width,
      height = canvas.height

    canvasImg.forEach((item) => {
      this.data[item.name] = new Promise((resolve, reject) => {
        let img = canvas.createImage()
        img.onload = () => {
          resolve(img)
        }
        img.onerror = (e) => {
          let src = e.path && e.path[0].src
          console.log(`${src}canvas图片加载失败`)
          reject({ 'e': '图片加载失败' })
        }
        img.src = item.url
      })
    })

    let { ahaImg, addImg, quImg, logoImg, colorId } = this.data,
      eventArr = [ahaImg, addImg, quImg]
    if (colorId == 1 || colorId == 2) {
      eventArr = [ahaImg, addImg, quImg, logoImg]
    }

    Promise.all(eventArr).then(function (res) {
      ctx.font = '24px sans-serif'
      let { firststr: topicContext1, secstr: topicContext2 } = that.handleStr(topicContext, ctx)
      ctx.font = '13px sans-serif'
      let projectName = projectNameArr[getApp().globalData.mallId] || '',
        realName = shopId ? shopName : projectName,
        shopNameWidth = 0,
        middleName = that.handleStr(realName, ctx, 140),
        { firststr, secstr } = middleName

      realName = secstr ? `${firststr} ...` : firststr
      shopNameWidth = ctx.measureText(realName).width

      ctx.fillStyle = '#fff'
      ctx.fillRect(0, 0, width, height)
      ctx.drawImage(res[0], 0, 0, 332, 361)// 大图
      res[3] && ctx.drawImage(res[3], 116, 26, 100, 32)// logo
      ctx.drawImage(res[2], 220, 385, 92, 92)// 二维码

      ctx.font = '15px sans-serif'
      ctx.fillStyle = themeColor
      ctx.textAlign = 'center'
      // themeColor && that.lettterSpacingText(canvas, ctx, 'XINTIANDI', width / (dpr * 2), 35, 3);
      // themeColor && that.lettterSpacingText(canvas, ctx, '新天地', width / (dpr * 2), 55, 3);

      ctx.font = '16px PingFangSC-Regular,sans-serif'
      ctx.fillStyle = '#96694C'
      that.lettterSpacingText(canvas, ctx, 'Welcome to XINTIANDI', 98, shopId || projectName ? 450 : 440, 1)

      ctx.font = '24px sans-serif'
      ctx.fillStyle = '#fff'
      topicContext1 && that.lettterSpacingText(canvas, ctx, `#${topicContext1}`, width / (dpr * 2), 180, 1)
      topicContext2 && that.lettterSpacingText(canvas, ctx, topicContext2, width / (dpr * 2), 212, 1)

      if (shopId || projectName) {
        ctx.save()
        ctx.strokeStyle = '#E3CFAD'
        ctx.fillStyle = '#ECDCB3'
        ctx.globalAlpha = 0.3
        ctx.setLineDash([1, 2])
        ctx.lineJoin = 'round'
        that.roundRectPath(ctx, 13, 402, shopNameWidth + 50, 21, 10)
        ctx.fill()
        ctx.stroke()
        ctx.restore()
      }

      // ctx.globalAlpha = 1;
      ctx.font = '13px sans-serif'
      ctx.textAlign = 'left'
      ctx.fillStyle = '#96694C'
      if (shopId || projectName) {
        that.lettterSpacingText(canvas, ctx, realName, 45, 417, 1)
      }

      if (shopId || projectName) {
        ctx.drawImage(res[1], 20, 403, 15, 17)
      }

      wx.canvasToTempFilePath({
        canvas,
        width: width,
        height: height,
        destWidth: width * dpr,
        fileType: 'jpg',
        destHeight: height * dpr,
        canvasId: 'myCanvas',
        quality: 0.9,
        success (res) {
          that.setData({
            posterImgUrl: res.tempFilePath,
            isPosterShow: true,

          })
        },
        complete (res) {
          wx.hideLoading()
        },
        fail (err) {
          console.log(err)
        },
      })
    }).catch((res) => {
      wx.hideLoading({
      })
      wx.showToast({
        icon: 'none',
        duration: 2000,
        title: res.e ? res.e : res.errMsg,
      })
    })

  },
  // 画圆角长方形
  roundRectPath: function (ctx, x, y, w, h, r) {
    ctx.beginPath()
    ctx.moveTo(x + r, y)
    ctx.arcTo(x + w, y, x + w, y + h, r)
    ctx.arcTo(x + w, y + h, x, y + h, r)
    ctx.arcTo(x, y + h, x, y, r)
    ctx.arcTo(x, y, x + w, y, r)
    ctx.closePath()
  },
  lettterSpacingText: function (canvas, ctx, text, x, y, letterSpacing) {
    if (letterSpacing != '' && canvas) {
      letterSpacing = 1
    }
    if (letterSpacing != '') {
      return ctx.fillText(text, x, y)
    }

    if (!text) {
      return
    }

    let arrText = text.split(''),
      align = ctx.textAlign || 'left',
      originWidth = ctx.measureText(text).width,
      actualWidth = originWidth + letterSpacing * (arrText.length - 1)
    // 根据水平对齐方式确定第一个字符的坐标
    if (align == 'center') {
      x = x - actualWidth / 2
    } else if (align == 'right') {
      x = x - actualWidth
    }

    // 临时修改为文本左对齐
    ctx.textAlign = 'left'
    // 开始逐字绘制
    arrText.forEach(function (letter) {
      let letterWidth = ctx.measureText(letter).width
      ctx.fillText(letter, x, y)
      // 确定下一个字符的横坐标
      x = x + letterWidth + letterSpacing
    })
    // 对齐方式还原
    ctx.textAlign = align
  },
  handleStr (str, ctx, limitwidth = 260) {
    if (!str) {
      return { firststr: '', secstr: '' }
    }
    let arr = str.split(''),
      secarr = [],
      firststr = '',
      secstr = ''

    for (let i = 0; i < arr.length; i++) {
      if (ctx.measureText(firststr).width < limitwidth) {
        firststr += arr[i]
      } else {
        secarr = arr.slice(i)
        break
      }
    }
    for (let i = 0; i < secarr.length; i++) {
      if (ctx.measureText(secstr).width < limitwidth) {
        secstr += secarr[i]
      } else {
        secstr += '...'
        break
      }
    }
    return {
      firststr,
      secstr,
    }
  },
  // 发布
  releaseHandle: function () {
    let _this = this
    this.checkUser().then((res) => {
      let isUser = res.IsUser
      if (!isUser) {
        _this.setData({
          isShowNoUser: true,
        })
      } else {
        let { releaseText, isSubmiting } = this.data
        if (!releaseText) {
          this.setData({
            tipText: '填写正文才能发布哦~',
            isShowReleaseTip: true,
          }, () => {
            setTimeout(() => {
              this.setData({
                isShowReleaseTip: false,
              })
            }, 1000)
          })
          return
        }
        if (releaseText.length < 10) {
          this.setData({
            tipText: '发布内容至少需要10个字符',
            isShowReleaseTip: true,
          }, () => {
            setTimeout(() => {
              this.setData({
                isShowReleaseTip: false,
              })
            }, 1000)
          })
          return
        }

        if (isSubmiting) {
          return
        }
        this.setData({
          isSubmiting: true,
        })

        let { colorId: logoColor, shopId: ShopID, circleId: CircleID, topicId: TopicID, ahaSubmitSrc, canvasSynImgSrc, releaseText: Content } = this.data,
          data = { MallID: getApp().globalData.mallId, ShopID, CircleID, TopicID, OriginalPhoto: ahaSubmitSrc, WatermarkPhoto: canvasSynImgSrc, Content, logoColor }

        common.invokeAPI(`${domain}api/custom/Community/PublishContent`, data, {
          successCallback: (res) => {
            if (res && res.m == 1) {
              this.setData({
                isShowReleaseSuccess: true,
                ContentID: res.d,
              })
              common.removeCookie('textareaInput')
              common.removeCookie('getShopName')
              common.removeCookie('selectTopicItem')
              common.removeCookie('selectCircleItem')
            }
          },
          errorCallback: (res) => {
            this.setData({
              isSubmiting: false,
            })
            wx.showToast({
              icon: 'none',
              duration: 2000,
              title: res.e ? res.e : res.errMsg,
            })
          },
        })
      }
    },
      (err) => {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: err.e ? err.e : err.errMsg,
        })
      }
    )

  },
  // 返回首页
  backHomeHandle: function () {
    common.goRoutePage(`${domain}a/custom/${getApp().globalData.mallId}/circle/index?from=1`, 'reLaunch')
  },
  // 查看发布
  viewReleaseHandle: function () {
    let { ContentID } = this.data
    common.goRoutePage(`${domain}a/custom/${getApp().globalData.mallId}/topic/aha?ID=${ContentID 
      }&fromRelease=true`, 'redirectTo')
  },
  // 去广场
  goSquareHandle: function () {
    this.setData({
      isShowSavePosterSuccess: false,
      isPosterShow: false,
    }, () => {
      this.releaseHandle()
    })
  },
  stopPageScroll () {
    return
  },
}))
