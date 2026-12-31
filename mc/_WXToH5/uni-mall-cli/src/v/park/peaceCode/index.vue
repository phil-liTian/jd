<template>
  <view class="park-page">
    <mc-head :title="headTitle"></mc-head>
    <view class="park-body">
      <view class="ps_inner">
        <view class="park-top-banner normal-banner">
          <image v-if="parkIndexLogo" class="img" :data-url="parkIndexLogoHref" @click="gotoPage" mode="widthFix" :src="parkIndexLogo"></image>
        </view>
      </view>
      <view class="plate_wrapper" v-if="pid">
        <view class="park-address-list">
          <view class="park-address-item" v-for="(item, index) in list" :key="index" :data-url="item.url" @click="gotoPage">{{ item.title }}</view>
        </view>
      </view>
    </view>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        headTitle: '',
        parkIndexLogo: '',
        parkIndexLogoHref: '',
        pid: 0,
        list: [
          {
            title: '直接缴费',
            url: '/v/park/index/index?mode=peace',
          },
          {
            title: '会员优惠缴费',
            url: '/v/park/index/index',
          },
        ],
      }
    },
    computed: {
      ...mapGetters(['mid', 'uid', 'miniOpenId', 'wxOpenId']),
    },
    onLoad() {
      this.getIndexList()
    },
    onShareAppMessage() {
      return this.shareData
    },
    methods: {
      async getIndexList() {
        const res = await this.$axios({
          url: 'api/park/Park/IndexList',
          data: {
            MallID: this.mid,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const result = res.d
          const { ID } = result[0]
          this.pid = ID
          this.setIndexListData(result[0])
          this.getSwitchPark()
        }
      },
      setIndexListData(item) {
        const { MallName } = item
        this.headTitle = this.$common.toNullTrim(MallName)
        this.$common.setNavigationBarTitle({
          title: this.headTitle,
        })
        // 动态设置分享数据
        this.shareData = Object.assign({}, this.shareData, {
          title: this.$common.toNullTrim(MallName),
        })
      },
      async getSwitchPark() {
        const res = await this.$axios({
          url: 'api/park/Park/SwitchPark',
          data: {
            MallID: this.mid,
            PID: this.pid,
            UID: this.isLogin ? this.uid : 0,
            OpenID: this.miniOpenId || this.wxOpenId,
            UUID: await this.$store.dispatch('user/getLightUid'),
          },
        })
        if (res.m === 1 && res.d) {
          const result = res.d
          this.parkIndexLogo = result.ParkIndexLogo !== '' ? this.$common.formatImgUrl(result.ParkIndexLogo, 750, 420, 3, 80, '_raw') : 'https://i1.mallcoo.cn/mc/6673o81f-4c1e-4023-8020-c2ba584fd4d4_800x1_3_0_0.png'
          this.parkIndexLogoHref = result.ParkIndexLogoHref
        }
      },
    },
  }
</script>

<style lang="scss" scoped>
  .park-top-banner {
    .img {
      width: 100%;
      height: auto;
    }
  }

  .park-address-list {
    padding: 16rpx 48rpx;
    .park-address-item {
      position: relative;
      height: 192rpx;
      border-radius: 40rpx;
      padding: 0 40rpx;
      display: flex;
      align-items: center;
      font-size: 36rpx;
      font-weight: 600;
      &::after {
        content: '';
        position: absolute;
        right: 0;
        bottom: 0;
        background-repeat: no-repeat;
        background-size: cover;
      }
      & + .park-address-item {
        margin-top: 32rpx;
      }
      &:nth-child(1) {
        color: #ff8500;
        background-color: rgba(255, 180, 99, 0.1);
        border: 1px solid rgba(255, 133, 0, 0.28);
        &::after {
          background-image: url('https://i1.mallcoo.cn/sp_mall/7bp9weac-cfcf-4e1e-a0e2-0e8e4b00b0c8.png');
          width: 150rpx;
          height: 128rpx;
        }
      }
      &:nth-child(2) {
        color: #444444;
        background-color: #fcfcfc;
        border: 1px solid rgba(5, 5, 5, 0.1);
        &::after {
          background-image: url('https://i1.mallcoo.cn/sp_mall/70p1w518-0e67-422b-9260-ffffb1fbbbd3.png');
          width: 136rpx;
          height: 112rpx;
        }
      }
    }
  }
</style>
