<template>
  <view>
    <mc-head backdelta="1" homeurl="123" :title="detailData.name" backgroundValue="transparent"></mc-head>
    <view class="cardTransfer gl_hd" :style="wrapStyle">
      <view class="storedinner">
        <image class="cardimg" src="https://i1.mallcoo.cn/sp_mall/7dt1c033-1717-4010-9df1-40e723ca26c6.png"></image>
        <view class="cart_tit">{{ detailData.title }}</view>
        <view class="cart_subtit">{{ detailData.name }}</view>
        <view class="cart_pri" v-if="detailData.faceValue">¥{{ detailData.faceValue }}</view>
        <view class="card_info">
          <view class="item" v-for="(item, index) in infoList" :key="item.id">
            <view class="item_lf">{{ item.tit }} </view>
            <view class="item_rig" v-if="index < 1">{{ item.sub }}</view>
            <view class="item_rig" v-else>
              <mc-richtext :text="item.sub"></mc-richtext>
            </view>
          </view>
        </view>
      </view>

      <view class="fixedcard">
        <view class="s_btn_lg" @tap="handleGetCard">立即领取</view>
      </view>
    </view>

    <!-- 转赠失败弹窗 -->
    <mc-modal ref="transferfailed">
      <view class="nodataimg">
        <image class="imgs" src="https://i1.mallcoo.cn/sp_mall/68wa33b7-6231-4cf5-92de-711d6a7a4398.png"></image>
        <view class="tit">{{ alertDes }}</view>
      </view>
    </mc-modal>
    <!-- 领取时候卡号输入弹框 -->
    <mc-modal ref="cardModal">
      <view class="modal_box">
        <view class="box_tit">卡号</view>
        <view class="box_input">
          <input adjust-position="true" :disabled="cardNoObj.isloading" class="inputa" placeholder="请输入22位卡号" v-model.trim="certNo" @input="clearInput" />
          <view class="uiconfont uicon-shanchu" v-if="cardNoObj.showClearIcon" @click="clearIcon"></view>
        </view>
        <view @click="getCardInfo" :class="['buttona', { disabled: certNo === '' }, { aloading: cardNoObj.isloading }]">
          <view>立即校验</view>
          <view v-if="cardNoObj.isloading" class="spinner"></view>
        </view>
      </view>
    </mc-modal>
    <!-- 授权弹窗 -->
    <mc-modal ref="authDialog">
      <view class="authcontent">
        <view class="closeico" @click="closepop"></view>
        <view class="t1"
          >感谢您选择{{ detailData.name }}服务，我们非常注重您的个人信息安全和隐私保护。依据最新法律要求，使用我们产品前，请仔细阅读并同意<text
            class="fc_default"
            @click="gotoPage"
            data-url="v/general/customeagreement?agreementType=alipayfund"
            >《服务协议和隐私政策》</text
          >，以便我们向您提供更优质的服务！ 为保障产品正常使用，需点击下方接受并授权按钮，我们承诺将尽全力保护您的个人信息及合法权益，再次感谢您的信任！</view
        >
        <view class="t2">*根据法律规定，您若不同意将无法使用{{ detailData.name }}相关功能</view>
      </view>
    </mc-modal>
    <mc-modal ref="noTemplate"></mc-modal>
  </view>
</template>

<script>
  import mcRichtext from '@/components/mc-richtext/mc-richtext'
  import { SceneWallet } from 'ep-open-tool-mini'
  export default {
    data() {
      return {
        templateId: '',
        certNo: '',
        infoList: [],
        detailData: {},
        authdata: {},
        cardNoObj: {
          show: false,
          cardNo: '',
          showClearIcon: false,
          isloading: false,
        },
      }
    },
    props: {},
    components: { mcRichtext },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad(options) {
      this.templateId = options?.templateId || options?.query?.templateId || ''
      this.certNo = options?.cardNo || options?.query?.cardNo || ''
      this.getData()
    },

    //

    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {
      // this.gettransferinfo()
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {},
    methods: {
      async getData() {
        const res = await this.$axios({
          url: `api/alipaypvc/btocOrder/getDetail`, //getDetail
          data: {
            mallId: this.$store.getters.mid,
            bindReturnUrl: '/v/alipayfund/getcard', //绑卡回退地址
            certNo: this.certNo, //卡号
            identityType: 'ALIPAY_USER_ID',
            identity: this.$store.getters.miniOpenId, ////当前支付宝账号id
            realName: '',
            returnUrl: '/v/alipayfund/getcard',
            templateId: this.templateId,
          },
        })
        if (res?.m === 1 && res.d?.bizCode === 1) {
          const result = res.d.data
          this.templateId = result.templateId
          this.detailData = result
          this.$common.setNavigationBarTitle({
            title: result.name,
          })
          let fitshops = ''
          switch (result.verifiType) {
            case 1:
              fitshops = '全场通用（单商场）'
              break
            case 3:
              fitshops = '全场通用（集团）'
              break
            case 2:
            case 4:
              fitshops = result.joinShops?.map((item) => item.name).join(';')
              break
          }
          this.infoList = [
            {
              tit: '适用门店',
              sub: fitshops,
            },
            // {
            //   tit: '领取截止时间',
            //   sub: result?.moneyActivateEndTime ? `将于${result.moneyActivateEndTime}到期` : '',
            // },
            {
              tit: '使用说明',
              sub: result.detailDesc,
            },
          ]
          this.getAuthState()
        } else {
          this.$showModal({
            name: 'noTemplate',
            title: '',
            content: res?.d?.msg || '请求失败',
            showCloseBtn: false,
            showCancel: false,
            showConfirm: true,
            confirmText: '知道了',
            success: (res) => {
              this.$common.goHomePage()
            },
          })
        }
        // if (res?.d?.msg) {
        //   this.$common.showToast(res.d?.msg || '请求失败，请重试！')
        // }
      },
      //立即领取
      async handleGetCard() {
        this.$showModal({
          name: 'cardModal',
          title: '领取专用金',
          showCloseBtn: true,
          showCancel: false,
          showConfirm: false,
          maskClose: true,
          success: (res) => {},
        })
      },
      //根据输入的卡号获取信息
      async getCardInfo() {
        if (this.$common.isNullOrEmpty(this.certNo)) {
          return
        }
        this.cardNoObj.isloading = true
        const res = await this.$axios({
          url: `api/alipaypvc/btocOrder/getCertNoInfo`,
          data: {
            mallId: this.$store.getters.mid,
            bindReturnUrl: '/v/alipayfund/getcard', //绑卡回退地址
            certNo: this.certNo, //卡号
            identityType: 'ALIPAY_USER_ID',
            identity: this.$store.getters.miniOpenId, ////当前支付宝账号id
            realName: '',
            returnUrl: '/v/alipayfund/getcard',
            templateId: this.templateId,
          },
        })
        if (res.m === 1 && res.d.bizCode === 1) {
          this.receiveHandler()
        } else {
          this.$common.showToast(res.d?.msg || '调用失败，请重试！')
        }
        this.cardNoObj.isloading = false
      },
      async receiveHandler() {
        const query = encodeURIComponent(`templateId=${this.templateId}&cardNo=${this.certNo}`)
        const returnUrl = `alipays://platformapi/startapp?appId=${this.$store.getters.appId}&page=v/alipayfund/getcard?${query}`
        const returnUrlMy = `alipays://platformapi/startapp?appId=${this.$store.getters.appId}&page=v/alipayfund/myfund`
        const res = await this.$axios({
          url: `api/alipaypvc/btocOrder/receive`,
          data: {
            mallId: this.$store.getters.mid,
            bindReturnUrl: returnUrlMy, //绑卡回退地址
            certNo: this.certNo, //卡号
            identityType: 'ALIPAY_USER_ID',
            identity: this.$store.getters.miniOpenId, ////当前支付宝账号id
            realName: '',
            returnUrl: returnUrlMy,
            templateId: this.templateId,
          },
        })
        if (res?.d?.bizCode === 1 && res?.d?.data) {
          const result = res.d.data
          if (this.$common.isNullOrEmpty(result.userWalletId)) {
            //没有钱包ID 去开通钱包
            const res1 = await this.$axios({
              url: `api/alipaypvc/userFund/createUserFund`,
              data: {
                identityType: 'ALIPAY_USER_ID',
                identity: this.$store.getters.miniOpenId,
                mallId: this.$store.getters.mid,
                realName: '',
                templateId: this.templateId,
                returnUrl: returnUrl,
              },
            })
            if (res1.d?.bizCode === 1) {
              //跳转签约
              // this.$common.goRoutePage({ url: res.d.data.bindUrl, isH5: true })
              SceneWallet.goToSign({
                bizScene: res.d.data.bizScene,
                bindToken: res.d.data.bindToken,
                skipResult: false,
                returnUrl: returnUrl, // 回跳链接目前支持schema 和https 的形式
              })
            } else if (res1.d?.bizCode === 1051) {
              // this.getList()
            } else {
              this.$common.showToast(res1.d?.msg || '调用失败，请重试！')
            }
          } else {
            //跳转领取页面
            this.$common.goRoutePage({ url: result.rechargeUrl, isH5: true })
          }
        } else {
          this.$common.showToast(res.d?.msg || '领取失败，请重试！')
        }
      },
      //判断是否授权 一次性授权当点击授权后再进入就不会再弹框
      async getAuthState() {
        const res = await this.$axios({
          url: `api/alipaypvc/grantRecord/getByUser`,
          data: {
            mallId: this.$store.getters.mid,
          },
        })
        if (res.m === 1) {
          this.authdata = res.d.data
          this.checkauth()
        }
      },
      checkauth() {
        const detailData = this.detailData
        const authdata = this.authdata
        if (detailData.comLicen && !authdata?.grant) {
          //出授权弹框
          this.$showModal({
            name: 'authDialog',
            title: '服务协议和隐私政策',
            confirmText: '接受并授权',
            cancelText: '不同意',
            success: (res) => {
              if (res.confirm) {
                this.confirmAuth()
              } else {
                this.cancelAuth()
              }
            },
          })
        }
      },
      //不同意授权
      cancelAuth() {
        if (getCurrentPages().length === 1) {
          //说明当前是第一页
          this.$common.goHomePage()
        } else {
          //返回上一页
          uni.navigateBack({
            delta: 1,
          })
        }
      },

      //同意授权
      async confirmAuth() {
        const res = await this.$axios({
          url: `api/alipaypvc/GrantRecord/Confirm`,
          data: {
            mallId: this.$store.getters.mid,
          },
        })
        if (!(res.m === 1 && res.d.bizCode === 1)) {
          this.cancelAuth()
        }
      },
      //关闭授权弹框
      closepop() {
        this.$hideModal({ name: 'authDialog' }) //强制返回
        this.cancelAuth()
      },
      clearInput(event) {
        this.certNo = event.detail.value
        if (event.detail.value.length > 0) {
          this.cardNoObj.showClearIcon = true
        } else {
          this.cardNoObj.showClearIcon = false
        }
      },
      clearIcon() {
        this.certNo = ''
        this.cardNoObj.showClearIcon = false
      },
    },
  }
</script>
<style>
  page {
    background: #fff;
  }
</style>
<style lang="scss" scoped>
  @import './assets/common';
  .gl_hd:before {
    height: 140rpx;
  }

  .cardTransfer {
    .storedinner {
      padding: 32rpx;
      padding-bottom: calc(24rpx + var(--safe-bottom));
      .cardimg {
        width: 686rpx;
        height: 320rpx;
        border-radius: 16rpx;
        margin-bottom: 24rpx;
      }

      .cart_tit {
        font-size: 28rpx;
        color: #909399;
        margin-bottom: 16rpx;
      }

      .cart_subtit {
        font-size: 32rpx;
        color: #000000;
        margin-bottom: 10rpx;
      }

      .cart_pri {
        margin-bottom: 16rpx;
        font-size: 28rpx;
        color: #000000;
        margin-bottom: 32rpx;
      }

      .card_info {
        border-top: 1rpx solid rgba(0, 0, 0, 0.1);
        padding: 32rpx 0;

        .item {
          display: flex;
          margin-bottom: 32rpx;

          .item_lf {
            font-size: 28rpx;
            color: #909399;
            min-width: 176rpx;
            width: 150rpx;
          }

          .item_rig {
            width: calc(100% - 200rpx);
            font-size: 26rpx;
            color: #333;
            margin-left: 24rpx;
          }
        }
      }
    }

    .fixedcard {
      position: fixed;
      bottom: 0;
      left: 0;
      right: 0;
      padding: 32rpx;
      padding-bottom: calc(32rpx + var(--safe-bottom));
      width: 100%;
      z-index: 10;
      background: #fff;

      .s_btn_lg {
        line-height: 80rpx;
        font-size: 32rpx;
        color: $white;
      }

      &.disabled .s_btn_lg {
        background-image: linear-gradient(90deg, #ddd 0%, #ddd 100%);
        box-shadow: none;
      }
    }
  }

  .modal_box {
    display: flex;
    flex-direction: column;
    padding: 24rpx;

    .box_tit {
      font-size: 24rpx;
      color: #606266;
      margin-bottom: 8rpx;
    }

    .box_input {
      position: relative;
      margin-bottom: 24rpx;
      background: rgba(0, 0, 0, 0.04);
      border-radius: 16rpx;

      .inputa {
        height: 80rpx;
        width: calc(100% - 80rpx);
        background: none;
        border-radius: 16rpx;
        color: #000;
        font-size: 28rpx;
        caret-color: $theme-color;
      }

      .uiconfont {
        position: absolute;
        right: 0;
        top: 0;
        font-size: 28rpx;
        padding: 24rpx;
      }
    }

    .buttona {
      display: flex;
      align-items: center;
      justify-content: center;
      padding: 24rpx;
      font-size: 32rpx;
      border: none;
      background-color: $theme-color;
      border-radius: 48rpx;
      color: white;
      cursor: pointer;
      position: relative;

      &.disabled {
        background: #e5e5e5;
      }

      &.aloading {
        opacity: 0.5;
      }

      .spinner {
        width: 32rpx;
        height: 32rpx;
        border: 4rpx solid rgba(255, 255, 255, 0.3);
        border-top: 4rpx solid white;
        border-radius: 50%;
        animation: spin 1s linear infinite;
        margin-right: 20rpx;
      }
    }

    @keyframes spin {
      0% {
        transform: rotate(0deg);
      }

      100% {
        transform: rotate(360deg);
      }
    }
  }
</style>
