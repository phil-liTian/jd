<template>
  <view>
    <!-- views/integralMall/category/list.wxml -->
    <mc-head :title="parentName" backdelta="1" homeurl="123"></mc-head>
    <view class="search-inner fixedsearch" :style="isfixedsearch ? topheight : ''" v-if="isfixedsearch">
      <view class="serch-input" @tap="gotoPage" :data-url="`/v/shopping/search?shopID=${this.shopID}`">
        <text class="uiconfont uicon-glass"></text>
        <text class="tips f_color999">搜索好物、旺铺</text>
      </view>
    </view>
    <mescroll-uni ref="mescrollRef" @init="mescrollInit" :up="upOption" @up="upCallback" @down="downCallback" :top="navigationBarHeight * 2" @scroll="pageScroll">
      <!-- 搜索 -->
      <view class="search" id="searchbox">
        <view v-if="!isfixedsearch" class="search-inner">
          <view class="serch-input" @tap="gotoPage" :data-url="`/v/shopping/search?shopID=${this.shopID}`">
            <text class="uiconfont uicon-glass"></text>
            <text class="tips f_color999">搜索好物、旺铺</text>
          </view>
        </view>
      </view>
      <!-- 列表 -->
      <view class="list-area">
        <view class="malllist">
          <view v-for="(item, index) in shopList" :key="index" class="item" @tap="gotoPage" :data-url="item.pageurl">
            <view class="mallimg">
              <image :src="item.ShopLogo"></image>
            </view>
            <view class="mallname ellipsis">{{ item.ShopName }}</view>
          </view>
        </view>
      </view>
    </mescroll-uni>
  </view>
</template>

<script>
  import MescrollMixin from '@/components/mc-pull-refresh/mescroll-uni/mescroll-mixins.js'
  import MescrollUni from '@/components/mc-pull-refresh/mescroll-uni/mescroll-uni.vue'
  export default {
    mixins: [MescrollMixin],
    data() {
      return {
        upOption: {
          page: {
            size: 50,
          },
          onScroll: true,
        },
        parentID: 0,
        //分类编号
        parentName: '',
        shopList: [],
        isfixedsearch: false,
        //固定搜索头
        searchHeight: 40,
        topheight: '',
      }
    },
    components: { MescrollUni },
    props: {},
    onLoad: function () {
      const option = this.$Route.query
      this.parentName = this.$common.isNullOrEmpty(option?.parentName) ? '商户列表' : option.parentName
      this.getSearchHeight()
    },
    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
      return Object.assign({}, this.shareData, { title: this.parentName })
    },
    methods: {
      getSearchHeight() {
        const query = uni.createSelectorQuery()
        query
          .select('#searchbox')
          .boundingClientRect((res) => {
            this.searchHeight = res?.height
          })
          .exec()
      },
      pageScroll(e) {
        // #ifdef  MP-WEIXIN
        if (e.scrollTop >= this.searchHeight && !this.isfixedsearch) {
          this.isfixedsearch = true
          this.topheight = `top:${this.statusBarHeight}px`
        } else if (e.scrollTop < this.searchHeight && this.isfixedsearch) {
          this.isfixedsearch = false
          this.topheight = ''
        }
        // #endif
      },
      // 商户列表
      async getShops(page) {
        const res = await this.$axios({ url: `api/shopping/shop/getshowshopList?_mid=${this.$store.getters.mid}&pi=${page.num}&ps=${page.size}`, data: {} })
        if (res.m === 1) {
          this.mescroll.endSuccess(res?.d?.ShowShopConfigModelList?.length || 0, res?.d?.ShowShopConfigModelList?.length === page.size)
          if (page.num === 1) this.shopList = []
          const list = this.shopList
          if (res?.d?.ShowShopConfigModelList?.length) {
            res.d.ShowShopConfigModelList.forEach((dataitem, index) => {
              dataitem.ShopName = this.$common.isNullOrEmpty(dataitem.ShopName) ? '' : dataitem.ShopName
              dataitem.pageurl = `/v/shopping/productlist?parentName=${dataitem.ShopName}&shopID=${dataitem.ShopID}`
              dataitem.ShopLogo = this.$common.isNullOrEmpty(dataitem.ShopLogo)
                ? 'https://i1.mallcoo.cn/sp_mall/6ai5i8fb-46a9-40e1-a98d-dd551299ef86.png'
                : this.$common.formatImgUrl(dataitem.ShopLogo.replace('//i1.mallcoo.cn/', ''), 200, 100, 0, 100, 'jpg', 1)
              list.push(dataitem)
            })
            this.shopList = list
          }
        } else {
          uni.hideLoading()
          this.mescroll.endErr()
        }
      },
      downCallback() {
        this.mescroll.resetUpScroll()
      },
      /*上拉加载的回调: 其中page.num:当前页 从1开始, page.size:每页数据条数,默认10 */
      upCallback(page) {
        //联网加载数据
        this.getShops(page)
      },
    },
  }
</script>
<style>
  page {
    background-color: #fff;
    min-height: 100vh;
  }
</style>
<style lang="scss" scoped>
  .search {
    padding: 20rpx 32rpx;
    background: #fff;
    font-size: 28rpx;
    color: #999;
    height: 100rpx;
  }
  .search-inner {
    padding: 20rpx 0;
    position: relative;
    z-index: 2001;
    .serch-input {
      display: flex;
      align-items: center;
      justify-content: center;
      border-radius: 64rpx;
      background: #eee;
      height: 60rpx;
      transition: all 0.15s;
      .uiconfont {
        font-size: 24rpx;
        color: #999;
        text-align: center;
      }
    }
    &.fixedsearch {
      position: fixed;
      padding: 7px 0;
      left: 200rpx;
      right: 200rpx;
      .uiconfont {
        font-size: 12px;
      }
      .serch-input {
        width: 320rpx;
        margin: 0 auto;
        height: 30px;
      }
    }
  }
  //列表
  .malllist {
    display: flex;
    flex-wrap: wrap;
    margin-top: 20px;
    .item {
      width: 25%;
      text-align: center;
      .mallimg {
        border: 1rpx $border-gray-color solid;
        width: 120rpx;
        height: 120rpx;
        margin: 0 auto;
        border-radius: 14rpx;
        overflow: hidden;
        image {
          width: 116rpx;
          height: 116rpx;
        }
      }
      .mallname {
        font-size: 20rpx;
        margin: 16rpx 0 32rpx;
      }
    }
  }
</style>
