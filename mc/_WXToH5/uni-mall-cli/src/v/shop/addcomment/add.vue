<template>
  <view>
    <mc-head :title="pageTitle"></mc-head>
    <view class="wrap" :style="wrapStyle">
      <view class="comment_stage_title">评论留言</view>

      <view class="comment_stage">
        <textarea
          placeholder-class="place-holder"
          placeholder="说说您的心声吧~"
          :value="msg"
          @input="uploadStatus"
        ></textarea>
        <mc-uploadImg id="uploadImgComponet" imgCount="5" @uploadevent="uploadStatus"></mc-uploadImg>
      </view>

      <view class="fixb_btn">
        <button :class="msg || Photo ? 'btn2' : 'disabled'" @tap="sendData">提交评论</button>
        <!--灰掉加disabled-->
      </view>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        msg: '',
        sid: '',
        pageTitle: '写评论',
        Photo: '',
        processing: false,
      }
    },

    props: {},

    onLoad(options) {
      this.sid = options.rid
    },

    methods: {
      //点击分享
      shareThis() {
        this.beginShare = true
      },
      //关闭分享
      closepal() {
        this.beginShare = false
      },
      //提交评论
      sendComment() {
        this.$common.throttle(async () => {
          const res = await this.$axios({
            url: `api/home/comment/PostComment`,
            data: {
              RID: this.sid,
              MallID: this.$store.getters.mid,
              Content: this.msg,
              Photo: this.Photo,
            },
          })

          if (res.m === 1) {
            this.processing = false
            if (getCurrentPages().length === 1) {
              //说明当前是第一页
              const url = `/v/shop/detail/detail?id=${this.sid}`
              this.$common.goRoutePage({ url })
            } else {
              uni.navigateBack({
                delta: 1,
              })
            }
          } else {
            this.$common.showToast(res.e)
            this.processing = false
          }
        })()
      },

      async msgSecCheck() {
        if (this.processing) {
          this.$common.showToast('请勿重复提交')
          return
        }

        const res = await this.$axios({
          url: `${process.env.VUE_APP_API_LITEAPP}/SecCheck/MsgSecCheck`,
          data: {
            MallID: this.$store.getters.mid,
            MsgContent: this.msg,
          },
        })

        this.processing = true
        if (res.m === 1) {
          this.sendComment()
        } else {
          this.processing = false
          uni.navigateBack({
            delta: 1,
          })
        }
      },

      //提交评论
      sendData() {
        if (this.$common.isNullOrEmpty(this.msg) || this.msg.length < 5) {
          this.$common.showToast('请填写至少5个字')
          return
        }

        this.msgSecCheck()
      },

      //上传图片和删除图片时判断提交按钮状态，以及留言状态
      uploadStatus(e) {
        //监听上传图片
        if (e.detail.hasOwnProperty('folderFilePaths')) {
          const Photo = e.detail.folderFilePaths.length ? e.detail.folderFilePaths.join(',') : ''
          this.Photo = Photo
        }
        //监听输入
        if (e.detail.hasOwnProperty('value')) {
          this.msg = e.detail.value
        }
      },
    },
  }
</script>
<style lang="scss" scoped>
  .comment_stage {
    padding: 32rpx 32rpx 0;
    background-color: $block-bg-white;

    textarea {
      width: 100%;
      height: 159rpx;
      margin-bottom: 32rpx;
      background-color: $block-bg-white;
      color: $level1-font-color;
      font-size: $h3-font-size;
      line-height: 22px;
      -webkit-appearance: none;
    }
  }

  .comment_stage_title {
    padding: 24rpx 32rpx 26rpx;
    color: $level2-font-color;
    font-size: $h4-font-size;
  }
</style>
