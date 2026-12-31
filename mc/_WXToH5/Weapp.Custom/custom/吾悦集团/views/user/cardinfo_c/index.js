const master = require('../../../utils/app/master.js')
const api = require('../../../utils/config/api.js')
const common = require('../../../utils/common.js')
const route = require('../../../utils/route/route.js')
const siteCommon = require('../../../utils/config/site.js')
// const user_global = require('../../../utils/userInfo/global.js')
// const app = getApp()
import initAreaPicker, { showAreaPicker } from '../../../template/AreaPicker/index'
const commonApis = require('../../../extra/apis/common')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      requireCount: 0, // 必填项个数
      requireFinishedInfo: {}, // 必填项填了的信息
      requireFinishedCount: 0,
      isShowHolePage: false,
      // 总奖励分数
      totalIntegral: '',
      gotIntegralContent: {},
      gotIntegral: 0,
      topConfigInfo: {},
      windowHeight: getApp().globalData.windowHeight,
      mobile: '',
      mallCardID: '',
      haveBindCardFieldsList: false,
      bindCardFieldsList: {},
      isShowPWD: false,
      btnName: '提交',
      defaultPlateNo: '',
      btnDisabled: false,
      date: '1985-01-01',
      arrSelector: {
        range: {},
        selectVal: {},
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
      disabled: false,
      redirectUrl: '',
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
      this.inputBlur(e)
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
    onLoad: function(options) {
      /* 获取topImage */
      this.getTopImageConfig()

      wx.showLoading({
        title: '加载中',
      })
      console.log(options.redirectUrl || '')
      var redirectUrl = options.redirectUrl || ''
      redirectUrl = decodeURIComponent(redirectUrl)
      var cookieRedirectUrl = common.getCookie(siteCommon.Cookie_User_Login_BackUrl)
      if (!redirectUrl && !!cookieRedirectUrl) {
        redirectUrl = cookieRedirectUrl
      }
      this.setData({
        redirectUrl: redirectUrl,
      })
      common.setCookie(siteCommon.Cookie_User_Login_BackUrl, redirectUrl)

      this.checkUserByMobile()
    },
    getTopImageConfig() {
      commonApis
        .getMallExtentionConfig({
          ConfigKey: 'cardinfoCTopImage',
        })
        .then(res => {
          if (res.d && res.m === 1) {
            const { ConfigValue } = res.d
            const config = JSON.parse(ConfigValue)
            this.setData({
              topConfigInfo: {
                ...config,
                img: common.formatImgUrl(config.img, null, null, null, null, 'png'),
              },
            })
          }
        })
    },
    //获取修改资料字段
    checkUserByMobile: function() {
      var self = this
      var mobile =
        !common.isNullOrEmpty(common.getCookie(siteCommon.Cookie_Mobile)) && common.getCookie(siteCommon.Cookie_Mobile) != 'null'
          ? common.getCookie(siteCommon.Cookie_Mobile)
          : ''
      self.setData({
        mobile: mobile,
      })

      self.bindCardFieldsList()
      self.setData({
        btnDisabled: true,
      })
    },
    //展示开卡字段
    bindCardFieldsList: function() {
      var self = this
      common.invokeAPI(
        api.UserGetMallMemberCardSetting,
        {
          MallID: getApp().globalData.mallId,
          SNSType: 0, //应用平台类型（微信、支付宝、Web、Android、IOS）3 微信 6 支付宝 其他0
        },
        {
          successCallback: res => {
            var openCardList = res.d.RequiredFieldsList?.map(n => {
              n.Icon = common.formatImgUrl(n.Icon, null, null, null, null, '_row')
              return n
            })

            // 判断资料是否填写完整 设置积分
            // eslint-disable-next-line no-unused-vars
            let cardIsFinished = true
            const integralInfo = {
              totalIntegral: 0,
              gotIntegral: 0,
            }
            // eslint-disable-next-line no-unused-vars
            let requireCount = 0
            const requireFinishedInfo = {}
            const gotIntegralContent = {}
            for (let i = 0; i < openCardList.length; i++) {
              const item = openCardList[i]
              if (item.IsMust) {
                requireCount++
                requireFinishedInfo[item.Name] = item.Value
              }
              if (!item.Value && item.IsMust) {
                cardIsFinished = false
              }

              // 考虑到safaris不支持逆向后行断言因此通过match+ replace的方式去处理
              const integralMatched = item?.PlaceHolder?.match(/\d+积分/)
              if (integralMatched) {
                const point = Number(integralMatched[0].replace('积分', ''))
                if (point) {
                  if (item.Value) {
                    integralInfo.gotIntegral += point
                    gotIntegralContent[item.Name] = point
                  }
                  integralInfo.totalIntegral += point
                }
              }
            }
            this.data.gotIntegralContent = gotIntegralContent
            this.data.requireFinishedInfo = requireFinishedInfo

            self.setData({
              mallCardID: res.d.MallCardID,
              ...integralInfo,
              gotIntegralContent,
              requireCount,
              requireFinishedCount: this.calcRequireFinishedCount(),
            })
            /* 完善了资料去别的页面有callbackUrl */
            if (this.options.callbackUrl && cardIsFinished) {
              route.goRoutePage(decodeURIComponent(this.options.callbackUrl), 'redirectTo')
              return
            } else {
              this.setData({
                isShowHolePage: true,
              })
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
                case 1:
                  self.setData({
                    ['arrText.' + item.Name]: item.Value,
                  })
                  break
                case 2:
                  let Hidden = item.name + 'Hidden'
                  item.Hidden = true
                  self.setData({
                    ['arrText.' + item.Name]: item.Value,
                  })
                  break
                //单选框RadioBtn
                case 4:
                  var activeValue = common.isNullOrEmpty(item.Value)
                    ? item.IsDefaultValue
                      ? common.isNullOrEmpty(item.DefaultValue)
                        ? ''
                        : item.DefaultValue
                      : ''
                    : item.Value
                  self.setData({
                    ['arrRadioBtn.selectVal.' + item.Name]: activeValue,
                  })
                  radioBtnList.push(JSON.parse('{"' + item.Name + '":' + JSON.stringify(item.OptionsRelationsCModel) + '}'))
                  break

                //日期控件
                case 6:
                  dateList.push(JSON.parse('{"' + item.Name + '":""}'))
                  break
                //下拉框
                case 7:
                  selectorList.push(JSON.parse('{"' + item.Name + '":' + JSON.stringify(item.OptionsRelationsCModel) + '}'))
                  break
                //多选框
                case 5:
                  multiSelectorList.push(JSON.parse('{"' + item.Name + '":' + JSON.stringify(item.OptionsRelationsCModel) + '}'))
                  break
                //省市区选择
                case 12:
                  // var dataare = JSON.parse(item.Value);
                  // self.data.areaPicker.address = dataare.Province + " " + dataare.City + " " + dataare.Districts;
                  // eslint-disable-next-line max-len
                  // self.data.areaPicker.selected = [{ code: dataare.ProvinceID, name: dataare.Province }, { code: dataare.CityID, name: dataare.City }, { code: dataare.DistrictsID, name: dataare.Districts }];
                  // self.setData({
                  // 	areaPicker:self.data.areaPicker
                  // })
                  // showAreaPicker({
                  // 	defaultValue: self.data.areaPicker.address
                  // });
                  break
                //多选类 checkbox
                case 13:
                  self.setData({
                    ['arrPlateNo.' + item.Name]: item.Value,
                    defaultPlateNo: item.Value,
                  })
                  break
                case 14:
                  checkBoxList.push(JSON.parse('{"' + item.Name + '":' + JSON.stringify(item.OptionsRelationsCModel) + '}'))
                  break
                //多级联动下拉框
                case 15:
                  multiDropdownList.push(JSON.parse('{"' + item.Name + '":' + JSON.stringify(item.OptionsRelationsCModel) + '}'))
                  break
                case 16:
                  item.PlaceHolder1 = `请选择证件类型${item.IsMust ? '(必填)' : ''}`
                  selectorList.push(JSON.parse('{"' + item.Name + '":' + JSON.stringify(item.OptionsRelationsCModel) + '}'))
                  break
              }
            }
            //日期 start
            var dateObj = {}
            for (var item of dateList) {
              for (var i in item) {
                dateObj[i] = item[i]
              }
            }
            //日期 end

            //下拉框 start
            var selectorObj = {}
            for (var item of selectorList) {
              for (var i in item) {
                selectorObj[i] = item[i]
              }
            }
            //下拉框 end

            //多选框 start
            var multiSelector = {}
            for (let item of multiSelectorList) {
              for (var i in item) {
                multiSelector[i] = item[i]
              }
            }
            //多选框 end

            //单选类Radio button start
            var radioBtnObj = {}
            for (var item of radioBtnList) {
              for (var i in item) {
                radioBtnObj[i] = item[i]
              }
            }
            //单选类Radio button end

            //多选类 checkbox start
            var checkboxObj = {}
            for (var item of checkBoxList) {
              for (var i in item) {
                checkboxObj[i] = item[i]
              }
            }
            //多选类 checkbox end
            //多级联动下拉框 start
            var multiDropdownObj = {}
            for (var item of multiDropdownList) {
              for (var i in item) {
                multiDropdownObj[i] = JSON.parse(item[i][0].Name)
              }
            }

            self.setData({
              arrDate: dateObj,
              ['arrSelector.range']: selectorObj,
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
                      ['arrText.' + item.Name]: item.Value,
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
                    for (var j in idlistmore) {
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
                    for (var j = 0; j < item.OptionsRelationsCModel.length; j++) {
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
                      imgUrl = common.formatImgUrl(idlistmore[0], 160, 160, 1, 100, '_raw')
                    item.initImgs = [
                      {
                        path: imgUrl,
                        filePath: idlistmore[0].replace('sp_mall/', ''),
                      },
                    ]
                    self.setData({
                      ['arrPhoto.Photo.' + item.Name]: item.Value,
                    })
                  }
                  break
                //省市区选择
                case 12:
                  var activeValue = common.isNullOrEmpty(item.Value)
                    ? item.IsDefaultValue
                      ? common.isNullOrEmpty(item.DefaultValue)
                        ? ''
                        : item.DefaultValue
                      : ''
                    : item.Value
                  if (!common.isNullOrEmpty(activeValue) && activeValue.length > 5) {
                    var strvalue = String(activeValue)
                    var dataare = JSON.parse(String(activeValue))
                    self.data.areaPicker.address = dataare.Province + ' ' + dataare.City + ' ' + dataare.Districts
                    self.data.areaPicker.selected = [
                      { code: dataare.ProvinceID, name: dataare.Province },
                      { code: dataare.CityID, name: dataare.City },
                      { code: dataare.DistrictsID, name: dataare.Districts },
                    ]
                    self.setData({
                      areaPicker: self.data.areaPicker,
                    })
                  }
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
                    for (var j in idlistmore) {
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
                      var dataare = JSON.parse(String(activeValue))
                      var diss = common.isNullOrEmpty(dataare.Districts) ? '' : dataare.Districts
                      var address = dataare.Province + ' ' + dataare.City + ' ' + diss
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
                    } catch (e) {}
                  }
                  break
                case 16:
                  if (!common.isNullOrEmpty(item.Value) && item.Value.length >= 2) {
                    var value = ''
                    var valAll = item.Value.split(',')
                    if (valAll.length > 1) {
                      var selectVal = valAll[0]
                      for (var j = 0; j < item.OptionsRelationsCModel.length; j++) {
                        var itemarr = item.OptionsRelationsCModel[j]
                        if (itemarr.ID == selectVal) {
                          value = j
                        }
                      }
                      self.setData({
                        ['arrText.' + item.Name]: valAll[1],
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

            let hasPwd = res.d.HaveAppPassword
            self.setData({
              bindCardFieldsList: openCardList,
              isShowPWD: hasPwd,
              btnName: '提交',
            })
            wx.hideLoading()
          },
        },
      )
    },
    //绑定多级下拉框的选项值
    bindMultiDropdownRange: function(e) {
      // wx.hideKeyboard();
      var ismodify = e.currentTarget.dataset.isdisable
      if (ismodify) {
        return
      }
      let id = e.currentTarget.dataset.id
      this.selectComponent('#' + id).showMultiDropDown()
    },
    //多级下拉框选中值
    confirmMultiDropdownPicker: function(e) {
      // wx.hideKeyboard();
      if (!e) {
        return false
      }

      let name = e.currentTarget.dataset.name
      this.setData({
        ['arrMultiDropdown.selectVal.' + name + '.address']: e.detail.address,
        ['arrMultiDropdown.selectVal.' + name + '.selected']: e.detail.selected,
      })
    },

    //绑定下拉框的选项值
    bindSelectorRange: function(e) {
      console.log(e)
      var self = this
      var targetName = e.currentTarget.dataset.name
      for (let i in self.data.arrSelector.range) {
      }
      self.setData({
        arrSelectorIndex: 1,
      })
      console.log(arr)

      // let tarName = e.target.id;
      // var res=[];
      // let strR ='[';
      // for(let i in arr){
      //   console.log(arr[i].Name)
      //   res.push(arr[i]);
      //   strR =strR+ '{ "id": '+i+', "'+tarName+'":"'+arr[i].Name+'"},';
      //   //res.push(e.target.id+':'+arr[i].Name)
      // }
      // strR=strR.substr(0,strR.lastIndexOf(','));
      // strR = strR+']';
      // console.log(strR);
      // let jsonR = JSON.parse(strR);
      // console.log(jsonR)
      // self.setData({
      //   'arrSelector.range': jsonR
      // });
    },

    //多选类
    bindMultiSelectorTap: function(e) {
      var self = this
      // wx.hideKeyboard();
      var ismodify = e.currentTarget.dataset.isdisable
      if (ismodify) {
        return
      }
      var target = e.currentTarget.dataset.boxname
      // user_global.setStepList(siteCommon.Cookie_User_OBC_MultiSelector, e.currentTarget.dataset.id);
      // let idList = common.getCookie(siteCommon.Cookie_User_OBC_MultiSelector);
      // e.currentTarget.dataset.val=idList;

      // console.log(e.currentTarget.dataset.val)

      var multiIDs = []

      var dataList = self.data.multiSelector.range[target]
      let idList = self.data.multiSelector.selectVal[target] || []
      // let idList = [];

      // for (let item of dataList) {
      // 	if (item.Status == 1) {
      // 		idList.push(item.ID);
      // 	}
      // }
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
        ['multiSelector.range.' + target]: resArr,
        ['multiSelector.selectVal.' + target]: idList,
      })
    },
    tapkeybord: function(e) {
      var self = this
      let keybordid = e ? e.currentTarget.id : ''
      self.data.bindCardFieldsList.forEach((item, index) => {
        let platekeyBoardid = 'platekeyBoard' + index
        if (item.Type == 13 && !!self.selectComponent(`#${platekeyBoardid}`)) {
          if (!common.isNullOrEmpty(keybordid) && keybordid == platekeyBoardid) {
            return
          }
          self.selectComponent(`#${platekeyBoardid}`).hidePanel_N()
        }
      })
    },
    pickerinput: function(e) {
      wx.hideKeyboard()
      let self = this
      let platekey = e ? e.currentTarget.id : ''
      self.data.bindCardFieldsList.forEach((item, index) => {
        let platekeyBoardid = 'platekeyBoard' + index
        if (item.Type == 13 && !!self.selectComponent(`#${platekeyBoardid}`)) {
          self.selectComponent(`#${platekeyBoardid}`).hidePanel_N()
        }
      })
    },
    //修改下拉框选值
    changeSelectorRange: function(e) {
      var self = this
      // wx.hideKeyboard();
      var ismodify = e.currentTarget.dataset.isdisable
      if (ismodify) {
        return
      }
      let tarName = e.currentTarget.dataset.name
      var value = e.detail.value
      // var optionsData = e.currentTarget.dataset.optionsrelationsdata;
      // var value = optionsData[indexvalue].ID;
      self.setData({
        ['arrSelector.selectVal.' + tarName]: value,
      })
      this.calcGotIntegral(e, value)
    },
    //获取输入框焦点
    inputBlur(e) {
      const { index } = e.target.dataset
      console.log('index', index)
      this.setData({
        [`bindCardFieldsList[${index}].isFocus`]: false,
      })
    },
    inputFocus: function(e) {
      const { index } = e.target.dataset
      this.setData({
        [`bindCardFieldsList[${index}].isFocus`]: true,
      })
      var self = this
      self.data.bindCardFieldsList.forEach((item, index) => {
        let platekeyBoardid = 'platekeyBoard' + index
        if (item.Type == 13 && !!self.selectComponent(`#${platekeyBoardid}`)) {
          self.selectComponent(`#${platekeyBoardid}`).hidePanel_N()
        }
      })
    },
    // 计算必填项填了个个数
    calcRequireFinishedCount() {
      const { requireFinishedInfo } = this.data
      return Object.keys(requireFinishedInfo).reduce((res, n) => res + Number(!!(requireFinishedInfo[n] || requireFinishedInfo[n] === 0)), 0)
    },
    /**
     * @describe:
     * @user: holmes
     * @date: 2021/9/18
     * @params:
     * @return: 计算获取到的积分
     */
    calcGotIntegral(e, value) {
      const { item } = e.currentTarget.dataset
      if (!item) {
        return
      }
      const currentValue = value
      const integralMatched = item?.PlaceHolder?.match(/\d+积分/)
      const { requireFinishedInfo } = this.data
      if (item.IsMust) {
        requireFinishedInfo[item.Name] = currentValue || currentValue === 0
        this.setData({
          requireFinishedCount: this.calcRequireFinishedCount(),
        })
      }

      if (integralMatched) {
        this.data.gotIntegralContent = {
          ...this.data.gotIntegralContent,
          [item.Name]: currentValue || currentValue === 0 ? +integralMatched[0].replace('积分', '') : 0,
        }
        const { gotIntegralContent } = this.data
        this.setData({
          gotIntegral: Object.keys(gotIntegralContent).reduce((res, n) => res + gotIntegralContent[n], 0),
        })
      }
    },
    //单行文本
    bindText: function(e) {
      let self = this
      let tarName = e.currentTarget.id
      self.setData({
        ['arrText.' + tarName]: e.detail.value,
      })
      this.calcGotIntegral(e, e.detail.value)
    },

    //日期控件
    bindDateChange: function(e) {
      var self = this
      // wx.hideKeyboard();
      let tarName = e.currentTarget.dataset.name
      this.setData({
        ['arrDate.' + tarName]: e.detail.value,
      })
      this.calcGotIntegral(e, e.detail.value)
    },

    //车牌号
    _tapEvent: function(e) {
      wx.hideKeyboard()
      let tarName = e.currentTarget.dataset.name
      let plateNo = e.detail.plateNo
      this.setData({
        ['arrPlateNo.' + tarName]: plateNo,
      })
    },

    //单选类 radio button
    bindRadioBtnTap: function(e) {
      var self = this
      wx.hideKeyboard()
      var target = e.currentTarget.dataset.boxname
      var multiIDs = []
      var ismodify = e.currentTarget.dataset.isdisable
      if (ismodify) {
        return
      }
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
            ['arrRadioBtn.selectVal.' + target]: idList,
          })
        }
        resArr.push(item)
      }
      self.setData({
        ['arrRadioBtn.range.' + target]: resArr,
      })
    },

    //多选类 checkbox
    bindCheckboxTap: function(e) {
      var self = this
      // wx.hideKeyboard();
      var target = e.currentTarget.dataset.boxname
      var multiIDs = []
      var ismodify = e.currentTarget.dataset.isdisable
      if (ismodify) {
        return
      }

      var dataList = self.data.arrCheckBox.range[target]
      let idList = []

      for (let item of dataList) {
        if (item.Status == 1) {
          idList.push(item.ID)
        }
      }

      var resArr = []
      for (var item of dataList) {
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
        ['arrCheckBox.selectVal.' + target]: idList,
        ['arrCheckBox.range.' + target]: resArr,
      })
    },

    //省市区
    hideAreaPicker: function(evet) {
      // wx.hideKeyboard();
      if (evet.target.id == 'provincialAreas') {
        return
      }
      if (evet.target.id == 'multiDropdown') {
        return
      }
      this.cfmbtap()
      this.confirmMultiDropdownPicker()
    },

    //上传图片和删除图片时判断提交按钮状态，以及留言状态
    uploadStatus: function(e) {
      let tarName = e.currentTarget.dataset.name
      if (e.detail.hasOwnProperty('folderFilePaths')) {
        let value = e.detail.folderFilePaths.length ? e.detail.folderFilePaths.join(',') : ''
        this.setData({
          ['arrPhoto.Photo.' + tarName]: value,
        })
      }
    },
    /**
     * 点击地址选择框的确定按钮
     */
    cfmbtap: function() {
      this.data.areaPicker._bottom = '-100%'
      this.setData({
        areaPicker: this.data.areaPicker,
      })

      this.calcGotIntegral(
        {
          currentTarget: {
            dataset: {
              item: this.data.bindCardFieldsList.find(n => n.Type === 12),
              val: this.data?.areaPicker?.address,
            },
          },
          detail: {},
        },
        this.data?.areaPicker?.address,
      )
    },
    /**
     * 点击地址选择框的取消按钮
     */
    canceltap: function() {
      this.setData({
        'areaPicker._bottom': '-100%',
      })
    },
    /**
     * 点击选择地区
     */
    getSelecedData: function(e) {
      var ismodify = e.currentTarget.dataset.isdisable
      // wx.hideKeyboard();
      if (ismodify) {
        return
      }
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
      // var arrArea = this.data.areaPicker.selected;
      // var strArea='{';
      // for(let i in arrArea){
      //   if(i==0){
      //     strArea += '"ProvinceID":' + arrArea[i].code +',"Province":"'+arrArea[i].name+'",';
      //   } else if (i == 1) {
      //     strArea += '"CityID":' + arrArea[i].code + ',"City":"' + arrArea[i].name + '",';
      //   } else if (i == 2) {
      //     strArea += '"DistrictsID":' + arrArea[i].code + ',"Districts":"' + arrArea[i].name + '",';
      //   }
      // }
      // strArea = strArea.substring(0, strArea.lastIndexOf(","));
      // strArea += '}';
      // this.setData({
      //   areaPicker: this.data.areaPicker,
      //   ['arrRegion.selectVal.' + tarName]: strArea
      // })
    },

    submitBtn() {
      this.setData({
        disabled: 'disabled',
      })

      this.submitData()
    },

    submitData: function() {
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
            //数字
            case 9:
              val = arrText[item.Name]
              if (!val) {
                self.setData({
                  disabled: false,
                })
                common.showToast('请输入' + item.Desc)
                return false
              }
              break
            //单选类 radiobutton
            case 4:
              val = arrRadioBtn[item.Name]
              if (common.isNullOrEmpty(val)) {
                self.setData({
                  disabled: false,
                })
                common.showToast('请选择' + item.Desc)
                return false
              }
              break
            //日期
            case 6:
              val = arrDate[item.Name]
              if (!val) {
                self.setData({
                  disabled: false,
                })
                common.showToast('请输入' + item.Desc)
                return false
              }
              break
            //单选类 Dropdownbox下拉框
            case 7:
              //val = arrSelectorVal[item.Name];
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
                common.showToast('请选择' + item.Desc)
                return false
              }
              break
            //图片
            case 10:
              val = arrPhoto.Photo[item.Name]
              if (!val) {
                self.setData({
                  disabled: false,
                })
                common.showToast('请选择' + item.Desc)
                return false
              }
              break
            //省市区
            case 12:
              var arrRegionArea = self.data.areaPicker.selected
              if (!arrRegionArea) {
                self.setData({
                  disabled: false,
                })
                common.showToast('请选择' + item.Desc)
                return false
              }
              var strArea = '{'
              for (let i in arrRegionArea) {
                if (i == 0) {
                  strArea += '"ProvinceID":' + arrRegionArea[i].code + ','
                } else if (i == 1) {
                  strArea += '"CityID":' + arrRegionArea[i].code + ','
                } else if (i == 2) {
                  strArea += '"DistrictsID":' + arrRegionArea[i].code + ','
                }
              }
              for (let i in arrRegionArea) {
                if (i == 0) {
                  strArea += '"Province":"' + arrRegionArea[i].name + '",'
                } else if (i == 1) {
                  strArea += '"City":"' + arrRegionArea[i].name + '",'
                } else if (i == 2) {
                  strArea += '"Districts":"' + arrRegionArea[i].name + '",'
                }
              }
              strArea = strArea.substring(0, strArea.lastIndexOf(','))
              strArea += '}'
              this.setData({
                ['arrRegion.selectVal.' + item.Name]: strArea,
              })
              val = strArea
              break
            //车牌号
            case 13:
              val = arrPlateNo[item.Name]
              if (common.isNullOrEmpty(val) || (val && val.length < 7)) {
                self.setData({
                  disabled: false,
                })
                common.showToast('请输入' + item.Desc)
                return false
              }
              break
            case 5:
              val = arrMultiSelector[item.Name]
              if (common.isNullOrEmpty(val)) {
                self.setData({
                  disabled: false,
                })
                common.showToast('请选择' + item.Desc)
                return false
              }
              break
            case 14:
              val = arrCheckbox[item.Name]
              if (common.isNullOrEmpty(val)) {
                self.setData({
                  disabled: false,
                })
                common.showToast('请选择' + item.Desc)
                return false
              }
              break
            //多级联动下拉框
            case 15:
              var multiDropdownList = self.data.arrMultiDropdown.selectVal
              if (multiDropdownList && multiDropdownList.hasOwnProperty(item.Name)) {
                for (var key in multiDropdownList) {
                  if (key == item.Name) {
                    var arrRegionArea = multiDropdownList[key].selected
                    if (!arrRegionArea) {
                      self.setData({
                        disabled: false,
                      })
                      common.showToast('请选择' + item.Desc)
                      return false
                    }
                    var strArea = '{'
                    for (let i in arrRegionArea) {
                      if (i == 0) {
                        strArea += '"ProvinceID":"' + arrRegionArea[i].code + '",'
                      } else if (i == 1) {
                        strArea += '"CityID":"' + arrRegionArea[i].code + '",'
                      } else if (i == 2) {
                        strArea += '"DistrictsID":"' + arrRegionArea[i].code + '",'
                      }
                    }
                    for (let i in arrRegionArea) {
                      if (i == 0) {
                        strArea += '"Province":"' + arrRegionArea[i].name + '",'
                      } else if (i == 1) {
                        strArea += '"City":"' + arrRegionArea[i].name + '",'
                      } else if (i == 2) {
                        strArea += '"Districts":"' + arrRegionArea[i].name + '",'
                      }
                    }
                    strArea = strArea.substring(0, strArea.lastIndexOf(','))
                    strArea += '}'
                    this.setData({
                      ['arrMultiDropdown.selectFinal.' + item.Name]: strArea,
                    })
                    val = strArea
                  }
                  console.log(key, multiDropdownList[key])
                }
              } else {
                self.setData({
                  disabled: false,
                })
                common.showToast('请选择' + item.Desc)
                return false
              }
              break
            case 16:
              var arrSel = arrSelector.range[item.Name]
              // var selectIDName = '';
              for (let i in arrSel) {
                if (i == arrSelectorVal[item.Name]) {
                  val = arrSel[i].ID
                  // selectIDName = arrSel[i].Name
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
                common.showToast('请输入证件号')
                return false
                break
              }
              val = val + ',' + val1
              break
          }
        } else {
          switch (item.Type) {
            case 1:
            case 2:
            case 3:
            //数字
            case 9:
              val = arrText[item.Name] || ''
              break
            //单选类 radiobutton
            case 4:
              val = arrRadioBtn[item.Name] || ''
              break
            //日期
            case 6:
              val = arrDate[item.Name] || ''
              break
            //单选类 Dropdownbox下拉框
            case 7:
              //val = arrSelectorVal[item.Name] || '';
              var arrSel = arrSelector.range[item.Name]
              for (let i in arrSel) {
                if (i == arrSelectorVal[item.Name]) {
                  val = arrSel[i].ID
                }
              }
              // if (val) {
              //   if (item.Name == 'Gender') {
              //     if (val == 0) {
              //       val = 1;
              //     } else if (val == 1) {
              //       val = 2;
              //     }
              //   }
              // }
              break
            //图片
            case 10:
              val = arrPhoto.Photo[item.Name] || ''
              break
            //省市区
            case 12:
              var arrRegionArea = this.data.areaPicker.selected
              var strArea = '{'
              for (let i in arrRegionArea) {
                if (i == 0) {
                  strArea += '"ProvinceID":' + arrRegionArea[i].code + ',"Province":"' + arrRegionArea[i].name + '",'
                } else if (i == 1) {
                  strArea += '"CityID":' + arrRegionArea[i].code + ',"City":"' + arrRegionArea[i].name + '",'
                } else if (i == 2) {
                  strArea += '"DistrictsID":' + arrRegionArea[i].code + ',"Districts":"' + arrRegionArea[i].name + '",'
                }
              }

              strArea = strArea.substring(0, strArea.lastIndexOf(','))
              strArea += '}'
              this.setData({
                ['arrRegion.selectVal.' + item.Name]: strArea,
              })
              val = strArea
              break
            //车牌号
            case 13:
              val = arrPlateNo[item.Name] || ''
              break
            case 5:
              val = arrMultiSelector[item.Name] || ''
              break
            case 14:
              val = arrCheckbox[item.Name] || ''
              break
            //多级联动下拉框
            case 15:
              var multiDropdownList = self.data.arrMultiDropdown.selectVal
              for (var key in multiDropdownList) {
                if (key == item.Name) {
                  var arrRegionArea = multiDropdownList[key].selected
                  var strArea = '{'
                  for (let i in arrRegionArea) {
                    if (i == 0) {
                      strArea += '"ProvinceID":"' + arrRegionArea[i].code + '","Province":"' + arrRegionArea[i].name + '",'
                    } else if (i == 1) {
                      strArea += '"CityID":"' + arrRegionArea[i].code + '","City":"' + arrRegionArea[i].name + '",'
                    } else if (i == 2) {
                      strArea += '"DistrictsID":"' + arrRegionArea[i].code + '","Districts":"' + arrRegionArea[i].name + '",'
                    }
                  }

                  strArea = strArea.substring(0, strArea.lastIndexOf(','))
                  strArea += '}'
                  this.setData({
                    ['arrMultiDropdown.selectFinal.' + item.Name]: strArea,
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
                  //selectIDName = arrSel[i].Name
                }
              }
              var val1 = arrText[item.Name]
              if (common.isNullOrEmpty(val1)) {
                val1 = ''
              }
              val = val + ',' + val1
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
              common.showToast('不能输入含有特殊字符的' + item.Desc)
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
              common.showToast(item.Desc + '的指定长度为' + item.MinLength + '至' + item.MaxLength)
              return false
              break
            }
          }
        }

        switch (item.OpenMallCardField) {
          //如果是邮箱，判断邮箱的正确性
          case 9:
            if (val && !common.isEmail(val)) {
              self.setData({
                disabled: false,
              })
              common.showToast('您的电子邮件格式不正确')
              return false
            }
            break
          //判断 身份证 的正确性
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

        //单选类 radio button

        var each = ''
        switch (item.Type) {
          case 12:
            each = '"' + item.Name + '":\'' + val + "',"
            break
          case 15:
            each = '"' + item.Name + '":\'' + val + "',"
            break
          case 5:
          case 14:
            if (item.Name.indexOf('Remark') == 0) {
              each = '"' + item.Name + '":\'' + val + "',"
            } else {
              each = '"' + item.Name + 'List":\'' + val + "',"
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
              each = '"CredentialsType":"' + cType + '",'
            }

            if (!common.isNullOrEmpty(cTValue)) {
              each += '"Credentials":"' + cTValue + '",'
            }
            break
          default:
            each = '"' + item.Name + '":"' + val + '",'
            break
        }
        settings += each
        // switch(item.Type){
        //   //文本类
        //   case 1:
        //   //文本类（多行）
        //   case 2:
        //   //Suggest输入框
        //   case 3:
        //   //Number数字类型
        //   case 9:
        //   //Datepicker日期类型
        //   case 6:
        //     break;
        // }

        console.log(item)
      }
      settings = settings.lastIndexOf(',') > -1 ? settings.substring(0, settings.lastIndexOf(',')) + '}' : '{ }'

      self.setData({
        settings: settings,
      })
      console.log(settings)

      if (!common.isNullOrEmpty(settings) && !settings) {
        //util.mcDialog('')
        return false
      }
      var postData = {
        MallID: getApp().globalData.mallId,
        MallCardID: self.data.mallCardID,
        mcSetting: settings,
        OauthID: '',
        DataSource: 3,
      }
      wx.showLoading({
        title: '资料提交中',
      })
      common.invokeAPI(api.ApiRootUrl_User + 'user/PostUser', postData, {
        successCallback: function(data) {
          wx.hideLoading()
          common.showToast('资料修改成功')
          setTimeout(() => {
            if (self.options.callbackUrl) {
              route.goRoutePage(decodeURIComponent(self.options.callbackUrl), 'redirectTo')
              return
            }

            wx.navigateBack({
              delta: 1,
            })
          }, 1000)
        },
        errorCallback: function(res) {
          common.showToast(res.e)
          self.setData({
            disabled: false,
          })
        },
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {
      var self = this
      setTimeout(function() {}, 800)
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
          function(res) {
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
          },
        )
        .exec()
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      initAreaPicker({
        //   //hideDistrict: true, // 是否隐藏区县选择栏，默认显示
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
  }),
)
