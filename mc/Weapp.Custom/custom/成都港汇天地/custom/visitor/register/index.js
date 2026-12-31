const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
const app = getApp()

function debounce(fn, interval) {
  var timer
  var wait = interval || 1000
  return function() {
    clearTimeout(timer)
    var context = this
    var args = arguments
    timer = setTimeout(function() {
      fn.apply(context, args)
    }, wait)
  }
}

Page(
  master.build({
    data: {
      windowHeight: app.globalData.windowHeight,
      radioList: [
        {
          name: '商务/Business',
          value: 0
        },
        {
          name: '面试/Job Interview',
          value: 1
        }
      ],
      formData: {
        isReceive: false,
      },
      policyText: `港汇天地重视用户的隐私。您在使用我们的访客系统通行服务时，我们会收集和使用您的相关信息。我们希望通过本《隐私政策》向您说明，在使用我们的服务时，我们如何收集、使用、存储和删除这些信息，以及我们为您提供的访问、更新、控制和保护这些信息的方式。本《隐私政策》与您所使用的二维码识别而访客通行服务息息相关，希望您仔细阅读，在需要时，按照本《隐私政策》的指引，作出您认为适当的选择。
      您使用或继续使用我们的服务，即意味着同意我们按照本《隐私政策》收集、使用、和删除您的相关信息。
      
      个人信息的收集
      您在使用访客人脸识别通行服务时，需提供您的真实姓名、身份证号码、实名手机号、访问时间、到访公司，受访人姓名等信息，以便您能在特定时间内进入物业，请注意，您在使用我们的服务时所提供、上传或发布的信息，可能会泄露您的敏感个人信息。您需要谨慎的考虑，是否在使用我们服务时披露相关敏感个人信息，如果您选择不提供这些信息，您可能将无法通过访客人脸识别进入物业。我们会使用您的真实姓名、真实手机号、身份证号码建立您的访客身份。您的个人信息将作为系统资料，在您通过闸机时由系统进行二维码识别。
      您同意按本《隐私政策》所述的目的和方式来处理您的个人信息。`,
      isShowPolicy: false,
      isShowDropdown: false,
      companyList: [], // 公司列表数据源
      searchCompanyList: [], // 查询公司结果列表
      isCompanyInputFocus: false // 查询公司输入框是否focus,控制页面滑动
    },

    onLoad: function (options) {
      // type 0: tenant 1: vistor
      this.setData ({
        _type: options.type || 1
      })
      this.getVisitorInfo()
      this.getCompanyList()
    },

    // 获取用户信息自动填充
    getVisitorInfo () {
      const _this = this
      const url = `${app.globalData.domain}api/custom/CDGHTD/GetVisitorInfo`
      
      common.invokeAPI(url, { MallID: app.globalData.mallId }, {
        successCallback (res) {
          const info = res.d
          if (info) {
            _this.setData({
              ['formData.UserName']: info.UserName || '',
              ['formData.Phone']: info.Phone || ''
            })
          }
        },

        errorCallback(err) {
          common.showToast(typeof err.e == 'undefined' ? '网络异常,请重试' : err.e)
        }
      })
    },

    // 获取公司列表数据
    getCompanyList () {
      const _this = this
      const url = `${app.globalData.domain}api/custom/CDGHTD/GetCompanyPageList`

      common.invokeAPI(url, { pageIndex: 1, MallID: app.globalData.mallId }, {
        // isShowLoading: true,

        successCallback (res) {
          _this.setData({
            companyList: res.d || []
          })
        },

        errorCallback(err) {
          common.showToast(typeof err.e == 'undefined' ? '网络异常,请重试' : err.e)
        }
      })
    },

    // 去notice页面
    goNoticePage () {
      const url = `${app.globalData.domain}a/custom/${getApp().globalData.mallId}/visitor/notice`
      common.goRoutePage(url)
    },

    setDataTime (e) {
      this.setData({
        ['formData.time']: e.detail.time
      })
    },

    radioChange (e) {
      const value = e.currentTarget.dataset.value
      this.setData({
        ['formData.VisitorReason']: value
      })
    },

    policyChange () {
      this.setData({
        ['formData.isReceive']: !this.data.formData.isReceive
      })
    },

    policyConfirm () {
      this.setData({
        ['formData.isReceive']: true
      })
    },

    policyCancel () {
      this.setData({
        ['formData.isReceive']: false
      })
    },

    showPolicy () {
      this.setData({
        isShowPolicy: true
      })
    },

    handleInput (e) {
      const value = e.detail.value

      if (!value) {
        this.setData({
          isShowDropdown: false,
          searchCompanyList: []
        })
        return
      }

      this.serachCompany(value)
      this.setData({
        isShowDropdown: true,
      })
    },

    handleFocus () {
      this.setData({
        isCompanyInputFocus: true
      })
    },

    handleBlur () {
      setTimeout(() => {
        // 失去焦点时判断公司名是否在搜索过滤数组中,不存在清空用户手动输入或修改的公司名
        if (!this.validateCompany()) {
          this.setData({
            ['formData.DepartName']: null,
            ['formData.DepartId']: null
          })
        }
      }, 100)

      this.setData({
        isShowDropdown: false,
        isCompanyInputFocus: false
      })
    },

    handleTenantInput (e) {
      const key = e.currentTarget.dataset.key
      const value = e.detail.value
      this.setData({
        [`formData.${key}`]: value
      })
    },

    serachCompany: debounce (function (val) {
      let arr = this.data.companyList.filter(item => {
        return item.DepartName.toLowerCase().indexOf(val.toLowerCase()) > -1
      })
      arr = arr.length > 4 ? arr.slice(0, 4) :arr
      this.setData({
        searchCompanyList: arr,
        searchValue: val
      })
    }, 500),

    validateCompany () {
      const arr = this.data.searchCompanyList.filter(item => {
        return item.DepartName == this.data.searchValue
      })
      return arr.length > 0
    },

    chooseDropItem (e) {
      this.setData({
        ['formData.DepartName']: e.currentTarget.dataset.name,
        ['formData.DepartId']: e.currentTarget.dataset.id,
        searchValue: e.currentTarget.dataset.name
      })
    },

    handleConfirmVistor () {
      if (!common.isMobile(this.data.formData.Phone)) {
        common.showToast('手机号格式错误，请修改')
        return
      }

      const _this = this
      const postData = {
        UID: common.getUid(),
        MallID: app.globalData.mallId,
        StartTime: this.data.formData.time,
        VisitorReason: this.data.formData.VisitorReason,
        DepartName: this.data.formData.DepartName,
        DepartId: this.data.formData.DepartId,
        UserName: this.data.formData.UserName,
        Phone: this.data.formData.Phone,
        PersonType: 1
      }
      const url = `${app.globalData.domain}api/custom/CDGHTD/RegistVisitor`

      common.invokeAPI(url, postData, {
        // isShowLoading: true,

        successCallback (res) {
          if (res.m == 1) {
            const url = `${app.globalData.domain}a/custom/${getApp().globalData.mallId}/visitor/infoDisplay?type=1&code=${res.d}`
            common.goRoutePage(url, "redirectTo")
          }
        },

        errorCallback(err) {
          common.showToast(typeof err.e == 'undefined' ? '网络异常,请重试' : err.e)
        }
      })
    },

    handleConfirmTenant () {
      if (!common.isMobile(this.data.formData.Phone)) {
        common.showToast('手机号格式错误，请修改')
        return
      }

      const _this = this
      const postData = {
        UID: common.getUid(),
        MallID: app.globalData.mallId,
        DepartName: this.data.formData.DepartName,
        DepartId: this.data.formData.DepartId,
        UserName: this.data.formData.UserName,
        Phone: this.data.formData.Phone,
        PersonType: 0
      }
      const url = `${app.globalData.domain}api/custom/CDGHTD/RegistTenant`

      common.invokeAPI(url, postData, {
        // isShowLoading: true,

        successCallback (res) {
          if (res.m == 1) {
            _this.goDisplayPage(0)
          }
        },

        errorCallback(err) {
          common.showToast(typeof err.e == 'undefined' ? '网络异常,请重试' : err.e)
        }
      })
    },

    goDisplayPage (type) {
      const url = `${app.globalData.domain}a/custom/${getApp().globalData.mallId}/visitor/infoDisplay?type=${type}`
      common.goRoutePage(url, "redirectTo")
    }
  })
)