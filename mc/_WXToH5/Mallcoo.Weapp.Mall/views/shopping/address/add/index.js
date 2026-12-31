const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')
// import initAreaPicker, { getSelectedAreaData, showAreaPicker } from '../../../../template/AreaPicker/index';

var regionData = []
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      address: '', //"北京北京市西城区", //地址
      userName: '',
      mobile: '',
      inforaddress: '',
      postCode: '', //邮政编码
      regionCode: [], // [110000, 110100, 110102], //地区编码
      isFrequent: true, //默认值
      addrId: '',
      pageTitle: '',
      callbackUrl: '',
      userAddressListUrl: '',
      isShowWxAddress: true,
      btndisable: '',
      showCancel: false, //弹框提示
      defaultRegion: {}, //
      textareaFocus: false,
      isedit: true, //是否显示完善信息提示
      pageType: 0, //0 订单确认页 1 发票地址选择
      textareaFocusCopy: false,
      copyContent: '', //复制黏贴的内容
      copyBtnName: '粘贴并识别地址',
    },
    handleClearCopyContent() {
      this.setData({
        copyContent: '',
        copyBtnName: '粘贴并识别地址',
        textareaFocusCopy: false,
      })
    },
    textareaInput(e) {
      let value = e.detail.value
      this.setData({
        copyContent: value,
      })
      if (!common.isNullOrEmpty(value)) {
        this.setData({
          copyBtnName: '识别',
        })
      } else {
        this.setData({
          copyBtnName: '粘贴并识别地址',
        })
      }
    },
    clearCopyResult() {
      this.setData({
        userName: '',
        mobile: '',
        inforaddress: '',
        postCode: '',
        regionCode: [],
        address: '',
        //[addr.Province, addr.City, addr.District]
        defaultRegion: {
          City: '',
          CityCode: '',
          County: '',
          CountyCode: '',
          Town: '',
          TownCode: '',
          Provice: '',
          ProvinceCode: '',
        },
      })
    },

    handleCopyAddress() {
      let self = this
      if (self.data.copyBtnName === '识别') {
        if (!common.isNullOrEmpty(self.data.copyContent)) {
          self.handleCopyData({ data: self.data.copyContent })
        } else {
          common.showToast('未填写内容，填写后重试！')
        }
      } else {
        wx.getClipboardData({
          success(res) {
            //调用接口解析 如果获取到省市区提示是否黏贴
            self.handleCopyData(res)
          },
          fail(e) {
            common.showToast(e?.e || '黏贴失败，请重试！')
          },
        })
      }
    },
    handleCopyData(res) {
      let self = this
      if (common.isNullOrEmpty(res.data)) {
        common.showToast('黏贴板为空，请重试！')
      } else {
        wx.showLoading('识别中。。。')
        common.invokeAPI(
          api.ApiRootUrl_Shopping + '/Express/ExpressParser?_mid=' + getApp().globalData.mallId,
          { MallID: getApp().globalData.mallId, Address: res.data },
          {
            successCallback: function(resadd) {
              wx.hideLoading()
              self.clearCopyResult()
              if (resadd?.m == 1 && resadd?.d) {
                self.setData({
                  copyContent: res.data,
                })
                let resultAdd = resadd.d
                self.setData({
                  userName: common.isNullOrEmpty(resultAdd.Name) ? '' : resultAdd.Name,
                  mobile: common.isNullOrEmpty(resultAdd.Phone) ? '' : resultAdd.Phone,
                  inforaddress: common.isNullOrEmpty(resultAdd.Address) ? '' : resultAdd.Address,
                })
                if (resultAdd?.Province?.ID > 0) {
                  self.setData({
                    regionCode: [resultAdd?.Province?.ID, resultAdd?.City?.ID, resultAdd?.Area?.ID || 0, resultAdd?.Town?.ID || 0],
                    address: resultAdd?.Province?.Name + (resultAdd?.City?.Name || '') + (resultAdd?.Area?.Name || '') + (resultAdd?.Town?.Name || ''),
                    defaultRegion: {
                      City: resultAdd?.City?.Name || '',
                      CityCode: resultAdd?.City?.ID || '',
                      County: resultAdd?.Area?.Name || '',
                      CountyCode: resultAdd?.Area?.ID || '',
                      Town: resultAdd?.Town?.Name || '',
                      TownCode: resultAdd?.Town?.ID || '',
                      Provice: resultAdd?.Province?.Name,
                      ProvinceCode: resultAdd?.Province?.ID,
                    },
                  })
                }
                self.checkBtn()
              } else {
                common.showToast(resadd?.e || '地址解析失败，请重试！')
              }
            },
            errorCallback: function(err) {
              wx.hideLoading()
              common.showToast(err?.e || '地址解析失败，请重试！')
            },
          }
        )
      }
    },
    toggleTextareaFocus() {
      this.setData({
        textareaFocus: !this.data.textareaFocus,
      })
    },
    textareaToggleFocusCopy(e) {
      this.setData({
        textareaFocusCopy: false,
        // copyContent: e.detail.value
      })
    },
    defaultFinish(e) {
      const self = this
      let detail = e.detail
      self.setData({
        isedit: detail.isFinish,
      })
    },
    getWXAddress() {
      let self = this
      wx.chooseAddress({
        success(res) {
          if (res != null) {
            self.setData({
              // address: res.provinceName + res.cityName + res.countyName,
              userName: res.userName,
              mobile: res.telNumber,
              inforaddress: res.detailInfo,
              postCode: res.postalCode,
            })
            //self.checkBtn();
            self.getRegionCodeFromName([res.provinceName, res.cityName, res.countyName, res.townName], function(regionCodes) {
              res.provinceName = regionCodes.length > 0 && regionCodes[0] ? res.provinceName : ''
              res.cityName = regionCodes.length > 1 && regionCodes[1] ? res.cityName : ''
              res.countyName = regionCodes.length > 2 && regionCodes[2] ? res.countyName : ''
              res.townName = regionCodes.length > 3 && regionCodes[3] ? res.townName : ''

              self.setData({
                defaultRegion: {
                  City: res.cityName,
                  CityCode: regionCodes[1],
                  County: res.countyName,
                  CountyCode: regionCodes[2],
                  Town: res.townName || '',
                  TownCode: regionCodes[3] || '',
                  Provice: res.provinceName,
                  ProvinceCode: regionCodes[0],
                },
                address: res.provinceName + res.cityName + res.countyName + (res.townName || ''),
                regionCode: regionCodes,
              })
              self.checkBtn()
            })
          }
        },
        fail(res) {
          if (res.errMsg.indexOf('cancel') > 0) {
            common.showToast('用户取消')
          } else {
            common.showToast('您已拒绝授权，可删除小程序重新发起授权申请')
          }
        },
      })
    },
    //
    inputname: function(e) {
      let self = this
      var value = e.detail.value
      self.setData({
        userName: value,
      })
      self.checkBtn()
    },
    inputmobile: function(e) {
      let self = this
      var value = e.detail.value
      self.setData({
        mobile: value,
      })
      self.checkBtn()
    },
    inputaddress: function(e) {
      let self = this
      var value = e.detail.value
      self.setData({
        inforaddress: value,
      })
      self.checkBtn()
    },
    inputpostcode: function(e) {
      let self = this
      var value = e.detail.value
      self.setData({
        postCode: value,
      })
      self.checkBtn()
    },
    checkBtn: function() {
      let self = this
      if (
        common.isNullOrEmpty(self.data.userName) ||
        common.isNullOrEmpty(self.data.mobile) ||
        common.isNullOrEmpty(self.data.inforaddress) ||
        common.isNullOrEmpty(self.data.address)
      ) {
        self.setData({
          btndisable: 'disabled',
        })
      } else {
        self.setData({
          btndisable: '',
        })
      }
    },
    submitBtn: function() {
      let self = this
      if (common.isNullOrEmpty(self.data.userName)) {
        common.showToast('请填写收货人')
        return false
      }
      if (!common.isMobile(self.data.mobile)) {
        common.showToast('请填写正确的手机号')
        return false
      }
      if (common.isNullOrEmpty(self.data.address)) {
        common.showToast('请选择省市区')
        return false
      }
      var postData = {
        id: self.data.addrId,
        userName: self.data.userName,
        mobile: self.data.mobile,
        zipcode: self.data.postCode,
        provinceId: self.data.regionCode[0] || 0,
        cityId: self.data.regionCode[1] || 0,
        districtId: self.data.regionCode[2] || 0,
        townId: self.data.regionCode[3] || 0,
        address: self.data.inforaddress,
        isFrequent: self.data.isFrequent,
        mallId: getApp().globalData.mallId,
      }
      if (self.data.addrId > 0) {
        common.invokeAPI(api.ApiRootUrl_Shopping + 'UserInfo/UpdateAddress?_mid=' + getApp().globalData.mallId, postData, {
          successCallback: function(res) {
            common.showToast('修改成功')
            let pagesarr = getCurrentPages()
            if (pagesarr.length > 1) {
              let pages = null
              let pagesindex = pagesarr.findIndex(item => item?.newAddressData)
              pages = pagesarr[pagesindex]
              if (pages?.newAddressData) {
                pages?.newAddressData({
                  addrId: self.data.addrId,
                  pageType: self.data.pageType,
                  Mobile: self.data.mobile,
                  UserName: self.data.userName,
                  Address: self.data.address + self.data.inforaddress,
                })
                if (pages?.getdata) {
                  pages?.getdata()
                }
              }
            }
            wx.navigateBack({
              delta: 2,
            })
            //common.goRoutePage(self.data.userAddressListUrl);
          },
          errorCallback: function(res) {
            common.showToast(res.e)
          },
        })
      } else {
        if (self.data.regionCode[2] <= 0) {
          common.showToast('请选择完整省市区')
          return false
        }
        let postData = {
          mallId: getApp().globalData.mallId,
          id: 0,
          userName: self.data.userName,
          mobile: self.data.mobile,
          zipcode: self.data.postCode,
          provinceId: self.data.regionCode[0],
          cityId: self.data.regionCode[1],
          districtId: self.data.regionCode[2],
          townId: self.data.regionCode[3],
          address: self.data.inforaddress,
          isFrequent: self.data.isFrequent,
        }
        common.invokeAPI(api.ApiRootUrl_Shopping + 'UserInfo/AddAddress?_mid=' + getApp().globalData.mallId, postData, {
          successCallback: function(res) {
            common.showToast('保存成功')
            let pagesarr = getCurrentPages()
            if (pagesarr.length > 1) {
              let pages = null
              let pagesindex = pagesarr.findIndex(item => item?.newAddressData)
              pages = pagesarr[pagesindex]
              if (pages?.newAddressData) {
                pages?.newAddressData({
                  addrId: res.d,
                  pageType: self.data.pageType,
                  Mobile: self.data.mobile,
                  UserName: self.data.userName,
                  Address: self.data.address + self.data.inforaddress,
                })
                wx.navigateBack({
                  delta: pagesarr.length - 1 - pagesindex,
                })
              } else {
                wx.navigateBack({
                  delta: 1,
                })
                if (pages?.getdata) {
                  pages?.getdata()
                }
              }
            } else {
              wx.navigateBack({
                delta: 1,
              })
            }
          },
          errorCallback: function(res) {
            common.showToast('省市区信息有误，请重新选择！')
          },
        })
      }
    },
    tempHandleAddr: function(addr) {
      if (addr.Province == '北京') {
        addr.Province = '北京市'
      }
      if (addr.Province == '天津') {
        addr.Province = '天津市'
      }
      if (addr.Province == '上海') {
        addr.Province = '上海市'
      }
      if (addr.Province == '重庆') {
        addr.Province = '重庆市'
      }
      return addr
    },
    //根据地质id获取用户相关消息
    getdata: function() {
      let self = this
      wx.showLoading({
        title: '',
      })
      common.invokeAPI(
        api.ApiRootUrl_Shopping + 'UserInfo/GetByUidAndId?_mid=' + getApp().globalData.mallId + '&addrId=' + self.data.addrId,
        {},
        {
          successCallback: function(res) {
            wx.hideLoading()
            if (res != null && res.m == 1 && res.d != null) {
              var addr = res.d.addr
              //这边临时处理省级数据
              addr = self.tempHandleAddr(addr)
              var regionCode = []
              regionCode.push(addr.ProvinceID)
              regionCode.push(addr.CityID)
              regionCode.push(addr.DistrictID)
              regionCode.push(addr.TownID)

              self.setData({
                isFrequent: addr.IsFrequent,
                userName: addr.UserName,
                mobile: addr.Mobile,
                inforaddress: addr.Address,
                postCode: addr.ZipCode,
                regionCode: regionCode,
                address: addr.Province + addr.City + addr.District + (addr.Town || ''),
                //[addr.Province, addr.City, addr.District]
                defaultRegion: {
                  City: addr.City,
                  CityCode: regionCode[1],
                  County: addr.District,
                  CountyCode: regionCode[2],
                  Town: addr.Town || '',
                  TownCode: regionCode[3] || '',
                  Provice: addr.Province,
                  ProvinceCode: regionCode[0],
                },
              })
            } else {
              common.goRoutePage(self.data.userAddressListUrl)
            }
          },
          errorCallback: function(res) {
            wx.hideLoading()
          },
        }
      )
    },
    //开关
    switchtap: function() {
      this.setData({
        isFrequent: !this.data.isFrequent,
      })
    },
    /**
     * 点击选择地区
     */
    getSelecedData: function() {
      // this.setData({
      //   showPiker: true
      // })
      this.selectComponent('#addressPickercc').show()
    },
    getAreaData: function(e) {
      let self = this
      var region = e.detail.areaData
      var address = region.Provice + region.City + region.County + region.Town
      this.setData({
        address: address,
        isedit: true,
        regionCode: [region.ProvinceCode, region.CityCode, region.CountyCode, region.TownCode],
      })
      self.checkBtn()
    },
    getRegionData: function(callback) {
      if (regionData.length < 1) {
        common.invokeAPI(
          api.ApiRootUrl_Home + 'Region/GetListV2',
          {},
          {
            successCallback: function(res) {
              regionData = res.d
              console.log('regionData', regionData)
              callback(regionData)
            },
            errorCallback: function(res) {
              common.showToast(typeof res.e == 'undefined' ? '网络异常,请重试' : res.e)
            },
          }
        )
      } else {
        callback(regionData)
      }
    },

    //通过区划名称获取
    getRegionCodeFromName: function(names, callback) {
      var result = []
      this.getRegionData(function(data) {
        for (var province in data) {
          if (data[province].name.substring(0, 2) == names[0].substring(0, 2)) {
            result.push(data[province].code)
            for (var city in data[province].sub) {
              if (data[province].sub[city].name.substring(0, 2) == names[1].substring(0, 2)) {
                result.push(data[province].sub[city].code)
                for (var region in data[province].sub[city].sub) {
                  if (data[province].sub[city].sub[region].name.substring(0, 2) == names[2].substring(0, 2)) {
                    result.push(data[province].sub[city].sub[region].code)
                    for (var town in data[province].sub[city].sub[region].sub) {
                      if (data[province].sub[city].sub[region].sub[town].name.substring(0, 2) == names[2].substring(0, 2)) {
                        result.push(data[province].sub[city].sub[region].sub[town].code)
                      }
                    }
                  }
                }
              }
            }
          }
        }
        callback(result)
      })
    },
    bindRegionChange(e) {
      let self = this
      var region = e.detail.value
      var address = region[0] + region[1] + region[2] + region[3]
      this.setData({
        address: address,
        postCode: e.detail.postcode,
        regionCode: e.detail.code,
      })
      self.checkBtn()
    },
    /**
     * 点击地址选择框的确定按钮
     */
    cfmbtap: function() {
      initAddr = this.data.areaPicker.address
      this.setData({
        initAddr,
        'areaPicker._bottom': '-100%',
        //isDisabled: !this.isNullOrEmptyData()//大致验证数据显示按钮
      })
    },
    /**
     * 点击地址选择框的取消按钮
     */
    canceltap: function() {
      this.setData({
        'areaPicker._bottom': '-100%',
        'areaPicker.address': initAddr,
      })
    },
    //删除
    deleteItem: function() {
      let self = this
      let msgId = self.data.addrId
      if (parseInt(msgId) < 1) {
        common.showToast('数据出错，请重试')
      } else {
        self.setData({
          showCancel: true,
        })
      }
    },
    //删除弹框
    hideRefuseConModal: function(e) {
      let self = this
      if (e.type == 'cancelCallBack') {
        self.setData({
          showCancel: false,
        })
        return
      }
      common.invokeAPI(
        api.ApiRootUrl_Shopping + 'userinfo/DeleteById?_mid=' + getApp().globalData.mallId + '&addrId=' + self.data.addrId,
        {},
        {
          successCallback: function(res) {
            if (res && res.m == 1) {
              //如果删除的是当前已选中过的收货地址，则将当前选中的地址删除
              if (common.getCookie('shoppingAddressID') == self.data.itemID) {
                common.removeCookie('shoppingAddressID')
              }
              common.showToast('删除成功')
              let pagesarr = getCurrentPages()
              if (pagesarr.length > 1) {
                let pages = null
                let pagesindex = pagesarr.findIndex(item => item?.newAddressData)
                pages = pagesarr[pagesindex]
                if (pages?.newAddressData && (pages.data.addrId == self.data.AddrId || pages.data?.invoiceData.AddrId == self.data.addrId)) {
                  pages?.newAddressData({
                    addrId: self.data.pageType == 0 ? self.data.addrId : 0,
                    pageType: self.data.pageType,
                    Mobile: '',
                    UserName: '',
                    Address: '',
                  })
                  wx.navigateBack({
                    delta: pagesarr.length - pagesindex - 1,
                  })
                } else {
                  wx.navigateBack({
                    delta: 1,
                  })
                  if (pages?.getdata) {
                    pages?.getdata()
                  }
                }
              } else {
                wx.navigateBack({
                  delta: 1,
                })
              }
            }
            self.setData({
              showCancel: false,
            })
          },
        }
      )
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      var addrId = options.id
      var pageTitle
      var wxAddress = options.wxAddress
      var callbackUrl = options.callbackUrl
      if (common.isNullOrEmpty(callbackUrl)) {
        callbackUrl = ''
      } else {
        callbackUrl = '?callbackUrl=' + callbackUrl
      }
      if (common.isNullOrEmpty(addrId)) {
        pageTitle = '新增收货地址'
        addrId = ''
        if (!common.isNullOrEmpty(wxAddress)) {
          var res = JSON.parse(wxAddress)
          var self = this
          self.setData({
            userName: res.userName,
            mobile: res.mobile,
            inforaddress: res.address,
            postCode: res.zipcode,
            isFrequent: res.isFrequent,
            isShowWxAddress: false,
          })
          this.getRegionCodeFromName([res.provinceName, res.cityName, res.countyName, res.townName], function(regioncodes) {
            res.provinceName = regioncodes.length > 0 && regioncodes[0] ? res.provinceName : ''
            res.cityName = regioncodes.length > 1 && regioncodes[1] ? res.cityName : ''
            res.countyName = regioncodes.length > 2 && regioncodes[2] ? res.countyName : ''
            res.townName = regioncodes.length > 3 && regioncodes[3] ? res.townName : ''
            self.setData({
              //[res.provinceName, res.cityName, res.countyName]
              address: res.provinceName + res.cityName + res.countyName + (res.townName || ''),
              defaultRegion: {
                City: res.cityName,
                CityCode: regioncodes[1],
                County: res.countyName,
                CountyCode: regioncodes[2],
                Town: res.townName || '',
                TownCode: regioncodes[3] || '',
                Provice: res.provinceName,
                ProvinceCode: regioncodes[0],
              },
              regionCode: regioncodes,
            })
          })
        } else {
          this.setData({
            defaultRegion: {},
            btndisable: 'disabled',
          })
        }
        if (!common.isNullOrEmpty(options.isFrequent)) {
          var isFrequent
          if (options.isFrequent == 'false') {
            isFrequent = false
          }
          if (options.isFrequent == 'true') {
            isFrequent = true
          }
          this.setData({
            isFrequent: isFrequent,
          })
        }
      } else {
        pageTitle = '编辑收货地址'
        this.setData({
          addrId: addrId,
        })
        this.getdata()
      }
      this.setData({
        addrId: addrId,
        pageTitle: pageTitle,
        pageType: common.isNullOrEmpty(options.pageType) ? 0 : options.pageType,
        userAddressListUrl: this.domain + 'a/shopping/' + getApp().globalData.mallId + '/User/UserAddressList' + callbackUrl,
      })
    },
    //监测黏贴
    onShow: function() {},
  })
)
