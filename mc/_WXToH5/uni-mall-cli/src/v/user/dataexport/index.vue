<template>
  <view class="dataexport">
    <mc-head backgroundValue="none"></mc-head>
    <view class="dataexport-wrap" :style="platform === 'mp-alipay' ? '' : wrapStyle">
      <view class="export-hd">
        <image class="hd-icon" src="https://i1.mallcoo.cn/sp_mall/8ec0hcef-63fe-4c39-b287-1b8139506db0.png" mode="scaleToFill"></image>
        <view class="hd-title">导出您的个人资料</view>
        <view class="hd-desc">我们将为您生成与您有关的个人资料文件。</view>
      </view>

      <view class="export-tip">
        <image class="tip-icon" src="https://i1.mallcoo.cn/sp_mall/81cbh544-e394-4e38-afa6-575d7e628a20.png" mode="scaleToFill"></image>
        <view class="tip-content">
          <view class="tip-title">安全提示</view>
          <view class="tip-desc">文件包含您的个人信息，请妥善保管，请勿随意转发给他人。</view>
        </view>
      </view>

      <view class="export-card">
        <view class="card-title">文件包含</view>
        <view class="file-item" :class="{ noborder: index === fileItems.length - 1 }" v-for="(item, index) in fileItems" :key="index">
          <image class="item-icon" :src="item.img" mode="scaleToFill"></image>
          <view class="item-info">
            <view class="item-name">{{ item.name }}</view>
            <view class="item-desc">{{ item.desc }}</view>
          </view>
        </view>
      </view>
      <view class="flm-footer">
        <view class="footer-word" v-if="enableExportSmsCheck">生成前需验证当前手机号</view>
        <button class="acct-btn font16" :class="{ disabled: exporting }" :disabled="exporting" @tap="onExportTap">
          {{ exporting ? '正在导出...' : '生成并导出' }}
        </button>
      </view>
    </view>
    <!-- 验证手机号弹窗 -->
    <mc-verifymobile ref="mcVerifyMobileRef"></mc-verifymobile>

    <!-- #ifdef H5 -->
    <!-- xlsx预览弹窗 -->
    <view class="xlsx-preview-mask" v-if="showXlsxPreview" @tap="closeXlsxPreview">
      <view class="xlsx-preview-container" @tap.stop>
        <view class="xlsx-preview-header">
          <text class="xlsx-preview-title">个人信息资料预览</text>
          <view class="xlsx-preview-actions">
            <text class="xlsx-preview-copy" @tap="copyXlsxData">复制</text>
            <text v-if="!isInsideWechat" class="xlsx-preview-download" @tap="downloadXlsxData">下载</text>
            <text class="xlsx-preview-close" @tap="closeXlsxPreview">关闭</text>
          </view>
        </view>
        <view class="xlsx-preview-tip">
          <text v-if="isInsideWechat" class="tip-text">当前为微信内浏览器，建议点击「复制」将内容复制到剪贴板</text>
          <text v-else class="tip-text">点击「下载」可保存文件，或点击「复制」将内容复制到剪贴板</text>
        </view>
        <scroll-view class="xlsx-preview-body" scroll-y>
          <!-- eslint-disable-next-line vue/no-v-text-v-html-on-component -->
          <div class="xlsx-preview-content" v-html="xlsxHtml"></div>
        </scroll-view>
      </view>
    </view>
    <!-- #endif -->

  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  // #ifdef H5
  import * as XLSX from 'xlsx'
  // #endif
  import mcVerifymobile from '@/components/mc-verifymobile/mc-verifymobile.vue'
  export default {
    components: {
      'mc-verifymobile': mcVerifymobile,
    },
    data() {
      return {
        enableExportSmsCheck: false,
        exporting: false,
        fileItems: [
          { img: 'https://i1.mallcoo.cn/sp_mall/8dc5h5ad-27fb-4331-849f-72b6e0808c5a.png', name: '账号信息', desc: '用户ID、手机号、用户注册时间' },
          { img: 'https://i1.mallcoo.cn/sp_mall/8dcfh26c-1930-4d61-aa02-26897d072064.png', name: '个人资料', desc: '本系统中记录的用户资料字段信息' },
          { img: 'https://i1.mallcoo.cn/sp_mall/88c9h373-7039-4879-8702-f246927659f4.png', name: '第三方平台标识', desc: '公众号、小程序和支付宝平台标识' },
        ],
        mobile: '',
        mobileS: '',
        wrapStyle: '',
        showXlsxPreview: false,
        xlsxHtml: '',
        xlsxBuffer: null,
      }
    },
    computed: {
      ...mapGetters(['platform', 'mid', 'token', 'domain', 'isInsideWechat']),
      isUserNewGraphic() {
        return ['h5'].includes(this.platform)
      },
    },
    onLoad() {
      this.getMallConfig()

      const mobile = !this.$common.isNullOrEmpty(this.$common.getCookie('_mobile')) && this.$common.getCookie('_mobile') !== 'null' ? this.$common.getCookie('_mobile') : ''
      this.mobile = mobile
      if (!this.$common.isNullOrEmpty(mobile)) {
        this.mobileS = this.$common.mobileDimmed(mobile)
      }
    },
    methods: {
      async getMallConfig() {
        try {
          const res = await this.$axios({
            url: 'api/user/Mall/GetMallConfig',
            data: {
              MallID: this.mid,
            },
          })
          if (res && res.m === 1 && res.d) {
            this.enableExportSmsCheck = !!res.d.EnableExportSmsCheck
          }
        } catch (err) {
          console.error('获取商场配置失败:', err)
        }
      },

      async fillGraphicConfig() {
        try {
          const res = await this.$axios({
            url: 'api/home/MallConfig/GetByMallID',
            data: {
              MallID: this.mid,
            },
          })
          if (res && res.m === 1) {
            return !!(res.d && res.d.IsRegVerifiCode)
          }
        } catch (err) {
          console.error('获取图形验证码配置失败:', err)
        }
        return false
      },

      async onExportTap() {
        if (this.exporting) return
        if (this.enableExportSmsCheck) {
          const isGraphicVcode = await this.fillGraphicConfig()
          this.openVerify(isGraphicVcode)
        } else {
          this.exportData('')
        }
      },

      openVerify(isGraphicVcode) {
        this.$refs.mcVerifyMobileRef.init({
          mobile: this.mobile,
          mobileS: this.mobileS,
          isGraphicVcode: isGraphicVcode,
          smsType: 9,
          scene: 11,
          mobileScene: 11,
          versionScene: 'exportuserdata',
          confirmText: '验证并导出',
          success: (res) => {
            this.exportData(res.vcode)
          },
          fail: () => {},
        })
      },

      // #ifdef H5
      // 关闭xlsx预览
      closeXlsxPreview() {
        this.xlsxHtml = ''
        this.xlsxBuffer = null
        this.showXlsxPreview = false
      },

      // 复制xlsx数据为纯文本
      copyXlsxData() {
        if (!this.xlsxHtml) return
        // 从HTML表格提取纯文本
        const tmp = document.createElement('div')
        tmp.innerHTML = this.xlsxHtml
        const rows = tmp.querySelectorAll('tr')
        let text = ''
        rows.forEach((row) => {
          const cells = row.querySelectorAll('td, th')
          const rowText = Array.from(cells).map((c) => c.textContent.trim()).join('\t')
          text += rowText + '\n'
        })
        if (!text) {
          this.$common.showToast('无数据可复制')
          return
        }
        this.$common.setClipboardData(text)
      },

      // 下载xlsx文件（复用已有下载方法）
      downloadXlsxData() {
        if (!this.xlsxBuffer) {
          this.$common.showToast('无数据可下载')
          return
        }
        this.downloadFileH5(this.xlsxBuffer)
      },
      // #endif

      // 公共导出请求，安全URL/Headers/Token由请求拦截器自动处理
      // format: 'xlsx'，返回 arraybuffer
      requestExportData(vcode, format = 'xlsx') {
        const opts = {
          url: 'api/user/UserCenter/ExportPersonalData',
          data: {
            MallID: this.mid,
            VCode: vcode || '',
            Format: format,
          },
          retry: 0,
          dataType: 'arraybuffer',
          responseType: 'arraybuffer',
          timeout: 60000,
        }
        return this.$axios(opts)
      },

      async exportData(vcode) {
        if (this.exporting) return
        this.exporting = true
        uni.showLoading({ title: '生成中', mask: true })

        try {
          const arrayBuffer = await this.requestExportData(vcode)
          uni.hideLoading()
          this.exporting = false

          if (!arrayBuffer) {
            this.$common.showToast('导出失败')
            return
          }

          // 检查是否为有效的ZIP文件（PK头 0x50 0x4B）
          const uint8 = new Uint8Array(arrayBuffer)
          const isXlsx = uint8.length >= 2 && uint8[0] === 0x50 && uint8[1] === 0x4b
          if (!isXlsx) {
            // 非xlsx文件，尝试解析为接口错误响应，提取 res.e 错误信息
            const errStr = this.arrayBufferToString(arrayBuffer)
            let errMsg = '导出失败'
            try {
              const errRes = JSON.parse(errStr)
              if (errRes && errRes.e) {
                errMsg = errRes.e
              }
            } catch (e) {
              // 解析失败，使用默认错误信息
            }
            this.$common.showToast(errMsg)
            return
          }

          // #ifdef H5
          this.handleXlsxPreview(arrayBuffer)
          // eslint-disable-next-line no-unreachable
          // #endif

          // #ifndef H5
          /* eslint-disable no-unreachable */
          this.saveAndOpenFileMP(arrayBuffer)
          /* eslint-enable no-unreachable */
          // #endif
        } catch (err) {
          console.error('导出失败:', err)
          uni.hideLoading()
          this.exporting = false
          this.$common.showToast('导出失败')
        }
      },

      // #ifdef H5
      // H5环境：解析xlsx并在当前页面内渲染展示
      handleXlsxPreview(xlsxBuffer) {
        try {
          const wb = XLSX.read(xlsxBuffer, { type: 'array' })
          const sheetName = wb.SheetNames[0]
          const sheet = wb.Sheets[sheetName]
          this.xlsxHtml = XLSX.utils.sheet_to_html(sheet, { editable: false })
          this.xlsxBuffer = xlsxBuffer
          this.showXlsxPreview = true
        } catch (e) {
          console.error('xlsx解析失败:', e)
          this.$common.showToast('导出失败')
        }
      },
      // #endif

      // H5环境下载文件（Blob 方式，兼容微信和非微信浏览器）
      async downloadFileH5(arraybuffer) {
        try {
          uni.hideLoading()
          this.exporting = false
          var stamp2 = this.formatDate(true)
          const blob = new Blob([arraybuffer], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' })
          await this.$common.downloadBlobFile(blob, {
            fileName: `个人资料_${this.mid}_${stamp2}.xlsx`,
            mimeType: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet',
          })
          this.$common.showToast('导出成功')
        } catch (err) {
          console.error('H5下载失败:', err)
          this.$common.showToast('导出失败')
        }
      },

      // 小程序保存并打开文件
      saveAndOpenFileMP(arraybuffer, ext) {
        var stamp = this.formatDate(true)
        var fileType = ext || 'xlsx'
        var fileName = `个人资料_${this.mid}_${stamp}.${fileType}`
        let filePath = ''
        // #ifdef MP-WEIXIN
        filePath = `${wx.env.USER_DATA_PATH}/${fileName}`
        // #endif
        // #ifdef MP-ALIPAY
        filePath = `${my.env.USER_DATA_PATH}/${fileName}`
        // #endif
        const fs = uni.getFileSystemManager()
        fs.writeFile({
          filePath: filePath,
          data: arraybuffer,
          success: () => {
            this.openDocumentOrShare(filePath, fileType)
          },
          fail: () => {
            this.$common.showToast('文件保存失败')
          },
        })
      },

      // 打开文档预览（showMenu: true 允许用户通过右上角菜单转发/分享）
      openDocumentOrShare(filePath, fileType) {
        uni.hideLoading()
        this.exporting = false
        uni.openDocument({
          filePath: filePath,
          fileType: fileType,
          showMenu: true,
          success: () => {
            // 文档打开成功，用户可通过右上角菜单分享
          },
          fail: () => {
            this.$common.showToast('文件已保存，打开失败请到文件管理中查看')
          },
        })
      },

      // 降级方案：openDocument 失败时通过分享文件让用户查看
      shareFileFallback(filePath) {
        // #ifdef MP-WEIXIN
        uni.shareFileMessage({
          filePath: filePath,
          success: () => {
            // 分享成功
          },
          fail: () => {
            this.$common.showToast('文件已保存，请稍后重试')
          },
        })
        // #endif
      },

      // 解析ArrayBuffer为字符串（用于读取非ZIP的错误响应）
      arrayBufferToString(buffer) {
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

      formatDate(withTime) {
        const d = new Date()
        const year = d.getFullYear()
        const month = (d.getMonth() + 1).toString().padStart(2, '0')
        const day = d.getDate().toString().padStart(2, '0')
        if (withTime) {
          const hour = d.getHours().toString().padStart(2, '0')
          const minute = d.getMinutes().toString().padStart(2, '0')
          const second = d.getSeconds().toString().padStart(2, '0')
          return `${year}${month}${day}${hour}${minute}${second}`
        }
        return `${year}${month}${day}`
      },
    },
  }
</script>

<style scoped lang="scss">
  .dataexport {
    min-height: 100vh;
    background: $bg-pg;

    .dataexport-wrap {
      min-height: 100vh;
    }

    .export-hd {
      padding: 64rpx $padlr_normal 48rpx;
      text-align: center;
      background: transparent;

      .hd-icon {
        display: inline-block;
        width: 128rpx;
        height: 128rpx;
        margin-bottom: 24rpx;
      }

      .hd-title {
        font-size: $h1-font-size;
        font-family: PingFangSC-Semibold;
        font-weight: $font-weight-bold;
        color: $text-lv1;
        line-height: 1.4;
      }

      .hd-desc {
        margin-top: 24rpx;
        font-size: $h3-font-size;
        color: $text-lv1;
        line-height: 1.4;
      }
    }

    .export-tip {
      display: flex;
      margin: 48rpx $padlr_normal 0;
      padding: 16rpx;
      border-radius: 16rpx 16rpx 0 0;
      background: $bg-tip;
      border-width: 1px 1px 0 1px;
      border-style: solid;
      border-color: rgba-theme-color(0.2);

      .tip-icon {
        flex: none;
        width: 40rpx;
        height: 40rpx;
        margin-right: 8rpx;
      }

      .tip-content {
        flex: 1;

        .tip-title {
          font-size: $h5-font-size;
          font-family: PingFangSC-Medium;
          font-weight: $font-weight-medium;
          color: #793100;
          line-height: 40rpx;
        }

        .tip-desc {
          margin-top: 4rpx;
          font-size: $h5-font-size;
          color: #793100;
        }
      }
    }

    .export-card {
      margin: 0rpx $padlr_normal 0;
      padding: 8rpx $padlr_normal 54rpx;
      background: $bg-preblock;
      border-radius: 16rpx;
      box-shadow: 0 4rpx 24rpx $bg-boxshadow;

      .card-title {
        font-size: $h4-font-size;
        color: $text-lv1;
        font-weight: $font-weight-regular;
        padding: 24rpx 0 22rpx;
      }

      .file-item {
        display: flex;
        align-items: center;
        padding: 18rpx 0;

        &.noborder {
          border-bottom: none;
        }

        .item-icon {
          flex: none;
          width: 72rpx;
          height: 72rpx;
          margin-right: 24rpx;
        }

        .item-info {
          flex: 1;

          .item-name {
            font-size: $h3-font-size;
            font-family: PingFangSC-Medium;
            font-weight: $font-weight-medium;
            color: $text-lv1;
            line-height: 1.4;
          }

          .item-desc {
            margin-top: 8rpx;
            font-size: $h4-font-size;
            color: $text-lv2;
            line-height: 1.4;
          }
        }
      }
    }

    .flm-footer {
      position: fixed;
      bottom: 0;
      left: 0;
      width: 100%;
      padding: 18rpx $padlr_normal;
      padding-bottom: calc(18rpx + var(--safe-bottom));
      text-align: center;

      .footer-word {
        display: block;
        font-size: $h4-font-size;
        color: $text-lv2;
      }

      .acct-btn {
        margin-top: 24rpx;
        height: 80rpx;
        line-height: 80rpx;
        border-radius: 44rpx;
        color: $text-btn;
        text-align: center;
        font-size: $h3-font-size;
        font-family: PingFangSC-Regular;
        background: $bg-btn;

        &.disabled {
          background: $bg-btn-disabled;
          color: $text-btn-disabled;
        }
      }
    }

    /* #ifdef H5 */
    .xlsx-preview-mask {
      position: fixed;
      top: 0;
      left: 0;
      right: 0;
      bottom: 0;
      background: rgba($black, 0.85);
      z-index: 200;
      display: flex;
      flex-direction: column;
      justify-content: center;
      align-items: center;

      .xlsx-preview-container {
        width: 100%;
        height: 100%;
        display: flex;
        flex-direction: column;
        background: $bg-overlay;

        .xlsx-preview-header {
          display: flex;
          justify-content: space-between;
          align-items: center;
          padding: 14px 16px;
          background: $bg-overlay;
          border-bottom: 1px solid $line-border;
          flex-shrink: 0;

          .xlsx-preview-title {
            font-size: 17px;
            font-weight: $font-weight-bold;
            color: #1a1a1a;
            letter-spacing: 0.5px;
          }

          .xlsx-preview-actions {
            display: flex;
            align-items: center;
            gap: 10px;
          }

          .xlsx-preview-copy {
            font-size: 14px;
            color: $text-lv1;
            padding: 5px 14px;
            cursor: pointer;
            border-radius: 16px;
            background: $bg-input;
            transition: opacity 0.2s;

            &:active {
              opacity: 0.7;
            }
          }

          .xlsx-preview-download {
            font-size: 14px;
            color: $text-btn;
            padding: 5px 14px;
            cursor: pointer;
            border-radius: 16px;
            background: $bg-btn;
            transition: opacity 0.2s;

            &:active {
              opacity: 0.7;
            }
          }

          .xlsx-preview-close {
            font-size: 14px;
            color: $text-btn;
            padding: 5px 14px;
            cursor: pointer;
            border-radius: 16px;
            background: $bg-btn;
            transition: opacity 0.2s;

            &:active {
              opacity: 0.85;
            }
          }
        }

        .xlsx-preview-tip {
          padding: 8px 16px;
          background: $bg-tip;
          flex-shrink: 0;

          .tip-text {
            font-size: 11px;
            color: #9a7a2e;
            line-height: 1.5;
          }
        }

        .xlsx-preview-body {
          flex: 1;
          overflow: auto;
          -webkit-overflow-scrolling: touch;

          .xlsx-preview-content {
            padding: 12px;
            overflow-x: auto;

            table {
              width: 100%;
              border-collapse: collapse;
              font-size: 13px;
            }

            td,
            th {
              border: 1px solid $line-border;
              padding: 6px 8px;
              white-space: nowrap;
              color: $text-lv1;
            }

            tr:first-child td {
              background: $bg-nestblock;
              font-weight: $font-weight-bold;
            }
          }
        }
      }
    }
    /* #endif */
  }
</style>
