<template>
  <view>
    <mc-head :title="pageTitle" homeurl="123" backdelta="1"></mc-head>
    <view class="movieDetail pagebottomS2" :style="wrapStyle">
      <view class="head clearfix">
        <view class="bgimg" style="background: url({movieData.pic}) no-repeat; background-size: 100%"></view>
        <view :class="'head-main ' + (movieData.pic ? 'hasbg' : '')">
          <image class="fl" :src="movieData.pic"></image>
          <view class="info-r fl dis_flex">
            <view class="infobox">
              <!-- <text>Captain Marve</text> -->
              <view class="name">{{ movieData.name }}</view>
              <view class="info">
                <text>{{ movieData.filmTypes }}</text>
                <text>{{ movieData.language }}/{{ movieData.moviearea }}/{{ movieData.duration }}分钟</text>
                <text>{{ movieData.publishDate }}上映</text>
              </view>
            </view>
          </view>
        </view>
      </view>
      <!-- style='{{isShowSwitch ? "":"padding-bottom:32rpx;"}}' -->
      <view class="introduce">
        <view class="content" :style="';height:' + (switchopen ? '120rpx' : isSo ? '120rpx' : '')">
          {{ movieData.intro }}
        </view>
        <view style="height: 40rpx" class="switch" @tap="switchFun"><view v-if="isShowSwitch" :class="'switchicon ' + (switchopen ? '' : 'open')" style="top: 6rpx"></view></view>
      </view>
      <view class="actors">
        <view class="tit">演职人员</view>
        <scroll-view scroll-x>
          <view class="actorsList">
            <view class="actoritem clearfix">
              <view class="left fl">导演：</view>
              <view class="right fl">{{ movieData.director }}</view>
            </view>
            <view class="actoritem clearfix">
              <view class="left fl">主演：</view>
              <view class="right fl">{{ movieData.cast }}</view>
            </view>
          </view>
        </scroll-view>
      </view>
      <view class="filmstill">
        <view class="tit">影片剧照</view>
        <scroll-view scroll-x>
          <view class="actorsList">
            <view v-for="(item, index) in movieData.imgs" :key="index" class="actoritem" @tap="preimg" :data-url="item">
              <image :src="item" mode="aspectFill"></image>
            </view>
          </view>
        </scroll-view>
      </view>
    </view>
    <view class="movieDetail" style="position: fixed !important; left: 100% !important; top: 100% !important; width: 750rpx !important">
      <view class="introduce">
        <view id="content" style="line-height: 40rpx; font-size: 28rpx">{{ movieData.intro }}</view>
      </view>
    </view>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        pageTitle: '影片详情',
        isSo: true,
        switchopen: false,
        movieData: {
          pic: '',
          name: '',
          filmTypes: '',
          duration: '',
          moviearea: '',
          language: '',
          publishDate: '',
          intro: '',
          director: '',
          cast: '',
          imgs: [],
        },
        isShowSwitch: false,
        wrapStyle: '',
        fid: '',
        cid: '',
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
    onLoad: function () {
      const { FID, CID } = this.$Route.query
      this.fid = FID || 0
      this.cid = CID || 0
      this.getFilm()
    },
    onShow: function () {},
    methods: {
      async getFilm() {
        const postData = {
          FilmID: this.fid,
          MallID: this.mid,
          CinemaID: this.cid,
        }
        const res = await this.$axios({
          url: 'api/cinema/Cinema/GetFilmDetail',
          data: postData,
        })

        if (res.m == 1) {
          this.movieData = res.d || {}
          this.getInfo()
        }
      },

      getInfo() {
        uni
          .createSelectorQuery()
          .select('#content')
          .boundingClientRect((rect) => {
            console.log('rect', rect)

            if (rect != null) {
              if (rect.height > 60) {
                this.isSo = false
                this.switchopen = true
                this.isShowSwitch = true
              } else {
                this.isSo = false
              }
            }
          })
          .exec()
      },

      switchFun: function () {
        if (!this.isShowSwitch) return
        this.switchopen = !this.switchopen
      },
      preimg: function (e) {
        uni.previewImage({
          current: e.currentTarget.dataset.url,
          // 当前显示图片的http链接
          urls: this.movieData.imgs,
        })
      },
    },
  }
</script>
<style lang="scss" scoped>
  .movieDetail {
    .head {
      position: relative;
      height: 344rpx;
      overflow: hidden;
      .bgimg {
        position: absolute;
        width: 100%;
        height: 344rpx;
        top: 0;
        left: 0;
        -webkit-filter: blur(10px);
        filter: blur(10px);
        transform: scale(1.2);
      }
      .head-main {
        background: none;
        width: 100%;
        height: 344rpx;
        position: absolute;
        top: 0;
        left: 0;
        padding: 32rpx;
        &.hasbg {
          background: rgba(0, 0, 0, 0.5);
        }
        image {
          width: 200rpx;
          height: 280rpx;
          background: #ccc;
          border: 1px solid #fff;
        }
        .info-r {
          width: 466rpx;
          margin-left: 20rpx;
          height: 280rpx;
          .infobox {
            .name {
              color: #fff;
              font-size: $h2-font-size;
              line-height: 40rpx;
              margin-bottom: 40rpx;
              text {
                display: block;
                color: #fff;
                font-size: $h5-font-size;
                margin-left: 10rpx;
              }
            }
            .info {
              color: #fff;
              font-size: $h4-font-size;
              text {
                display: block;
                color: #fff;
                line-height: 30rpx;
                font-size: $h5-font-size;
                margin-left: 10rpx;
              }
            }
          }
        }
      }
    }
    .introduce {
      padding: 32rpx 32rpx 0;
      background: #fff;
      .content {
        overflow: hidden;
        line-height: 40rpx;
        color: #444;
        font-size: 28rpx;
        // min-height: 120rpx;
      }
      .switch {
        width: 100%;
        height: 50rpx;
        text-align: center;
        line-height: 50rpx;
        position: relative;
        .switchicon {
          position: absolute;
          left: 50%;
          top: 10rpx;
          margin-right: 20rpx;
          transform: rotate(90deg);
          &.open {
            top: 20rpx;
            transform: rotate(-90deg);
          }
          &::before {
            content: '';
            display: block;
            width: 16rpx;
            height: 16rpx;
            border-top: 1rpx solid #999;
            border-right: 1rpx solid #999;
            transform: rotate(45deg);
          }
        }
      }
    }
    .actors {
      background: #fff;
      margin-top: 20rpx;
      padding: 0 20rpx;
      .tit {
        height: 70rpx;
        line-height: 70rpx;
        font-size: 32rpx;
        color: #000;
        font-weight: bold;
      }
      .actorsList {
        padding-bottom: 20rpx;
        .actoritem {
          margin-bottom: 5rpx;
          line-height: 40rpx;
          font-size: 28rpx;
          .left {
            width: 90rpx;
          }
          .right {
            width: calc(100% - 90rpx);
          }
        }
      }
    }
    .filmstill {
      background: #fff;
      margin-top: 20rpx;
      padding: 0 0 0 20rpx;
      .tit {
        height: 70rpx;
        line-height: 70rpx;
        font-size: 32rpx;
        color: #000;
        font-weight: bold;
      }
      .actorsList {
        display: flex;
        .actoritem {
          width: 338rpx;
          margin-right: 20rpx;
          text-align: center;
          padding-bottom: 20rpx;
          image {
            width: 338rpx;
            height: 190rpx;
            background: #ccc;
            margin-bottom: 10rpx;
          }
        }
      }
    }
  }
</style>
