<template>
  <view>
    <mc-head title="服务"></mc-head>
    <view class="service_index" :style="wrapStyle">
      <image :src="topImg" mode="widthFix" class="hdpic"></image>
      <view class="servicelist">
        <view v-for="(item, index) in svitems" :key="index" class="item" :data-index="index" :data-url="item.url" @tap="gotoPage">
          <image :src="item.img"></image>
          <text>{{ item.Title }}</text>
        </view>
      </view>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        svitems: [],
        topImg: '',
      }
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad() {
      //获取页面高度用于scroll分页加载
      this.topImg = `https://i1.mallcoo.cn/sp_mall/64x7p3c5-1434-4056-9b3b-43e055f06c4c.png`
      this.getdata()
    },

    methods: {
      async getdata() {
        const res = await this.$axios({
          url: 'api/content/ServiceModule/getlist',
          data: {
            MallID: this.$store.getters.mid,
          },
        })

        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const list = res.d.List

          list.forEach((item) => {
            item.img = this.$common.formatImgUrl(item.TitleImage, 106, 106, 1, 100, 'png')
            item.url = `/v/user/service/detail/index?id=${item.ID}&t=${encodeURIComponent(item.Title)}`
          })

          this.svitems = list
        } else {
          if (res.Code === 320) {
            this.$common.goAuthPage({ url: this.pageUrl })
            return false
          }

          this.$common.showToast(res.e)
        }
      },
    },
  }
</script>
<style scoped>
  page {
    background: #fff;
  }
</style>
<style lang="scss" scoped>
  .service_index {
    .hdpic {
      width: 100%;
      height: 400rpx;
    }

    .servicelist {
      display: flex;
      flex-wrap: wrap;
      flex-direction: row;
      width: 100%;
      padding-left: 32rpx;
      margin-top: 60rpx;

      .item {
        width: 212rpx;
        background-color: $block-bg-white;
        border-radius: 16rpx;
        margin-bottom: 25rpx;
        margin-right: 25rpx;
        text-align: center;
        padding: 50rpx 40rpx;
        color: $level2-font-color;
        font-size: $h4-font-size;
        box-shadow: 0 2px 32px 0 rgba(0, 0, 0, 0.06);

        image {
          display: block;
          width: 60rpx;
          height: 60rpx;
          margin: 0 auto 26rpx;
        }

        text {
          @extend %ellipsis;
          display: block;
        }
      }
    }
  }
</style>
