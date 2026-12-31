<template>
  <view>
    <mc-head :title="pageTitle"></mc-head>
    <view class="wrap" :style="wrapStyle">
      <!--评论留言-->
      <view class="discount_msg">
        <view class="global_padlr">
          <view class="com_box_fff" v-if="list.length">
            <view class="comment_list">
              <view v-for="(item, index) in list" :key="index" class="comment_box">
                <view class="headPortrait">
                  <image class="img" :src="item.imgAvatar"></image>
                </view>
                <view class="comment_content">
                  <view class="inner">
                    <view class="userName">{{ item.UserName }}</view>
                    <view class="comment_time">{{ item.CommentTime }}</view>
                  </view>
                  <view class="comment_info font14">{{ item.Content }}</view>
                  <view class="uploadImg" v-if="item.Photo != ''">
                    <view v-for="(items, index2) in item.arrImg" :key="index2" class="uploadimg-inner">
                      <image class="img" :src="items" mode="widthFix" data-type="1" :data-index="index2" :data-picdata="item.arrImg" @tap="imgPreview"> </image>
                    </view>
                  </view>
                  <view class="comment_reply_list dis_flex" v-if="item.ReplyContent != ''">
                    <view class="replay_h5">回复:</view>
                    <view class="replay-con font14 box_flex">{{ item.ReplyContent }}</view>
                  </view>
                </view>
              </view>
            </view>
          </view>
        </view>
      </view>
      <!--评论留言 end-->
      <view class="fixb_btn" v-if="isComment">
        <button class="btn2" @click.stop="gotoCommentPage">写评论</button>
      </view>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        sid: '',
        pageTitle: '评论列表',
        isComment: false,
        list: [],
        pageIndex: 1,
        pageSize: 10,
        isOver: false,
        loading: false,
        firstIn: true,
      }
    },
    onLoad() {
      const { rid } = this.$Route.query
      this.sid = rid
      this.getList()
    },
    onShow() {
      if (!this.firstIn) {
        this.firstIn = true
        uni.pageScrollTo({
          duration: 0,
          scrollTop: 0,
        })
        this.getList()
      }
    },
    onReachBottom() {
      this.getList(false)
    },
    methods: {
      gotoCommentPage() {
        this.firstIn = false
        this.$common.goRoutePage({ url: `/v/shop/addcomment/add?rid=${this.sid}` })
      },
      async getList(first = true) {
        if (first) {
          this.isOver = false
          this.loading = false
          this.pageIndex = 1
        }

        if (this.loading || this.isOver) return
        this.loading = true

        const res = await this.$axios({
          url: `api/home/Comment/GetList`,
          data: {
            RID: this.sid,
            MallID: this.$store.getters.mid,
            CommentType: 1,
            pageIndex: this.pageIndex,
            pageSize: this.pageSize,
          },
        })

        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const result = res.d
          if (result) {
            this.isComment = result.IsComment
            if (result.List?.length) {
              result.List.forEach((item) => {
                if (!this.$common.isNullOrEmpty(item.UserAvatar)) {
                  item.imgAvatar = this.$common.getAvatar(item.UserAvatar, 100, 100)
                } else {
                  item.imgAvatar = 'https://i1.mallcoo.cn/sp_mall/78udr1a1-b4c4-4f6e-a553-1996a89a4373.png'
                }
                if (this.$common.isNullOrEmpty(item.ReplyContent)) {
                  item.ReplyContent = ''
                }
                item.CommentTime = this.$common.dateSlotFromat(item.CommentTime)
                item.arrImg = item.Photo.split(',').map((item) => this.$common.formatImgUrl(item))
              })

              this.list = this.pageIndex === 1 ? result.List : this.list.concat(result.List)
              if (result.List.length < this.pageSize) {
                this.isOver = true
              } else {
                this.isOver = false
                this.pageIndex++
              }
            } else {
              if (this.pageIndex === 1) {
                this.list = []
              }
              this.isOver = true
            }
          }
          this.loading = false
        } else {
          this.loading = false
        }
      },
      imgPreview(e) {
        this.$common.imgPreview(e)
      },
    },
  }
</script>
<style lang="scss" scoped>
  /* -评论列表*/
  .discount_msg {
    background-color: $block-bg-white;
    @include iphoneBottom(padding-bottom, 100rpx);
  }
  .global_padlr {
    padding: 0 32rpx;
  }
  .comment_list {
    padding: 0 0 0 104rpx;
    background-color: $block-bg-white;

    .comment_box {
      position: relative;
      padding: 34rpx 0 32rpx;
      border-bottom: 1rpx solid $border-gray-color;
    }

    .headPortrait {
      position: absolute;
      top: 34rpx;
      left: -104rpx;
      overflow: hidden;
      width: 80rpx;
      height: 80rpx;
      border-radius: 100%;

      .img {
        width: 80rpx;
        height: 80rpx;
      }
    }

    .userName {
      margin: 6rpx 0 12rpx;
      font-size: $h4-font-size;
    }

    .comment_time {
      color: $level2-font-color;
      font-size: $h5-font-size;
    }

    .comment_info {
      padding: 24rpx 0 16rpx;
      line-height: 44rpx;
      color: $black;
      word-break: break-all;
    }
  }

  .uploadImg {
    margin-bottom: 10rpx;
    display: flex;

    .uploadimg-inner {
      margin-right: 10rpx;
      margin-bottom: 10rpx;
      position: relative;
      width: 80rpx;
      height: 80rpx;
      border: 1rpx solid #eaeaea;
      border-radius: 12rpx;
      overflow: hidden;
      @include flexform;
    }

    .img {
      width: 100%;
    }
  }

  .comment_reply_list {
    .replay_h5 {
      color: $theme-color;
      font-size: $h5-font-size;
      align-self: flex-start;
      margin-right: 10rpx;
      line-height: 1.4;
    }

    .replay-con {
      color: $level1-font-color;
      font-size: $h5-font-size;
      line-height: 1.4;
      word-break: break-all;
    }
  }

  .comment_data {
    position: relative;
    padding: 34rpx 0;
    font-size: $h4-font-size;
    color: $black;
    background-color: $block-bg-white;
    border-bottom-left-radius: 16rpx;
    border-bottom-right-radius: 16rpx;

    &::after {
      content: '';
      position: absolute;
      right: 1rpx;
      top: 50%;
      width: 16rpx;
      height: 16rpx;
      border-style: solid;
      border-color: #ddd;
      border-width: 0 1rpx 1rpx 0;
      transform: rotate(-45deg) translateY(-50%);
    }
  }
</style>
