const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const siteCommon = require('../../../utils/config/site.js')
const api = require('../../../utils/config/api.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      enableExportSmsCheck: false, // 导出前是否需要短信验证
      exporting: false, // 是否正在导出中

      // 文件包含项（静态展示）
      fileItems: [
        { img: 'https://i1.mallcoo.cn/sp_mall/8dc5h5ad-27fb-4331-849f-72b6e0808c5a.png', name: '账号信息', desc: '用户ID、手机号、用户注册时间' },
        { img: 'https://i1.mallcoo.cn/sp_mall/8dcfh26c-1930-4d61-aa02-26897d072064.png', name: '个人资料', desc: '本系统中记录的用户资料字段信息' },
        { img: 'https://i1.mallcoo.cn/sp_mall/88c9h373-7039-4879-8702-f246927659f4.png', name: '第三方平台标识', desc: '公众号、小程序和支付宝平台标识' },
      ],

      // ------- 验证相关 -------
      mobile: '', // 真实手机号
      mobileS: '', // 脱敏手机号
    },

    /* ==================== 导出主页逻辑 ==================== */

    // 点击“生成并导出”
    onExportTap: function() {
      if (this.data.exporting) return
      if (this.data.enableExportSmsCheck) {
        // 需要短信验证，先取图形验证码配置，再打开验证弹窗
        this.fillGraphicConfig(isGraphicVcode => {
          this.openVerify(isGraphicVcode)
        })
      } else {
        // 不需要验证，直接导出
        this.exportData('')
      }
    },

    // 打开手机号验证弹窗（命令式调用组件 init）
    openVerify: function(isGraphicVcode) {
      const verify = this.selectComponent('#mcVerifyMobile')
      if (!verify) return
      verify.init({
        mobile: this.data.mobile,
        mobileS: this.data.mobileS,
        isGraphicVcode: !!isGraphicVcode,
        confirmText: '验证并导出',
        smsType: 9, // 导出用户信息
        scene: 11,
        mobileScene: 11,
        versionScene: 'exportuserdata',
        success: res => {
          // 验证通过，拿到短信验证码后执行导出
          this.exportData((res && res.vcode) || '')
        },
        fail: () => {
          // 用户取消/关闭，无需处理
        },
      })
    },

    // 导出请求（走二进制下载），vcode 为短信验证码（不需要校验时为空）
    exportData: function(vcode) {
      this.setData({ exporting: true })
      wx.showLoading({ title: '生成中', mask: true })

      const postData = {
        MallID: getApp().globalData.mallId,
        VCode: vcode || '',
        Format: 'xlsx', // 请求 xlsx 格式，微信支持 openDocument 预览
        Header: {
          Token: common.getAuthToken(),
        },
      }

      wx.request({
        url: api.ApiRootUrl_User + 'UserCenter/ExportPersonalData',
        method: 'POST',
        data: postData,
        responseType: 'arraybuffer',
        header: { 'Content-Type': 'application/json' },
        success: res => {
          if (res.statusCode !== 200) {
            this.handleExportError(res)
            return
          }
          // 检查返回的 arrayBuffer 是否为 xlsx 文件（ZIP 文件头 0x50 0x4B）
          var uint8 = new Uint8Array(res.data)
          var isXlsx = uint8.length >= 2 && uint8[0] === 0x50 && uint8[1] === 0x4b
          if (isXlsx) {
            this.saveAndOpenFile(res.data, 'xlsx')
          } else {
            // 非 xlsx 文件，可能是错误 JSON
            this.handleExportError(res)
          }
        },
        fail: () => {
          this.exportFail('导出失败，请稍后重试')
        },
      })
    },

    // 保存文件并打开预览
    saveAndOpenFile: function(arrayBuffer, fileType) {
      const fs = wx.getFileSystemManager()
      const now = new Date()
      const stamp =
        now.getFullYear() +
        ('0' + (now.getMonth() + 1)).slice(-2) +
        ('0' + now.getDate()).slice(-2) +
        ('0' + now.getHours()).slice(-2) +
        ('0' + now.getMinutes()).slice(-2) +
        ('0' + now.getSeconds()).slice(-2)
      var ext = fileType || 'xlsx'
      var filePath = `${wx.env.USER_DATA_PATH}/个人资料_${getApp().globalData.mallId}_${stamp}.${ext}`

      fs.writeFile({
        filePath: filePath,
        data: arrayBuffer,
        encoding: 'binary',
        success: () => {
          this.openDocumentOrShare(filePath, ext)
        },
        fail: () => {
          this.exportFail('文件保存失败')
        },
      })
    },

    // 打开文档预览（showMenu: true 允许用户通过右上角菜单转发/分享）
    openDocumentOrShare: function(filePath, fileType) {
      wx.hideLoading()
      this.setData({ exporting: false })
      wx.openDocument({
        filePath: filePath,
        fileType: fileType,
        showMenu: true,
        success: () => {
          // 文档打开成功，用户可通过右上角菜单分享
        },
        fail: () => {
          this.shareFileFallback(filePath)
        },
      })
    },

    // 降级方案：openDocument 失败时通过分享文件让用户查看
    shareFileFallback: function(filePath) {
      wx.shareFileMessage({
        filePath: filePath,
        success: () => {
          // 分享成功
        },
        fail: () => {
          common.showToast('文件已保存，请稍后重试')
        },
      })
    },

    // 导出接口返回非文件流（一般是错误 JSON），解析提示
    handleExportError: function(res) {
      let msg = '导出失败，请稍后重试'
      try {
        var text = this.arrayBufferToString(res.data)
        var obj = JSON.parse(text)
        msg = obj.e || obj.msg || msg
      } catch (e) {
        // ignore parse error
      }
      this.exportFail(msg)
    },

    arrayBufferToString: function(buffer) {
      try {
        if (!buffer) return ''
        var uint8Array = new Uint8Array(buffer)
        var chunkSize = 0x8000
        var str = ''
        for (var i = 0; i < uint8Array.length; i += chunkSize) {
          var chunk = uint8Array.subarray(i, Math.min(i + chunkSize, uint8Array.length))
          str += String.fromCharCode.apply(null, chunk)
        }
        return decodeURIComponent(escape(str))
      } catch (e) {
        return ''
      }
    },

    exportFail: function(msg) {
      wx.hideLoading()
      this.setData({ exporting: false })
      common.showToast(msg)
    },

    /* ==================== 手机号验证页逻辑 ==================== */

    // 是否需要图形验证码
    fillGraphicConfig: function(callback) {
      common.invokeAPI(
        api.HomeGetMallConfig,
        { MallID: getApp().globalData.mallId },
        {
          successCallback: res => {
            const isGraphicVcode = !!(res.d && res.d.IsRegVerifiCode)
            typeof callback === 'function' && callback(isGraphicVcode)
          },
          errorCallback: () => {
            typeof callback === 'function' && callback(false)
          },
        }
      )
    },

    /* ==================== 生命周期 ==================== */
    // 获取商场配置（是否需要短信验证）
    getMallConfig: function() {
      common.invokeAPI(
        api.ApiRootUrl_User + 'Mall/GetMallConfig',
        { MallID: getApp().globalData.mallId },
        {
          successCallback: res => {
            if (res.m == 1 && res.d) {
              this.setData({ enableExportSmsCheck: !!res.d.EnableExportSmsCheck })
            }
          },
        }
      )
    },

    onLoad: function() {
      this.getMallConfig()

      const mobile =
        !common.isNullOrEmpty(common.getCookie(siteCommon.Cookie_Mobile)) && common.getCookie(siteCommon.Cookie_Mobile) != 'null'
          ? common.getCookie(siteCommon.Cookie_Mobile)
          : ''
      this.setData({ mobile })
      if (!common.isNullOrEmpty(mobile)) {
        this.setData({ mobileS: common.mobileDimmed(mobile) })
      }
    },

    onUnload: function() {},
  })
)
