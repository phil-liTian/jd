// views/apply/index.js
let $SiteDomain = ''

let $mid = ''

const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
const api = require('../../../utils/config/api.js')
const siteCommon = require('../../../utils/config/site.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      orderNo: '', //订单编号
      hiddenDetail: true,
      hiddenCMenu: false,
      hiddenPMenu: true,
      hiddenSearch: true,
      hiddenPop: true,
      hiddenApplayTip: false,
      textareaFocus: false,
      scrollTopStart: 0,
      applyTipBottom: 0,
      hasSelectRist: false,
      isFillMore: false,
      detailData: {}, //详情数据
      searchData: [], //搜索列表数据
      isDisabled: true, //提交按钮不可点击
      callbackurl: '', //回调地址
      user_fill: 1, //默认选择类型
      taxTitle: '', //名称
      txt_companyName: '', //公司抬头
      txt_taxID: '', //税号
      txt_name: '', //开票人姓名
      txt_address: '', //地址信息
      txt_phone: '', //电话号码
      txt_bankName: '', //开户银行
      txt_bankNo: '', //银行账号
      txt_remark: '', //备注
      isIphoneX: getApp().globalData.isIphoneX || false,
      headerHeight: getApp().globalData.statusBarHeight + 44,
      scrollBodyHeight: getApp().globalData.windowHeight - (getApp().globalData.statusBarHeight + 44),
      acceptInvoiceData: {}, //开票配置发票接收方式
      userInvoiceList: [], //用户所有的有效抬头列表
      appid: '',
      authurl: '',
      wxDisabled: true, //微信是否授权
      txt_emailAddress: '', //接收邮箱
      txt_acceptPhone: '', //接收手机号
      wxAuth: false, //微信插卡授权
      invoiceCategory: '', //2增值税专票，1电子普票
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function() {
      this.setData({
        txt_acceptPhone: common.getCookie(siteCommon.Cookie_Mobile),
      })
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      wx.createSelectorQuery()
        .select('#fixBtn')
        .boundingClientRect(res => {
          if (res && res.height) {
            this.setData({
              applyTipBottom: res.height,
            })
          }
        })
        .exec()

      $SiteDomain = this.domain + 'a/invoicecenter/'

      $mid = getApp().globalData.mallId

      this.data.orderNo = this.options.orderno
      this.getWxInvoiceData()
      this.getDetail()
    },

    //禁止页面滑动
    stopPageScroll() {
      return
    },

    //toggle显示详情
    toggleDetail() {
      this.setData({
        hiddenDetail: !this.data.hiddenDetail,
      })
    },
    acceptInvoiceDataF(detailData) {
      let postData = {
        MallID: $mid,
        Busnumber: detailData.Busnumber,
        BusinessType: detailData.BusinessType,
      }
      common.invokeAPI(api.ApiRootUrl_Invoicecenter + 'InvoiceOrder/QueryInvoiceConfig', postData, {
        successCallback: res => {
          const result = res.d
          result.showItem = false
          if (result.Email || result.SMS || result.WeChat || result.Alipay) {
            result.showItem = true
          }
          this.setData({
            acceptInvoiceData: result,
          })
        },
      })
    },
    sendEmail() {
      if (this.data.emailDisabled) return
      let postData = {
        MallID: $mid,
        InvoiceOrderNo: this.data.orderNo,
        Email: this.data.txt_emailAddress,
        Mobile: this.data.txt_acceptPhone,
      }
      wx.showLoading({
        title: '加载中',
        mask: true,
      })
      common.invokeAPI(api.ApiRootUrl_Invoicecenter + 'InvoiceOrder/SendInvoiceEmail', postData, {
        successCallback: res => {
          if (res.m == 1) {
            this.submitDataNew()
          } else {
            wx.hideLoading()
            common.showToast(res.e)
          }
        },
        errorCallback(err) {
          wx.hideLoading()
          common.showToast(err.e)
        },
      })
    },
    getWxInvoiceData() {
      let postData = {
        MallID: $mid,
        ReturnUrl: decodeURIComponent(this.callbackurl),
        InvoiceOrderNo: this.data.orderNo,
        Source: 'wxa',
      }
      wx.showLoading({
        title: '加载中',
      })
      common.invokeAPI(api.ApiRootUrl_Invoicecenter + 'Weixin/GetWxAuthUrl', postData, {
        successCallback: res => {
          wx.hideLoading()
          if (res == null || res.d == null) return
          var urlstring = res.d
          var parametsArr = urlstring.split('@')
          this.setData({
            appid: parametsArr[0],
            authurl: parametsArr[1],
            wxDisabled: false,
          })
        },
        errorCallback: res => {
          wx.hideLoading()
          console.log('errorCallback = ' + JSON.stringify(res))
        },
      })
    },
    // 微信获取发票授权
    addToWxCardBg() {
      let self = this
      if (this.data.wxDisabled) return
      wx.navigateToMiniProgram({
        appId: this.data.appid,
        path: this.data.authurl.replace('undefined', ''),
        success(res) {
          self.setData({
            wxAuth: true,
          })
        },
        fail(error) {
          self.setData({
            wxAuth: false,
          })
          console.log(error)
        },
      })
      // common.goRoutePage(this.data.wxAuthUrl)
    },

    //获取开票详情
    getDetail() {
      let self = this
      let postData = {
        MallID: $mid,
        InvoiceOrderNo: this.data.orderNo,
      }
      common.invokeAPI(api.ApiRootUrl_Invoicecenter + 'InvoiceOrder/QueryInvoiceOrder', postData, {
        successCallback: res => {
          if (res == null || res.d == null) return
          let data = res.d
          console.log(data)
          this.setData({
            callbackurl: data.ReturnUrl,
          })
          switch (data.InvoiceStatus) {
            case 1:
              if (data.ProjectList != null) {
                data.ExpiredHour = Number(data.ExpiredHour) > 9 ? data.ExpiredHour : '0' + data.ExpiredHour
                data.ExpiredMin = Number(data.ExpiredMin) > 9 ? data.ExpiredMin : '0' + data.ExpiredMin
                data.showVAT = data?.InvoicingTypes?.some(item => item.K == 2)
                data.showNor = data?.InvoicingTypes?.some(item => item.K == 1)
                this.setData({
                  detailData: data,
                  hiddenApplayTip: false,
                  invoiceCategory: self.data.invoiceCategory ? self.data.invoiceCategory : data.showNor ? 1 : 2,
                })
                //获取后接受方式配置
                this.acceptInvoiceDataF(data)
              }
              break
            case 2:
            case 3:
              break
            case -3:
              //跳转详情
              common.goRoutePage(`${$SiteDomain}${$mid}/Invoice/Detail?orderno=${this.data.orderNo}`)
              break
            //跳转错误页
            default:
              common.goRoutePage(
                `${$SiteDomain}${$mid}/Invoice/ApplyError?title=无法完成开票申请，请返回后重新发起&msg=如有问题请咨询客服台(${data.InvoiceStatus_S})&callbackurl=${self.data.callbackurl}`,
                'redirectTo'
              )
          }
        },
        errorCallback: res => {
          common.goRoutePage(
            `${$SiteDomain}${$mid}/Invoice/ApplyError?title=无法完成开票申请，请返回后重新发起&msg=如有问题请咨询客服台(${res.m})&callbackurl=${self.data.callbackurl}`,
            'redirectTo'
          )
        },
      })
    },

    //是否填写更多文案提示已填写
    isFillMore() {
      let tag = false
      if (
        !common.isNullOrEmpty(this.data.txt_address) ||
        !common.isNullOrEmpty(this.data.txt_phone) ||
        !common.isNullOrEmpty(this.data.txt_bankName) ||
        !common.isNullOrEmpty(this.data.txt_bankNo) ||
        !common.isNullOrEmpty(this.data.txt_remark)
      ) {
        tag = true
      }
      this.setData({
        isFillMore: tag,
      })
    },

    //输入搜索防抖
    debounce(fn, delay) {
      var timer = null
      return function() {
        clearTimeout(timer)
        timer = setTimeout(function() {
          fn.apply(this)
        }, delay)
      }
    },

    //下拉搜索列表
    queryTaxList() {
      let postData = {
        TName: this.data.taxTitle,
        mallID:$mid
      }

      this.setData({
        hiddenSearch: true,
        searchData: [],
      })

      common.invokeAPI(api.ApiRootUrl_Invoicecenter + 'TaxCompany/QueryTaxCompanyList', postData, {
        successCallback: res => {
          if (res == null || common.isNullOrEmpty(res.d)) return
          this.setData({
            searchData: res.d,
            hiddenSearch: false,
          })
        },
        errorCallback: function(res) {
          console.log('errorCallback = ' + JSON.stringify(res))
        },
      })
    },

    //选择开票类型
    selectType(e) {
      let type = e.currentTarget.dataset.type
      this.switchTaxUserFill(type)
    },
    //选择发票种类
    selectCategory(e) {
      let type = e.currentTarget.dataset.type
      this.setData({
        invoiceCategory: type,
      })
      // this.validData()
    },

    //切换开票类型状态
    switchTaxUserFill(userfill) {
      if (userfill == this.data.user_fill) return

      //重置数据
      this.setData({
        txt_companyName: '',
        txt_taxID: '',
        txt_name: '',
        txt_address: '',
        txt_phone: '',
        txt_bankName: '',
        txt_bankNo: '',
        txt_remark: '',
        isDisabled: true,
      })
      if (userfill == 1) {
        this.setData({
          user_fill: userfill,
          hiddenCMenu: false,
          hiddenSearch: true,
          hiddenPMenu: true,
        })
      } else if (userfill == 2) {
        this.setData({
          user_fill: userfill,
          hiddenCMenu: true,
          hiddenSearch: true,
          hiddenPMenu: false,
          txt_name: '个人',
        })
      }

      this.validData()
    },

    // 选择抬头
    selectRise() {
      console.log(this.data.hasSelectRist,'ddddddddddd',wx.canIUse('chooseInvoiceTitle'))
      if (this.data.hasSelectRist) return
      wx.chooseInvoiceTitle({
        success: res => {
          let invoiceType = Number(res.type) //0 企业 ，1 个人
          this.switchTaxUserFill(invoiceType + 1)
          if (invoiceType === 0) {
            this.setData({
              txt_companyName: res.title,
              txt_taxID: res.taxNumber,
              txt_address: res.companyAddress,
              txt_phone: res.telephone,
              txt_bankName: res.bankName,
              txt_bankNo: res.bankAccount,
            })
          } else {
            this.setData({
              txt_name: res.title,
            })
          }
          this.validData()
        },
        fail: res => {
          if(res.errMsg?.indexOf('not supported')>-1){
            common.showToast('当前系统暂不支持')
          }
          console.log(res,'调用失败的点点滴滴')
        },
      })
    },

    // 校验数据
    validData(isShowToast = true) {
      if (this.data.invoiceCategory == 2) {
        //增值税发票
        const fields = [
          { key: 'txt_companyName', value: '抬头名称' },
          { key: 'txt_address', value: '地址' },
          { key: 'txt_taxID', value: '税号' },
          { key: 'txt_phone', vlaue: '电话号码' },
          { key: 'txt_bankName', value: '开户银行' },
          { key: 'txt_bankNo', value: '银行账号' },
        ]
        let isValide = 0
        fields.forEach(item => {
          if (common.isNullOrEmpty(this.data[item.key])) {
            if (!isShowToast) return
            common.showToast(item.value + '不能为空')
          } else {
            isValide += 1
          }
        })
        
        this.setData({
          taxTitle: this.data.txt_companyName,
          isDisabled: isValide !== fields.length,
        })
        if (!common.isNullOrEmpty(this.data.txt_taxID)) {
          var reg = /^[A-Z0-9]{15}$|^[A-Z0-9]{17}$|^[A-Z0-9]{18}$|^[A-Z0-9]{20}$/i
          if (!reg.test(this.data.txt_taxID)) {
            common.showToast('税号格式不正确')
            this.setData({
              isDisabled: true,
            })
          }
        } 
        return
      }
      //普票
      if (this.data.user_fill == 1) {
        this.setData({
          taxTitle: this.data.txt_companyName,
        })
        //名称和税号是否存在
        if (!common.isNullOrEmpty(this.data.taxTitle) && !common.isNullOrEmpty(this.data.txt_taxID)) {
          var reg = /^[A-Z0-9]{15}$|^[A-Z0-9]{17}$|^[A-Z0-9]{18}$|^[A-Z0-9]{20}$/i
          if (reg.test(this.data.txt_taxID)) {
            this.setData({
              isDisabled: false,
            })
          } else {
            this.setData({
              isDisabled: true,
            })
          }
        } else {
          this.setData({
            isDisabled: true,
          })
        }
      } else if (this.data.user_fill == 2) {
        this.setData({
          taxTitle: this.data.txt_name,
        })
        if (!common.isNullOrEmpty(this.data.taxTitle)) {
          this.setData({
            isDisabled: false,
          })
        } else {
          this.setData({
            isDisabled: true,
          })
        }
      }
      this.isFillMore()
    },

    // 提交数据
    submitData: common.throttle(function() {
      if (this.data.isDisabled) {
        if (common.isNullOrEmpty(this.data.taxTitle)) {
          common.showToast('抬头名称不能为空')
          return
        }
        if (this.data.user_fill == 1 && common.isNullOrEmpty(this.data.txt_taxID)) {
          common.showToast('税号不能为空')
          return
        }
        return
      }
      // if (!common.isNullOrEmpty(this.data.txt_acceptPhone) && !common.isMobile(this.data.txt_acceptPhone)) {
      //   common.showToast('请输入正确的手机号')
      //   return
      // }
      if (!common.isNullOrEmpty(this.data.txt_emailAddress) && !common.isEmail(this.data.txt_emailAddress)) {
        common.showToast('请输入正确的邮箱')
        return
      }
      this.sendEmail()
    }, 2000),
    submitDataNew() {
      let self = this
      let postData = {
        MallID: $mid,
        InvoiceOrderNo: this.data.orderNo,
        invoiceType: this.data.user_fill,
        InvoicingType: this.data.invoiceCategory,
        Purchaser: {
          InvoiceTitle: this.data.taxTitle,
          Address: this.data.txt_address,
          Phone: this.data.txt_phone,
          DepositBank: this.data.txt_bankName,
          BankAccount: this.data.txt_bankNo,
          Remark: this.data.txt_remark,
        },
      }
      if (this.data.user_fill == 1) postData.Purchaser.TaxPayerNo = this.data.txt_taxID
      common.invokeAPI(api.ApiRootUrl_Invoicecenter + 'InvoiceOrder/OpenInvoice', postData, {
        successCallback: res => {
          wx.hideLoading()
          if (res == null || res.d == null) return
          // let fucArrC = []
          // fucArrC.push(this.addToWxCardBg())
          // Promise.all(fucArrC).then(() => {
          var url = `${$SiteDomain}${$mid}/Invoice/ApplySuccess?orderno=${this.data.orderNo}&callbackurl=${self.data.callbackurl}`
          common.goRoutePage(url)
          // })
        },
        errorCallback: function(res) {
          wx.hideLoading()
          if (res.m == -2) {
            // 超时
            common.goRoutePage(
              `${$SiteDomain}${$mid}/Invoice/ApplyError?title=如有问题请咨询客服台（猫酷1010)&callbackurl=${self.data.callbackurl}`,
              'redirectTo'
            )
          } else if (res.m == -1) {
            common.goRoutePage(
              `${$SiteDomain}${$mid}/Invoice/ApplyError?title=提交开票申请失败&msg=如有问题请咨询客服台（猫酷1)&callbackurl=${self.data.callbackurl}`,
              'redirectTo'
            )
          } else if (res.m == -3) {
            common.goRoutePage(`${$SiteDomain}${$mid}/Invoice/ApplyError?title=提交超时，请重新申请开票&callbackurl=${self.data.callbackurl}`, 'redirectTo')
          } else {
            common.goRoutePage(
              `${$SiteDomain}${$mid}/Invoice/ApplyError?title=提交开票申请失败&msg=如有问题请咨询客服台(${res.e})&callbackurl=${self.data.callbackurl}`,
              'redirectTo'
            )
          }
        },
      })
    },

    //显示弹出层
    showMoreMsg() {
      this.setData({
        hiddenPop: false,
      })
    },

    //关闭弹出层
    closePop() {
      this.setData({
        hiddenPop: true,
        scrollTopStart: 0,
      })
      this.isFillMore()
    },

    textareaFocus() {
      this.setData({
        textareaFocus: true,
      })
    },

    textareaBlur(e) {
      this.setData({
        textareaFocus: false,
        txt_remark: e.detail.value,
      })
    },

    // 关闭搜索结果
    closeSearchResult() {
      this.setData({
        hiddenSearch: true,
        searchData: [],
      })
    },

    // 选择搜索项
    selectResultItem(e) {
      let d = e.currentTarget.dataset

      if (this.data.user_fill == 1) {
        this.setData({
          txt_companyName: d.name,
        })
      } else if (this.data.user_fill == 2) {
        this.setData({
          txt_name: d.name,
        })
      }

      this.setData({
        txt_taxID: d.code,
        txt_address: d.address,
        txt_phone: d.phone,
        hiddenSearch: true,
        searchData: [],
      })

      this.validData()
    },

    // 输入回调
    inputCallBackNew(e) {
      let inputName = e.currentTarget.dataset.inputname
      this.setData({
        [inputName]: e.detail.value,
      })
    },
    inputCallBack(e) {
      let inputName = e.detail.inputName
      this.setData({
        [inputName]: e.detail.value,
      })
      this.validData(false)
    },

    // 输入回调（下拉搜索）
    inputCallBackSearch(e) {
      let inputName = e.detail.inputName
      this.setData({
        [inputName]: e.detail.value.replace(/\s+/g, ''),
      })
      this.validData(false)
      if (this.data.user_fill == 1) {
        if (inputName != 'txt_taxID') {
          this.debounce(this.queryTaxList(), 200)
        }
      }
    },
  })
)
