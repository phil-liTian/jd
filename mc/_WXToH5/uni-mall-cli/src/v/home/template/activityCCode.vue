<template name="activityCCode">
  <!-- 活动组件 -->
  <view class="discount" :style="'margin-top: ' + datas.attr['margin-top']" v-if="activityList && activityList.length">
    <view class="title" v-if="datas.TitlePhoto">
      <image class="_image" mode="widthFix" :src="'https://i1.mallcoo.cn/' + datas.TitlePhoto"></image>
    </view>
    <view v-for="(item, index) in activityList" :key="index" class="activity">
      <view class="activity-list">
        <view class="activity-img">
          <image class="_image" :src="item.Photo"></image>
        </view>
        <view class="activity-title">{{ item.Name }}</view>
        <view class="activity-time"><view class="iconfont iconriqi"></view>{{ item.captiontime }}</view>
        <view class="activity-bottom">
          <view class="activity-bottom-left">
            <view class="bottom-tag">{{ item.CategoryName }}</view>
          </view>
          <view class="activity-btn" :data-url="item.href" @click="gotoPage">立即参与</view>
        </view>
      </view>
    </view>
    <view class="discount-more" v-if="datas.BtnPhoto" :data-url="activityUrl" @click="gotoPage"><image class="discount-more-img" mode="widthFix" :src="'https://i1.mallcoo.cn/' + datas.BtnPhoto"></image></view>
  </view>
</template>

<script>
  import { mixinTemplate } from './mixin'
  export default {
    mixins: [mixinTemplate],
    data() {
      return {
        activityList: [],
        activityUrl: '',
      }
    },
    mounted() {
      this.getActivityList()
    },
    methods: {
      async getActivityList() {
        const _this = this
        const obj = this.datas
        const postData = {
          MallID: _this.$store.getters.mid,
          Type: 1,
          shopID: null,
          CategoryID: -1,
          pageIndex: 1,
          pageSize: obj.ExhibitNum ? obj.ExhibitNum : 2,
          orderField: 6,
          timeType: 0,
          isNeedSign: null,
          dataType: 0,
        }
        const res = await this.$axios({
          url: 'api/hui/Promotion/GetList',
          data: postData,
        })
        if (res && res.m === 1 && res.d) {
          const result = res.d
          var proList = result.PromotionModelList ? result.PromotionModelList : []

          if (proList && proList.length > 0) {
            for (var i = 0; i < proList.length; i++) {
              proList[i].href = 'v/marketing/activity/detail?id=' + proList[i].ID

              proList[i].Photo = _this.$common.formatImgUrl(proList[i].Photo, 670, 280, 1, 100, '_raw')
              proList[i].captiontime = _this.$common.dateFormat(proList[i].StartTime, 'yyyy.MM.dd') + '-' + _this.$common.dateFormat(proList[i].EndTime, 'yyyy.MM.dd')
              if (proList[i].Avatars && proList[i].Avatars.length > 0) {
                for (var n in proList[i].Avatars) {
                  if (_this.$common.isNullOrEmpty(proList[i].Avatars[n])) {
                    proList[i].Avatars[n] = 'https://i1.mallcoo.cn/mc/56465fb0-7d5f-4940-bb9e-a09cb3002f0b_158x159_0_0_80.jpg'
                  }
                }
              }
            }
          }
          _this.activityList = proList
          _this.activityUrl = 'v/marketing/activity/list'
        } else {
          uni.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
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

  .discount .discount-more {
    width: 686rpx;
    margin-top: 32rpx;

    .discount-more-img {
      width: 100%;
    }
  }

  .activity-list {
    background: $block-bg-white;
    border: 1rpx solid rgba(33, 40, 63, 0.06);
    box-shadow: 0 4rpx 16rpx 1rpx rgba(211, 212, 216, 0.24);
    border-radius: 12rpx;
    border-radius: 12rpx;
    overflow: hidden;
    margin-top: 24rpx;
  }

  .activity-list .activity-img {
    width: 686rpx;
    height: 288rpx;
  }

  .activity-list .activity-img ._image {
    width: 100%;
    height: 100%;
  }

  .activity-list .activity-title {
    font-family: PingFangSC-Medium;
    font-size: 32rpx;
    color: $level1-font-color;
    letter-spacing: 0;
    line-height: 32rpx;
    padding: 24rpx 32rpx;
    box-sizing: border-box;
    width: 100%;
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
  }

  .activity-list .activity-time {
    padding: 0 32rpx 30rpx 32rpx;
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

  .activity-list .activity-bottom {
    padding: 0 32rpx 40rpx 32rpx;
    display: flex;
    justify-content: space-between;
    align-items: center;
  }

  .activity-bottom .activity-bottom-left {
    display: flex;
  }

  .activity-bottom .activity-bottom-left .bottom-tag {
    padding: 8rpx 12rpx;
    font-family: PingFangSC-Regular;
    font-size: 24rpx;
    color: $level2-font-color;
    background: #eeeeee;
    margin-right: 16rpx;
  }

  .activity-bottom .activity-btn {
    background-image: $btn-bg;
    border-radius: 24rpx;
    border-radius: 24rpx;
    font-family: PingFangSC-Medium;
    font-size: 24rpx;
    color: $highlight-btn-font-color;
    width: 144rpx;
    height: 48rpx;
    line-height: 48rpx;
    text-align: center;
  }
</style>
