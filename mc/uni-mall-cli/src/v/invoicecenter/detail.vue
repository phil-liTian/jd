<template>
  <view class="ei-page-body" :style="wrapStyle">
    <mc-head title="电子发票详情"></mc-head>
    <view class="wrap ei-pb-60 pagebottom190" v-if="showPageContent">
      <view class="ei-item-hd">
        <view class="ei-item-menu">
          <view class="ei-item">
            <view class="ei-item-inner dis_flex">
              <view class="f_color999">开票金额</view>
              <view class="fc_default box_flex taR">¥{{ detailData.InvoiceAmount_S }}</view>
            </view>
          </view>
          <view :class="'ei-item' + (!hiddenDetail ? ' is-open' : '')">
            <view class="ei-item-inner dis_flex" @tap="toggleDetail">
              <view class="box_flex f_color999">开票详情</view>
              <view class="ei-arrow font14 f_color444">{{ !hiddenDetail ? ' 收起' : '展开' }}</view>
            </view>
            <view class="ei-dropdown-content">
              <view class="ei-item-ul">
                <view class="ei-item-li">
                  <view class="dis_flex">
                    <view class="box_flex ellipsis">开票业务</view>
                    <view>{{ detailData.BusinessType_S }}</view>
                  </view>
                </view>
                <view class="ei-item-li" v-if="detailData.OrderNum > 1">
                  <view class="dis_flex font14">
                    <view class="box_flex ellipsis">合并开票订单数</view>
                    <view>{{ detailData.OrderNum }}笔订单</view>
                  </view>
                </view>
                <view class="ei-item-li" v-if="detailData.ProjectList.length > 0">
                  <view class="dis_flex">
                    <view class="box_flex ellipsis">开票项目</view>
                    <view v-if="detailData.ProjectList.length == 1">
                      {{ detailData.ProjectList[0].spmc }}
                    </view>
                  </view>
                  <view class="ei-item-li-ul" v-if="detailData.ProjectList.length > 1">
                    <view v-for="(item, index) in detailData.ProjectList" :key="index" class="ei-item-li-ul-li">
                      <view class="dis_flex">
                        <view class="box_flex ellipsis">{{ item.spmc }} x{{ item.sl }}</view>
                        <view>¥{{ item.je.toFixed(2) }}</view>
                      </view>
                    </view>
                  </view>
                </view>
              </view>
            </view>
          </view>
        </view>
      </view>
      <view class="ei-item mart8">
        <view class="dis_flex ei-item-inner">
          <view class="box_flex">开票状态</view>
          <view :class="'status ' + detailData.filterStatus">
            {{ detailData.filterStatusText }}
          </view>
        </view>
      </view>
      <view class="ei-item mart8">
        <view class="dis_flex ei-item-inner" v-if="detailData.showTime">
          <view class="box_flex">开票时间</view>
          <view>{{ detailData.InvoiceTime }}</view>
        </view>
        <view class="ei-item-cp">
          <view class="ei-cp-item">
            <view class="ei-title">付款方</view>
            <view class="ei-cp-con">{{ detailData.BuyerTaxName }}</view>
          </view>
          <view class="ei-cp-item">
            <view class="ei-title">收款方</view>
            <view class="ei-cp-con">{{ detailData.SalesTaxName }}</view>
          </view>
        </view>
      </view>
      <view class="ei-item-menu mart8" v-if="detailData.showWxMenu || detailData.showEmailMenu">
        <view class="ei-item" v-if="detailData.showWxMenu">
          <view class="dis_flex ei-item-inner">
            <view class="ei-item-pic ei-item-pic--wx1"></view>
            <view class="box_flex">微信卡包</view>
            <text class="f_color999">{{ detailData.wxMenuText }}</text>
          </view>
        </view>
        <view class="ei-item" v-if="detailData.showEmailMenu">
          <view class="dis_flex ei-item-inner">
            <view class="ei-item-pic ei-item-pic--email"></view>
            <view class="box_flex">邮箱</view>
            <text class="f_color999">{{ detailData.emailMenuText }}</text>
          </view>
        </view>
      </view>
      <view class="fixb_btn" v-if="detailData.showPdfBtn">
        <button class="btn2 dis_center" style="margin-right: 10rpx" type="button" data-type="pdf" :data-url="detailData.InvoiceUrl" @tap="downloadFile"> 查看/下载发票 </button>
        <button class="btn2 dis_center" @tap="sendAgain"> 重发发票 </button>
      </view>
    </view>
    <view class="ei-datanone" v-if="showNoData">
      <view class="inner">
        <image class="datanone-img" src="/@sources_res/mobile/css/1.0.0/images/wx-mini/no-data.png"></image>
        <view class="state">没有电子发票记录哦…</view>
      </view>
    </view>

    <!-- 弹窗 -->
    <view :class="'mask ' + (hiddenPop ? '' : 'dis_block')" @touchmove.stop.prevent @click="closeSendPop"></view>
    <view class="ei-send-dialog" :hidden="hiddenPop">
      <view class="ei-send-inner" catchtouchmove="stopPageScroll">
        <view class="dialog-title">重发发票</view>
        <view class="ei-email-input dis_flex">
          <view class="ei-item-pic ei-item-pic--email"></view>
          <mc-delinput class="box_flex" :value="emailAddress" @clear="inputCallBack($event, 'emailAddress')">
            <input type="text" style="width: 100%" class="font14" :value="emailAddress" @input="inputCallBack($event, 'emailAddress')" placeholder="输入接收邮箱地址" placeholder-class="place-holder" />
          </mc-delinput>
        </view>
        <button hover-class="none" :class="'ei-email-btn ' + (emailDisabled ? 'disabled' : '')" @tap="sendEmail">发送至我的邮箱</button>
      </view>
      <view class="uiconfont uicon-close" @tap="closeSendPop"></view>
    </view>
  </view>
</template>
<script>
  import common from '@/libs/utils/common'
  import tools from './assets/tools'

  export default {
    data() {
      return {
        orderNo: '',
        //订单编号
        detailData: {
          InvoiceAmount_S: '',
          BusinessType_S: '',
          OrderNum: '',
          ProjectList: '',
          showTime: false,
          BuyerTaxName: '',
          SalesTaxName: '',
          wxMenuText: '',
          showWxMenu: false,
          emailMenuText: '',
          showEmailMenu: false,
          InvoiceUrl: '',
          showPdfBtn: false,
        },
        //详情数据
        hiddenDetail: true,
        showPageContent: false,
        showNoData: false,
        hiddenPop: true,
        emailDisabled: true,
        emailAddress: '',
        inputName: '',
        queryData: {},
        invoiceMallId: '',
      }
    },
    onLoad() {
      const { orderno, InvoiceMallId } = this.$Route.query
      this.orderNo = orderno
      this.invoiceMallId = InvoiceMallId || ''
    },
    onShow() {
      this.getDetail()
    },
    methods: {
      //toggle显示详情
      toggleDetail() {
        this.hiddenDetail = !this.hiddenDetail
      },

      //下载、预览发票
      downloadFile(e) {
        const d = e.currentTarget.dataset
        const urlReg = d.url.substring(d.url.length - 3)
        uni.showLoading({
          title: '下载中..',
        })
        if (urlReg !== 'pdf') {
          uni.previewImage({
            current: d.url,
            urls: [d.url],
          })
          uni.getImageInfo({
            src: d.url,
            success(res) {
              uni.hideLoading()
              uni.saveImageToPhotosAlbum({
                filePath: res.path,
                success: function (data) {
                  uni.hideLoading()
                  uni.showToast({
                    title: '保存成功',
                    icon: 'success',
                    duration: 2000,
                  })
                },
                fail: function (err) {
                  uni.hideLoading()
                  if (err.errMsg === 'saveImageToPhotosAlbum:fail auth deny') {
                    common.showToast('图片保存失败，请开启图片保存权限')

                    uni.openSetting({
                      success(settingdata) {
                        if (settingdata.authSetting['scope.writePhotosAlbum']) {
                          // console.log('获取权限成功，给出再次点击图片保存到相册的提示。')
                        } else {
                          // console.log('获取权限失败，给出不给权限就无法正常使用的提示')
                        }
                      },
                    })
                  }
                },
                complete(res) {
                  uni.hideLoading()
                  // console.log(res)
                },
              })
            },
            complete(res) {
              uni.hideLoading()
              // console.log(res)
            },
          })
        } else {
          const fileurl = d.url // this.$store.getters.domain + 'a/invoicecenter/' + this.$store.getters.mid + '/Common/PdfStream?' + 'pdf=' + d.url
          // #ifdef H5
          this.$common.goRoutePage({ url: fileurl })
          // #endif
          // #ifdef MP-WEIXIN || MP-ALIPAY
          uni.downloadFile({
            url: fileurl,
            success: (res) => {
              const path = res.tempFilePath
              uni.showToast({
                title: '下载成功',
                icon: 'none',
                duration: 2000,
              })
              this.$common.goRoutePage({ url: fileurl })
              uni.openDocument({
                filePath: path,
                showMenu: true,
                fail: () => {
                  uni.showToast({
                    title: '暂不支持此类型',
                    icon: 'none',
                    duration: 2000,
                  })
                },
                complete: (res) => {
                  uni.hideLoading()
                },
              })
            },
            fail: (res) => {
              uni.showToast({
                title: '下载失败',
                icon: 'none',
                duration: 2000,
              })
              uni.hideLoading()
            },
          })
          // #endif
        }
      },

      inputCallBack(e, inputName) {
        this[inputName] = e.detail.value
        if (!this.$common.isNullOrEmpty(e.detail.value) && this.$common.isEmail(e.detail.value)) {
          this.emailDisabled = false
        } else {
          this.emailDisabled = true
        }
      },

      async sendEmail() {
        if (this.emailDisabled) return
        const postData = {
          MallID: this.invoiceMallId || this.$store.getters.mid,
          InvoiceOrderNo: this.orderNo,
          Email: this.emailAddress,
        }
        const res = await this.$axios({
          url: `api/invoicecenter/InvoiceEmail/SendEmail`,
          data: postData,
        })
        if (res.m === 1) {
          this.$common.showToast('发票发送成功，请查收')
        } else {
          this.$common.showToast('发票发送失败，请重试')
        }
      },

      closeSendPop() {
        this.hiddenPop = true
      },

      sendAgain() {
        this.hiddenPop = false
      },

      //获取开票详情
      async getDetail() {
        const postData = {
          MallID: this.invoiceMallId || this.$store.getters.mid,
          InvoiceOrderNo: this.orderNo,
        }
        const res = await this.$axios({
          url: `api/invoicecenter/InvoiceOrder/QueryInvoiceOrder`,
          data: postData,
        })
        if (res == null || res.d == null) return
        if (res.m === 1) {
          const data = res.d
          if (data.InvoiceStatus == 2 || data.InvoiceStatus == 3 || data.InvoiceStatus == -3) {
            this.showPageContent = true
            this.showNoData = false
          } else {
            this.showPageContent = false
            this.showNoData = true
            return
          }
          data.showWxMenu = true
          data.showEmailMenu = true
          data.showPdfBtn = false
          data.showTime = false
          if (data.InvoiceStatus == 3) {
            //开票成功
            if (!this.$common.isNullOrEmpty(data.InvoiceUrl)) {
              data.showPdfBtn = true
            }
            data.showTime = true
          } else if (data.InvoiceStatus == -3) {
            //开票失败
            data.showWxMenu = false
            data.showEmailMenu = false
          }
          switch (data.WxCardStatus) {
            case 0:
            case -1:
              data.showWxMenu = false
              data.wxMenuText = ''
              break
            case 1:
              data.wxMenuText = '待放入微信卡包'
              break
            case 2:
              data.wxMenuText = '已放入微信卡包'
              break
            default:
              data.wxMenuText = '放入微信卡包失败'
          }
          switch (data.EmailStatus) {
            case 0:
            case -1:
              data.showEmailMenu = false
              data.emailMenuText = ''
              break
            case 1:
              data.emailMenuText = '待发送'
              break
            case 2:
              data.emailMenuText = '已发送至邮箱'
              break
            default:
              data.emailMenuText = '发送至邮箱失败'
          }

          if (!this.$common.isNullOrEmpty(data.Email)) {
            this.emailAddress = data.Email
            this.emailDisabled = false
          }
          data.InvoiceTime = this.$common.dateFormat(data.InvoiceTime, 'yyyy-MM-dd HH:mm:ss')
          data.filterStatus = tools.filterClass(data.InvoiceStatus)
          data.filterStatusText = tools.filterStatusText(data.InvoiceStatus, data.InvoiceStatus_S)
          if (!this.$common.isNullOrEmpty(data.ProjectList)) {
            this.detailData = data
          }
        } else {
          this.showPageContent = false
          this.showNoData = true
        }
      },
    },
  }
</script>
<style lang="scss">
  @import './assets/common';

  .ei-page-body {
    position: relative;
    min-height: 100vh;
  }

  .ei-item-cp {
    padding: 16rpx 0 28rpx;
    margin-left: $padlr_normal;
    margin-right: $padlr_normal;
    border-top: 1px solid $border-gray-color;
    .ei-cp-item {
      &:not(:first-child) {
        margin-top: 24rpx;
      }
      .ei-title {
        color: $gray-300;
        font-size: $h3-font-size;
      }
      .ei-cp-con {
        margin-top: 16rpx;
        line-height: 1.4;
        font-size: $h4-font-size;
        word-break: break-all;
      }
    }
  }

  .ei-datanone {
    position: absolute;
    top: 30%;
    left: 50%;
    transform: translateX(-50%);
    .inner {
      text-align: center;
      .datanone-img {
        display: inline-block;
        width: 172rpx;
        height: 128rpx;
      }
      .state {
        font-size: 27rpx;
        color: $gray-300;
        margin-top: 45rpx;
      }
    }
  }
  .dis_center {
    display: flex;
    align-items: center;
    justify-content: center;
  }
</style>
