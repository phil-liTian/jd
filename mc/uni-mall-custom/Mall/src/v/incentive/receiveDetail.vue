<template>
  <view class="wrap">
    <!-- 主体内容 -->
    <view class="main" :style="wrapStyle">
      <!-- 参与状态 -->
      <view v-if="baseInfo.OrderState == 2 || baseInfo.OrderState == 3" class="status ing">
        <view class="status-icon uiconfont uicon-wait"></view>
        参与处理中
      </view>
      <view v-if="baseInfo.OrderState == 1" class="status success">
        <view class="status-icon uiconfont uicon-suc"></view>
        参与成功
      </view>
      <view v-if="baseInfo.OrderState == 4" class="status fail">
        <view class="status-icon uiconfont uicon-tips"></view>
        参与失败
      </view>
      <!-- 活动规则 -->
      <view class="rule">
        <view class="rule-title">
          <text class="title-text">{{ baseInfo.IBRName }}</text>
        </view>
        <view class="rule-body">
          <view class="body-item">
            <text class="item-label">参与规则</text>
            {{ baseInfo.IARName }}
          </view>
          <view class="body-item">
            <text class="item-label">参与条件</text>
            {{ baseInfo.joinCondition }}
          </view>
          <view class="body-item">
            <text class="item-label">参与时间</text>
            {{ baseInfo.createTime }}
          </view>
          <view class="body-item" style="display: block">
            <text class="item-label">赠品内容</text>
            <view class="item-content">
              <!-- 积分 -->
              <view v-if="baseInfo.IsSendScore" class="content-jtem">
                <text>1.积分：{{ baseInfo.SendScore }}积分</text>
              </view>
              <!-- 抽奖机会 -->
              <view v-if="baseInfo.IsSendLottery" class="content-jtem">
                <text>{{ (baseInfo.IsSendScore ? 1 : 0) + 1 }}.抽奖机会：</text>
                <text v-for="(ktem,kindex) in baseInfo.JoinLotteryList || []" :key="kindex" class="jtem-text">{{ ktem.Name }}x{{ ktem.SendCount }}</text>
              </view>
              <!-- 券 -->
              <view v-if="baseInfo.IsSendCoupon" class="content-jtem">
                <text>{{ (baseInfo.IsSendScore ? 1 : 0) + (baseInfo.IsSendLottery ? 1 : 0) + 1 }}.券：</text>
                <text v-for="(ktem,kindex) in baseInfo.JoinCouponList || []" :key="kindex" class="jtem-text">{{ ktem.Name }}x{{ ktem.SendCount }}</text>
              </view>
            </view>
          </view>
        </view>
        <view class="rule-item">
          <text class="item-label">领取数量</text>
          <text class="item-value"
            ><text style="color: #ff8500">{{ baseInfo.SendIARCount }}</text
            >份</text
          >
        </view>
        <view v-if="baseInfo.IsSubtractScore" class="rule-item">
          <text class="item-label">使用积分</text>
          <text class="item-value"
            ><text style="color: #ff8500">{{ baseInfo.SubtractScore * baseInfo.SendIARCount }}</text
            >积分</text
          >
        </view>
      </view>
      <!-- 赠品明细 -->
      <view v-if="baseInfo.OrderState === 1" class="detail">
        <!-- 赠品明细内容 -->
        <view class="detail-title">赠品明细</view>
        <view class="detail-body">
          <!-- 领取成功 -->
          <view v-if="(sendAll.sendScoreList_OK && sendAll.sendScoreList_OK.length) || (sendAll.sendCouponList_OK && sendAll.sendCouponList_OK.length) || (sendAll.sendLotterList_OK && sendAll.sendLotterList_OK.length)" class="body-item">
            <view class="item-title" @click="handleReceiveInfoToggle('OK_isExpand')" >
              <text class="title-text">领取成功</text>
              <view :class="['title-icon', 'uiconfont', 'uicon-arrow-right-copy',{ isExpand : sendAll.OK_isExpand  }]"></view>
            </view>
            <view  :hidden="!sendAll.OK_isExpand" class="item-body">
              <!-- 积分 -->
              <view  v-if="sendAll.sendScoreList_OK && sendAll.sendScoreList_OK.length" class="body-jtem">
                <view class="jtem-detail">
                  <view v-for="(ktem,kndex) in sendAll.sendScoreList_OK" :key="kndex"  class="detail-ktem"  @click="gotoPageLimit(`/v/user/point/list/index`,sendAll.IsSameSubGroup)">
                    <view class="ktem-icon jifen"></view>
                    <view class="ktem-text">
                      <view class="text-name">积分值:</view>
                      <text class="text-num" style="color: #ff8500">{{ ktem.Score }}</text>
                    </view>
                    <view v-if="sendAll.IsSameSubGroup" class="ktem-btn">
                      <text class="btn-text">积分明细</text>
                      <view class="btn-icon uiconfont uicon-arrow-right-copy"></view>
                    </view>
                  </view>
                </view>
              </view>
              <!-- 抽奖机会 -->
              <view v-if="sendAll.sendLotterList_OK && sendAll.sendLotterList_OK.length" class="body-jtem">
                <view class="jtem-detail">
                  <view v-for="(ktem,kndex) in sendAll.sendLotterList_OK" :key="kndex" class="detail-ktem" :data-url="ktem.Version == 2 ? ktem.LotteryUrl : (domain + 'a/lottery/' + mid + '?biid=' + ktem.BIID)" @click="gotoPage">
                    <view class="ktem-icon prize"></view>
                    <view class="ktem-text">
                      <view class="text-name">{{ ktem.BIName }}</view>
                      <text class="text-num">x {{ ktem.SendCount }}</text>
                    </view>
                    <view class="ktem-btn">
                      <text class="btn-text">查看抽奖</text>
                      <view class="uiconfont uicon-arrow-right-copy"></view>
                    </view>
                  </view>
                </view>
              </view>
              <!-- 券 -->
              <view v-if="sendAll.sendCouponList_OK && sendAll.sendCouponList_OK.length" class="body-jtem">
                <view class="jtem-detail">
                  <view v-for="(ktem,kndex) in sendAll.sendCouponList_OK" :key="kndex" class="detail-ktem"  @click="gotoPageLimit('/v/coupon/mycoupon/index',sendAll.IsCurrentMall)">
                    <view :class="'ktem-icon coupon '+ ktem.couponTypeClassName">{{ ktem.couponTypeShortName }}</view>
                    <view class="ktem-text">
                      <view class="text-name">{{ ktem.CVRName }}</view>
                    </view>
                    <view v-if="sendAll.IsCurrentMall" class="ktem-btn">
                      <text class="btn-text">查看券包</text>
                      <view class="uiconfont uicon-arrow-right-copy"></view>
                    </view>
                  </view>
                </view>
              </view>
            </view>
          </view>
          <!-- 领取中 -->
          <view
            v-if="(sendAll.sendScoreList_Wait && sendAll.sendScoreList_Wait.length) || (sendAll.sendCouponList_Wait && sendAll.sendCouponList_Wait.length) || (sendAll.sendLotterList_Wait && sendAll.sendLotterList_Wait.length)"
            class="body-item"
          >
            <view class="item-title" @click="handleReceiveInfoToggle('Wait_isExpand')">
              <text class="title-text">领取中</text>
              <view :class="['title-icon uiconfont uicon-arrow-right-copy', { isExpand : sendAll.Wait_isExpand }]"></view>
            </view>
            <view :hidden="!sendAll.Wait_isExpand" class="item-body">
              <!-- 积分 -->
              <view v-if="sendAll.sendScoreList_Wait && sendAll.sendScoreList_Wait.length" class="body-jtem">
                <view class="jtem-detail">
                  <view v-for="(ktem,kndex) in sendAll.sendScoreList_Wait" :key="kndex" class="detail-ktem"  @click="gotoPageLimit('/v/user/point/list/index',sendAll.IsSameSubGroup)">
                    <view class="ktem-icon jifen"></view>
                    <view class="ktem-text">
                      <view class="text-name">积分值:</view>
                      <text class="text-num" style="color: #ff8500">{{ ktem.Score }}</text>
                    </view>
                    <view class="ktem-btn">
                      <text class="btn-text">领取中...</text>
                    </view>
                  </view>
                </view>
              </view>
              <!-- 抽奖机会 -->
              <view v-if="sendAll.sendLotterList_Wait && sendAll.sendLotterList_Wait.length" class="body-jtem">
                <view class="jtem-detail">
                  <view v-for="(ktem,kndex) in sendAll.sendLotterList_Wait" :key="kndex" class="detail-ktem">
                    <view class="ktem-icon prize"></view>
                    <view class="ktem-text">
                      <view class="text-name">{{ ktem.BIName }}</view>
                      <text class="text-num">x {{ ktem.SendCount }}</text>
                    </view>
                    <view class="ktem-btn">
                      <text class="btn-text">领取中...</text>
                    </view>
                  </view>
                </view>
              </view>
              <!-- 券 -->
              <view v-if="sendAll.sendCouponList_Wait && sendAll.sendCouponList_Wait.length" class="body-jtem">
                <view class="jtem-detail">
                  <view v-for="(ktem,kndex) in sendAll.sendCouponList_Wait" :key="kndex" class="detail-ktem">
                    <view :class="'ktem-icon coupon' + ktem.couponTypeClassName">{{ ktem.couponTypeShortName }}</view>
                    <view class="ktem-text">
                      <view class="text-name">{{ ktem.CVRName }}</view>
                    </view>
                    <view class="ktem-btn">
                      <text class="btn-text">领取中...</text>
                    </view>
                  </view>
                </view>
              </view>
            </view>
          </view>
          <!-- 领取失败 -->
          <view
            v-if="(sendAll.sendScoreList_Fail && sendAll.sendScoreList_Fail.length) || (sendAll.sendCouponList_Fail && sendAll.sendCouponList_Fail.length) || (sendAll.sendLotterList_Fail && sendAll.sendLotterList_Fail.length)"
            class="body-item"
          >
            <view class="item-title" @click="handleReceiveInfoToggle('Fail_isExpand')" >
              <text class="title-text">领取失败</text>
              <view :class="['title-icon uiconfont uicon-arrow-right-copy', {  isExpand : sendAll.Fail_isExpand }]"></view>
            </view>
            <view :hidden="!sendAll.Fail_isExpand" class="item-body">
              <!-- 积分 -->
              <view v-if="sendAll.sendScoreList_Fail && sendAll.sendScoreList_Fail.length" class="body-jtem">
                <view class="jtem-detail">
                  <view
                    v-for="(ktem,kndex) in sendAll.sendScoreList_Fail"
                   :key="kndex"
                    class="detail-ktem fail"
                    style="display: block"
                    @click="handleResetReceive('sendScoreList_Fail',kndex,1,ktem.ScoreNumber)"
                  >
                    <view style="display: flex; align-items: center">
                      <view class="ktem-icon jifen"></view>
                      <view class="ktem-text">
                        <view class="text-name">积分值:</view>
                        <text class="text-num" style="color: #ff8500">{{ ktem.Score }}</text>
                      </view>
                    </view>
                    <view class="ktem-reason">
                      <text class="reason-text">{{ ktem.SendMsg }}</text>
                      <text class="reason-btn">重新领取</text>
                    </view>
                  </view>
                </view>
              </view>
              <!-- 抽奖机会 -->
              <view v-if="sendAll.sendLotterList_Fail && sendAll.sendLotterList_Fail.length" class="body-jtem">
                <view class="jtem-detail">
                  <view
                    v-for="(ktem,kndex) in sendAll.sendLotterList_Fail"
                   :key="kndex"
                    class="detail-ktem fail"
                    style="display: block"
                    @click="handleResetReceive('sendLotterList_Fail',kndex,3,ktem.ID,ktem,BIID)"
                  >
                    <view style="display: flex; align-items: center">
                      <view class="ktem-icon prize"></view>
                      <view class="ktem-text">
                        <view class="text-name">{{ ktem.BIName }}</view>
                        <text class="text-num">x {{ ktem.SendCount }}</text>
                      </view>
                    </view>
                    <view class="ktem-reason">
                      <text class="reason-text">{{ ktem.SendMsg }}</text>
                      <text class="reason-btn">重新领取</text>
                    </view>
                  </view>
                </view>
              </view>
              <!-- 券 -->
              <view v-if="sendAll.sendCouponList_Fail && sendAll.sendCouponList_Fail.length" class="body-jtem">
                <view class="jtem-detail">
                  <view
                    v-for="(ktem,kndex) in sendAll.sendCouponList_Fail"
                   :key="kndex"
                    class="detail-ktem fail"
                    style="display: block"
                    @click="handleResetReceive('sendCouponList_Fail',kndex,2,ktem.ID,ktem.PICMID)"
                  >
                    <view style="display: flex; align-items: center">
                      <view :class="'ktem-icon coupon' + ktem.couponTypeClassName">{{ ktem.couponTypeShortName }}</view>
                      <view class="ktem-text">
                        <view class="text-name">{{ ktem.CVRName }}</view>
                      </view>
                    </view>
                    <view class="ktem-reason">
                      <text class="reason-text">{{ ktem.SendMsg }}</text>
                      <text class="reason-btn">重新领取</text>
                    </view>
                  </view>
                </view>
              </view>
            </view>
          </view>
        </view>
      </view>
      <!-- 消费记录 -->
      <view v-if="baseInfo.OrderState === 1" class="record">
        <!-- 消费记录内容 -->
        <view class="record-title">参与此活动的消费记录</view>
        <view :class="['record-body',  { expand : useRecordIsExpand }]" id="recordBody">
          <view v-for="(item,index) in useRecordInfo.OrderSMTList || []" :key="index" class="body-item">
            <text>{{ item.tradeTime }}</text>
            <text>{{ item.CommercialTypeName }}</text>
            <text>{{ item.ShopName }}</text>
            <text>{{ item.Money }}元</text>
            <text v-if="useRecordInfo.IsConsumeQuota && useRecordInfo.IsConsumeScore">{{ item.Bonus }}积分</text>
          </view>
        </view>
        <view v-if="useRecordIsShowExpand" class="record-more" @click="handleUseRecordToggle">{{ useRecordIsExpand ? '收起' : '展开' }}</view>
      </view>
      <!-- 底部按钮 -->
      <view
        v-if="(sendAll.sendScoreList_Fail && sendAll.sendScoreList_Fail.length) || (sendAll.sendCouponList_Fail && sendAll.sendCouponList_Fail.length) || (sendAll.sendLotterList_Fail && sendAll.sendLotterList_Fail.length)"
        class="footer-btn"
        @tap="handleOneKeyReceive"
        >一键补领</view
      >
    </view>
  </view>
  </template>
<script>
  import IncentiveDesc from './utils/IncentiveDesc'
  import CouponType from './utils/CouponType'

  export default {
    data() {
      return {
        id: '',
        baseInfo: {},
        sendAll: {},
        btnProcess: false,
        useRecordInfo: {},
        useRecordIsShowExpand: false,
        useRecordIsExpand: false,
      }
    },
    computed: {
      domain() {
        return this.$store.getters.domain
      },
      mid() {
        return this.$store.getters.mid
      },
    },
    onLoad() {
      this.id = this.$Route.query.id
      this.getBaseInfo()
    },
    methods: {
      getBaseInfo() {
        const para = {
          MallID: this.mid,
          ID: this.id,
        }
        this.$axios({ url: `a/incentive/API/Order/GetOrderBaseInfo?_type=3`, data: para }).then((res) => {
          if (res.d) {
            res.d.joinCondition = IncentiveDesc.JoinConditionDesc(res.d)
            res.d.createTime = this.$common.dateFormat(res.d.CreateTime, 'yyyy.MM.dd HH:mm:ss')
            this.baseInfo = res.d
            // 关联埋点
            const _sa = this._sa
            this._sa = {
              ..._sa,
              tit: res.d.IBRName,
              id: res.d.ID,
            }
            // 只有当订单状态处于参与成功时，才会展示"赠品明细"和"参与此活动的消费记录"
            if (res.d.OrderState === 1) {
              this.handleReceiveInfo()
              this.getUseRecord()
            }
          }
        })
      },
      handleReceiveInfo() {
        // 处理领取信息的逻辑
        const sendAll = {
          IsSameSubGroup: this.baseInfo.IsSameSubGroup, // 是否相同子集团
          IsCurrentMall: this.baseInfo.IsCurrentMall, // 是否本商场
          sendScoreList_OK: [], // 积分成功列表
          sendScoreList_Wait: [], // 积分等待列表
          sendScoreList_Fail: [], // 积分失败列表
          sendCouponList_OK: [], // 发券成功列表
          sendCouponList_Wait: [], // 发券等待列表
          sendCouponList_Fail: [], // 发券失败列表
          sendLotterList_OK: [], // 发抽奖成功列表
          sendLotterList_Wait: [], // 发抽奖等待列表
          sendLotterList_Fail: [], // 发抽奖失败列表
          OK_isExpand: true, // 成功列表是否展开
          Wait_isExpand: true, // 等待列表是否展开
          Fail_isExpand: true, // 失败列表是否展开
        }
        // 积分
        if (this.baseInfo.SendScoreList && this.baseInfo.SendScoreList.length > 0) {
          for (let i = 0; i < this.baseInfo.SendScoreList.length; i++) {
            const sendScore = this.baseInfo.SendScoreList[i]
            if (sendScore.SendState == 2) {
              // 发送成功
              sendAll.sendScoreList_OK.push(sendScore)
            } else if (sendScore.SendState == 1) {
              // 等待发送
              sendAll.sendScoreList_Wait.push(sendScore)
            } else if (sendScore.SendState == 3) {
              // 发送失败
              sendAll.sendScoreList_Fail.push(sendScore)
            }
          }
        }
        // 卡券
        if (this.baseInfo.SendCouponList && this.baseInfo.SendCouponList.length > 0) {
          for (let i = 0; i < this.baseInfo.SendCouponList.length; i++) {
            const sendCoupon = this.baseInfo.SendCouponList[i]
            sendCoupon.couponTypeShortName = CouponType.getDesc(sendCoupon.Type)
            sendCoupon.couponTypeClassName = CouponType.getClass(sendCoupon.Type)
            if (sendCoupon.SendState == 2) {
              // 发送成功
              sendAll.sendCouponList_OK.push(sendCoupon)
            } else if (sendCoupon.SendState == 1) {
              // 等待发送
              sendAll.sendCouponList_Wait.push(sendCoupon)
            } else if (sendCoupon.SendState == 3) {
              // 发送失败
              sendAll.sendCouponList_Fail.push(sendCoupon)
            }
          }
        }
        // 抽奖
        if (this.baseInfo.SendLotteryList && this.baseInfo.SendLotteryList.length > 0) {
          for (let i = 0; i < this.baseInfo.SendLotteryList.length; i++) {
            const sendLotter = this.baseInfo.SendLotteryList[i]
            if (sendLotter.SendState == 2) {
              // 发送成功
              sendAll.sendLotterList_OK.push(sendLotter)
            } else if (sendLotter.SendState == 1) {
              // 等待发送
              sendAll.sendLotterList_Wait.push(sendLotter)
            } else if (sendLotter.SendState == 3) {
              // 发送失败
              sendAll.sendLotterList_Fail.push(sendLotter)
            }
          }
        }
        this.sendAll = sendAll

      },
      // 赠品明细面板toggle
      handleReceiveInfoToggle(e) {
        const key = e
        this.sendAll[key] = !this.sendAll[key]
      },
      async handleResetReceive(arrName,index, type,sendid, biid = 0, picmid = 0) {
        // 重新领取的逻辑
        // const { arrname: arrName, index, type, sendid, biid = 0, picmid = 0 } = e.currentTarget.dataset
        if (this.btnProcess) {
          uni.showModal({
            title: '提示',
            content: '正在提交数据，请稍后再试！',
            showCancel: false,
          })
          return
        }
        this.btnProcess = true
        const res = await this.$axios({
          url: `a/incentive/API/Order/GetSendOneFail?_type=3`,
          data: {
            OrderID: this.id,
            SendID: sendid,
            SendType: type,
            BIID: biid,
            PICMID: picmid,
            MallID: this.mid,
          },
        })
        if (res?.d) {
          if (res.d.SendState == 3) { // 发放失败
            uni.showModal({
              title: '补领失败',
              content: res.d.SendMsg,
              showCancel: false,
            })
            this.sendAll[arrName][index].SendMsg = es.d.SendMsg
          } else { // 发放成功
            uni.showModal({
              title: '补领成功',
              content: '恭喜，该赠品已补领成功',
              showCancel: false,
            })
            // 重新加载赠品列表数据
            that.getBaseInfo()
          }
        }
        this.btnProcess = false
      },
      async handleOneKeyReceive() {
        // 一键补领的逻辑
        if (this.btnProcess) {
          uni.showModal({
            title: '提示',
            content: '正在提交数据，请稍后再试！',
            showCancel: false,
          })
          return
        }
        this.btnProcess = true
        const res = await this.$axios({
          url: `a/incentive/API/Order/GetSendAllFail?_type=3`,
          data: {
            OrderID: this.id,
            MallID: this.mid,
          },
        })
        if (res?.d) {
          if (res.d.IsAllSuccess) {
            uni.showModal({
              title: '补领成功',
              content: '恭喜，所有发放失败的赠品已全部补领成功',
              showCancel: false,
            })
          } else if (res.d.IsAllFail) {
            uni.showModal({
              title: '补领失败',
              content: '抱歉，所有发放失败的赠品全部补领失败',
              showCancel: false,
            })
          } else {
            uni.showModal({
              title: '补领完成',
              content: res.d.Msg,
              showCancel: false,
            })
          }
          // 重新加载赠品列表数据
          that.getBaseInfo()
        }
        this.btnProcess = false
      },
      async getUseRecord() {
        // 查询消费记录的逻辑
        const res = await this.$axios({
          url: `a/incentive/API/Order/GetOrderSMTList?_type=3`,
          data: {
            ID: this.id,
            MallID: this.mid,
          },
        })
        if (res?.d) {
          res.d.OrderSMTList =
            res.d.OrderSMTList?.map((item) => {
              item.tradeTime = this.$common.dateFormat(item.TradeTime, 'yyyy.MM.dd HH:mm:ss')
              return item
            }) || []
          this.useRecordInfo = res.d
        }
        this.$nextTick(async () => {
          const recordBodyHeight = (await this.$common.queryElementInfoSync(`#recordBody`, this))?.height
          this.useRecordIsExpand = recordBodyHeight >= 100
        })
      },
      handleUseRecordToggle() {
        this.useRecordIsExpand = !this.useRecordIsExpand
      },
      gotoPageLimit(url,isgotopage) {

        isgotopage && this.$common.goRoutePage({ url })
      },
    },
  }
</script>
<style>
  page {
    min-height: 100vh;
    background-color: #eee;
  }
</style>
<style lang="scss" scoped>
  .wrap {
    .main {
      .status {
        display: flex;
        height: 76rpx;
        padding: 0 20rpx;
        align-items: center;
        font-size: 28rpx;
        &.success {
          color: #7ab836;
          background-color: rgba(122, 184, 54, 0.1);
        }
        &.fail {
          color: #ff6054;
          background-color: #ffcfcc;
        }
        &.ing {
          color: #ff8500;
          background-color: rgba(255, 133, 0, 0.2);
        }
        .status-icon {
          margin-right: 20rpx;
        }
      }
      .rule {
        background-color: #fff;
        .rule-title {
          display: flex;
          padding: 20rpx;
          justify-content: space-between;
          align-items: center;
          font-size: 32rpx;
          color: #333;
          border-bottom: 1px solid #f2f2f2;
        }
        .rule-body {
          padding: 20rpx;
          .body-item {
            display: flex;
            font-size: 28rpx;
            color: #333;
            margin-bottom: 20rpx;
            &:last-child {
              margin-bottom: 0;
            }
            .item-label {
              flex: none;
              color: #666;
              margin-right: 20rpx;
            }
            .item-content {
              margin-top: 20rpx;
              .content-jtem {
                font-size: 28rpx;
                color: #333;
                margin-bottom: 20rpx;
                &:last-child {
                  margin-bottom: 0;
                }
                .jtem-text:not(:last-child)::after {
                  content: '、';
                }
              }
            }
          }
        }
        .rule-item {
          display: flex;
          height: 100rpx;
          padding: 0 20rpx;
          justify-content: space-between;
          align-items: center;
          font-size: 32rpx;
          color: #333;
          border-top: 1px solid #f2f2f2;
        }
      }
      .detail {
        .detail-title {
          padding: 20rpx;
          font-size: 28rpx;
          color: #666;
        }
        .detail-body {
          .body-item {
            background-color: #fff;
            margin-bottom: 20rpx;
            &:last-child {
              margin-bottom: 0;
            }
            .item-title {
              display: flex;
              padding: 20rpx;
              justify-content: space-between;
              align-items: center;
              font-size: 32rpx;
              color: #333;
              border-bottom: 1px solid #f2f2f2;
              .title-text {
                margin-right: 20rpx;
              }
              .title-icon {
                flex: none;
                 transform: rotateZ(90deg);
                &.isExpand {
                  transform: rotateZ(-90deg);
                }
              }
            }
            .item-body {
              padding: 20rpx;
              .body-jtem {
                margin-bottom: 20rpx;
                &:last-child {
                  margin-bottom: 0;
                }
                .jtem-detail {
                  .detail-ktem {
                    display: flex;
                    padding: 20rpx;
                    align-items: center;
                    background-color: #f4f4f4;
                    border-radius: 10rpx;
                    margin-bottom: 20rpx;
                    &:last-child {
                      margin-bottom: 0;
                    }
                    &.fail {
                      background-image: url('https://i1.mallcoo.cn/sp_mall/75148309-f3f0-4e5f-8851-afb3ce886a6e.png');
                      background-repeat: no-repeat;
                      background-position: calc(100% - 20rpx) center;
                      background-size: 132rpx;
                    }
                    .ktem-icon {
                      flex: none;
                      width: 60rpx;
                      height: 60rpx;
                      &.jifen {
                        background: url('https://i1.mallcoo.cn/sp_mall/7a0f7fd2-416a-439b-bdd8-d7fed7d2207d.png') no-repeat;
                        background-size: 30px auto;
                      }
                      &.prize {
                        background: url('https://i1.mallcoo.cn/sp_mall/7a0f7fd2-416a-439b-bdd8-d7fed7d2207d.png') no-repeat;
                        background-size: 30px auto;
                        background-position: 0 -34px;
                      }
                      &.coupon {
                        display: flex;
                        justify-content: center;
                        align-items: center;
                        font-size: 24rpx;
                        color: #fff;
                        border-radius: 50%;
                        &.archkind1 {
                          background-color: #f7c328;
                        }
                        &.archkind2 {
                          background-color: #f47498;
                        }
                        &.archkind3 {
                          background-color: #d798e9;
                        }
                        &.archkind4 {
                          background-color: #1dd2a6;
                        }
                        &.archkind5 {
                          background-color: #56b9f2;
                        }
                        &.archkind6 {
                          background-color: #ff8453;
                        }
                      }
                    }
                    .ktem-text {
                      flex: auto;
                      display: flex;
                      padding: 0 20rpx;
                      align-items: center;
                      .text-name {
                        max-width: 300rpx;
                        font-size: 32rpx;
                        color: #333;
                        margin-right: 20rpx;
                        @extend %ellipsis;
                      }
                      .text-num {
                        font-size: 28rpx;
                        color: #333;
                      }
                    }
                    .ktem-btn {
                      flex: none;
                      display: flex;
                      align-items: center;
                      font-size: 28rpx;
                      color: #666;
                      .btn-text {
                        margin-right: 6rpx;
                      }
                      .btn-icon {
                        // transform: rotateZ(180deg);
                      }
                    }
                    .ktem-reason {
                      font-size: 28rpx;
                      color: #333;
                      margin-top: 20rpx;
                      .reason-btn {
                        color: #56b9f2;
                        margin-left: 6rpx;
                      }
                    }
                  }
                }
              }
            }
          }
        }
      }
      .record {
        .record-title {
          padding: 20rpx;
          font-size: 28rpx;
          color: #666;
        }
        .record-body {
          max-height: 200rpx;
          padding: 20rpx;
          background-color: #fff;
          overflow: hidden;
          &.expand {
            max-height: unset;
          }
          .body-item {
            font-size: 28rpx;
            color: #333;
            margin-bottom: 20rpx;
            &:last-child {
              margin-bottom: 0;
            }
            text {
              margin-right: 20rpx;
              &:last-child {
                margin-right: 0;
              }
            }
          }
        }
        .record-more {
          padding: 0 20rpx 20rpx;
          font-size: 28rpx;
          color: #56b9f2;
          background-color: #fff;
        }
      }
      .footer-btn {
        display: flex;
        height: 80rpx;
        justify-content: center;
        align-items: center;
        font-size: 32rpx;
        color: #fff;
        background: $btn-bg;
        margin-top: 20rpx;
      }
    }
  }
</style>
