<template>
  <view>
    <mc-head backdelta="1" homeurl="123" title="评论列表"></mc-head>
    <mescroll-uni ref="mescrollRef" @init="mescrollInit" :up="upOption" @up="upCallback" @down="downCallback">
      <view v-for="(item, index) in commentList" :key="index" class="d-comment-list">
        <view class="d-comment-item">
          <view class="d-comment-uinfo">
            <image class="d-uavatar" :src="item.Avatar"></image>
            <view class="d-uinner">
              <view class="dis_flex">
                <view class="d-uname box_flex">{{ item.NickName }}</view>
                <view class="d-utime">{{ item.CommentTime }}</view>
              </view>
              <view class="d-urating-module">
                <view class="urating">
                  <view v-for="(items, index2) in [0, 2, 4, 6, 8]" :key="index2" :class="'urating-item ' + (item.Score - items == 1 ? 'urating-item--half' : item.Score > items ? 'urating-item--full' : '')"></view>
                </view>
                <text class="urating-text">{{ item.scoreTxt }}</text>
              </view>
            </view>
          </view>
          <view class="d-comment-detail">
            <view class="d-ctext">{{ item.Content }}</view>
            <view class="d-cpic-list" v-if="item.PhotoList && item.PhotoList.length > 0">
              <view v-for="(items, index2) in item.PhotoList" :key="index2" class="d-cpicitem">
                <image class="d-cpicitem-img" data-type="2" :data-index="index" data-pickey="Url" :data-picdata="item.PhotoList" @tap="imgPreview" :src="items.Url"></image>
              </view>
            </view>
          </view>
        </view>
      </view>
    </mescroll-uni>
  </view>
</template>

<script>
  import MescrollMixin from '@/components/mc-pull-refresh/mescroll-uni/mescroll-mixins.js'
  import MescrollUni from '@/components/mc-pull-refresh/mescroll-uni/mescroll-uni.vue'
  export default {
    mixins: [MescrollMixin],
    data() {
      return {
        commentList: [],
        productID: 0,
        upOption: {},
      }
    },

    components: { MescrollUni },
    props: {},
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function () {
      const options = this.$Route.query
      this.productID = options.productID
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {},

    methods: {
      async getCommentList(page) {
        const res = await this.$axios({ url: `api/shopping/Comment/GetList?_mid=${this.$store.getters.mid}&productID=${this.productID}&pi=${page.num}&ps=${page.size}`, data: {} })
        if (res.m === 1) {
          this.mescroll.endSuccess(res?.d?.length || 0, res?.d?.length === page.size)
          if (page.num === 1) this.commentList = []
          res.d.forEach((detail) => {
            if (this.$common.isNullOrEmpty(detail.Avatar)) {
              detail.Avatar = 'https://i1.mallcoo.cn/sp_mall/78udr1a1-b4c4-4f6e-a553-1996a89a4373.png'
            } else {
              detail.Avatar = this.$common.getAvatar(detail.Avatar.replace('//i1.mallcoo.cn/', ''), 80, 80)
            }
            detail.PhotoList?.forEach((item) => {
              item.Url = this.$common.formatImgUrl(item.Url.replace('//i1.mallcoo.cn/', ''))
            })
            detail.NickName = this.$common.truncated(detail.NickName)
            detail.CommentTime = this.$common.dateFormat(detail.CommentTime, 'yyyy-MM-dd')
            detail.Content = this.$common.isNullOrEmpty(detail.Content) ? '此用户未填写评价内容' : detail.Content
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
          })
          this.commentList = this.commentList.concat(res.d)
        } else {
          this.$common.showToast(res?.e || '请求失败请重试')
          this.mescroll.endErr()
        }
      },
      downCallback() {
        this.mescroll.resetUpScroll()
      },
      /*上拉加载的回调: 其中page.num:当前页 从1开始, page.size:每页数据条数,默认10 */
      upCallback(page) {
        //联网加载数据
        this.getCommentList(page)
      },
      imgPreview: function (e) {
        this.$common.imgPreview(e)
      },
    },
  }
</script>
<style lang="scss" scoped>
  //用户评论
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
      border-bottom: 1px solid #eee;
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
