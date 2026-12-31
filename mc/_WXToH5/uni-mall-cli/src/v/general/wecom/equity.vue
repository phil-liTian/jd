<template>
  <view>
    <mc-head :title="headTitle"></mc-head>
    <view class="wrap" :style="wrapStyle" v-if="detailData">
      <view class="page-body">
        <view class="section">
          <view class="title">权益详情</view>
          <view class="content">
            <!-- 券 -->
            <block v-if="detailData.equityType === 1">
              <view class="item">
                <view class="label">券名称</view>
                <view class="value">{{ detailData.couponInfo.name }}</view>
              </view>
              <view class="item">
                <view class="label">券类型</view>
                <view class="value">{{ detailData.couponInfo.typeName }}</view>
              </view>
              <view class="item">
                <view class="label">有效期</view>
                <view class="value">{{ detailData.couponInfo.validity || '' }}</view>
              </view>
              <view class="item">
                <view class="label">优惠内容</view>
                <view class="value">{{ detailData.couponInfo.desc || '' }}</view>
              </view>
              <view class="item">
                <view class="label">领取数量</view>
                <view class="value">{{ detailData.receiveNum }}{{ detailData.unit }}</view>
              </view>
              <view class="item">
                <view class="label">领取限制</view>
                <view class="value">{{ detailData.inviteLimitDesc }}</view>
              </view>
            </block>

            <!-- 积分 -->
            <block v-if="detailData.equityType === 2">
              <view class="item">
                <view class="label">积分</view>
                <view class="value">{{ detailData.receiveNum }}{{ detailData.unit }}</view>
              </view>
              <view class="item">
                <view class="label">领取限制</view>
                <view class="value">{{ detailData.inviteLimitDesc }}</view>
              </view>
            </block>

            <!-- 游戏 -->
            <block v-if="detailData.equityType === 3">
              <view class="item">
                <view class="label">游戏活动名称</view>
                <view class="value">{{ detailData.lotteryInfo.lotteryName }}</view>
              </view>
              <view class="item">
                <view class="label">游戏类型</view>
                <view class="value">{{ detailData.lotteryInfo.lotteryTypeName }}</view>
              </view>
              <view class="item">
                <view class="label">有效期</view>
                <view class="value">{{ detailData.lotteryInfo.lotteryStartTime + '-' + detailData.lotteryInfo.lotteryEndTime }}</view>
              </view>
              <view class="item">
                <view class="label">领取数量</view>
                <view class="value">{{ detailData.receiveNum }}{{ detailData.unit }}</view>
              </view>
              <view class="item">
                <view class="label">领取限制</view>
                <view class="value">{{ detailData.inviteLimitDesc }}</view>
              </view>
            </block>
          </view>
        </view>
        <view class="fixb_btn">
          <button class="btn2" @click="sendData">确认领取</button>
        </view>
      </view>
    </view>

    <mc-modal ref="mcModal"></mc-modal>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'

  export default {
    data() {
      return {
        headTitle: '领取权益',
        sendJobId: 0,
        detailData: null,
        unitType: {
          1: '张',
          2: '积分',
          3: '次',
        },
        isSubmit: false,
      }
    },

    computed: {
      ...mapGetters(['mid', 'platform', 'appId', 'miniOpenId']),
    },

    onLoad() {
      const { sendJobId } = this.$Route.query
      this.sendJobId = sendJobId || 0
      this.getDetail()
    },

    methods: {
      async getDetail() {
        const res = await this.$axios({
          url: 'api/enterprisewx/equity/detail',
          data: {
            id: this.sendJobId,
          },
        })

        if (res?.m === 1 && res.d?.bizCode === 1) {
          const result = res.d.data || {}
          const unit = this.unitType[result.equityType]
          result.unit = unit

          // 领取限制
          let inviteLimitDesc = ''
          // 开启数量限制
          if (result.receiveNumRestriction) {
            inviteLimitDesc += result.isMaxReceiveNum ? `每人限领${result.maxReceiveNum}${unit}\n` : ''
            inviteLimitDesc += result.isMaxReceiveNumOfDay ? `每人每天限领${result.maxReceiveNumOfDay}${unit}\n` : ''
          }
          // 开启范围限制
          if (result.receiveScopeRestriction) {
            inviteLimitDesc += result.isReceiveOfCustomerTags ? `仅客户标签"${result.receiveOfCustomerTags.join('、')}"用户可领取\n` : ''
            inviteLimitDesc += result.isReceiveOfCorpUsers ? `仅对应客户联系人"${result.receiveOfCorpUsers.join('、')}"的客户可领取\n` : ''
            inviteLimitDesc += result.isReceiveOfCorpChats ? `仅对应客户群"${result.receiveOfCorpChats.join('、')}"内客户可领取\n` : ''
            inviteLimitDesc += result.isMemberCardType ? `仅对应${result.memberCardType.join('、')}可领取\n` : ''
            inviteLimitDesc += result.isMcMemberPlus ? `仅付费会员可领取` : ''
          }
          result.inviteLimitDesc = inviteLimitDesc || '无'

          this.detailData = result
        }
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

      async sendData() {
        if (!this.$common.isLogin()) {
          this.$showModal({
            name: 'mcModal',
            title: '温馨提示',
            content: '您尚未登录，无法领取会员权益，请登录后重试',
            cancelText: '取消',
            confirmText: '去登录',
            success: (res) => {
              if (res.confirm) {
                this.$common.goAuthPage({
                  url: this.pageUrl,
                })
              }
            },
          })
          return
        }

        if (this.isSubmit) return

        this.isSubmit = true

        uni.showLoading({
          title: '领取中...',
          mask: true,
        })

        const obj = {}

        if (this.platform === 'mp-weixin') {
          obj.unionId = '' // 等多端转微信小程序再补充
          obj.miniOpenId = this.miniOpenId
          if (!obj.unionId) {
            obj.code = await this.getWxLoginCode()
            obj.appId = this.appId
          }
        } else {
          obj.openId = this.miniOpenId
        }

        const postData = {
          equitySendJobId: this.sendJobId,
          mallId: this.mid,
          ...obj,
        }

        try {
          const res = await this.$axios({
            url: 'api/enterprisewx/equity/save',
            data: postData,
          })

          if (res?.m === 1 && res.d?.bizCode === 1) {
            this.gotoResultPage({
              status: 1,
              message: '',
            })
          } else {
            this.gotoResultPage({
              status: 0,
              message: res?.d?.msg || '权益发放失败',
            })
          }
        } catch (error) {
          this.gotoResultPage({
            status: 0,
            message: error?.message || '权益发放失败',
          })
        } finally {
          this.isSubmit = false
          uni.hideLoading()
        }
      },

      gotoResultPage(result) {
        this.$common.goRoutePage({
          url: `/v/general/wecom/equityresult?sendJobId=${this.sendJobId}&status=${result.status}&message=${encodeURIComponent(encodeURIComponent(result.message))}`,
        })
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
  .page-body {
    padding: 23rpx 32rpx;
  }

  .section {
    padding: 25rpx 25rpx 37rpx;
    box-shadow: 0px 0px 20rpx 0px rgba(204, 204, 204, 0.3);
    border-radius: 16rpx;
    background: #fff;

    & + .section {
      margin-top: 20rpx;
    }

    .title {
      font-size: 32rpx;
      color: #333;
      font-weight: 500;
      margin-bottom: 26rpx;
    }

    .content {
      .item {
        display: flex;

        .label {
          font-size: 28rpx;
          color: #606267;
          margin-right: 40rpx;
        }

        .value {
          flex: 1;
          min-width: 0;
          font-size: 28rpx;
          color: #303133;
          word-break: break-all;
          text-align: right;
          white-space: pre-line;
        }

        & + .item {
          margin-top: 33rpx;
        }
      }
    }
  }
</style>
