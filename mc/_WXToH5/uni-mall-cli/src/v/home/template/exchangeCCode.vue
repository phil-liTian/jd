<template name="exchangeCCode">
  <!-- 限时优惠 -->
  <view class="discount" :style="'margin-top: ' + datas.attr['margin-top']" v-if="giftList && giftList.length">
    <view class="title" v-if="datas.TitlePhoto">
      <image class="_image" mode="widthFix" :src="'https://i1.mallcoo.cn/' + datas.TitlePhoto"></image>
    </view>
    <view class="exchange-gift">
      <view v-for="(item, index) in giftList" :key="index" class="gift-list" :data-url="item.href" @click="gotoPage">
        <view class="gift-img">
          <image :src="item.img"></image>
        </view>
        <view class="gift-title">{{ item.title }}</view>
        <view class="gift-bottom">
          <text class="font3"
            >{{ item.price }}<text class="p"> {{ datas.jifen }}</text></text
          >
          <text class="p"> + </text>
          <text class="font3" v-if="item.priceRmb">{{ item.priceRmb }} <text class="p">元</text></text>
        </view>
      </view>
    </view>
    <!-- 查看更多 按钮 -->
    <!-- <view class="discount-more" data-url='{{datas.giftUrl}}' bindtap='gotoPage'>查看更多</view> -->
    <view class="discount-more" v-if="datas.BtnPhoto" :data-url="giftUrl" @click="gotoPage"><image class="discount-more-img" mode="widthFix" :src="'https://i1.mallcoo.cn/' + datas.BtnPhoto"></image></view>
  </view>
</template>

<script>
  import { mixinTemplate } from './mixin'
  export default {
    mixins: [mixinTemplate],
    data() {
      return {
        giftList: [],
        giftUrl: '',
      }
    },
    created() {
      this.getGiftInfo(this.datas)
    },
    methods: {
      //获取积分换礼数据
      async getGiftInfo(obj) {
        const _this = this
        const postData = {
          mid: _this.$store.getters.mid,
          pi: 1,
          ps: obj.ExhibitNum ? obj.ExhibitNum : 3,
          cid: 0,
          bs: '',
        }
        const res = await _this.$axios({
          url: 'api/gift/giftmanager/GetGiftInfoList',
          data: postData,
        })
        if (res && res.m === 1) {
          const result = res.d
          const giftList = []
          if (result && result.length) {
            for (let i = 0; i < result.length; i++) {
              let imgUrl = _this.$common.formatImgUrl(result[i].p, 375, 375, 1)

              if (result[i].iht) {
                imgUrl = _this.$common.formatImgUrl(result[i].tn, 375, 375, 1)
              }

              const price = result[i].b
              let priceRmb = ''

              if (result[i].PayType == 1) {
                priceRmb = result[i].PayMoney
              }

              var IsBegin = false
              var NowDate = new Date()
              var OnlineData = Date.parse(result[i].OnlineTime.replace(/\-/g, '/'))
              var ExchangeStartData = _this.$common.isNullOrEmpty(result[i].ExchangeStartTime) ? result[i].ExchangeStartTime : Date.parse(result[i].ExchangeStartTime.replace(/\-/g, '/'))

              if (OnlineData > NowDate || ExchangeStartData > NowDate) {
                IsBegin = true
              }

              giftList.push({
                img: imgUrl,
                title: result[i].n,
                price: price,
                stock: result[i].sc,
                href: 'v/marketing/gift/detail?gid=' + result[i].id,
                IsBegin: IsBegin,
                priceRmb: priceRmb,
              })
            }
          }

          _this.giftList = giftList
          _this.giftUrl = 'v/marketing/gift/index'
        } else {
          uni.showToast({
            title: typeof res.e == 'undefined' ? '访问异常,请重试' : res.e,
            icon: 'none',
            duration: 2000,
          })
        }
      },
    },
  }
</script>

<style lang="scss">
  .discount {
    padding: 0 32rpx;
    // background: #fff;
  }

  .exchange-gift {
    display: flex;
    flex-wrap: wrap;
    justify-content: space-between;
  }

  .exchange-gift .gift-list {
    width: 331rpx;
    background: $block-bg-white;
    border: 1px solid rgba(33, 40, 63, 0.06);
    box-shadow: 0 4rpx 16rpx 1rpx rgba(211, 212, 216, 0.24);
    border-radius: 12rpx;
    border-radius: 12rpx;
    margin-top: 25rpx;
    overflow: hidden;
  }

  .exchange-gift .gift-list .gift-img {
    width: 100%;
    height: 331rpx;
  }

  .exchange-gift .gift-list .gift-img image {
    width: 100%;
    height: 100%;
  }

  .gift-list .gift-title {
    padding: 24rpx 20rpx 12rpx 20rpx;
    font-family: PingFangSC-Medium;
    font-size: 28rpx;
    color: $level1-font-color;
    letter-spacing: 0;
    line-height: 28rpx;
    box-sizing: border-box;
    width: 100%;
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
  }

  .gift-list .gift-bottom {
    padding: 0 20rpx 28rpx 20rpx;
    font-family: PingFangSC-Medium;
    font-size: 28rpx;
    letter-spacing: 0;
    line-height: 28rpx;

    .font3 {
      color: $theme-color;
    }

    .p {
      color: $level2-font-color;
    }
  }
</style>
