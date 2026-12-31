<template name="longimgCCode">
  <view>
    <!-- 长图布局 -->
    <view class="long-img-main" :style="'margin-top: ' + datas.attr['margin-top']" v-if="!(leftArr.length == 0 && rightArr.length == 0)">
      <view class="left">
        <view v-for="(item, index) in leftArr" :key="index" class="list" @click="gotoPage" :data-url="item.url">
          <view class="img"><image class="_image" mode="widthFix" :src="item.p"></image></view>
          <view class="bottom">
            <view class="main-title">{{ item.t }}</view>
            <view class="subtitle" v-if="item.s">{{ item.s }}</view>
            <view class="author" v-if="item.a">{{ item.a }}</view>
            <view class="icon" v-if="(item.rc || item.lc || item.rc == 0 || item.lc == 0) && !item.iol && !item.isndb && item.vt != 2">
              <view class="icon1"
                ><image class="_image" src="https://i1.mallcoo.cn/sp_mall/63e4m855-4433-411d-9073-c2cfd348a29c.png"></image><text class="_text">{{ item.lc }}</text></view
              >
              <view class="icon2"
                ><image class="_image" src="https://i1.mallcoo.cn/sp_mall/6deemd6f-72be-4179-aa85-97f186ef818b.png"></image><text class="_text">{{ item.rc }}</text></view
              >
            </view>
          </view>
        </view>
      </view>
      <view class="right">
        <view v-for="(item, index) in rightArr" :key="index" class="list" @click="gotoPage" :data-url="item.url">
          <view class="img"><image class="_image" mode="widthFix" :src="item.p"></image></view>
          <view class="bottom">
            <view class="main-title">{{ item.t }}</view>
            <view class="subtitle" v-if="item.s">{{ item.s }}</view>
            <view class="author" v-if="item.a">{{ item.a }}</view>
            <view class="icon" v-if="(item.rc || item.lc || item.rc == 0 || item.lc == 0) && !item.iol && !item.isndb && item.vt != 2">
              <view class="icon1"
                ><image class="_image" src="https://i1.mallcoo.cn/sp_mall/63e4m855-4433-411d-9073-c2cfd348a29c.png"></image><text class="_text">{{ item.lc }}</text></view
              >
              <view class="icon2"
                ><image class="_image" src="https://i1.mallcoo.cn/sp_mall/6deemd6f-72be-4179-aa85-97f186ef818b.png"></image><text class="_text">{{ item.rc }}</text></view
              >
            </view>
          </view>
        </view>
      </view>
    </view>
    <view class="loading" v-if="datas.loading">
      <view class="_view"></view>
      <view class="_view"></view>
      <view class="_view"></view>
      <view class="_view"></view>
      <view class="_view"></view>
    </view>
    <!-- img容器 -->
    <view style="display: none">
      <image v-for="(item, index) in imgArr" :key="index" :src="item.p" :data-index="index" @load="imgLoad"></image>
    </view>
  </view>
</template>

<script>
  import { mixinTemplate } from './mixin'
  import { mapGetters } from 'vuex'
  export default {
    mixins: [mixinTemplate],
    data() {
      return {
        imgArr: [],
        leftArr: [],
        rightArr: [],
        longImgPageIndex: 1,
        loading: false,
        longImgStatus: false,
      }
    },
    computed: {
      ...mapGetters(['isReachBottom']),
    },
    watch: {
      isReachBottom: {
        handler(val) {
          const route = getCurrentPages()
          const fullPath = route[route.length - 1].$page.fullPath
          let key = 'home'
          if (fullPath.search('custom') !== -1) {
            key = 'custom'
          } else if (fullPath.search('shopping') !== -1) {
            key = 'shopping'
          } else if (fullPath.search('payvip') !== -1) {
            key = 'payvip'
          } else if (fullPath.search('user') !== -1) {
            key = 'user'
          }
          if (val[key] && !this.longImgStatus && !this.loading) {
            this.longImgPageIndex += 1
            this.getLongImgData()
          }
        },
        deep: true,
      },
    },
    created() {
      this.longImgPageIndex = 1
      this.getLongImgData()
    },
    methods: {
      async getLongImgData() {
        const postData = {
          mallid: this.$store.getters.mid,
          pi: this.longImgPageIndex,
          ps: 10,
          cid: this.datas.CategoryID,
          scid: this.datas.SubCategoryID,
        }
        this.loading = true
        const res = await this.$axios({
          url: 'api/content/article/GetList?_type=3',
          data: postData,
        })
        if (res && res.m === 1 && res.d) {
          if (!res.d.l || !res.d.l.length) return
          if (res.d.l.length == 0 || res.d.l.length < 10) {
            //没有数据了或者没有下一页了
            this.loading = false

            if (res.d.l.length == 0) {
              this.longImgStatus = true

              return
            } else {
              this.longImgStatus = true
            }
          }

          const arr = res.d.l
          arr.map((item) => {
            item.p = 'https://i1.mallcoo.cn/' + item.p.replace(/\//g, '').replace(/sp_mall/g, 'sp_mall/')
            if (item.iol) {
              item.url = item.olu
            } else {
              item.url = 'v/marketing/article/classify_detail/index?id=' + item.ID + '&t=' + item.t
            }
          })
          if (this.longImgPageIndex !== 1) {
            this.imgArr = this.imgArr.concat(arr)
          } else {
            this.imgArr = arr
          }
          this.loading = false
        } else {
          if (this.longImgPageIndex !== 1) {
            this.imgArr = this.imgArr.concat([])
          } else {
            this.imgArr = []
          }
          this.loading = false
        }
      },
      imgLoad(e) {
        var allLoad = true
        this.imgArr[e.currentTarget.dataset.index].width = e.detail.width
        this.imgArr[e.currentTarget.dataset.index].height = e.detail.height

        this.imgArr.map((item) => {
          if (!item.height) {
            allLoad = false
          }
        })

        if (allLoad) {
          this.setLongImgArr()
        }
      },
      setLongImgArr() {
        const sourceArr = [...this.imgArr]
        const leftArr = []
        const rightArr = []

        sourceArr.map((item) => {
          const leftHeight = this.getHeight(leftArr)
          const rightHeight = this.getHeight(rightArr)

          if (leftHeight > rightHeight) {
            rightArr.push(item)
          } else {
            leftArr.push(item)
          }
        })

        this.leftArr = leftArr
        this.rightArr = rightArr
      },

      getHeight(arr) {
        if (!arr.length) return 0

        var total = 0
        arr.map((item) => {
          var imgHeight = (item.height / item.width) * 331
          var titleHeight = item.t ? 28 + 12 : 0
          var subtitleHeight = item.s ? 24 + 16 : 0
          var authorHeight = item.a ? 67 : 0
          var zanHeight = (item.rc == 0 || item.lc == 0 || item.rc || item.lc) && !item.iol && !item.isndb ? 62 : 0
          total += imgHeight + titleHeight + subtitleHeight + authorHeight + zanHeight
        })
        return total
      },
    },
  }
</script>

<style lang="scss">
  //长图样式
  .long-img-main {
    padding: 0 32rpx;
    display: flex;
    justify-content: space-between;

    .left {
      width: 331rpx;
      min-height: 200rpx;
    }

    .right {
      border-radius: 12rpx;
      width: 331rpx;
      min-height: 200rpx;
    }

    .img {
      width: 100%;

      ._image {
        width: 100%;
      }
    }

    .list {
      background: #fff;
      border-radius: 12rpx;
      overflow: hidden;
      margin-bottom: 24rpx;
      box-shadow: 0 4rpx 16rpx 1rpx rgba(211, 212, 216, 0.24);
      border: 1rpx solid rgba(33, 40, 63, 0.06);
    }

    .bottom {
      padding: 24rpx;

      .main-title {
        font-size: 28rpx;
        color: $level1-font-color;
        line-height: 28rpx;
        margin-bottom: 12rpx;
        word-break: break-word;
      }

      .subtitle {
        font-size: 24rpx;
        color: $level2-font-color;
        margin-bottom: 16rpx;
        word-break: break-word;
      }

      .author {
        font-size: 20rpx;
        color: $level2-font-color;
        padding: 10rpx 12rpx;
        background: #eee;
        display: inline-block;
        word-break: break-word;
      }

      .icon {
        margin-top: 25rpx;
        font-size: 22rpx;
        color: $level2-font-color;
        display: flex;

        .icon1 {
          ._image {
            width: 24rpx;
            height: 24rpx;
          }

          ._text {
            margin-left: 6rpx;
            width: 82rpx;
            display: inline-block;
          }
        }

        .icon2 {
          ._image {
            width: 24rpx;
            height: 24rpx;
          }

          ._text {
            margin-left: 6rpx;
            display: inline-block;
            width: 82rpx;
          }
        }
      }
    }
  }

  .loading {
    width: 71rpx;
    height: 20rpx;
    margin: 0 auto;
    margin-top: 30rpx;
    margin-bottom: 30px;

    ._view {
      display: inline-block;
      width: 8rpx;
      height: 100%;
      border-radius: 6rpx;
      margin-left: 6rpx;
      background: $theme-color;
      animation: load 1s ease infinite;
    }
  }
</style>
