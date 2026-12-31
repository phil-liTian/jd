<template>
  <view>
    <mc-qyselect ref="mcQyselect" @confirm="handleSelectConfirm"></mc-qyselect>

    <template v-if="qrCodeData.isShow">
      <view v-if="qrCodeData.codeType == 3" class="erCode-modal-mask" @click="handleCloseModal" @touchmove.stop.prevent="stopPageScroll"></view>
      <view :class="'erCode-modal' + (qrCodeData.codeType ? ' erCode-modal--' + qrCodeData.codeType : '')" @touchmove.stop.prevent="stopPageScroll">
        <template v-if="qrCodeData.codeType == 4">
          <view class="erCode-box-img-wrap">
            <image
              v-if="qrCodeData.weiXinQrCode"
              class="erCode-box-img"
              :style="{ width: qrCodeImgSetting.width + 'rpx', height: qrCodeImgSetting.height + 'rpx;' }"
              :src="qrCodeData.weiXinQrCode"
              :show-menu-by-longpress="true"
              mode="widthFix"
            />
            <view v-else class="erCode-box-img erCode-box-img--loading" :style="{ width: qrCodeImgSetting.width + 'rpx', height: qrCodeImgSetting.height + 'rpx;' }"></view>
          </view>
        </template>
        <template v-else>
          <view class="erCode-box-con">
            <view class="erCode-box-header" :style="'background-image: url(' + qrCodeData.backgroundImageUrl + ')'">
              <view class="erCode-box-title">{{ qrCodeData.codeTitle }}</view>
              <view class="erCode-box-desc">{{ qrCodeData.codeDesc }}</view>
            </view>
            <view class="erCode-box-body" :class="{ 'erCode-box-body--2': qrCodeData.scene == 2 || qrCodeData.errType }">
              <view class="erCode-box-img-wrap">
                <template v-if="qrCodeData.scene == 1">
                  <!-- #ifdef MP-WEIXIN -->
                  <view :class="{ 'erCode-box-img': qrCodeData.errType }">
                    <view class="erCode-chat-btn" v-if="qrCodeData.qrCodeType == 1">
                      <view class="erCode-chat-plugin">
                        <contact-plugin class="erCode-chat-plugin-1" bind:startmessage="startmessage" bind:completemessage="completemessage" :plugid="qrCodeData.plugid" :styleType="2" blockStyle="button" />
                      </view>
                      添加客户联系人
                    </view>
                    <view class="erCode-chat-btn" v-else-if="qrCodeData.qrCodeType == 2">
                      <view class="erCode-chat-plugin">
                        <contact-plugin
                          v-if="qrCodeData.qrCodeTypeReal == 2"
                          class="erCode-chat-plugin-1"
                          bind:startmessage="startmessage"
                          bind:completemessage="completemessage"
                          :plugid="qrCodeData.plugid"
                          :styleType="2"
                          blockStyle="button"
                        />
                        <material-plugin v-else bind:startmessage="startmessage" bind:completemessage="completemessage" :url="qrCodeData.miniProgramCode" />
                      </view>
                      添加企微群
                    </view>
                  </view>
                  <!-- #endif -->
                </template>
                <image v-else-if="qrCodeData.scene == 2" class="erCode-box-img" :src="qrCodeData.weiXinQrCode" :show-menu-by-longpress="true" mode="widthFix" />
                <view class="erCode-box-mask" v-if="qrCodeData.errType">
                  <view class="erCode-box-icon"></view>
                  <view class="erCode-box-text">
                    <mc-richtext :text="qrCodeData.errMsg"></mc-richtext>
                  </view>
                </view>
              </view>
              <view class="erCode-box-btn" v-if="qrCodeData.errType == 2" @click="gotoOBC">去开通会员</view>
              <view class="erCode-box-btn" v-if="qrCodeData.errType == 5" @click="getUserLocation">去开启定位</view>
            </view>
          </view>
          <view v-if="qrCodeData.codeType == 3" class="erCode-close-btn uiconfont uicon-close" @click="handleCloseModal"></view>
        </template>
      </view>
    </template>
    <mc-modal ref="mcModal"></mc-modal>
  </view>
</template>

<script>
  import mcRichtext from '@/components/mc-richtext/mc-richtext'
  import mcQyselect from './mc-qyselect'
  import { mapGetters } from 'vuex'

  export default {
    components: {
      mcRichtext,
      mcQyselect,
    },
    data() {
      return {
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
        tagDrainageQrCode: {},
      }
    },
    computed: {
      ...mapGetters(['mid', 'appId', 'platform', 'domain', 'miniOpenId', 'wxOpenId']),
    },
    methods: {
      stopPageScroll() {
        return
      },
      handleCloseModal() {
        this.qrCodeData.isShow = false
      },
      gotoOBC() {
        const pageUrl = encodeURIComponent(this.$Route.fullPath)
        this.$common.goAuthPage({ url: pageUrl })
      },
      async showCodeData(result) {
        const { qrCodeData } = result
        if (qrCodeData.codeType == 4) {
          this.qrCodeData = qrCodeData
        } else {
          const res = await this.validateCodeRule(result)
          if (res.errType) {
            // 处理错误
            if (res.errType === 1) {
              this.$showModal({
                title: '提示',
                content: res.errMsg,
                showCancel: false,
              })
            } else {
              this.qrCodeData = {
                ...qrCodeData,
                errType: res.errType,
                errMsg: res.errMsg,
                weiXinQrCode: 'https://i1.mallcoo.cn/sp_mall/72wf4d98-c0f8-45c7-bc33-f53c75e0cf36.jpg', // 展示占位企微码
              }
            }
          } else {
            this.qrCodeData = qrCodeData
          }
        }
      },
      async init(options) {
        try {
          const { baseConfig, searchParams = {} } = await this.getQueryData(options)
          this.baseConfig = baseConfig
          if (this.baseConfig.codeType == 1 && this.baseConfig.isLink) {
            this.$ommon.goRoutePage({ url: `${this.domain}v/general/wecom/code`, query: { qrCodeId: this.baseConfig.qrCodeId, qrCodeType: this.baseConfig.qrCodeType, ...searchParams } })
          } else {
            this.hasGetLocation = false
            const result = await this.getCodeConfig({ longitude: '', latitude: '', ...this.baseConfig })
            // 联系人标签码或者群标签码（约定类型4不支持标签码）
            if ((baseConfig.qrCodeType == 1 && result.qrCodeType == 3) || (baseConfig.qrCodeType == 2 && result.qrCodeType == 4)) {
              this.tagDrainageQrCode = result
              if (result.tagDrainageQrCodes?.length) {
                this.$refs.mcQyselect.init({
                  codeType: baseConfig.codeType,
                  codeList: result.tagDrainageQrCodes,
                  qrCodeType: baseConfig.qrCodeType,
                })
                if (baseConfig.qrCodeType == 1) {
                  this.$emit('pagechange', { title: '选择联系人' })
                } else if (baseConfig.qrCodeType == 2) {
                  this.$emit('pagechange', { title: '选择社群' })
                }
              }
            } else {
              this.tagDrainageQrCode = {}
              this.showCodeData(result)
              this.$emit('pagechange', { title: '' })
            }
          }
        } catch (e) {}
      },
      handleSelectConfirm(e) {
        const { weiXinQrCode, miniProgramCode, miniProgramConfigId } = e
        this.tagDrainageQrCode.weiXinQrCode = weiXinQrCode || ''
        this.tagDrainageQrCode.miniProgramCode = miniProgramCode || ''
        this.tagDrainageQrCode.miniProgramConfigId = miniProgramConfigId || ''

        this.tagDrainageQrCode.qrCodeData.weiXinQrCode = weiXinQrCode || ''
        this.tagDrainageQrCode.qrCodeData.miniProgramCode = miniProgramCode || ''
        this.tagDrainageQrCode.qrCodeData.plugid = miniProgramConfigId || ''

        this.showCodeData(this.tagDrainageQrCode)
        this.$emit('pagechange', { title: '' })
      },
      getQueryData(options) {
        return new Promise(async (resolve) => {
          const searchParams = {}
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
            const res = await this.getBusinessConfig({ mallId: this.mid, ...params })
            qrCodeId = res.qrCodeId
            qrCodeType = res.qrCodeType
            isLink = true
          }

          // 设置标题
          if (codeTitle) {
            searchParams.codeTitle = encodeURIComponent(codeTitle)
          } else {
            codeTitle = this.defaultCodeText[qrCodeType].codeTitle
          }
          if (codeDesc) {
            searchParams.codeDesc = encodeURIComponent(codeDesc)
          } else {
            codeDesc = this.defaultCodeText[qrCodeType].codeDesc
          }

          // 类型4支持传入图片宽高,仅展示,不做逻辑校验
          if (codeType == 4) {
            this.qrCodeImgSetting = {
              width,
              height,
            }
          }

          resolve({
            baseConfig: { qrCodeId, qrCodeType, codeType, codeTitle, codeDesc, isShow: true, isLink },
            searchParams,
          })
        })
      },
      getUserLocation() {
        this.getCurrentLocation({
          success: async (res) => {
            const { longitude, latitude } = res
            this.hasGetLocation = true
            const result = await this.getCodeConfig({ longitude, latitude, ...this.baseConfig })
            this.showCodeData(result)
          },
          fail: () => {
            this.hasGetLocation = false
            this.$showModal({
              title: '提示',
              content: '您尚未开启定位',
              confirmText: this.platform === 'mp-weixin' ? '去开启' : '确定',
              success(res) {
                if (res.confirm) {
                  if (this.platform === 'mp-weixin') {
                    uni.openSetting({
                      success() {},
                    })
                  }
                }
              },
            })
          },
        })
      },
      getCurrentLocation(options) {
        this.$common.getLocation({
          compFunc: (res) => {
            if (res.errMsg === 'getLocation:ok') {
              const { longitude, latitude } = res
              if (longitude && latitude) {
                options.success(res)
              } else {
                options.fail()
              }
            } else {
              options.fail()
            }
          },
        })
      },
      getBusinessConfig(data) {
        return new Promise(async (resolve) => {
          const res = await this.$axios({
            url: 'api/enterprisewx/scan/getBizEnterConfig',
            data,
          })
          if (res.m === 1) {
            if (res.d?.bizCode === 1 && res.d?.data) {
              const { qrCodeId, qrCodeType } = res.d.data
              resolve({ qrCodeId, qrCodeType })
            }
          }
        })
      },
      getWxLoginCode() {
        return new Promise((resolve) => {
          uni.login({
            provider: 'weixin',
            success: (res) => {
              resolve(res.code)
            },
            fail: () => {
              resolve('')
            },
          })
        })
      },
      getCodeConfig(options) {
        return new Promise(async (resolve) => {
          const { longitude, latitude, ...baseConfig } = options
          const obj = {}
          if (this.platform === 'mp-weixin') {
            obj.unionId = '' // 等多端转微信小程序再补充
            obj.miniOpenId = this.miniOpenId
            if (!obj.unionId) {
              obj.code = await this.getWxLoginCode()
              obj.appId = this.appId
            }
          } else {
            obj.openId = this.miniOpenId || this.wxOpenId
          }
          const res = await this.$axios({
            url: 'api/enterprisewx/scan/index',
            data: {
              qrCodeId: baseConfig.qrCodeId,
              qrCodeType: baseConfig.qrCodeType,
              longitude,
              latitude,
              ...obj,
            },
          })
          if (res.m === 1) {
            if (res.d?.bizCode === 1 && res.d?.data) {
              const result = res.d.data
              const codeTitle = result.qrCodeTitle || ''
              const codeDesc = result.guidingScript || ''
              const { weiXinQrCode, miniProgramCode, miniProgramConfig } = this.tagDrainageQrCode // 选择的标签引流码

              const defaultConfig = {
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
              defaultConfig.backgroundImageUrl = this.$common.formatImgUrl(backgroundImageUrl, undefined, undefined, 1, 100, '_raw')

              const d = {
                qrCodeData: { ...baseConfig, ...defaultConfig },
                ...res.d.data,
              }

              resolve(d)
            }
          }
        })
      },
      async validateCodeRule(result) {
        return new Promise(async (resolve) => {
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
              errMsg = `当前二维码仅支持<span class="fc_default">会员</span>添加`
            }
            if (result.memberLimitType == 2) {
              errMsg = `当前二维码仅支持<span class="fc_default">${result.memberCardTypeName.replace(/;/gi, '、')}会员</span>添加`
            }
            errType = 3
            if (result.memberLimit) {
              if (!this.$common.isLogin()) {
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
          } else if (result.locationLimit && !this.hasGetLocation) {
            if (result.locationLimitType == 1) {
              errMsg = `当前二维码仅支持<span class="fc_default">${result.province}-${result.city}-${result.district}</span>用户添加,需开启地理位置获取后添加`
            } else if (result.locationLimitType == 2) {
              errMsg = `当前二维码仅支持<span class="fc_default">商场范围${result.kilometre}公里</span>用户添加,需开启地理位置获取后添加`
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
        return new Promise(async (resolve) => {
          const res = await this.$axios({
            url: 'api/user/user/GetUserAndMallCard',
            data: {
              MallId: this.mid,
            },
            cancelAuth: true,
          })
          if (res.m === 1) {
            if (res?.d) {
              resolve(1)
            } else {
              resolve(-1)
            }
          } else {
            resolve(-1)
          }
        })
      },
    },
  }
</script>

<style lang="scss" scoped>
  .erCode-modal {
    &--1 {
      width: 640rpx;
      padding-top: 50rpx;
      margin: 0 auto;
      .erCode-box-con {
        .erCode-box-header {
          min-height: 340rpx;
          padding-top: 91rpx;
          padding-left: 60rpx;
          padding-right: 60rpx;
          .erCode-box-title {
            font-size: 40rpx;
          }
          .erCode-box-desc {
            font-size: 24rpx;
            margin-top: 32rpx;
            line-height: 40rpx;
          }
        }
        .erCode-box-body {
          .erCode-box-img-wrap {
            .erCode-box-img {
              width: 390rpx;
              height: 390rpx;
            }
          }
        }
      }
    }
    &--2 {
      width: 534rpx;
      .erCode-box-con {
        .erCode-box-header {
          min-height: 210rpx;
          padding-top: 60rpx;
          padding-left: 44rpx;
          padding-right: 44rpx;
          .erCode-box-title {
            font-size: 34rpx;
          }
          .erCode-box-desc {
            margin-top: 16rpx;
            font-size: 24rpx;
            line-height: 32rpx;
          }
        }
        .erCode-box-body {
          .erCode-box-img-wrap {
            .erCode-box-img {
              width: 256rpx;
              height: 256rpx;
            }
          }
        }
      }
    }
    &--3 {
      position: fixed;
      top: 50%;
      left: 50%;
      width: 534rpx;
      transform: translate(-50%, -50%);
      z-index: 100;
      .erCode-box-con {
        .erCode-box-header {
          min-height: 285rpx;
          padding-top: 80rpx;
          padding-left: 40rpx;
          padding-right: 40rpx;
          .erCode-box-title {
            font-size: 34rpx;
          }
          .erCode-box-desc {
            margin-top: 24rpx;
            font-size: 24rpx;
            line-height: 32rpx;
          }
        }
        .erCode-box-body {
          .erCode-box-img-wrap {
            .erCode-box-img {
              width: 324rpx;
              height: 324rpx;
            }
          }
        }
      }
      .erCode-close-btn {
        position: absolute;
        left: 50%;
        transform: translateX(-50%);
        bottom: -144rpx;
        font-size: 80rpx;
        color: #fff;
        width: 80rpx;
        height: 80rpx;
      }
    }
    .erCode-box-con {
      border-radius: 8rpx;
      box-shadow: 0px 0px 32rpx 0px rgba(0, 0, 0, 0.08);
      overflow: hidden;
      .erCode-box-header {
        border-bottom: 1px solid #e7e7e7;
        background-origin: inherit;
        background-repeat: no-repeat;
        background-size: cover;
        .erCode-box-title {
          position: relative;
          color: #3a3c40;
          font-weight: 600;
          white-space: pre-line;
          word-wrap: break-word;
          word-break: break-all;
          &::before {
            content: '“';
            position: absolute;
            left: -36rpx;
            top: -36rpx;
            font-size: 64rpx;
            color: #cbcbcb;
            font-weight: 400;
          }
        }
        .erCode-box-desc {
          color: #676767;
          letter-spacing: 0;
          font-weight: 400;
          white-space: pre-line;
          word-wrap: break-word;
          word-break: break-all;
        }
      }
      .erCode-box-body {
        &.erCode-box-body--2 {
          padding-top: 56rpx;
          padding-bottom: 56rpx;
        }
        .erCode-box-img-wrap {
          position: relative;
          .erCode-box-img {
            display: block;
            position: relative;
            width: 324rpx;
            height: 324rpx;
            margin: 0 auto;
            display: flex;
            align-items: center;
            justify-content: center;
            &--loading {
              background: #fff;
              &::after {
                content: '';
                position: absolute;
                top: 50%;
                left: 50%;
                transform: translate(-50%, -50%);
                width: 51rpx;
                height: 51rpx;
                background-image: url('https://i1.mallcoo.cn/sp_mall/7bubrae4-9ac8-4f58-a975-a771773d965f.gif');
                background-repeat: no-repeat;
                background-size: cover;
              }
            }
          }

          .erCode-chat-btn {
            position: relative;
            width: 310rpx;
            margin: 28rpx auto;
            height: 96rpx;
            line-height: 96rpx;
            color: #fff;
            font-size: 36rpx;
            border-radius: 48rpx;
            text-align: center;
            background: linear-gradient(135deg, #409eff 0%, #095cff 100%);
            cursor: pointer;
            overflow: hidden;
            .erCode-chat-plugin {
              position: absolute;
              top: 50%;
              left: 50%;
              transform: translate(-50%, -50%);
              width: 100%;
              height: 100%;
              display: flex;
              align-items: center;
              justify-content: center;
              opacity: 0;
              .erCode-chat-plugin-1 {
                margin-top: 30rpx;
              }
            }
          }

          .erCode-box-mask {
            position: absolute;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background: rgba(#fff, 0.85);
            .erCode-box-icon {
              width: 140rpx;
              height: 140rpx;
              margin: 50rpx auto 0;
              background-image: url('https://i1.mallcoo.cn/sp_mall/7bdbs36a-cfef-42b7-b5f9-a3f5a731b533.png');
              background-repeat: no-repeat;
              background-size: cover;
            }
            .erCode-box-text {
              margin: 30rpx auto 0;
              font-size: 24rpx;
              text-align: center;
              max-width: 90%;
            }
          }
        }
        .erCode-box-btn {
          margin: 20rpx auto 0;
          width: 354rpx;
          height: 76rpx;
          line-height: 76rpx;
          text-align: center;
          border-radius: 48rpx;
          background: $btn-bg;
          color: #fff;
          font-size: 28rpx;
        }
      }
    }
  }
  .erCode-modal-mask {
    position: fixed;
    top: 0;
    left: 0;
    width: 100%;
    height: 100%;
    z-index: 99;
    background: rgba(#000, 0.4);
  }
</style>
