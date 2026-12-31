<template>
  <view class="wrap">
    <!-- 顶部导航 -->
    <mc-head :backdelta="1" :homeurl="'123123'" title="确认领取"></mc-head>
    <!-- 主体内容 -->
    <view class="main" :style="wrapStyle">
      <!-- 活动规则 -->
      <view class="rule" id="rule">
        <view class="rule-title">
          <text class="title-text">{{ ruleName }}</text>
        </view>
        <view class="rule-body">
          <view class="body-item">
            <text class="item-label">参与条件</text>
            {{ ruleInfo.joinCondition }}
          </view>
          <view class="body-item" v-if="!ruleInfo.HideJoinCount">
            <text class="item-label">参与名额</text>
            <text style="color: #ff8500">{{ ruleInfo.JoinCount - ruleInfo.StoreOverJoinCount }}</text
            >/{{ ruleInfo.JoinCount }}
          </view>
          <view v-if="ruleInfo.JoinCountLimit != 1" class="body-item">
            <text class="item-label">参与次数</text>
            <view class="item-join-num">
              <text>{{ ruleInfo.joinTimes }}</text>
              <view v-if="ruleInfo.IsExtraChance" class="join-num-extra" @click="handleExtraModal">
                <block v-if="ruleInfo.StoreOverExtraChanceCount <= 0">可额外获得参与机会</block>
                <block v-else>您有额外{{ ruleInfo.StoreOverExtraChanceCount }}次机会可用</block>
                <view class="extra-icon"></view>
              </view>
            </view>
          </view>
          <view v-if="ruleInfo.JoinCardTypeList && ruleInfo.JoinCardTypeList.length" class="body-item">
            <text class="item-label">会员限制</text>
            {{ ruleInfo.JoinCardTypeDesc }}
          </view>
          <view v-if="ruleInfo.IsSubtractScore" class="body-item">
            <text class="item-label">积分扣减</text>
            每领取一份，需扣减<text style="color: #ff8500">{{ ruleInfo.SubtractScore }}</text
            >积分
          </view>
          <view class="body-item" style="display: block">
            <text class="item-label">赠品内容</text>
            <view class="item-content">
              <!-- 积分 -->
              <view v-if="ruleInfo.IsSendScore" class="content-jtem">
                <text>1.积分：{{ ruleInfo.SendScore }}积分</text>
              </view>
              <!-- 抽奖机会 -->
              <view v-if="ruleInfo.IsSendLottery" class="content-jtem">
                <text>{{ (ruleInfo.IsSendScore ? 1 : 0) + 1 }}.抽奖机会：</text>
                <text v-for="(ktem, kndex) in ruleInfo.JoinLotteryList || []" :key="kndex" class="jtem-text">{{ ktem.Name }}x{{ ktem.SendCount }}</text>
              </view>
              <!-- 券 -->
              <view v-if="ruleInfo.IsSendCoupon" class="content-jtem">
                <text>{{ (ruleInfo.IsSendScore ? 1 : 0) + (ruleInfo.IsSendLottery ? 1 : 0) + 1 }}.券：</text>
                <text v-for="(ktem, kndex) in ruleInfo.JoinCouponList || []" :key="kndex" class="jtem-text">{{ ktem.Name }}x{{ ktem.SendCount }}</text>
              </view>
            </view>
          </view>
        </view>
      </view>
      <!-- 主控部分 -->
      <view v-show="showMainControl">
        <!-- 选择领取数量面板 -->
        <view class="select-panel">
          <view class="panel-title" @click="handleSelectUseRecord">
            <text class="title-text">消费记录</text>
            <view class="title-btn">
              <view v-if="smtTotal.idArray && smtTotal.idArray.length" class="btn-text">
                已选择
                <block v-if="ruleInfo.IsConsumeQuota">
                  <block v-if="ruleInfo.IsConsumeMoney">
                    <text style="color: #ff8500">{{ smtTotal.sumAmount }}</text
                    >元
                  </block>
                  <block v-else>
                    <text style="color: #ff8500">{{ smtTotal.sumBonus }}</text
                    >积分
                  </block>
                </block>
                <text style="color: #ff8500">{{ smtTotal.curnum }}</text
                >条记录
              </view>
              <view v-else class="btn-text" style="color: #ff8500">请选择</view>
              <view class="btn-icon uiconfont uicon-arrow-right-copy"></view>
            </view>
          </view>
          <view class="panel-body">
            <view class="body-name">领取数量</view>
            <mc-count class="body-count" :v="smtTotal.maxcount > 1 ? smtTotal.maxcount : 1" :min="1" :max="smtTotal.maxcount > 1 ? smtTotal.maxcount : 1" @callback="mcCountCallback"></mc-count>
            <view class="body-tips">（最多可领取{{ smtTotal.maxcount > 1 ? smtTotal.maxcount : 1 }}份）</view>
          </view>
        </view>
        <!-- 友情提示 -->
        <view class="notice">友情提示：该活动中使用的消费记录，不可再次参与本活动中的其他规则</view>
        <!-- 底部按钮 -->
        <view :class="['footer-btn', { disabled: submitBtnDisabled }]" @tap="handleSubmit">{{ submitBtnName }}</view>
      </view>
      <!-- 选择小票部分 -->
      <view v-show="!showMainControl">
        <!-- 标题 -->
        <view class="title" id="title">请选择消费记录</view>
        <!-- 消费记录 -->
        <scroll-view scroll-y class="use-record-area" :style="'height:' + useRecordAreaHeight + 'px;'" @scrolltolower="useRecordLoadMore">
          <view class="list">
            <checkbox-group @change="handleUseRecordChange">
              <label :class="['list-item', { disabled: item.disabled }]" v-for="(item, index) in dataTableObj.list" :key="index">
                <checkbox :value="item.ID" :disabled="item.disabled" :checked="item.checked" color="#ff8500" class="item-check" />
                <view class="item-content">
                  <view class="content-left">
                    <view class="left-title">{{ item.CommercialTypeName }} {{ item.ShopName }}</view>
                    <view class="left-sub">{{ item.tradeTime }}</view>
                  </view>
                  <view class="content-right">{{ item.CBHStateDesc }}</view>
                </view>
                <view class="item-num">
                  <view class="num-money">{{ item.RealAmount }}元</view>
                  <view v-if="ruleInfo.IsConsumeQuota && ruleInfo.IsConsumeScore" class="num-point">{{ item.RealBonus }}积分</view>
                </view>
              </label>
            </checkbox-group>
          </view>
        </scroll-view>
        <!-- 选择结果 -->
        <view class="select-result">
          <view class="result-text"
            >已选择消费记录<text style="color: #ff8500">{{ smtTotal.curnum }}</text
            >条
            <block v-if="ruleInfo.IsConsumeQuota">
              <block v-if="ruleInfo.IsConsumeMoney">
                ，消费金额<text style="color: #ff8500">{{ smtTotal.sumAmount }}</text
                >元
              </block>
              <block v-else>
                ，<text style="color: #ff8500">{{ smtTotal.sumBonus }}</text
                >积分
              </block>
            </block>
          </view>
          <view class="result-btn" @click="handleSelectOk">选好了</view>
        </view>
      </view>
    </view>
  </view>
</template>

<script>
  import IncentiveDesc from './utils/IncentiveDesc'
  import Calc from './utils/Calc.js'
  export default {
    data() {
      return {
        dataTableObj: {
          pageNum: 1,
          pageSize: 10,
          total: 0,
          list: [],
        },
        listLoading: false,
        listFinished: false,
        incentiveId: '',
        ruleId: '',
        ruleName: '',
        userBonus: 0,
        ruleInfo: {},
        showMainControl: true,
        useRecordAreaHeight: 0,
        smtTotal: {
          idArray: [],
          curnum: 0,
          sumAmount: 0,
          sumBonus: 0,
          maxcount: 0,
          v: 1,
          dayString: '',
        },
        isFirstClickSelectUseRecord: true,
        submitBtnDisabled: false,
        submitBtnName: '确认参与',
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
      const options = this.$Route.query
      this.incentiveId = options.ibrID
      this.ruleId = options.iarID
      this.ruleName = decodeURIComponent(options.ruleName)
      this.userBonus = options.userBonus
      this.getRuleInfo()
    },
    onReachBottom() {
      if (!this.listFinished) {
        this.listLoading = true
        this.searchList()
      }
    },
    methods: {
      getRuleInfo() {
        const para = {
          MallID: this.mid,
          IBRID: this.incentiveId,
          IARID: this.ruleId,
        }
        this.$axios({ url: `a/incentive/API/order/GetIARInfoByID?_type=3`, data: para }).then((res) => {
          if (res.d) {
            res.d.joinCondition = IncentiveDesc.JoinConditionDesc(res.d)
            res.d.joinTimes = IncentiveDesc.JoinCountLimitDesc(res.d.JoinCountLimit, res.d.JoinLimitCount)
            this.ruleInfo = res.d
            // 关联埋点
            this._sa = {
              ...this._sa,
              tit: this.ruleName,
              id: this.ruleId,
            }
          }
        })
      },
      handleExtraModal() {
        uni.showModal({
          title: '额外参与机会说明',
          content: this.ruleInfo.ExtraChanceExplain,
          showCancel: false,
          confirmText: '好的',
        })
      },
      mcCountCallback(e) {
        this.smtTotal.v = e.detail.count
      },
      async handleSelectUseRecord() {
        this.showMainControl = false
        const that = this
        if (this.isFirstClickSelectUseRecord) {
          this.isFirstClickSelectUseRecord = false
          // this.$nextTick(async () => {
          // const ruleHeight = await this.$common.queryElementInfoSync(`#rule`, that)
          const titleHeight = await this.$common.queryElementInfoSync(`#title`, that)
          console.log(titleHeight, 'heidgg', uni.getSystemInfoSync())
          this.useRecordAreaHeight = uni.getSystemInfoSync().windowHeight - uni.getSystemInfoSync().statusBarHeight - 44 - titleHeight?.top - titleHeight?.height
          this.searchList()
          // })
        }
      },
      searchList() {
        const para = {
          MallID: this.mid,
          IBRID: this.incentiveId,
          IARID: this.ruleId,
          IncentiveType: 0,
          PageIndex: this.dataTableObj.pageNum++,
          PageSize: this.dataTableObj.pageSize,
        }
        this.$axios({ url: `a/incentive/API/order/GetCBHByPage?_type=3`, data: para })
          .then((res) => {
            this.listLoading = false
            if (res.d && res.d.length) {
              res.d = res.d.map((item) => {
                item.ID = item.ID + ''
                item.tradeTime = this.$common.dateFormat(item.TradeTime, 'yyyy.MM.dd HH:mm:ss')
                item.disabled = item.CBHState != 1
                if ((this.ruleInfo.IsEverydayHeapConsume || this.ruleInfo.IsSingleConsume) && !this.$common.isNullOrEmpty(this.smtTotal.dayString)) {
                  item.disabled = item.DayString !== this.smtTotal.dayString
                }
                item.checked = false
                return item
              })
              this.dataTableObj.list = this.dataTableObj.pageNum === 2 ? res.d : this.dataTableObj.list.concat(res.d)
            } else {
              this.listFinished = true
            }
          })
          .catch((res) => {
            console.log(res)
            this.listLoading = false
          })
      },
      useRecordLoadMore() {
        if (!this.listFinished) {
          this.listLoading = true
          this.searchList()
        }
      },
      // 勾选消费记录
      handleUseRecordChange(e) {
        const values = e.detail.value

        this.smtTotal.idArray = []
        this.smtTotal.sumAmount = 0
        this.smtTotal.sumBonus = 0
        this.smtTotal.curnum = values.length
        if (this.ruleInfo.IsSingleConsume && this.smtTotal.curnum === 1) {
          // 单笔消费
          this.smtTotal.dayString = 'one'
        } else {
          // 每日或累计消费
          this.smtTotal.dayString = ''
        }

        // 求总和
        this.dataTableObj.list.forEach((item) => {
          if (values.includes(item.ID)) {
            this.smtTotal.sumAmount = Calc.Add(this.smtTotal.sumAmount, parseFloat(item.RealAmount))
            this.smtTotal.sumBonus += parseInt(item.RealBonus)
            this.smtTotal.idArray.push(item.ID)
            // 单笔消费
            if (this.smtTotal.dayString !== 'one') {
              this.smtTotal.dayString = item.DayString // 每日或累计消费
            }
          }
        })
        this.setData({
          smtTotal: this.smtTotal,
        })

        // 选中某张小票后，置灰其它互斥的小票
        this.dataTableObj.list = this.dataTableObj.list.map((item) => {
          // 更新checked
          if (values.includes(item.ID)) {
            item.checked = true
          } else {
            item.checked = false
          }
          // 直接将此小票解除置灰
          if (item.disabled && item.CBHState == 1) {
            item.disabled = false
          }
          // 要至少选择了一张小票后才可能有置灰操作
          if (this.smtTotal.idArray.length === 0) return item
          // 已经置灰或已经被选中的小票不能再置灰
          if (item.disabled || item.checked) return item
          // 每日累计消费，置灰其它不同日期的小票
          // 如果是设置的每日累计消费 或 单笔消费，则需要对小票做互斥
          if (this.ruleInfo.IsEverydayHeapConsume || this.ruleInfo.IsSingleConsume) {
            // 当前小票与已选择的小票的日期不一致，需要置灰
            if (item.DayString !== this.smtTotal.dayString) {
              item.disabled = true
            }
          }
          // 设置了最大的消费限制，选择到最大后，置灰其它所有小票
          // 按消费笔数
          if (this.ruleInfo.IsConsumeNumber) {
            // 设置了最大笔数，且当前选择到了最大笔数限制
            if (this.ruleInfo.ConsumeNumberMax > 0 && this.smtTotal.idArray.length >= this.ruleInfo.ConsumeNumberMax) {
              if (this.smtTotal.idArray.indexOf(item.ID) === -1) {
                item.disabled = true
              }
            }
          }
          // 按消费额度
          if (this.ruleInfo.IsConsumeQuota) {
            // 按消费金额 且 设置了最大消费金额限制
            if (this.ruleInfo.IsConsumeMoney && this.ruleInfo.ConsumeMoneyMax > 0) {
              // 当前选择的小票金额 + 选择的小票总金额 不能超过设置的最大金额
              const smtAmount = parseFloat(item.RealAmount)
              if (smtAmount + this.smtTotal.sumAmount > this.ruleInfo.ConsumeMoneyMax) {
                item.disabled = true
              }
            }
            // 按消费积分 且 设置了最大消费积分限制
            if (this.ruleInfo.IsConsumeScore && this.ruleInfo.ConsumeScoreMax > 0) {
              // 当前选择的小票积分 + 选择的小票总积分 不能超过设置的最大积分
              const smtAmount = parseFloat(item.RealBonus)
              if (smtAmount + this.smtTotal.sumBonus > this.ruleInfo.ConsumeScoreMax) {
                item.disabled = true
              }
            }
          }
          return item
        })
      },
      // 选好了按钮
      handleSelectOk() {
        this.showMainControl = true // 显示主控部分

        // 当用户选择小票后，计算其最多可以领取多少次赠品
        if (this.smtTotal.idArray && this.smtTotal.idArray.length > 0) {
          // 注：
          // 1. 假设用户选中的都是正常且可用的小票（单笔消费、每日累计消费、活动期间累计消费）
          // 2. 选择时有js控制，若单笔时则不会选择到多笔，若每日累计消费时，则不会选择到不同天的小票
          const amount1 = parseFloat(this.ruleInfo.ConsumeMoney)
          const amount2 = parseFloat(this.smtTotal.sumAmount)
          const bonus1 = parseFloat(this.ruleInfo.ConsumeScore)
          const bonus2 = parseFloat(this.smtTotal.sumBonus)
          const count1 = parseFloat(this.ruleInfo.ConsumeNumber)
          const count2 = parseFloat(this.smtTotal.curnum)
          // 注：最多领取数量的计算规则描述如下：
          // 1. 如果既按消费额度又按消费笔数，则最多可领取数量为两者与用户选择的相关数量比值的最小值（金额除以用户金额，笔数除以用户笔数，取最小倍数）
          // 2. 如果只有消费额度或只有消费笔数，则分别按照其自己的数值计算最多可领取数量
          // 按消费额度
          if (this.ruleInfo.IsConsumeQuota) {
            // 按消费金额
            if (this.ruleInfo.IsConsumeMoney) {
              // 舍去小数的整数
              this.smtTotal.maxcount = Math.round(amount2 / amount1 - 0.5)
            }
            // 按消费积分
            if (this.ruleInfo.IsConsumeScore) {
              // 舍去小数的整数
              this.smtTotal.maxcount = Math.round(bonus2 / bonus1 - 0.5)
            }
          }
          // 按消费笔数
          if (this.ruleInfo.IsConsumeNumber) {
            // 舍去小数的整数
            const count = Math.round(count2 / count1 - 0.5)
            if (!this.ruleInfo.IsConsumeQuota) {
              this.smtTotal.maxcount = count
            } else {
              if (count < this.smtTotal.maxcount) {
                this.smtTotal.maxcount = count
              }
            }
          }
        } else {
          this.smtTotal.maxcount = 0
        }

        if (this.smtTotal.maxcount < 0) {
          this.smtTotal.maxcount = 0
        }

        // 最多可领取数量不能超过剩余参与名额
        if (this.smtTotal.maxcount > this.ruleInfo.StoreOverJoinCount) {
          this.smtTotal.maxcount = this.ruleInfo.StoreOverJoinCount
        }

        if (this.ruleInfo.ReceiveLimit == 2 && this.smtTotal.maxcount > 1) {
          // 最多可领取数量不能超过领取限制（每人每次只可领一个）
          this.smtTotal.maxcount = 1
        } else if (this.ruleInfo.ReceiveLimit == 3 && this.smtTotal.maxcount > this.ruleInfo.ReceiveLimitCount) {
          // 最多可领取数量不能超过领取限制（每人每次领取份数限制）
          this.smtTotal.maxcount = this.ruleInfo.ReceiveLimitCount
        }

        // 将当前领取数量初始化为：1
        this.smtTotal.v = 1
      },
      handleSubmit() {
        if (this.submitBtnDisabled) {
          return
        }
        // 基本数据验证 Start
        // 未选择小票
        if (!this.smtTotal.idArray || this.smtTotal.idArray.length === 0) {
          uni.showModal({
            title: '提示',
            content: '请先选择小票',
            showCancel: false,
          })
          return
        }
        // 选择的参与数量为0
        if (this.smtTotal.v <= 0) {
          uni.showModal({
            title: '提示',
            content: '请至少领取一份（参与数量不能为0）',
            showCancel: false,
          })
          return
        }
        // 最多可领取数量不能超过剩余参与名额
        if (this.ruleInfo.StoreOverJoinCount <= 0) {
          ;(this.submitBtnDisabled = true), (this.submitBtnName = '已抢光')

          uni.showModal({
            title: '参与失败',
            content: '活动太火爆，已经被领光光啦，下次再来吧！',
            showCancel: false,
          })
          return
        }
        // 当前选择的小票连领取一份都不够
        if (this.smtTotal.maxcount == 0) {
          uni.showModal({
            title: '提示',
            content: '抱歉，您当前选择的小票还差一点才能领取一份满赠',
            showCancel: false,
          })
          return
        }
        // 验证积分是否足够
        if (this.ruleInfo.IsSubtractScore) {
          if (this.userBonus < this.ruleInfo.SubtractScore * this.smtTotal.v) {
            uni.showModal({
              title: '提示',
              content: '抱歉，您当前积分不足，无法参与此活动',
              showCancel: false,
            })
            return
          }
        }
        // 基本数据验证 End

        // 参与提示 Start
        let joinMsg = '一旦参与后不可取消，是否确认参与？'
        if (this.ruleInfo.IsSubtractScore) {
          joinMsg = '参与此活动将会消耗' + this.ruleInfo.SubtractScore * this.smtTotal.v + '积分，且一旦参与后不可取消，是否确认参与？'
        }
        uni.showModal({
          title: '提示',
          content: joinMsg,
          success: (res) => {
            if (res.confirm) {
              this.submitMain()
            }
          },
        })
        // 参与提示 End
      },
      async submitMain() {
        this.submitBtnDisabled = true
        this.submitBtnName = '提交数据中……'
        const para = {
          MallID: this.mid,
          IBRID: this.incentiveId,
          IARID: this.ruleId,
          SendIARCount: this.smtTotal.v,
          SmallTicketIDList: this.smtTotal.idArray,
          DataSource: 3,
        }
        const res = await this.$axios({ url: `a/incentive/API/order/SubmitOrder?_type=3`, data: para })
        if (res?.m === 1) {
          const url = `${this.domain}a/incentive/${this.mid}/order/info?id=${res.d.OrderID}&isSuccess=${res.d.IsSuccess ? 1 : 0}`
          this.$common.goRoutePage({ url })
        } else {
          console.log(res, 'fff')
          // 处理各种错误情况
          switch (res.m) {
            case 6018:
              this.submitBtnDisabled = true
              this.submitBtnName = '已抢光'
              uni.showModal({
                title: '参与失败',
                content: '活动太火爆，已经被领光光啦，下次再来吧！',
                showCancel: false,
              })
              break
            case 6009:
              this.submitBtnDisabled = true
              this.submitBtnName = '会员等级不满足'
              uni.showModal({
                title: '参与失败',
                content: '本次活动' + this.ruleInfo.JoinCardTypeDesc + '参与哦',
                showCancel: false,
              })
              break
            case 6020:
              this.submitBtnDisabled = true
              this.submitBtnName = '未开始'

              uni.showModal({
                title: '参与失败',
                content: '抱歉，本次活动还未开始',
                showCancel: false,
              })
              break
            case 6021:
              this.submitBtnDisabled = true
              this.submitBtnName = '已结束'

              uni.showModal({
                title: '参与失败',
                content: '抱歉，本次活动已结束',
                showCancel: false,
              })
              break
            case 6030:
              this.submitBtnDisabled = true
              this.submitBtnName = '没有参与机会了'
              uni.showModal({
                title: '参与失败',
                content: '你没有参与机会了',
                showCancel: false,
              })
              break
            case 6019:
              uni.showModal({
                title: '提示',
                content:
                  '当前只有' +
                  res.d.StoreOverJoinCount +
                  '个名额咯，最多只能领取' +
                  res.d.StoreOverJoinCount +
                  '个了，依然确认参与吗？' +
                  (this.ruleInfo.IsSubtractScore ? '确认参与只扣减' + res.d.StoreOverJoinCount + '个名额所需积分值' : ''),
                success: (res1) => {
                  if (res1.confirm) {
                    this.smtTotal.v = res.d.StoreOverJoinCount
                    // 提交订单数据
                    this.submitMain()
                  }
                  if (res1.cancel) {
                    this.submitBtnDisabled = true
                    this.submitBtnName = '参与失败'
                  }
                },
              })
              break
            default:
              this.submitBtnDisabled = true
              this.submitBtnName = '参与失败'
              uni.showModal({
                title: '参与失败',
                content: res.e || '参与失败',
                showCancel: false,
              })
              break
          }
        }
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
            .item-join-num {
              .join-num-extra {
                display: flex;
                align-items: center;
                color: #56b9f2;
                margin-top: 20rpx;
                .extra-icon {
                  display: block;
                  width: 36rpx;
                  height: 36rpx;
                  background: url('https://i1.mallcoo.cn/sp_mall/7d058e59-e33b-4132-9901-c6a8e217b7b6.png') no-repeat;
                  background-size: 100%;
                  margin-left: 6rpx;
                }
              }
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
      }
      // 主控部分
      .select-panel {
        background-color: #fff;
        margin: 20rpx 0;
        .panel-title {
          display: flex;
          height: 100rpx;
          padding: 0 20rpx;
          justify-content: space-between;
          align-items: center;
          border-bottom: 1px solid #f2f2f2;
          .title-text {
            font-size: 32rpx;
            color: #333;
          }
          .title-btn {
            display: flex;
            align-items: center;
            .btn-text {
              font-size: 28rpx;
              color: #666;
              margin-right: 6rpx;
            }
            .btn-icon {
              color: #666;
              // transform: rotateZ(180deg);
            }
          }
        }
        .panel-body {
          padding: 30rpx 0;
          text-align: center;
          .body-name {
            font-size: 28rpx;
            color: #666;
            margin-bottom: 20rpx;
          }
          .body-count {
            margin: 0 0 20rpx;
          }
          .body-tips {
            font-size: 28rpx;
            color: #666;
          }
        }
      }
      .notice {
        padding: 0 20rpx;
        line-height: 40rpx;
        font-size: 28rpx;
        color: #666;
      }
      .footer-btn {
        display: flex;
        height: 80rpx;
        justify-content: center;
        align-items: center;
        font-size: 32rpx;
        color: #fff;
        background: $btn-bg;
        position: fixed;
        left: 0;
        right: 0;
        bottom: calc(0rpx + var(--safe-bottom));
        z-index: 999;
        &.disabled {
          background-image: none;
          background: #ddd;
          color: #fff;
        }
      }
      // 选择小票部分
      .title {
        padding: 20rpx;
        font-size: 28rpx;
        color: #666;
      }
      .use-record-area {
        padding-bottom: calc(80rpx + var(--safe-bottom));
        .list {
          background-color: #fff;
          .list-item {
            display: flex;
            height: 120rpx;
            padding: 20rpx;
            align-items: center;
            border-bottom: 1px solid #f2f2f2;
            &:last-child {
              margin-bottom: 0;
            }
            &.disabled {
              .item-check {
                visibility: hidden !important;
              }
              .left-title {
                max-width: 380rpx !important;
                color: #c3c3c3 !important;
              }
              .left-sub {
                color: #c3c3c3 !important;
              }
              .content-right {
                color: #c3c3c3 !important;
              }
              .num-money {
                color: #c3c3c3 !important;
              }
              .num-point {
                color: #c3c3c3 !important;
              }
            }
            .item-check {
              flex: none;
              transform: scale(0.8);
            }
            .item-content {
              flex: auto;
              padding: 0 20rpx;
              display: flex;
              justify-content: space-between;
              align-self: center;
              .content-left {
                .left-title {
                  max-width: 520rpx;
                  font-size: 32rpx;
                  color: #333;
                  margin-bottom: 10rpx;
                  @extend %ellipsis;
                }
                .left-sub {
                  font-size: 28rpx;
                  color: #333;
                }
              }
              .content-right {
                display: flex;
                align-items: center;
                font-size: 28rpx;
                color: #333;
              }
            }
            .item-num {
              flex: none;
              .num-money {
                font-size: 32rpx;
                color: #ff8500;
                margin-bottom: 10rpx;
              }
              .num-point {
                font-size: 28rpx;
                color: #333;
              }
            }
          }
        }
      }
      .select-result {
        display: flex;
        height: 80rpx;
        justify-content: space-between;
        align-items: center;
        background-color: #fff;
        position: fixed;
        left: 0;
        right: 0;
        bottom: calc(0rpx + var(--safe-bottom));
        z-index: 999;
        .result-text {
          padding: 0 20rpx;
          font-size: 28rpx;
          color: #333;
        }
        .result-btn {
          display: flex;
          width: 160rpx;
          height: 100%;
          justify-content: center;
          align-items: center;
          font-size: 32rpx;
          color: #fff;
          background: $btn-bg;
        }
      }
    }
  }
</style>
