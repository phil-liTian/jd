<template>
  <view>
    <mc-head :title="pageTitle"></mc-head>
    <view class="wrap padb60" :style="wrapStyle">
      <view class="comment_stage_title">评论留言</view>
      <view class="comment_stage">
        <textarea placeholder-class="place-holder" :enableNative="false" placeholder="说说您的心声吧~" id="context" :value="msg" @input="uploadStatus"></textarea>
        <mc-uploadImg v-if="showImg" id="uploadImgComponet" imgCount="5" @uploadevent="uploadStatus"></mc-uploadImg>
      </view>

      <view class="fixb_btn">
        <button :class="msg || Photo.length > 0 ? 'btn2' : 'disabled'" @tap="sendData">提交评论</button>
        <!--灰掉加disabled-->
      </view>
    </view>
  </view>
</template>

<script>
  // views/comment/add/add.js
  var $SiteDomain_API = ''
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        msg: '',
        _sid: '',
        pageTitle: '写评论',
        Photo: [],
        showImg: true,
        processing: false,
        id: '',
        aid: '',
        tn: '',
        isComment: false,
      }
    },

    components: {},
    props: {},
    computed: {
      ...mapGetters(['mid', 'domain', 'ext']),
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      $SiteDomain_API = 'api/content/' // home api
      const id = this.$Route.query.id
      const aid = this.$Route.query.aid
      const tn = this.$Route.query.tn
      let showImg = true

      if (id != 0 || tn != '') {
        showImg = false
      }

      this.id = id
      this.aid = aid
      this.tn = tn
      this.showImg = showImg
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {},
    methods: {
      //提交评论
      async sendComment() {
        var postData = {
          mallid: this.mid,
          c: this.msg,
          pl: this.Photo,
          aid: this.aid,
          pid: this.id,
          tn: this.tn,
        }
        const res = await this.$axios({
          url: $SiteDomain_API + 'comment/AddComment',
          data: postData,
        })
        if (res.m === 1) {
          this.processing = false
          const pages = getCurrentPages()
          const prevPage = pages[pages.length - 2] //上一个页面
          prevPage.$vm.isComment = true
          uni.navigateBack({
            delta: 1,
          })
        } else {
          this.processing = false
          uni.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        }
      },
      async msgSecCheck() {
        if (this.processing) {
          this.$common.showToast('请勿重复提交')
          return
        }

        var postData = {
          MallID: this.mid,
          MsgContent: this.msg,
        }
        this.processing = true
        const res = await this.$axios({
          url: `${process.env.VUE_APP_API_LITEAPP}/SecCheck/MsgSecCheck`,
          data: postData,
        })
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
      sendData: function () {
        const msg = this.msg

        if (this.$common.isNullOrEmpty(msg) || msg.length < 5) {
          this.$common.showToast('请填写至少5个字')
          return
        }

        if (this.Photo.length) {
          this.msgSecCheck()
        } else {
          if (this.$common.isNullOrEmpty(msg)) {
            return
          }

          this.msgSecCheck()
        }
      },
      //上传图片和删除图片时判断提交按钮状态，以及留言状态
      uploadStatus: function (e) {
        if (e.detail.hasOwnProperty('folderFilePaths')) {
          this.Photo = e.detail.folderFilePaths
        }

        if (e.detail.hasOwnProperty('value')) {
          this.msg = e.detail.value
        }
      },
    },
  }
</script>
<style scoped lang="scss">
  /* 写评论 */
  .comment_stage {
    padding: 32rpx 32rpx 0;
    background-color: $block-bg-white;

    textarea {
      width: 100%;
      height: 159rpx;
      margin-bottom: 32rpx;
      background-color: $block-bg-white;
      color: $gray-500;
      font-size: $h3-font-size;
      line-height: 22px;
      -webkit-appearance: none;
    }
  }

  .comment_stage_title {
    padding: 24rpx 32rpx 26rpx;
    color: $gray-300;
    font-size: $h4-font-size;
  }
</style>
