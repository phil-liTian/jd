// views/activity/joininfor/index.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
const site = require('../utils/site')
import commonUtils from '../../../utils/util/util.js'

const cDomain = commonUtils.getDomainArr(getApp().globalData.domain)
let env = cDomain.env

import initAreaPicker, { getAreaData, showAreaPicker } from '../../../template/AreaPicker/index'

let initAddr = ''
let initAddrCode = ''

const app = getApp()

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      promotionID: -1,
      sessionID: -1,
      signInfoList: [],
      isMultiSession: false,
      freeOrScore: '',
      freeOrScoreDec: '',
      scoreUnit: 'none',
      scoreUnitDec: '积分+ ',
      price: 'none',
      priceDec: '',
      priceUnit: 'none',
      signUpDec: '立即报名',
      signUpStyle: '',
      isShowDiscountMcComfirm: false,
      isPayShow: false,
      signUpTitle: '提交成功',
      isMulti: false, //是否多场次
      areaPicker: { address: '', codes: '' },
      realList: [], //实名认证list
      authApplyId: '', //消息订阅通知返回的业务id
      refreshData: {},
      extraData: {},
      mallID: 0,
      discountModal: '',
      discountList: [],
      discountAmount: 0,
      showCaptchkey: false,
      codeImage: '',
      imageKeyword: '',
      isEnableSliderVerification: false, // 详情接口返回的滑块验证开关
      isOpenVerify: false,
      graphicVCodeType: 0,
      verifySlideTokenCRequest: {}, // 京东滑块验证参数
      isFirstIn: true,
      sessionList: [],
      showMore: false,
    },
    //取消按钮
    cancel: function() {
      this.setData({
        hiddenmodalput: true,
      })
    },
    //确认
    confirm: function() {
      this.setData({
        hiddenmodalput: true,
      })
    },
    //弹框
    poparch() {
      this.setData({
        hiddenmodalput: false,
      })
    },
    /**
     * 生命周期函数--监听页面加载
     */

    onLoad: function(options) {
      let promotionID = options.id
      let isMulti = options.isMulti
      let sessionID = ''
      if (options.sessionid) {
        sessionID = options.sessionid
      }
      let isWriteRI = options.isWriteRI
      let isAudit = options.isAudit
      this.setData({
        mallID: getApp().globalData.mallId,
        jifen: getApp().globalData.jifen,
        scoreUnitDec: getApp().globalData.jifen + '+ ',
        promotionID: promotionID,
        authApplyId: options.authApplyId ? options.authApplyId : '',
        sessionID: sessionID,
        isAudit: isAudit,
        isWriteRI: isWriteRI,
        isMulti,
      })
      this.getActivityInfoConfirm()
      if (isWriteRI == 'true') {
        this.getSignUpInfo()
      }
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {
      this.discountModal = this.selectComponent('#discountModal')
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      this.popPay = this.selectComponent('#popPay')
      initAreaPicker({
        //hideDistrict: true, // 是否隐藏区县选择栏，默认显示
      })
      if (!this.data.isFirstIn) {
        this.refreshCaptch()
      }
    },

    getActivityInfoConfirm: function() {
      let promotionID = this.data.promotionID
      let sessionID = this.data.sessionID
      let activityInfo = this.data.activityInfo
      let promotionStartTime = this.data.promotionStartTime
      let freeOrScore = this.data.freeOrScore
      let freeOrScoreDec = this.data.freeOrScoreDec
      let scoreUnit = this.data.scoreUnit
      let price = this.data.price
      let priceUnit = this.data.priceUnit
      let payType = this.data.payType
      let priceDec = this.data.priceDec
      let scoreUnitDec = this.data.scoreUnitDec
      let isMulti = this.data.isMulti
      let postData = {
        MallID: getApp().globalData.mallId,
        PromotionID: promotionID,
        Version: 1,
      }
      if (isMulti) {
        postData.ChoiseSessionList = common.getCookie(site.Cookie_ActivitySessionList)
      } else {
        postData.SessionID = sessionID
      }
      let that = this
      common.invokeAPI(api.ApiRootUrl_Hui_Activity + 'ActivityInfoConfirm', postData, {
        successCallback: function(res) {
          that.setData({
            isFirstIn: false,
          })
          if (res && res.d) {
            activityInfo = res.d
            promotionStartTime = res.d.StartTime
            payType = res.d.PayType
            var weekDay = ['周日', '周一', '周二', '周三', '周四', '周五', '周六']
            var sessionDate = common.dateFormat(res.d.SessionStartTime, 'yyyy-MM-dd')
            var week = new Date(Date.parse(sessionDate.replace(/-/g, '/')))
            var w = weekDay[week.getDay()]
            sessionDate = common.dateFormat(res.d.SessionStartTime, 'yyyy年MM月dd日')
            var sessionStartTime = common.dateFormat(res.d.SessionStartTime, 'HH:mm')
            var sessionEndTime = common.dateFormat(res.d.SessionEndTime, 'HH:mm')
            activityInfo.Photo = common.formatImgUrl(activityInfo.Photo, 160, 160, 1, 80, 'jpg')
            activityInfo.times = sessionDate + ' ' + w + ' ' + sessionStartTime + '-' + sessionEndTime
            let sessionType = res.d.SessionType
            if (sessionType == 3) {
              let start = common.dateFormat(res.d.SessionStartTime, 'yyyy-MM-dd HH:mm')
              let end = common.dateFormat(res.d.SessionEndTime, 'yyyy-MM-dd HH:mm')
              activityInfo.times = start + ' 至 ' + end
            }
            let _bonus = res.d.DeductionBonus
            let _price = res.d.PayAmount
            if (payType == 0) {
              freeOrScoreDec = res.d.IsHideFeeTip ? '' : '免费参与'
            } else if (payType == 1) {
              //积分支付
              freeOrScoreDec = _bonus
              scoreUnit = 'display'
              scoreUnitDec = getApp().globalData.jifen
            } else if (payType == 2) {
              //金额支付
              freeOrScore = 'none'
              price = 'display'
              priceUnit = 'display'
              priceDec = _price
            } else if (payType == 3) {
              //混合支付
              scoreUnit = 'display'
              price = 'display'
              priceUnit = 'display'
              freeOrScoreDec = _bonus
              priceDec = _price
            }
            let tempE = { PromotionID: res.d.PromotionID }
            let tempData = {
              MallID: getApp().globalData.mallId,
              NeedPayAmount: _price * 100,
              canUse: true,
              ExtendFields: JSON.stringify(tempE),
              mType: 0,
              timetip: new Date().valueOf(),
            }
            let realList = []
            let realNameList = activityInfo.RealNameList
            let sessionComfirmList = activityInfo.SessionComfirmList
            if (realNameList && realNameList.length > 0) {
              let num = 0
              realNameList.forEach(element => {
                num++
                if (sessionComfirmList && sessionComfirmList.length > 0) {
                  sessionComfirmList.forEach(element2 => {
                    let date = common.dateFormat(element2.SessionStartTime, 'yyyy/MM/dd')
                    let weekStr = weekDay[new Date(Date.parse(date)).getDay()]
                    let timeStr = `人次${realNameList.length > 1 ? num : ''}：${common.dateFormat(
                      element2.SessionStartTime,
                      'yyyy年MM月dd日'
                    )} ${weekStr} ${common.dateFormat(element2.SessionStartTime, 'HH:mm')} - ${common.dateFormat(element2.SessionEndTime, 'HH:mm')}`
                    if (element.SessionID == element2.SessionID) {
                      element.timeStr = timeStr
                    }
                  })
                }
              })
              realList = realNameList
            }
            let sessionList = []
            if (isMulti && sessionComfirmList && sessionComfirmList.length > 0) {
              sessionList = JSON.parse(common.getCookie(site.Cookie_ActivitySessionList))
              sessionList.forEach(ele => {
                sessionComfirmList.forEach(element => {
                  if (ele.SessionID == element.SessionID) {
                    ele.sessionTime = `${common.dateFormat(element.SessionStartTime, 'yyyy年MM月dd日 HH:mm')} - ${common.dateFormat(
                      element.SessionEndTime,
                      'HH:mm'
                    )}`
                    ele.enterTime = `${common.dateFormat(element.EnterStartTime, 'yyyy年MM月dd日 HH:mm')} - ${common.dateFormat(element.EnterEndTime, 'HH:mm')}`
                    ele.name = element.Name
                  }
                })
              })
            }
            that.setData({
              payType: payType,
              promotionStartTime: promotionStartTime,
              activityInfo: activityInfo,
              freeOrScore: freeOrScore,
              freeOrScoreDec: freeOrScoreDec,
              scoreUnit: scoreUnit,
              price: price,
              priceUnit: priceUnit,
              priceDec: priceDec,
              scoreUnitDec: scoreUnitDec,
              realList: realList,
              extraData: tempData,
              codeImage: activityInfo.CodeImage?.replace(/http:\/\//g, 'https://'),
              imageKeyword: activityInfo.ImageKeyword,
              isEnableSliderVerification: !!activityInfo.IsEnableSliderVerification,
              sessionList,
            })
          }
        },
        errorCallback: function(res) {
          that.setData({
            isFirstIn: false,
          })
          wx.showModal({
            content: res.e,
            success: function(res) {
              if (res.confirm) {
                //这里是点击了确定以后
                let promotion = that.domain + 'a/hui/' + getApp().globalData.mallId + '/promotion/index?t=1'
                common.goRoutePage(promotion)
              } else {
              }
            },
          })
        },
      })
    },

    showMoreTap() {
      this.setData({
        showMore: true,
      })
    },

    //优惠核心回调
    discountRefresh(e) {
      let discountAmount = e.detail.data.Amount / 100
      let priceDec = this.data.activityInfo.PayAmount
      let result = this.discountModal.getRightsModelList()
      let discountList = result.list
      priceDec = priceDec - discountAmount < 0 ? 0 : (priceDec - discountAmount).toFixed(2)
      this.setData({
        discountAmount,
        discountList,
        priceDec,
      })
    },
    getSignUpInfo: function() {
      let signInfoList = this.data.signInfoList
      let promotionID = this.data.promotionID
      let that = this
      let postData = {
        MallID: getApp().globalData.mallId,
        PromotionID: promotionID,
      }
      common.invokeAPI(api.ApiRootUrl_Hui_Activity + 'GetSignUpInfo', postData, {
        successCallback: function(res) {
          if (res && res.d) {
            signInfoList = res.d.SignInfoList
            if (signInfoList.length <= 0) {
            }
            for (var i in signInfoList) {
              let type = signInfoList[i].Type
              if (type == 4 || type == 5 || type == 14) {
                let modID = signInfoList[i].ID
                for (var n in signInfoList[i].OptionsRelationsCModel) {
                  signInfoList[i].OptionsRelationsCModel[n].modID = modID
                }
              }
              if (type == 8) {
                getAreaData()
              }
            }
            that.setData({
              signInfoList: signInfoList,
            })
          }
        },
        errorCallback: function(res) {},
      })
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},

    bindKeyInput(e) {
      var id = e.currentTarget.dataset.id
      let signInfoList = this.data.signInfoList
      if (signInfoList.length <= 0) {
        return
      }
      for (var i in signInfoList) {
        switch (signInfoList[i].Type) {
          case 1:
            if (id == signInfoList[i].ID) {
              signInfoList[i].inputValue = e.detail.value
            }
        }
      }
      this.setData({
        signInfoList: signInfoList,
      })
    },

    bindNameInput(e) {
      var index = e.currentTarget.dataset.index
      let realList = this.data.realList
      if (realList.length <= 0) {
        return
      }
      for (var i in realList) {
        if (index == i) {
          realList[i].inputNameValue = e.detail.value
        }
      }
      this.setData({
        realList,
      })
    },

    bindIDCardInput(e) {
      var index = e.currentTarget.dataset.index
      let realList = this.data.realList
      if (realList.length <= 0) {
        return
      }
      for (var i in realList) {
        if (index == i) {
          realList[i].inputIDCardValue = e.detail.value
        }
      }
      this.setData({
        realList,
      })
    },

    bindNumberInput(e) {
      var id = e.currentTarget.dataset.id
      let signInfoList = this.data.signInfoList
      if (signInfoList.length <= 0) {
        return
      }
      for (var i in signInfoList) {
        switch (signInfoList[i].Type) {
          case 9:
            if (id == signInfoList[i].ID) {
              signInfoList[i].inputValue = e.detail.value
            }
        }
      }
      this.setData({
        signInfoList: signInfoList,
      })
    },

    bindTextareaInput(e) {
      var id = e.currentTarget.dataset.id
      let signInfoList = this.data.signInfoList
      if (signInfoList.length <= 0) {
        return
      }
      for (var i in signInfoList) {
        switch (signInfoList[i].Type) {
          case 2:
            if (id == signInfoList[i].ID) {
              signInfoList[i].inputValue = e.detail.value
            }
        }
      }
      this.setData({
        signInfoList: signInfoList,
      })
    },

    bindDropDownChange(e) {
      let signInfoList = this.data.signInfoList
      var id = e.currentTarget.dataset.id
      if (signInfoList.length <= 0) {
        return
      }
      for (var i in signInfoList) {
        switch (signInfoList[i].Type) {
          case 7:
            if (id == signInfoList[i].ID) {
              signInfoList[i].index = e.detail.value
            }
        }
      }
      this.setData({
        signInfoList: signInfoList,
      })
    },
    bindDateChange(e) {
      let signInfoList = this.data.signInfoList
      var id = e.currentTarget.dataset.id
      if (signInfoList.length <= 0) {
        return
      }
      for (var i in signInfoList) {
        switch (signInfoList[i].Type) {
          case 6:
            if (id == signInfoList[i].ID) {
              signInfoList[i].date = e.detail.value
            }
        }
      }
      this.setData({
        signInfoList: signInfoList,
      })
    },

    /**
     * 点击选择地区
     */
    getSelecedData: function(e) {
      if (this.data.areaPicker._bottom == '0px') {
        return
      }
      var id = e.currentTarget.dataset.id
      showAreaPicker({
        defaultValue: this.data.areaPicker.address,
        defaultCodes: this.data.areaPicker.codes,
      })
      this.data.areaPicker._bottom = '0px'
      this.setData({
        areaPicker: this.data.areaPicker,
        areaPickerID: id,
      })
    },

    /**
     * 点击地址选择框的确定按钮
     */
    cfmbtap: function() {
      initAddr = this.data.areaPicker.address.replace(/ /g, ',')
      initAddrCode = this.data.areaPicker.codes.replace(/ /g, ',')
      this.setData({
        initAddr,
        'areaPicker._bottom': '-100%',
      })
      let signInfoList = this.data.signInfoList
      if (signInfoList.length <= 0) {
        return
      }
      for (var i in signInfoList) {
        switch (signInfoList[i].Type) {
          case 8:
            if (this.data.areaPickerID == signInfoList[i].ID) {
              signInfoList[i].location = initAddr
              signInfoList[i].codes = initAddrCode
            }
        }
      }
      this.setData({
        signInfoList: signInfoList,
      })
    },
    /**
     * 点击地址选择框的取消按钮
     */
    canceltap: function() {
      this.setData({
        'areaPicker._bottom': '-100%',
        'areaPicker.address': initAddr.replace(/,/g, ' '),
        'areaPicker.codes': initAddrCode.replace(/,/g, ' '),
      })
    },

    bindRegionChange: function(e) {
      var id = e.currentTarget.dataset.id
      //console.log(e.detail);
      let signInfoList = this.data.signInfoList
      if (signInfoList.length <= 0) {
        return
      }
      for (var i in signInfoList) {
        switch (signInfoList[i].Type) {
          case 8:
            if (id == signInfoList[i].ID) {
              signInfoList[i].location = e.detail.value[0] + ',' + e.detail.value[1] + ',' + e.detail.value[2]
              signInfoList[i].codes = e.detail.code[0] + ',' + e.detail.code[1] + ',' + e.detail.code[2]
            }
        }
      }
      this.setData({
        signInfoList: signInfoList,
      })
    },

    multiSelect(e) {
      var index = e.currentTarget.dataset.index
      var id = e.currentTarget.dataset.id
      let signInfoList = this.data.signInfoList
      if (signInfoList.length <= 0) {
        return
      }
      for (var i in signInfoList) {
        switch (signInfoList[i].Type) {
          case 5:
            if (id == signInfoList[i].ID) {
              if (signInfoList[i].OptionsRelationsCModel[index].ischecked) {
                signInfoList[i].OptionsRelationsCModel[index].ischecked = ''
              } else {
                signInfoList[i].OptionsRelationsCModel[index].ischecked = 'checked'
              }
            }
        }
      }
      this.setData({
        signInfoList: signInfoList,
      })
    },
    checkBox(e) {
      var index = e.currentTarget.dataset.index
      var id = e.currentTarget.dataset.id
      let signInfoList = this.data.signInfoList
      if (signInfoList.length <= 0) {
        return
      }
      for (var i in signInfoList) {
        switch (signInfoList[i].Type) {
          case 14:
            if (id == signInfoList[i].ID) {
              if (signInfoList[i].OptionsRelationsCModel[index].ischecked) {
                signInfoList[i].OptionsRelationsCModel[index].ischecked = ''
              } else {
                signInfoList[i].OptionsRelationsCModel[index].ischecked = 'checked'
              }
            }
        }
      }
      this.setData({
        signInfoList: signInfoList,
      })
    },
    //radio{
    checkedRadio: function(e) {
      var index = e.currentTarget.dataset.index
      var id = e.currentTarget.dataset.id
      let signInfoList = this.data.signInfoList
      if (signInfoList.length <= 0) {
        return
      }
      for (var i in signInfoList) {
        switch (signInfoList[i].Type) {
          case 4:
            if (id == signInfoList[i].ID) {
              for (var n in signInfoList[i].OptionsRelationsCModel) {
                if (index == n) {
                  signInfoList[i].OptionsRelationsCModel[n].ischecked = 'selecked'
                } else {
                  signInfoList[i].OptionsRelationsCModel[n].ischecked = ''
                }
              }
            }
        }
      }
      this.setData({
        signInfoList: signInfoList,
      })
    },
    uploadimg(e) {
      var that = this
      let signInfoList = this.data.signInfoList
      var id = e.currentTarget.dataset.id
      if (signInfoList.length <= 0) {
        return
      }
      for (var i in signInfoList) {
        switch (signInfoList[i].Type) {
          case 10:
            if (id == signInfoList[i].ID) {

              if ( !signInfoList[i].imgUrls ) {
                signInfoList[i].imgUrls = []
              }
              
              wx.chooseImage({
                count: 5 - signInfoList[i].imgUrls?.length || 0,
                sizeType: ['original', 'compressed'],
                sourceType: ['album', 'camera'],
                success(res) {
                  console.log('res', res);
                  // 调整图片可上传多张 新增字段 imgUrls 元素就是图片的地址 url 是服务端返回的图片路径、base64

                  for(let j = 0; j < res.tempFilePaths.length; j++) {
                    // tempFilePath可以作为img标签的src属性显示图片
                    var tempFilePath = res.tempFilePaths[j]
                    wx.getFileSystemManager().readFile({
                      filePath: tempFilePath, //选择图片返回的相对路径
                      encoding: 'base64', //编码格式
                      success: function(res) {
                        
                        var base64 = `data:image/jpg;base64,${res.data}`
                        // signInfoList[i].imgsrc = 'data:image/jpg;base64,' + base64
                        common.uploadBase64(null, 'sp_mall', base64, {
                          successCallback: function(res) {
                            let imgUrl = 'sp_mall/' + res.filePath
                            
                            signInfoList[i].imgUrls.push({
                              url: imgUrl,
                              base64,
                            })

                            // signInfoList[i].imgUrl = imgUrl
                            that.setData({
                              signInfoList: signInfoList,
                            })
                          },
                          errorCallback: function(res) {
                            console.log(res)
                          },
                        })
                      },
                    })
                  }
                },
              })
              return
            }
        }
      }
    },
    uploadVideo(e) {
      var that = this
      let signInfoList = this.data.signInfoList
      var id = e.currentTarget.dataset.id
      if (signInfoList.length <= 0) {
        return
      }

      for (var i in signInfoList) {
        switch (signInfoList[i].Type) {
          case 17:
            if (id == signInfoList[i].ID) {

              if ( !signInfoList[i].imgUrls ) {
                signInfoList[i].imgUrls = []
              }
              
              wx.chooseMedia({
                count: 1,
                // sizeType: ['original', 'compressed'],
                sourceType: ['album', 'camera'],
                mediaType: ['video'],
                success: async (res) => {
                  const fileInfo = res.tempFiles[0]
                  // 可上传大小20M以内的视频
                  if ( !fileInfo.tempFilePath.endsWith('.mp4') ) {
                    common.showToast('视频文件仅支持mp4格式')
                    return
                  }
                  
                  if (fileInfo.size > 20 * 1024 * 1024) {
                    common.showToast('视频大小不能超过20M')
                    return
                  }
                  if ( fileInfo ) {
                    const res = await this.uploadFile(fileInfo)
                    signInfoList[i].videoUrl = res?.fullPath

                    // signInfoList[i].imgUrl = imgUrl
                    that.setData({
                      signInfoList: signInfoList,
                    })
                  }
                },
              })
              return
            }
        }
      }
    },

    playVideo(e) {
      const { url } = e.currentTarget.dataset
      // 获取 video 上下文
      const videoContext = wx.createVideoContext(`myVideo-${url}`)

      if ( videoContext ) {
        videoContext.play()
      }
      
      wx.previewMedia({
        sources: [ { url, type: 'video' } ]
      })
    },

    previewImg(e) {
      const { list, index } = e.currentTarget.dataset
      wx.previewImage({
        urls: list.map(v => v.base64),
        current: list[index].base64,
      })
    },
    uploadFile(data) {
      wx.showLoading({
        title: '视频上传中',
      })
      return new Promise((resolve, reject) => {
        wx.uploadFile({
          url: `https://upload3${env}.mallcoo.cn/`,
          filePath: data.tempFilePath,
          name: 'file',
          formData: {
            folder: 'sp_mall',
            authType: 3,
          },
          header: {
            'content-type': 'multipart/form-data', // 必须设置为多部分表单
            accept: '*/*',
            SSOCookie: 'ec051478-0f40-41fb-8377-6c013baba427',
          },
          success: res => {
            let data = JSON.parse(res.data)
            if (data.code == 1) {
              resolve(data)
            } else {
              reject(data)
            }
          },
          fail(err) {
            reject(err)
          },
          complete() {
            wx.hideLoading()
          },
        })
      })
    },

    clearimg(e) {
      let that = this
      let signInfoList = this.data.signInfoList
      // var id = e.currentTarget.dataset.id
      const { id, url } = e.currentTarget.dataset
      if (signInfoList.length <= 0) {
        return
      }
      for (var i in signInfoList) {
        switch (signInfoList[i].Type) {
          case 10:
            if (id == signInfoList[i].ID) {
              // signInfoList[i].imgsrc = ''`
              // ;(signInfoList[i].imgUrl = ''),`
              signInfoList[i].imgUrls = signInfoList[i].imgUrls?.filter(v => v.url != url)

              that.setData({
                signInfoList: signInfoList,
              })
              return
            }
        }
      }
    },

    clearVideo(e) {
      let that = this
      let signInfoList = this.data.signInfoList
      // var id = e.currentTarget.dataset.id
      const { id } = e.currentTarget.dataset
      if (signInfoList.length <= 0) {
        return
      }
      for (var i in signInfoList) {
        switch (signInfoList[i].Type) {
          case 17:
            if (id == signInfoList[i].ID) {
              // signInfoList[i].imgsrc = ''`
              // ;(signInfoList[i].imgUrl = ''),`
              signInfoList[i].videoUrl = ''

              that.setData({
                signInfoList: signInfoList,
              })
              return
            }
        }
      }
    },

    captchTextarea: function(e) {
      var msg = e.detail.value
      this.setData({
        inputText: msg,
      })
    },
    captchkeyConfirm: function() {
      this.submitSignUp()
    },
    captchkeyCancel: function() {
      this.setData({
        showCaptchkey: false,
        inputText: '',
      })
    },
    refreshCaptch: function() {
      var postData = {
        MallID: getApp().globalData.mallId,
      }
      let that = this
      common.invokeAPI(api.ApiRootUrl_Hui_Common + 'RefreshVCode', postData, {
        successCallback: function(res) {
          that.setData({
            codeImage: res.d.CodeImage.replace(/http:\/\//g, 'https://'),
            imageKeyword: res.d.ImageKeyword,
          })
        },
        errorCallback: function(res) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },
    // 触发滑块/图形验证码插件
    triggerVerifyGraphicVcode(options) {
      if (this.data.isOpenVerify) return
      this.data.isOpenVerify = true
      const jdCode = this.selectComponent('#mcJdCode')
      if (!jdCode) {
        this.data.isOpenVerify = false
        return
      }
      jdCode.init({
        mobileScene: 1,
        versionScene: 'activitysignup',
        success: e => {
          const { type, data } = e
          if (type === 'success') {
            const { version, detail } = data
            if (version === 1) {
              this.setData({
                graphicVCodeType: version,
                verifySlideTokenCRequest: {},
              })
            } else if (version === 2) {
              this.setData({
                graphicVCodeType: version,
                verifySlideTokenCRequest: detail,
              })
            }
            typeof options.success === 'function' && options.success()
          } else if (type === 'fail') {
            typeof options.fail === 'function' && options.fail()
          }
          this.data.isOpenVerify = false
        },
      })
    },
    // 组装滑块验证入参（详情开启滑块验证时）
    getVerifyGraphicParams: function() {
      let extraParams = {}
      if (this.data.isEnableSliderVerification && this.data.graphicVCodeType === 2) {
        const detail = this.data.verifySlideTokenCRequest || {}
        extraParams = {
          SlideVerifyToken: detail.VerifyToken,
          SlideSessionId: detail.SessionId,
          SlideAppId: detail.AppId,
          SlideSceneId: detail.SceneId,
          SlideUserAgent: detail.UserAgent,
          SlideClientType: 'wxapp'
        }
      }
      return extraParams
    },
    submitSignUp: function() {
      let isWriteRI = this.data.isWriteRI
      let signUpDec = this.data.signUpDec
      let signUpStyle = this.data.signUpStyle
      let payType = this.data.payType
      let isAudit = this.data.isAudit
      let realNameList = this.getRealString()
      if (!realNameList) {
        return false
      }
      console.log('realNameList = ', realNameList)
      var signInfo = this.getReturnString()
      let that = this
      console.log('signInfo = ', signInfo)
      if (isWriteRI == 'true' && !common.isNullOrEmpty(signInfo) && !signInfo) {
        return false
      }
      let isShowAntiBrushing = this.data.activityInfo.IsShowAntiBrushing
      // 详情开启接口滑块验证，且尚未完成滑块，则先拉起滑块验证
      if (this.data.isEnableSliderVerification && !(this.data.verifySlideTokenCRequest && this.data.verifySlideTokenCRequest.VerifyToken)) {
        this.triggerVerifyGraphicVcode({
          success: () => {
            this.submitSignUp()
          },
        })
        return
      }
      if (isShowAntiBrushing && common.isNullOrEmpty(this.data.inputText) && !this.data.isEnableSliderVerification) {
        this.setData({
          showCaptchkey: true,
        })
        return
      }
      signUpDec = '提交中...'
      signUpStyle = 'disabled'
      this.setData({
        signUpDec: signUpDec,
        signUpStyle: signUpStyle,
      })
      var url = api.ApiRootUrl_Hui_Activity + 'SignUp'
      let isMulti = this.data.isMulti
      let authApplyId = this.data.authApplyId
      let postData = {
        MallID: getApp().globalData.mallId,
        PromotionID: this.data.promotionID,
        PromotionName: this.data.activityInfo.PromotionName,
        PromotionStartTime: this.data.promotionStartTime,
        RightsList: this.data.discountList,
      }
      if (authApplyId) {
        postData.AuthApplyId = authApplyId
      }
      if (isMulti) {
        postData.ChoiseSessionList = common.getCookie(site.Cookie_ActivitySessionList)
      } else {
        postData.SessionID = this.data.sessionID
      }
      if (this.data.realList.length > 0) {
        postData.RealNameList = realNameList
      }
      if (isShowAntiBrushing) {
        postData.InputCode = this.data.inputText
        postData.ImageKeyword = this.data.imageKeyword
      }
      if (isWriteRI == 'true') {
        postData.SignUpInfo = signInfo
        url = api.ApiRootUrl_Hui_Activity + 'ActivitySignUpWithSignInfo'
      }
      // 合并接口滑块验证参数
      if (this.data.isEnableSliderVerification) {
        postData = { ...postData, ...this.getVerifyGraphicParams() }
      }
      common.invokeAPI(url, postData, {
        successCallback: function(res) {
          if (res && res.d && res.d.SignResult) {
            // common.goRoutePage(signUpResult);
            let isShowDiscountMcComfirm = true
            let isPayShow = false
            let signUpResult = ''
            let signUpTitle = '提交成功'
            if (payType == 0) {
              //无积分无金额
              if (isAudit == 'true') {
                //需要审核
                signUpResult = '请耐心等待审核结果'
              } else {
                //无需审核
                signUpTitle = '报名成功'
                signUpResult = '已成功报名，请留意入场时间以免错过精彩活动'
              }
            } else if (payType == 1) {
              //积分支付
              if (isAudit == 'true') {
                //需要审核
                signUpResult = '请耐心等待审核结果，若未审核成功，系统将自动退还已支付的' + getApp().globalData.jifen
              } else {
                //无需审核
                signUpTitle = '报名成功'
                signUpResult = '已成功报名，请留意入场时间以免错过精彩活动'
              }
            } else if (payType == 2 || payType == 3) {
              //金额支付 混合支付
              if (!res.d.IsNeedPayAmount) {
                //积分支付
                if (isAudit == 'true') {
                  //需要审核
                  signUpResult =
                    payType == 2
                      ? '已成功报名，请留意入场时间以免错过精彩活动'
                      : '请耐心等待审核结果，若未审核成功，系统将自动退还已支付的' + getApp().globalData.jifen
                } else {
                  //无需审核
                  signUpTitle = '报名成功'
                  signUpResult = '已成功报名，请留意入场时间以免错过精彩活动'
                }
              } else {
                let parUrl = res.d.PayUrl
                isPayShow = true
                isShowDiscountMcComfirm = false
                let id = that.getQueryString(parUrl, 'id')
                that.popPay.accquireOrderInfo(id)
              }
            }
            let signUpDetail =
              that.domain +
              'a/hui/' +
              getApp().globalData.mallId +
              '/activity/SignUpDetail?id=' +
              that.data.promotionID +
              '&oid=' +
              res.d.OrderID +
              '&sessionid=' +
              res.d.SessionID
            that.setData({
              signUpTitle: signUpTitle,
              signUpDetail: signUpDetail,
              signUpResult: signUpResult,
              isPayShow: isPayShow,
              isShowDiscountMcComfirm: isShowDiscountMcComfirm,
              showCaptchkey: false,
              verifySlideTokenCRequest: {},
            })
          } else {
            that.setData({
              verifySlideTokenCRequest: {},
            })
            that.refreshCaptch()
            that.showFail(res, '提交失败')
          }
        },
        errorCallback: function(res) {
          that.refreshCaptch()
          that.setData({
            showCaptchkey: false,
            verifySlideTokenCRequest: {},
          })
          if (res.m == 329) {
            wx.showModal({
              content: '您还没有绑定手机号，无法报名此活动。是否去绑定手机号？',
              success: function(res) {
                if (res.confirm) {
                  //这里是点击了确定以后
                  let redirectUrl = that.domain + 'a/hui/' + getApp().globalData.mallId + '/activity/detailV2?id=' + that.data.promotionID
                  let Bindmobile = that.domain + 'a/user/' + getApp().globalData.mallId + '/bindmobile?redirectUrl=' + redirectUrl
                  common.goRoutePage(Bindmobile)
                } else {
                }
              },
            })
          } else if (res.m == 403) {
            wx.showModal({
              content: '您还不是会员，无法报名此活动。是否先去开通会员卡？',
              success: function(res) {
                if (res.confirm) {
                  //这里是点击了确定以后
                  let redirectUrl = that.domain + 'a/hui/' + getApp().globalData.mallId + '/activity/detailV2?id=' + that.data.promotionID
                  let Obc = that.domain + 'a/user/' + getApp().globalData.mallId + '/obc?redirectUrl=' + redirectUrl
                  common.goRoutePage(Obc)
                } else {
                }
              },
            })
          } else if (res.m == 332) {
            //验证码失败
            wx.showToast({
              icon: 'none',
              duration: 2000,
              title: res.e ? res.e : res.errMsg,
            })
            that.setData({
              inputText: '',
              signUpDec: '立即报名',
              signUpStyle: '',
            })
          } else {
            that.showFail(res)
          }
        },
      })
    },
    getRealString: function() {
      let realList = this.data.realList
      let list = []
      for (var i in realList) {
        if (!realList[i].inputNameValue) {
          common.showToast('请输入姓名')
          return false
        }
        if (!realList[i].inputIDCardValue) {
          common.showToast('请输入身份证号')
          return false
        }
        if (!common.checkIDCard(realList[i].inputIDCardValue)) {
          common.showToast('您输入的身份证无效，请重新输入有效证件')
          return false
        }
        list.push({
          SessionID: realList[i].SessionID,
          RealNameValue: realList[i].inputNameValue,
          IDCardValue: realList[i].inputIDCardValue,
        })
      }
      return JSON.stringify(list)
    },
    getQueryString: function(parUrl, name) {
      var reg = new RegExp('(^|&)' + name + '=([^&]*)(&|$)', 'i')
      var num = parUrl.indexOf('?')
      parUrl = parUrl.substr(num + 1).match(reg)
      if (parUrl != null) return unescape(parUrl[2])
      return null
    },

    closepay: function() {
      this.setData({
        isShow: false,
      })
      let signUpDetail = this.data.signUpDetail
      if (!common.isNullOrEmpty(signUpDetail)) {
        common.goRoutePage(signUpDetail)
      }
    },

    checkDetail: function() {
      let signUpDetail = this.data.signUpDetail
      if (!common.isNullOrEmpty(signUpDetail)) {
        common.goRoutePage(signUpDetail)
      }
    },
    backToList: function() {
      var pages = getCurrentPages() //当前页面栈
      let index = 0
      for (var i in pages) {
        if (pages[i].route == 'views/promotion/index/index') {
          index = i
        }
      }
      if (index != 0) {
        let number = pages.length - index - 1
        console.log('number = ' + number)
        wx.navigateBack({
          delta: number,
        })
      } else {
        let list = this.domain + 'a/hui/' + getApp().globalData.mallId + '/promotion/index?t=1'
        common.goRoutePage(list, 'redirectTo')
      }
    },
    showFail: function(res, message) {
      if (message) {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: message,
        })
      } else {
        if (res.m == 505) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: '所有剩余场次您均已报名参与',
          })
        } else if (res.m == 508) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: '太火爆了，所有场次均已报满',
          })
        } else if (res.m == 520) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: '来晚了一步，所有场次报名时间已结束',
          })
        } else if (res.m == 523) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: '您的' + getApp().globalData.jifen + '不足，无法报名',
          })
        } else {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        }
      }
      this.setData({
        signUpDec: '提交失败',
        btnStartStyle: 'disabled',
        showCaptchkey: false,
      })
    },
    getReturnString: function() {
      let signInfoList = this.data.signInfoList
      let settings = []
      if (signInfoList.length <= 0) {
        return
      }
      for (var i in signInfoList) {
        if (signInfoList[i].IsMust) {
          let type = signInfoList[i].Type
          if (type == 1 || type == 2 || type == 9) {
            let inputValue = signInfoList[i].inputValue
            if (common.isNullOrEmpty(inputValue)) {
              wx.showToast({ icon: 'none', duration: 2000, title: '请输入' + signInfoList[i].Desc })
              return false
            }
            if (!(signInfoList[i].MaxLength == 0 && signInfoList[i].MinLength == 0)) {
              if (inputValue.length < signInfoList[i].MinLength || inputValue.length > signInfoList[i].MaxLength) {
                wx.showToast({
                  icon: 'none',
                  duration: 2000,
                  title: '请输入' + signInfoList[i].Desc + '的指定长度为' + signInfoList[i].MinLength + '至' + signInfoList[i].MaxLength,
                })
                return false
              }
            }
          } else if (type == 4 || type == 5 || type == 14) {
            let isHaveChecked = false
            for (var n in signInfoList[i].OptionsRelationsCModel) {
              if (!common.isNullOrEmpty(signInfoList[i].OptionsRelationsCModel[n].ischecked)) {
                isHaveChecked = true
              }
            }
            if (!isHaveChecked) {
              wx.showToast({ icon: 'none', duration: 2000, title: '请选择' + signInfoList[i].Desc })
              return false
            }
          } else if (type == 6) {
            let date = signInfoList[i].date
            if (common.isNullOrEmpty(date)) {
              wx.showToast({ icon: 'none', duration: 2000, title: '请选择' + signInfoList[i].Desc })
              return false
            }
          } else if (type == 8) {
            let location = signInfoList[i].location
            if (common.isNullOrEmpty(location)) {
              wx.showToast({ icon: 'none', duration: 2000, title: '请选择' + signInfoList[i].Desc })
              return false
            }
          } else if (type == 7) {
            let index = signInfoList[i].index
            if (common.isNullOrEmpty(index)) {
              wx.showToast({ icon: 'none', duration: 2000, title: '请选择' + signInfoList[i].Desc })
              return false
            }
          } else if (type == 10) {
            let imgsrc = signInfoList[i].imgUrls?.length
            if (common.isNullOrEmpty(imgsrc)) {
              wx.showToast({ icon: 'none', duration: 2000, title: '请选择' + signInfoList[i].Desc })
              return false
            }
          } else if ( type == 17 ) {
            let videoUrl = signInfoList[i].videoUrl
            if (common.isNullOrEmpty(videoUrl)) {
              wx.showToast({ icon: 'none', duration: 2000, title: '请选择' + signInfoList[i].Desc })
              return false
            }
          }
        }
        let each = {}
        each.ID = signInfoList[i].ID
        each.Name = signInfoList[i].Name
        each.PromotionSignFieldType = signInfoList[i].PromotionSignFieldType
        each.Desc = signInfoList[i].Desc
        each.Key = this.getKey(signInfoList[i])
        each.Value = this.getValue(signInfoList[i])
        settings.push(each)
      }
      return JSON.stringify(settings)
    },
    getKey: function(field) {
      let type = field.Type
      if (type == 1 || type == 2 || type == 6 || type == 7 || type == 9 || type == 10 || type == 17) {
        return ''
      } else if (type == 4) {
        for (var i in field.OptionsRelationsCModel) {
          if (field.OptionsRelationsCModel[i].ischecked == 'selecked') {
            return field.OptionsRelationsCModel[i].ID
          }
        }
      } else if (type == 5 || type == 14) {
        var arr = []
        for (var i in field.OptionsRelationsCModel) {
          if (field.OptionsRelationsCModel[i].ischecked == 'checked') {
            arr.push(field.OptionsRelationsCModel[i].ID)
          }
        }
        return arr.join()
      } else if (type == 8) {
        return field.codes || ''
      }
    },
    getValue: function(field) {
      let type = field.Type
      if (type == 1 || type == 2 || type == 9) {
        return field.inputValue
      } else if (type == 4) {
        for (var i in field.OptionsRelationsCModel) {
          if (field.OptionsRelationsCModel[i].ischecked == 'selecked') {
            return field.OptionsRelationsCModel[i].Name
          }
        }
      } else if (type == 5 || type == 14) {
        var arr = []
        for (var i in field.OptionsRelationsCModel) {
          if (field.OptionsRelationsCModel[i].ischecked == 'checked') {
            arr.push(field.OptionsRelationsCModel[i].Name)
          }
        }
        return arr.join()
      } else if (type == 6) {
        return field.date || ''
      } else if (type == 7) {
        if (field.index) {
          return field.OptionsRelationsCModel[field.index].Name
        } else {
          return ''
        }
      } else if (type == 8) {
        return field.location || ''
      } else if (type == 10) {
        // return field.imgUrl || ''
        return field.imgUrls?.map(v => v.url)?.join(',')
      } else if ( type == 17 ) {
        return field.videoUrl
      }
    },
  })
)
