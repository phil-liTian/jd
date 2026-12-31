import { templateMaping, customHomeComponentTypes } from './template'

const common = require('../../utils/common.js')
const getData = require('./getData.js')
const api = require('../../utils/config/api.js')
import { getHomeConfig } from '../apis/home/index'
/* 获取首页组件接口获取首页组件接口 */
function getHomeConfigItem (type) {
  const getData = function (data, resolve) {
    getHomeConfig(data).then(res => {
      if (res.m && res.d) {
        resolve(res.d?.find(n => n.type === type))
      }
    })
  }
  return new Promise(
    function (resolve) {
      new Promise(
        function (res) {
          this.getHomeConfigItemPromisePush(res)
        }.bind(this)
      ).then(dataP => {
        getData(dataP, resolve)
      })
    }.bind(this)
  )
}
var that
function setPage (page) {
  that = page
  common.extend(page, ext)
}

var ext = {

  _click () {
    console.log('点击')
    that.setData({
      isShowPhone: true,
    })
  },
  closePhone () {
    that.setData({
      isShowPhone: false,
    })
  },
  // 播放视频
  showVideo: function (e) {
    that.data.pageJson.map((item, index) => {
      if (item && item.ID == e.currentTarget.dataset.id) {
        var obj = `pageJson[${index}].play`
        that.setData(
          {
            [obj]: true,
            obj,
          },
          function () {
            that.myVideo.play()
          }
        )
      }
    })
  },
  // 隐藏停止视频播放
  hideVideo: function (e) {
    that.data.pageJson.map((item, index) => {
      if (item && item.ID == e.currentTarget.dataset.id) {
        var obj = `pageJson[${index}].play`
        that.setData(
          {
            [obj]: false,
            obj,
          },
          function () {
            that.myVideo.pause()
          }
        )
      }
    })
  },
  // 播放结束
  endVideo () {
    that.setData({
      [that.data.obj]: false,
    })
  },
  directMallGet: function () {
    // directMallID
    let id = common.getCookie('directMallID')
    if (!common.isNullOrEmpty(id)) {
      that.selectMallId = id
      common.removeCookie('directMallID')
    }
  },
  closecallback () {
    that.setData({
      isAddminiShow: false,
    })
  },
  getLocation (res) {
    if (!res.arr) return
    var arr = res.arr
    if (!getApp().globalData.setMallStatus) {
      getApp().globalData.setMallStatus = 0
    }
    // 获取当前位置
    common.getLocation({
      type: 'wgs84',
      succFunc: function (res) {
        let { latitude, longitude } = res
        let minDistance = 0
        let nearBy = {}
        arr.map(item => {
          let distance = common.getDistance(latitude, longitude, item.Location.Latitude, item.Location.Longitude)
          if (minDistance == 0 || minDistance - distance > 0) {
            minDistance = distance
            nearBy = item
          }
        })
        if (getApp().globalData.mallId != nearBy.MallId && getApp().globalData.setMallStatus == 0) {
          let mallid = common.getCookie('selectMallId')
          if (!common.isNullOrEmpty(mallid) && !that.selectMallId) {
            // 不一致且非首次进入
            that.setData({
              isShowModal: true,
              nearby: {
                minDistance,
                nearbyLocation: nearBy,
              },
            })
          } else {
            // 不一致且首次进入
            if (nearBy.MallId && common.isNullOrEmpty(mallid)) {
              getApp().setMallId(nearBy.MallId)
              common.switchMall()
              common.setCookie('selectMallId', nearBy.MallId)
              that.onPullDownRefresh(true)
            }
          }
          getApp().globalData.setMallStatus = 1 // 弹窗的状态
        }
      },
      fail (err) {
        console.log(err)
      },
    })
  },

  addMini: function () {
    // 小程序收藏指引
    let scene = that.data.scene
    let nowTime = Date.now()
    if (scene != 1001 && scene != 1089 && scene != 1103 && scene != 1104) {
      let addMiniTime = common.getCookie('_addMiniTime')
      if (common.isNullOrEmpty(addMiniTime)) {
        that.setData({
          isAddminiShow: true,
        })
        common.setCookie('_addMiniTime', nowTime)
      } else {
        let timeDiff = (nowTime - addMiniTime) / 1000 / 3600 / 24
        console.log(`timeDiff = ${timeDiff}`)
        // 未收藏小程序7天提醒一次
        if (timeDiff > 7) {
          that.setData({
            isAddminiShow: true,
          })
          common.setCookie('_addMiniTime', nowTime)
        }
      }
    } else {
      common.setCookie('_addMiniTime', nowTime)
    }
  },
  // 重载页面的内容
  loadPageData: function (reloadCallback) {
    that.longImgStatus = false
    wx.showLoading({
      title: '内容加载',
    })
    // 创建video实例
    that.myVideo = wx.createVideoContext('myVideo')
    that.myVideo.stop()
    getData.getPageData(
      that,
      that.data.loadPageData,
      templateMaping(that, getApp()),
      function (res, d) {
        var globalSetting = d
        var mainStyle = `background-color: ${globalSetting.BgColor};min-height:100vh;`
        wx.setBackgroundColor({
          backgroundColorBottom: common.hexify(globalSetting.BgColor),
        })
        if (!common.isNullOrEmpty(globalSetting.BgPhoto)) {
          globalSetting.BgPhoto = common.formatImgUrl(globalSetting.BgPhoto)
          mainStyle += `background-image: url('${globalSetting.BgPhoto}');`
        }

        // 小程序收藏指引
        if (globalSetting.IsCollect) {
          that.addMini()
        }
        // 先初始化值再设置值
        that.setData({
          pageJson: [],
          mainStyle: '',
          mainClass: '',
          menuBottom: '',
          bottomMenuHeight: '',
          fAdBottom: '',
          isFirstIn: false,
        })
        // 加一些活动数据
        if (common.isLogin()) {
          that.getUserAndMallCard()
        }
        res.map((item, index) => {
          if (item) {
            item.playTime = 0
            if (item.PageAsse == 15) {
              // 活动
              that.getActivityList(item)
            } else if (item.PageAsse == 16) {
              // 优惠
              that.getPromotionList(item)
            } else if (item.PageAsse == 17) {
              // 积分
              that.getGiftInfo(item)
            } else if (item.PageAsse == 19) {
              // _that.getUserAndMallCard()
              if (common.isLogin()) {
                that.getMyCouponCount()
              }
            } else if (item.PageAsse == 20) {
              that.longImgData = item
              // 重置页面index
              that.data.longImgPageIndex = 1
              that.getLongImgData()
            } else if (item.PageAsse == 101) {
              if (common.isLogin()) {
                that.getNoticeFavoriteAndCheckinCount()
              }
            } else if (item.PageAsse == 102) {
              if (common.isLogin()) {
                that.getUserGiftPackage()
                that.getUserGiftPackageForMemerInfo()
              }
            } else if (item.PageAsse == 103) {
              if (common.isLogin()) {
                that.getMemberPlus()
              }
            } else if (item.PageAsse == 2) {
              if (common.isLogin()) {
                that.getMyCouponCount()
              }
            } else if (item.PageAsse == 108) {
              if (common.isLogin()) {
                that.getDistribtutionSummary()
              }
            }
            const i = customHomeComponentTypes.findIndex(n => n === item.Name || n.includes(item.Name))
            if (i !== -1) {
              getHomeConfigItem.call(that, i).then(res => {
                let customComponentData = {}
                if (i === 4) {
                  customComponentData.multiCardType = item.Name === '建邺吾悦-小程序-首页-1+2磁片组件' ? 3 : 4
                }
                that.setData({
                  [`pageJson[${index}].customComponentData`]: {
                    ...res,
                    ...customComponentData,
                  },
                })
              })
            }
          }
        })
        // 计算位置 统一加在changeMall.js中
        // if (res[0] && res[0].PageAsse == 5 && res[0].SideBar == 3) {
        //   //获取场景值
        //   that.getLocation(res[0])
        // }
        console.log('显示数据=======', res)
        // 更新数据
        that.setData({
          pageJson: res,
          mainStyle: mainStyle,
          mainClass: 'wrap wrap_v2',
        })

        that.setMenuBottom(globalSetting.BgColor)

        wx.hideLoading()
        reloadCallback && reloadCallback()
      },
      function () {
        // 如果电商首页未配置。跳转旧电商首页
        if (that.data.loadPageData.PageType === 5) {
          var url = `${getApp().globalData.domain}a/shopping/${getApp().globalData.mallId}/index`
          common.goRoutePage(url, 'redirectTo', false)
        } else {
          wx.hideLoading()
          wx.showToast({
            icon: 'none',
            image: 'https://i1.mallcoo.cn/sp_mall/6dgdyf6c-fc18-4ec2-a2af-4dfdfc463cac.png',
            title: '加载超时',
          })
        }
      }
    )
  },
  gotoLogin (e) {
    let url = that.pageUrl
    common.goAuthPage(url)
  },
  // 页面上拉触底
  reachBottom () {
    console.log('页面上拉触底')
    that.data.pageJson.map(res => {
      if (res && res.PageAsse == 20) {
        if (!that.longImgStatus) {
          that.data.longImgPageIndex++
          that.getLongImgData()
        }
      } else if (res && res.PageAsse == 21) {
        if (!that.selectComponent('#shop-wf')) return
        if (!that.selectComponent('#shop-wf').data.loading && res.ProductShowType !== 3) {
          that.selectComponent('#shop-wf').getList()
        }
      }
    })
  },
  gotoUserInfo: function () {
    if (common.isLogin()) {
      common.goRoutePage(`${that.data.urlJson.userinfoUrl}?redirectUrl=${encodeURIComponent(that.pageUrl)}`)
    } else {
      common.goAuthPage(that.pageUrl)
    }
  },
  // 关闭二维码，条形码
  codeClose: function () {
    let codeJson = that.data.codeJson
    codeJson.codeHide = true
    that.setData({
      codeJson: codeJson,
    })
    clearInterval(that.data.setListInterval)
  },
  // 获取图片的宽高
  imgLoad (e) {
    var allLoad = true
    that.data.pageJson.map(res => {
      if (res && res.PageAsse == 20) {
        res.imgArr[e.currentTarget.dataset.index].width = e.detail.width
        res.imgArr[e.currentTarget.dataset.index].height = e.detail.height
        // 判断是否全部加载完毕
        res.imgArr.map(item => {
          if (!item.height) {
            allLoad = false
          }
        })
      }
    })
    // 校验是否加载完毕
    if (allLoad) {
      that.setLongImgArr()
    }
  },
  // 设置数组的位置
  setLongImgArr () {
    var sourceArr = []
    var leftArr = []
    var rightArr = []
    that.data.pageJson.map(res => {
      if (res && res.PageAsse == 20) {
        sourceArr = res.imgArr
      }
    })
    // 处理数据
    sourceArr.map((item, index) => {
      var leftHeight = that.getHeight(leftArr) // 获取左边的高度
      var rightHeight = that.getHeight(rightArr) // 获取右边的高度
      if (leftHeight > rightHeight) {
        rightArr.push(item)
      } else {
        leftArr.push(item)
      }
    })
    var arr = that.data.pageJson.map(res => {
      if (res && res.PageAsse == 20) {
        res.leftArr = leftArr
        res.rightArr = rightArr
      }
      return res
    })
    that.setData({
      pageJson: arr,
    })
  },
  getHeight (arr) {
    if (arr.length == 0) return 0
    // 计算各个位置的高度
    var total = 0
    arr.map((item, index) => {
      var imgHeight = (item.height / item.width) * 331
      var titleHeight = item.t ? 28 + 12 : 0
      var subtitleHeight = item.s ? 24 + 16 : 0
      var authorHeight = item.a ? 67 : 0
      var zanHeight = (item.rc == 0 || item.lc == 0 || item.rc || item.lc) && !item.iol && !item.isndb ? 62 : 0
      // console.log(index, imgHeight, titleHeight, subtitleHeight, authorHeight, zanHeight)
      // var totalImg = imgHeight + titleHeight + subtitleHeight + authorHeight + zanHeight;
      total += imgHeight + titleHeight + subtitleHeight + authorHeight + zanHeight
    })
    return total
  },
  getLongImgData () {
    let postData = {
      mallid: getApp().globalData.mallId,
      pi: that.data.longImgPageIndex,
      ps: 10,
      cid: that.longImgData.CategoryID,
      scid: that.longImgData.SubCategoryID,
    }
    // var index = that.data.longImgPageIndex
    var arr = that.data.pageJson.map(res => {
      if (res && res.PageAsse == 20) {
        res.loading = true
      }
      return res
    })
    that.setData({
      pageJson: arr,
    })
    common.invokeAPI(`${getApp().globalData.domain}api/content/article/GetList?_type=3`, postData, {
      successCallback (res) {
        // that.data.longImgPageIndex = index
        if (res.d.l.length == 0 || res.d.l.length < 10) {
          // 没有数据了或者没有下一页了
          var arr2 = that.data.pageJson.map(res => {
            if (res && res.PageAsse == 20) {
              res.loading = false
            }
            return res
          })
          that.setData({
            pageJson: arr2,
          })
          if (res.d.l.length == 0) {
            that.longImgStatus = true // true代表已经不需要触底加载了
            return
          } else {
            that.longImgStatus = true // true代表已经不需要触底加载了
          }
        }
        var arr = res.d.l
        var pageJson = that.data.pageJson
        var tagTitle = res?.d?.c?.t
        arr.map(item => {
          item.p = `https://i1.mallcoo.cn/${item.p.replace(/\//g, '').replace(/sp_mall/g, 'sp_mall/')}`
          if (item.iol) {
            item.url = item.olu
          } else {
            item.url = `${getApp().globalData.domain}a/content/${getApp().globalData.mallId}/article/detail?id=${item.ID}&t=${item.t}`
          }
          item.tagTitle = tagTitle
        })
        pageJson = pageJson.map(res => {
          if (res && res.PageAsse == 20) {
            if (that.data.longImgPageIndex != 1) {
              res.imgArr = res.imgArr.concat(arr)
            } else {
              res.imgArr = arr
            }
            res.loading = false
          }
          return res
        })
        that.setData({
          pageJson: pageJson,
        })
      },
      errorCallback (res) {},
    })
  },
  // 关闭打开二维码弹窗
  changeCodeStatus (e) {
    var obj = {}
    that.data.pageJson.map((item, index) => {
      if (item && item.PageAsse == 19) {
        obj = `pageJson[${index}].userInfo.codeHide`
        if (that.data.pageJson[index].userInfo.codeHide) {
          clearInterval(that.data.setListInterval)
        } else {
          // 获取
          that.getMallCard(e)
        }
        that.setData({
          [obj]: !that.data.pageJson[index].userInfo.codeHide,
        })
      }
    })
  },
  // 获取未读消息数、关注品牌数、签到次数
  getNoticeFavoriteAndCheckinCount: function () {
    common.invokeAPI(
      `${getApp().globalData.domain}api/user/user/GetNoticeFavoriteAndCheckinCount`,
      {
        MallId: getApp().globalData.mallId,
      },
      {
        successCallback: function (res) {
          if (res.d != null) {
            let isOpenCheckIn = res.d.IsOpenCheckin
            that.setData({
              isOpenCheckIn: isOpenCheckIn,
            })
            let pageJson = that.data.pageJson
            if (pageJson != null) {
              for (var item in pageJson) {
                if (pageJson[item] && pageJson[item].PageAsse == 101) {
                  pageJson[item].NoticeInfo = res.d
                }
              }
              that.setData({
                pageJson: pageJson,
              })
            }
            console.log('pageJson === ', pageJson)
          }
        },
        errorCallback: function (res) {
          // that.showError(res);
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      }
    )
  },
  // 新人礼包
  getUserGiftPackage: function () {
    var postData = {
      MallId: getApp().globalData.mallId,
      GiftPackageType: 1,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/user/user/GetUserGiftPackage`, postData, {
      successCallback: function (res) {
        if (res.d != null) {
          let giftList = res.d
          for (var item in giftList) {
            if (!giftList[item].IsGet) {
              let url =
                `${getApp().globalData.domain 
                }a/hui/${ 
                getApp().globalData.mallId 
                }/promotion/detail?id=${ 
                giftList[item].GiftPackageRefID 
                }&giftPackageID=${ 
                giftList[item].GiftPackageID}`
              giftList[item].url = url
            }
          }
          let pageJson = that.data.pageJson
          if (pageJson != null) {
            for (var item in pageJson) {
              if (pageJson[item] && pageJson[item].PageAsse == 102) {
                pageJson[item].giftList = giftList
              }
            }
            that.setData({
              pageJson: pageJson,
            })
            // console.log(JSON.stringify(that.data.pageJson))
          }
        }
      },
      errorCallback: function (res) {
        // that.showError(res);
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg,
        })
      },
    })
  },

  // 完善个人资料 礼包
  getUserGiftPackageForMemerInfo: function () {
    var postData = {
      MallId: getApp().globalData.mallId,
      GiftPackageType: 2,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/user/user/GetUserGiftPackage`, postData, {
      successCallback: function (res) {
        if (res.d != null) {
          let giftMemerberList = res.d
          for (var item in giftMemerberList) {
            if (!giftMemerberList[item].IsGet) {
              let url =
                `${getApp().globalData.domain 
                }a/hui/${ 
                getApp().globalData.mallId 
                }/promotion/detail?id=${ 
                giftMemerberList[item].GiftPackageRefID 
                }&giftPackageID=${ 
                giftMemerberList[item].GiftPackageID}`
              giftMemerberList[item].url = url
            }
          }
          let pageJson = that.data.pageJson
          if (pageJson != null) {
            for (var item in pageJson) {
              if (pageJson[item] && pageJson[item].PageAsse == 102) {
                pageJson[item].giftMemerberList = giftMemerberList
              }
            }
            that.setData({
              pageJson: pageJson,
            })
          }
        }
      },
      errorCallback: function (res) {
        // that.showError(res);
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg,
        })
      },
    })
  },

  // 关闭礼包
  giftDel: function () {
    that.setData({
      giftHide: true,
    })
  },

  // 关闭完善个人资料礼包
  giftMemerberDel: function () {
    that.setData({
      giftMemerberHide: true,
    })
  },

  // 我的券包，展示可用券数
  getMyCouponCount: function () {
    var postData = {
      MallId: getApp().globalData.mallId,
      SearchType: 1,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/user/Coupon/GetMyCouponCount`, postData, {
      successCallback: function (res) {
        let pageJson = that.data.pageJson
        var quanNum = res.d
        var obj = {}
        var loginStatus = ''
        var couponCount = {}
        pageJson.map((item, index) => {
          if (item && item.PageAsse == 19) {
            obj = `pageJson[${index}].quanNum`
            loginStatus = `pageJson[${index}].isLogin`
            that.setData({
              [obj]: quanNum,
              [loginStatus]: true,
            })
          } else if (item && item.PageAsse == 2) {
            couponCount = `pageJson[${index}].CouponCount`
            that.setData({
              [couponCount]: quanNum,
            })
          }
        })
      },
      errorCallback: function (res) {
        // that.showError(res);
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg,
        })
      },
    })
  },
  // 电商用户分销
  getDistribtutionSummary () {
    var postData = {
      MallId: getApp().globalData.mallId,
    }
    common.invokeAPI(`${api.ApiRootUrl_Shopping}Distribution/Summary?_mid=${getApp().globalData.mallId}`, postData, {
      successCallback: function (res) {
        let data = res.d
        if (data != null) {
          let pageJson = that.data.pageJson
          if (pageJson != null) {
            data.withdrawURL = `${getApp().globalData.domain}a/withdraw/${getApp().globalData.mallId}/withdraw/index`
            data.disIncomeURL = `${getApp().globalData.domain}a/shopping/${getApp().globalData.mallId}/user/disIncome`
            data.ordersURL = `${getApp().globalData.domain}a/shopping/${getApp().globalData.mallId}/order/list`
            for (var item in pageJson) {
              if (pageJson[item] && pageJson[item].PageAsse == 108) {
                pageJson[item].distributionData = data
              }
            }
            that.setData({
              pageJson: pageJson,
            })
          }
        }
      },
      errorCallback (res) {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg,
        })
      },
    })
  },
  // 付费会员
  getMemberPlus: function (index) {
    var postData = {
      MallId: getApp().globalData.mallId,
    }
    common.invokeAPI(`${getApp().globalData.domain}a/vip/API/MemberPlus/Get`, postData, {
      successCallback: function (res) {
        let data = res.d
        if (data != null) {
          let currentDate = common.dateFormat(new Date(), 'yyyy-MM-dd')
          let icon = data.Icon
          let isHaveIcon = true
          let url = data.DescUrl
          let rightUrl = `${getApp().globalData.domain}a/vip/${getApp().globalData.mallId}`
          let rightConfirmUrl = `${getApp().globalData.domain}a/vip/${getApp().globalData.mallId}/order/confirm`
          if (common.isNullOrEmpty(icon)) {
            isHaveIcon = false
          }
          data.DescUrl = url
          data.CurrentDate = currentDate
          data.rightUrl = rightUrl
          data.rightConfirmUrl = rightConfirmUrl
          data.isHaveIcon = isHaveIcon
          let pageJson = that.data.pageJson
          if (pageJson != null) {
            if (index) {
              pageJson[index].MemberPlusInfo = data
              if (pageJson[index].MemberPlusInfo.MemberPlusStatus == 2) {
                pageJson.map(arrItem => {
                  if (arrItem && arrItem.PageAsse == 101) {
                    if (arrItem.SeniorMember.Content[1].LinkType == 2) {
                      arrItem.SeniorMember.linkUrl = arrItem.SeniorMember.Content[1].LinkUrl
                    } else {
                      // 付费会员首页
                      arrItem.SeniorMember.linkUrl = rightUrl
                    }
                  }
                })
              } else {
                pageJson.map(arrItem => {
                  if (arrItem && arrItem.PageAsse == 101) {
                    if (arrItem.SeniorMember.Content[0].LinkType == 2) {
                      arrItem.SeniorMember.linkUrl = arrItem.SeniorMember.Content[0].LinkUrl
                    } else {
                      // 付费会员首页
                      arrItem.SeniorMember.linkUrl = rightUrl
                    }
                  }
                })
              }
            } else {
              for (var item in pageJson) {
                if (pageJson[item] && pageJson[item].PageAsse == 103) {
                  pageJson[item].MemberPlusInfo = data

                  if (pageJson[item].MemberPlusInfo.MemberPlusStatus == 2) {
                    pageJson.map(arrItem => {
                      if (arrItem && arrItem.PageAsse == 101) {
                        if (arrItem.SeniorMember.Content[1].LinkType == 2) {
                          arrItem.SeniorMember.linkUrl = arrItem.SeniorMember.Content[1].LinkUrl
                        } else {
                          // 付费会员首页
                          arrItem.SeniorMember.linkUrl = rightUrl
                        }
                      }
                    })
                  } else {
                    pageJson.map(arrItem => {
                      if (arrItem && arrItem.PageAsse == 101) {
                        if (arrItem.SeniorMember.Content[0].LinkType == 2) {
                          arrItem.SeniorMember.linkUrl = arrItem.SeniorMember.Content[0].LinkUrl
                        } else {
                          // 付费会员首页
                          arrItem.SeniorMember.linkUrl = rightUrl
                        }
                      }
                    })
                  }
                }
              }
            }
            // .log("pageJsonpageJson= ", pageJson)
            that.setData({
              pageJson: pageJson,
            })
          }
        }
      },
      errorCallback: function (res) {
        // that.showError(res);
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg,
        })
      },
    })
  },
  // 刷新会员卡
  refresh: function () {
    var intervalStarted = that.data.intervalStarted
    if (intervalStarted) {
      return
    }
    that.setData({
      intervalStarted: true,
    })
    that.getUserAndMallCard()
    var time = 30
    var setTimeInterval = setInterval(function () {
      that.setData({
        countdown: `${time}s`,
      })
      time--
      if (time <= 0) {
        clearInterval(that.data.setTimeInterval)
        that.setData({
          countdown: '刷新',
          intervalStarted: false,
        })
      }
    }, 1000)
    that.setData({
      setTimeInterval: setTimeInterval,
    })
  },

  // 重新绑卡
  reOpenCard: function () {
    let syncErrCode = that.data.syncErrCode
    let isNotFillFieldForReCreateMallCard = that.data.isNotFillFieldForReCreateMallCard
    if (syncErrCode == 7) {
      // 开卡超时
    } else {
      if (isNotFillFieldForReCreateMallCard) {
        // 如果是绑卡，则 直接重置开卡任务，无需进开卡字段页面
      } else {
        let reOpenCardUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/reopencard?redirectUrl=${encodeURIComponent(that.pageUrl)}`
        common.goRoutePage(reOpenCardUrl)
      }
    }
  },

  // 重新开卡
  reCreateMallcard: function () {
    var postData = {
      MallId: getApp().globalData.mallId,
      GiftPackageType: 1,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/user/MallCard/ReCreateMallcard`, postData, {
      successCallback: function (res) {
        console.log(res)
      },
      errorCallback: function (res) {
        console.log(`errorCallback = ${JSON.stringify(res)}`)
      },
    })
  },
  // 跳转链接
  initUrl: function () {
    var redirect = that.pageUrl
    var obcUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/obc?redirectUrl=${encodeURIComponent(redirect)}`
    var openCardUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/register?redirectUrl=${encodeURIComponent(redirect)}` // 注册即开卡
    var ccUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/changecard?_type=changecard&redirectUrl=${encodeURIComponent(redirect)}`
    var loginUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/login?redirectUrl=${encodeURIComponent(redirect)}`
    var pointListUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Point/List`
    var userRightUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Right/Privilege`
    var checkInUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Checkin/Detail`
    var raidersUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Right/Raiders`
    var notOpenCheckTipUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Checkin/NotOpenCheckTip`
    let favourlistUrl = `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/Shop/FavouriteList` // 跳转链接
    let noticelistUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Notice/List` // 跳转链接
    let userinfoUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Info` // 跳转链接
    var urlJson = {
      obcUrl: obcUrl,
      openCardUrl: openCardUrl,
      ccUrl: ccUrl,
      loginUrl: loginUrl,
      pointListUrl: pointListUrl,
      userRightUrl: userRightUrl,
      checkInUrl: checkInUrl,
      raidersUrl: raidersUrl,
      notOpenCheckTipUrl: notOpenCheckTipUrl,
      favourlistUrl: favourlistUrl,
      noticelistUrl: noticelistUrl,
      userinfoUrl: userinfoUrl,
    }
    that.setData({
      urlJson: urlJson,
    })
  },

  // 签到
  checkIn: function () {
    let isOpenCheckIn = that.data.isOpenCheckIn
    // if (!isOpenCheckIn){
    //   return
    // }
    if (!common.isLogin()) {
      common.goRoutePage(that.data.urlJson.loginUrl)
      return
    }
    let cardNo = that.data.cardNo
    if (cardNo) {
      common.goRoutePage(that.data.urlJson.checkInUrl)
    } else {
      // if (isOpenCheckIn) {
      wx.showModal({
        content: '未开通会员卡，是否去开通？',
        success: function (res) {
          if (res.confirm) {
            // 这里是点击了确定以后
            common.goRoutePage(that.data.urlJson.obcUrl)
          } else {
          }
        },
      })
    }
  },

  // 展示二维码、条形码
  getMallCard: function (e) {
    let type = e.currentTarget.dataset.type // 0: membercenter 1:usercard、userinfo

    var postData = {
      MallId: getApp().globalData.mallId,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/user/MallCard/Get`, postData, {
      successCallback: function (res) {
        let data = res.d
        if (data != null) {
          let obj = {}
          let userInfo = that.data.userInfo
          let barCode = encodeURIComponent(data.BarCode)
          let qrCode = encodeURIComponent(data.QrCode)
          let vCode = data.VerificationCode
          let refreshTime = data.RefreshTime
          let barCodeUrl = data.BarCode
          let qrCodeUrl = data.QrCode
          if (!common.isNullOrEmpty(barCode)) {
            barCodeUrl = `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/service/CreateBarCode?code=${barCode}&w=710&h=140`
          }
          if (!common.isNullOrEmpty(qrCode)) {
            qrCodeUrl = `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/service/CreateQrCode?code=${qrCode}&w=440&h=440`
          }

          if (type == 0) {
            let RefreshTime = common.isNullOrEmpty(data.RefreshTime) ? 0 : data.RefreshTime
            let VerificationCode = data.VerificationCode
            userInfo.qrCodeUrl = qrCodeUrl
            userInfo.barCodeUrl = barCodeUrl
            that.data.pageJson.map((item, index) => {
              if (item && item.PageAsse == 19) {
                obj = `pageJson[${index}].userInfo`
                userInfo.RefreshTime = RefreshTime
                userInfo.VerificationCode = VerificationCode
                that.setData({
                  [obj]: userInfo,
                })
              }
            })
          } else {
            let codeJson = that.data.codeJson
            codeJson.barCodeUrl = barCodeUrl
            codeJson.qrCodeUrl = qrCodeUrl
            codeJson.codeHide = false
            codeJson.RefreshTime = common.isNullOrEmpty(data.RefreshTime) ? 0 : data.RefreshTime
            codeJson.VerificationCode = data.VerificationCode
            that.setData({
              codeJson: codeJson,
            })
          }

          if (data.RefreshTime > 0) {
            clearInterval(that.data.setListInterval)
            var setListInterval = setInterval(function () {
              that.getMallCardNew(e)
            }, data.RefreshTime * 1000)
            that.setData({
              setListInterval: setListInterval,
            })
          }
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

  // 积分查询
  pointList: function () {
    let cardNo = that.data.cardNo
    if (cardNo) {
      common.goRoutePage(that.data.urlJson.pointListUrl)
    } else {
      wx.showModal({
        content: '未开通会员卡，是否去开通？',
        success: function (res) {
          if (res.confirm) {
            // 这里是点击了确定以后
            common.goRoutePage(that.data.urlJson.obcUrl)
          } else {
          }
        },
      })
    }
  },

  // 刷新会员卡信息
  refreshMember: function () {
    let ref = that.data.ref
    if (ref) {
      that.setData({
        ref: false,
      })
      var postData = {
        MallId: getApp().globalData.mallId,
        ISRealBonus: true,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/user/user/GetMallCard`, postData, {
        successCallback: function (res) {
          let title = res.d.CardTitle
          let bonus = res.d.Bonus
          let pageJson = that.data.pageJson
          if (pageJson != null) {
            for (var item in pageJson) {
              if (pageJson[item] && (pageJson[item].PageAsse == 101 || pageJson[item].PageAsse == 102)) {
                pageJson[item].UserInfo.Bonus = bonus
                pageJson[item].UserInfo.CardTitle = title
              }
            }
            that.setData({
              pageJson: pageJson,
            })
          }
          that.getUserAndMallCard(true)
        },
        errorCallback: function (res) {
          console.log(`errorCallback = ${JSON.stringify(res)}`)
        },
      })
    } else {
      wx.showModal({
        content: '请稍后再试',
      })
    }
    setTimeout(function () {
      that.setData({
        ref: true,
      })
    }, 10000)
  },

  getMallCardNew: function (e) {
    let type = e.currentTarget.dataset.type
    if (type == 0) {
      let obj = {}
      let userInfo = that.data.userInfo
      that.data.pageJson.map((item, index) => {
        if (item && item.PageAsse == 19) {
          obj = `pageJson[${index}].userInfo`
          userInfo.qrCodeShowLoading = true
          that.setData({
            [obj]: userInfo,
          })
        }
      })
      setTimeout(() => {
        let userInfo = that.data.userInfo
        that.data.pageJson.map((item, index) => {
          if (item && item.PageAsse == 19) {
            obj = `pageJson[${index}].userInfo`
            userInfo.qrCodeShowLoading = false
            that.setData({
              [obj]: userInfo,
            })
          }
        })
      }, 500)
    } else {
      let codeJson = that.data.codeJson
      codeJson.qrCodeShowLoading = true
      that.setData({
        codeJson: codeJson,
      })
      setTimeout(() => {
        let codeJson = that.data.codeJson
        codeJson.qrCodeShowLoading = false
        that.setData({
          codeJson: codeJson,
        })
      }, 500)
    }
    that.getMallCard(e)
  },

  // 获取会员的一些登录信息
  getUserAndMallCard: function (isRefresh) {
    if (!common.isLogin()) {
      return
    }
    let postData = {
      MallId: getApp().globalData.mallId,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/user/user/GetUserAndMallCard`, postData, {
      successCallback: function (res) {
        if (res.d) {
          // memberCenter组件
          let obj = {}
          let userInfo = {}
          let pageJson = that.data.pageJson
          var loginStatus = {}
          let isHaveMC = false
          pageJson.map((item, index) => {
            if (item && item.PageAsse == 19) {
              isHaveMC = true
              userInfo = res.d
              if (common.isNullOrEmpty(userInfo.Avatar)) {
                userInfo.Avatar = 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
              } else if (userInfo.Avatar.indexOf('http') < 0) {
                userInfo.Avatar =
                  getApp().globalData.domain_dynamicImagePath +
                  userInfo.Avatar.replace(/\//g, '')
                    .replace(/sp_mall/g, 'sp_mall/')
                    .replace(/mc/g, 'mc/')
              }
              obj = `pageJson[${index}].userInfo`
              loginStatus = `pageJson[${index}].isLogin`
            }
          })
          if (isHaveMC) {
            if (!common.isNullOrEmpty(userInfo.QrCode)) {
              var qrCodeUrl =
                `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/service/CreateQrCode?code=${userInfo.QrCode}&w=440&h=440`
              var barCodeUrl =
                `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/service/CreateBarCode?code=${userInfo.BarCode}&w=710&h=140`
            }
            userInfo.qrCodeUrl = qrCodeUrl
            userInfo.barCodeUrl = barCodeUrl
            userInfo.codeHide = false
            that.setData({
              [obj]: userInfo,
              [loginStatus]: true,
              userInfo: userInfo,
            })
          }

          // userinfo组件、usercard组件
          let info = res.d
          // 2019-10-25新增样式5积分转换
          info.Bonus2 = (function () {
            if (info.Bonus > 9999) {
              return info.Bonus > 1000000 ? '100w+' : `${parseInt((info.Bonus / 10000) * 10) / 10}w`
            }
            return info.Bonus
          })()
          let sex = ''
          if (info.Gender == 1) {
            sex = '男士'
          } else if (info.Gender == 2) {
            sex = '女士'
          }
          let userinfoUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Info` // 跳转链接
          let noticelistUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Notice/List` // 跳转链接
          let favourlistUrl = `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/Shop/FavouriteList?` // 跳转链接
          let syncErrCode = info.SyncErrCode
          let isNotFillFieldForReCreateMallCard = info.IsNotFillFieldForReCreateMallCard
          let avatar = that.data.userAvatarUrl ? that.data.userAvatarUrl : info.Avatar
          info.Sex = sex
          if (!common.isNullOrEmpty(avatar) && common.isLogin()) {
            // info.Avatar = "background-image:url(" + common.formatImgUrl(avatar, 130, 130, 1, 100, '_raw'); + ")";
            info.mAvatar = `background-image:url(${common.formatImgUrl(avatar, 130, 130, 1, 100, '_raw')}`
            ;+')'
          } else {
            info.mAvatar = `background-image:url(${getApp().globalData.defaultImgUrl})`
          }
          info.NickName = that.data.userNickName ? that.data.userNickName : info.NickName
          info.userinfoUrl = userinfoUrl
          info.noticelistUrl = noticelistUrl
          info.favourlistUrl = favourlistUrl
          that.setData({
            syncErrCode: syncErrCode,
            isNotFillFieldForReCreateMallCard: isNotFillFieldForReCreateMallCard,
          })
          if (info.SyncState == 2) {
            // 会员卡图片
            let imgUserCard = info.CardPhoto
            if (!common.isNullOrEmpty(imgUserCard)) {
              imgUserCard = common.formatImgUrl(imgUserCard, 710, 420, 0, 100, '_raw')
            } else {
              imgUserCard = common.formatImgUrl('sp_mall/58/z7/h2/b5-9d74-40b9-9858-72ea5207ce03.jpg', 710, 420, 0, 100, '_raw')
            }
            info.CardPhoto = imgUserCard
            // 会员卡号
            let cardNo = info.CardNo
            let cardnoArr = cardNo.split('')
            let cardnoformat = ''
            for (let i = 0; i < cardnoArr.length; i++) {
              if ((i + 1) % 4 != 0) {
                if (cardnoArr.length > i) {
                  cardnoformat += cardnoArr[i]
                }
              } else {
                if (cardnoArr.length > i) {
                  cardnoformat += `${cardnoArr[i]} `
                }
              }
            }
            info.CardNo = cardnoformat
            let codeJson = that.data.codeJson
            codeJson.cardNo = cardnoformat
            codeJson.cardTitle = info.CardTitle
            var redirect = that.pageUrl // getApp().globalData.domain + "a/user/" + getApp().globalData.mallId + "/center";
            that.setData({
              codeJson: codeJson,
              cardNo: cardNo,
              'urlJson.ccUrl':
                `${getApp().globalData.domain 
                }a/user/${ 
                getApp().globalData.mallId 
                }/changecard?_type=changecard&cardNo=${ 
                cardNo 
                }&redirectUrl=${ 
                encodeURIComponent(redirect)}`,
            })
          }
          if (pageJson != null) {
            for (var item in pageJson) {
              if (pageJson[item] && (pageJson[item].PageAsse == 101 || pageJson[item].PageAsse == 102)) {
                if (pageJson[item].PageAsse == 101) {
                  let userInfoStyle = pageJson[item].UserInfoStyle
                  if (userInfoStyle == 2 && !common.isNullOrEmpty(avatar) && common.isLogin()) {
                    info.mAvatar = `background-image:url(${common.formatImgUrl(avatar, 164, 164, 1, 100, '_raw')}`
                    ;+')'
                  }
                  let mUserBG = ''
                  if (!common.isNullOrEmpty(pageJson[item]._UserInfoBgPhotoUrl)) {
                    mUserBG = common.formatImgUrl(pageJson[item]._UserInfoBgPhotoUrl, 750, 0, 3, 100, '_raw')
                  }
                  if (pageJson[item].HasCardBg && info.CardNo) {
                    mUserBG = info.CardPhoto
                  }
                  if (!common.isNullOrEmpty(mUserBG)) {
                    pageJson[item].mCssUserBG = 'mine-hd-bg1 mine-hd-mask'
                    if (pageJson[item].mUserStyle == 2) {
                      pageJson[item].mCssUserBG = 'mine-hd-bg1'
                    }
                  }
                  pageJson[item].mUserBG = mUserBG
                  if (pageJson[item].mUserStyle == 3 || pageJson[item].mUserStyle == 4 || pageJson[item].mUserStyle == 5) {
                    that.getMemberPlus(item)
                  }
                }
                if (isRefresh && pageJson[item].UserInfo) {
                  info.CardTitle = pageJson[item].UserInfo.CardTitle
                  info.Bonus = pageJson[item].UserInfo.Bonus
                }
                pageJson[item].UserInfo = info
                // 2019年10月25新增样式5背景
                ;(function () {
                  if (pageJson[item].UserInfoStyle == 5) {
                    if (pageJson[item].HasCardBg && pageJson[item].UserInfo.CardPhoto) {
                      // 使用卡片的背景
                      pageJson[item].bg5 = `background-image:url(${pageJson[item].UserInfo.CardPhoto})`
                    } else if (pageJson[item]._UserInfoBgPhotoUrl) {
                      pageJson[item].bg5 = `background-image:url(${pageJson[item]._UserInfoBgPhotoUrl})`
                    } else if (pageJson[item].BgColor) {
                      pageJson[item].bg5 = `background-color:${pageJson[item].BgColor}`
                    } else {
                      pageJson[item].bg5 = ''
                    }
                  }
                })()
              }
            }

            that.setData({
              pageJson: pageJson,
            })
          }
        }
      },
      errorCallback: function (res) {},
    })
  },
  // 获取积分换礼数据
  getGiftInfo: function (obj) {
    let postData = {
      mid: getApp().globalData.mallId,
      pi: 1,
      ps: obj.ExhibitNum ? obj.ExhibitNum : 3,
      cid: 0,
      bs: '',
    }

    common.invokeAPI(`${getApp().globalData.domain}api/gift/giftmanager/GetGiftInfoList`, postData, {
      successCallback: function (res) {
        let result = res.d
        let giftList = []
        for (let i = 0; i < result.length; i++) {
          let imgUrl = common.formatImgUrl(result[i].p, 375, 375, 1)
          if (result[i].iht) {
            imgUrl = common.formatImgUrl(result[i].tn, 375, 375, 1)
          }
          let price = result[i].b
          let priceRmb = ''
          if (result[i].PayType == 1) {
            priceRmb = result[i].PayMoney
          }
          var IsBegin = false
          var NowDate = new Date()
          var OnlineData = Date.parse(result[i].OnlineTime.replace(/\-/g, '/'))
          var ExchangeStartData = common.isNullOrEmpty(result[i].ExchangeStartTime)
            ? result[i].ExchangeStartTime
            : Date.parse(result[i].ExchangeStartTime.replace(/\-/g, '/'))
          if (OnlineData > NowDate || ExchangeStartData > NowDate) {
            IsBegin = true
          }
          giftList.push({
            img: imgUrl,
            title: result[i].n,
            price: price,
            stock: result[i].sc,
            href: `${getApp().globalData.domain}a/gift/${getApp().globalData.mallId}/detail?gid=${result[i].id}`,
            IsBegin: IsBegin,
            priceRmb: priceRmb,
          })
        }
        let pageJson = that.data.pageJson
        for (var i in pageJson) {
          if (pageJson[i] && pageJson[i].PageAsse == 17) {
            pageJson[i].giftList = giftList
            pageJson[i].giftUrl = `${getApp().globalData.domain}a/gift/${getApp().globalData.mallId}`
          }
        }
        that.setData({
          pageJson: pageJson,
        })
      },
      errorCallback: function (res) {
        wx.showToast({
          title: typeof res.e === 'undefined' ? '访问异常,请重试' : res.e,
          icon: 'none',
          duration: 2000,
        })
      },
    })
  },
  // 获取优惠数据
  getPromotionList: function (obj) {
    var postData = {
      MallID: getApp().globalData.mallId,
      Type: 2,
      pageIndex: 1,
      pageSize: obj.ExhibitNum ? obj.ExhibitNum : 3,
      dataType: 0,
      orderField: 6,
      shopID: null,
      CategoryID: -1,
      timeType: 0,
      isNeedSign: null,
    }

    common.invokeAPI(`${getApp().globalData.domain}api/hui/Promotion/GetList?_type=3`, postData, {
      successCallback: function (res) {
        let result = res.d
        var proList = result.PromotionModelList ? result.PromotionModelList : []
        if (proList && proList.length > 0) {
          for (var i in proList) {
            proList[i].href = `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/promotion/detail?id=${proList[i].ID}`
            if (common.isNullOrEmpty(proList[i].Photo)) {
              proList[i].Photo = 'https://res.mallcoo.net/custom_mini/10763/images/coupon-default.png'
            } else {
              // common.formatImgUrl(item.Photo, 176, 175, 1, 80);
              proList[i].Photo = common.formatImgUrl(proList[i].Photo, 180, 180, 1, 100, '_raw')
            }
            proList[i].captiontime = `${common.dateFormat(proList[i].StartTime, 'yyyy.MM.dd')}-${common.dateFormat(proList[i].EndTime, 'yyyy.MM.dd')}`
          }
        }
        let pageJson = that.data.pageJson
        for (var i in pageJson) {
          if (pageJson[i] && pageJson[i].PageAsse == 16) {
            pageJson[i].promotionList = proList
            // pageJson[i].promotionUrl = getApp().globalData.domain + 'a/hui/' + getApp().globalData.mallId + '/promotion/list?t=2'
            console.log(pageJson[i])
          }
        }
        that.setData({
          pageJson: pageJson,
        })
      },
      errorCallback: function (res) {
        console.log(`errorCallback = ${JSON.stringify(res)}`)
      },
    })
  },
  // 获取活动数据
  getActivityList: function (obj) {
    let postData = {}
    postData.MallID = getApp().globalData.mallId
    postData.Type = 1
    postData.shopID = null
    postData.CategoryID = -1
    postData.pageIndex = 1
    postData.pageSize = obj.ExhibitNum ? obj.ExhibitNum : 2
    postData.orderField = 6
    postData.timeType = 0
    postData.isNeedSign = null
    postData.dataType = 0
    common.invokeAPI(`${getApp().globalData.domain}api/hui/Promotion/GetList`, postData, {
      successCallback: function (res) {
        let result = res.d
        var proList = result.PromotionModelList ? result.PromotionModelList : []
        if (proList && proList.length > 0) {
          for (var i in proList) {
            let version = proList[i].Version
            if (version == 2) {
              proList[i].href = `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/activity/detailV2?id=${proList[i].ID}`
            } else {
              proList[i].href = `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/activity/detail?id=${proList[i].ID}`
            }
            proList[i].Photo = common.formatImgUrl(proList[i].Photo, 670, 280, 1, 100, '_raw')
            // var dateArray = common.dateFormat(proList[i].StartTime, 'yyyy.MM.dd').split('.')
            // var date = new Date(dateArray[0], parseInt(dateArray[1] - 1), dateArray[2])
            // var week = ' 周' + '日一二三四五六'.charAt(date.getDay())
            proList[i].captiontime = `${common.dateFormat(proList[i].StartTime, 'yyyy.MM.dd')}-${common.dateFormat(proList[i].EndTime, 'yyyy.MM.dd')}`
            // proList[i].dataStr = common.dateFormat(proList[i].StartTime, 'yyyy-MM-dd') + week + ' ' + common.dateFormat(proList[i].StartTime, 'HH:mm')
            // let status = proList[i].Status
            // if (status == 1) {
            //   proList[i].flag = '进行中'
            // } else if (status == 2) {
            //   proList[i].flag = '即将开始'
            // } else if (status == 3) {
            //   proList[i].flag = '已经结束'
            // }

            if (proList[i].Avatars && proList[i].Avatars.length > 0) {
              for (var n in proList[i].Avatars) {
                if (common.isNullOrEmpty(proList[i].Avatars[n])) {
                  proList[i].Avatars[n] = 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
                }
              }
            }
          }
        }
        let pageJson = that.data.pageJson
        for (var i in pageJson) {
          if (pageJson[i] && pageJson[i].PageAsse == 15) {
            pageJson[i].activityList = proList
     pageJson[i].activityUrl =       `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/promotion/index?t=1`
            console.log(pageJson[i])
          }
        }
        that.setData({
          pageJson: pageJson,
        })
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
  // 切换商场
  changeMall (e) {
    getApp().globalData.setMallStatus = 1
    let mallId = e.currentTarget.dataset.id
    let name = e.currentTarget.dataset.name
    getApp().setMallId(mallId)
    common.switchMall()
    // let selectMallId = mallId
    common.setCookie('selectMallId', mallId)
    that.onPullDownRefresh(true)
  },
  // 切换商场确认
  confirmCallBack: function () {
    that.setData({
      isShowModal: false,
    })
    let mid = that.data.nearby.nearbyLocation.MallId
    // var selectMallId = mid
    getApp().setMallId(mid)
    // that.setData({
    //   popShow: true,
    // })
    common.setCookie('selectMallId', mid)
    that.onPullDownRefresh(true)
  },
  // 切换商场取消
  cancelCallBack: function () {
    that.setData({
      isShowModal: false,
    })
    // selectMallId = getApp().globalData.mallId
    // that.onPullDownRefresh();
  },
  // 积分点击跳转
  toPointList () {
    var pointListUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Point/List`
    common.goRoutePage(pointListUrl)
  },

  menuTap: function () {
    var json = that.data.pageJson
    var mainClass = 'wrap wrap_v2'
    for (var item in json) {
      if (json[item] && json[item].PageAsse == 5) {
        if (json[item].leftMenuState == 'left_menu') {
          // 模板4时跳转到商场选择页
          if (json[item].SideBar == 4) {
            var mallListUrl = `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/chooseMall/index`
            common.goRoutePage(mallListUrl)
          } else {
            json[item].leftMenuState = 'left_menu .on'
            if (json[item].SideBar != 3) {
              mainClass = 'wrap wrap_v2 on'
            } else {
            }
            json[item].maskState = 'mask on'
          }
        } else {
          json[item].leftMenuState = 'left_menu'
          mainClass = 'wrap wrap_v2'
          json[item].maskState = 'mask'
        }
      }
    }
    console.log(that)
    that.setData({
      pageJson: json,
      mainClass: mainClass,
    })
  },
  openSiderBar: function () {
    var json = that.data.pageJson
    for (var item in json) {
      if (json[item] && json[item].PageAsse == 5) {
        json[item].SideBarOpen = true
      }
    }
    that.setData({
      pageJson: json,
    })
  },
  closeSiderBar: function () {
    var json = that.data.pageJson
    for (var item in json) {
      if (json[item] && json[item].PageAsse == 5) {
        json[item].SideBarOpen = false
      }
    }
    that.setData({
      pageJson: json,
    })
  },
  mcwxSwiperChage: function (e) {
    var json = that.data.pageJson
    for (var item in json) {
      if (json[item] && json[item].PageAsse == 1) {
        json[item].curMcwxSwiperIdx = e.detail.current
      }
    }
    that.myVideo.pause()
    that.setData({
      pageJson: json,
    })
  },
  onPullDownRefresh: function (check) {
    // 需要对下拉高度进行判断
    that.loadPageData(function () {
      wx.stopPullDownRefresh({
        complete: function (res) {
          // 下拉刷新Ad
          if (check) {
            that.selectComponent('#mcPopAd').setSetting()
            that.selectComponent('#mcPopAd').maskADClose()
          }
          that.selectComponent('#mcPopAd').check(check)
          // 切换商场弹窗广告的处理
          that.selectComponent('#mcFloatAd').check()
        },
      })
    })
  },

  // 如果有浮动广告且广告在底部，设置页面距离底部高度
  addfAdBottom: function (e) {
    that.setData({
      fAdBottom: `padding-bottom:${e.detail.h}rpx;`,
    })
  },

  // 底部有menu时，设置页面距底部的距离
  setMenuBottom: function (color) {
    wx.createSelectorQuery()
      .select('.fixed_b_menu')
      .boundingClientRect(rect => {
        if (rect != null) {
          that.setData({
            menuBottom: `padding-bottom:${rect.height}px;background-color: ${color}`,
            bottomMenuHeight: rect.height,
          })
        }
      })
      .exec()
  },
  showToast () {
    this.setData({
      isShowDistributionInfo: true,
    })
    setTimeout(() => {
      this.setData({
        isShowDistributionInfo: false,
      })
    }, 2000)
  },
  // menucode scroll event
  barScroll (e) {
    let obj = this.data.scrollbarLeft || {}
    obj[e.target.dataset.idx] = ((e.detail.scrollLeft * 32) / e.detail.scrollWidth).toFixed(2)
    this.setData({
      scrollbarLeft: obj,
    })
  },
}

module.exports = {
  setPage,
  getHomeConfigItem,
}
