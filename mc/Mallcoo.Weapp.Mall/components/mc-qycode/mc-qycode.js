// components/mc-qycode/mc-qycode.js
import common from '../../utils/common.js'
import siteCommon from '../../utils/config/site.js'

Component({
  properties: {},
  data: {
    qrCodeData: {
      isShow: false,
      codeTitle: '', // 标题
      codeDesc: '', // 引导话术
      codeType: 0, // 1:页面，2:块，3:弹窗 4:单图
      qrCodeId: 0, // 码id
      qrCodeType: 0, // 1: 联系人码 2: 群码
      weiXinQrCode: '', // 码url
      errType: 0, // 1: 提示地理位置错误 2:会员未登录 3.会员 4.达到添加上线 5.提示开启定位
      errorMsg: '', // 校验错误提示
      scene: 2, // 展示方式： 1.按钮 2.码
      miniProgramCode: '', // 按钮url
      plugid: '', // 按钮plugid
      backgroundImageUrl: '', // 块背景
      qrCodeTypeReal: 0, // 添加方式
    },
    qrCodeImgSetting: {
      width: 0,
      height: 0,
    },
    defaultCodeText: {
      1: {
        codeTitle: '添加好友 享受专属服务',
        codeDesc: '长按识别下方二维码\n添加专属企微客户经理',
      },
      2: {
        codeTitle: '添加企微群 享受专属服务',
        codeDesc: '长按保存下方二维码，识别二维码\n添加企微客户群',
      },
    },
    baseConfig: {},
    hasGetLocation: false,
    modelConfirm: {
      btnType: 1,
      isShow: false,
      title: '',
      content: '',
      confirmText: '',
      success: () => {},
    },
    tagDrainageQrCode: {},
  },
  methods: {
    stopPageScroll() {
      return
    },
    handleCloseModel() {
      this.setData({
        'qrCodeData.isShow': false,
      })
    },
    gotoOBC() {
      let currentPage = getCurrentPages().length ? getCurrentPages()[getCurrentPages().length - 1] : ''
      common.goAuthPage(currentPage.pageUrl)
    },
    async showCodeData(result) {
      const { qrCodeData } = result
      if (qrCodeData.codeType == 4) {
        this.setData({
          qrCodeData,
        })
      } else {
        const res = await this.validateCodeRule(result)
        if (res.errType) {
          if (res.errType === 1) {
            this.setData({
              modelConfirm: {
                isShow: true,
                btnType: 1,
                title: '提示',
                content: res.errMsg,
                confirmText: '确定',
                success: () => {},
              },
            })
          } else {
            this.setData({
              qrCodeData: {
                ...qrCodeData,
                errType: res.errType,
                errMsg: res.errMsg,
                weiXinQrCode: 'https://i1.mallcoo.cn/sp_mall/72wf4d98-c0f8-45c7-bc33-f53c75e0cf36.jpg', // 展示占位企微码
              },
            })
          }
        } else {
          this.setData({
            qrCodeData,
          })
        }
      }
    },
    async init(options) {
      try {
        const { baseConfig, searchParamsStr = '' } = await this.getQueryData(options)
        this.data.baseConfig = baseConfig
        if (this.data.baseConfig.codeType == 1 && this.data.baseConfig.isLink) {
          common.goRoutePage(
            `${getApp().globalData.domain}a/general/${getApp().globalData.mallId}/wecom/code?qrCodeId=${this.data.baseConfig.qrCodeId}&qrCodeType=${
              this.data.baseConfig.qrCodeType
            }${searchParamsStr}`
          )
        } else {
          this.data.hasGetLocation = false
          const result = await this.getCodeConfig({ longitude: '', latitude: '', ...this.data.baseConfig })
          // 联系人标签码或者群标签码（约定类型4不支持标签码）
          if ((baseConfig.qrCodeType == 1 && result.qrCodeType === 3) || (baseConfig.qrCodeType == 2 && result.qrCodeType === 4)) {
            this.data.tagDrainageQrCode = result
            if (result.tagDrainageQrCodes?.length) {
              this.selectComponent('#mcQyselect').init({
                codeType: baseConfig.codeType,
                codeList: result.tagDrainageQrCodes,
                qrCodeType: baseConfig.qrCodeType,
              })
              if (baseConfig.qrCodeType == 1) {
                this.triggerEvent('pagechange', { title: '选择联系人' })
              } else if (baseConfig.qrCodeType == 2) {
                this.triggerEvent('pagechange', { title: '选择社群' })
              }
            }
          } else {
            this.data.tagDrainageQrCode = {}
            this.showCodeData(result)
            this.triggerEvent('pagechange', { title: '' })
          }
        }
      } catch (e) {}
    },
    handleSelectConfirm(e) {
      const { weiXinQrCode, miniProgramCode, miniProgramConfigId } = e.detail
      this.data.tagDrainageQrCode.weiXinQrCode = weiXinQrCode || ''
      this.data.tagDrainageQrCode.miniProgramCode = miniProgramCode || ''
      this.data.tagDrainageQrCode.miniProgramConfig = miniProgramConfigId || ''

      this.data.tagDrainageQrCode.qrCodeData.weiXinQrCode = weiXinQrCode || ''
      this.data.tagDrainageQrCode.qrCodeData.miniProgramCode = miniProgramCode || ''
      this.data.tagDrainageQrCode.qrCodeData.plugid = miniProgramConfigId || ''

      this.showCodeData(this.data.tagDrainageQrCode)
      this.triggerEvent('pagechange', { title: '' })
    },
    getQueryData(options) {
      return new Promise(async resolve => {
        let searchParamsStr = ''
        let isLink = false
        let { businessCode, channelId, businessConfigId, qrCodeId, qrCodeType } = options
        let { codeType, codeTitle, codeDesc, width = 256, height = 256 } = options.extend

        // 根据业务id查询配置信息
        if (!(qrCodeId && qrCodeType)) {
          let params = {}
          if (businessConfigId) {
            params = { businessConfigId }
          } else {
            params = { businessCode, channelId }
          }
          const res = await this.getBusinessConfig({ mallId: getApp().globalData.mallId, ...params })
          qrCodeId = res.qrCodeId
          qrCodeType = res.qrCodeType
          isLink = true
        }

        // 设置标题
        if (codeTitle) {
          searchParamsStr += `&codeTitle=${encodeURIComponent(codeTitle)}`
        } else {
          codeTitle = this.data.defaultCodeText[qrCodeType].codeTitle
        }
        if (codeDesc) {
          searchParamsStr += `&codeDesc=${encodeURIComponent(codeDesc)}`
        } else {
          codeDesc = this.data.defaultCodeText[qrCodeType].codeDesc
        }

        // 类型4支持传入图片宽高,仅展示,不做逻辑校验
        if (codeType == 4) {
          this.setData({
            qrCodeImgSetting: {
              width,
              height,
            },
          })
        }

        resolve({
          baseConfig: { qrCodeId, qrCodeType, codeType, codeTitle, codeDesc, isShow: true, isLink },
          searchParamsStr,
        })
      })
    },
    getUserLocation() {
      this.getCurrentLocation({
        success: async res => {
          const { longitude, latitude } = res
          this.data.hasGetLocation = true
          const result = await this.getCodeConfig({ longitude, latitude, ...this.data.baseConfig })
          this.showCodeData(result)
        },
        fail: () => {
          this.data.hasGetLocation = false
          this.setData({
            modelConfirm: {
              isShow: true,
              btnType: 1,
              title: '提示',
              content: '您尚未开启定位',
              confirmText: '去开启',
              success: () => {
                wx.openSetting({
                  success() {},
                })
              },
            },
          })
        },
      })
    },
    getCurrentLocation(options) {
      common.getLocationPoint({
        type: 'gcj02',
        convertTo: 'bd09',
        complete: function(res) {
          if (res.errMsg == 'getLocation:ok') {
            const { longitude, latitude } = res
            if (longitude && latitude) {
              wx.setStorage({
                key: 'qycode_user_location',
                data: {
                  longitude: res.longitude,
                  latitude: res.latitude,
                },
              })
              options.success(res)
            }
          } else if (res.errMsg.includes('getLocation:fail 频繁调用会增加电量损耗')) {
            const res = wx.getStorageSync('qycode_user_location')
            if (res) {
              const { longitude, latitude } = res
              if (longitude && latitude) {
                options.success(res)
              }
            } else {
              options.fail()
            }
          } else {
            options.fail()
          }
        },
      })
    },
    getBusinessConfig(params) {
      return new Promise(resolve => {
        common.invokeAPI(`${getApp().globalData.domain}api/enterprisewx/scan/getBizEnterConfig`, params, {
          successCallback: res => {
            if (res?.d) {
              if (res.d.bizCode === 1 && !common.isNullOrEmpty(res.d.data)) {
                const { qrCodeId, qrCodeType } = res.d.data
                resolve({ qrCodeId, qrCodeType })
              }
            }
          },
          errorCallback: () => {},
        })
      })
    },
    getWxLoginCode() {
      return new Promise(resolve => {
        wx.login({
          success: res => {
            resolve(res.code)
          },
          fail: () => {
            resolve('')
          },
        })
      })
    },
    getCodeConfig(options) {
      return new Promise(async resolve => {
        const { longitude, latitude, ...baseConfig } = options
        const unionId = common.getCookie(siteCommon.Cookie_MiniProgramUnionIDName)
        // 有unionId传unionId,没有通过appId+code换
        let obj = {}
        if (unionId && unionId !== 'undefined') {
          obj = {
            unionId,
          }
        } else {
          const code = await this.getWxLoginCode()
          obj = {
            appId: getApp().globalData.appId,
            code,
          }
        }
        const postData = {
          miniOpenId: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName),
          qrCodeId: baseConfig.qrCodeId,
          qrCodeType: baseConfig.qrCodeType,
          longitude,
          latitude,
          ...obj,
        }
        common.invokeAPI(`${getApp().globalData.domain}api/enterprisewx/scan/index`, postData, {
          successCallback: res => {
            if (res?.d) {
              if (res.d.bizCode === 1 && !common.isNullOrEmpty(res.d.data)) {
                const result = res.d.data
                const codeTitle = result.qrCodeTitle || ''
                const codeDesc = result.guidingScript || ''
                const { weiXinQrCode, miniProgramCode, miniProgramConfig } = this.data.tagDrainageQrCode // 选择的标签引流码

                let defaultConfig = {
                  weiXinQrCode: weiXinQrCode || result.weiXinQrCode || '',
                  miniProgramCode: miniProgramCode || result.miniProgramCode || '',
                  scene: result.scene || 2,
                  plugid: miniProgramConfig || result.miniProgramConfig || '',
                  qrCodeTypeReal: result.qrCodeType,
                }

                if (codeTitle) {
                  defaultConfig.codeTitle = codeTitle
                }

                if (codeDesc) {
                  defaultConfig.codeDesc = codeDesc
                }

                let backgroundImageUrl = 'sp_mall/7d/h3/ba/7b-6f68-425a-a1bc-eb1def75271b.png'
                if (result.backgroundImageUrl) {
                  backgroundImageUrl = result.backgroundImageUrl
                }

                defaultConfig.backgroundImageUrl = common.formatImgUrl(backgroundImageUrl, undefined, undefined, 1, 100, '_raw')

                const d = {
                  qrCodeData: { ...baseConfig, ...defaultConfig },
                  ...res.d.data,
                }

                resolve(d)
              }
            }
          },
        })
      })
    },
    validateCodeRule(result) {
      return new Promise(async resolve => {
        let errMsg = ''
        let errType = 0
        if (result.locationLimited) {
          if (result.locationLimitType == 1) {
            errMsg = `当前二维码仅支持${result.province}-${result.city}-${result.district}地区用户添加`
          } else if (result.locationLimitType == 2) {
            errMsg = `当前二维码仅支持商场范围${result.kilometre}公里内的用户进行添加`
          }
          errType = 1
        } else if (result.memberLimited) {
          if (result.memberLimitType == 1) {
            errMsg = `当前二维码仅支持<span style="color: var(--page-theme-color);">会员</span>添加`
          }
          if (result.memberLimitType == 2) {
            errMsg = `当前二维码仅支持<span style="color: var(--page-theme-color);">${result.memberCardTypeName.replace(/;/gi, '、')}会员</span>添加`
          }
          errType = 3
          if (result.memberLimit) {
            if (!common.isLogin()) {
              errType = 2
            } else {
              const status = await this.checkUserToken()
              if (status === -1) {
                errType = 2
              }
            }
          }
        } else if (result.customerLimited) {
          errMsg = `当前二维码已达到添加上限，请来联系管理员处理`
          errType = 4
        } else if (result.locationLimit && !this.data.hasGetLocation) {
          if (result.locationLimitType == 1) {
            errMsg = `当前二维码仅支持<span style="color: var(--page-theme-color);">${result.province}-${result.city}-${result.district}</span>用户添加,需开启地理位置获取后添加`
          } else if (result.locationLimitType == 2) {
            errMsg = `当前二维码仅支持<span style="color: var(--page-theme-color);">商场范围${result.kilometre}公里</span>用户添加,需开启地理位置获取后添加`
          }
          errType = 5
        }

        resolve({
          errType,
          errMsg,
        })
      })
    },
    checkUserToken() {
      return new Promise(async resolve => {
        const postData = {
          MallId: getApp().globalData.mallId,
        }
        common.invokeAPI(`${getApp().globalData.domain}api/user/user/GetUserAndMallCard`, postData, {
          successCallback: res => {
            if (res.m === 1 && res?.d) {
              resolve(1)
            } else {
              resolve(-1)
            }
          },
          errorCallback: () => {
            resolve(-1)
          },
        })
      })
    },
    confirmCallBack() {
      this.data.modelConfirm.success()
    },
    handlePreview(e) {
      const { url, imgs } = e.currentTarget.dataset
      wx.previewImage({
        current: url,
        urls: imgs,
      })
    },
    startmessage(e) {
      // 监听按钮点击事件执行开始时的回调
      // console.log('startmessage:', e)
    },
    completemessage(e) {
      // 监听按钮点击事件执行完毕后的回调
      // console.log('completemessage:', e)
    },
  },
})
