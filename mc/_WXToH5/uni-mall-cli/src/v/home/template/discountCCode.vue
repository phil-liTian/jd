<template name="discountCCode">
  <!-- 限时优惠 -->
  <view class="discount" :style="'margin-top: ' + datas.attr['margin-top']" v-if="promotionList && promotionList.length">
    <view class="title" v-if="datas.TitlePhoto">
      <image class="_image" mode="widthFix" :src="'https://i1.mallcoo.cn/' + datas.TitlePhoto"></image>
    </view>
    <block v-for="(item, index) in promotionList" :key="index">
      <view class="discount-list">
        <!-- 左边 -->
        <view class="list-left">
          <image class="img" :src="item.Photo"></image>
          <!-- <view class="left-icon">精选</view> -->
        </view>
        <!-- 右边 -->
        <view class="list-right">
          <view class="right-title">{{ item.Name }}</view>
          <view class="right-details">{{ item.SubTitle }}</view>
          <!-- iconfont iconriqi -->
          <view class="right-bottom"><view class="iconfont iconriqi"></view>{{ item.captiontime }}</view>
        </view>
        <!-- 按钮 -->
        <view class="list-btn" :data-url="item.href" @click="gotoPage">立即领取</view>
      </view>
    </block>
    <!-- 查看更多 按钮 -->
    <!-- <view class="discount-more" data-url='{{datas.promotionUrl}}' bindtap='gotoPage'>查看更多</view> -->
    <view class="discount-more" v-if="datas.BtnPhoto" :data-url="datas.promotionUrl" @click="gotoPage"><image class="discount-more-img" mode="widthFix" :src="'https://i1.mallcoo.cn/' + datas.BtnPhoto"></image></view>
  </view>
</template>

<script>
  import { mixinTemplate } from './mixin'
  export default {
    mixins: [mixinTemplate],
    data() {
      return {
        promotionList: [],
      }
    },
    created() {
      this.getPromotionList(this.datas)
    },
    methods: {
      //获取优惠数据
      async getPromotionList(obj) {
        const _this = this
        const postData = {
          MallID: _this.$store.getters.mid,
          Type: 2,
          pageIndex: 1,
          pageSize: obj.ExhibitNum ? obj.ExhibitNum : 3,
          dataType: 0,
          orderField: 6,
          shopID: null,
          CategoryID: -1,
          timeType: 0,
          isNeedSign: null,
        }
        const res = await _this.$axios({
          url: 'api/hui/Promotion/GetList?_type=3',
          data: postData,
        })
        if (res && res.m === 1 && res.d) {
          const result = res.d
          const proList = result.PromotionModelList ? result.PromotionModelList : []

          if (proList && proList.length) {
            for (var i = 0; i < proList.length; i++) {
              proList[i].href = 'v/marketing/promotion/detail?id=' + proList[i].ID

              const _photo = proList[i].PhotoSmall || proList[i].Photo
              if (_photo) {
                proList[i].Photo = _this.$common.formatImgUrl(_photo, 180, 180, 1, 100, '_raw')
              } else {
                proList[i].Photo = 'https://i1.mallcoo.cn/sp_mall/79u8reb9-d54c-4f38-9558-267d174a9609.png'
              }

              proList[i].captiontime = _this.$common.dateFormat(proList[i].StartTime, 'yyyy.MM.dd') + '-' + _this.$common.dateFormat(proList[i].EndTime, 'yyyy.MM.dd')
            }
            _this.promotionList = proList
          }
        }
      },
    },
  }
</script>

<style lang="scss">
  .discount {
    padding: 0 32rpx;
  }

  .discount .title ._image {
    width: 100%;
  }

  .discount-list {
    padding: 24rpx;
    background: $block-bg-white;
    border: 1px solid rgba(33, 40, 63, 0.06);
    box-shadow: 0 4rpx 16rpx 1rpx rgba(211, 212, 216, 0.24);
    border-radius: 8rpx;
    border-radius: 8rpx;
    margin-top: 24rpx;
    display: flex;
    align-items: center;
    position: relative;
  }

  .discount-list .list-left {
    width: 132rpx;
    height: 132rpx;
    position: relative;
  }

  .discount-list .list-left .left-icon {
    background-image: linear-gradient(90deg, #688391 0%, #95aebc 100%);
    border-radius: 0 10rpx 0 8rpx;
    width: 52rpx;
    height: 22rpx;
    color: #fff;
    font-size: 16rpx;
    line-height: 22rpx;
    text-align: center;
    position: absolute;
    left: 0;
    bottom: 0;
  }

  .discount-list .list-left .img {
    width: 100%;
    height: 100%;
  }

  .discount-list .list-right {
    margin-left: 24rpx;
  }

  .discount-list .list-right .right-title {
    font-family: PingFangSC-Medium;
    font-size: 28rpx;
    color: $level1-font-color;
    letter-spacing: 0;
    line-height: 28rpx;
    margin-bottom: 12rpx;
    margin-top: 4rpx;
    width: 360rpx;
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
  }

  .discount-list .list-right .right-details {
    font-family: PingFangTC-Regular;
    font-size: 28rpx;
    color: $level2-font-color;
    line-height: 28rpx;
    margin-bottom: 22rpx;
    width: 320rpx;
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
  }

  .discount-list .list-right .right-bottom {
    font-family: PingFangTC-Regular;
    font-size: 26rpx;
    color: $level2-font-color;
    line-height: 26rpx;

    .iconriqi {
      display: inline-block;
      margin-right: 10rpx;

      &:before {
        color: #ccc;
        font-size: 28rpx;
      }
    }
  }

  .discount-list .list-btn {
    width: 144rpx;
    height: 48rpx;
    background-image: $btn-bg;
    border-radius: 24rpx;
    border-radius: 24rpx;
    opacity: 0.9;
    font-family: PingFangSC-Medium;
    font-size: 24rpx;
    color: $highlight-btn-font-color;
    line-height: 48rpx;
    text-align: center;
    position: absolute;
    right: 32rpx;
    top: 50%;
    transform: translateY(-50%);
  }

  .discount .discount-more {
    width: 686rpx;
    margin-top: 32rpx;

    .discount-more-img {
      width: 100%;
    }
  }
</style>
