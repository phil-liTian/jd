// views/user/obc/index/index.js
const master = require('../../../../utils/app/master.js')
const api = require('../../../../utils/config/api.js')
const common = require('../../../../utils/common.js')
const siteCommon = require('../../../../utils/config/site.js')
const tdSdk = require('../../../../utils/util/tdSdk.js')
const app = getApp()
import initAreaPicker, { getAreaData, showAreaPicker } from '../../../../template/AreaPicker/index'
const Card = require('./card.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      // 表单1、卡列表2
      flow: 1,
      // 开绑卡1、换卡2
      actType: 1,
      // 开卡表单1，绑卡表单
      formType: 1,
      // 微信会员卡
      wxCard: 0,
      // 开卡|绑卡
      title: '开卡',
      mobile: '',
      mallCardSetting: {
        HavePassword: false,
        IsThirdCRM: false,
        IsOpenCard: false,
        IsBindCard: false,
        RequiredFieldsList: [],
        BindCardFieldsList: [],
      },
      bindCardFieldsList: {},
      btnName: '完成开卡',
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
      disabled: 'disabled',
      redirectUrl: '',
      // 配置加载状态(默认加载中)
      configLoading: true,
      params: {
        isGoSuccessPage: 1,
        businessSourceID: 0, //业务来源ID
        businessSourceData: null, //业务来源自定义数据
      },
      //微信模板消息数据配置
      subscribeMessageConfig: [
        {
          msgkey: 200,
          template: null,
        },
        {
          msgkey: 201,
          template: null,
        },
      ],

      // 卡列表页数据
      cardNo: '',
      refID: '',
      bindCardField: [],
      thirdCardList: [],
      cardSelectedIndex: 0,
      selCardNo: '',
      acceptAgreementData: {},
      riskVerifyData: {}, // 风控校验参数
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: async function(options) {
      wx.showLoading({
        title: '加载中',
      })
      let redirectUrl = options.redirectUrl || ''
      redirectUrl = decodeURIComponent(redirectUrl)
      common.setCookie(siteCommon.Cookie_User_Login_BackUrl, encodeURIComponent(redirectUrl))
      let opsdata = common.addParametsForLoginAndOpencard(getCurrentPages(), redirectUrl, options)
      let cookieRedirectUrl = common.getCookie(siteCommon.Cookie_User_Login_BackUrl)
      if (!redirectUrl && !!cookieRedirectUrl) {
        redirectUrl = decodeURIComponent(cookieRedirectUrl)
      }

      common.removeCookie(siteCommon.Cookie_User_OBC_RefID)

      // 微信会员卡
      if (options.wxCard === '1') {
        const agre = JSON.parse(options.acceptAgreementData) || {}
        this.setData({ wxCard: 1, acceptAgreementData: { agreementShowType: agre.agreementShowType, agreementIDList: agre.agreementIDList } })
      } else {
        // 经典开卡下，密码页回退，清理缓存省市区错误}符号导致json解析报错
        common.removeCookie(siteCommon.Cookie_User_OBC_Settings)
        if (!common.getCookie(siteCommon.Cookie_Mobile)) {
          wx.redirectTo({
            url: '/views/user/user/bindmobile/bindmobile?_type=obc&redirectUrl=' + encodeURIComponent(redirectUrl),
          })
          return
        }
      }

      this.setData({
        mobile: common.getCookie(siteCommon.Cookie_Mobile),
        redirectUrl: redirectUrl,
        params: {
          businessSourceID: opsdata.ops_id || 0,
          businessSourceData: opsdata.ops_data || '',
          isGoSuccessPage: options.isGoSuccessPage == 0 ? 0 : 1,
        },
      })
      await this.getMallCardSetting()
      // 确定流程, a.开绑  b.换
      // 开卡表单（开）
      // 绑卡表单、列表（绑|换） CRM
      wx.hideLoading()
      const cardSetting = this.data.mallCardSetting
      // 第三方CRM
      if (cardSetting.IsThirdCRM) {
        if (options._type === 'changecard') {
          this.setData({ actType: 2 })
        }
        // 绑卡&&未开启绑卡按钮
        if (options._type !== 'changecard' && !cardSetting.IsBindCard) {
          this.formFn()
          return
        }
        this.formFn2()
      } else {
        // 常规开卡
        this.formFn()
      }
    },

    // 以数字和字母开头
    startsWithLetterOrNumber(str) {
      const regex = /^[A-Z0-9]/
      return regex.test(str)
    },

    // 开卡表单流程
    formFn: function() {
      const cardSetting = this.data.mallCardSetting
      this.setData({ formType: 1, title: this.data.wxCard ? '开卡字段补充' : '开卡' })
      if (!cardSetting.IsOpenCard) {
        common.showToast('会员卡开卡按钮未开启')
        return
      }
      if (cardSetting.RequiredFieldsList.length === 0) {
        Card.checkMallCard(this)
      } else {
        this.showFields(cardSetting.RequiredFieldsList)
      }
    },
    // 绑卡表单流程
    formFn2: async function() {
      const cardSetting = this.data.mallCardSetting
      this.setData({ formType: 2, title: this.data.actType !== 2 ? '绑卡' : '换卡' })
      const flag = await Card.getCardList(this)
      if (flag) {
        this.setData({ flow: 2 })
      } else {
        if (cardSetting.BindCardFieldsList.length !== 0) {
          this.showFields(cardSetting.BindCardFieldsList)
        } else {
          this.formFn()
        }
      }
    },
    // 获取商场配置
    getMallCardSetting: function() {
      let self = this
      return new Promise(function(resolve) {
        common.invokeAPI(
          api.UserGetMallCardSetting,
          { MallID: getApp().globalData.mallId },
          {
            successCallback: function(res) {
              self.setData({
                'mallCardSetting.HavePassword': res.d.HaveAppPassword,
                'mallCardSetting.IsThirdCRM': res.d.IsThirdCRM,
                'mallCardSetting.IsOpenCard': res.d.IsThirdCRM ? res.d.IsOpenCard : true,
                'mallCardSetting.IsBindCard': res.d.IsBindCard,
                'mallCardSetting.RequiredFieldsList': res.d.RequiredFieldsList,
                'mallCardSetting.BindCardFieldsList': res.d.BindCardFieldsList,
                btnName: !self.data.wxCard && res.d.HaveAppPassword ? '下一步' : '完成开卡',
              })
              resolve()
            },
            errorCallback: function() {
              resolve()
            },
          }
        )
      })
    },
    // 展示开卡字段
    showFields(openCardList) {
      // 先从缓存里看是否有来自其他地方（微信会员卡开卡字段）提前缓存的用户信息
      const userInfo = JSON.parse(common.getCookie(siteCommon.Cookie_User_OBC_Settings) || '{}')
      // 将缓存里的用户信息赋值给openCardList的初始值Value字段中
      openCardList = openCardList.map(item => {
        if (userInfo[item.Name]) {
          item.Value = userInfo[item.Name]
        }
        return item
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
            this.setData({
              ['arrText.' + item.Name]: item.Value,
            })
            break
          case 2:
            let Hidden = item.name + 'Hidden'
            item.Hidden = true
            this.setData({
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
            this.setData({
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
            break
          //多选类 checkbox
          case 13:
            this.setData({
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
      //多级联动下拉框 end

      this.setData({
        arrDate: dateObj,
        'arrSelector.range': selectorObj,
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
              this.setData({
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
              let idlistmore = activeValue.split(',')
              for (let j in idlistmore) {
                this.bindMultiSelectorTap({ currentTarget: { dataset: { boxname: item.Name, id: idlistmore[j] } } })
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
              this.bindDateChange({ currentTarget: { dataset: { name: item.Name } }, detail: { value: activeValue } })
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
              let value = ''
              for (let j = 0; j < item.OptionsRelationsCModel.length; j++) {
                let itemarr = item.OptionsRelationsCModel[j]
                if (itemarr.ID == activeValue) {
                  value = j
                }
              }
              this.changeSelectorRange({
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
              this.setData({
                ['arrPhoto.Photo.' + item.Name]: item.Value,
              })
            }
            break
          //省市区选择
          case 12:
            var activeValue = common.isNullOrEmpty(item.Value)
              ? item.IsDefaultValue
                ? this.handleAddressDataIsNull(item.DefaultValue)
                  ? ''
                  : item.DefaultValue
                : ''
              : item.Value
            var dataare
            if (!common.isNullOrEmpty(activeValue) && activeValue.length > 5) {
              dataare = JSON.parse(String(activeValue))
              if (dataare.ProvinceID > 0 && dataare.CityID > 0) {
                let districtsID = dataare.DistrictsID ? dataare.DistrictsID : ''
                this.data.areaPicker.codes = dataare.ProvinceID + ' ' + dataare.CityID + ' ' + districtsID
                this.data.areaPicker.selected = [
                  { code: dataare.ProvinceID, name: dataare.Province },
                  { code: dataare.CityID, name: dataare.City },
                  { code: dataare.DistrictsID, name: dataare.Districts },
                ]
                this.setData({
                  areaPicker: this.data.areaPicker,
                })
              }
            }
            getAreaData(isAreasWrong => {
              if (isAreasWrong) {
                this.setData({
                  'areaPicker.address': '',
                  'areaPicker.codes': '',
                  'areaPicker.selected': '',
                })
              } else {
                if (dataare && dataare?.ProvinceID > 0 && dataare?.CityID > 0) {
                  let districts = dataare.Districts ? dataare.Districts : ''
                  this.setData({
                    'areaPicker.address': dataare.Province + ' ' + dataare.City + ' ' + districts,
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
              let idlistmore = activeValue.split(',')
              for (let j in idlistmore) {
                this.bindCheckboxTap({ currentTarget: { dataset: { boxname: item.Name, id: idlistmore[j] } } })
              }
            }
            break
          case 15:
            var activeValue = common.isNullOrEmpty(this.handleMutipleValueIsNull(item.Value))
              ? item.IsDefaultValue
                ? common.isNullOrEmpty(item.DefaultValue)
                  ? ''
                  : item.DefaultValue
                : ''
              : item.Value
            if (!common.isNullOrEmpty(activeValue) && activeValue.length > 5) {
              let strvalue = String(activeValue)
              try {
                let dataare = JSON.parse(String(activeValue))
                let diss = common.isNullOrEmpty(dataare.Districts) ? '' : dataare.Districts
                let address = dataare.Province + ' ' + dataare.City + ' ' + diss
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

                this.confirmMultiDropdownPicker({ currentTarget: { dataset: { name: item.Name } }, detail: { address: address, selected: selected } })
              } catch (e) {}
            }
            break
          case 16:
            item.PlaceHolder1 = `请选择证件类型${item.IsMust ? '(必填)' : ''}`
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
                this.setData({
                  ['arrText.' + item.Name]: valAll[1],
                })
                this.changeSelectorRange({ currentTarget: { dataset: { name: item.Name } }, detail: { value: common.isNullOrEmpty(value) ? '-1' : value } })
              }
            }
            break
        }
      }
      this.setData({
        configLoading: false,
        disabled: false,
        bindCardFieldsList: openCardList,
      })
    },
    // 提交按钮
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
    //多级下拉组件返回value 为的对象值为null 视为没有值可以继续选择
    handleMutipleValueIsNull(Value) {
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
    handleAddressDataIsNull(item) {
      let noRegionData = true
      if (!common.isNullOrEmpty(item) && item?.length > 5) {
        let dataitem = JSON.parse(String(item))
        if (dataitem.ProvinceID > 0 && dataitem.CityID > 0) {
          noRegionData = false
        }
      }
      return noRegionData
    },
    // 提交表单
    submitData: async function() {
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
      for (let item of cardFieldsList) {
        let val = ''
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
              let arrRegionArea = self.data.areaPicker.selected
              if (!arrRegionArea) {
                self.setData({
                  disabled: false,
                })
                common.showToast('请选择' + item.Desc)
                return false
              }
              let strArea = '{'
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
              if (common.isNullOrEmpty(val) || (!self.startsWithLetterOrNumber(val) && val?.length < 7)) {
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
              let multiDropdownList = self.data.arrMultiDropdown.selectVal
              if (multiDropdownList == null || !multiDropdownList.hasOwnProperty(item.Name)) {
                self.setData({
                  disabled: false,
                })
                common.showToast('请选择' + item.Desc)
                return false
              }
              for (let key in multiDropdownList) {
                if (key == item.Name) {
                  let arrRegionArea = multiDropdownList[key].selected
                  if (!arrRegionArea) {
                    self.setData({
                      disabled: false,
                    })
                    common.showToast('请选择' + item.Desc)
                    return false
                  }
                  let strArea = '{'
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
              let val1 = arrText[item.Name]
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
              var arrSel = arrSelector.range[item.Name]
              for (let i in arrSel) {
                if (i == arrSelectorVal[item.Name]) {
                  val = arrSel[i].ID
                }
              }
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
              let multiDropdownList = self.data.arrMultiDropdown.selectVal
              for (let key in multiDropdownList) {
                if (key == item.Name) {
                  let arrRegionArea = multiDropdownList[key].selected
                  let strArea = '{'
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
                }
              }
              let val1 = arrText[item.Name]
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
            if (item.Type == 10 || item.Type == 4 || item.Type == 5 || item.Type == 7 || item.Type == 14 || item.Type == 15 || item.Type == 12) {
            } else if (val.length >= item.MinLength && val.length <= item.MaxLength) {
            } else {
              if ((item.Type === 13 && !self.startsWithLetterOrNumber(val)) || item.Type !== 13) {
                self.setData({
                  disabled: false,
                })
                common.showToast(item.Desc + '的指定长度为' + item.MinLength + '至' + item.MaxLength)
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

        let each = ''
        switch (item.Type) {
          case 12:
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
            let cType
            let cTValue = arrText[item.Name]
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
        console.log(item)
      }
      settings = settings.lastIndexOf(',') > -1 ? settings.substring(0, settings.lastIndexOf(',')) + '}' : '{ }'
      self.setData({
        settings: settings,
      })

      await self.requestSubscribeMessageByMsgkey(200)
      if (this.data.formType === 1) {
        Card.checkMallCard(this)
      } else {
        const flag = await Card.getCardList(this)
        if (!flag) {
          // common.showToast('没有找到会员卡，将为您走开卡流程')
          setTimeout(() => {
            this.formFn()
          }, 1000)
        }
      }
    },

    //选择卡
    bindChooseCard: function(e) {
      this.setData({
        cardSelectedIndex: e.currentTarget.dataset.index,
        selCardNo: e.currentTarget.dataset.cardno,
      })
      common.setCookie(siteCommon.Cookie_User_OBC_RefID, e.currentTarget.dataset.refid)
    },
    // 卡列表提交
    submit: function() {
      const cardSetting = this.data.mallCardSetting
      this.setData({
        disabled: 'disabled',
      })
      let settings = '{}'
      if (this.data.cardNo != '') {
        const cardIndex = this.data.cardSelectedIndex
        const cardList = this.data.bindCardField[cardIndex]
        settings = JSON.stringify(cardList)
        this.setData({
          settings: settings,
          refID: cardList.RefID,
        })
        common.setCookie(siteCommon.Cookie_User_OBC_Settings, settings)
      }

      if (this.data.actType === 2) {
        Card.classic.chooseCard(this)
        return
      }

      if (this.data.wxCard) {
        Card.wxcard.openCard(this)
      } else {
        if (cardSetting.HavePassword) {
          wx.redirectTo({
            url: `/views/user/obc/password/password?${this._formatParams()}`,
          })
        } else {
          Card.classic.openOrBindCard(this)
        }
      }
    },

    _formatParams() {
      const { businessSourceID, businessSourceData, isGoSuccessPage } = this.data.params
      let params = {
        redirectUrl: this.data.redirectUrl,
        isGoSuccessPage,
        wxCard: this.data.wxCard,
      }
      if (businessSourceID != 0) {
        params._ops_id = businessSourceID
      }
      if (!common.isNullOrEmpty(businessSourceData)) {
        params._ops_data = decodeURIComponent(businessSourceData)
      }
      return common.objToQueryString(params)
    },
    //绑定多级下拉框的选项值
    bindMultiDropdownRange: function(e) {
      let id = e.currentTarget.dataset.id
      this.selectComponent('#' + id).showMultiDropDown()
    },

    //多级下拉框选中值
    confirmMultiDropdownPicker: function(e) {
      if (!e) {
        return false
      }

      let name = e.currentTarget.dataset.name
      this.setData({
        ['arrMultiDropdown.selectVal.' + name + '.address']: e.detail.address,
        ['arrMultiDropdown.selectVal.' + name + '.codes']: e.detail.codes,
        ['arrMultiDropdown.selectVal.' + name + '.selected']: e.detail.selected,
      })
    },

    //绑定下拉框的选项值
    bindSelectorRange: function(e) {
      let self = this
      self.setData({
        arrSelectorIndex: 1,
      })
    },

    //多选类
    bindMultiSelectorTap: function(e) {
      let self = this
      let ismodify = e.currentTarget.dataset.isdisable
      if (ismodify) {
        return
      }
      let target = e.currentTarget.dataset.boxname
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
      }
      self.setData({
        ['multiSelector.range.' + target]: resArr,
        ['multiSelector.selectVal.' + target]: idList,
      })
    },

    //修改下拉框选值
    changeSelectorRange: function(e) {
      let self = this
      let ismodify = e.currentTarget.dataset.isdisable
      if (ismodify) {
        return
      }
      let tarName = e.currentTarget.dataset.name
      let value = e.detail.value
      self.setData({
        ['arrSelector.selectVal.' + tarName]: value,
      })
    },
    tapkeybord: function(e) {
      let self = this
      let keybordid = e.currentTarget.id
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
    pickerinput: function() {
      wx.hideKeyboard()
      let self = this
      self.data.bindCardFieldsList.forEach((item, index) => {
        let platekeyBoardid = 'platekeyBoard' + index
        if (item.Type == 13 && !!self.selectComponent(`#${platekeyBoardid}`)) {
          self.selectComponent(`#${platekeyBoardid}`).hidePanel_N()
        }
      })
    },
    //获取输入框焦点
    inputFocus: function(e) {
      let self = this
      self.data.bindCardFieldsList.forEach((item, index) => {
        let platekeyBoardid = 'platekeyBoard' + index
        if (item.Type == 13 && !!self.selectComponent(`#${platekeyBoardid}`)) {
          self.selectComponent(`#${platekeyBoardid}`).hidePanel_N()
        }
      })
    },
    //单行文本
    bindText: function(e) {
      let self = this
      let tarName = e.currentTarget.id
      self.setData({
        ['arrText.' + tarName]: e.detail.value,
      })
    },

    //日期控件
    bindDateChange: function(e) {
      let self = this

      let tarName = e.currentTarget.dataset.name
      this.setData({
        ['arrDate.' + tarName]: e.detail.value,
      })
    },

    //车牌号
    _tapEvent: function(e) {
      let tarName = e.currentTarget.dataset.name
      let plateNo = e.detail.plateNo
      this.setData({
        ['arrPlateNo.' + tarName]: plateNo,
      })
    },

    //单选类 radio button
    bindRadioBtnTap: function(e) {
      let self = this
      let target = e.currentTarget.dataset.boxname
      let multiIDs = []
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
      let self = this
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
        ['arrCheckBox.selectVal.' + target]: idList,
        ['arrCheckBox.range.' + target]: resArr,
      })
    },

    //省市区
    hideAreaPicker: function(evet) {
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

    triggerRiskVerify(options) {
      this.selectComponent('#mcRiskPop').init({
        mobileScene: 1,
        versionScene: 'login',
        bizType: 'MEMBER',
        success: e => {
          const { type, data } = e
          if (type === 'success') {
            const { version, detail } = data
            if (version === 1) {
              this.data.riskVerifyData = {
                riskVerifyDto: {
                  scene: 1,
                  graphicType: 2,
                  graphicVcode: detail.graphicVcode,
                  keyword: detail.graphicVcodeKeyword,
                },
                ip: detail.ip,
              }
            } else if (version === 2) {
              this.data.riskVerifyData = {
                riskVerifyDto: {
                  verifySlideTokenCRequest: {
                    verifyToken: detail.verifySlideTokenCRequest.VerifyToken,
                    sessionId: detail.verifySlideTokenCRequest.SessionId,
                    appId: detail.verifySlideTokenCRequest.AppId,
                    sceneId: detail.verifySlideTokenCRequest.SceneId,
                    ip: detail.verifySlideTokenCRequest.IP,
                    clientType: detail.verifySlideTokenCRequest.ClientType,
                    userAgent: detail.verifySlideTokenCRequest.UserAgent,
                  },
                },
                ip: detail.ip,
              }
            }
            typeof options.success === 'function' && options.success()
          } else {
            typeof options.fail === 'function' && options.fail()
          }
        },
      })
    },
    resetRiskVerifyData() {
      this.data.riskVerifyData = {}
    },
    getRiskVerifyData() {
      return this.data.riskVerifyData
    },
    getTdVerifyData() {
      return new Promise(async resolve => {
        const res = await tdSdk.getTdTerminalInfo(this)
        let data = {}
        if (res && Object.keys(res)?.length) {
          data = {
            header: {
              'TD-Requested-BlackBox': res.black_box,
            },
          }
        }
        resolve(data)
      })
    },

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
  })
)
