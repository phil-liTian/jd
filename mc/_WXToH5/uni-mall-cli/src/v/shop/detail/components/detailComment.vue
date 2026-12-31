<template>
  <view class="discount_msg global_padlr">
    <view v-if="commentListData.List.length != ''">
      <view class="discount_msg_h3">评论留言</view>
      <view v-for="(item, index) in commentListData.List" :key="index" class="comment_list" :hidden="index + 1 > 2" id="thelistComment" :data-index="index">
        <view class="comment_box">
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
                <image class="img" :src="items" mode="widthFix" data-type="1" :data-index="index2" :data-picdata="item.arrImg" @tap="imgPreview"></image>
              </view>
            </view>
            <view class="comment_reply_list dis_flex" v-if="item.ReplyContent != ''">
              <view class="replay_h5">回复:</view>
              <view class="replay-con font14 box_flex">{{ item.ReplyContent }}</view>
            </view>
          </view>
        </view>
      </view>
      <view class="comment_data" v-if="commentListData.Count && commentListData.Count - 1 != ''" :data-url="commentListData.commentListUrl" @tap="gotoPage">
        <text class="comment_qua font14">查看全部{{ commentListData.Count }}条评论</text>
      </view>
    </view>
  </view>
</template>
<script>
  import Bus from '@/libs/utils/bus.js'
  export default {
    props: ['sid'],
    data() {
      return {
        commentListData: {
          List: [],
          Count: '',
          commentListUrl: '',
          addCommentUrl: '',
        }, //评论列表数据
      }
    },
    watch: {
      sid: {
        immediate: true,
        handler(newVal) {
          if (newVal !== '') {
            this.commentList()
          }
        },
      },
    },
    created() {},
    computed: {},
    methods: {
      //预览图片
      imgPreview(e) {
        this.$common.imgPreview(e)
      },
      //评论列表
      async commentList() {
        const res = await this.$axios({
          url: `api/home/Comment/GetList`,
          data: {
            RID: this.sid,
            MallID: this.$store.getters.mid,
            CommentType: 1,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const result = res.d
          result.List.forEach((item) => {
            if (this.$common.isNullOrEmpty(item.UserAvatar)) {
              item.imgAvatar = 'https://i1.mallcoo.cn/sp_mall/78udr1a1-b4c4-4f6e-a553-1996a89a4373.png'
            } else {
              item.imgAvatar = this.$common.getAvatar(item.UserAvatar, 100, 100)
            }

            item.CommentTime = this.$common.dateSlotFromat(item.CommentTime)

            if (this.$common.isNullOrEmpty(item.ReplyContent)) {
              item.ReplyContent = ''
            }

            var arrImg = item.Photo.split(',')
            item.arrImg = arrImg.filter((item) => item !== '').map((item) => this.$common.formatImgUrl(item))
          })
          result.commentListUrl = `/v/shop/commentlist/list?rid=${this.sid}`
          result.addCommentUrl = `/v/shop/addcomment/add?rid=${this.sid}`
          this.commentListData = result
          Bus.$emit('getcommentdata', this.commentListData)
        }
      },
    },
  }
</script>
<style lang="scss" scoped>
  /* -评论列表*/
  .global_padlr {
    padding: 0 $padlr_normal;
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
      color: $gray-500;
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
      border-width: 0 1px 1px 0;
      transform: rotate(-45deg) translateY(-50%);
    }
  }

  .discount_msg {
    background-color: $block-bg-white;
  }

  .discount_msg_h3 {
    font-size: $h3-font-size;
    color: $black;
    padding: 40rpx 0 24rpx;
    font-weight: $font-weight-bold;
  }
</style>
