// views/commonPackage/components/mc-jdcode/mc-jdcode.js
import common from '../../../../utils/common.js'
import api from '../../../../utils/config/api.js'

Component({
  /**
   * 组件的初始数据
   */
  data: {
    appId: 0,
    sceneId: 0,
    versionScene: '', // 新版业务场景: register、passwordreset、changemobile、login、exportuserdata
    mobileScene: 0, // 老版业务场景: 注册1、重置密码2、修改手机3、登录4
    sessionId: '',
    ipAddress: '',
    userAgent: '',
    callbackOptions: null,
    useOld: false,
    graphicVcodeImg: '',
    graphicVcode: '',
    graphicVcodeError: '',
    refreshRotation: 0,
    isLoading: false, // 自研验证码验证中
    loadPlugin: false, // 是否加载插件
    verifyResultConfirmed: false, // 验证结果是否已确定（onSuccess/onFailure已触发）
    jdVerifyTime: 1500, // 预估验证时间
  },

  /**
   * 组件生命周期函数
   */
  lifetimes: {
    attached: async function() {
      // 组件实例被放入页面节点树时执行
      this.myJcapPlugin = this.getInstance()
      if (!this.data.ipAddress) {
        this.data.ipAddress = await common.getIP()
      }
      if (!this.data.userAgent) {
        this.data.userAgent = this.getUserAgent()
      }
    },
  },

  /**
   * 组件的方法列表
   */
  methods: {
    close() {
      this.setData({
        isShow: false,
      })
      if (this.data.isLoading) {
        this.setData({
          isLoading: false,
        })
      }
    },

    success() {
      this.close()
    },

    error() {
      if (this.data.isLoading) {
        this.setData({
          isLoading: false,
        })
      }
    },

    showGraphicError (message) {
      if (!this.data.useOld) return false
      this.setData({
        isShow: true,
        isLoading: false,
        graphicVcodeError: message,
      })
      return true
    },

    handleInput(e) {
      this.setData({
        graphicVcode: e.detail.value,
        graphicVcodeError: '',
      })
    },

    /**
     * 校验普通二维码
     */
    checkGraphicVcode() {
      return new Promise(resolve => {
        common.invokeAPI(
          `${api.ApiRootUrl_User}GraphicVcode/CheckWeb`,
          {
            MallID: getApp().globalData.mallId,
            Scene: this.data.mobileScene,
            Type: 2,
            Keyword: this.data.graphicVcodeKeyword,
            VCode: this.data.graphicVcode,
          },
          {
            successCallback: res => {
              if (res.m === 1) {
                this.setData({
                  graphicVcodeError: '',
                })
                resolve(true)
              } else {
                this.setData({
                  graphicVcodeError: res.e || '验证码校验失败',
                })
                resolve(false)
              }
            },
            errorCallback: res => {
              this.setData({
                graphicVcodeError: res?.e || '验证码校验失败',
              })
              resolve(false)
            },
          }
        )
      })
    },

    handleConfirm: common.throttle(async function() {
      if (this.data.graphicVcode === '') {
        this.setData({
          graphicVcodeError: '请输入图形验证码',
        })
        return
      }
      if (this.data.isLoading) return
      this.setData({
        isLoading: true,
      })

      // 校验图形验证码
      const isValid = await this.checkGraphicVcode()
      if (isValid) {
        this.data.callbackOptions?.success({
          type: 'success',
          data: {
            version: 1, // 自研
            detail: {
              graphicVcode: this.data.graphicVcode,
              graphicVcodeKeyword: this.data.graphicVcodeKeyword,
            },
            loadPlugin: this.data.loadPlugin,
          },
        })
        this.success()
      } else {
        this.error()
      }
    }, 500),

    handleCancel() {
      if (this.data.isLoading) return
      this.close()
      this.data.callbackOptions?.success({
        type: 'fail',
        data: {},
      })
    },

    /**
     * 验证码验证成功回调
     * 京东云验证码插件在验证成功后会触发此回调
     */
    onSuccess: function(e) {
      // 标记验证结果已确定，防止竞态条件
      this.data.verifyResultConfirmed = true
      const params = this.getVerifyParms(true)
      this.data.callbackOptions?.success({
        type: 'success',
        data: {
          version: 2, // 京东
          detail: {
            VerifyToken: e.detail.vt,
            ...params,
          },
          loadPlugin: this.data.loadPlugin,
        },
      })
    },

    /**
     * 验证码验证失败回调
     * 京东云验证码插件在验证失败后会触发此回调
     */
    onFailure: function(e) {
      // 非验证码未通过的报错，都返回fail
      if (e.detail.code !== 16807) {
        this.data.callbackOptions?.success({
          type: 'fail',
          data: {},
        })
      }
    },

    /**
     * 加载完成验证码回调
     * 加载完成验证码会触发此回调
     */
    onJcapLoad: function(e) {
    },

    /**
     * 验证取消回调
     * 用户取消验证码时会触发此回调
     */
    onJcapCancel: function(e) {
      // 使用短暂延迟确保状态已同步更新
      setTimeout(() => {
        if (!this.data.verifyResultConfirmed) {
          this.data.callbackOptions?.success({
            type: 'fail',
            data: {},
          })
        }
      }, this.data.jdVerifyTime)
      this.close()
    },

    handleRefresh () {
      if (this.data.isLoading) return
      this.setData({
        refreshRotation: this.data.refreshRotation + 360,
      })
      this.getGraphicVcode()
    },

    /**
     * 获取自研图形验证码
     */
    getGraphicVcode: function() {
      if (this.data.isLoading) return
      common.invokeAPI(
        api.UserGetGraphicVcode,
        {
          MallID: getApp().globalData.mallId,
          Scene: this.data.mobileScene,
          Type: 2,
          Width: 60,
          Height: 30,
        },
        {
          successCallback: res => {
            this.setData({
              graphicVcodeImg: res.d.Image || '',
              graphicVcodeKeyword: res.d.Keyword,
              graphicVcode: '',
              graphicVcodeError: '',
            })
          },
        }
      )
    },

    getVerifyParms(verify = false) {
      const params = {
        ClientType: 'wxapp',
        IP: this.data.ipAddress,
        UserAgent: this.data.userAgent,
      }
      if (verify) {
        return {
          ...params,
          AppId: this.data.appId,
          SceneId: this.data.sceneId,
          SessionId: this.data.sessionId,
        }
      } else {
        return params
      }
    },

    /**
     * 获取验证码版本
     * 返回：1-自研图形验证码，2-京东图形验证码
     */
    getCaptchaVersion: function() {
      return new Promise((resolve, reject) => {
        const params = {
          MallID: getApp().globalData.mallId,
          Scene: this.data.versionScene,
        }
        common.invokeAPI(`${api.ApiRootUrl_User}GraphicVcode/GetCaptchaVersion`, params, {
          successCallback: res => {
            if (res.m === 1 && res.d) {
              resolve(res.d)
            } else {
              reject()
            }
          },
          errorCallback: () => {
            reject()
          },
        })
      })
    },

    /**
     * 获取userAgent
     */
    getUserAgent() {
      try {
        const res = wx.getSystemInfoSync()
        // 拼接成类似 UA 的字符串
        return `MiniProgram/${res.version} OS/${res.system} Model/${res.model} Language/${res.language}`
      } catch (e) {
        return ''
      }
    },

    /**
     * 获取当前验证码的sessionId
     */
    getSessionId: function() {
      return new Promise((resolve, reject) => {
        const params = this.getVerifyParms()
        common.invokeAPI(`${api.ApiRootUrl_User}GraphicVcode/GetSlideSessionId`, params, {
          successCallback: res => {
            if (res.m === 1 && res.d) {
              resolve({ sessionId: res.d.SessionId, appId: res.d.AppId, sceneId: res.d.SceneId })
            } else {
              reject({})
            }
          },
          errorCallback: res => {
            if (res.e) {
              common.showToast(res.e)
            }
            reject({})
          },
        })
      })
    },

    /**
     * 获取jcap插件实例
     */
    getInstance() {
      return this.selectComponent('#myJcapPlugin')
    },

    /**
     * 运行插件
     */
    async initJdcaptcha() {
      // 尝试最多3次获取sessionId
      let sessionId = null
      let retryCount = 0
      let lastVersion = 0
      const maxRetries = 3

      while (retryCount < maxRetries) {
        try {
          // 每次调用 getSessionId 之前先获取验证码版本
          const version = await this.getCaptchaVersion()
          lastVersion = version

          // 根据版本设置是否使用旧版验证码
          this.setData({
            useOld: version === 1,
          })

          // 如果是自研版本，直接获取图形验证码并结束
          if (version === 1) {
            this.getGraphicVcode()
            break
          }

          // 如果是京东版本，尝试获取 sessionId
          const params = await this.getSessionId()
          if (params.sessionId) {
            sessionId = params.sessionId
            // 暂存参数，用于回传校验
            this.setData({
              appId: params.appId,
              sceneId: params.sceneId,
            })
          }

          if (sessionId) {
            break
          }
        } catch (e) {
          // 忽略此处异常，继续后续流程
        }
        retryCount++
      }

      // 如果3次都失败，最后再调用一次 getCaptchaVersion 确定使用哪个版本
      if (!sessionId && retryCount >= maxRetries) {
        try {
          const finalVersion = await this.getCaptchaVersion()
          lastVersion = finalVersion
          this.setData({
            useOld: finalVersion === 1,
          })
          if (finalVersion === 1) {
            this.getGraphicVcode()
          }
        } catch (e) {
          this.setData({
            useOld: lastVersion === 1,
          })
          if (lastVersion === 1) {
            this.getGraphicVcode()
          }
        }
      } else if (sessionId) {
        this.setData({
          sessionId,
        })
        this.myJcapPlugin.init()
      }
    },

    /**
     * 需要创建验证码时调用，显示验证码
     */
    async init(options) {
      // 获取sessionId接口
      const { mobileScene, versionScene } = options

      this.data.mobileScene = mobileScene
      this.data.versionScene = versionScene

      // 暂存相关回调配置
      this.data.callbackOptions = options

      // 重置验证结果状态，避免竞态条件
      this.data.verifyResultConfirmed = false

      // 显示弹窗
      this.setData({
        isShow: true,
        useOld: false,
        graphicVcode: '',
        graphicVcodeImg: '',
        graphicVcodeError: '',
      })

      // 尝试获取插件接口
      try {
        await requirePlugin.async('jcapPlugin')
        this.data.loadPlugin = true
      } catch (e) {
        this.data.loadPlugin = false
        this.setData({
          useOld: true,
        })
        this.getGraphicVcode()
        return
      }

      // 初始化插件
      if (!this.myJcapPlugin) {
        this.myJcapPlugin = this.getInstance()
      }

      this.initJdcaptcha()
    },
  },
})
