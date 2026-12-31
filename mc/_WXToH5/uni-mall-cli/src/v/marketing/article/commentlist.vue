<template>
  <view>
    <mc-head title="评论详情"></mc-head>
    <view class="art-detail" :style="'padding-top:' + navigationBarHeight + 'px;'">
      <!-- 评论留言 -->
      <view class="comment_list">
        <view class="comment_box">
          <view class="headPortrait">
            <image class="img" :src="detailData.Avatar"></image>
          </view>
          <view class="comment_content">
            <view class="inner">
              <view class="userName">{{ detailData.NickName }}</view>
              <view class="comment_time">{{ detailData.cTime }}</view>
            </view>
            <view class="comment_info font14">{{ detailData.Content }}</view>
            <view class="uploadImg clearfix">
              <view v-for="(item, index) in detailData.PhotoList" :key="index" class="uploadimg-inner">
                <image class="img" mode="widthFix" data-type="1" @tap="imgPreview" :data-index="index" :data-picdata="detailData.PhotoListBig" :src="item"></image>
              </view>
            </view>
            <view class="comment_items">
              <view class="item" :data-id="detailData.ID" @tap="commentLike">
                <text class="uiconfont" :class="detailData.likeClass">{{ detailData.LikeCount > 999 ? '999+' : detailData.LikeCount }}</text></view
              >
              <view class="item" :data-id="detailData.ID" :data-name="detailData.NickName" @tap="comment"> <text class="uiconfont uicon-comment">回复</text></view>
            </view>
            <view class="comment_reply_list dis_flex" v-if="revertList && revertList.length > 0">
              <view class="uiconfont uicon-comment"></view>
              <view class="replay-con">
                <view v-for="(item, index) in revertList" :key="index" class="bar" :data-tn="item.NickName" :data-name="item.NickName" :data-uid="item.UserID" :data-id="item.ParentID" @tap="comment">
                  <text class="name">{{ item.NickName }}<text class="f-blue" v-if="item.ToName != ''">回复</text>{{ item.ToName != '' ? item.ToName : '' }}</text
                  >：{{ item.Content }}</view
                >
              </view>
            </view>
          </view>
        </view>
      </view>
    </view>
    <!--回复弹框-->
    <view :class="'rmask ' + (beginreply ? 'dis_block' : 'dis_none')" @tap="hidemask"></view>
    <view :class="'replypop ' + (beginreply ? 'dis_block' : 'dis_none')">
      <view class="inner dis_flex">
        <input type="text" :enableNative="false" :placeholder="placeholderTxt" class="rinpu" v-model="input" @input="bindKeyInput" :focus="inputFocus" />
        <view class="rbtn" @tap="sendReply">发表</view>
      </view>
    </view>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        commentDetail: {},
        revertList: [],
        pi: 1,
        ps: 30,
        over: false,
        loading: false,
        isComment: false,
        //是否在写评论页写过评论判断是否刷新评论列表
        beginreply: false,
        placeholderTxt: '',
        inputValue: '',
        input: '',
        inputFocus: 'false',
        detailData: {
          Avatar: '',
          NickName: '',
          cTime: '',
          Content: '',
          PhotoListBig: '',
          PhotoList: [],
          likeClass: '',
          LikeCount: 0,
          ID: '',
        },
        aid: '',
        id: '',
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
      const aid = this.$Route.query.aid
      const id = this.$Route.query.id
      this.aid = aid
      this.id = id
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
      const isComment = this.isComment

      if (isComment) {
        this.revertList = []
        this.pi = 1
        this.over = false
        this.loading = false
        this.isComment = false
        this.getRevertList()
      }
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
      this.getRevertList()
    },
    methods: {
      async getDetail() {
        let detailData = this.detailData
        var postData = {
          mallid: this.mid,
          id: this.id,
          aid: this.aid,
        }
        const res = await this.$axios({
          url: 'api/content/comment/GetCommentDetail',
          data: postData,
        })
        if (res.m === 1) {
          detailData = res.d

          if (this.$common.isNullOrEmpty(detailData.Avatar)) {
            detailData.Avatar = 'https://i1.mallcoo.cn/mc/56465fb0-7d5f-4940-bb9e-a09cb3002f0b_158x159_0_0_80.jpg'
          } else {
            if (detailData.Avatar.indexOf('http') > -1) {
              detailData.Avatar = detailData.Avatar.substr(detailData.Avatar.indexOf('//'))
            } else {
              detailData.Avatar = this.$common.formatImgUrl(detailData.Avatar, 85, 85, 1, 100, '_raw')
            }
          }

          if (detailData.PhotoList != null && detailData.PhotoList.length > 0) {
            detailData.PhotoListBig = []

            for (var i in detailData.PhotoList) {
              detailData.PhotoListBig.push(this.$common.formatImgUrl(detailData.PhotoList[i]))
              detailData.PhotoList[i] = this.$common.formatImgUrl(detailData.PhotoList[i], 88, 88, 1, 100, '_raw')
            }
          }

          detailData.cTime = this.revertTime(detailData.CreateTime)
          let likeClass = 'uicon-yidianzan'

          if (this.canLikeComment(detailData.ID)) {
            likeClass = 'uicon-dianzan'
          }

          detailData.likeClass = likeClass

          this.detailData = detailData
          //加载回复

          this.getRevertList()
        } else {
          uni.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        }
      },
      imgPreview: function (e) {
        this.$common.imgPreview(e)
      },
      async getRevertList() {
        let pi = this.pi
        let ps = this.ps
        let over = this.over
        let loading = this.loading
        let revertList = this.revertList

        if (over || loading) {
          return
        }

        var postData = {
          mallid: this.mid,
          aid: this.aid,
          pid: this.id,
          pi: pi,
          ps: ps,
        }
        this.loading = true
        const res = await this.$axios({
          url: 'api/content/comment/GetRevertList',
          data: postData,
        })
        if (res.m === 1) {
          this.processing = false
          const list = res.d

          if (list && list.length > 0) {
            if (list.length < ps) {
              over = true
            }

            if (pi == 1) {
              revertList = []
            }

            for (var i in list) {
              revertList.push(list[i])
            }

            loading = false
            pi++

            this.revertList = revertList
            this.over = over
            this.loading = loading
            this.pi = pi
          }
        } else {
          this.processing = false
          uni.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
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
      canLikeComment: function (id) {
        return this.$common.getCookie(id + '_CO_' + this.getUid()) != 1
      },
      async commentLike(e) {
        const isLogin = this.$common.isLogin()

        if (!isLogin) {
          const url = this.pageUrl
          this.$common.goAuthPage({ url })
          return
        }

        const id = e.currentTarget.dataset.id
        const detailData = this.detailData

        if (detailData.likeClass != 'uicon-yidianzan') {
          var postData = {
            mallid: this.mid,
            aid: this.aid,
            id: id,
          }
          const res = await this.$axios({
            url: 'api/content/comment/like',
            data: postData,
          })
          if (res.m === 1) {
            detailData.LikeCount += 1
            detailData.likeClass = 'uicon-yidianzan'
            this.$common.setCookie(id + '_CO_' + this.getUid(), 1)

            this.detailData = detailData
          } else {
            uni.showToast({
              icon: 'none',
              duration: 2000,
              title: res.e ? res.e : res.errMsg,
            })
          }
        }
      },
      getUid: function () {
        return this.$store.getters.uid || ''
      },
      comment: function (e) {
        const isLogin = this.$common.isLogin()

        if (!isLogin) {
          const url = this.pageUrl
          this.$common.goAuthPage({ url })
          return
        }

        const uid = e.currentTarget.dataset.uid

        if (uid == this.getUid()) {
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

        const name = e.currentTarget.dataset.name
        this.placeholderTxt = '回复' + name
        this.pid = id
        this.tn = tn
        this.beginreply = true
        this.inputFocus = true
      },
      bindKeyInput: function (e) {
        this.inputValue = e.detail.value
      },
      hidemask: function (e) {
        this.beginreply = false
        this.inputFocus = false
      },
      async sendReply() {
        if (this.processing) {
          this.$common.showToast('请勿重复提交')
          return
        }
        const value = this.inputValue

        if (this.$common.isNullOrEmpty(value)) {
          return
        }

        var postData = {
          mallid: this.mid,
          c: value,
          pl: [],
          aid: this.aid,
          pid: this.pid,
          tn: this.tn,
        }
        this.processing = true
        const res = await this.$axios({
          url: 'api/content/comment/AddComment',
          data: postData,
        })
        if (res.m === 1) {
          this.placeholderTxt = ''
          this.beginreply = false
          this.inputFocus = false
          this.input = ''
          this.pi = 1
          this.over = false
          this.loading = false
          this.getRevertList()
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
    },
  }
</script>
<style lang="scss" scoped>
  page {
    background-color: $block-bg-white;
  }
  /*评论*/
  .art-detail {
    padding: $padlr_normal;
    background-color: $block-bg-white;
  }
  .comment_list {
    padding: 0 0 0 108rpx;
    background-color: $block-bg-white;

    .comment_box {
      position: relative;
      padding: 34rpx 0 32rpx;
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
            font-size: 24rpx;
            margin-right: 10rpx;
          }
        }
        .uicon-yidianzan:before {
          color: $theme-color;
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
