<template>
  <view>
    <mc-head :title="title"></mc-head>
    <view :style="'padding-top:' + navigationBarHeight + 'px;'">
      <view class="comment-item" v-if="categoryData.l.length > 0">
        <view :class="'art-list art-modle1 ' + (categoryData.cam == 0 ? '' : 'dis_none')">
          <view v-for="(item, index) in categoryData.l" :key="index" class="item" :data-scc="item.scc" :data-ac="item.ac" :data-id="item.ID" @tap="gotoList">
            <image :src="item.img" :class="'pic ' + (categoryData.isdt ? 'picmask' : '')"></image>
            <view class="inner" v-if="categoryData.isdt">
              <view class="tit">{{ item.t }}</view>
              <view class="des">{{ item.st }}</view>
            </view>
          </view>
        </view>
        <view :class="'comment-item-modle2 ' + (categoryData.cam == 1 ? '' : 'dis_none')">
          <view class="art-list">
            <view v-for="(item, index) in categoryData.l" :key="index" class="item" :data-scc="item.scc" :data-ac="item.ac" :data-id="item.ID" @tap="gotoList">
              <view class="inner">
                <view class="tit">{{ item.t }}</view>
                <view class="des">{{ item.st }}</view>
              </view>
              <image :src="item.img" class="pic"></image>
            </view>
          </view>
        </view>
        <view :class="'comment-item-modle3 ' + (categoryData.cam == 3 ? '' : 'dis_none')">
          <view v-for="(item, index) in categoryData.ltemp" :key="index" class="art-list2">
            <view v-for="(itemModel, mIndex) in item" :key="mIndex" class="item" :data-ac="itemModel.ac" :data-id="itemModel.ID" @tap="gotoList">
              <view class="inner">
                <view class="tit">{{ itemModel.t }}</view>
                <view class="des">{{ itemModel.st }}</view>
              </view>
              <image :src="itemModel.img" class="pic"></image>
            </view>
          </view>
        </view>
        <view :class="'comment-item-modle3 modle4 ' + (categoryData.cam == 2 ? '' : 'dis_none')">
          <view v-for="(item, index) in categoryData.ltemp" :key="index" class="art-list2">
            <view v-for="(itemModel, mIndex) in item" :key="mIndex" class="item" :data-ac="itemModel.ac" :data-id="itemModel.ID" @tap="gotoList">
              <image :src="itemModel.img" class="pic"></image>
              <view class="inner box_flex">
                <view class="tit">{{ itemModel.t }}</view>
              </view>
            </view>
          </view>
        </view>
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
        categoryData: {
          isdt: '',
          l: [],
          cam: 0,
          ltemp: [],
        },
        articleData: {
          l: [],
          c: 0,
          ltemp: [],
        },
        title: '文章分类',
        loadText: '',
        hasLoadingText: true,
        hasNoDataText: false,
        catePi: 1,
        artiPi: 1,
        ps: 20,
        over: false,
        loading: false,
        categoryOver: false,
        pid: '',
        scid: '',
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
      const pid = this.$Route.query.pid ? this.$Route.query.pid : ''
      const scid = this.$Route.query.scid ? this.$Route.query.scid : '' //let title = this.$Route.query.t;

      this.pid = pid

      if (!this.$common.isNullOrEmpty(scid)) {
        this.scid = scid
      }

      this.getData()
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
      this.getData()
    },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
      return this.shareData
    },
    methods: {
      getData() {
        const over = this.over
        const loading = this.loading
        const categoryOver = this.categoryOver

        if (over || loading) {
          return
        }

        if (!loading && !over) {
          if (!categoryOver) {
            this.getCategoryList()
          } else {
            this.getArticleList()
          }
        }
      },

      /**
       * 获取分类列表数据
       */
      async getCategoryList() {
        let over = this.over
        let loading = this.loading
        let categoryOver = this.categoryOver
        const categoryData = this.categoryData
        const pid = this.pid
        let catePi = this.catePi
        const ps = this.ps
        const postData = {}
        postData.mallid = this.mid
        postData.pid = pid
        postData.pi = catePi
        postData.ps = ps
        loading = true
        this.loadText = '加载中'
        const res = await this.$axios({
          url: 'api/content/Category/GetList',
          data: postData,
        })
        if (res.m === 1) {
          const list = res.d.l
          const length = res.d.l.length
          const cam = res.d.cam
          const isdt = res.d.isdt
          const n = res.d.n
          categoryData.cam = cam
          categoryData.isdt = isdt
          categoryData.n = n

          if (this.$common.isNullOrEmpty(categoryData.l)) {
            categoryData.l = []
          }

          for (var i in list) {
            if (cam === 0 || cam === 1) {
              list[i].img = this.$common.formatImgUrl(list[i].p, 686, 390, 1, 100, '_raw')
            } else {
              if (this.$common.isNullOrEmpty(list[i].ps)) {
                list[i].img = this.$common.formatImgUrl(list[i].p, 88, 88, 1, 100, '_raw')
              } else {
                list[i].img = this.$common.formatImgUrl(list[i].ps, 88, 88, 1, 100, '_raw')
              }
            }

            categoryData.l.push(list[i])
          }

          if (cam === 2 || cam === 3) {
            categoryData.ltemp = this.sliceArray(categoryData.l, 2)
          }

          if (length < ps) {
            categoryOver = true
          }

          loading = false

          if (categoryOver) {
            if (this.$common.isNullOrEmpty(pid)) {
              //以上为全部
              over = true

              if (categoryData.l.length == 0) {
                this.hasNoDataText = true
                this.hasLoadingText = false
              }

              this.loadText = '以上为全部'
            } else {
              this.getArticleList()
            }
          }

          catePi++
          this.categoryData = categoryData
          this.loading = loading
          this.categoryOver = categoryOver
          this.over = over
          this.catePi = catePi
          this.title = n
          this.$common.setNavigationBarTitle({
            title: n,
          })
        } else {
          uni.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
          this.getArticleList()
        }
      },

      /**
       * 获取文章列表数据
       */
      async getArticleList() {
        let over = this.over
        let loading = this.loading
        const articleData = this.articleData
        const pid = this.pid
        const scid = this.scid
        let artiPi = this.artiPi
        const ps = this.ps
        const postData = {}
        postData.mallid = this.mid
        postData.cid = pid
        postData.scid = scid
        postData.pi = artiPi
        postData.ps = ps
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

          artiPi++

          if (length < ps) {
            over = true

            if (this.categoryData.l.length === 0 && articleData.l.length === 0) {
              this.hasNoDataText = true
              this.hasLoadingText = false
            }

            this.loadText = '以上为全部'
          }

          loading = false
          this.articleData = articleData
          this.loading = loading
          this.over = over
          this.artiPi = artiPi
        } else {
          over = true

          if (this.categoryData.l.length === 0) {
            this.hasNoDataText = true
            this.hasLoadingText = false
          }

          this.loadText = '以上为全部'
        }
      },
      gotoList: function (e) {
        const scc = e.currentTarget.dataset.scc
        const ac = e.currentTarget.dataset.ac
        const id = e.currentTarget.dataset.id

        if (scc > 0) {
          const url = '/v/marketing/article/index?pid=' + id + '&t=' + this.title
          this.$common.goRoutePage({ url })
          return
        }

        if (this.$common.isNullOrEmpty(this.pid)) {
          if (scc > 0) {
            const url = '/v/marketing/article/index?pid=' + id + '&t=' + this.title
            this.$common.goRoutePage({ url })
            return
          }

          if (ac > 0) {
            const url = '/v/marketing/article/classify_index?cid=' + id + '&t=' + this.title
            this.$common.goRoutePage({ url })
            return
          }
        } else {
          if (ac > 0) {
            const url = '/v/marketing/article/classify_index?scid=' + id + '&cid=' + this.pid + '&t=' + this.title
            this.$common.goRoutePage({ url })
            return
          }
        }

        const url = '/v/marketing/article/index?pid=' + id + '&t=' + this.title
        this.$common.goRoutePage({ url })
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

      /*
       * 将一个数组分成几个同等长度的数组
       * array[分割的原数组]
       * size[每个子数组的长度]
       */
      sliceArray(array, size) {
        var result = []

        for (var x = 0; x < Math.ceil(array.length / size); x++) {
          var start = x * size
          var end = start + size
          result.push(array.slice(start, end))
        }

        return result
      },

      splitArr(array) {
        var result = new Array(2)
        result[0] = []
        result[1] = []

        for (var i in array) {
          if (i % 2 == 0) {
            result[0].push(array[i])
          } else {
            result[1].push(array[i])
          }
        }

        return result
      },

      onShareTimeline: function () {
        return {
          title: this.title,
        }
      },
    },
  }
</script>
<style lang="scss" scoped>
  page {
    background-color: $bg-gray-color;
  }
  /*分类列表*/
  .comment-item .art-list {
    background-color: $block-bg-white;
  }
  .art-list .item {
    display: block;
    position: relative;
    margin-bottom: 24rpx;
    padding: 0 $padlr_normal;
    background-color: $block-bg-white;

    .pic {
      width: 100%;
      height: 330rpx;
      border-radius: 16rpx;
    }

    .inner {
      position: absolute;
      top: 50%;
      left: 32rpx;
      right: 32rpx;
      text-align: center;
      transform: translateY(-50%);
      z-index: 10;
      color: $block-bg-white;

      .tit {
        padding-bottom: 20rpx;
        font-size: $h1-font-size;
      }

      .des {
        font-size: $h4-font-size;
      }
    }
  }

  /*第二种模式*/
  .comment-item-modle2 {
    .art-list {
      background: transparent;
    }
    .item {
      margin-bottom: 20rpx;
      padding-bottom: 20rpx;

      .inner {
        position: static;
        padding: 10px 0;
        transform: translateY(0);

        .tit {
          color: $black;
          font-size: 36rpx;
          padding-bottom: 8rpx;
        }

        .pic {
          border-radius: 16rpx;
        }

        .des {
          color: #666;
        }
      }
    }
  }

  /*第三种模式*/
  .comment-item-modle3 {
    .art-list2 {
      overflow: hidden;
      margin-bottom: 20rpx;

      .item {
        float: left;
        width: 375rpx;
        padding: 20rpx 0;
        display: flex;
        background-color: $block-bg-white;

        &:nth-child(2n):before {
          content: '';
          width: 1px;
          height: 80rpx;
          background-color: #eee;
        }

        .inner {
          display: inline-block;
          flex: 1;
          margin-left: 32rpx;

          .tit {
            font-size: $h4-font-size;
            color: $gray-500;
            max-width: 200rpx;
            margin-bottom: 10rpx;
            @extend %ellipsis;
          }

          .des {
            color: $gray-300;
          }
        }

        .pic {
          display: inline-block;
          width: 88rpx;
          height: 88rpx;
          border-radius: 16rpx;
          margin-right: 32rpx;
        }
      }
    }
  }

  /*第四种模式*/
  .modle4 .art-list2 .item {
    align-items: center;
    justify-content: center;
    position: relative;

    &:nth-child(2n):before {
      position: absolute;
      left: 0;
      top: 0;
      height: 128rpx;
    }

    .pic {
      margin-left: 32rpx;
    }

    .inner {
      margin-left: 0;
    }
  }

  /*没数据*/
  .nodatanew {
    .pic {
      display: block;
      width: 250rpx;
      height: 250rpx;
      margin: 185rpx auto 45rpx;
    }
    .text {
      color: $gray-300;
      font-size: $h4-font-size;
      text-align: center;
    }
  }

  /*内容列表*/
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
    background-color: #fff;
    padding: $padlr_normal;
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
        z-index: 1;
        .box {
          color: $block-bg-white;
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
    }
    .picmask:after {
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
        margin-top: 10rpx;
        .box {
          color: $gray-300;
          margin-right: 20rpx;
        }
        .uiconfont {
          margin-top: 20rpx;
          margin-right: 10rpx;
          vertical-align: top;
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
