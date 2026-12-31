<template>
  <view class="wrap">
    <!-- 顶部导航 -->
    <mc-head backdelta="1" homeurl="123123" title="参与活动商户"></mc-head>
    <!-- 主体内容 -->
    <view class="main" :style="wrapStyle">
      <!-- 参与商户 -->
      <view v-for="(item, index) in baseInfo.JoinMallList || []" :key="index" class="shop">
        <view class="shop-title" @click="handleShopToggle(index)">
          <text class="title-text">{{ item.Name }}</text>
          <view class="title-icon iconfont iconjiantou-copy" :class="{ isExpand: item.isExpand }"></view>
        </view>
        <block v-if="baseInfo.RuleLevel === 2">
          <view v-show="item.isExpand" class="shop-body">
            <block v-for="(jtem, jndex) in baseInfo.JoinShopList || []" :key="jndex">
              <view v-if="jtem.MallID == item.ID" class="body-item">
                <text class="item-label">{{ jtem.YeTaiName }}</text>
                <text v-for="(ktem, kndex) in jtem.ShopNameList || []" :key="kndex" class="item-value">{{ ktem }}</text>
              </view>
            </block>
          </view>
        </block>
        <block v-if="baseInfo.RuleLevel === 3">
          <view v-show="item.isExpand" class="shop-body">
            <view>以下业态中的全部商户，均参与此活动：</view>
            <view style="margin-top: 20rpx">
              <block v-for="(jtem, jndex) in baseInfo.JoinYeTaiList || []" :key="jndex">
                <text v-if="jtem.MallID == item.ID" class="body-text">{{ jtem.Name }}</text>
              </block>
            </view>
          </view>
        </block>
      </view>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        // 满赠ID
        id: '',
        // 满赠基础信息
        baseInfo: {},
      }
    },
    onLoad() {
      const id = this.$Route.query.ibrID
      this.id = id
      this.getBaseInfo()
    },
    methods: {
      // 查询基础信息
      getBaseInfo() {
        const para = {
          MallID: this.$store.getters.mid,
          IBRID: this.id,
        }
        this.$axios({ url: `a/incentive/API/IncentiveInfo/GetIncentiveBaseInfoByID?_type=3`, data: para }).then((res) => {
          if (res.d) {
            res.d.JoinMallList =
              res.d.JoinMallList?.map((item, index) => {
                item.isExpand = index === 0
                return item
              }) || []
            this.baseInfo = res.d
          }
        })
      },
      // 参与商户面板toggle
      handleShopToggle(index) {
        this.$set(this.baseInfo.JoinMallList[index], 'isExpand', !this.baseInfo.JoinMallList[index].isExpand)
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
<style lang="scss">
  .wrap {
    .main {
      .shop {
        background-color: #fff;
        margin-bottom: 20rpx;
        &:last-child {
          margin-bottom: 0;
        }
        .shop-title {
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
            transform: rotateZ(-90deg);
            &.isExpand {
              transform: rotateZ(90deg);
            }
          }
        }
        .shop-body {
          padding: 20rpx;
          font-size: 28rpx;
          color: #333;
          overflow: hidden;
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
      }
    }
  }
</style>
