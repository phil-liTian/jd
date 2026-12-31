const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
var siteCommon = require('../../../utils/config/site.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      windowHeight: getApp().globalData.windowHeight,
      inviteUid: '', //邀请人的UID
      inviteFrom: '', //邀请来源
      inViteAid: '', //邀请的活动ID
      inviteUserData: {}, //邀请人的信息
      isShow: false,
      ProtocolUrl: getApp().globalData.domain + 'a/custom/' + getApp().globalData.mallId + '/HL/Protocol', //getApp().globalData.domain + 'a/agreement/' + getApp().globalData.mallId, //二维码链接
      isAgree: true,
      showCountry: false, //10209 港汇恒隆 特殊处理
      hlType: 0, //1:港汇恒隆 2:皇城恒隆 3:
      hlStatus: 0, //昆明恒隆 定制 证件信息 选填
      cerTypeText: '证件类型',
      cerIDText: '证件号码',
      protocolText: '个人数据收集声明',
      objectArray: [
        {
          id: 100000000,
          name: '中国大陆居民身份证',
        },
        {
          id: 100000001,
          name: '港澳通行证',
        },
        {
          id: 100000002,
          name: '护照',
        },
        {
          id: 100000003,
          name: '香港居民身份证',
        },
        {
          id: 100000004,
          name: '军官证',
        },
        {
          id: 100000005,
          name: '其他',
        },
      ],
      objectSexArray: [
        {
          id: 1,
          name: '男',
        },
        {
          id: 2,
          name: '女',
        },
      ],
      countryArray: [
        {
          Code: 0,
          Name: '',
        },
      ],
      provinceArray: [
        {
          code: 0,
          name: '',
        },
      ],
      cityArray: [
        {
          code: 0,
          name: '',
        },
      ],
      areaArray: [
        {
          code: 0,
          name: '',
        },
      ],
      //表单数据
      form: {
        cerType: -1,
        sexType: -1,
        nowDate: '1985-01-01',
        countryType: 0,
        provinceType: 0,
        cityType: 0,
        areaType: 0,
        date: '',
        lastName: '',
        firstName: '',
        num: '',
        sexId: 0,
        cerId: 0,
        countryId: -1,
        provinceId: -1,
        cityId: -1,
        areaId: -1,
      },
      //时间数组
      birthArr: [
        [
          { label: '01', value: 1 },
          { label: '01', value: 1 },
          { label: '01', value: 1 },
        ],
        [{ label: '01', value: 1 }],
      ],
      birthIndex: [-1, -1],
      QRUrl: '',
      showContent: false,
      BGImage: 'http://i1.mallcoo.cn/sp_mall//60f5j9fe-eb08-4e9b-8314-ece8059b1bb7.png', //页面背景 //默认岩石云纹背景
      ActivityTitle: '', //页面头部富文本
      IsShowActivityTitle: false, //默认不显示富文本标题
      businessSourceID: 0,
      businessSourceData: '',
    },

    bindInputChange: function(e) {
      this.setData({
        [e.currentTarget.dataset.name]: e.detail.value,
        [e.currentTarget.dataset.id]: e.detail.value,
      })
    },
    bindInputIdCardChange: function(e) {
      var identityCard = e.detail.value
      var cerid = this.data.form.cerId
      if (cerid == 100000000) {
        //不能超过14位 =>不能超过18位
        if (identityCard.length > 18) {
          identityCard = identityCard.substring(0, 18)
        }

        var isRealIDNum = this.checkIDNum(identityCard)
        if (isRealIDNum === true) {
          var len = identityCard.length
          if (this.data.hlType == 2 || this.data.hlType == 1) {
            // 皇城 恒隆
            if (len == 18) {
              let strBirthday = identityCard.substr(6, 4) + '-' + identityCard.substr(10, 2) + '-' + identityCard.substr(12, 2)
              let m = parseInt(identityCard.substr(10, 2)) - 1
              let d = parseInt(identityCard.substr(12, 2)) - 1
              this.setData({
                birthIndex: [m, d],
                ['form.date']: strBirthday,
              })
            } else if (len == 15) {
              let strBirthday = '19' + identityCard.substr(6, 2) + '-' + identityCard.substr(8, 2) + '-' + identityCard.substr(10, 2)
              let m = parseInt(identityCard.substr(10, 2)) - 1
              let d = parseInt(identityCard.substr(12, 2)) - 1
              this.setData({
                birthIndex: [m, d],
                ['form.date']: strBirthday,
              })
            }
          } else {
            if (len == 18) {
              let strBirthday = identityCard.substr(10, 2) + '-' + identityCard.substr(12, 2)
              let m = parseInt(identityCard.substr(10, 2)) - 1
              let d = parseInt(identityCard.substr(12, 2)) - 1
              this.setData({
                birthIndex: [m, d],
                ['form.date']: strBirthday,
              })
            } else if (len == 15) {
              let strBirthday = identityCard.substr(8, 2) + '-' + identityCard.substr(10, 2)
              let m = parseInt(identityCard.substr(10, 2)) - 1
              let d = parseInt(identityCard.substr(12, 2)) - 1
              this.setData({
                birthIndex: [m, d],
                ['form.date']: strBirthday,
              })
            }
          }
        }
      }
      console.log(e.detail.value)
      this.setData({
        [e.currentTarget.dataset.name]: e.detail.value,
        [e.currentTarget.dataset.id]: e.detail.value,
      })
    },
    //证件选择
    bindInputCerChange: function(e) {
      var self = this
      let cerData = self.data.objectArray
      if (e.detail.value < 0) {
        return false
      }

      if (cerData[e.detail.value].id == 100000000) {
        self.setData({
          birthIndex: [-1, -1],
          ['form.date']: '',
        })

        var identityCard = self.data.form.num
        if (identityCard.length > 18) {
          identityCard = identityCard.substring(0, 18)
          self.setData({
            ['form.num']: identityCard,
          })
        }
        identityCard = self.data.form.num

        var isRealIDNum = self.checkIDNum(identityCard)
        if (isRealIDNum === true) {
          if (self.data.hlType == 2 || self.data.hlType == 1) {
            // 皇城 恒隆
            if (identityCard.length == 18) {
              let strBirthday = identityCard.substr(6, 4) + '-' + identityCard.substr(10, 2) + '-' + identityCard.substr(12, 2)
              let m = parseInt(identityCard.substr(10, 2)) - 1
              let d = parseInt(identityCard.substr(12, 2)) - 1
              this.setData({
                birthIndex: [m, d],
                ['form.date']: strBirthday,
              })
            } else if (identityCard.length == 15) {
              let strBirthday = '19' + identityCard.substr(6, 2) + '-' + identityCard.substr(8, 2) + '-' + identityCard.substr(10, 2)
              let m = parseInt(identityCard.substr(10, 2)) - 1
              let d = parseInt(identityCard.substr(12, 2)) - 1
              this.setData({
                birthIndex: [m, d],
                ['form.date']: strBirthday,
              })
            }
          } else {
            if (identityCard.length == 18) {
              let strBirthday = identityCard.substr(10, 2) + '-' + identityCard.substr(12, 2)
              let m = parseInt(identityCard.substr(10, 2)) - 1
              let d = parseInt(identityCard.substr(12, 2)) - 1
              this.setData({
                birthIndex: [m, d],
                ['form.date']: strBirthday,
              })
            } else if (identityCard.length == 15) {
              let strBirthday = identityCard.substr(8, 2) + '-' + identityCard.substr(10, 2)
              let m = parseInt(identityCard.substr(10, 2)) - 1
              let d = parseInt(identityCard.substr(12, 2)) - 1
              this.setData({
                birthIndex: [m, d],
                ['form.date']: strBirthday,
              })
            }
          }
        }
      }

      this.setData({
        [e.currentTarget.dataset.name]: e.detail.value,
        [e.currentTarget.dataset.id]: cerData[e.detail.value].id,
      })
    },
    //性别选择
    bindInpuSexChange: function(e) {
      var self = this
      let sexData = self.data.objectSexArray
      if (e.detail.value < 0) {
        return false
      }
      this.setData({
        [e.currentTarget.dataset.name]: e.detail.value,
        [e.currentTarget.dataset.id]: sexData[e.detail.value].id,
      })
    },
    //国家选择
    bindInpuCountryChange: function(e) {
      var self = this
      let countryData = self.data.countryArray
      if (e.detail.value < 0) {
        return false
      }
      if (countryData[e.detail.value].Code != 1037) {
        this.setData({
          ['form.provinceId']: -1,
          ['form.provinceType']: -1,
          ['form.cityId']: -1,
          ['form.cityType']: -1,
          ['form.areaId']: -1,
          ['form.areaType']: -1,
        })
      }
      this.setData({
        [e.currentTarget.dataset.name]: e.detail.value,
        [e.currentTarget.dataset.id]: countryData[e.detail.value].Code,
        showArea: self.data.needShowArea ? true : false,
      })
    },
    //省选择
    bindInpuProvinceChange: function(e) {
      var self = this
      let provinceData = self.data.provinceArray
      if (e.detail.value < 0) {
        return false
      }
      this.setData({
        [e.currentTarget.dataset.name]: e.detail.value,
        [e.currentTarget.dataset.id]: provinceData[e.detail.value].code,
        cityArray: provinceData[e.detail.value].sub,
        showArea: self.data.needShowArea ? true : false,
        ['form.cityId']: -1,
        ['form.cityType']: -1,
        ['form.areaId']: -1,
        ['form.areaType']: -1,
      })
    },
    //市选择
    bindInpuCityChange: function(e) {
      var self = this
      let cityData = self.data.cityArray
      if (e.detail.value < 0) {
        return false
      }
      let showArea = self.data.needShowArea
      if (cityData[e.detail.value].sub.length == 0) {
        showArea = false
      }
      this.setData({
        [e.currentTarget.dataset.name]: e.detail.value,
        [e.currentTarget.dataset.id]: cityData[e.detail.value].code,
        areaArray: cityData[e.detail.value].sub,
        showArea: self.data.needShowArea ? showArea : false,
        ['form.areaId']: -1,
        ['form.areaType']: -1,
      })
    },
    bindInpuAreaChange: function(e) {
      var self = this
      let areaData = self.data.areaArray
      if (e.detail.value < 0) {
        return false
      }
      this.setData({
        [e.currentTarget.dataset.name]: e.detail.value,
        [e.currentTarget.dataset.id]: areaData[e.detail.value].code,
      })
    },
    //跳转链接
    gotoPage(e) {
      if (e.currentTarget.dataset.url) {
        common.goRoutePage(e.currentTarget.dataset.url)
      }
    },
    checkIDNum: function(num) {
      //参数必须是字符串
      if (!(num === num + '')) {
        return false
      }
      num = num.toUpperCase()
      //身份证号码为15位或者18位，15位时全为数字，18位前17位为数字，最后一位是校验位，可能为数字或字符X。
      if (!/(^\d{15}$)|(^\d{17}([0-9]|X)$)/.test(num)) {
        //身份证号格式不符合规定！15位号码应全为数字，18位号码末位可以为数字或X;
        return false
      }
      //校验位按照ISO 7064:1983.MOD 11-2的规定生成，X可以认为是数字10。
      var city = {
        11: '北京',
        12: '天津',
        13: '河北',
        14: '山西',
        15: '内蒙古',
        21: '辽宁',
        22: '吉林',
        23: '黑龙江',
        31: '上海',
        32: '江苏',
        33: '浙江',
        34: '安徽',
        35: '福建',
        36: '江西',
        37: '山东',
        41: '河南',
        42: '湖北 ',
        43: '湖南',
        44: '广东',
        45: '广西',
        46: '海南',
        50: '重庆',
        51: '四川',
        52: '贵州',
        53: '云南',
        54: '西藏 ',
        61: '陕西',
        62: '甘肃',
        63: '青海',
        64: '宁夏',
        65: '新疆',
        71: '台湾',
        81: '香港',
        82: '澳门',
        91: '国外 ',
      }

      if (!city[num.substr(0, 2)]) {
        return false
      }
      //下面分别分析出生日期和校验位
      var len, re
      len = num.length
      if (len == 15) {
        re = new RegExp(/^(\d{6})(\d{2})(\d{2})(\d{2})(\d{3})$/)
        var arrSplit = num.match(re)
        //检查生日日期是否正确
        var dtmBirth = new Date('19' + arrSplit[2] + '/' + arrSplit[3] + '/' + arrSplit[4])
        var bGoodDay
        bGoodDay = dtmBirth.getYear() == Number(arrSplit[2]) && dtmBirth.getMonth() + 1 == Number(arrSplit[3]) && dtmBirth.getDate() == Number(arrSplit[4])
        if (!bGoodDay) {
          //输入的身份证号里出生日期不对;
          return false
        } else {
          //将15位身份证转成18位
          //校验位按照ISO 7064:1983.MOD 11-2的规定生成，X可以认为是数字10。
          var arrInt = new Array(7, 9, 10, 5, 8, 4, 2, 1, 6, 3, 7, 9, 10, 5, 8, 4, 2)
          var arrCh = new Array('1', '0', 'X', '9', '8', '7', '6', '5', '4', '3', '2')
          var nTemp = 0,
            i
          num = num.substr(0, 6) + '19' + num.substr(6, num.length - 6)
          for (i = 0; i < 17; i++) {
            nTemp += num.substr(i, 1) * arrInt[i]
          }
          num += arrCh[nTemp % 11]
          len = num.length
        }
      }

      if (len == 18) {
        re = new RegExp(/^(\d{6})(\d{4})(\d{2})(\d{2})(\d{3})([0-9]|X)$/)
        var arrSplit = num.match(re)
        //检查生日日期是否正确
        var dtmBirth = new Date(arrSplit[2] + '/' + arrSplit[3] + '/' + arrSplit[4])
        var bGoodDay
        bGoodDay = dtmBirth.getFullYear() == Number(arrSplit[2]) && dtmBirth.getMonth() + 1 == Number(arrSplit[3]) && dtmBirth.getDate() == Number(arrSplit[4])
        if (!bGoodDay) {
          //输入的身份证号里出生日期不对;
          return false
        } else {
          //检验18位身份证的校验码是否正确。
          //校验位按照ISO 7064:1983.MOD 11-2的规定生成，X可以认为是数字10。
          var valnum
          var arrInt = new Array(7, 9, 10, 5, 8, 4, 2, 1, 6, 3, 7, 9, 10, 5, 8, 4, 2)
          var arrCh = new Array('1', '0', 'X', '9', '8', '7', '6', '5', '4', '3', '2')
          var nTemp = 0
          for (var i = 0; i < 17; i++) {
            nTemp += num.substr(i, 1) * arrInt[i]
          }
          valnum = arrCh[nTemp % 11]
          if (valnum != num.substr(17, 1)) {
            //校验码不正确;
            return false
          }
        }
      } else {
        return false
      }

      return true
    },
    submit: function() {
      var self = this
      var amp = true,
        app = true
      var registerForm = self.data.form
      var firstName = registerForm.firstName
      var lastName = registerForm.lastName
      if (common.isNullOrEmpty(lastName)) {
        common.showToast('姓氏不能为空')
        return
      }
      if (common.isNullOrEmpty(firstName)) {
        common.showToast('姓名不能为空')
        return
      }

      var cerType = registerForm.cerType
      var cerNo = registerForm.num
      var cerId = registerForm.cerId
      if (self.data.hlType != 1 && self.data.hlStatus != 1) {
        if (cerType == -1) {
          common.showToast('证件类型不能为空')
          return
        }
        if (common.isNullOrEmpty(cerNo)) {
          common.showToast('证件号码不能为空')
          return
        }
      }

      if (cerId == 100000000 && !common.isNullOrEmpty(cerNo)) {
        var isRealIDNum = self.checkIDNum(cerNo)
        if (isRealIDNum === false) {
          common.showToast('身份证号码格式不正确，请重新输入')
          self.setData({
            birthIndex: [-1, -1],
            ['form.date']: '',
          })
          return false
        }
        // var reg = /(^\d{15}$)|(^\d{18}$)|(^\d{17}(\d|X|x)$)/
        // if (reg.test(cerNo) === false) {
        //   common.showToast('中国大陆居民身份证输入不合法')
        //   self.setData({
        //     birthIndex: [-1, -1],
        //     ['form.date']: '',
        //   })
        //   return false
        // }
      }

      var datePicker = registerForm.date
      if (common.isNullOrEmpty(datePicker)) {
        common.showToast('出生日期不能为空')
        return
      }

      var sex = registerForm.sexId
      if (sex != 1 && sex != 2) {
        common.showToast('性别不能为空')
        return
      }

      var countryType = registerForm.countryId
      var provinceType = registerForm.provinceId
      var cityType = registerForm.cityId
      var areaType = registerForm.areaId

      if (self.data.hlType == 1 || self.data.hlType == 2) {
        if (countryType == -1) {
          common.showToast('国家或地区不能为空')
          return
        }

        if (countryType == 1037) {
          if (provinceType == -1) {
            common.showToast('省不能为空')
            return
          }
          if (cityType == -1) {
            common.showToast('市不能为空')
            return
          }
          if (areaType == -1 && self.data.showArea) {
            common.showToast('区/县不能为空')
            return
          }
        }
      }

      if (!self.data.isAgree) {
        common.showToast('未同意个人数据收集声明')
        return
      }

      var mobile = common.getCookie(siteCommon.Cookie_Mobile)
      if (common.isNullOrEmpty(mobile)) {
        common.showToast('未能正常获取用户手机号')

        //开卡页面，手机号为空，跳转绑定手机号页面
        wx.redirectTo({
          url: '/views/user/user/bindmobile/bindmobile?_type=obc',
        })

        return
      }

      var postData = {
        MallID: getApp().globalData.mallId,
        FirstName: firstName,
        LastName: lastName,
        CertificateType: cerId,
        CertificateCode: cerNo,
        Gender: sex,
        BirthDate: datePicker,
        Country: countryType,
        Province: provinceType,
        City: cityType,
        Districts: areaType,
        MobileNumber: common.getCookie(siteCommon.Cookie_Mobile),
        AllowMallPromotion: amp,
        AllowPartnerPromotion: app,
        OpenCard: true,
        DataSource: 11,
        InvitedUID: common.getCookie(siteCommon.Cookie_InviterID),
        BusinessSourceID: self.data.businessSourceID,
        BusinessSourceData: decodeURIComponent(self.data.businessSourceData),
      }
      wx.showLoading({
        title: '登记中...',
        mask: true,
      })
      common.invokeAPI(getApp().globalData.domain + 'api/custom/HL/RegisterVerifyPreMemberV2', postData, {
        successCallback: function(res) {
          setTimeout(() => {
            wx.hideLoading()
            if (res.m == 1) {
              common.goRoutePage(
                getApp().globalData.domain +
                  'a/user/' +
                  getApp().globalData.mallId +
                  '/registerSuccess?redirectUrl=' +
                  encodeURIComponent(self.data.redirectUrl),
                'reLaunch',
              )
            }
          }, 2000)
        },
        errorCallback: function(err) {
          wx.hideLoading()
          if (err.m == 9402) {
            common.showToast(err.e)
            return
          }
          //走用户中心开卡特殊处理
          var url =
            getApp().globalData.domain +
            'a/user/' +
            getApp().globalData.mallId +
            '/registerSuccess?redirectUrl=' +
            encodeURIComponent(self.data.redirectUrl) +
            '&msg=' +
            encodeURIComponent(err.e) +
            '&code=' +
            err.m
          common.goRoutePage(url, 'reLaunch')
        },
      })
    },
    doTapAgree: function() {
      console.log('do tap agree')
      var agree = this.data.isAgree
      this.setData({
        isAgree: !agree,
      })
    },
    //获取商场地址
    GetMallLocation: function() {
      var self = this
      var postData = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(getApp().globalData.domain + 'api/custom/Mall/GetMallLocation', postData, {
        successCallback: function(res) {
          if (res.d) {
            self.setData({
              ['form.countryType']: 0, //数组第0个
              ['form.countryId']: 1037, //国家代码
            })
            //处理省市区
            var mall = res.d
            if (mall.ProvinceID == '110000' || mall.ProvinceID == '120000' || mall.ProvinceID == '310000' || mall.ProvinceID == '500000') {
              mall.CityID = mall.ProvinceID
            }
            for (var i in self.data.provinceArray) {
              var province = self.data.provinceArray[i]
              if (province.code == mall.ProvinceID) {
                self.setData({
                  ['form.provinceId']: province.code,
                  ['form.provinceType']: i,
                  cityArray: province.sub,
                  showArea: self.data.needShowArea ? true : false,
                })
              }
            }
            for (var j in self.data.cityArray) {
              var city = self.data.cityArray[j]
              if (city.code == mall.CityID) {
                self.setData({
                  ['form.cityId']: city.code,
                  ['form.cityType']: j,
                  areaArray: city.sub,
                  showArea: self.data.needShowArea ? true : false,
                })
              }
            }
            // for (var n in self.data.areaArray) {
            //   var area = self.data.areaArray[n];
            //   if (area.code == mall.DistrictID) {
            //     self.setData({
            //       ['form.areaId']: area.code,
            //       ['form.areaType']: n,
            //     })
            //   }
            // }
          }
        },
        errorCallback: function() {},
      })
    },
    //获取国家代码
    GetCountryCode: function() {
      var self = this
      var postData = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(getApp().globalData.domain + 'api/custom/HL/GetCountryCode', postData, {
        successCallback: function(res) {
          if (res.d) {
            self.setData({
              countryArray: res.d,
            })
          }
        },
        errorCallback: function() {},
      })
    },
    GetProvinceCityCode: function() {
      var self = this
      var postData = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(getApp().globalData.domain + 'api/custom/HL/Address', postData, {
        successCallback: function(res) {
          if (res.d) {
            self.setData({
              provinceArray: JSON.parse(res.d),
            })
            //获取当前商场位置信息
            self.GetMallLocation()
          }
        },
        errorCallback: function(res) {},
      })
    },
    _initData() {
      let arrAllObj = [],
        arrDay = [],
        arrMonth = []
      let that = this
      for (let i = 1; i < 32; i++) {
        let objMonth = {},
          objDay = {}
        if (i < 13) {
          objMonth = {
            label: i < 10 ? '0' + i + '' : i + '',
            value: i < 10 ? '0' + i : i,
          }
          arrMonth.push(objMonth)
        }
        objDay = {
          label: i < 10 ? '0' + i + '' : i + '',
          value: i < 10 ? '0' + i : i,
        }
        arrDay.push(objDay)
      }
      arrAllObj.splice(0, 2, arrMonth, arrDay)
      this.setData({
        birthArr: arrAllObj,
      })
    },

    bindDateChange(e) {
      if (e.detail.value.length > 1) {
        // let month = e.detail.value[0]
        // let day = e.detail.value[1]
        // let date = (month < 10 ? '0' + month : month) + '-' + (day < 10 ? '0' + day : day)
        this.setData({
          birthIndex: [0, 0],
        })
        this.setData({
          ['form.date']: e.detail.value,
        })
      }
    },

    bindBirthChange(e) {
      if (e.detail.value.length > 1) {
        let month = e.detail.value[0]
        let day = e.detail.value[1]
        let date = (month < 10 ? '0' + month : month) + '-' + (day < 10 ? '0' + day : day)
        this.setData({
          birthIndex: e.detail.value,
        })
        this.setData({
          ['form.date']: date,
        })
      }
    },
    bindBirthColumnChange(e) {
      let column = e.detail.column,
        index = e.detail.value,
        arr = [],
        arr31 = [0, 2, 4, 6, 7, 9, 11] //31日的月份
      if (column == 1) return
      for (var i = 1; i < 32; i++) {
        let objDay = {
          label: i < 10 ? '0' + i + '' : i + '',
          value: i < 10 ? '0' + i : i,
        }
        arr.push(objDay)
      }
      if (index == 1) {
        arr.splice(29, 2)
      } else if (!arr31.includes(index)) {
        arr.pop()
      }
      this.setData({
        ['birthArr[1]']: arr,
      })
    },
    /**
     * 拉新活动 接口
     */
    getQROpenCardConfig: function(options) {
      var self = this
      var postData = {
        MallID: getApp().globalData.mallId,
        QRData: self.data.QRData,
        Type: self.data.Type,
      }
      common.invokeAPI(getApp().globalData.domain + 'api/custom/HL/GetQROpenCardActivity', postData, {
        successCallback: function(res) {
          if (res.d) {
            if (!common.isNullOrEmpty(res.d.BGImage)) {
              var bgImage = common.formatImgUrl(res.d.BGImage, getApp().globalData.windowWidth, 0, 3, 100, '_raw')
              self.setData({
                BGImage: bgImage,
              })
            }
            if (!common.isNullOrEmpty(res.d.Title)) {
              self.setData({
                ActivityTitle: res.d.Title,
              })
            }
            self.loadPage(options)
          }
        },
        errorCallback: function(res) {
          if (!common.isNullOrEmpty(res.e)) {
            var activityendUrl = getApp().globalData.domain + 'a/custom/' + getApp().globalData.mallId + '/HL/QRActivity?msg=' + encodeURIComponent(res.e)
            common.goRoutePage(activityendUrl, 'reLaunch')
          }
        },
      })
    },

    loadPage: function(options) {
      if (options && options.c_fn) {
        var cfn = decodeURIComponent(options.c_fn)
        if (!common.isNullOrEmpty(cfn)) {
          this.setData({
            QRUrl: cfn,
          })
        }
      }
      if (options && options.redirectUrl) {
        var redirectUrl = decodeURIComponent(options.redirectUrl)
        if (!common.isNullOrEmpty(redirectUrl)) {
          this.setData({
            redirectUrl: redirectUrl,
          })
        }
      }
      this.GetMemberProfile()
      this.GetCountryCode()
      this.GetProvinceCityCode()
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      var self = this
      var redirectUrl = options.redirectUrl || getApp().globalData.homePageUrl
      redirectUrl = decodeURIComponent(redirectUrl)
      debugger

      var opsdata = common.addParametsForLoginAndOpencard(getCurrentPages(), redirectUrl, options)
      self.setData({
        businessSourceID: opsdata.ops_id || 0,
        // businessSourceData: opsdata.ops_data || '',
        // QRData: options.qrdata,
      })
      console.log(
        '759 === ' + redirectUrl + ' == data = ' + opsdata.ops_id + '|' + opsdata.ops_data + ' == options = ' + options._ops_id + '|' + options._ops_data,
      )
      if (!common.isNullOrEmpty(opsdata.ops_data)) {
        let qrTypeData = decodeURIComponent(opsdata.ops_data)
        let qrTypeDataList = qrTypeData.split(',')
        if (qrTypeDataList.length >= 2) {
          self.setData({
            Type: qrTypeDataList[0],
            QRData: qrTypeDataList[1],
            businessSourceData: opsdata.ops_data,
          })
        }
      }
      console.log('771 === == data = ' + self.data.businessSourceID + '|' + self.data.businessSourceData + '|' + self.data.Type + '|' + self.data.QRData)

      debugger

      //获取拉新活动信息
      if (opsdata.ops_id == 20001) {
        self.setData({
          IsShowActivityTitle: true,
        })
        self.getQROpenCardConfig(options)
      } else {
        self.setData({
          showContent: true,
        })
        self.loadPage(options)
      }
    },

    GetMemberProfile: function() {
      var self = this
      let mobile = common.getCookie('_mobile')

      if (common.isNullOrEmpty(mobile)) {
        //开卡页面，手机号为空，跳转绑定手机号页面
        wx.redirectTo({
          url: '/views/user/user/bindmobile/bindmobile?_type=obc',
        })
        return false
      }

      let data = {
        MallID: getApp().globalData.mallId,
        CheckMemberKey: mobile,
      }
      common.invokeAPI(getApp().globalData.domain + 'api/custom/HL/GetMemberProfileV3', data, {
        successCallback(res) {
          if (res.d && res.d.MemberProfile) {
            if (res.d.MemberProfile.TierCode != '000000000' && (res.d.mallcard == null || res.d.mallcard.ID == 0)) {
              //线下有会员，正式会有，线上无卡，直接绑卡
              common.goRoutePage(
                getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/changecard?redirectUrl=' + encodeURIComponent(self.data.redirectUrl),
                'reLaunch',
              )
              return
            } else if (res.d.MemberType == 1 && res.d.mallcard && res.d.mallcard.ID != 0) {
              //线下有会员，线上有卡 //回首页
              if (self.data.businessSourceID == 20001) {
                common.goRoutePage(getApp().globalData.domain + 'a/home/' + getApp().globalData.mallId, 'reLaunch')
              } else {
                common.goRoutePage(self.data.redirectUrl, 'reLaunch')
              }
              return
            } else {
              self.setData({
                showContent: true,
              })
            }
          } else {
            self.setData({
              showContent: true,
            })
          }
        },
        errorCallback: function(err) {
          if (err.m == 10050001) {
            self.setData({
              showContent: true,
            })
          } else if (err.m == -1) {
            //common.showToast('接口响应超时，请稍后再试')
          }
        },
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {
      let showArea = false
      this._initData()
      if (
        getApp().globalData.mallId == 10127 ||
        getApp().globalData.mallId == 10126 ||
        getApp().globalData.mallId == 10208 ||
        getApp().globalData.mallId == 10209 ||
        getApp().globalData.mallId == 10086 ||
        getApp().globalData.mallId == 10132 ||
        getApp().globalData.mallId == 10243 ||
        getApp().globalData.mallId == 10205 ||
        getApp().globalData.mallId == 10207 ||
        getApp().globalData.mallId == 10211 ||
        getApp().globalData.mallId == 11053 ||
        getApp().globalData.mallId == 10131 ||
        getApp().globalData.mallId == 10087 ||
        getApp().globalData.mallId == 11092 ||
        getApp().globalData.mallId == 10206 ||
        getApp().globalData.mallId == 10210 ||
        getApp().globalData.mallId == 10202 ||
        getApp().globalData.mallId == 10204 ||
        getApp().globalData.mallId == 11407 ||
        getApp().globalData.mallId == 11408 ||
        getApp().globalData.mallId == 10232 ||
        getApp().globalData.mallId == 10008 ||
        getApp().globalData.mallId == 10296
      ) {
        showArea = true
      }
      var isghhl = getApp().globalData.mallId == 10209 || getApp().globalData.mallId == 10208 ? true : false
      var type = 0
      if (getApp().globalData.mallId == 10209 || getApp().globalData.mallId == 10208) {
        type = 1 //港汇恒隆
      } else if (
        getApp().globalData.mallId == 11053 ||
        getApp().globalData.mallId == 11092 ||
        getApp().globalData.mallId == 10211 ||
        getApp().globalData.mallId == 10210 ||
        getApp().globalData.mallId == 10132 ||
        getApp().globalData.mallId == 10131 ||
        getApp().globalData.mallId == 10243 ||
        getApp().globalData.mallId == 10202 ||
        getApp().globalData.mallId == 10207 ||
        getApp().globalData.mallId == 10206 ||
        getApp().globalData.mallId == 10086 ||
        getApp().globalData.mallId == 10087 ||
        getApp().globalData.mallId == 10204 ||
        getApp().globalData.mallId == 10205 ||
        getApp().globalData.mallId == 10127 ||
        getApp().globalData.mallId == 10126 ||
        getApp().globalData.mallId == 10232 ||
        getApp().globalData.mallId == 11407 ||
        getApp().globalData.mallId == 11408 ||
        getApp().globalData.mallId == 10008 ||
        getApp().globalData.mallId == 10296
      ) {
        type = 2 //皇城恒隆，天津恒隆, 上海恒隆, 昆明恒隆
      }
      this.setData({
        hlType: type,
        showCountry: isghhl,
        cerTypeText: isghhl ? '证件类型(选填)' : '证件类型',
        cerIDText: isghhl ? '证件号码(选填)' : '证件号码',
        protocolText: type == 1 || type == 2 ? '恒隆会计划条款和条件及隐私政策' : '个人数据收集声明',
        showArea: showArea,
        needShowArea: showArea,
      })
      if (getApp().globalData.mallId == 11053 || getApp().globalData.mallId == 11092) {
        //昆明恒隆定制 登记页 证件 选填
        this.setData({
          hlStatus: 1,
          cerTypeText: '证件类型(选填)',
          cerIDText: '证件号码(选填)',
        })
      }
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},
  }),
)
