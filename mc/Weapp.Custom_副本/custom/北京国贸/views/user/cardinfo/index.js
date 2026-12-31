const master = require('../../../utils/app/master.js')
const api = require('../../../utils/config/api.js')
const common = require('../../../utils/common.js')
const siteCommon = require('../../../utils/config/site.js')
import initAreaPicker, { getAreaData, showAreaPicker } from '../../../template/AreaPicker/index'
import validateIdent from './IdentityCodeValid'
import {realNameVerify} from '../../../extra/apis/realName'
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      showRealNamePop: false,
      statusBarHeight: getApp().globalData.statusBarHeight,
      memberCardData: {},
      windowHeight: getApp().globalData.windowHeight,
      mobile: '',
      mallCardID: '',
      haveBindCardFieldsList: false,
      bindCardFieldsList: [],
      isShowPWD: false,
      btnName: '提交',
      defaultPlateNo: '',
      btnDisabled: false,
      date: '1985-01-01',
      endDate: common.dateFormat(new Date(new Date().getTime() - 24 * 60 * 60 * 1000), 'yyyy-MM-dd'),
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
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function () {
      wx.showLoading({
        title: '加载中',
      })
      this.checkUserByMobile()
      this.setData({
        isRealName: this.options.type === 'realname',
      })
    },

    // 以数字和字母开头
    startsWithLetterOrNumber (str) {
      const regex = /^[A-Z0-9]/
      return regex.test(str)
    },

    //获取修改资料字段
    checkUserByMobile: function () {
      let self = this
      let mobile =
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
    bindCardFieldsList: function () {
      let self = this
      common.invokeAPI(
        api.UserGetMallMemberCardSetting,
        {
          MallID: getApp().globalData.mallId,
          SNSType: 0, //应用平台类型（微信、支付宝、Web、Android、IOS）3 微信 6 支付宝 其他0
        },
        {
          successCallback: function (res) {
            let openCardList = res.d.RequiredFieldsList

            self.setData({
              mallCardID: res.d.MallCardID,
              memberCardData: res.d,
            })
            let radioBtnList = []
            let selectorList = []
            let multiSelectorList = []
            let checkBoxList = []
            let dateList = []
            let multiDropdownList = []
            for (let i in openCardList) {
              let item = openCardList[i]
              switch (item.Type) {
              case 1:
                self.setData({
                  [`arrText.${item.Name}`]: item.Value,
                })
                break
              case 2:
                let Hidden = `${item.name}Hidden`
                item.Hidden = true
                self.setData({
                  [`arrText.${item.Name}`]: item.Value,
                })
                break
                //单选框RadioBtn
              case 4:
                let activeValue4 = common.isNullOrEmpty(item.Value)
                  ? item.IsDefaultValue
                    ? common.isNullOrEmpty(item.DefaultValue)
                      ? ''
                      : item.DefaultValue
                    : ''
                  : item.Value
                self.setData({
                  [`arrRadioBtn.selectVal.${item.Name}`]: activeValue4,
                })
                radioBtnList.push(JSON.parse(`{"${item.Name}":${JSON.stringify(item.OptionsRelationsCModel)}}`))
                break

                //日期控件
              case 6:
                dateList.push(JSON.parse(`{"${item.Name}":""}`))
                break
                //下拉框
              case 7:
                selectorList.push(JSON.parse(`{"${item.Name}":${JSON.stringify(item.OptionsRelationsCModel)}}`))
                break
                //多选框
              case 5:
                multiSelectorList.push(JSON.parse(`{"${item.Name}":${JSON.stringify(item.OptionsRelationsCModel)}}`))
                break
                //省市区选择
              case 12:
                //判断是否有省市区数据之前的数据返回的null或者空 现在返回同样的格式只是省市区的ID为0
                item.noRegionData = self.handleAddressDataIsNull(item.Value)
                break
                //多选类 checkbox
              case 13:
                self.setData({
                  [`arrPlateNo.${item.Name}`]: item.Value,
                  defaultPlateNo: item.Value,
                })
                break
              case 14:
                checkBoxList.push(JSON.parse(`{"${item.Name}":${JSON.stringify(item.OptionsRelationsCModel)}}`))
                break
                //多级联动下拉框
              case 15:
                item.Value = self.handleMutipleValueIsNull(item.Value)
                multiDropdownList.push(JSON.parse(`{"${item.Name}":${JSON.stringify(item.OptionsRelationsCModel)}}`))
                break
              case 16:
                item.PlaceHolder1 = `请选择证件类型${item.IsMust ? '(必填)' : ''}`
                selectorList.push(JSON.parse(`{"${item.Name}":${JSON.stringify(item.OptionsRelationsCModel)}}`))
                break
              default:
                break
              }
            
              if(self.data.isRealName) {
                if(item.Name !== 'UserName' ) {
                  item.IsMust = false
                }
                if(item.Name === 'Birthday' || item.Name === 'Gender') {
                  item.disabled = true
                }
                item.PlaceHolder = (item.IsMust ? '（必填）' : '') +  item.PlaceHolder?.replace('(必填)', '')
                
              }
            }
            //日期 start
            let dateObj = {}
            for (let item of dateList) {
              for (let i in item) {
                dateObj[i] = item[i]
              }
            }
            //日期 end

            //下拉框 start
            let selectorObj = {}
            for (let item of selectorList) {
              for (let i in item) {
                selectorObj[i] = item[i]
              }
            }
            //下拉框 end

            //多选框 start
            let multiSelector = {}
            for (let item of multiSelectorList) {
              for (let i in item) {
                multiSelector[i] = item[i]
              }
            }
            //多选框 end

            //单选类Radio button start
            let radioBtnObj = {}
            for (let item of radioBtnList) {
              for (let i in item) {
                radioBtnObj[i] = item[i]
              }
            }
            //单选类Radio button end

            //多选类 checkbox start
            let checkboxObj = {}
            for (let item of checkBoxList) {
              for (let i in item) {
                checkboxObj[i] = item[i]
              }
            }
            //多选类 checkbox end
            //多级联动下拉框 start
            let multiDropdownObj = {}
            for (let item of multiDropdownList) {
              for (let i in item) {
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
              let item = openCardList[i]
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
                let activeValue5 = common.isNullOrEmpty(item.Value)
                  ? item.IsDefaultValue
                    ? common.isNullOrEmpty(item.DefaultValue)
                      ? ''
                      : item.DefaultValue
                    : ''
                  : item.Value
                if (!common.isNullOrEmpty(activeValue5)) {
                  let idlistmore = activeValue5.split(',')
                  for (let j in idlistmore) {
                    self.bindMultiSelectorTap({ currentTarget: { dataset: { boxname: item.Name, id: idlistmore[j] } } })
                  }
                }
                break
              case 6:
                let activeValue6 = common.isNullOrEmpty(item.Value)
                  ? item.IsDefaultValue
                    ? common.isNullOrEmpty(item.DefaultValue)
                      ? ''
                      : item.DefaultValue
                    : ''
                  : item.Value
                if (!common.isNullOrEmpty(activeValue6)) {
                  self.bindDateChange({ currentTarget: { dataset: { name: item.Name } }, detail: { value: activeValue6 } })
                }
                break
              case 7:
                let activeValue7 = common.isNullOrEmpty(item.Value)
                  ? item.IsDefaultValue
                    ? common.isNullOrEmpty(item.DefaultValue)
                      ? ''
                      : item.DefaultValue
                    : ''
                  : item.Value
                if (!common.isNullOrEmpty(activeValue7)) {
                  let value = ''
                  for (let j = 0; j < item.OptionsRelationsCModel.length; j++) {
                    let itemarr = item.OptionsRelationsCModel[j]
                    if (itemarr.ID == activeValue7) {
                      value = j
                    }
                  }
                  //crm3返回的value 有值但是无效
                  if (!common.isNullOrEmpty(value)) {
                    self.changeSelectorRange({
                      currentTarget: { dataset: { name: item.Name } },
                      detail: { value: common.isNullOrEmpty(value) ? activeValue7 : value },
                    })
                  }
                }
                break
              case 10:
                if (!common.isNullOrEmpty(item.Value)) {
                  let idlistmore = item.Value.split(','),
                    imgUrl = common.formatImgUrl(idlistmore[0], 160, 160, 1, 100, '_raw')
                  item.initImgs = [
                    {
                      path: imgUrl,
                      filePath: idlistmore[0].replace('sp_mall/', ''),
                    },
                  ]
                  self.setData({
                    [`arrPhoto.Photo.${item.Name}`]: item.Value,
                  })
                }
                break
                //省市区选择
              case 12:
                let activeValue12 = item.noRegionData
                  ? item.IsDefaultValue
                    ? self.handleAddressDataIsNull(item.DefaultValue)
                      ? ''
                      : item.DefaultValue
                    : ''
                  : item.Value
                var dataare
                if (!common.isNullOrEmpty(activeValue12) && activeValue12.length > 5) {
                  dataare = JSON.parse(String(activeValue12))
                  //self.data.areaPicker.address = dataare.Province + " " + dataare.City + " " + dataare.Districts;
                  if (dataare?.ProvinceID > 0 && dataare?.CityID > 0) {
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
                }
                getAreaData(isAreasWrong => {
                  if (isAreasWrong) {
                    self.setData({
                      'areaPicker.address': '',
                      'areaPicker.codes': '',
                      'areaPicker.selected': '',
                    })
                  } else {
                    if (dataare && dataare.ProvinceID > 0 && dataare.CityID > 0) {
                      let districts = dataare.Districts ? dataare.Districts : ''
                      self.setData({
                        'areaPicker.address': `${dataare.Province} ${dataare.City} ${districts}`,
                      })
                    }
                  }
                })
                break
              case 14:
                let activeValue14 = common.isNullOrEmpty(item.Value)
                  ? item.IsDefaultValue
                    ? common.isNullOrEmpty(item.DefaultValue)
                      ? ''
                      : item.DefaultValue
                    : ''
                  : item.Value
                if (!common.isNullOrEmpty(activeValue14)) {
                  let idlistmore = activeValue14.split(',')
                  for (let j in idlistmore) {
                    self.bindCheckboxTap({ currentTarget: { dataset: { boxname: item.Name, id: idlistmore[j] } } })
                  }
                }
                break
              case 15:
                let activeValue15 = common.isNullOrEmpty(self.handleMutipleValueIsNull(item.Value))
                  ? item.IsDefaultValue
                    ? common.isNullOrEmpty(item.DefaultValue)
                      ? ''
                      : item.DefaultValue
                    : ''
                  : item.Value
                if (!common.isNullOrEmpty(activeValue15) && activeValue15.length > 5) {
                  let strvalue = String(activeValue15)
                  try {
                    let dataare = JSON.parse(String(activeValue15))
                    let diss = common.isNullOrEmpty(dataare.Districts) ? '' : dataare.Districts
                    let address = `${dataare.Province} ${dataare.City} ${diss}`
                    let dissID = common.isNullOrEmpty(dataare.DistrictsID) ? '' : dataare.DistrictsID
                    let codes = `${dataare.ProvinceID} ${dataare.CityID} ${dissID}`
                    let disid = dataare.Districts
                    let selected = []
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
                  } catch (e) {}
                }
                break
              case 16:
                if (!common.isNullOrEmpty(item.Value) && item.Value.length >= 2) {
                  let value = ''
                  let valAll = item.Value.split(',')
                  if (valAll.length > 1) {
                    let selectVal = valAll[0]
                    for (let j = 0; j < item.OptionsRelationsCModel.length; j++) {
                      let itemarr = item.OptionsRelationsCModel[j]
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
                    setTimeout(() => {
                      self.inputBlur({
                        detail: {
                          value: valAll[1],
                        },
                        currentTarget: {
                          id:item.Name,
                          dataset: {
                            id: item.Name,
                          },
                        },
                      })
                    }, 0)
                  }
                }
                break
              default:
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
        }
      )
    },
    //多级下拉组件返回value 为的对象值为null 视为没有值可以继续选择
    handleMutipleValueIsNull (Value) {
      if (common.isNullOrEmpty(Value)) {
        return ''
      } else {
        let dataare = JSON.parse(String(Value))
        if (common.isNullOrEmpty(dataare.ProvinceID) || common.isNullOrEmpty(dataare.CityID)) {
          return ''
        } else {
          return Value
        }
      }
    },
    // 判断返回的地址是否为有效地址之前返回的都是‘{’,现在返回的是 整个对象但是对应id为0
    handleAddressDataIsNull (item) {
      let noRegionData = true
      if (!common.isNullOrEmpty(item) && item?.length > 5) {
        let dataitem = JSON.parse(String(item))
        if (dataitem.ProvinceID > 0 && dataitem.CityID > 0) {
          noRegionData = false
        }
      }
      return noRegionData
    },
    //绑定多级下拉框的选项值
    bindMultiDropdownRange: function (e) {
      // wx.hideKeyboard();
      let ismodify = e.currentTarget.dataset.isdisable
      if (ismodify) {
        return
      }
      let id = e.currentTarget.dataset.id
      this.selectComponent(`#${id}`).showMultiDropDown()
    },
    //多级下拉框选中值
    confirmMultiDropdownPicker: function (e) {
      // wx.hideKeyboard();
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

    //绑定下拉框的选项值
    bindSelectorRange: function (e) {
      console.log(e)
      let self = this
      let targetName = e.currentTarget.dataset.name
      for (let i in self.data.arrSelector.range) {
      }
      self.setData({
        arrSelectorIndex: 1,
      })
      console.log(arr)

      // let tarName = e.target.id;
      // let res=[];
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
    bindMultiSelectorTap: function (e) {
      let self = this
      // wx.hideKeyboard();
      let ismodify = e.currentTarget.dataset.isdisable
      if (ismodify) {
        return
      }
      let target = e.currentTarget.dataset.boxname

      let multiIDs = []

      let dataList = self.data.multiSelector.range[target]
      let idList = self.data.multiSelector.selectVal[target] || []
      let resArr = []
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
    tapkeybord: function (e) {
      let self = this
      let keybordid = !!e ? e.currentTarget.id : ''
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
    pickerinput: function (e) {
      wx.hideKeyboard()
      let self = this
      let platekey = !!e ? e.currentTarget.id : ''
      self.data.bindCardFieldsList.forEach((item, index) => {
        let platekeyBoardid = `platekeyBoard${index}`
        if (item.Type == 13 && !!self.selectComponent(`#${platekeyBoardid}`)) {
          self.selectComponent(`#${platekeyBoardid}`).hidePanel_N()
        }
      })
    },
    //修改下拉框选值
    changeSelectorRange: function (e) {
      let self = this
      // wx.hideKeyboard();
      let ismodify = e.currentTarget.dataset.isdisable
      if (ismodify) {
        return
      }
      let tarName = e.currentTarget.dataset.name
      let value = e.detail.value
      // let optionsData = e.currentTarget.dataset.optionsrelationsdata;
      // let value = optionsData[indexvalue].ID;
      self.setData({
        [`arrSelector.selectVal.${tarName}`]: value,
      })
   
      if(tarName === 'Credentials' && this.data.isRealName && this.data?.bindCardFieldsList && +value !== -1) {
        this.data.bindCardFieldsList.forEach(n => {
          if(n.Name === 'Birthday' || n.Name === 'Gender') {
            n.disabled = value === '0' || !value
            n.IsMust = (value === '0' || !value) ? false : true
          }
          n.PlaceHolder = (n.IsMust && !n.disabled ? '（必填）' : '') +  n.PlaceHolder?.replace('(必填)', '')?.replace('（必填）', '')
         
        })
        this.setData({
          bindCardFieldsList: this.data.bindCardFieldsList,
        })
      }
    },
    //获取输入框焦点
    inputFocus: function (e) {
      let tarName = e.currentTarget.id
      let self = this
      self.data.bindCardFieldsList.forEach((item, index) => {
        let platekeyBoardid = `platekeyBoard${index}`
        if (item.Type == 13 && !!self.selectComponent(`#${platekeyBoardid}`)) {
          self.selectComponent(`#${platekeyBoardid}`).hidePanel_N()
        }
      })
      if(this.data.isRealName && tarName === 'Credentials') {
        if(this.data.arrSelector.selectVal.Credentials === '-1'){
          common.showToast('请选择证件类型')
        }
      }
    },
    //单行文本
    bindText: function (e) {
      let self = this
      let tarName = e.currentTarget.id
      self.setData({
        [`arrText.${tarName}`]: e.detail.value,
      })
    },
    inputBlur (e) {
      let tarName = e.currentTarget.id
      const value = e.detail.value
      if(this.data.isRealName && tarName === 'Credentials' && String(this.data.arrSelector?.selectVal?.Credentials) === '0') {
        const info = validateIdent.IdentityCodeValid(value)
        if (!info?.valid) {
          wx.showToast({ icon: 'none', duration: 2000, title: '请输入正确的身份证号码' })
          return false
        }
        const {sex, birthday} = info
        this.setData({
          ['arrDate.Birthday']: birthday,
          ['arrSelector.selectVal.Gender']: sex,
        })

      }
    },

    //日期控件
    bindDateChange: function (e) {
      let self = this
      // wx.hideKeyboard();
      let tarName = e.currentTarget.dataset.name
      this.setData({
        [`arrDate.${tarName}`]: e.detail.value,
      })
    },

    //车牌号
    _tapEvent: function (e) {
      wx.hideKeyboard()
      let tarName = e.currentTarget.dataset.name
      let plateNo = e.detail.plateNo
      this.setData({
        [`arrPlateNo.${tarName}`]: plateNo,
      })
    },

    //单选类 radio button
    bindRadioBtnTap: function (e) {
      let self = this
      wx.hideKeyboard()
      let target = e.currentTarget.dataset.boxname
      let multiIDs = []
      let ismodify = e.currentTarget.dataset.isdisable
      if (ismodify) {
        return
      }
      let dataList = self.data.arrRadioBtn.range[target]
      let resArr = []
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

    //多选类 checkbox
    bindCheckboxTap: function (e) {
      let self = this
      // wx.hideKeyboard();
      let target = e.currentTarget.dataset.boxname
      let multiIDs = []
      let ismodify = e.currentTarget.dataset.isdisable
      if (ismodify) {
        return
      }

      let dataList = self.data.arrCheckBox.range[target]
      let idList = []

      for (let item of dataList) {
        if (item.Status == 1) {
          idList.push(item.ID)
        }
      }

      let resArr = []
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

    //省市区
    hideAreaPicker: function (evet) {
      // wx.hideKeyboard();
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

    //上传图片和删除图片时判断提交按钮状态，以及留言状态
    uploadStatus: function (e) {
      let tarName = e.currentTarget.dataset.name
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
      let ismodify = e.currentTarget.dataset.isdisable
      // wx.hideKeyboard();
      if (ismodify) {
        return
      }
      let tarName = e.currentTarget.dataset.name
      if (this.data.areaPicker._bottom == '0px') {
        return
      }

      showAreaPicker({
        defaultValue: this.data.areaPicker.address,
        defaultCodes: this.data.areaPicker.codes,
      })
      this.data.areaPicker._bottom = '0px'
      this.setData({
        areaPicker: this.data.areaPicker,
      })
      // let arrArea = this.data.areaPicker.selected;
      // let strArea='{';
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

    submitBtn () {
      this.setData({
        disabled: 'disabled',
      })

      this.submitData()
    },
    showError (msg) {
      this.setData({
        disabled: false,
      })
      common.showToast(msg)
    },
    async realNameVerify (postData) {
      try{
        const res = await realNameVerify(postData)
        return res.d.bizCode === 1
      }catch(e){
        console.log(e)
        return false
      }

    },
    submitData: async function () {
      let self = this
      let cardFieldsList = self.data.bindCardFieldsList
      let arrText = self.data.arrText
      let arrDate = self.data.arrDate
      let arrSelector = self.data.arrSelector
      let arrSelectorVal = self.data.arrSelector.selectVal
      let arrPhoto = self.data.arrPhoto
      let arrPlateNo = self.data.arrPlateNo
      let arrRadioBtn = self.data.arrRadioBtn.selectVal
      let arrMultiSelector = self.data.multiSelector.selectVal
      let arrCheckbox = self.data.arrCheckBox.selectVal

      let settings = '{'
      if(this.data.isRealName) {
        
        const {Credentials} = this.data.arrSelector.selectVal
    
        if((!Credentials && Credentials !== 0) || +Credentials === -1) {
          this.showError('请选择证件类型')
          return false
        }

        if(!this.data.arrText.Credentials) {
          this.showError('请输入证件号')
          return false
        }
        
      }
      for (let item of cardFieldsList) {
        let val = ''
        if (item.IsMust) {
          switch (item.Type) {
          case 1:
          case 2:
          case 3:
            //数字
            // eslint-disable-next-line no-fallthrough
          case 9:
            val = arrText[item.Name]
            if (!val) {
              self.setData({
                disabled: false,
              })
              common.showToast(`请输入${item.Desc}`)
              return false
            }
            // 控制纯输入框输入了全部空格
            if (item.Type == 1 && val.split(' ').join('').length == 0) {
              self.setData({
                disabled: false,
              })
              common.showToast(`${item.Desc}不能全部为空格`)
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
              common.showToast(`请选择${item.Desc}`)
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
              common.showToast(`请输入${item.Desc}`)
              return false
            }
            break
            //单选类 Dropdownbox下拉框
          case 7:
            //val = arrSelectorVal[item.Name];
            let arrSel7 = arrSelector.range[item.Name]
            for (let i in arrSel7) {
              if (i == arrSelectorVal[item.Name]) {
                val = arrSel7[i].ID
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
            //图片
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
            //省市区
          case 12:
            let arrRegionArea = self.data.areaPicker.selected
            if (!arrRegionArea) {
              self.setData({
                disabled: false,
              })
              common.showToast(`请选择${item.Desc}`)
              return false
            }
            let strArea = '{'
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
            //车牌号
          case 13:
            val = arrPlateNo[item.Name]
            if (common.isNullOrEmpty(val) || (!self.startsWithLetterOrNumber(val) && val?.length < 7)) {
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
            //多级联动下拉框
          case 15:
            let multiDropdownList = self.data.arrMultiDropdown.selectVal
            if (multiDropdownList && multiDropdownList.hasOwnProperty(item.Name)) {
              for (let key in multiDropdownList) {
                if (key == item.Name) {
                  let arrRegionArea = multiDropdownList[key].selected
                  if (!arrRegionArea) {
                    self.setData({
                      disabled: false,
                    })
                    common.showToast(`请选择${item.Desc}`)
                    return false
                  }
                  let strArea = '{'
                  for (let i in arrRegionArea) {
                    if (i == 0) {
                      strArea += `"ProvinceID":"${arrRegionArea[i].code}",`
                    } else if (i == 1) {
                      strArea += `"CityID":"${arrRegionArea[i].code}",`
                    } else if (i == 2) {
                      strArea += `"DistrictsID":"${arrRegionArea[i].code}",`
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
            } else {
              self.setData({
                disabled: false,
              })
              common.showToast(`请选择${item.Desc}`)
              return false
            }
            break
          case 16:
            let arrSel16 = arrSelector.range[item.Name]
            // let selectIDName = '';
            for (let i in arrSel16) {
              if (i == arrSelectorVal[item.Name]) {
                val = arrSel16[i].ID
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
            let val1 = arrText[item.Name]
            if (common.isNullOrEmpty(val1)) {
              self.setData({
                disabled: false,
              })
              common.showToast('请输入证件号')
              return false
              break
            }
            val = `${val},${val1}`
            break
          default: 
            break
          }
        } else {
          switch (item.Type) {
          case 1:
          case 2:
          case 3:
            //数字
            // eslint-disable-next-line no-fallthrough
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
            let arrSel7 = arrSelector.range[item.Name]
            for (let i in arrSel7) {
              if (i == arrSelectorVal[item.Name]) {
                val = arrSel7[i].ID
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
            let arrRegionArea = this.data.areaPicker.selected
            let strArea = '{'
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
            let multiDropdownList = self.data.arrMultiDropdown.selectVal
            for (let key in multiDropdownList) {
              if (key == item.Name) {
                let arrRegionArea = multiDropdownList[key].selected
                let strArea = '{'
                for (let i in arrRegionArea) {
                  if (i == 0) {
                    strArea += `"ProvinceID":"${arrRegionArea[i].code}","Province":"${arrRegionArea[i].name}",`
                  } else if (i == 1) {
                    strArea += `"CityID":"${arrRegionArea[i].code}","City":"${arrRegionArea[i].name}",`
                  } else if (i == 2) {
                    strArea += `"DistrictsID":"${arrRegionArea[i].code}","Districts":"${arrRegionArea[i].name}",`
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
            let arrSel16 = arrSelector.range[item.Name]
            for (let i in arrSel16) {
              if (i == arrSelectorVal[item.Name]) {
                val = arrSel16[i].ID
                //selectIDName = arrSel[i].Name
              }
            }
            let val1 = arrText[item.Name]
            if (common.isNullOrEmpty(val1)) {
              val1 = ''
            }
            val = `${val},${val1}`
            break
          default: 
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
            if (item.Type == 10 || item.Type == 4 || item.Type == 5 || item.Type == 7 || item.Type == 14 || item.Type == 15 || item.Type == 12) {
            } else if (val.length >= item.MinLength && val.length <= item.MaxLength) {
            } else {
              if ((item.Type === 13 && !self.startsWithLetterOrNumber(val)) || item.Type !== 13) {
                self.setData({
                  disabled: false,
                })
                common.showToast(`${item.Desc}的指定长度为${item.MinLength}至${item.MaxLength}`)
                return false
              }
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
            let cType
            let cTValue = arrText[item.Name]
            let arrSel = arrSelector.range[item.Name]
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
        default: 
          break
        }

        //单选类 radio button

        let each = ''
        switch (item.Type) {
        case 12:
          each = `"${item.Name}":'${val}',`
          break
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
          let cType
          let cTValue = arrText[item.Name]
          let arrSel16 = arrSelector.range[item.Name]
          for (let i in arrSel16) {
            if (i == arrSelectorVal[item.Name]) {
              cType = arrSel16[i].ID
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
      settings = settings.lastIndexOf(',') > -1 ? `${settings.substring(0, settings.lastIndexOf(','))}}` : '{ }'

      self.setData({
        settings: settings,
      })
      console.log(settings)

      if (!common.isNullOrEmpty(settings) && !settings) {
        //util.mcDialog('')
        return false
      }
      let postData = {
        MallID: getApp().globalData.mallId,
        MallCardID: self.data.mallCardID,
        mcSetting: settings,
        OauthID: '',
        DataSource: 3,
      }
      if(this.data.isRealName) {
        const {arrText: {UserName, Credentials}, arrSelector: {selectVal}} = this.data

        if(String(selectVal.Credentials) === '0') {
          if(!await this.realNameVerify({
            idCard: Credentials,
            name: UserName,
          })) {
            this.setData({
              disabled: '',
            })
            return
          }
        }
      }

      wx.showLoading({
        title: '资料提交中',
      })
      common.invokeAPI(`${api.ApiRootUrl_User}user/PostUser`, postData, {
        successCallback: function () {
          wx.hideLoading()
          common.showToast('提交成功')
          if(self.data.isRealName && String(self.data.arrSelector?.selectVal?.Credentials) !== '0') {
            self.setData({
              showRealNamePop: true,
            })
          }else{
            setTimeout(() => {  
              self.goBack()
            }, 1000)
          }
          
        },
        errorCallback: function (res) {
          common.showToast(res.e)
          self.setData({
            disabled: false,
          })
        },
      })
    },
    goBack () {
      if(this.options.cu) {
        common.goRoutePage(decodeURIComponent(decodeURIComponent(this.options.cu)))
      }else{
        wx.navigateBack({
          delta: 1,
        })
      }
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {
      let self = this
      setTimeout(function () {}, 800)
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
    onHide: function () {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {},
  })
)
