// views/user/obc/index/index.js
const master = require('../../../../utils/app/master.js')
const api = require('../../../../utils/config/api.js')
const common = require('../../../../utils/common.js')
const siteCommon = require('../../../../utils/config/site.js')
const user_global = require('../../../../utils/userInfo/global.js')
const app = getApp()
import initAreaPicker, { getAreaData, showAreaPicker } from '../../../../extra/template/AreaPicker/index'

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      mobile: '',
      haveBindCardFieldsList: false,
      bindCardFieldsList: {},
      isShowPWD: false,
      btnName: '提交信息',
      btnDisabled: false,
      date: '1985-01-01',
      arrSelector: {
        range: {}, // [{ Gender: [{ id: 1, name: '男' }, { id: 2, name: '女' }] }, { Education: [{ id: 1, name: '1111' }, { id: 2, name: '2222' }] }]
        selectVal: {
          // Gender:1,
          // Education:2
        },
      },
      arrSelectorIndex: 0,
      arrText: {},
      arrDate: {},
      multiSelector: {
        range: {},
        selectVal: {},
      },
      arrRadioBtn: {
        range: {},
        selectVal: {},
      },
      arrCheckBox: {
        range: {},
        selectVal: {},
      },
      arrRegion: {
        range: {},
        selectVal: {},
        customItem: '全部',
      },
      arrPlateNo: {},
      arrPhoto: {
        Photo: {},
      },
      arrMultiDropdown: {
        range: {},
        selectVal: {},
        selectFinal: {},
      },
      settings: '',
      isDisabled: true,
      disabled: 'disabled',
      redirectUrl: '',
      type: '',
      paramBtoA: 1111,
      afterThirdCard: 0,
      // 配置加载状态(默认加载中)
      configLoading: true,
      params: {
        isGoSuccessPage: 1,
        businessSourceID: 0, // 业务来源ID
        businessSourceData: null, // 业务来源自定义数据
      },

      pickIsShow: false,
      pickchoicelist: [], // 下拉选择性别数据
      pickItem: {}, // 下拉选中数据
      datetime: '',
      datePickerValue: ['1985', '01', '01'],
      datePickerIsShow: false,
    },

    textareaCopyTap(e) {
      let id = e.target.id
      let d = this.data.bindCardFieldsList
      for (let i in d) {
        var item = d[i]
        if (item.Type == 2 && item.Name == id) {
          item.Hidden = false
        }
      }
      this.setData({
        bindCardFieldsList: d,
      })
    },
    textareaTap(e) {
      let id = e.target.id
      let d = this.data.bindCardFieldsList
      for (let i in d) {
        var item = d[i]
        if (item.Type == 2 && item.Name == id) {
          item.Hidden = true
        }
      }
      this.setData({
        bindCardFieldsList: d,
      })
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      wx.showLoading({
        title: '加载中',
      })
      console.log(options.redirectUrl || '')
      var redirectUrl = options.redirectUrl || ''
      redirectUrl = decodeURIComponent(redirectUrl)
      var opsdata = common.addParametsForLoginAndOpencard(getCurrentPages(), redirectUrl, options)
      var cookieRedirectUrl = common.getCookie(siteCommon.Cookie_User_Login_BackUrl)
      if (!redirectUrl && !!cookieRedirectUrl) {
        redirectUrl = cookieRedirectUrl
      }

      this.setData({
        redirectUrl: redirectUrl,
        type: options._type || '',
        afterThirdCard: options._afterThirdCard || 0,
        params: {
          businessSourceID: opsdata.ops_id || 0,
          businessSourceData: opsdata.ops_data || '',
          isGoSuccessPage: options.isGoSuccessPage == 0 ? 0 : 1,
        },
      })
      if (this.data.type == 'choosecard') {
        this.setData({
          title: '换卡',
        })
      }
      common.setCookie(siteCommon.Cookie_User_Login_BackUrl, encodeURIComponent(redirectUrl))
      this.checkUserByMobile()
    },

    // 根据手机号查该用户是否存在
    checkUserByMobile: function () {
      var self = this
      var mobile =
        !common.isNullOrEmpty(common.getCookie(siteCommon.Cookie_Mobile)) && common.getCookie(siteCommon.Cookie_Mobile) != 'null'
          ? common.getCookie(siteCommon.Cookie_Mobile)
          : ''
      self.setData({
        mobile: mobile,
      })
      var paramD = {
        MallID: app.globalData.mallId,
        Mobile: mobile,
      }
      common.invokeAPI(api.LiteAppCheckUserByMobileForOBC, paramD, {
        successCallback: function (res) {
          console.log(`LiteAppCheckUserByMobileForOBC: ${res}`)
          self.setData({
            haveBindCardFieldsList: res.d.HaveBindCardFieldsList,
          })
          if (!self.data.type == 'choosecard') {
            // 已是本商场会员，返回上一页
            if (res.d.IsMallCard) {
              common.showToast('您已是会员')
              setTimeout(function () {
                common.goRoutePage(self.data.redirectUrl, 'reLaunch')
              }, 2000)
              return false
            }
            // 跳至选卡页
            console.log('跳转choosecard')
            if (res.d.IsChooseCard) {
              wx.redirectTo({
                url: `/views/user/obc/choosecard_c/choosecard?${self._formatParams()}`,
              })
              return false
            }
          }
          self.bindCardFieldsList()
          self.setData({
            btnDisabled: true,
          })
        },
        errorCallback: function (res) {
          if (res.m == 327) {
            wx.redirectTo({
              url: '/views/user/user/bindmobile/bindmobile?_type=obc',
            })
            return false
          }
          common.showToast(res.e)
        },
      })
    },

    // 展示开卡字段
    bindCardFieldsList: function () {
      var self = this
      common.invokeAPI(
        api.UserGetMallCardSetting,
        {
          MallID: app.globalData.mallId,
        },
        {
          successCallback: function (res) {
            var openCardList
            if (self.data.afterThirdCard == 0 && !!res.d.IsBindCard) {
              wx.redirectTo({
                url: `/views/user/obc/choosecard_c/choosecard?_type=bindCard&${self._formatParams()}`,
              })
              return false
            }
            if (self.data.haveBindCardFieldsList) {
              openCardList = res.d.BindCardFieldsList
            } else {
              openCardList = res.d.RequiredFieldsList
            }
            let hasPwd = res.d.IsHasPwd
            self.setData({
              isShowPWD: hasPwd,
            })
            // 如果开卡字段为空，则直接走下一步流程
            if (!!openCardList && openCardList.length == 0) {
              self.checkMallCard()
              return
            }
            var radioBtnList = []
            var selectorList = []
            var multiSelectorList = []
            var checkBoxList = []
            var dateList = []
            var multiDropdownList = []
            for (let i in openCardList) {
              var item = openCardList[i]
              switch (item.Type) {
                case 2:
                  item.Hidden = true
                  break
                // 单选框RadioBtn
                case 4:
                  radioBtnList.push(JSON.parse(`{"${item.Name}":${JSON.stringify(item.OptionsRelationsCModel)}}`))
                  self.setData({
                    [`arrRadioBtn.selectVal.${item.Name}`]: item.Value,
                  })
                  break
                // 日期控件
                case 6:
                  dateList.push(JSON.parse(`{"${item.Name}":""}`))
                  break
                // 下拉框
                case 7:
                  selectorList.push(JSON.parse(`{"${item.Name}":${JSON.stringify(item.OptionsRelationsCModel)}}`))
                  var arr = selectorList[0].Gender
                  if (arr) {
                    arr.map(bar => {
                      self.data.pickchoicelist.push({ name: bar.Name, ID: bar.ID, Status: bar.Status })
                    })
                  }

                  self.setData({
                    pickchoicelist: self.data.pickchoicelist,
                  })
                  break
                // 多选框
                case 5:
                  multiSelectorList.push(JSON.parse(`{"${item.Name}":${JSON.stringify(item.OptionsRelationsCModel)}}`))
                  break
                // 多选类 checkbox
                case 14:
                  checkBoxList.push(JSON.parse(`{"${item.Name}":${JSON.stringify(item.OptionsRelationsCModel)}}`))
                  break
                // 多级联动下拉框
                case 15:
                  multiDropdownList.push(JSON.parse(`{"${item.Name}":${JSON.stringify(item.OptionsRelationsCModel)}}`))
                  break
                case 16:
                  selectorList.push(JSON.parse(`{"${item.Name}":${JSON.stringify(item.OptionsRelationsCModel)}}`))
                  break
              }
            }
            // 日期 start
            var dateObj = {}
            for (let item of dateList) {
              for (let i in item) {
                dateObj[i] = item[i]
              }
            }
            // 日期 end

            // 下拉框 start
            var selectorObj = {}
            for (let item of selectorList) {
              for (let i in item) {
                selectorObj[i] = item[i]
              }
            }
            // 下拉框 end

            // 多选框 start
            var multiSelector = {}
            for (let item of multiSelectorList) {
              for (let i in item) {
                multiSelector[i] = item[i]
              }
            }
            // 多选框 end

            // 单选类Radio button start
            var radioBtnObj = {}
            for (let item of radioBtnList) {
              for (let i in item) {
                radioBtnObj[i] = item[i]
              }
            }
            // 单选类Radio button end

            // 多选类 checkbox start
            var checkboxObj = {}
            for (let item of checkBoxList) {
              for (let i in item) {
                checkboxObj[i] = item[i]
              }
            }
            // 多选类 checkbox end

            // 多级联动下拉框 start
            var multiDropdownObj = {}
            for (let item of multiDropdownList) {
              for (let i in item) {
                multiDropdownObj[i] = JSON.parse(item[i][0].Name)
              }
            }
            // 多级联动下拉框 end

            self.setData({
              arrDate: dateObj,
              'arrSelector.range': selectorObj,
              'multiSelector.range': multiSelector,
              'arrRadioBtn.range': radioBtnObj,
              'arrCheckBox.range': checkboxObj,
              'arrMultiDropdown.range': multiDropdownObj,
            })
            for (let i in openCardList) {
              var item = openCardList[i]
              switch (item.Type) {
                case 3:
                case 9:
                  if (!common.isNullOrEmpty(item.Value)) {
                    self.setData({
                      [`arrText.${item.Name}`]: item.Value,
                    })
                  }
                  break
                case 4:
                  break
                case 5:
                  var activeValue = common.isNullOrEmpty(item.Value)
                    ? item.IsDefaultValue
                      ? common.isNullOrEmpty(item.DefaultValue)
                        ? ''
                        : item.DefaultValue
                      : ''
                    : item.Value
                  if (!common.isNullOrEmpty(activeValue)) {
                    var idlistmore = activeValue.split(',')
                    for (let j in idlistmore) {
                      self.bindMultiSelectorTap({ currentTarget: { dataset: { boxname: item.Name, id: idlistmore[j] } } })
                    }
                  }
                  break
                case 6:
                  var activeValue = common.isNullOrEmpty(item.Value)
                    ? item.IsDefaultValue
                      ? common.isNullOrEmpty(item.DefaultValue)
                        ? ''
                        : item.DefaultValue
                      : ''
                    : item.Value
                  if (!common.isNullOrEmpty(activeValue)) {
                    self.bindDateChange({ currentTarget: { dataset: { name: item.Name } }, detail: { value: activeValue } })
                  }
                  break
                case 7:
                  var activeValue = common.isNullOrEmpty(item.Value)
                    ? item.IsDefaultValue
                      ? common.isNullOrEmpty(item.DefaultValue)
                        ? ''
                        : item.DefaultValue
                      : ''
                    : item.Value
                  if (!common.isNullOrEmpty(activeValue)) {
                    var value = ''
                    for (let j = 0; j < item.OptionsRelationsCModel.length; j++) {
                      var itemarr = item.OptionsRelationsCModel[j]
                      if (itemarr.ID == activeValue) {
                        value = j
                      }
                    }
                    self.changeSelectorRange({
                      currentTarget: { dataset: { name: item.Name } },
                      detail: { value: common.isNullOrEmpty(value) ? activeValue : value },
                    })
                  }
                  break
                case 10:
                  break
                // 省市区选择
                case 12:
                  var activeValue = common.isNullOrEmpty(item.Value)
                    ? item.IsDefaultValue
                      ? common.isNullOrEmpty(item.DefaultValue)
                        ? ''
                        : item.DefaultValue
                      : ''
                    : item.Value
                  let dataare
                  if (!common.isNullOrEmpty(activeValue) && activeValue.length > 5) {
                    dataare = JSON.parse(String(activeValue))
                    // self.data.areaPicker.address = dataare.Province + " " + dataare.City + " " + dataare.Districts;
                    let districtsID = dataare.DistrictsID ? dataare.DistrictsID : ''
                    self.data.areaPicker.codes = `${dataare.ProvinceID} ${dataare.CityID} ${districtsID}`
                    self.data.areaPicker.selected = [
                      { code: dataare.ProvinceID, name: dataare.Province },
                      { code: dataare.CityID, name: dataare.City },
                      { code: dataare.DistrictsID, name: dataare.Districts },
                    ]
                    self.setData({
                      areaPicker: self.data.areaPicker,
                    })
                  }
                  getAreaData(isAreasWrong => {
                    if (isAreasWrong) {
                      self.setData({
                        'areaPicker.address': '',
                        'areaPicker.codes': '',
                        'areaPicker.selected': '',
                      })
                    } else {
                      if (dataare) {
                        let districts = dataare.Districts ? dataare.Districts : ''
                        self.setData({
                          'areaPicker.address': `${dataare.Province} ${dataare.City} ${districts}`,
                        })
                      }
                    }
                  })
                  break
                case 14:
                  var activeValue = common.isNullOrEmpty(item.Value)
                    ? item.IsDefaultValue
                      ? common.isNullOrEmpty(item.DefaultValue)
                        ? ''
                        : item.DefaultValue
                      : ''
                    : item.Value
                  if (!common.isNullOrEmpty(activeValue)) {
                    var idlistmore = activeValue.split(',')
                    for (let j in idlistmore) {
                      self.bindCheckboxTap({ currentTarget: { dataset: { boxname: item.Name, id: idlistmore[j] } } })
                    }
                  }
                  break
                case 15:
                  var activeValue = common.isNullOrEmpty(item.Value)
                    ? item.IsDefaultValue
                      ? common.isNullOrEmpty(item.DefaultValue)
                        ? ''
                        : item.DefaultValue
                      : ''
                    : item.Value
                  if (!common.isNullOrEmpty(activeValue) && activeValue.length > 5) {
                    var strvalue = String(activeValue)
                    try {
                      let dataare = JSON.parse(String(activeValue))
                      var diss = common.isNullOrEmpty(dataare.Districts) ? '' : dataare.Districts
                      var address = `${dataare.Province} ${dataare.City} ${diss}`
                      var disid = dataare.Districts
                      var selected = []
                      if (common.isNullOrEmpty(disid)) {
                        selected = [
                          { code: dataare.ProvinceID, name: dataare.Province },
                          { code: dataare.CityID, name: dataare.City },
                        ]
                      } else {
                        selected = [
                          { code: dataare.ProvinceID, name: dataare.Province },
                          { code: dataare.CityID, name: dataare.City },
                          { code: dataare.DistrictsID, name: diss },
                        ]
                      }

                      self.confirmMultiDropdownPicker({ currentTarget: { dataset: { name: item.Name } }, detail: { address: address, selected: selected } })
                    } catch (e) { }
                  }
                  break
                case 16:
                  item.PlaceHolder1 = `请选择证件类型${item.IsMust ? '(必填)' : ''}`
                  if (!common.isNullOrEmpty(item.Value) && item.Value.length >= 2) {
                    var value = ''
                    var valAll = item.Value.split(',')
                    if (valAll.length > 1) {
                      var selectVal = valAll[0]
                      for (let j = 0; j < item.OptionsRelationsCModel.length; j++) {
                        var itemarr = item.OptionsRelationsCModel[j]
                        if (itemarr.ID == selectVal) {
                          value = j
                        }
                      }
                      self.setData({
                        [`arrText.${item.Name}`]: valAll[1],
                      })
                      self.changeSelectorRange({
                        currentTarget: { dataset: { name: item.Name } },
                        detail: { value: common.isNullOrEmpty(value) ? '-1' : value },
                      })
                    }
                  }
                  break
              }
            }

            // let hasPwd = res.d.HaveAppPassword
            self.setData({
              configLoading: false,
              disabled: false,
              bindCardFieldsList: openCardList,
              isShowPWD: hasPwd,
              btnName: hasPwd ? '下一步' : '提交',
            })
            wx.hideLoading()
          },
          errorCallback: function (res) {
            if (res.m == 325 || res.m == 324) {
              var openCardList
              if (self.data.afterThirdCard == 0 && !!res.d.IsBindCard) {
                wx.redirectTo({
                  url: `/views/user/obc/choosecard_c/choosecard?_type=bindCard&${self._formatParams()}`,
                })
                return false
              }
              if (self.data.haveBindCardFieldsList) {
                openCardList = res.d.BindCardFieldsList
                if (self.data.isOPC == 1) {
                  openCardList = res.d.RequiredFieldsList
                }
                // //如果开卡字段为空，则直接走下一步流程
                // if (!!openCardList && openCardList.length == 0) {
                //   let hasPwd = res.d.IsHasPwd
                //   self.setData({
                //     isShowPWD: hasPwd,
                //   })
                //   self.checkMallCard()
                //   return;
                // }
              } else {
                openCardList = res.d.RequiredFieldsList
              }
              let hasPwd = res.d.IsHasPwd
              self.setData({
                isShowPWD: hasPwd,
              })
              // 如果开卡字段为空，则直接走下一步流程
              if (!!openCardList && openCardList.length == 0) {
                self.checkMallCard()
                return
              }
              var radioBtnList = []
              var selectorList = []
              var multiSelectorList = []
              var checkBoxList = []
              var dateList = []
              var multiDropdownList = []
              for (let i in openCardList) {
                var item = openCardList[i]
                switch (item.Type) {
                  case 2:
                    item.Hidden = true
                    break
                  // 单选框RadioBtn
                  case 4:
                    var activeValue = common.isNullOrEmpty(item.Value)
                      ? item.IsDefaultValue
                        ? common.isNullOrEmpty(item.DefaultValue)
                          ? ''
                          : item.DefaultValue
                        : ''
                      : item.Value
                    self.setData({
                      [`arrRadioBtn.selectVal.${item.Name}`]: activeValue,
                    })
                    radioBtnList.push(JSON.parse(`{"${item.Name}":${JSON.stringify(item.OptionsRelationsCModel)}}`))
                    break
                  // 日期控件
                  case 6:
                    dateList.push(JSON.parse(`{"${item.Name}":""}`))
                    break
                  // 下拉框
                  case 7:
                    selectorList.push(JSON.parse(`{"${item.Name}":${JSON.stringify(item.OptionsRelationsCModel)}}`))
                    break
                  // 多选框
                  case 5:
                    multiSelectorList.push(JSON.parse(`{"${item.Name}":${JSON.stringify(item.OptionsRelationsCModel)}}`))
                    break
                  // 省市区选择
                  case 12:
                    // var activeValue = common.isNullOrEmpty(item.Value) ? (item.IsDefaultValue ? (common.isNullOrEmpty(item.DefaultValue) ? '' : item.DefaultValue) : '') : item.Value;
                    // if (!common.isNullOrEmpty(activeValue) && activeValue.length > 5) {
                    //   var strvalue = String(activeValue);
                    //   var dataare = JSON.parse(String(activeValue));
                    //   self.data.areaPicker.address = dataare.Province + " " + dataare.City + " " + dataare.Districts;
                    //   self.data.areaPicker.selected = [{ code: dataare.ProvinceID, name: dataare.Province }, { code: dataare.CityID, name: dataare.City }, { code: dataare.DistrictsID, name: dataare.Districts }];
                    //   self.setData({
                    //     areaPicker: self.data.areaPicker
                    //   })
                    // }
                    break
                  // 多选类 checkbox
                  case 14:
                    checkBoxList.push(JSON.parse(`{"${item.Name}":${JSON.stringify(item.OptionsRelationsCModel)}}`))
                    break
                  // 多级联动下拉框
                  case 15:
                    multiDropdownList.push(JSON.parse(`{"${item.Name}":${JSON.stringify(item.OptionsRelationsCModel)}}`))
                    break
                  case 16:
                    selectorList.push(JSON.parse(`{"${item.Name}":${JSON.stringify(item.OptionsRelationsCModel)}}`))
                    break
                }
              }
              // 日期 start
              var dateObj = {}
              for (let item of dateList) {
                for (let i in item) {
                  dateObj[i] = item[i]
                }
              }
              // 日期 end

              // 下拉框 start
              var selectorObj = {}
              for (let item of selectorList) {
                for (let i in item) {
                  selectorObj[i] = item[i]
                }
              }
              // 下拉框 end

              // 多选框 start
              var multiSelector = {}
              for (let item of multiSelectorList) {
                for (let i in item) {
                  multiSelector[i] = item[i]
                }
              }
              // 多选框 end

              // 单选类Radio button start
              var radioBtnObj = {}
              for (let item of radioBtnList) {
                for (let i in item) {
                  radioBtnObj[i] = item[i]
                }
              }
              // 单选类Radio button end

              // 多选类 checkbox start
              var checkboxObj = {}
              for (let item of checkBoxList) {
                for (let i in item) {
                  checkboxObj[i] = item[i]
                }
              }
              // 多选类 checkbox end

              // 多级联动下拉框 start
              var multiDropdownObj = {}
              for (let item of multiDropdownList) {
                for (let i in item) {
                  multiDropdownObj[i] = JSON.parse(item[i][0].Name)
                }
              }
              // 多级联动下拉框 end

              self.setData({
                arrDate: dateObj,
                'arrSelector.range': selectorObj,
                'multiSelector.range': multiSelector,
                'arrRadioBtn.range': radioBtnObj,
                'arrCheckBox.range': checkboxObj,
                'arrMultiDropdown.range': multiDropdownObj,
              })
              for (let i in openCardList) {
                var item = openCardList[i]
                switch (item.Type) {
                  case 3:
                  case 9:
                    if (!common.isNullOrEmpty(item.Value)) {
                      self.setData({
                        [`arrText.${item.Name}`]: item.Value,
                      })
                    }
                    break
                  case 4:
                    break
                  case 5:
                    var activeValue = common.isNullOrEmpty(item.Value)
                      ? item.IsDefaultValue
                        ? common.isNullOrEmpty(item.DefaultValue)
                          ? ''
                          : item.DefaultValue
                        : ''
                      : item.Value
                    if (!common.isNullOrEmpty(activeValue)) {
                      var idlistmore = activeValue.split(',')
                      for (let j in idlistmore) {
                        self.bindMultiSelectorTap({ currentTarget: { dataset: { boxname: item.Name, id: idlistmore[j] } } })
                      }
                    }
                    break
                  case 6:
                    var activeValue = common.isNullOrEmpty(item.Value)
                      ? item.IsDefaultValue
                        ? common.isNullOrEmpty(item.DefaultValue)
                          ? ''
                          : item.DefaultValue
                        : ''
                      : item.Value
                    if (!common.isNullOrEmpty(activeValue)) {
                      self.bindDateChange({ currentTarget: { dataset: { name: item.Name } }, detail: { value: activeValue } })
                    }
                    break
                  case 7:
                    var activeValue = common.isNullOrEmpty(item.Value)
                      ? item.IsDefaultValue
                        ? common.isNullOrEmpty(item.DefaultValue)
                          ? ''
                          : item.DefaultValue
                        : ''
                      : item.Value
                    if (!common.isNullOrEmpty(activeValue)) {
                      var value = ''
                      for (let j = 0; j < item.OptionsRelationsCModel.length; j++) {
                        var itemarr = item.OptionsRelationsCModel[j]
                        if (itemarr.ID == activeValue) {
                          value = j
                        }
                      }
                      self.changeSelectorRange({
                        currentTarget: { dataset: { name: item.Name } },
                        detail: { value: common.isNullOrEmpty(value) ? activeValue : value },
                      })
                    }
                    break
                  case 10:
                    if (!common.isNullOrEmpty(item.Value)) {
                      var idlistmore = item.Value.split(','),
                        imgUrl = common.formatImgUrl(idlistmore[0], 160, 160, 1, 100, 'png')
                      self.setData({
                        imagearr: [imgUrl],
                        imgPath: [idlistmore[0].replace('sp_mall/', '')],
                      })
                    }
                    break
                  // 省市区选择
                  case 12:
                    var activeValue = common.isNullOrEmpty(item.Value)
                      ? item.IsDefaultValue
                        ? common.isNullOrEmpty(item.DefaultValue)
                          ? ''
                          : item.DefaultValue
                        : ''
                      : item.Value
                    let dataare
                    if (!common.isNullOrEmpty(activeValue) && activeValue.length > 5) {
                      dataare = JSON.parse(String(activeValue))
                      let districtsID = dataare.DistrictsID ? dataare.DistrictsID : ''
                      // self.data.areaPicker.address = dataare.Province + " " + dataare.City + " " + dataare.Districts;
                      self.data.areaPicker.codes = `${dataare.ProvinceID} ${dataare.CityID} ${districtsID}`
                      self.data.areaPicker.selected = [
                        { code: dataare.ProvinceID, name: dataare.Province },
                        { code: dataare.CityID, name: dataare.City },
                        { code: dataare.DistrictsID, name: dataare.Districts },
                      ]
                      self.setData({
                        areaPicker: self.data.areaPicker,
                      })
                    }
                    getAreaData(isAreasWrong => {
                      if (isAreasWrong) {
                        self.setData({
                          'areaPicker.address': '',
                          'areaPicker.codes': '',
                          'areaPicker.selected': '',
                        })
                      } else {
                        if (dataare) {
                          let districts = dataare.Districts ? dataare.Districts : ''
                          self.setData({
                            'areaPicker.address': `${dataare.Province} ${dataare.City} ${districts}`,
                          })
                        }
                      }
                    })
                    break
                  case 14:
                    var activeValue = common.isNullOrEmpty(item.Value)
                      ? item.IsDefaultValue
                        ? common.isNullOrEmpty(item.DefaultValue)
                          ? ''
                          : item.DefaultValue
                        : ''
                      : item.Value
                    if (!common.isNullOrEmpty(activeValue)) {
                      var idlistmore = activeValue.split(',')
                      for (let j in idlistmore) {
                        self.bindCheckboxTap({ currentTarget: { dataset: { boxname: item.Name, id: idlistmore[j] } } })
                      }
                    }
                    break
                  case 15:
                    var activeValue = common.isNullOrEmpty(item.Value)
                      ? item.IsDefaultValue
                        ? common.isNullOrEmpty(item.DefaultValue)
                          ? ''
                          : item.DefaultValue
                        : ''
                      : item.Value
                    if (!common.isNullOrEmpty(activeValue) && activeValue.length > 5) {
                      var strvalue = String(activeValue)
                      try {
                        let dataare = JSON.parse(String(activeValue))
                        var diss = common.isNullOrEmpty(dataare.Districts) ? '' : dataare.Districts
                        var address = `${dataare.Province} ${dataare.City} ${diss}`
                        var dissID = common.isNullOrEmpty(dataare.DistrictsID) ? '' : dataare.DistrictsID
                        var codes = `${dataare.ProvinceID} ${dataare.CityID} ${dissID}`
                        var disid = dataare.Districts
                        var selected = []
                        if (common.isNullOrEmpty(disid)) {
                          selected = [
                            { code: dataare.ProvinceID, name: dataare.Province },
                            { code: dataare.CityID, name: dataare.City },
                          ]
                        } else {
                          selected = [
                            { code: dataare.ProvinceID, name: dataare.Province },
                            { code: dataare.CityID, name: dataare.City },
                            { code: dataare.DistrictsID, name: diss },
                          ]
                        }

                        self.confirmMultiDropdownPicker({
                          currentTarget: { dataset: { name: item.Name } },
                          detail: { address: address, selected: selected, codes: codes },
                        })
                      } catch (e) { }
                    }
                    break
                  case 16:
                    item.PlaceHolder1 = `请选择证件类型${item.IsMust ? '(必填)' : ''}`
                    if (!common.isNullOrEmpty(item.Value) && item.Value.length >= 2) {
                      var value = ''
                      var valAll = item.Value.split(',')
                      if (valAll.length > 1) {
                        var selectVal = valAll[0]
                        for (let j = 0; j < item.OptionsRelationsCModel.length; j++) {
                          var itemarr = item.OptionsRelationsCModel[j]
                          if (itemarr.ID == selectVal) {
                            value = j
                          }
                        }
                        self.setData({
                          [`arrText.${item.Name}`]: valAll[1],
                        })
                        self.changeSelectorRange({
                          currentTarget: { dataset: { name: item.Name } },
                          detail: { value: common.isNullOrEmpty(value) ? '-1' : value },
                        })
                      }
                    }
                    break
                }
              }

              // let hasPwd = res.d.HaveAppPassword
              self.setData({
                configLoading: false,
                disabled: false,
                bindCardFieldsList: openCardList,
                isShowPWD: hasPwd,
                btnName: hasPwd ? '下一步' : '提交',
              })
              wx.hideLoading()
            }
          },
        }
      )
    },

    // 下拉选择
    pickTap(e) {
      const self = this
      self.changePickView(!self.data.pickIsShow)
    },
    changePickView(isShow) {
      if (this.data.isPickNow) {
        return
      }
      this.data.isPickNow = true
      this.setData({
        pickIsShow: isShow,
      })
      this.data.isPickNow = false
    },
    // 取消
    clCB(e) {
      this.changePickView(false)
    },
    // 确认
    cfCB(e) {
      var self = this
      const pickItem = e.detail.pickItem,
        indexVal = e.detail.indexVal
      self.changePickView(false)
      self.data.pickItem.pickIndex = indexVal
      self.data.pickItem.pickName = pickItem.name
      self.data.arrSelector.selectVal.Gender = indexVal
      self.setData({
        pickItem: self.data.pickItem,
        arrSelector: self.data.arrSelector,
      })
    },
    // 时间选择
    showDatePicker: function (e) {
      // this.data.datePicker.show(this);
      this.setData({
        datePickerIsShow: true,
      })
    },

    datePickerOnSureClick: function (e) {
      var time = `${e.detail.value[0]}-${e.detail.value[1]}-${e.detail.value[2]}`
      this.data.arrDate.Birthday = time
      this.setData({
        datetime: time,
        datePickerValue: e.detail.value,
        datePickerIsShow: false,
        arrDate: this.data.arrDate,
      })
    },

    datePickerOnCancelClick: function (event) {
      console.log('datePickerOnCancelClick')
      console.log(event)
      this.setData({
        datePickerIsShow: false,
      })
    },

    // 绑定多级下拉框的选项值
    bindMultiDropdownRange: function (e) {
      let id = e.currentTarget.dataset.id
      this.selectComponent(`#${id}`).showMultiDropDown()
    },

    // 多级下拉框选中值
    confirmMultiDropdownPicker: function (e) {
      if (!e) {
        return false
      }
      let name = e.currentTarget.dataset.name
      this.setData({
        [`arrMultiDropdown.selectVal.${name}.address`]: e.detail.address,
        [`arrMultiDropdown.selectVal.${name}.codes`]: e.detail.codes,
        [`arrMultiDropdown.selectVal.${name}.selected`]: e.detail.selected,
      })
    },

    // 绑定下拉框的选项值
    bindSelectorRange: function (e) {
      console.log(e)
      var self = this
      self.setData({
        arrSelectorIndex: 1,
      })
    },

    // 多选类
    bindMultiSelectorTap: function (e) {
      var self = this
      var target = e.currentTarget.dataset.boxname

      var dataList = self.data.multiSelector.range[target]
      let idList = self.data.multiSelector.selectVal[target] || []
      var resArr = []
      for (let item of dataList) {
        if (item.ID == e.currentTarget.dataset.id) {
          if (item.Status == 0) {
            item.Status = 1
            idList.push(item.ID)
            idList = [...new Set(idList)]
          } else {
            item.Status = 0
            if (idList.indexOf(item.ID) >= 0) {
              idList.splice(idList.indexOf(item.ID), 1)
            }
          }
        }
        resArr.push(item)
        console.log(idList)
      }
      self.setData({
        [`multiSelector.range.${target}`]: resArr,
        [`multiSelector.selectVal.${target}`]: idList,
      })
    },

    // 修改下拉框选值
    changeSelectorRange: function (e) {
      var self = this
      let tarName = e.currentTarget.dataset.name

      self.setData({
        [`arrSelector.selectVal.${tarName}`]: e.detail.value,
      })
    },
    tapkeybord: function (e) {
      var self = this
      let keybordid = e.currentTarget.id
      self.data.bindCardFieldsList.forEach((item, index) => {
        let platekeyBoardid = `platekeyBoard${index}`
        if (item.Type == 13 && !!self.selectComponent(`#${platekeyBoardid}`)) {
          if (!common.isNullOrEmpty(keybordid) && keybordid == platekeyBoardid) {
            return
          }
          self.selectComponent(`#${platekeyBoardid}`).hidePanel_N()
        }
      })
    },
    pickerinput: function () {
      wx.hideKeyboard()
      let self = this
      self.data.bindCardFieldsList.forEach((item, index) => {
        let platekeyBoardid = `platekeyBoard${index}`
        if (item.Type == 13 && !!self.selectComponent(`#${platekeyBoardid}`)) {
          self.selectComponent(`#${platekeyBoardid}`).hidePanel_N()
        }
      })
    },
    // 获取输入框焦点
    inputFocus: function (e) {
      var self = this
      self.data.bindCardFieldsList.forEach((item, index) => {
        let platekeyBoardid = `platekeyBoard${index}`
        if (item.Type == 13 && !!self.selectComponent(`#${platekeyBoardid}`)) {
          self.selectComponent(`#${platekeyBoardid}`).hidePanel_N()
        }
      })
    },
    // 单行文本
    bindText: function (e) {
      var self = this
      let tarName = e.currentTarget.id
      self.setData({
        [`arrText.${tarName}`]: e.detail.value,
      })
    },

    // 日期控件
    bindDateChange: function (e) {
      var self = this

      let tarName = e.currentTarget.dataset.name
      this.setData({
        [`arrDate.${tarName}`]: e.detail.value,
      })
    },

    // 车牌号
    _tapEvent: function (e) {
      let tarName = e.currentTarget.dataset.name
      let plateNo = e.detail.plateNo
      this.setData({
        [`arrPlateNo.${tarName}`]: plateNo,
      })
    },

    // 单选类 radio button
    bindRadioBtnTap: function (e) {
      var self = this
      var target = e.currentTarget.dataset.boxname
      var multiIDs = []
      var dataList = self.data.arrRadioBtn.range[target]

      var resArr = []
      for (let item of dataList) {
        if (item.ID == e.currentTarget.dataset.id) {
          let idList = []
          if (item.Status == 0) {
            item.Status = 1
            idList.push(item.ID)
            idList = [...new Set(idList)]
          } else {
            item.Status = 0
            if (idList.indexOf(item.ID) >= 0) {
              idList.splice(idList.indexOf(item.ID), 1)
            }
          }

          self.setData({
            [`arrRadioBtn.selectVal.${target}`]: idList,
          })
        }
        resArr.push(item)
      }
      self.setData({
        [`arrRadioBtn.range.${target}`]: resArr,
      })
    },

    // 多选类 checkbox
    bindCheckboxTap: function (e) {
      var self = this
      var target = e.currentTarget.dataset.boxname
      var multiIDs = []

      var dataList = self.data.arrCheckBox.range[target]
      let idList = []

      for (let item of dataList) {
        if (item.Status == 1) {
          idList.push(item.ID)
        }
      }

      var resArr = []
      for (let item of dataList) {
        if (item.ID == e.currentTarget.dataset.id) {
          if (item.Status == 0) {
            item.Status = 1
            idList.push(item.ID)
            idList = [...new Set(idList)]
          } else {
            item.Status = 0
            if (idList.indexOf(item.ID) >= 0) {
              idList.splice(idList.indexOf(item.ID), 1)
            }
          }
        }
        resArr.push(item)
      }
      self.setData({
        [`arrCheckBox.selectVal.${target}`]: idList,
        [`arrCheckBox.range.${target}`]: resArr,
      })
    },

    // 省市区
    hideAreaPicker: function (evet) {
      console.log(evet)
      if (evet.target.id == 'provincialAreas') {
        return
      }
      if (evet.target.id == 'multiDropdown') {
        return
      }
      this.cfmbtap()
      this.confirmMultiDropdownPicker()
    },

    // 注册即开卡，验证卡信息
    checkMallCard: function () {
      var self = this
      // 判断是否是绑卡字段
      if (self.data.haveBindCardFieldsList) {
        let paramD = {
          MallID: app.globalData.mallId,
          Mobile: self.data.mobile,
          BindSearchType: 1,
        }
        common.invokeAPI(api.UserGetThirdCardList, paramD, {
          successCallback: function (res) {
            var cardList = res.d.ThirdCardList
            self.setData({
              disabled: false,
            })
            if (res.d.OVList && cardList) {
              wx.navigateTo({
                url: `/views/user/obc/choosecard_c/choosecard?${self._formatParams()}`,
              })
              return false
            } else {
              self.setData({
                haveBindCardFieldsList: false,
              })
              self.bindCardFieldsList()
              self.setData({
                disabled: false,
              })
              return false
            }
          },
        })
      } else {
        var settings = self.data.settings
        if (!common.isNullOrEmpty(settings) && !settings) {
          return false
        }

        var url = api.UserCheckMallCard

        var postData = {
          MallID: app.globalData.mallId,
          Mobile: self.data.mobile,
          mcSetting: settings,
        }
        common.invokeAPI(url, postData, {
          successCallback: function (res) {
            // 如果需要设置密码
            console.log(`isShowPWD = ${self.data.isShowPWD}`)
            console.log(`!!isShowPWD = ${!!self.data.isShowPWD}`)
            if (self.data.isShowPWD) {
              self.setData({
                disabled: false,
              })
              common.setCookie(siteCommon.Cookie_User_OBC_Settings, settings)
              wx.redirectTo({
                url: `/views/user/obc/password/password?${self._formatParams()}`,
              })
              return false
            } else {
              console.log('self.openOrBindCard(settings) ')
              self.openOrBindCard(settings)
            }
          },
          errorCallback: function (res) {
            self.setData({
              disabled: false,
            })
            common.showToast(res.e)
          },
        })
      }
    },

    // 开卡 绑卡
    openOrBindCard: function (settings) {
      var self = this
      var url = api.UserOpenOrBindCard
      var postData = {
        MallID: app.globalData.mallId,
        Mobile: common.getCookie(siteCommon.Cookie_Mobile),
        mcSetting: settings,
        SNSType: 8,
        DataSource: 11,
        InvitedUID: common.getCookie(siteCommon.Cookie_InviterID),
        UnionID: common.getCookie(siteCommon.Cookie_MiniProgramUnionIDName),
        BusinessSourceID: self.data.params.businessSourceID,
        BusinessSourceData: self.data.params.businessSourceData,
        OauthID: common.getWxOpenId(),
        MiniOpenID: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName),
      }

      common.invokeAPI(url, postData, {
        successCallback: function (res) {
          common.setCookie(siteCommon.Cookie_TokenName, `${res.d.Token},${res.d.ProjectType}`)
          common.setCookie(siteCommon.Cookie_UidName, res.d.UID)
          user_global.setStepList(siteCommon.Cookie_User_OBC_Steps, 'openorbindcard')
          self.setData({
            disabled: false,
          })
          // 跳过成功页，直接返回
          if (self.data.params.isGoSuccessPage == 0) {
            common.goRoutePage(self.data.redirectUrl, 'reLaunch')
            return
          }
          wx.navigateTo({
            url: '/views/user/obc/success/success',
          })
        },
        errorCallback: function (res) {
          self.setData({
            disabled: false,
          })
          if (res.m == 307) {
            common.showToast('已是本商场会员')
            common.goRoutePage(self.data.redirectUrl, 'reLaunch')
          } else {
            common.showToast(res.e)
          }
        },
      })
    },

    // 上传图片和删除图片时判断提交按钮状态，以及留言状态
    uploadStatus: function (e) {
      var tarName = e.currentTarget.dataset.name
      if (e.detail.hasOwnProperty('folderFilePaths')) {
        let value = e.detail.folderFilePaths.length ? e.detail.folderFilePaths.join(',') : ''
        this.setData({
          [`arrPhoto.Photo.${tarName}`]: value,
        })
      }
    },
    /**
     * 点击地址选择框的确定按钮
     */
    cfmbtap: function () {
      this.data.areaPicker._bottom = '-100%'
      this.setData({
        areaPicker: this.data.areaPicker,
      })
    },
    /**
     * 点击地址选择框的取消按钮
     */
    canceltap: function () {
      this.setData({
        'areaPicker._bottom': '-100%',
      })
    },
    /**
     * 点击选择地区
     */
    getSelecedData: function (e) {
      var tarName = e.currentTarget.dataset.name
      if (this.data.areaPicker._bottom == '0px') {
        return
      }
      showAreaPicker({
        defaultValue: this.data.areaPicker.address,
      })
      this.data.areaPicker._bottom = '0px'
      this.setData({
        areaPicker: this.data.areaPicker,
      })
    },

    submitBtn() {
      // 配置未加载完成
      if (this.data.configLoading) {
        return
      }

      this.setData({
        disabled: 'disabled',
      })

      this.submitData()
    },

    submitData: function () {
      var self = this
      var cardFieldsList = self.data.bindCardFieldsList
      var arrText = self.data.arrText
      var arrDate = self.data.arrDate
      var arrSelector = self.data.arrSelector
      var arrSelectorVal = self.data.arrSelector.selectVal
      var arrPhoto = self.data.arrPhoto
      var arrPlateNo = self.data.arrPlateNo
      var arrRadioBtn = self.data.arrRadioBtn.selectVal
      var arrMultiSelector = self.data.multiSelector.selectVal
      var arrCheckbox = self.data.arrCheckBox.selectVal

      var settings = '{'
      for (let item of cardFieldsList) {
        var val = ''
        if (item.IsMust) {
          switch (item.Type) {
            case 1:
            case 2:
            case 3:
            // 数字
            case 9:
              val = arrText[item.Name]
              if (!val) {
                self.setData({
                  disabled: false,
                })
                common.showToast(`请输入${item.Desc}`)
                return false
              }
              break
            // 单选类 radiobutton
            case 4:
              val = arrRadioBtn[item.Name]
              if (common.isNullOrEmpty(val)) {
                self.setData({
                  disabled: false,
                })
                common.showToast(`请选择${item.Desc}`)
                return false
              }
              break
            // 日期
            case 6:
              val = arrDate[item.Name]
              if (!val) {
                self.setData({
                  disabled: false,
                })
                common.showToast(`请输入${item.Desc}`)
                return false
              }
              break
            // 单选类 Dropdownbox下拉框
            case 7:
              // val = arrSelectorVal[item.Name];
              var arrSel = arrSelector.range[item.Name]
              for (let i in arrSel) {
                if (i == arrSelectorVal[item.Name]) {
                  val = arrSel[i].ID
                }
              }
              if (!val) {
                self.setData({
                  disabled: false,
                })
                common.showToast(`请选择${item.Desc}`)
                return false
              }
              break
            // 图片
            case 10:
              val = arrPhoto.Photo[item.Name]
              if (!val) {
                self.setData({
                  disabled: false,
                })
                common.showToast(`请选择${item.Desc}`)
                return false
              }
              break
            // 省市区
            case 12:
              var arrRegionArea = self.data.areaPicker.selected
              if (!arrRegionArea) {
                self.setData({
                  disabled: false,
                })
                common.showToast(`请选择${item.Desc}`)
                return false
              }
              var strArea = '{'
              for (let i in arrRegionArea) {
                if (i == 0) {
                  strArea += `"ProvinceID":${arrRegionArea[i].code},`
                } else if (i == 1) {
                  strArea += `"CityID":${arrRegionArea[i].code},`
                } else if (i == 2) {
                  strArea += `"DistrictsID":${arrRegionArea[i].code},`
                }
              }
              for (let i in arrRegionArea) {
                if (i == 0) {
                  strArea += `"Province":"${arrRegionArea[i].name}",`
                } else if (i == 1) {
                  strArea += `"City":"${arrRegionArea[i].name}",`
                } else if (i == 2) {
                  strArea += `"Districts":"${arrRegionArea[i].name}",`
                }
              }
              strArea = strArea.substring(0, strArea.lastIndexOf(','))
              strArea += '}'
              this.setData({
                [`arrRegion.selectVal.${item.Name}`]: strArea,
              })
              val = strArea
              break
            // 车牌号
            case 13:
              val = arrPlateNo[item.Name]
              if (common.isNullOrEmpty(val) || (val && val.length < 7)) {
                self.setData({
                  disabled: false,
                })
                common.showToast(`请输入${item.Desc}`)
                return false
              }
              break
            case 5:
              val = arrMultiSelector[item.Name]
              if (common.isNullOrEmpty(val)) {
                self.setData({
                  disabled: false,
                })
                common.showToast(`请选择${item.Desc}`)
                return false
              }
              break
            case 14:
              val = arrCheckbox[item.Name]
              if (common.isNullOrEmpty(val)) {
                self.setData({
                  disabled: false,
                })
                common.showToast(`请选择${item.Desc}`)
                return false
              }
              break
            // 多级联动下拉框
            case 15:
              var multiDropdownList = self.data.arrMultiDropdown.selectVal
              if (multiDropdownList == null || !multiDropdownList.hasOwnProperty(item.Name)) {
                self.setData({
                  disabled: false,
                })
                common.showToast(`请选择${item.Desc}`)
                return false
              }
              for (let key in multiDropdownList) {
                if (key == item.Name) {
                  var arrRegionArea = multiDropdownList[key].selected
                  if (!arrRegionArea) {
                    self.setData({
                      disabled: false,
                    })
                    common.showToast(`请选择${item.Desc}`)
                    return false
                  }
                  var strArea = '{'
                  for (let i in arrRegionArea) {
                    if (i == 0) {
                      strArea += `"ProvinceID":${arrRegionArea[i].code},`
                    } else if (i == 1) {
                      strArea += `"CityID":${arrRegionArea[i].code},`
                    } else if (i == 2) {
                      strArea += `"DistrictsID":${arrRegionArea[i].code},`
                    }
                  }
                  for (let i in arrRegionArea) {
                    if (i == 0) {
                      strArea += `"Province":"${arrRegionArea[i].name}",`
                    } else if (i == 1) {
                      strArea += `"City":"${arrRegionArea[i].name}",`
                    } else if (i == 2) {
                      strArea += `"Districts":"${arrRegionArea[i].name}",`
                    }
                  }
                  strArea = strArea.substring(0, strArea.lastIndexOf(','))
                  strArea += '}'
                  this.setData({
                    [`arrMultiDropdown.selectFinal.${item.Name}`]: strArea,
                  })
                  val = strArea
                }
                console.log(key, multiDropdownList[key])
              }
              break
            case 16:
              var arrSel = arrSelector.range[item.Name]
              for (let i in arrSel) {
                if (i == arrSelectorVal[item.Name]) {
                  val = arrSel[i].ID
                }
              }
              if (common.isNullOrEmpty(val)) {
                self.setData({
                  disabled: false,
                })
                common.showToast('请选择证件类型')
                return false
                break
              }
              var val1 = arrText[item.Name]
              if (common.isNullOrEmpty(val1)) {
                self.setData({
                  disabled: false,
                })
                common.showToast(`请输入${item.Desc}`)
                return false
                break
              }
              val = `${val},${val1}`
              break
          }
        } else {
          switch (item.Type) {
            case 1:
            case 2:
            case 3:
            // 数字
            case 9:
              val = arrText[item.Name] || ''
              break
            // 单选类 radiobutton
            case 4:
              val = arrRadioBtn[item.Name] || ''
              break
            // 日期
            case 6:
              val = arrDate[item.Name] || ''
              break
            // 单选类 Dropdownbox下拉框
            case 7:
              // val = arrSelectorVal[item.Name] || '';
              var arrSel = arrSelector.range[item.Name]
              for (let i in arrSel) {
                if (i == arrSelectorVal[item.Name]) {
                  val = arrSel[i].ID
                }
              }
              break
            // 图片
            case 10:
              val = arrPhoto.Photo[item.Name] || ''
              break
            // 省市区
            case 12:
              var arrRegionArea = this.data.areaPicker.selected
              var strArea = '{'
              for (let i in arrRegionArea) {
                if (i == 0) {
                  strArea += `"ProvinceID":${arrRegionArea[i].code},"Province":"${arrRegionArea[i].name}",`
                } else if (i == 1) {
                  strArea += `"CityID":${arrRegionArea[i].code},"City":"${arrRegionArea[i].name}",`
                } else if (i == 2) {
                  strArea += `"DistrictsID":${arrRegionArea[i].code},"Districts":"${arrRegionArea[i].name}",`
                }
              }

              strArea = strArea.substring(0, strArea.lastIndexOf(','))
              strArea += '}'
              this.setData({
                [`arrRegion.selectVal.${item.Name}`]: strArea,
              })
              val = strArea
              break
            // 车牌号
            case 13:
              val = arrPlateNo[item.Name] || ''
              break
            case 5:
              val = arrMultiSelector[item.Name] || ''
              break
            case 14:
              val = arrCheckbox[item.Name] || ''
              break
            // 多级联动下拉框
            case 15:
              var multiDropdownList = self.data.arrMultiDropdown.selectVal
              for (let key in multiDropdownList) {
                if (key == item.Name) {
                  var arrRegionArea = multiDropdownList[key].selected
                  var strArea = '{'
                  for (let i in arrRegionArea) {
                    if (i == 0) {
                      strArea += `"ProvinceID":${arrRegionArea[i].code},"Province":"${arrRegionArea[i].name}",`
                    } else if (i == 1) {
                      strArea += `"CityID":${arrRegionArea[i].code},"City":"${arrRegionArea[i].name}",`
                    } else if (i == 2) {
                      strArea += `"DistrictsID":${arrRegionArea[i].code},"Districts":"${arrRegionArea[i].name}",`
                    }
                  }

                  strArea = strArea.substring(0, strArea.lastIndexOf(','))
                  strArea += '}'
                  this.setData({
                    [`arrMultiDropdown.selectFinal.${item.Name}`]: strArea,
                  })
                  val = strArea
                }
              }

              break
            case 16:
              var arrSel = arrSelector.range[item.Name]
              for (let i in arrSel) {
                if (i == arrSelectorVal[item.Name]) {
                  val = arrSel[i].ID
                  // selectIDName = arrSel[i].Name
                }
              }
              var val1 = arrText[item.Name]
              if (common.isNullOrEmpty(val1)) {
                val1 = ''
              }
              val = `${val},${val1}`
              break
          }
        }

        switch (item.Type) {
          case 1:
          case 2:
          case 3:
          case 9:
            val = arrText[item.Name] || ''
            if (!val && common.isSpecialChars(val)) {
              self.setData({
                disabled: false,
              })
              common.showToast(`不能输入含有特殊字符的${item.Desc}`)
              return false
            }
            break
        }

        if (!(item.MaxLength == 0 && item.MinLength == 0)) {
          if (!common.isNullOrEmpty(val)) {
            val += ''
            if (item.Type == 10 || item.Type == 4 || item.Type == 5 || item.Type == 7 || item.Type == 14 || item.Type == 15) {
            } else if (val.length >= item.MinLength && val.length <= item.MaxLength) {
            } else {
              self.setData({
                disabled: false,
              })
              common.showToast(`${item.Desc}的指定长度为${item.MinLength}至${item.MaxLength}`)
              return false
              break
            }
          }
        }

        switch (item.OpenMallCardField) {
          // 如果是邮箱，判断邮箱的正确性
          case 9:
            if (val && !common.isEmail(val)) {
              self.setData({
                disabled: false,
              })
              common.showToast('您的电子邮件格式不正确')
              return false
            }
            break
          // 判断 身份证 的正确性
          case 3:
            if (!common.isNullOrEmpty(val)) {
              if (common.isCardNo(val)) {
              } else {
                if (val.length == 8 && !common.isCardNoForHK(val)) {
                  self.setData({
                    disabled: false,
                  })
                  common.showToast('您的身份证格式不正确')
                  return false
                  break
                }
                if (val.length != 8) {
                  self.setData({
                    disabled: false,
                  })
                  common.showToast('您的身份证格式不正确')
                  return false
                  break
                }
              }
            }
            break
          case 48:
            if (!common.isNullOrEmpty(val)) {
              var cType
              var cTValue = arrText[item.Name]
              var arrSel = arrSelector.range[item.Name]
              for (let i in arrSel) {
                if (i == arrSelectorVal[item.Name]) {
                  cType = arrSel[i].ID
                }
              }
              if (item.IsMust || !common.isNullOrEmpty(cTValue)) {
                if (cType == '1') {
                  if (common.isCardNo(cTValue)) {
                  } else {
                    if (cTValue.length == 8 && !common.isCardNoForHK(cTValue)) {
                      self.setData({
                        disabled: false,
                      })
                      common.showToast('您的身份证格式不正确')
                      return false
                      break
                    }
                    if (!(cTValue.length == 8 || cTValue.length == 10)) {
                      self.setData({
                        disabled: false,
                      })
                      common.showToast('您的身份证格式不正确')
                      return false
                      break
                    }
                  }
                } else if (cType == '2' && !common.isOfficerCard(cTValue)) {
                  self.setData({
                    disabled: false,
                  })
                  common.showToast('您的军官证格式不正确')
                  return false
                  break
                } else if (cType == '3' && !common.isPassPortCard(cTValue)) {
                  self.setData({
                    disabled: false,
                  })
                  common.showToast('您的护照格式不正确')
                  return false
                  break
                } else if (cType == '4' && !common.isHKMacaoCard(cTValue)) {
                  self.setData({
                    disabled: false,
                  })
                  common.showToast('您的港澳居民通行证格式不正确')
                  return false
                  break
                } else if (cType == '5' && !common.isTaiwanCard(cTValue)) {
                  self.setData({
                    disabled: false,
                  })
                  common.showToast('您的台湾居民通行证格式不正确')
                  return false
                  break
                }
              }
            }
            break
        }

        // 单选类 radio button

        var each = ''
        switch (item.Type) {
          case 12:
          case 15:
            each = `"${item.Name}":'${val}',`
            break
          case 5:
          case 14:
            if (item.Name.indexOf('Remark') == 0) {
              each = `"${item.Name}":'${val}',`
            } else {
              each = `"${item.Name}List":'${val}',`
            }
            break
          case 16:
            var cType
            var cTValue = arrText[item.Name]
            var arrSel = arrSelector.range[item.Name]
            for (let i in arrSel) {
              if (i == arrSelectorVal[item.Name]) {
                cType = arrSel[i].ID
              }
            }

            if (!common.isNullOrEmpty(cType)) {
              each = `"CredentialsType":"${cType}",`
            }

            if (!common.isNullOrEmpty(cTValue)) {
              each += `"Credentials":"${cTValue}",`
            }
            break
          default:
            each = `"${item.Name}":"${val}",`
            break
        }
        settings += each
        console.log(item)
      }
      settings = settings.lastIndexOf(',') > -1 ? `${settings.substring(0, settings.lastIndexOf(','))}}` : '{ }'

      self.setData({
        settings: settings,
      })
      console.log(settings)
      common.setCookie(siteCommon.Cookie_User_OBC_BindCard_Settings, settings)
      if (self.data.type == 'choosecard') {
        wx.redirectTo({
          url: `/views/user/obc/choosecard_c/choosecard?_type=choosecarded&${self._formatParams()}`,
        })
        return
      }
      self.checkMallCard()
    },
    _formatParams() {
      const { businessSourceID, businessSourceData, isGoSuccessPage } = this.data.params
      let params = {
        redirectUrl: this.data.redirectUrl,
        isGoSuccessPage,
      }
      if (businessSourceID != 0) {
        params._ops_id = businessSourceID
      }
      if (!common.isNullOrEmpty(businessSourceData)) {
        params._ops_data = businessSourceData
      }
      return common.objToQueryString(params)
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {
      var self = this
      setTimeout(function () { }, 800)
    },
    getFields() {
      wx.createSelectorQuery()
        .selectAll('#selector_Gender')
        .fields(
          {
            dataset: true,
            size: true,
            scrollOffset: true,
            properties: ['scrollX', 'scrollY'],
            computedStyle: ['margin', 'backgroundColor'],
            context: true,
          },
          function (res) {
            res.dataset // 节点的dataset
            res.width // 节点的宽度
            res.height // 节点的高度
            res.scrollLeft // 节点的水平滚动位置
            res.scrollTop // 节点的竖直滚动位置
            res.scrollX // 节点 scroll-x 属性的当前值
            res.scrollY // 节点 scroll-y 属性的当前值
            // 此处返回指定要返回的样式名
            res.margin
            res.backgroundColor
            res.context // 节点对应的 Context 对象
          }
        )
        .exec()
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      initAreaPicker({
        //   //hideDistrict: true, // 是否隐藏区县选择栏，默认显示
      })
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () { },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () { },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () { },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () { },
  })
)
