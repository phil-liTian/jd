<template>
  <!-- 会员区域 -->
  <view class="member-box" @click="toMemberCenter()">
    <view class="left-box">
      <view>
        <image :src="memberData.avatar" class="member-pic"/>
      </view>
      <view>
        <view class="info-box-line1">
          <view class="member-name">{{ memberData.nickname }}</view>
        </view>
        <view class="info-box-line2">
          <view>积分
            <text class="member-point">{{ memberData.score }}</text>
          </view>
          <view>券包
            <text class="member-couponNum">{{ couponCount ? couponCount : 0 }}</text>
          </view>
        </view>
      </view>
    </view>
    <view class="right-box">
      <image src='https://jtminio.chudaoyi.com/hbjt-prod/hvnf25zw88dugr8sfpi5.png' class="scan-pic"/>
      <view class="arrow"/>
    </view>
  </view>
</template>

<script>
import {getReadyForUseCount, getUserInfo} from '@/common/requestUtil/api.js';

export default {
  data() {
    return {
      memberData: {
        avatar: 'https://jtminio.chudaoyi.com/hbjt-prod/n70m5obpp54p3ilfnhyh.png',
        nickname: '未登录',
        score: '0',
        couponNum: '0',
      },
      couponCount: 0,
      recallsNum: 3,
    };
  },
  // onShow() {
  //   this.getList()
  // },
  methods: {
    hideMobile(tel) {
      return tel.substring(0, 3) + '****' + tel.substring(7, 11)
    },
    getList() {
      if (this.$store.state.ifLogin) {
        if (this.recallsNum <= 0) {
          return;
        }
        getUserInfo({}).then(res => {
          if (res.errno == 0) {
            this.recallsNum = 3
            this.memberData.nickname = res.data.nickname ? res.data.nickname : this.hideMobile(res.data.mobile)
            this.memberData.avatar = res?.data?.avatar ? res.data.avatar : 'https://jtminio.chudaoyi.com/hbjt-prod/n70m5obpp54p3ilfnhyh.png'
            this.memberData.score = Number(res.data.score)
            this.memberData.couponNum = res.data.couponNum
          } else {
            this.recallsNum = this.recallsNum - 1;
            setTimeout(() => {
              this.getList();
            }, 1000)
          }
        });
      }

    },

    getUserReadyForUseCount() {
      if (this.$store.state.ifLogin) {
        getReadyForUseCount({}).then(res => {
          this.couponCount = res.data;
        });
      }
    },
    toMemberCenter() {
      uni.switchTab({url: '/pages/index/user'})
    }
  },
  watch: {
    ifLogin(newVal, oldVal) {
      if (newVal) {
        this.getList();
        this.getUserReadyForUseCount();
      }
    },

  },
  computed: {
    ifLogin() {
      return this.$store.state.ifLogin
    }
  }
};
</script>

<style lang="scss">
.member-box {
  position: relative;
  margin-left: 20rpx;
  padding: 28rpx 35rpx 28rpx 28rpx;
  display: flex;
  justify-content: space-between;
  width: 710rpx;
  height: 156rpx;
  border-radius: 30rpx;
  background-color: rgba(255, 255, 255, 1);
  box-shadow: 0rpx 4rpx 6rpx 0rpx rgba(163, 163, 163, 0.4);

  .left-box {
    display: flex;
    height: 156rpx;

    .member-pic {
      margin: 10rpx 25rpx 10rpx 0;
      width: 80rpx;
      height: 80rpx;
      border-radius: 50%;
    }

    .info-box-line1 {
      display: flex;
      align-items: center;

      .member-name {
        margin-right: 25rpx;
        font-size: 32rpx;
      }
    }

    .info-box-line2 {
      margin-top: 10rpx;
      display: flex;
      align-items: baseline;
      color: #A1A1A1;

      .member-point, .member-couponNum {
        margin: 0 30rpx 0 10rpx;
        color: #B5A98A;
        font-size: 35rpx;
        font-weight: 600;
      }
    }
  }

  .right-box {
    display: flex;
    height: 156rpx;

    .scan-pic {
      margin: 25rpx 0 10rpx 0;
      width: 50rpx;
      height: 50rpx;
    }

    .arrow {
      margin: 40rpx 0 0 14rpx;
      width: 22rpx;
      height: 22rpx;
      border-style: solid;
      border-width: 2rpx 2rpx 0 0;
      border-color: rgb(205, 205, 205);
      transform: rotate(45deg);
    }
  }
}
</style>
