<template>
  <div class="wrap">
    <!-- 顶部导航 -->
    <mc-head :backdelta="1" homeurl="123123" title="活动详情"></mc-head>
    <!-- 主体内容 -->
    <div class="main" :style="wrapStyle">
      <!-- 头部 -->
      <div class="header">
        <div class="header-title">{{ baseInfo.Name }}</div>
        <div class="header-sub">活动时间：{{ baseInfo.beginTime }}-{{ baseInfo.endTime }}</div>
      </div>
      <!-- 活动介绍 -->
      <div class="intro">
        <div class="intro-title">活动介绍</div>
        <mc-richtext class="intro-content" :text="baseInfo.Explain"></mc-richtext>
      </div>
      <!-- 参与商户 - 单商场 -->
      <div v-if="baseInfo.LevelType === 1" class="shop">
        <div class="shop-title">参与商户</div>
        <div v-if="baseInfo.RuleLevel === 2" :class="['shop-body', { expand: joinShopIsExpand }]" id="shopBody">
          <div v-for="(item, index) in baseInfo.JoinShopList || []" :key="index" class="body-item">
            <span class="item-label">{{ item.YeTaiName }}</span>
            <span v-for="(jtem, jndex) in item.ShopNameList || []" :key="jndex" class="item-value">{{ jtem }}</span>
          </div>
        </div>
        <div v-if="baseInfo.RuleLevel === 3" :class="['shop-body', { expand: joinShopIsExpand }]" id="shopBody">
          <div>以下业态中的全部商户，均参与此活动：</div>
          <div style="margin-top: 20rpx">
            <span v-for="(item, index) in baseInfo.JoinYeTaiList || []" :key="index" class="body-text">{{ item.Name }}</span>
          </div>
        </div>
        <div v-if="baseInfo.RuleLevel === 4" :class="['shop-body', { expand: joinShopIsExpand }]" id="shopBody">
          <div>以下街区中的全部商户，均参与此活动：</div>
          <div style="margin-top: 20rpx">
            <span v-for="(item, index) in baseInfo.JoinStreetList || []" :key="index" class="body-text">{{ item.Name }}</span>
          </div>
        </div>
        <div v-if="baseInfo.RuleLevel === 1" :class="['shop-body', { expand: joinShopIsExpand }]" id="shopBody">全场全部商户均参与此活动</div>
        <div v-if="joinShopIsShowExpand" class="shop-more" @click="handleJoinShopToggle">{{ joinShopIsExpand ? '收起' : '展开' }}</div>
      </div>
      <!-- 参与商场 - 集团版 -->
      <div v-if="baseInfo.LevelType === 2" class="mall">
        <div class="mall-title">参与活动商场</div>
        <div :class="['mall-body', { expand: joinMallIsExpand }]" id="mallBody">
          <span v-for="(item, index) in baseInfo.JoinMallList || []" :key="index" v-if="item.ID == mid" class="body-text">{{ item.Name }}</span>
          <span v-for="(item, index) in baseInfo.JoinMallList || []" :key="index" v-if="item.ID != mid" class="body-text">{{ item.Name }}</span>
        </div>
        <div v-if="joinMallIsShowExpand" class="mall-more" @click="handleJoinMallToggle">{{ joinMallIsExpand ? '收起' : '展开' }}</div>
      </div>
      <!-- 参与商户 - 集团版 -->
      <div v-if="baseInfo.LevelType === 2" class="shop">
        <div v-if="baseInfo.RuleLevel === 2">
          <div class="shop-title">
            本商场参与商户
            <div class="title-btn" :data-url="domain + 'a/incentive/' + mid + '/IncentiveInfo/detailForShopList?ibrID=' + baseInfo.ID" @click="gotoPage">查看所有商场</div>
          </div>
          <div :class="['shop-body', { expand: joinShopIsExpand }]" id="shopBody">
            <div v-for="(item, index) in baseInfo.JoinShopList || []" :key="index" v-if="item.MallID == mid" class="body-item">
              <span class="item-label">{{ item.YeTaiName }}</span>
              <span v-for="(jtem, jndex) in item.ShopNameList || []" :key="jndex" class="item-value">{{ jtem }}</span>
            </div>
          </div>
        </div>
        <div v-if="baseInfo.RuleLevel === 3">
          <div class="shop-title">
            本商场参与商户
            <div class="title-btn" :data-url="domain + 'a/incentive/' + mid + '/IncentiveInfo/detailForShopList?ibrID=' + baseInfo.ID" @click="gotoPage">查看所有商场</div>
          </div>
          <div :class="['shop-body', { expand: joinShopIsExpand }]" id="shopBody">
            <div>以下业态中的全部商户，均参与此活动：</div>
            <div style="margin-top: 20rpx">
              <span v-for="(item, index) in baseInfo.JoinYeTaiList || []" :key="index" class="body-text">{{ item.Name }}</span>
            </div>
          </div>
        </div>
        <div v-if="baseInfo.RuleLevel === 1">
          <div class="shop-title">本商场参与商户</div>
          <div :class="['shop-body', { expand: joinShopIsExpand }]" id="shopBody">全部商户均参与此活动</div>
        </div>
        <div v-if="joinShopIsShowExpand" class="shop-more" @click="handleJoinShopToggle">{{ joinShopIsExpand ? '收起' : '展开' }}</div>
      </div>
      <!-- 满足活动条件的消费Tips -->
      <div v-if="meetConditionConsumeInfo && !meetConditionConsumeInfo.HasCurrentDayLimitAdvenceRule" class="tips">
        <!-- 消费额度和消费笔数都有时 -->
        <div v-if="meetConditionConsumeInfo.IsConsumeQuota && meetConditionConsumeInfo.IsConsumeNumber">
          您当前满足活动条件的{{ meetConditionConsumeInfo.AHCDesc }}{{ meetConditionConsumeInfo.unitDesc }}为<span class="tips-num">{{ meetConditionConsumeInfo.ConsumeQuotaValue }}</span
          >{{ meetConditionConsumeInfo.ConsumeQuotaDesc }}，消费笔数为<span class="tips-num">{{ meetConditionConsumeInfo.ConsumeNumber }}</span
          >笔，点击查看<div class="tips-btn" data-url="v/user/point/list/index" @tap="gotoPage">消费明细</div>
        </div>
        <!-- 仅消费额度 -->
        <div v-else-if="meetConditionConsumeInfo.IsConsumeQuota">
          您当前满足活动条件的{{ meetConditionConsumeInfo.AHCDesc }}{{ meetConditionConsumeInfo.unitDesc }}为<span class="tips-num">{{ meetConditionConsumeInfo.ConsumeQuotaValue }}</span
          >{{ meetConditionConsumeInfo.ConsumeQuotaDesc }}，点击查看<div class="tips-btn" data-url="v/user/point/list/index" @tap="gotoPage">消费明细</div>
        </div>
        <!-- 消费笔数 -->
        <div v-else-if="meetConditionConsumeInfo.IsConsumeNumber">
          您当前满足活动条件的{{ meetConditionConsumeInfo.AHCDesc }}消费笔数为<span class="tips-num">{{ meetConditionConsumeInfo.ConsumeNumber }}</span
          >笔，点击查看<div class="tips-btn" data-url="v/user/point/list/index" @tap="gotoPage">消费明细</div>
        </div>
      </div>
      <!-- 活动规则 -->
      <div v-for="(item, index) in dataTableObj.list" :key="index" class="rule">
        <div class="rule-title" @click="handleRuleToggle" :data-index="index">
          <span class="title-text">{{ item.ruleName }}</span>
          <div :class="['title-icon', 'uiconfont', 'uicon-jiantou-copy-copy', { isExpand: item.isExpand }]"></div>
        </div>
        <div v-show="item.isExpand" class="rule-body">
          <div class="body-item">
            <span class="item-label">参与条件</span>
            {{ item.joinCondition }}
          </div>
          <div class="body-item" v-if="!item.HideJoinCount">
            <span class="item-label">参与名额</span>
           <div class="dis_flex" > <span style="color: #ff8500">{{ item.JoinCount - item.StoreOverJoinCount }}</span
            >/{{ item.JoinCount }}
          </div>
          </div>
          <div v-if="item.JoinCountLimit != 1" class="body-item">
            <span class="item-label">参与次数</span>
            <div class="item-join-num">
              <span>{{ item.joinTimes }}</span>
              <div v-if="baseInfo.IsExtraChance" class="join-num-extra" @click="handleExtraModal">
                <span v-if="item.StoreOverExtraChanceCount <= 0">可额外获得参与机会</span>
                <span v-else>您有额外{{ item.StoreOverExtraChanceCount }}次机会可用</span>
                <div class="extra-icon"></div>
              </div>
            </div>
          </div>
          <div v-if="item.JoinCardTypeList && item.JoinCardTypeList.length" class="body-item">
            <span class="item-label">会员限制</span>
            {{ item.JoinCardTypeDesc }}
          </div>
          <div v-if="item.IsSubtractScore" class="body-item">
            <span class="item-label">积分扣减</span>
            每领取一份，需扣减<span style="color: #ff8500">{{ item.SubtractScore }}</span
            >积分
          </div>
          <div class="body-item" style="display: block">
            <span class="item-label">赠品内容</span>
            <div class="item-content">
              <!-- 积分 -->
              <div v-if="item.IsSendScore" class="content-jtem">
                <div class="jtem-name">1.积分：参与后可获赠积分</div>
                <div class="jtem-detail">
                  <div class="detail-ktem">
                    <div class="ktem-icon jifen"></div>
                    <div class="ktem-text">
                      <div class="text-name">积分值:</div>
                      <span class="text-num" style="color: #ff8500">{{ item.SendScore }}</span>
                    </div>
                  </div>
                </div>
              </div>
              <!-- 抽奖机会 -->
              <div v-if="item.IsSendLottery" class="content-jtem">
                <div class="jtem-name">{{ (item.IsSendScore ? 1 : 0) + 1 }}.抽奖机会：参与后获得抽奖机会</div>
                <div class="jtem-detail">
                  <div v-for="(ktem, kndex) in item.JoinLotteryList || []" :key="kndex" class="detail-ktem" :data-url="ktem.Version == 2 ? ktem.LotteryUrl :domain + 'a/lottery/' + mid + '?biid=' + ktem.BIID" @click="gotoPage">
                    <div class="ktem-icon prize"></div>
                    <div class="ktem-text">
                      <div class="text-name">{{ ktem.Name }}</div>
                      <span class="text-num">x {{ ktem.SendCount }}</span>
                    </div>
                    <div class="ktem-btn">
                      <span class="btn-text">查看抽奖</span>
                      <div class="btn-icon uiconfont uicon-arrow-right-copy"></div>
                    </div>
                  </div>
                </div>
              </div>
              <!-- 券 -->
              <div v-if="item.IsSendCoupon" class="content-jtem">
                <div class="jtem-name">{{ (item.IsSendScore ? 1 : 0) + (item.IsSendLottery ? 1 : 0) + 1 }}.券：参与后获得券</div>
                <div class="jtem-detail">
                  <div v-for="(ktem, kndex) in item.JoinCouponList || []" :key="kndex" class="detail-ktem" :data-url="domain + 'a/coupon/' + mid + '/Template/Detail_Lapp?cvrID=' + ktem.CVRID" @click="gotoPage">
                    <div :class="['ktem-icon', 'coupon', ktem.couponTypeClassName]">{{ ktem.couponTypeShortName }}</div>
                    <div class="ktem-text">
                      <div class="text-name">{{ ktem.Name }}</div>
                      <span class="text-num">x {{ ktem.SendCount }}</span>
                    </div>
                    <div class="ktem-btn">
                      <span class="btn-text">查看</span>
                      <div class="btn-icon uiconfont uicon-arrow-right-copy"></div>
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </div>
          <div v-if="item.NowTime < item.EnableBeginTime" class="body-btn disabled">未开始</div>
          <div v-else-if="item.NowTime > item.EnableEndTime" class="body-btn disabled">已结束</div>
          <div v-else :class="['body-btn', { disabled: item.btnDisabled }]" @click="handleJoin(item,index)" >{{ item.btnName }}</div>
        </div>
      </div>
      <div style="text-align: center"><mc-loading :show="listLoading"></mc-loading></div>
    </div>
  </div>
</template>

<script>
  import { mapGetters } from 'vuex'
  import IncentiveDesc from './utils/IncentiveDesc'
  import CouponType from './utils/CouponType'

  export default {
    components: {},
    computed: {
      ...mapGetters(['domain', 'mid']),
    },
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
        isLogin: false,
        id: '',
        baseInfo: {},
        joinMallIsShowExpand: false,
        joinMallIsExpand: false,
        joinShopIsShowExpand: false,
        joinShopIsExpand: false,
        meetConditionConsumeInfo: null,
        // domain: this.$store.getters.domain,
        // mid: this.$store.getters.mid,
      }
    },
    async mounted() {
      const isLogin = this.$common.isLogin()
      const id = this.$Route.query.ibrID
      this.isLogin = isLogin
      this.id = id
      this.getBaseInfo()
      if (isLogin) {
        await this.getMeetCondition()
        this.searchList()
      } else {
        this.searchList()
      }
    },
    onReachBottom() {
      if (!this.listFinished) {
        this.listLoading = true
        this.searchList()
      }
    },
    methods: {
      getBaseInfo() {
        const para = {
          MallID: this.$store.getters.mid,
          IBRID: this.id,
        }
        this.$axios({ url: `a/incentive/API/IncentiveInfo/GetIncentiveBaseInfoByID?_type=3`, data: para }).then((res) => {
          if (res.d) {
            res.d.beginTime = this.$common.dateFormat(res.d.EnableBeginTime, 'yyyy.MM.dd HH:mm:ss')
            res.d.endTime = this.$common.dateFormat(res.d.EnableEndTime, 'yyyy.MM.dd HH:mm:ss')
            this.baseInfo = res.d
            const _sa = this._sa
            this._sa = {
              ..._sa,
              tit: res.d.Name,
              id: res.d.ID,
            }
            this.$nextTick(async () => {
              const mallBodyHeight = (await this.$common.queryElementInfoSync(`#mallBody`, this))?.height
              const shopBodyHeight = (await this.$common.queryElementInfoSync(`#shopBody`, this))?.height
              this.joinMallIsShowExpand = mallBodyHeight >= 100
              this.joinShopIsShowExpand = shopBodyHeight >= 100
            })
          }
        })
      },
      // 查询满足条件的消费信息
      getMeetCondition() {
        return new Promise(async (resolve) => {
          const para = {
            MallID: this.mid,
            IBRID: this.id,
          }
          const res = await this.$axios({ url: `a/incentive/API/IncentiveInfo/GetMeetConditionByIBRID?_type=3`, data: para })
          if (res.d) {
            if (!res.d.HasCurrentDayLimitAdvenceRule) {
              // 计算规则
              if (res.d.IsActivityHeapConsume) {
                res.d.AHCDesc = ''
              }
              if (res.d.IsEverydayHeapConsume) {
                res.d.AHCDesc = '单日最高'
              }
              if (res.d.IsSingleConsume) {
                res.d.AHCDesc = '单笔最高'
              }
              // 计算方式
              // 按消费额度
              if (res.d.IsConsumeQuota) {
                // 按消费金额
                if (res.d.IsConsumeMoney) {
                  res.d.ConsumeQuotaValue = res.d.ConsumeMoney // 消费额度值
                  res.d.ConsumeQuotaDesc = '元' // 消费额度单位
                  res.d.unitDesc = '消费' // 单位延展描述
                }
                // 按消费积分
                if (res.d.IsConsumeScore) {
                  res.d.ConsumeQuotaValue = res.d.ConsumeScore // 消费额度值
                  res.d.ConsumeQuotaDesc = '积分' // 消费额度单位
                  res.d.unitDesc = '积分' // 单位延展描述
                }
              }
            }
            this.meetConditionConsumeInfo = res.d
          }
          resolve()
        })
      },
      // 查询活动规则
      async searchList() {
        const that = this
        const para = {
          MallID: this.mid,
          IBRID: this.id,
          ConsumeMoney: this.meetConditionConsumeInfo?.ConsumeMoney || 0,
          ConsumeScore: this.meetConditionConsumeInfo?.ConsumeScore || 0,
          ConsumeNumber: this.meetConditionConsumeInfo?.ConsumeNumber || 0,
          PageIndex: this.dataTableObj.pageNum++,
          PageSize: this.dataTableObj.pageSize,
        }
        this.dataTableObj.pageNum = this.dataTableObj.pageNum

        let res = await this.$axios({ url: `a/incentive/API/IncentiveInfo/GetIARListByIBRID?_type=3`, data: para })
        this.listLoading = false
        if (res.d && res.d.length) {
          res.d = res.d.map((item, index) => {
            item.isExpand = res.d.length === 1
            item.ruleName = `活动规则${res.d.length > 1 ? index + 1 : ''}：${item.Name}`
            item.joinCondition = IncentiveDesc.JoinConditionDesc(item)
            item.joinTimes = IncentiveDesc.JoinCountLimitDesc(item.JoinCountLimit, item.JoinLimitCount)
            if (item.IsSendCoupon) {
              item.JoinCouponList = item.JoinCouponList
                ? item.JoinCouponList.map((ktem) => {
                    ktem.couponTypeShortName = CouponType.getDesc(ktem.Type)
                    ktem.couponTypeClassName = CouponType.getClass(ktem.Type)
                    return ktem
                  })
                : []
            }
            item.btnDisabled = false
            item.btnName = '立即参与'
            return item
          })
          let list = []
          if (this.dataTableObj.pageNum === 2) {
            list = res.d
          } else {
            list = this.dataTableObj.list.concat(res.d)
          }

          this.dataTableObj.list = list
        } else {
          // 数据全部加载完成
          this.listFinished = true
        }
      },

      // 参与商场收起/展开
      handleJoinMallToggle() {
        this.joinMallIsExpand = !this.joinMallIsExpand
      },

      // 参与商户收起/展开
      handleJoinShopToggle() {
        this.joinShopIsExpand = !this.joinShopIsExpand
      },

      // 活动规则面板toggle
      handleRuleToggle(e) {
        const { index } = e.currentTarget.dataset
        this.dataTableObj.list[index].isExpand = !this.dataTableObj.list[index].isExpand
      },

      // 打开额外参与机会弹窗
      handleExtraModal() {
        uni.showModal({
          title: '额外参与机会说明',
          content: this.baseInfo.ExtraChanceExplain,
          showCancel: false,
          confirmText: '好的',
        })
      },

      // 立即参与
      async handleJoin(item,index) {
        if (item.btnDisabled) {
          return
        }
        // 未登录时，先去登录
        if (!this.isLogin) {
          uni.showModal({
            title: '提示',
            content: '请先登录',
            success: (res) => {
              if (res.confirm) {
                this.$common.goAuthPage(this.pageUrl)
              }
            },
          })
          return
        }
        // 立即参与验证
        const para = {
          MallID: this.mid,
          IBRID: this.id,
          IARID: item.ID,
        }
        const res = await this.$axios({ url: `a/incentive/API/order/ConfirmCheck?_type=3`, data: para })
        if (res?.m == 1) {
          const url = `${this.domain}a/incentive/${this.mid}/order/confirm?ibrID=${this.id}&iarID=${item.ID}&ruleName=${encodeURIComponent(item.ruleName)}&userBonus=${res.d.UserBonus}`
          this.$common.goRoutePage({url})
        } else {
          switch (res.m) {
            case 6009: // 不满足会员等级要求
              uni.showModal({
                title: '参与失败',
                content: '本次活动' + item.JoinCardTypeDesc + '参与哦',
                showCancel: false,
              })
              break
            case 6006: // 积分不足
              uni.showModal({
                title: '参与失败',
                content: '当前会员卡可用积分不足',
                showCancel: false,
              })
              break
            case 6018: // 剩余名额为0
              console.log('000000')
              uni.showModal({
                title: '参与失败',
                content: '活动太火爆，已经被领光光啦，下次再来吧！',
                showCancel: false,
              })
              this.dataTableObj.list[index].btnName = '已抢光'
              break
            case 6030: // 没有参与机会
              uni.showModal({
                title: '参与失败',
                content: '你没有参与机会了',
                showCancel: false,
              })
              this.dataTableObj.list[index].btnName = '没有参与机会了'
              break
            case 6020: // 未开始
              uni.showModal({
                title: '参与失败',
                content: '抱歉，当前满赠还未正式开始，请等正式开始后再来参与吧！',
                showCancel: false,
              })
              this.dataTableObj.list[index].btnName = '未开始'
              break
            case 6021: // 已抢光
              uni.showModal({
                title: '参与失败',
                content: '抱歉，当前满赠已结束，下次请赶早！',
                showCancel: false,
              })
              this.dataTableObj.list[index].btnName = '已抢光'
              break
            default:
              if (!this.$common.isNullOrEmpty(res.e)) {
                uni.showModal({
                  title: '参与失败',
                  content: res.e,
                  showCancel: false,
                })
              }
              break
          }
          this.dataTableObj.list[index].btnDisabled = true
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
      .header {
        padding: 20rpx;
        background-color: #fff;
        margin-bottom: 20rpx;
        .header-title {
          font-size: 32rpx;
          color: #333;
          margin-bottom: 20rpx;
        }
        .header-sub {
          font-size: 24rpx;
          color: #333;
        }
      }
      .intro {
        padding: 20rpx;
        background-color: #fff;
        margin-bottom: 20rpx;
        .intro-title {
          font-size: 32rpx;
          color: #333;
          margin-bottom: 20rpx;
        }
        .intro-content {
          line-height: 1.5;
          font-size: 28rpx;
          color: #333;
        }
      }
      .mall {
        background-color: #fff;
        margin-bottom: 20rpx;
        .mall-title {
          padding: 20rpx;
          font-size: 32rpx;
          color: #333;
          border-bottom: 1px solid #f2f2f2;
        }
        .mall-body {
          max-height: 200rpx;
          padding: 20rpx;
          font-size: 28rpx;
          color: #333;
          overflow: hidden;
          &.expand {
            max-height: unset;
          }
          .body-text:not(:last-child)::after {
            content: '、';
          }
        }
        .mall-more {
          padding: 0 20rpx 20rpx;
          font-size: 28rpx;
          color: #56b9f2;
        }
      }
      .shop {
        background-color: #fff;
        margin-bottom: 20rpx;
        .shop-title {
          display: flex;
          padding: 20rpx;
          justify-content: space-between;
          align-items: center;
          font-size: 32rpx;
          color: #333;
          border-bottom: 1px solid #f2f2f2;
          .title-btn {
            color: #56b9f2;
            text-decoration: underline;
          }
        }
        .shop-body {
          max-height: 200rpx;
          padding: 20rpx;
          font-size: 28rpx;
          color: #333;
          overflow: hidden;
          &.expand {
            max-height: unset;
          }
          .body-text:not(:last-child)::after {
            content: '、';
          }
          .body-item {
            margin-bottom: 20rpx;
            &:last-child {
              margin-bottom: 0;
            }
            .item-label {
              color: #666;
              margin-right: 20rpx;
            }
            .item-value:not(:last-child)::after {
              content: '、';
            }
          }
        }
        .shop-more {
          padding: 0 20rpx 20rpx;
          font-size: 28rpx;
          color: #56b9f2;
        }
      }
      .tips {
        padding: 20rpx;
        font-size: 28rpx;
        color: #333;
        background-color: #fff;
        margin-bottom: 20rpx;
        .tips-num {
          color: #ff8500;
        }
        .tips-btn {
          color: #56b9f2;
          text-decoration: underline;
        }
      }
      .rule {
        background-color: #fff;
        margin-bottom: 20rpx;
        &:last-child {
          margin-bottom: 0;
        }
        .rule-title {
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
            // transform: rotateZ(-90deg);
            &.isExpand {
              transform: rotateZ(180deg);
            }
          }
        }
        .rule-body {
          padding: 20rpx;
          .body-item {
            display: flex;
            align-items: center;
            font-size: 28rpx;
            color: #333;
            margin-bottom: 20rpx;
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
                margin-bottom: 20rpx;
                &:last-child {
                  margin-bottom: 0;
                }
                .jtem-name {
                  font-size: 28rpx;
                  color: #333;
                  margin-bottom: 20rpx;
                }
                .jtem-detail {
                  .detail-ktem {
                    display: flex;
                    height: 100rpx;
                    padding: 0 20rpx;
                    align-items: center;
                    background-color: #f4f4f4;
                    border-radius: 10rpx;
                    margin-bottom: 20rpx;
                    &:last-child {
                      margin-bottom: 0;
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
                  }
                }
              }
            }
          }
          .body-btn {
            display: flex;
            height: 80rpx;
            justify-content: center;
            align-items: center;
            font-size: 32rpx;
            color: #fff;
            background: $btn-bg;
            border-radius: 10rpx;
            &.disabled {
              background-image: none;
              background: #ddd;
              color: #fff;
            }
          }
        }
      }
    }
  }
  .dis_flex{
    display: flex;
  }
</style>
