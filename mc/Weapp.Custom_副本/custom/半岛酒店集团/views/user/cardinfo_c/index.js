// views/user/obc/index/index.js
const master = require('../../../utils/app/master.js')
const api = require('../../../utils/config/api.js')
const common = require('../../../utils/common.js')
const siteCommon = require('../../../utils/config/site.js')
import initAreaPicker, { getAreaData, showAreaPicker } from '../../../template/AreaPicker/index'

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      mallCardID: '',
      userInfo: {
        firstName: '',
        lastName: '',
        title: '',
        titleRange: [],
        titleIndex: '',
        titlePlaceHolder: '',
        birthday: '',
        birthdayPlaceHolder: '',
        birthdayIsCanModify: false,
        source: '',
        sourceRange: [],
        sourceIndex: '',
        sourcePlaceHolder: '',
        areaPlaceHolder: '',
      },
      switch1Checked: true,
      switch2Checked: true,
      step: 1,
      infoList: [
        {
          img: 'https://i1.mallcoo.cn/sp_mall/70y7z9cc-b2e2-4603-9c44-bcfa72299e26.png',
          img_selected: 'https://i1.mallcoo.cn/sp_mall/74ycz767-abba-4666-a810-acdfa2de3afd.png',
          txt1: '餐饮服务',
          txt2: '与时令菜单',
          select: false,
        },
        {
          img: 'https://i1.mallcoo.cn/sp_mall/7cybzbd5-2721-469e-9b26-eee6b9d1efe9.png',
          img_selected: 'https://i1.mallcoo.cn/sp_mall/73yfz3ca-eb20-4bb4-ad92-14ef9ca17019.png',
          txt1: '酒店客房',
          txt2: '住宿礼遇',
          select: false,
        },
        {
          img: 'https://i1.mallcoo.cn/sp_mall/78y7zadc-7e28-45fa-aec8-3b654bf39000.png',
          img_selected: 'https://i1.mallcoo.cn/sp_mall/7by6z2df-8feb-4049-a5de-6898925803db.png',
          txt1: '水疗中心',
          txt2: '活动套餐',
          select: false,
        },
        {
          img: 'https://i1.mallcoo.cn/sp_mall/71y9zf40-8760-4600-bdd4-805d7bcb5e78.png',
          img_selected: 'https://i1.mallcoo.cn/sp_mall/7aybz2db-5ea7-4be6-a093-8558a18f9296.png',
          txt1: '健身中心',
          txt2: '训练卡项',
          select: false,
        },
        {
          img: 'https://i1.mallcoo.cn/sp_mall/76y8zf7e-4742-49a0-aa0f-0e866094b683.png',
          img_selected: 'https://i1.mallcoo.cn/sp_mall/7ey3z23f-6f5e-42af-87a6-268baf5fd6d1.png',
          txt1: '精品廊',
          txt2: '活动礼遇',
          select: false,
        },
        {
          img: 'https://i1.mallcoo.cn/sp_mall/70y0z061-e775-4788-89e8-536dc6851577.png',
          img_selected: 'https://i1.mallcoo.cn/sp_mall/70y9za83-d74d-4c5d-90ca-e98208cefb70.png',
          txt1: '年节礼品',
          txt2: '(粽子、月饼等)',
          select: false,
        },
      ],
      infoBt: false,
      hobbyList: [
        {
          img: 'https://i1.mallcoo.cn/sp_mall/71y9zf40-8760-4600-bdd4-805d7bcb5e78.png',
          img_selected: 'https://i1.mallcoo.cn/sp_mall/7aybz2db-5ea7-4be6-a093-8558a18f9296.png',
          txt1: '生活健康',
          txt2: '生活方式',
          select: false,
        },
        {
          img: 'https://i1.mallcoo.cn/sp_mall/76y8zf7e-4742-49a0-aa0f-0e866094b683.png',
          img_selected: 'https://i1.mallcoo.cn/sp_mall/7ey3z23f-6f5e-42af-87a6-268baf5fd6d1.png',
          txt1: '时尚精品',
          txt2: '与汽车',
          select: false,
        },
        {
          img: 'https://i1.mallcoo.cn/sp_mall/78y3za62-ad91-4294-a584-8acad5f6fdb2.png',
          img_selected: 'https://i1.mallcoo.cn/sp_mall/79ybz646-ba77-4e75-9e02-978e28962172.png',
          txt1: '品味美食',
          txt2: '与美酒',
          select: false,
        },
        {
          img: 'https://i1.mallcoo.cn/sp_mall/7dy6z0be-a78b-4f6f-b357-bca86c7dd1de.png',
          img_selected: 'https://i1.mallcoo.cn/sp_mall/7dydze6b-5636-4537-a238-de171cf48aca.png',
          txt1: '影视音乐',
          txt2: '综合娱乐',
          select: false,
        },
        {
          img: 'https://i1.mallcoo.cn/sp_mall/76yczf0b-2295-4a0e-9171-402857f99d98.png',
          img_selected: 'https://i1.mallcoo.cn/sp_mall/7by6zf24-7879-47eb-addf-96a894c261cf.png',
          txt1: '艺术鉴赏',
          txt2: '交流活动',
          select: false,
        },
        {
          img: 'https://i1.mallcoo.cn/sp_mall/79y5z961-0f1c-495b-b25b-dc850e0390f6.png',
          img_selected: 'https://i1.mallcoo.cn/sp_mall/73yfz67b-64b3-4bf3-b931-e4486f132dda.png',
          txt1: '亲子家庭',
          txt2: '互动活动',
          select: false,
        },
      ],
      hobbyBt: false,
      isDeleShow: false, //删除弹框显示隐藏
      isUserAccountLogout: false,
      requiredFieldsList: [],
      agreement1: `${getApp().globalData.domain}a/content/${getApp().globalData.mallId}/article/detail?id=31686`,//半岛臻伴条款及细则
      agreement2: `${getApp().globalData.domain}a/content/${getApp().globalData.mallId}/article/detail?id=31687`,//资料隐私与安全政策
      redirectUrl: ''
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: async function(options) {
      wx.showLoading({
        title: '加载中',
      })
      this.checkUserByMobile()
      this.getMallConfig()
      this.setData({
        redirectUrl: options.redirectUrl ? decodeURIComponent(options.redirectUrl) : ''
      })
    },
    //获取修改资料字段
    checkUserByMobile: function() {
      let self = this
      let mobile =
        !common.isNullOrEmpty(common.getCookie(siteCommon.Cookie_Mobile)) && common.getCookie(siteCommon.Cookie_Mobile) != 'null'
          ? common.getCookie(siteCommon.Cookie_Mobile)
          : ''
      self.setData({
        mobile: mobile,
      })

      self.bindCardFieldsList()
    },
    getMallConfig: function() {
      var that = this
      common.invokeAPI(
        api.ApiRootUrl_User + 'MallCardSetting/GetMallCardSettingAndMallConfig',
        {
          MallID: getApp().globalData.mallId,
        },
        {
          successCallback: function(res) {
            if (res.m == 1) {
              that.setData({
                isUserAccountLogout: res.d.IsUserAccountLogout,
              })
            }
          },
        },
      )
    },
    bindCardFieldsList: function() {
      let self = this
      common.invokeAPI(
        api.UserGetMallMemberCardSetting,
        {
          MallID: getApp().globalData.mallId,
          SNSType: 0, //应用平台类型（微信、支付宝、Web、Android、IOS）3 微信 6 支付宝 其他0
        },
        {
          successCallback: function(res) {
            let requiredFieldsList = res.d.RequiredFieldsList
            let userInfo = self.data.userInfo
            let mallCardID = res.d.MallCardID
            requiredFieldsList.forEach(ele => {
              switch (ele.Name) {
                case 'Birthday':
                  userInfo.birthday = ele.Value
                  if (!ele.Value) {
                    userInfo.birthdayIsCanModify = true
                  }
                  userInfo.birthdayPlaceHolder = !userInfo.birthday && ele.PlaceHolder ? ele.PlaceHolder.replaceAll('(必填)', '') : ''
                  break
                case 'ProvincialAreas':
                  let areasValue = self.handleAddressDataIsNull(ele.Value)
                    ? ele.IsDefaultValue
                      ? self.handleAddressDataIsNull(ele.DefaultValue)
                        ? ''
                        : ele.DefaultValue
                      : ''
                    : ele.Value
                  let areasData
                  if (!common.isNullOrEmpty(areasValue) && areasValue.length > 5) {
                    areasData = JSON.parse(String(areasValue))
                    if (areasData?.ProvinceID > 0 && areasData?.CityID > 0) {
                      let districtsID = areasData.DistrictsID ? areasData.DistrictsID : ''
                      self.data.areaPicker.codes = areasData.ProvinceID + ' ' + areasData.CityID + ' ' + districtsID
                      self.data.areaPicker.selected = [
                        { code: areasData.ProvinceID, name: areasData.Province },
                        { code: areasData.CityID, name: areasData.City },
                        { code: areasData.DistrictsID, name: areasData.Districts },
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
                      if (areasData && areasData.ProvinceID > 0 && areasData.CityID > 0) {
                        let districts = areasData.Districts ? areasData.Districts : ''
                        self.setData({
                          'areaPicker.address': areasData.Province + ' ' + areasData.City + ' ' + districts,
                        })
                      }
                    }
                  })
                  userInfo.areaPlaceHolder = !areasValue && ele.PlaceHolder ? ele.PlaceHolder.replaceAll('(必填)', '') : ''
                  break
                case 'Remark10':
                  userInfo.firstName = ele.Value
                  break
                case 'Remark11':
                  userInfo.lastName = ele.Value
                  break
                case 'Remark12':
                  userInfo.titleRange = ele.OptionsRelationsCModel.map(item => {
                    return item.Name
                  })
                  userInfo.title = ele.Value || ele.DefaultValue
                  if (userInfo.title) {
                    userInfo.titleIndex = userInfo.titleRange.findIndex(f => f == userInfo.title)
                  }
                  userInfo.titlePlaceHolder = !userInfo.title && ele.PlaceHolder ? ele.PlaceHolder.replaceAll('(必填)', '') : ''
                  break
                case 'Remark13':
                  userInfo.sourceRange = ele.OptionsRelationsCModel.map(item => {
                    return item.Name
                  })
                  userInfo.source = ele.Value || ele.DefaultValue
                  if (userInfo.source) {
                    userInfo.sourceIndex = userInfo.sourceRange.findIndex(f => f == userInfo.source)
                  }
                  userInfo.sourcePlaceHolder = !userInfo.source && ele.PlaceHolder ? ele.PlaceHolder.replaceAll('(必填)', '') : ''
                  break
                case 'Remark14':
                  self.initListValue('infoList', ele.Value)
                  break
                case 'Remark15':
                  self.initListValue('hobbyList', ele.Value)
                  break
              }
            })
            self.setData({ userInfo, requiredFieldsList, mallCardID })
            wx.hideLoading()
          },
        },
      )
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
    bindPickerChange(e) {
      let type = e.currentTarget.dataset.type
      let value = e.detail.value
      let userInfo = this.data.userInfo
      switch (type) {
        case 'title':
          userInfo.titleIndex = value
          userInfo.title = userInfo.titleRange[value]
          break
        case 'source':
          userInfo.sourceIndex = value
          userInfo.source = userInfo.sourceRange[value]
          break
      }
      this.setData({
        userInfo,
      })
    },
    //日期控件
    bindDateChange: function(e) {
      this.setData({
        'userInfo.birthday': e.detail.value,
      })
    },
    infoSelect(e) {
      let index = e.currentTarget.dataset.index
      let infoList = this.data.infoList
      infoList[index].select = !infoList[index].select
      let infoBt = infoList.findIndex(f => f.select) > -1
      this.setData({
        infoList,
        infoBt,
      })
    },

    hobbySelect(e) {
      let index = e.currentTarget.dataset.index
      let hobbyList = this.data.hobbyList
      hobbyList[index].select = !hobbyList[index].select
      let hobbyBt = hobbyList.findIndex(f => f.select) > -1
      this.setData({
        hobbyList,
        hobbyBt,
      })
    },
    nextStep() {
      if (!this.data.userInfo.title) {
        common.showToast('请选择称谓')
        return
      }
      if (!this.data.userInfo.birthday) {
        common.showToast('请选择生日日期')
        return
      }
      if (!this.data.areaPicker.codes) {
        common.showToast('请选择注册地区')
        return
      }
      if (!this.data.userInfo.source) {
        common.showToast('请选择信息来源')
        return
      }
      let step = this.data.step
      step++
      this.setData({
        step,
      })
    },
    nextQues() {
      if (this.data.infoBt) {
        let step = this.data.step
        step++
        this.setData({
          step,
        })
      }
    },
    deletap: function() {
      this.setData({
        isDeleShow: true,
      })
    },

    confirmcancel: function() {
      this.setData({
        isDeleShow: false,
      })
    },
    confirmdele: function() {
      let self = this
      var requestData = {
        UserID: common.getUid(),
        OpenID: getApp().globalData.appId,
        MiniOpenID: common.getWxOpenId(),
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(api.ApiRootUrl_LiteApp + 'User/WxMinLoginOff', requestData, {
        successCallback: function(res) {
          if (res.m == 1) {
            common.removeCookie(siteCommon.Cookie_TokenName)
            common.removeCookie(siteCommon.Cookie_UidName)
            common.removeCookie(siteCommon.Cookie_WxOpenIDName) //清除所有的wxopenid
            common.removeCookie(siteCommon.Cookie_Mobile)
            common.removeCookie(siteCommon.Cookie_MiniProgramUnionIDName)
            // common.removeCookie(siteCommon.Cookie_MiniProgramOpenIDName);
            common.setCookie(siteCommon.Cookie_User_Checkin_Group, '0')
            common.goRoutePage(self.domain + 'a/user/' + getApp().globalData.mallId + '/center', 'reLaunch')
          }
        },
        errorCallback: function(res) {
          console.log('errorCallback = ' + JSON.stringify(res))
          common.showToast(res.e)
        },
      })
    },
    submit() {
      if (this.data.hobbyBt) {
        let requiredFieldsList = this.data.requiredFieldsList
        let userInfo = this.data.userInfo
        let settings = '{'
        let each = ''
        requiredFieldsList.forEach(ele => {
          switch (ele.Name) {
            case 'Birthday':
              each = `"${ele.Name}":"${userInfo.birthday}",`
              break
            case 'ProvincialAreas':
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
              each = `"${ele.Name}":\'${strArea}',`
              break
            case 'Remark10':
              each = `"${ele.Name}":"${userInfo.firstName}",`
              break
            case 'Remark11':
              each = `"${ele.Name}":"${userInfo.lastName}",`
              break
            case 'Remark12':
              each = `"${ele.Name}":"${userInfo.title}",`
              break
            case 'Remark13':
              each = `"${ele.Name}":"${userInfo.source}",`
              break
            case 'Remark14':
              each = `"${ele.Name}":"${this.getListValue(this.data.infoList)}",`
              break
            case 'Remark15':
              each = `"${ele.Name}":"${this.getListValue(this.data.hobbyList)}",`
              break
          }
          settings += each
        })
        settings = settings.lastIndexOf(',') > -1 ? settings.substring(0, settings.lastIndexOf(',')) + '}' : '{ }'

        let postData = {
          MallID: getApp().globalData.mallId,
          MallCardID: this.data.mallCardID,
          mcSetting: settings,
          OauthID: '',
          DataSource: 3,
        }
        wx.showLoading({
          title: '资料提交中',
        })
        let that = this
        common.invokeAPI(api.ApiRootUrl_User + 'user/PostUser', postData, {
          successCallback: function(data) {
            wx.hideLoading()
            common.showToast('提交成功')
            let  url = that.data.redirectUrl ? that.data.redirectUrl : `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/center`
            setTimeout(() => {
              common.goRoutePage(url, 'reLaunch')
            }, 1000)
          },
          errorCallback: function(res) {
            common.showToast(res.e)
          },
        })
      }
    },
    initListValue(type, value) {
      if (!value) {
        return
      }
      let list = type == 'infoList' ? this.data.infoList : this.data.hobbyList
      let bt = type == 'infoList' ? 'infoBt' : 'hobbyBt'
      let valueList = value.split(',')
      list.forEach(ele => {
        valueList.forEach(item => {
          if (item == `${ele.txt1}${ele.txt2}`) {
            ele.select = true
          }
        })
      })
      this.setData({
        [type]: list,
        [bt]: true,
      })
    },
    getListValue(list) {
      let value = ''
      list.forEach(ele => {
        value += ele.select ? `${ele.txt1}${ele.txt2},` : ''
      })
      value = value.substring(0, value.lastIndexOf(','))
      return value
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      initAreaPicker({})
    },

    /**
     * 点击地址选择框的确定按钮
     */
    cfmbtap: function() {
      this.setData({
        'areaPicker._bottom': '-100%',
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
      // let ismodify = e.currentTarget.dataset.isdisable
      // if (ismodify) {
      //   return
      // }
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

    backStep() {
      let step = this.data.step
      step--
      this.setData({
        step,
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
