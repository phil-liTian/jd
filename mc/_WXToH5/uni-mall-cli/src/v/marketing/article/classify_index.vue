<template>
  <view>
    <mc-head :title="articleData.c.t"></mc-head>
    <view class="classifylist" :style="'padding-top:' + navigationBarHeight + 'px;'">
      <!-- 头部 -->
      <view class="headtop" v-if="articleData.l.length > 0">
        <image :src="articleData.c.p" mode="widthFix" class="pic"></image>
        <view class="tit">{{ articleData.c.t }}</view>
        <view class="des" v-if="articleData.c.st">{{ articleData.c.st }}</view>
      </view>
      <view class="artconlist" v-if="articleData.l.length > 0">
        <!-- 第一种模式 -->
        <view :class="'art-item art-modle-a1 ' + (articleData.c.com == 0 ? '' : 'dis_none')">
          <view v-for="(item, index) in articleData.l" :key="index" class="citem" @tap="gotoDetail" :data-id="item.ID" :data-olu="item.olu" :data-iol="item.iol">
            <image :src="item.img" mode="widthFix" class="pic"></image>
            <view class="inner">
              <view class="tit">{{ item.t }}</view>
              <view class="des">{{ item.s }}</view>
            </view>
            <view class="art-status" v-if="!item.isndb && item.vt != 2 && !item.iol">
              <view class="box">
                <text class="uiconfont uicon-dianzan"></text>
                <text>
                  <text>{{ item.lc > 999 ? '999' : item.lc }}</text>
                  <text v-if="item.lc > 999">+</text>
                </text>
              </view>
              <view class="box">
                <text class="uiconfont uicon-nosee"></text>
                <text>
                  <text>{{ item.rc }}</text>
                </text>
              </view>
            </view>
          </view>
        </view>
        <!-- 第二种模式 -->
        <view :class="'art-item art-modle2 ' + (articleData.c.com == 2 ? '' : 'dis_none')">
          <view v-for="(item, index) in articleData.l" :key="index" class="citem" @tap="gotoDetail" :data-id="item.ID" :data-olu="item.olu" :data-iol="item.iol">
            <image :src="item.img" class="pic"></image>
            <view class="inner">
              <view class="tit">{{ item.t }}</view>
              <view class="des">{{ item.s }}</view>
              <view class="art-status" v-if="!item.isndb && item.vt != 2 && !item.iol">
                <view class="box">
                  <text class="uiconfont uicon-dianzan"></text>
                  <text>
                    <text>{{ item.lc > 999 ? '999' : item.lc }}</text>
                    <text v-if="item.lc > 999">+</text>
                  </text>
                </view>
                <view class="box">
                  <text class="uiconfont uicon-nosee"></text>
                  <text>
                    <text>{{ item.rc }}</text>
                  </text>
                </view>
              </view>
            </view>
          </view>
        </view>
        <!-- 第三种模式 -->
        <view :class="'art-item-modle3 ' + (articleData.c.com == 3 ? '' : 'dis_none')">
          <view v-for="(itemModel, index) in articleData.ltemp" :key="index" class="citem" @tap="gotoDetail" :data-id="itemModel.ID" :data-olu="itemModel.olu" :data-iol="itemModel.iol">
            <view class="cbar">
              <view class="pic">
                <image :src="itemModel.img" mode="widthFix" class="pic"></image>
              </view>
              <view class="inner">
                <view class="tit">{{ itemModel.t }}</view>
                <view class="art-status" v-if="!itemModel.isndb && itemModel.vt != 2 && !itemModel.iol">
                  <view class="box">
                    <text class="uiconfont uicon-dianzan"></text>
                    <text>
                      <text>{{ itemModel.lc > 999 ? '999' : itemModel.lc }}</text>
                      <text v-if="itemModel.lc > 999">+</text>
                    </text>
                  </view>
                  <view class="box">
                    <text class="uiconfont uicon-nosee"></text>
                    <text>
                      <text>{{ itemModel.rc }}</text>
                    </text>
                  </view>
                </view>
              </view>
            </view>
          </view>
        </view>

        <!-- 第四种模式 -->
        <view :class="'art-item art-item-modle4 ' + (articleData.c.com == 1 ? '' : 'dis_none')">
          <view v-for="(item, index) in articleData.l" :key="index" href class="citem" @tap="gotoDetail" :data-id="item.ID" :data-olu="item.olu" :data-iol="item.iol">
            <image :src="item.img" mode="widthFix" class="pic"></image>
            <view class="inner">
              <view class="tit font18">{{ item.t }}</view>
              <view class="des font14">{{ item.s }}</view>
              <view class="art-status" v-if="!item.isndb && item.vt != 2 && !item.iol">
                <view class="box">
                  <text class="uiconfont uicon-dianzan"></text>
                  <text>
                    <text>{{ item.lc > 999 ? '999' : item.lc }}</text>
                    <text v-if="item.lc > 999">+</text>
                  </text>
                </view>
                <view class="box">
                  <text class="uiconfont uicon-nosee"></text>
                  <text>
                    <text>{{ item.rc }}</text>
                  </text>
                </view>
              </view>
            </view>
          </view>
        </view>
      </view>
      <view v-if="hasLoadingText" class="loadnew">{{ loadText }}</view>
      <!-- 无数据时 -->
      <view class="nodatanew" v-if="hasNoDataText">
        <image src="https://i1.mallcoo.cn/sp_mall/79u7ld73-1b2d-4fda-907c-fbce0a34d41c.png" class="pic" mode="widthFix"></image>
        <view class="text">空空如也哦...</view>
      </view>
    </view>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        pi: 1,
        ps: 20,
        over: false,
        loading: false,
        hasLoadingText: true,
        hasNoDataText: false,
        articleData: {
          c: '',
          l: [],
          ltemp: [],
        },
        loadText: '',
        cid: '',
        scid: '',
        showArt: '',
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
      const cid = this.$Route.query.cid

      if (!this.$common.isNullOrEmpty(cid)) {
        this.cid = cid
      }

      const scid = this.$Route.query.scid

      if (!this.$common.isNullOrEmpty(scid)) {
        this.scid = scid
      }

      const showArt = this.$Route.query.showart

      if (!this.$common.isNullOrEmpty(showArt)) {
        this.showArt = showArt
      }

      this.getArticleList()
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
    onReachBottom: function () {
      this.getArticleList()
    },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
      return this.shareData
    },
    methods: {
      /**
       * 获取文章列表数据
       */
      async getArticleList() {
        let over = this.over
        let loading = this.loading

        if (over || loading) {
          return
        }
        const articleData = this.articleData
        const cid = this.cid
        const scid = this.scid
        let pi = this.pi
        const ps = this.ps
        const showArt = this.showArt
        const postData = {}
        postData.mallid = this.mid
        postData.cid = cid
        postData.scid = scid
        postData.pi = pi
        postData.ps = ps
        postData.showArt = showArt
        loading = true
        this.loadText = '加载中'
        const res = await this.$axios({
          url: 'api/content/article/GetList',
          data: postData,
        })
        if (res.m === 1) {
          const list = res.d.l
          const length = res.d.l.length
          const c = res.d.c

          if (this.$common.isNullOrEmpty(articleData.l)) {
            articleData.l = []
          }
          articleData.c = c
          articleData.c.p = this.$common.formatImgUrl(articleData.c.p, 750, 300, 1, 100, '_raw')

          for (var i in list) {
            if (c.com === 0 || c.com === 1) {
              list[i].img = this.$common.formatImgUrl(list[i].p, 684, 364, 1, 100, '_raw')
            } else if (c.com === 2) {
              if (this.$common.isNullOrEmpty(list[i].ps)) {
                list[i].img = this.$common.formatImgUrl(list[i].p, 150, 150, 1, 100, '_raw')
              } else {
                list[i].img = this.$common.formatImgUrl(list[i].ps, 150, 150, 1, 100, '_raw')
              }
            } else if (c.com === 3) {
              if (this.$common.isNullOrEmpty(list[i].pm)) {
                list[i].img = this.$common.formatImgUrl(list[i].p, 330, 205, 1, 100, '_raw')
              } else {
                list[i].img = this.$common.formatImgUrl(list[i].pm, 330, 205, 1, 100, '_raw')
              }
            }

            articleData.l.push(list[i])
          }

          if (c.com === 3) {
            articleData.ltemp = articleData.l
          }

          if (length < ps) {
            over = true

            if (articleData.l.length === 0 && pi === 1) {
              this.hasNoDataText = true
              this.hasLoadingText = false
            }
            this.loadText = '以上为全部'
          }

          pi++
          loading = false
          this.articleData = articleData
          this.loading = loading
          this.over = over
          this.pi = pi
          this.$common.setNavigationBarTitle({
            title: articleData.c.t,
          })
          // 动态设置分享数据
          this.shareData = Object.assign({}, this.shareData, {
            title: this.articleData.c.t,
          })
        } else {
          uni.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        }
      },

      splitArr(array) {
        var result = new Array(2)
        result[0] = []
        result[1] = []

        for (var i in array) {
          if (i % 2 === 0) {
            result[0].push(array[i])
          } else {
            result[1].push(array[i])
          }
        }

        return result
      },

      gotoDetail: function (e) {
        const id = e.currentTarget.dataset.id
        const olu = e.currentTarget.dataset.olu
        const iol = e.currentTarget.dataset.iol
        let url

        if (iol) {
          url = olu
        } else {
          url = '/v/marketing/article/classify_detail?id=' + id + '&t=' + this.title
        }

        this.$common.goRoutePage({ url })
      },
      onShareTimeline: function () {
        return {
          title: this.articleData.c.t,
        }
      },
    },
  }
</script>
<style lang="scss" scoped>
  [class^='uicon-'] {
    font-family: 'uiconfont' !important;
    speak: none;
    font-style: normal;
    font-weight: normal;
    font-variant: normal;
    text-transform: none;
    line-height: 1;
    display: inline-block;
    vertical-align: middle;
    -webkit-font-smoothing: antialiased;
    -moz-osx-font-smoothing: grayscale;
  }
  .classifylist {
    .headtop {
      position: relative;
      text-align: center;
      .pic {
        height: 300rpx;
        width: 100%;
        border-radius: 0 0 100% 100%/50%;
      }
      .tit {
        padding: 15px 0 10px;
        font-size: 48rpx;
        color: $gray-500;
      }
      .des {
        padding-bottom: 24px;
        font-size: $h4-font-size;
        color: $gray-400;
      }
    }
  }
  /*第一种模式*/
  // .artconlist{padding:0 $padlr_normal;}
  .art-item {
    padding: $padlr_normal;
    background-color: #fff;

    .citem {
      position: relative;
      margin-bottom: 24rpx;

      .pic {
        display: block;
        width: 100%;
        height: 366rpx;
        border-radius: 16rpx;
      }

      .inner {
        position: absolute;
        bottom: 0;
        width: 100%;
        z-index: 1;
        padding: 0 28rpx 28rpx;

        .tit {
          font-size: $h3-font-size;
          color: $block-bg-white;
        }
        .des {
          margin-top: 20rpx;
        }
        .tit,
        .des {
          width: 80%;
          color: $block-bg-white;
          @extend %ellipsis;
        }
      }
      .art-status {
        position: absolute;
        bottom: 6rpx;
        right: 32rpx;
        padding: 10px 0 10px 0;
        .box {
          color: $block-bg-white;
          display: flex;
          align-items: center;
          .uiconfont {
            display: inline-block;
            vertical-align: bottom;
          }
          .uiconfont:before {
            margin-right: 10rpx;
          }
        }
      }
    }
  }
  .art-modle1 {
    .pic {
      position: relative;
      &:after {
        content: '';
        position: absolute;
        top: 0;
        right: 0;
        left: 0;
        width: 686rpx;
        height: 366rpx;
        background: rgba(0, 0, 0, 0.5);
        display: block;
      }
    }
  }
  .art-modle-a1 {
    .inner {
      background-image: -webkit-linear-gradient(to top, rgba(0, 0, 0, 0) 0%, rgba(0, 0, 0, 0.8) 100%);
      border-radius: 0 0 16rpx 16rpx;
      padding-top: 50rpx !important;
    }
  }

  /*第二种模式*/
  .art-modle2 {
    background-color: transparent;
    margin: 0 -$padlr_normal;
    .citem {
      background-color: $block-bg-white;
      padding: 32rpx 0;
      display: flex;
      align-items: center;
      .pic {
        width: 168rpx;
        height: 168rpx;
        border-radius: 16rpx;
        margin-left: 32rpx;
      }
      .inner {
        position: static;
        background-color: #fff;
        background-image: none;
        flex: 1;
        min-width: 0;
        padding-bottom: 0;
        .tit {
          color: $gray-500;
        }
        .des {
          color: $gray-300;
        }
        .art-status {
          position: static;
          padding: 10rpx 0 0;
          .box {
            display: inline-block;
            color: $gray-300;
            margin-right: 20rpx;
            .uiconfont:before {
              margin-right: 10rpx;
            }
          }
        }
      }
    }
  }

  /*第三种模式*/
  .art-item-modle3 {
    padding: 32rpx 32rpx 10rpx;
    background-color: #fff;
    margin-bottom: 20rpx;
    display: flex;
    justify-content: space-between;
    flex-wrap: wrap;
    flex-direction: row;
    .citem {
      width: 48%;
      .cbar {
        margin-bottom: 20rpx;
      }
      .pic {
        width: 100%;
        border-radius: 16rpx;
      }
      .inner {
        .tit {
          width: 100%;
          @extend %ellipsis;
          font-size: $h4-font-size;
          color: $gray-500;
          padding-top: 20rpx;
        }
      }
      &:nth-child(2n-1) {
        margin-right: 4%;
      }
      .art-status {
        display: flex;
        .box {
          color: $gray-300;
          margin-right: 20rpx;
        }
        .uiconfont {
          margin-top: 20rpx;
          margin-right: 10rpx;
        }
        .uiconfont:before {
          font-size: 20rpx;
          vertical-align: top;
        }
      }
    }
  }

  /*第四种模式*/
  .art-item-modle4 {
    .citem .inner {
      position: relative;
      margin: 28rpx 0;
      padding-left: 0;
      .tit {
        color: $gray-500;
      }
      .des {
        color: $gray-300;
      }
      .art-status {
        bottom: inherit;
        top: -36rpx;
        right: 0;
        .uiconfont:before {
          font-size: $h5-font-size;
        }
        .box {
          color: $gray-300;
        }
      }
    }
  }
</style>
