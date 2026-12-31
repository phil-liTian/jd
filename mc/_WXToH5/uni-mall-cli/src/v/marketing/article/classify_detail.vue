<template>
  <view>
    <mc-head :title="detailData.t"></mc-head>
    <view :class="'art-detail ' + (!detailData.isndb && detailData.vt != 2 ? 'padb60 pagebottom190' : '')" :style="'padding-top:' + navigationBarHeight + 'px;'">
      <view class="hd">
        <image :src="detailData.p" mode="widthFix" class="pic" v-if="detailData.vt != 2"></image>
        <!-- 信息 -->
        <view class="inner">
          <view class="tit" v-if="detailData.vt != 2">{{ detailData.t }}</view>
          <view class="art-sketch" v-if="detailData.s && detailData.vt != 2">概要：{{ detailData.s }}</view>
          <view class="infor" v-if="detailData.vt != 2">
            <text class="time" v-if="!detailData.isndpt">{{ detailData.pt }}</text>
            <text class="person" v-if="detailData.a">
              <text>作者：</text>
              <text>{{ detailData.a }}</text>
            </text>
          </view>
          <view class="des">
            <mc-richtext :text="html"></mc-richtext>
          </view>
        </view>
      </view>
      <!-- 评论留言 -->
      <view class="discount_msg" v-if="detailData.ec && detailData.vt != 2 && commentListData.length > 0">
        <view class="discount_msg_h3">评论留言</view>
        <view v-for="(item, index) in commentListData" :key="index" class="comment_list">
          <view class="comment_box">
            <view class="headPortrait">
              <image class="img" :src="item.Avatar"></image>
            </view>
            <view class="comment_content">
              <view class="inner">
                <view class="userName">{{ item.NickName }}</view>
                <view class="comment_time">{{ item.cTime }}</view>
              </view>
              <view class="modalpic" v-if="item.IsSelection"></view>
              <view class="comment_info font14">{{ item.Content }}</view>
              <view class="uploadImg clearfix">
                <view v-for="(items, indexs) in item.PhotoList" :key="indexs" class="uploadimg-inner">
                  <image class="img" mode="widthFix" data-type="1" @tap="imgPreview" :data-index="index" :data-picdata="item.PhotoListBig" :src="items"></image>
                </view>
              </view>
              <view class="comment_items">
                <view class="item" :data-id="item.ID" @tap="commentLike"
                  ><view :class="item.likeClass" class="uiconfont">{{ item.LikeCount > 999 ? '999+' : item.LikeCount }}</view></view
                >
                <view class="item" :data-id="item.ID" :data-name="item.NickName" @tap="comment"><view class="uiconfont uicon-comment">回复</view></view>
              </view>
              <view class="comment_reply_list dis_flex" v-if="item.Revert && item.Revert.length > 0">
                <view class="uiconfont uicon-comment"></view>
                <view class="replay-con">
                  <view v-for="(item, revertIndex) in item.Revert" :key="revertIndex" class="bar" :data-uid="item.UserID" :data-name="item.NickName" :data-tn="item.NickName" :data-id="item.ParentID" @tap="comment"
                    ><text class="name">{{ item.NickName }}<text class="f-blue" v-if="item.ToName != ''">回复</text>{{ item.ToName != '' ? item.ToName : '' }}</text
                    >：{{ item.Content }}</view
                  >
                  <view class="f-blue showmore" :data-id="item.ID" @tap="checkMore" v-if="item.RevertCount > 2">查看更多{{ item.RevertCount - 2 }}条回复</view>
                </view>
              </view>
            </view>
          </view>
        </view>
      </view>
    </view>
    <!-- 固底菜单 -->
    <view class="shop-footer" v-if="!detailData.isndb && detailData.vt != 2" catchtouchmove="true">
      <view class="item">
        <view class="item-inner">
          <view :class="'uiconfont uicon-yidianzan ' + detailData.likeCur" @tap="like"></view>
          <text class="bill-num">{{ detailData.lc > 999 ? '999+' : detailData.lc }}</text>
        </view>
      </view>
      <view class="item" v-if="detailData.ec" @tap="comment">
        <view class="item-inner">
          <view class="uiconfont uicon-pinglun"></view>
          <text class="bill-num"></text>
        </view>
      </view>
      <view class="item">
        <view class="item-inner">
          <view class="uiconfont uicon-nosee"></view>
          <text class="bill-num">{{ detailData.rc }}</text>
        </view>
      </view>
      <view class="item">
        <mc-share btntype="1" shareType="nativeShare" :shareDataGlobal="shareData"></mc-share>
      </view>
    </view>
    <!--回复弹框-->
    <view :class="'rmask ' + (beginreply ? 'dis_block' : 'dis_none')" @tap="hidemask"></view>
    <view :class="'replypop ' + (beginreply ? 'dis_block' : 'dis_none')">
      <view class="inner dis_flex">
        <input type="text" :enableNative="false" :placeholder="placeholderTxt" class="rinpu" v-model="input" @input="bindKeyInput" />
        <view class="rbtn" @tap="msgSecCheck">发表</view>
      </view>
    </view>
  </view>
</template>

<script>
  var $mid = 0
  var $num = 2
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        _sid: '',
        //商铺id,
        detailData: {
          t: '',
          vt: 0,
          p: '',
          s: '',
          pt: '',
          isndpt: false,
          a: '',
          ec: false,
          likeCur: '',
          lc: 0,
          rc: '',
          isndb: false,
        },
        commentListData: [],
        //评论列表数据
        pi: 1,
        ps: 10,
        over: false,
        loading: false,
        isComment: false,
        //是否在写评论页写过评论判断是否刷新评论列表
        beginreply: false,
        placeholderTxt: '',
        inputValue: '',
        input: '',
        inputFocus: 'false',
        html: '',
        id: '',
        t: '',
        ispreview: '',
        pid: '',
        tn: '',
        processing: false,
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
      const id = this.$Route.query.id
      const t = this.$Route.query.t
      const ispreview = this.$Route.query.ispreview

      if (!this.$common.isNullOrEmpty(id)) {
        this.id = id
      }

      if (!this.$common.isNullOrEmpty(t)) {
        this.t = t
      }

      if (!this.$common.isNullOrEmpty(ispreview)) {
        this.ispreview = ispreview
      }

      this.getDetail()
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      let isComment = this.isComment

      if (isComment) {
        const detailData = this.detailData

        if (detailData.ec) {
          this.commentListData = []
          this.over = false
          this.loading = false
          this.pi = 1
          this.getCommentList()
        }

        isComment = false
      }

      this.isComment = isComment
    },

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
    onReachBottom: function () {
      const detailData = this.detailData

      if (detailData.ec) {
        this.getCommentList()
      }
    },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
      return this.shareData
    },
    methods: {
      getShareData(data) {
        if (!this.$common.isNullOrEmpty(data.st)) {
          this.shareData.title = data.st
        } else {
          this.shareData.title = data.t
        }
        if (!this.$common.isNullOrEmpty(data.sp)) {
          this.shareData.imageUrl = data.sp
        } else {
          this.shareData.imageUrl = data.p
        }
        // 动态设置分享数据
        this.shareData = Object.assign({}, this.shareData)
      },
      async getDetail() {
        let detailData = this.detailData
        var postData = {
          mallid: this.mid,
          id: this.id,
          ir: 0,
          ispreview: this.ispreview,
        }
        postData.ir = 1
        const res = await this.$axios({
          url: 'api/content/article/getdetail',
          data: postData,
        })
        if (res.m === 1) {
          detailData = res.d
          detailData.p = this.$common.formatImgUrl(detailData.p, 750, 480, 3, 100, '_raw')
          detailData.sp = this.$common.formatImgUrl(detailData.sp, 300, 240, 1, 100, '_raw') //封装直接赋值

          this.html = detailData.c
          //原生赋值
          //detailData.p = "http://cms-bucket.nosdn.127.net/catchpic/f/f1/f1dc63449d34365a0c69ec6ab3641c4e.jpg?imageView&thumbnail=550x0"
          //底部阅读，评论等

          if (!detailData.isndb) {
            //是否可以点赞
            var canLike = this.canLikeArticle()

            if (canLike) {
              detailData.likeCur = ''
            } else {
              detailData.likeCur = 'cur'
            } //是否可以评论

            if (detailData.ec) {
              this.getCommentList()
            }
          }
          this.detailData = detailData
          this.getShareData(this.detailData)
          this.$common.setNavigationBarTitle({
            title: detailData.t,
          })
        } else {
          uni.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        }
      },
      canLikeArticle: function () {
        return this.$common.getCookie(this.id + '_AT_' + this.getUid()) != 1
      },
      getUid: function () {
        return this.$common.getCookie('_uid') || ''
      },
      canLikeComment: function (id) {
        return this.$common.getCookie(id + '_CO_' + this.getUid()) != 1
      },
      imgPreview: function (e) {
        this.$common.imgPreview(e)
      },
      async like() {
        const detailData = this.detailData

        if (detailData.likeCur === 'cur') {
          return
        }

        var postData = {
          mallid: this.mid,
          id: this.id,
        }
        const res = await this.$axios({
          url: 'api/content/article/like',
          data: postData,
        })
        if (res.m === 1) {
          detailData.lc += 1
          detailData.likeCur = 'cur'
          this.$common.setCookie(this.id + '_AT_' + this.getUid(), 1)
          this.detailData = detailData
        } else {
          uni.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        }
      },
      checkMore: function (e) {
        const id = e.currentTarget.dataset.id
        const url = '/v/marketing/article/commentlist?aid=' + this.id + '&id=' + id
        this.$common.goRoutePage({ url })
      },
      comment: function (e) {
        const isLogin = this.$common.isLogin()

        if (!isLogin) {
          const url = this.pageUrl
          this.$common.goAuthPage({ url })
          return
        }

        const uid = e.currentTarget.dataset.uid

        if (uid === this.getUid()) {
          return
        }

        let id = e.currentTarget.dataset.id

        if (this.$common.isNullOrEmpty(id)) {
          id = 0
        }

        let tn = e.currentTarget.dataset.tn

        if (this.$common.isNullOrEmpty(tn)) {
          tn = ''
        }

        if (id === 0 && tn === '') {
          const url = '/v/marketing/article/comment?aid=' + this.id + '&id=' + id + '&tn=' + tn
          console.log(url + 'urll')
          this.$common.goRoutePage({ url })
        } else {
          const name = e.currentTarget.dataset.name
          this.placeholderTxt = '回复' + name
          this.pid = id
          this.tn = tn
          this.beginreply = true
          this.inputFocus = true
        }
      },
      bindKeyInput: function (e) {
        this.inputValue = e.detail.value
      },
      hidemask: function (e) {
        this.beginreply = false
        this.inputFocus = false
      },
      async msgSecCheck() {
        if (this.processing) {
          this.$common.showToast('请勿重复提交')
          return
        }
        const value = this.inputValue
        var postData = {
          MallID: this.mid,
          MsgContent: value,
        }
        this.processing = true
        const res = await this.$axios({
          url: `${process.env.VUE_APP_API_LITEAPP}/SecCheck/MsgSecCheck`,
          data: postData,
        })
        if (res && res.m === 1) {
          this.sendReply()
        } else {
          this.processing = false
          this.placeholderTxt = ''
          this.beginreply = false
          this.inputFocus = false
          this.input = ''
        }
      },
      async sendReply() {
        const value = this.inputValue

        if (this.$common.isNullOrEmpty(value)) {
          return
        }

        var postData = {
          mallid: this.mid,
          c: value,
          pl: [],
          aid: this.id,
          pid: this.pid,
          tn: this.tn,
        }
        const res = await this.$axios({
          url: 'api/content/comment/AddComment',
          data: postData,
        })
        if (res && res.m === 1) {
          this.processing = false
          const commentListData = this.commentListData

          for (var i in commentListData) {
            if (this.pid == commentListData[i].ID) {
              if (commentListData[i].RevertCount >= 2) {
                commentListData[i].RevertCount++
                this.commentListData = commentListData
              } else {
                this.getRevertList()
              }
            }
          }
          this.placeholderTxt = ''
          this.beginreply = false
          this.inputFocus = false
          this.input = ''
        } else {
          this.processing = false
          console.log('errorCallback = ' + JSON.stringify(res))
          uni.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        }
      },
      async getRevertList() {
        const commentListData = this.commentListData

        var postData = {
          mallid: this.mid,
          aid: this.id,
          pid: this.pid,
          pi: 1,
          ps: 10,
        }
        const res = await this.$axios({
          url: 'api/content/comment/GetRevertList',
          data: postData,
        })
        if (res.m === 1) {
          const list = res.d
          if (list && list.length > 0) {
            for (var i in commentListData) {
              if (this.pid == commentListData[i].ID) {
                commentListData[i].RevertCount++
                commentListData[i].Revert = list
              }
            }

            this.commentListData = commentListData
          }
        } else {
          uni.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        }
      },
      async getCommentList() {
        const detailData = this.detailData
        let pi = this.pi
        const ps = this.ps
        let over = this.over
        let loading = this.loading
        const commentListData = this.commentListData

        if (over || loading) {
          return
        }

        var postData = {
          mallid: this.mid,
          aid: this.id,
          pi: pi,
          ps: ps,
        }
        this.loading = true
        const res = await this.$axios({
          url: 'api/content/comment/GetCommentList',
          data: postData,
        })
        if (res.m === 1) {
          const commentList = res.d

          if (commentList && commentList.length > 0) {
            if (commentList.length < ps) {
              over = true
            }

            for (var i in commentList) {
              commentList[i].cTime = this.revertTime(commentList[i].CreateTime)
              let likeClass = 'uicon-yidianzan'

              if (this.canLikeComment(commentList[i].ID)) {
                likeClass = 'uicon-dianzan'
              }

              commentList[i].likeClass = likeClass

              if (this.$common.isNullOrEmpty(commentList[i].Avatar)) {
                commentList[i].Avatar = 'https://i1.mallcoo.cn/mc/56465fb0-7d5f-4940-bb9e-a09cb3002f0b_158x159_0_0_80.jpg'
              } else {
                if (commentList[i].Avatar.toLowerCase().indexOf('http') > -1) {
                  commentList[i].Avatar = commentList[i].Avatar.substr(commentList[i].Avatar.indexOf('//'))
                } else {
                  commentList[i].Avatar = this.$common.formatImgUrl(commentList[i].Avatar, 85, 85, 1, 100, '_raw')
                }
              }

              if (commentList[i].PhotoList != null && commentList[i].PhotoList.length > 0) {
                commentList[i].PhotoListBig = []

                for (var n in commentList[i].PhotoList) {
                  commentList[i].PhotoListBig.push(this.$common.formatImgUrl(commentList[i].PhotoList[n]))
                  commentList[i].PhotoList[n] = this.$common.formatImgUrl(commentList[i].PhotoList[n], 88, 88, 1, 100, '_raw')
                }
              }

              commentListData.push(commentList[i])
            }

            loading = false
            pi++
            this.commentListData = commentListData
            this.over = over
            this.loading = loading
            this.pi = pi
          }
        } else {
          uni.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        }
      },
      async commentLike(e) {
        const id = e.currentTarget.dataset.id
        const commentListData = this.commentListData

        for (var i in commentListData) {
          if (id == commentListData[i].ID) {
            if (commentListData[i].likeClass != 'uicon-yidianzan') {
              var postData = {
                mallid: this.mid,
                aid: this.id,
                id: id,
              }
              const res = await this.$axios({
                url: 'api/content/comment/like',
                data: postData,
              })
              if (res.m === 1) {
                commentListData[i].LikeCount += 1
                commentListData[i].likeClass = 'uicon-yidianzan'
                this.$common.setCookie(id + '_CO_' + this.getUid(), 1)
                this.commentListData = commentListData
              } else {
                uni.showToast({
                  icon: 'none',
                  duration: 2000,
                  title: res.e ? res.e : res.errMsg,
                })
              }
            }

            return
          }
        }
      },
      //回复时间
      revertTime: function (time) {
        var seconds = (new Date().getTime() - new Date(time.replace(/-/g, '/')).getTime()) / 1000

        if (seconds < 60) {
          return '刚刚'
        }

        if (seconds > 60 && seconds <= 3600) {
          return parseInt(seconds / 60) + '分钟前'
        }

        if (seconds > 3600 && seconds <= 864e2) {
          return parseInt(seconds / 3600) + '小时前'
        }

        if (seconds > 864e2 && seconds <= 2592e3) {
          return parseInt(seconds / 864e2) + '天前'
        }

        if (seconds > 2592e3 && seconds <= 31104e4) {
          return parseInt(seconds / 2592e3) + '个月前'
        }

        return 'N年前'
      },
      onShareTimeline: function () {
        this.closepal()
        var shareTitle = ''

        if (!this.$common.isNullOrEmpty(this.detailData.st)) {
          shareTitle = this.detailData.st
        } else {
          shareTitle = this.detailData.t
        }

        return {
          title: shareTitle,
        }
      },
    },
  }
</script>
<style scoped lang="scss">
  page {
    background: $white;
  }
  .art-detail {
    .hd {
      background-color: $block-bg-white;
      .pic {
        height: 480rpx;
        width: 100%;
        border-radius: 0 0 100% 100%/20%;
      }
      .inner {
        padding: 0 $padlr_normal 40rpx;
        .tit {
          font-size: $h2-font-size;
          line-height: 56rpx;
          color: $gray-500;
          word-break: break-all;
          padding: 24rpx 0;
        }
        .art-sketch {
          margin-bottom: 15px;
          padding: 9rpx 10px;
          background-color: #f8f8f8;
          border-radius: 12rpx;
          color: $gray-500;
          line-height: 40rpx;
        }
        .infor {
          font-size: $h4-font-size;
          color: $gray-300;
          line-height: 32rpx;
          margin-bottom: 20rpx;
          .time {
            margin-right: 30rpx;
          }
        }
        .des {
          line-height: 52rpx;
          color: $gray-500;
          font-size: $h4-font-size;
        }
      }
    }

    .discount_msg {
      background-color: $block-bg-white;
      margin-top: 16rpx;
      padding: 0 $padlr_normal;
      .discount_msg_h3 {
        font-size: $h3-font-size;
        color: $gray-500;
        padding: 40rpx 0 24rpx;
      }
    }
    /*评论*/
    .comment_list {
      padding: 0 0 0 108rpx;
      background-color: $block-bg-white;

      .comment_box {
        position: relative;
        padding: 34rpx 0 32rpx;
        border-bottom: 1rpx solid $border-gray-color;
        .modalpic {
          display: block;
          width: 80rpx;
          height: 80rpx;
          background: url(https://i1.mallcoo.cn/sp_mall/78u4r1cb-c479-4122-b22a-de7e339522c4.png) no-repeat;
          background-size: 80rpx auto;
          position: absolute;
          right: 0;
          top: 20rpx;
        }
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
        color: $gray-300;
        font-size: $h5-font-size;

        .Sicon-time {
          font-size: 30rpx;
          margin-right: 12rpx;
          margin-top: -1rpx;

          &::before {
            color: $theme-color;
          }
        }
      }

      .comment_info {
        padding: 24rpx 0 16rpx;
        line-height: 44rpx;
        color: $black;
        word-break: break-all;
      }
      .comment_items {
        display: flex;
        justify-content: flex-end;
        margin-bottom: 22rpx;
        .item {
          border: 1rpx #ddd solid;
          border-radius: 28rpx;
          padding: 2rpx 24rpx;
          line-height: 50rpx;
          margin-right: 16rpx;

          .uiconfont {
            font-size: 24rpx;
            &:before {
              vertical-align: top;
              color: #333;
              margin-right: 10rpx;
              font-size: $h5-font-size;
              margin-right: 10rpx;
            }
            &.uicon-yidianzan:before {
              color: $theme-color;
            }
          }
        }
      }
    }

    .uploadImg {
      margin-bottom: 10rpx;

      .uploadimg-inner {
        float: left;
        margin-right: 10rpx;
        margin-bottom: 10rpx;
        position: relative;
        width: 80rpx;
        height: 80rpx;
        border: 1rpx solid #eaeaea;
        border-radius: 12rpx;
        overflow: hidden;
      }

      .img {
        width: 100%;
        height: 100%;
        position: absolute;
        top: 0;
        left: 0;
        right: 0;
        bottom: 0;
        margin: auto;
      }
    }

    .comment_reply_list {
      background-color: #f7f7f7;
      align-items: flex-start;
      padding: 40rpx 28rpx;
      .uicon-comment:before {
        color: #333;
      }
      .replay_h5 {
        color: $theme-color;
        font-size: $h5-font-size;
        align-self: flex-start;
        margin-right: 10rpx;
        line-height: 1.4;
      }
      .f-blue {
        color: #7aacea;
      }
      .replay-con {
        margin-left: 20rpx;
        color: $gray-500;
        font-size: $h5-font-size;
        line-height: 1.4;
        word-break: break-all;
        text-align: justify;
        .bar {
          &:not(:last-child) {
            margin-bottom: 14rpx;
          }
          color: $gray-400;
          .name {
            color: #333;
          }
        }
      }
    }

    .comment_data {
      position: relative;
      padding: 34rpx 0;
      font-size: $h4-font-size;
      color: $gray-300;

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
  }
  .shop-footer {
    background-color: $block-bg-white;
    position: fixed;
    bottom: 0;
    padding: 30rpx $padlr_normal;
    padding-bottom: calc(10rpx + var(--safe-bottom));
    left: 0;
    width: 100%;
    border-top: 1rpx $border-gray-color solid;
    z-index: 3;
    display: flex;
    justify-content: space-between;
    align-items: center;
    overflow: hidden;

    .item {
      text-align: center;
      font-size: $h4-font-size;

      button {
        padding: 0;
      }

      .uiconfont::before {
        font-size: 44rpx;
        color: $gray-500;
      }

      .uiconfont.cur::before {
        color: $theme-color;
      }
    }

    .item-inner {
      position: relative;
    }

    .bill-num {
      font-size: $h4-font-size;
      color: $gray-300;
      position: absolute;
      top: -10rpx;
      left: 125%;
    }
  }
  .rmask {
    position: fixed;
    top: 0;
    bottom: 0;
    left: 0;
    right: 0;
    background: rgba(255, 255, 255, 0);
    display: none;
  }
  .replypop {
    position: fixed;
    bottom: 0;
    left: 0;
    right: 0;
    background: #fff;
    z-index: 100;
    padding: 24rpx;
    .inner {
      justify-content: space-between;
      .rinpu {
        border: 1rpx #f5f5f5 solid;
        border-radius: 10rpx;
        padding: 0 20rpx;
        width: 100%;
        line-height: 60rpx;
        height: 60rpx;
      }
      .rbtn {
        width: 100rpx;
        line-height: 60rpx;
        height: 60rpx;
        background: $btn-bg;
        color: #fff;
        text-align: center;
        border-radius: 6rpx;
        margin-left: 20rpx;
        font-size: 28rpx;
      }
    }
  }
</style>
