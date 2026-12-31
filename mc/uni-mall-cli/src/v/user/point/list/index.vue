<template>
  <view>
    <mc-head :title="jifen + '明细'"></mc-head>
    <view class="wrap" :style="wrapStyle">
      <!--提示-->
      <mc-marquee v-if="expiredBounsTips" :notice="expiredBounsTips"></mc-marquee>

      <view class="jf-vu">
        <!--全部明细：总积分 + 年度预计清零-->
        <block v-if="activeTab === 'all'">
          <view class="total-count">
            <view class="t0">
              <text class="font16 f_color999">总{{ jifen }}</text>
              <view class="score fc_default font14">
                <text class="score-em">{{ totalBonus }}</text> {{ jifen }}
              </view>
            </view>
            <view class="t0">
              <text class="font16 f_color999">年度预计清零</text>
              <view class="score fc_default font14">
                <text class="score-em">{{ expiryBonusTotalStr }}</text> {{ jifen }}
              </view>
            </view>
          </view>
        </block>

        <!--即将过期：商业清零 + 住宅清零-->
        <block v-if="activeTab === 'expiry'">
          <view class="total-count">
            <view class="t0">
              <text class="font16 f_color999">商业清零{{ jifen }}</text>
              <view class="score fc_default font14">
                <text class="score-em">{{ commercialClearBonusStr }}</text> {{ jifen }}
              </view>
            </view>
            <view class="t0">
              <text class="font16 f_color999">住宅清零{{ jifen }}</text>
              <view class="score fc_default font14">
                <text class="score-em">{{ residentialClearBonusStr }}</text> {{ jifen }}
              </view>
            </view>
          </view>
        </block>

        <!--tab导航-->
        <view class="tab-nav">
          <view class="tab-item" :class="{ active: activeTab === 'all' }" @tap="switchTab" data-tab="all">
            {{ jifen }}明细
          </view>
          <view class="tab-item" :class="{ active: activeTab === 'expiry' }" @tap="switchTab" data-tab="expiry">
            即将过期{{ jifen }}
            <block v-if="expiryBonusTotal > 0">
              <text class="expiry-count">{{ expiryBonusTotal }}</text>
            </block>
          </view>
          <view class="fc_default font16 tel" @tap="openPhoneModal">联系客服</view>
          <mc-phonemodal :isShow="isShowPhoneModal" :phone="phoneNumber" @close="closePhoneModal"></mc-phonemodal>
        </view>

        <!--全部明细列表-->
        <block v-if="activeTab === 'all'">
          <view
            v-for="(item, index) in bonusHistoryList"
            :key="index"
            class="jf-list"
            :data-idx="index"
          >
            <view class="item dis_flex" @tap="gotoPage" :data-url="item.url">
              <view class="box_flex">
                <view class="name ellipsis">{{ item.Desc ? item.Desc : item.BonusType }}</view>
                <view class="time">{{ item.BonusTime }}</view>
              </view>
              <view class="taR">
                <block v-if="item.Bonus >= 0">
                  <view class="score f-green">+{{ item.Bonus }}</view>
                </block>
                <block v-else>
                  <view class="score f-red">{{ item.Bonus }}</view>
                </block>
                <view class="type ellipsis">{{ item.BonusType }}</view>
              </view>
            </view>
          </view>
        </block>

        <!--即将过期列表-->
        <block v-if="activeTab === 'expiry'">
          <view
            v-for="(item, index) in expiryBonusList"
            :key="index"
            class="jf-list"
            :data-idx="index"
          >
            <view class="item dis_flex">
              <view class="box_flex">
                <view class="name ellipsis">{{ item.ProjectName }}</view>
                <view class="time">{{ item.ProjectTypeDesc }}{{ jifen }}</view>
              </view>
              <view class="taR">
                <view class="score">{{ item.ClearBonus }}</view>
                <view class="time">{{ item.ExpireTime }}</view>
              </view>
            </view>
          </view>
        </block>

        <!-- 加载中，加载完毕，暂无数据 -->
        <block v-if="activeTab === 'all'">
          <view v-if="hasLoadingText" class="loadnew">{{ loadText }}</view>
          <view v-if="hasNoDataText" class="nodata">暂无数据</view>
        </block>

        <block v-if="activeTab === 'expiry' && expiryBonusList.length === 0">
          <view class="nodata">暂无即将过期的{{ jifen }}</view>
        </block>
      </view>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        expiredBounsTips: '',
        totalBonus: '',
        phoneNumber: '',
        bonusHistoryList: [],
        pageIndex: 1,
        pageSize: 10,
        over: false,
        loading: false,
        hasLoadingText: false,
        hasNoDataText: false,
        loadText: '',
        jifen: '',
        ID: '',
        isShowPhoneModal: false,
        activeTab: 'all', // 当前激活的tab: all-全部明细, expiry-即将过期
        expiryBonusList: [], // 即将过期积分列表
        expiryBonusTotal: 0, // 即将过期积分总计
        expiryBonusTotalStr: '0', // 即将过期积分总计字符串
        commercialClearBonus: 0, // 商业清零积分
        commercialClearBonusStr: '0', // 商业清零积分字符串
        residentialClearBonus: 0, // 住宅清零积分
        residentialClearBonusStr: '0', // 住宅清零积分字符串
      }
    },

    components: {},

    props: {},

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.jifen = this.$store.getters.ext.jifen
      this.checkOBC()
      this.getUserTotalClearBonus() // 获取即将过期积分总数
      this.getUserProjectTypeExpiryBonus() // 获取即将过期积分明细
    },
    onShow() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {
      const loading = this.loading

      if (loading) {
        return
      }

      this.getBonusHistoryList()
    },

    methods: {
      //获取所有数据
      async checkOBC() {
        const res = await this.$axios({
          url: `api/user/user/GetMallCard_Encrypt`,
          data: {
            MallID: this.$store.getters.mid,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          this.getBonusTips()
          this.getBonusHistoryList()
        } else {
          const redirect = `/v/user/point/list/index`
          const obcUrl = `/v/user/obc/index?redirectUrl=${encodeURIComponent(redirect)}`
          this.$common.goRoutePage({ url: obcUrl, routeType: 'replace' })
        }
      },

      //提示
      async getBonusTips() {
        const res = await this.$axios({
          url: `api/paas-custom/Common/GetUserExpiredBonus`,
          data: {
            MallID: this.$store.getters.mid,
          },
        })
        try {
          // 获取过期积分数据
          const expiredBonusDetails =
            (res.m === 1 && res.d && res.d.bizCode === 1 && res.d.data && res.d.data.expiredBonusDetails) || []

          // 计算积分总数和过期日期
          let totalBonus = 0
          let expireDate = new Date(
            new Date().getFullYear(),
            11,
            31,
            23,
            59,
            59
          )

          if (expiredBonusDetails.length > 0) {
            // 按过期时间排序，并将00:00:00处理成23:59:59（减1秒）
            const sortedDetails = expiredBonusDetails
              .map((item) => {
                const clearTime = new Date((item.clearTime || '').replace(/-/g, '/'))
                clearTime.setSeconds(clearTime.getSeconds() - 1) // 减1秒
                return { ...item, clearTime }
              })
              .sort((a, b) => a.clearTime - b.clearTime)

            // 最近过期的日期
            const recentExpireTime = sortedDetails[0].clearTime
            const currentYear = new Date().getFullYear()

            // 如果本年度没有待清零的积分，显示0积分将于当前年份12月31日到期
            if (recentExpireTime.getFullYear() > currentYear) {
              totalBonus = 0
            } else {
              // 本年度有待清零的积分，使用最近过期的日期，累加相同日期的积分
              expireDate = recentExpireTime
              totalBonus = sortedDetails
                .filter(
                  (item) =>
                    item.clearTime.getTime() === recentExpireTime.getTime()
                )
                .reduce((sum, item) => sum + item.bonus, 0)
            }
          }

          // 设置提示信息
          const expireDateStr = this.$common.dateFormat(
            expireDate,
            'yyyy年MM月dd日 HH:mm:ss'
          )
          const expiredBounsTips = `${this.$common.numSeparateFormat(
            totalBonus
          )}积分将在${expireDateStr}前到期，请尽快使用`

          this.expiredBounsTips = expiredBounsTips
        } catch (err) {
          console.log('%c ===>', 'font-size:20px;color:#5c5c;', err)
        }
      },

      // Tab切换
      switchTab: function (e) {
        const tab = e.currentTarget.dataset.tab
        if (this.activeTab === tab) return
        this.activeTab = tab
        this.pageIndex = 1
        this.over = false
        this.hasLoadingText = false
        this.hasNoDataText = false
        this.loadText = ''
        this.bonusHistoryList = []

        if (tab === 'all') {
          this.getBonusHistoryList()
        } else {
          this.getUserProjectTypeExpiryBonus()
        }
      },

      // 获取即将过期积分总数
      async getUserTotalClearBonus() {
        // 计算下一年的1月1日 00:00:00
        const currentYear = new Date().getFullYear()
        const nextYear = currentYear + 1
        const expiredTime = `${nextYear}-01-01 00:00:00`
        const res = await this.$axios({
          url: `api/user/Bonus/GetUserTotalClearBonus`,
          data: {
            MallID: this.$store.getters.mid,
            ExpiredTime: expiredTime,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const totalBonus = res.d.TotalBonus || 0
          this.expiryBonusTotal = totalBonus
          this.expiryBonusTotalStr = this.$common.numSeparateFormat(totalBonus)
        } else {
          this.expiryBonusTotal = 0
          this.expiryBonusTotalStr = '0'
        }
      },

      // 获取用户项目类型过期奖励
      async getUserProjectTypeExpiryBonus() {
        // 计算下一年的1月1日 00:00:00
        const currentYear = new Date().getFullYear()
        const nextYear = currentYear + 1
        const expiredTime = `${nextYear}-01-01 00:00:00`
        const res = await this.$axios({
          url: `api/user/Bonus/GetUserProjectTypeExpiryAllBonus`,
          data: {
            MallID: this.$store.getters.mid,
            ExpiredTime: expiredTime,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const expiryData = res.d || []

          // 计算商业清零积分总和 ProjectType === 1
          const commercialClearBonus = expiryData.reduce((sum, item) => {
            if (item.ProjectType === 1) {
              return sum + (item.ClearBonus || 0)
            }
            return sum
          }, 0)

          // 计算住宅清零积分总和 ProjectType === 2
          const residentialClearBonus = expiryData.reduce((sum, item) => {
            if (item.ProjectType === 2) {
              return sum + (item.ClearBonus || 0)
            }
            return sum
          }, 0)

          this.commercialClearBonus = commercialClearBonus
          this.commercialClearBonusStr = this.$common.numSeparateFormat(commercialClearBonus)
          this.residentialClearBonus = residentialClearBonus
          this.residentialClearBonusStr = this.$common.numSeparateFormat(residentialClearBonus)

          this.expiryBonusList =
            expiryData.map((n) => {
              // 处理ExpireTime，减1秒
              const expireTime = new Date(
                (n.ExpireTime || '').replace(/T/g, '').replace(/-/g, '/')
              )
              expireTime.setSeconds(expireTime.getSeconds() - 1)
              return {
                ...n,
                ExpireTime: this.$common.dateFormat(expireTime, 'yyyy-MM-dd HH:mm:ss'),
              }
            }) || []
        } else {
          this.expiryBonusList = []
          this.commercialClearBonus = 0
          this.commercialClearBonusStr = '0'
          this.residentialClearBonus = 0
          this.residentialClearBonusStr = '0'
        }
      },

      //总积分数和电话及列表
      async getBonusHistoryList() {
        let over = this.over

        if (over) {
          return
        }

        this.loading = true

        let pageIndex = this.pageIndex
        const pageSize = this.pageSize
        const bonusHistoryList = this.bonusHistoryList
        let loadText = this.loadText
        let hasLoadingText = this.hasLoadingText
        let hasNoDataText = this.hasNoDataText
        const res = await this.$axios({
          url: `api/user/Bonus/GetBonusHistoryList`,
          data: {
            MallID: this.$store.getters.mid,
            PageIndex: pageIndex,
            PageSize: pageSize,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const result = res.d
          this.phoneNumber = result.TelPhone
          this.totalBonus = result.TotalBonusStr

          if (result.GetBonusHistoryList.length < pageSize) {
            over = true
            loadText = '以上为全部'
            hasLoadingText = true
            this.over = over
            this.loadText = loadText
            this.hasLoadingText = hasLoadingText
            this.hasNoDataText = false

            if (result.GetBonusHistoryList.length === 0) {
              if (pageIndex === 1) {
                hasLoadingText = false
                hasNoDataText = true
                this.hasNoDataText = hasNoDataText
                this.hasLoadingText = hasLoadingText
              }

              return
            }
          }

          pageIndex += 1

          result.GetBonusHistoryList.forEach((item) => {
            const desc = item.Desc ? item.Desc : item.BonusType
            const TotalAmount = this.$common.isNullOrEmpty(item.TotalAmount) ? '' : encodeURIComponent(item.TotalAmount)
            const PromotionAmount = this.$common.isNullOrEmpty(item.PromotionAmount) ? '' : encodeURIComponent(item.PromotionAmount)
            const ConsumeSkuList = this.$common.isNullOrEmpty(item.ConsumeSkuList) ? '' : JSON.stringify(item.ConsumeSkuList)
            const data =
              'BonusType=' +
              encodeURIComponent(item.BonusType) +
              '&BonusTime=' +
              item.BonusTime +
              '&Bonus=' +
              encodeURIComponent(item.Bonus) +
              '&Desc=' +
              encodeURIComponent(desc) +
              '&Remark1=' +
              encodeURIComponent(item.Remark1) +
              '&Remark2=' +
              encodeURIComponent(item.Remark2) +
              '&Remark3=' +
              encodeURIComponent(item.Remark3) +
              '&Remark4=' +
              encodeURIComponent(item.Remark4) +
              '&MallName=' +
              encodeURIComponent(item.MallName) +
              '&TotalAmount=' +
              TotalAmount +
              '&PromotionAmount=' +
              PromotionAmount +
              '&ConsumeSkuList=' +
              ConsumeSkuList
            item.url = `/v/user/point/detail/index?${data}`
            bonusHistoryList.push(item)
          })

          this.bonusHistoryList = bonusHistoryList
          this.loading = false
          this.pageIndex = pageIndex
        } else {
          this.loading = false
          uni.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        }
      },

      // 打开电话弹窗
      openPhoneModal() {
        this.isShowPhoneModal = true
      },
      // 关闭电话弹窗
      closePhoneModal() {
        this.isShowPhoneModal = false
      },
    },
  }
</script>
<style lang="scss" scoped>
  .f-blue {
    color: $bluetip-color !important;
  }
  .f-red {
    color: $redtip-color !important;
  }
  .f-green {
    color: $common-color !important;
  }
  .jf-vu {
    padding-top: 20rpx;
  }
  .total-count {
    display: flex;
    position: relative;
    padding: 44rpx 32rpx;
    border-radius: 16px;
    margin: 0 $padlr_normal;
    background: url('/@sources_res/2.0.0/smc_user/images/totalpoint.png') right bottom no-repeat $white;
    background-size: auto 100%;
    .t0 {
      margin-right: 85rpx;
    }
    .t0:last-child {
      margin-right: 0;
    }
    .score {
      margin-top: 28rpx;
      .score-em {
        font-size: 64rpx;
        margin-right: 5px;
      }
    }
    .tel {
      position: absolute;
      right: 24rpx;
      top: 44rpx;
    }
  }

  .jf-list {
    padding: 0 $padlr_normal;
    .item {
      padding: 22rpx 24rpx;
      position: relative;
      background-color: $block-bg-white;
      margin-bottom: 16rpx;
      border-radius: 16rpx;
      .box_flex {
        margin-right: 20rpx;
        min-width: 0;
      }
      .name {
        font-size: $h4-font-size;
        color: $level1-font-color;
      }
      .time {
        color: $level2-font-color;
        font-size: $h5-font-size;
        margin-top: 14rpx;
      }
      .score {
        font-size: $h2-font-size;
      }
      .type {
        font-size: $h5-font-size;
        color: $level2-font-color;
        margin-top: 2rpx;
        overflow: hidden;
        text-overflow: ellipsis;
        white-space: nowrap;
      }
      .taR {
        width: 50%;
      }
    }
  }

  .tab-nav {
    display: flex;
    margin: 20rpx $padlr_normal;
    border-radius: 16rpx 16rpx;
    overflow: hidden;
    align-items: center;
    .tel {
      flex: 1;
      text-align: right;
      font-size: 26rpx;
      color: #576b95 !important;
      line-height: 38rpx;
      font-weight: 400;
    }
    .tab-item {
      padding: 24rpx;
      text-align: center;
      font-size: $h4-font-size;
      color: $level2-font-color;
      position: relative;
      transition: all 0.3s ease;

      &.active {
        color: $theme-color;
        font-weight: 500;

        &:after {
          content: '';
          position: absolute;
          bottom: 0;
          left: 25%;
          right: 25%;
          height: 4rpx;
          background-color: $theme-color;
          border-radius: 2rpx;
        }
      }
    }

    .expiry-count {
      display: inline-block;
      background-color: $redtip-color;
      color: white;
      font-size: 20rpx;
      padding: 2rpx 8rpx;
      border-radius: 10rpx;
      margin-left: 8rpx;
      min-width: 32rpx;
      text-align: center;
    }
  }
</style>
