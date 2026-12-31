const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      scanType: 3,
      imgUrl: '65/94/b3/e4-537c-49bf-986b-58524af67744.png',
      userData: {}, //用户积分资料
      maxnum: 1,
      isRetun: false,
      searchkey: '', //商户搜索输入内容
      searchdata: [], //商户搜索到的数据
      bonusDataList: [],
      bonusdata: {},
      sumdata: { isshow: false },
      inputsumtext: '',
      timedata: { isshow: false },
      shopNamedata: { isshow: false },
      posIddata: { isshow: false },
      inputposIdtext: '',
      dealdata: { isshow: false },
      inputdealtext: '',
      payTpyedata: { isshow: false },
      objectIndex: 0,
      objectTitle: '',
      payTpeycount: [
        { id: '1', title: '现金' },
        { id: '2', title: '支付宝' },
        { id: '3', title: '微信' },
        { id: '4', title: '银行卡' },
      ], //
      inputpayTpyetext: '',
      add1data: { isshow: false },
      inputadd1text: '',
      add2data: { isshow: false },
      inputadd2text: '',
      bonusImgList: [],
      bounimagelength: '',
      issubmit: false,
      hiddenSearch: true,
      selectShopdata: {},
      inputfocus: false, //input是否自动获取焦点
      time: '',
      payType: '',
      initImgs: [],
      isDealRequired: false, //交易单号是否必填（全局）
      isDealShow: false, //交易单号是否显示（全局）
      dateTimeShow: false,
    },

    //搜索商户
    suggestJS: function(suggestStr) {
      var self = this
      var v = ''
      if (typeof suggestStr != 'undefined' && !common.isNullOrEmpty(suggestStr)) {
        v = decodeURI(suggestStr.trim())
      }

      if (v != '') {
        common.invokeAPI(
          api.ApiRootUrl_User + 'user/GetShopList',
          { MallID: getApp().globalData.mallId, ShopName: v },
          {
            successCallback: function(res) {
              var str = ''
              if (res.m == 1 && res != null && res.d != null && res.d.length > 0) {
                var shopdata = res.d
                for (var i = 0; i < res.d.length; i++) {
                  var data = shopdata[i]
                  var address =
                    (!common.isNullOrEmpty(res.d[i].BlockName) ? res.d[i].BlockName : '') +
                    (!common.isNullOrEmpty(res.d[i].FloorName) ? res.d[i].FloorName + ' ' : '') +
                    ' ' +
                    (!common.isNullOrEmpty(res.d[i].DoorNo) ? res.d[i].DoorNo : '')
                  var id = res.d[i].ID
                  var name = res.d[i].Name
                  var subCategory = res.d[i].SubCommercialTypeName
                  data.address = address
                  data.id = id
                  data.name = name
                  data.subCategory = subCategory
                  shopdata[i] = data
                }
                self.setData({
                  searchdata: shopdata,
                })
              }
            },
          },
        )
      } else {
        self.setData({
          searchdata: [],
        })
      }
    },
    //初始化用户积分资料
    initBonusData: function() {
      let self = this
      common.invokeAPI(
        api.ApiRootUrl_User + 'user/GetMallBonusConfig',
        { MallID: getApp().globalData.mallId },
        {
          successCallback: function(res) {
            if (res.m == 1 && res != null && res.d != null) {
              var alldata = res.d
              if (res.d.IsManyPhoto) {
                self.setData({
                  maxnum: res.d.PhotoNumber,
                })
              }

              if (!common.isNullOrEmpty(res.d.PosTicketBonusBottomDesc)) {
                alldata.PosTicketBonusBottomDesc = res.d.PosTicketBonusBottomDesc
              } else {
                alldata.PosTicketBonusBottomDesc = ''
              }

              if (res.d.PosTicketBonusDataList != null && res.d.PosTicketBonusDataList.length > 0) {
                var bonusDatalist = res.d.PosTicketBonusDataList
                self.setData({
                  bonusDataList: bonusDatalist,
                })
                for (var i = 0; i < res.d.PosTicketBonusDataList.length; i++) {
                  var data = res.d.PosTicketBonusDataList[i]
                  switch (data.Name) {
                    case '消费金额':
                      self.setData({
                        sumdata: { isshow: data.IsShow, name: data.Name, title: data.ShowName, placeTitle: data.IsRequired ? '必填' : '选填' },
                      })
                      break
                    case '消费时间':
                      self.setData({
                        timedata: { isshow: data.IsShow, name: data.Name, title: data.ShowName, placeTitle: data.IsRequired ? '必填' : '选填' },
                      })
                      break
                    case '消费商户':
                      self.setData({
                        shopNamedata: { isshow: data.IsShow, name: data.Name, title: data.ShowName, placeTitle: data.IsRequired ? '必填' : '选填' },
                      })
                      break
                    case 'POS机号':
                      self.setData({
                        posIddata: { isshow: data.IsShow, name: data.Name, title: data.ShowName, placeTitle: data.IsRequired ? '必填' : '选填' },
                      })
                      break
                    case '交易单号':
                      self.setData({
                        dealdata: { isshow: data.IsShow, name: data.Name, title: data.ShowName, placeTitle: data.IsRequired ? '必填' : '选填' },
                        isDealRequired: data.IsRequired,
                        isDealShow: data.IsShow,
                      })
                      break
                    case '支付方式':
                      self.setData({
                        payTpyedata: { isshow: data.IsShow, name: data.Name, title: data.ShowName, placeTitle: data.IsRequired ? '必填' : '选填' },
                      })
                      break
                    case '附加1':
                      self.setData({
                        add1data: { isshow: data.IsShow, name: data.Name, title: data.ShowName, placeTitle: data.IsRequired ? '必填' : '选填' },
                      })

                      break
                    case '附加2':
                      self.setData({
                        add2data: { isshow: data.IsShow, name: data.Name, title: data.ShowName, placeTitle: data.IsRequired ? '必填' : '选填' },
                      })
                      break
                  }
                }
              }
              self.setData({
                bonusdata: alldata,
              })
            }
          },
          errorCallback: function(res) {
            common.showToast(common.errMsg(res.e))
            //ui_ctrl.showError(errMsg(res.e));
          },
        },
      )
    },
    sendpostData: function() {
      let self = this
      self.data.issubmit = true
      var infoData = {
        MallID: getApp().globalData.mallId,
        //PosTicketPhoto: self.info.img,
        ShopID: self.data.selectShopdata.id,
        ShopName: self.data.selectShopdata.name,
        Amount: self.data.inputsumtext,
        TradeTimeStr: self.data.time + ' 00:00:00',
        DeviceID: self.data.inputposIdtext,
        SerialNo: self.data.inputdealtext,
        PosTicketPhotoList: self.data.bonusImgList,
        Additional1: self.data.inputadd1text,
        Additional2: self.data.inputadd2text,
        PayType: self.data.payType,
      }
      common.invokeAPI(api.ApiRootUrl_User + 'user/RegisterPosTicket', infoData, {
        successCallback: function(res) {
          if (res.m == 1) {
            common.goRoutePage(self.domain + 'a/user/' + getApp().globalData.mallId + '/SelfIntegralOK?scanType=' + self.data.scanType)
          } else {
            common.showToast(res.e)
          }
          setTimeout(function() {
            self.data.issubmit = false
          }, 10000)
        },
        errorCallback: function(res) {
          if (res.m == -1) {
            common.showToast(res.e)
          }
          //如果没有会员卡的话，就跳转到开卡页面
          else if (res.m == 403) {
            self.gotoOBC(res.e)
          } else {
            ui_ctrl.showError(errMsg(res.e))
          }
          setTimeout(function() {
            self.data.issubmit = false
          }, 10000)
        },
        //showLoadingFun: function () { }
      })
    },
    //数据提交
    sendData: common.throttle(function() {
      let self = this
      if (!self.data.bonusImgList.length) {
        common.showToast('请上传小票图片')
        return false
      }

      // if (self.data.bonusdata.IsUserInfo == false) {
      //   return true;
      // }
      if (self.data.bonusdata.IsUserInfo && self.data.bonusDataList != null && self.data.bonusDataList.length > 0) {
        for (var i = 0; i < self.data.bonusDataList.length; i++) {
          var data = self.data.bonusDataList[i]
          if (!data.IsRequired || !data.IsShow) {
            continue
          }
          var showName = ''
          switch (data.Name) {
            case '消费金额':
              if (self.data.inputsumtext == '') {
                common.showToast(data.ShowName + '不能为空')
                return false
              } else {
                var fix_amountTest = /(^[1-9]([0-9]+)?(\.[0-9]{1,2})?$)|(^(0){1}$)|(^[0-9]\.[0-9]([0-9])?$)/
                if (fix_amountTest.test(self.data.inputsumtext) == false) {
                  common.showToast('请输入有效的' + data.ShowName)
                  return false
                } else if (self.data.inputsumtext <= 0) {
                  common.showToast(data.ShowName + '必须大于0')
                  return false
                }
              }
              break
            case '消费时间':
              showName = data.ShowName
              if (self.data.time == '') {
                common.showToast(showName + '不能为空')
                return false
              } else if (self.isFutureDate(self.data.time)) {
                common.showToast(showName + '不能为未来日期')
                return false
              }

              break
            case '消费商户':
              showName = data.ShowName
              if (self.data.selectShopdata.name == '' || self.data.selectShopdata.id == '' || self.data.selectShopdata.id == null) {
                common.showToast(showName + '不能为空')
                return false
              }
              break
            case 'POS机号':
              showName = data.ShowName
              if (self.data.inputposIdtext == '') {
                common.showToast(showName + '不能为空')
                return false
              }
              break
            case '交易单号':
              showName = data.ShowName
              if (self.data.inputdealtext == '') {
                common.showToast(showName + '不能为空')
                return false
              }
              break
            case '支付方式':
              showName = data.ShowName
              if (self.data.objectTitle == '') {
                common.showToast(showName + '不能为空')
                return false
              }
              break
            case '附加1':
              showName = data.ShowName
              if (self.data.inputadd1text == '') {
                common.showToast(showName + '不能为空')
                return false
              }
              break
            case '附加2':
              showName = data.ShowName
              if (self.data.inputadd2text == '') {
                common.showToast(showName + '不能为空')
                return false
              }
              break
          }
        }
      }
      if (self.data.issubmit) {
        return
      }

      if (self.data.bonusImgList.length < self.data.maxnum) {
        common.showToast('至少上传' + self.data.maxnum + '张图片')
      } else {
        self.sendpostData()
      }
    }, 1500),
    gotoOBC: function(message) {
      var url = self.domain + 'a/user/' + getApp().globalData.mallId + '/OBC?callbackUrl=' + encodeURIComponent(this.route)
      wx.showModal({
        title: '',
        content: 'message',
        showCancel: true,
        cancelText: '取消',
        confirmText: '去开卡',
        confirmColor: '',
        success: function(res) {
          if (res.confirm) {
            common.goRoutePage(url)
          }
        },
        fail: function(res) {},
        complete: function(res) {},
      })
    },
    showImg(src) {
      var all_src = common.formatImgUrl('sp_mall' + '/' + src, 70, 70, 0)
      var g_src = '//i1.mallcoo.cn/' + 'sp_mall' + '/' + src.replace(/\//g, '')
    },
    showShopWrap: function() {
      this.setData({
        hiddenSearch: true,
      })
    },
    pickerClick: function() {
      wx.hideKeyboard()
      this.setData({
        dateTimeShow: true,
      })
    },
    //需要输入的内容
    inputtext: function(e) {
      let self = this
      var titles = e.currentTarget.dataset.name
      var inputcontent = e.detail.value
      switch (titles) {
        case '消费金额':
          var sum = inputcontent.replace(/[^\d.]/g, '')
          var dotIndex = sum.indexOf('.')
          if (dotIndex > -1) {
            sum = sum.slice(0, dotIndex + 1) + sum.slice(dotIndex + 1).replace(/\./g, '').slice(0, 2)
          }
          self.setData({
            inputsumtext: sum,
          })
          return sum
        case '消费时间':
          break
        case '消费商户':
          break
        case 'POS机号':
          self.setData({
            inputposIdtext: inputcontent,
          })
          break
        case '交易单号':
          self.setData({
            inputdealtext: inputcontent,
          })
          break
        case '支付方式':
          break
        case '附加1':
          self.setData({
            inputadd1text: inputcontent,
          })

          break
        case '附加2':
          self.setData({
            inputadd2text: inputcontent,
          })
          break
      }
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      this.setData({ jifen: getApp().globalData.jifen })

      //消费时间默认当天，且不可为未来日期
      this.setData({ time: this.getTodayStr() })

      if (this.options.PosTicketPhoto) {
        let filePath = this.options.PosTicketPhoto
        let path = common.formatImgUrl(common.img_folder + '/' + filePath, 160, 160, 1, 100, '_raw')
        this.data.bonusImgList = [filePath]
        this.setData({
          initImgs: [
            {
              path,
              filePath,
            },
          ],
        })
      }
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},
    inputSearch: function(e) {
      let self = this
      var msg = e.detail.value
      self.setData({
        searchkey: msg,
      })
      self.suggestJS(msg)
      self.dateCancelClick()
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      this.initBonusData()
    },
    bindPickerChange: function(e) {
      let self = this
      var title = self.data.payTpeycount[e.detail.value].title
      this.setData({
        payType: self.data.payTpeycount[e.detail.value].id,
        objectTitle: title,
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
    //点击按钮，执行图片上传操作
    uploadStatus: function(e) {
      if (e.detail.hasOwnProperty('baseFilePaths')) {
        this.setData({
          bonusImgList: e.detail.baseFilePaths,
        })
      }
    },

    //显示商户搜索
    showShopSearch: function() {
      this.setData({
        hiddenSearch: false,
        inputfocus: true,
        dateTimeShow: false,
      })
    },
    //选择商户名称
    selectShopName: function(e) {
      var shopdata = e.currentTarget.dataset.shopdata
      if (shopdata.IsBonusShop) {
        let bonusDataList = this.data.bonusDataList
        for (var i in bonusDataList) {
          if (bonusDataList[i].Name == '交易单号' && this.data.isDealShow) {
            bonusDataList[i].IsRequired = this.data.isDealRequired ? true : shopdata.IsStrongSerialNumberShop
          }
        }
        this.setData({
          selectShopdata: shopdata,
          hiddenSearch: true,
          inputfocus: false,
          dealdata: {
            isshow: this.data.isDealShow,
            name: this.data.dealdata.name,
            title: this.data.dealdata.title,
            placeTitle: this.data.isDealRequired ? '必填' : shopdata.IsStrongSerialNumberShop ? '必填' : '选填',
          },
          bonusDataList,
        })
      }
    },
    hideSearch() {
      this.setData({
        hiddenSearch: true,
      })
    },
    // 设置选取的时间
    setDataTime: function(e) {
      this.setData({
        time: e.detail.time,
        dateTimeShow: false,
      })
    },
    dateCancelClick() {
      this.setData({
        dateTimeShow: false,
      })
    },
    //获取当天日期字符串 YYYY-MM-DD
    getTodayStr: function() {
      var d = new Date()
      var y = d.getFullYear()
      var m = d.getMonth() + 1
      var day = d.getDate()
      var mm = m < 10 ? '0' + m : m
      var dd = day < 10 ? '0' + day : day
      return y + '-' + mm + '-' + dd
    },
    //判断给定时间字符串是否为未来日期（仅比较年月日）
    isFutureDate: function(timeStr) {
      if (!timeStr) return false
      var d = new Date(timeStr.replace(/-/g, '/'))
      if (isNaN(d.getTime())) return false
      var now = new Date()
      var today = new Date(now.getFullYear(), now.getMonth(), now.getDate())
      var target = new Date(d.getFullYear(), d.getMonth(), d.getDate())
      return target.getTime() > today.getTime()
    },
  }),
)
