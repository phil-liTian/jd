<template>
  <view>
    <!-- 评论 -->
    <view class="wptit" v-if="showView">
      <text class="font16">用户评价 {{ comment.countTxt }}</text>
      <text class="wrword" @click="gotoPage" :data-url="`/v/shopping/commentlist?productID=${commentObj.productId}`">查看全部评价<text class="arrow-r"></text></text>
    </view>
    <view class="d-comment-list" v-if="showView">
      <view class="d-comment-item">
        <view class="d-comment-uinfo">
          <image class="d-uavatar" :src="comment.Avatar"></image>
          <view class="d-uinner">
            <view class="dis_flex">
              <view class="d-uname box_flex">{{ comment.NickName }}</view>
              <view class="d-utime">{{ comment.CommentTime }}</view>
            </view>
            <view class="d-urating-module">
              <view class="urating">
                <view v-for="(item, index) in [0, 2, 4, 6, 8]" :key="index" :class="'urating-item ' + (comment.Score - item == 1 ? 'urating-item--half' : comment.Score > item ? 'urating-item--full' : '')"> </view>
              </view>
              <text class="urating-text">{{ comment.scoreTxt }}</text>
            </view>
          </view>
        </view>
        <view class="d-comment-detail">
          <view class="d-ctext">{{ comment.Content }}</view>
          <view class="d-cpic-list" v-if="!!comment.PhotoList && comment.PhotoList.length > 0">
            <view v-for="(item, index) in comment.PhotoList" :key="index" class="d-cpicitem">
              <image class="d-cpicitem-img" data-type="2" :data-index="index" data-pickey="Url" :data-picdata="comment.PhotoList" @click="imgPreview" :src="item.Url"></image>
            </view>
          </view>
        </view>
      </view>
    </view>
  </view>
</template>
<script>
  export default {
    data() {
      return {
        showView: false,
        comment: {},
      }
    },
    props: {
      commentObj: {
        type: Object,
        default: () => {},
      },
    },
    watch: {
      commentObj: {
        handler: function (val) {
          if (val?.show) {
            this.getCommentList(val.productId)
          }
        },
        immediate: true,
        deep: true,
      },
    },
    methods: {
      async getCommentList(productId) {
        const res = await this.$axios({ url: `api/shopping/Comment/GetList?_mid=${this.$store.getters.mid}&productID=${productId}&pi=1&ps=10`, data: {} })
        if (res?.d.length) {
          const detail = res.d[0]
          const count = detail.Count
          let countTxt = count
          if (count > 100 && count < 10000) {
            const num = parseInt(count / 100) * 100
            countTxt = num + '+'
          }
          if (count >= 10000) {
            let num = count / 10000
            num = Math.floor(num * 10) / 10
            countTxt = num + 'W+'
          }
          detail.countTxt = countTxt
          if (this.$common.isNullOrEmpty(detail.Avatar)) {
            detail.Avatar = 'https://i1.mallcoo.cn/sp_mall/78udr1a1-b4c4-4f6e-a553-1996a89a4373.png'
          } else {
            detail.Avatar = this.$common.getAvatar(detail.Avatar.replace('//i1.mallcoo.cn/', ''), 80, 80)
          }
          detail?.PhotoList?.forEach((item) => {
            item.Url = this.$common.formatImgUrl(item.Url.replace('//i1.mallcoo.cn/', ''))
          })
          let name = detail.NickName
          if (name.length > 1) {
            if (name.length === 2) {
              const end = name.substr(name.length - 1, 1)
              name = name.replace(new RegExp('(.*)' + end), '$1*')
            } else {
              name = name.substr(0, 1) + '**' + name.substr(name.length - 1, 1)
            }
          }
          detail.CommentTime = this.$common.dateFormat(detail.CommentTime, 'yyyy-MM-dd')
          detail.NickName = name
          if (this.$common.isNullOrEmpty(detail.Content)) {
            detail.Content = '此用户未填写评价内容'
          }
          if (detail.Score <= 2) {
            detail.scoreTxt = '非常差'
          } else if (detail.Score <= 4) {
            detail.scoreTxt = '较差'
          } else if (detail.Score <= 6) {
            detail.scoreTxt = '一般'
          } else if (detail.Score <= 8) {
            detail.scoreTxt = '不错'
          } else if (detail.Score <= 10) {
            detail.scoreTxt = '非常好'
          }
          this.comment = detail
          this.showView = true
        } else {
          this.showView = false
        }
      },
      imgPreview: function (e) {
        this.$common.imgPreview(e)
      },
    },
  }
</script>
<style lang="scss" scoped>
  .wptit {
    padding: 30rpx 32rpx;
    background: #fff;
    margin-top: 16rpx;
    .wrword {
      float: right;
      font-size: 28rpx;
      color: #999;
      .arrow-r {
        display: inline-block;
        width: 16rpx;
        height: 16rpx;
        margin-left: 2rpx;
      }
    }
  }
  .d-comment-list {
    .d-comment-item {
      padding: 24rpx $padlr_normal 0;
      background: #fff;
    }
    .d-comment-uinfo {
      display: flex;
      align-items: center;
    }
    .d-uavatar {
      width: 80rpx;
      height: 80rpx;
      margin-right: 24rpx;
      border-radius: 100%;
    }
    .d-uinner {
      flex: 1;
      min-width: 0;
    }
    .d-uname {
      min-width: 0;
      font-size: $h3-font-size;
      @extend %ellipsis;
    }
    .d-utime {
      color: $gray-300;
    }
    .d-urating-module {
      display: flex;
      align-items: center;
      margin-top: 11rpx;
      .urating {
        display: inline-block;
        margin-right: 8rpx;
        .urating-item {
          display: inline-block;
          width: 18rpx;
          height: 18rpx;
          margin-right: 8rpx;
          background-image: url('https://i1.mallcoo.cn/sp_mall/68j0ofba-aa24-4e9e-80de-30d91c318f13.png');
          background-repeat: no-repeat;
          background-size: 18rpx 18rpx;
          &--full {
            background-image: url('https://i1.mallcoo.cn/sp_mall/64j9o6eb-63c5-41ca-8459-8ef9870d03d6.png');
          }
          &--half {
            background-image: url('https://i1.mallcoo.cn/sp_mall/6djcocc4-c74a-490d-b3bb-3020bde0f3f4.png');
          }
        }
      }
      .urating-text {
        display: inline-block;
        color: $theme-color;
      }
    }
    .d-comment-detail {
      .d-ctext {
        padding: 24rpx 0;
        font-size: $h3-font-size;
        word-break: break-all;
      }
      .d-cpicitem {
        display: inline-block;
        margin-right: 16rpx;
        margin-bottom: 24rpx;
      }
      .d-cpicitem-img {
        width: 144rpx;
        height: 144rpx;
        border-radius: 16rpx;
      }
    }
  }
</style>
