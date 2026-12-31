<template>
  <view>
    <!-- views/integralMall/category/list.wxml -->
    <mc-head title="享库存" backdelta="1" homeurl="123"></mc-head>
    <view class="categorylist" :style="wrapStyle">
      <view class="search-inner fixedsearch" :style="isfixedsearch ? topheight : ''" v-if="isfixedsearch">
        <view class="serch-input" @tap="bindlinkto">
          <text class="uiconfont uicon-glass"></text>
          <text class="tips f_color999">搜索好物、旺铺</text>
        </view>
      </view>
      <mescroll-uni ref="mescrollRef" @init="mescrollInit" :up="upOption" @up="upCallback" @down="downCallback" :top="navigationBarHeight + 'px'" @scroll="pageScroll">
        <!-- 搜索 -->
        <view class="search" id="searchbox">
          <view v-if="!isfixedsearch" class="search-inner">
            <view class="serch-input" @tap="bindlinkto">
              <text class="uiconfont uicon-glass"></text>
              <text class="tips f_color999">搜索好物、旺铺</text>
            </view>
          </view>
        </view>
        <view :class="'tabsort ' + (isFixed ? 'sortFixed' : '')" :style="top ? 'top:' + sheight + 'px;' : ''" id="tabsort">
          <!-- 排序 -->
          <view class="sortmodule">
            <view class="sortBox">
              <block v-for="(sortItem, idx) in sortArr" :key="idx">
                <view :class="'item ' + (currentSort == idx && !sortItem.status ? 'sort' : '') + ' ' + (currentSort == idx ? 'active' : '')" :data-current="idx" @tap="checksort">
                  <view>{{ sortItem.name }}</view>
                  <text v-if="idx != 0"></text>
                  <view :class="'trangle ' + (currentSort == idx ? 'activet' : '')" v-if="idx == 0"></view>
                </view>
              </block>
            </view>
          </view>
        </view>
        <!-- 列表 -->
        <view class="list-area">
          <view class="list-type1">
            <!-- list-type1 矩阵模式 -->
            <view v-for="(item, index) in shopList" :key="index" :class="'shop-item ' + (item.StoreCount == 0 ? 'disabled' : '')">
              <view @tap="tapProxy" data-tap="gotoPage" data-eventarg="DSClickProduct" data-iconname="item.Name" :data-url="item.url">
                <view :class="'shop-img ' + (item.showExtantLabel ? 'extanttips' : '')" :style="'background: ' + (item.img ? 'url(' + item.img + ') no-repeat center / 100% 100%' : ';')">
                  <view class="soldout">已售罄</view>
                  <view v-if="!!item.goodsLable" class="goodslable">
                    <image class="goodslabelimage" :src="item.goodsLable" mode="aspectFit"></image>
                  </view>
                </view>
                <view class="shop-inner">
                  <view class="tit font14">{{ item.Name }}</view>
                  <view class="integral font15">
                    <view class="cleft">
                      <text v-if="item.Bonus > 0"
                        >{{ item.Bonus }}<text class="font12">{{ jifen }}</text></text
                      >
                      <text class="money" v-if="item.Price > 0 && item.Bonus > 0">+{{ item.Price }}<text class="font12">元</text></text>
                      <text class="money" v-if="item.Price >= 0 && item.Bonus <= 0">{{ item.Price }}<text class="font12">元</text></text>
                    </view>
                    <view class="oldprice" v-if="item.MarketPrice > 0 && item.MarketPrice > item.Price"> {{ item.MarketPrice }}元</view>
                  </view>
                  <view class="freetags" v-if="item.PromotionTypeList != null"
                    ><text v-for="(promotionItem, index2) in item.PromotionTypeList" :key="index2" class="tag">{{ promotionItem.PromotionName }}</text></view
                  >
                </view>
              </view>
            </view>
          </view>
        </view>
      </mescroll-uni>
      <mc-letters ref="mcletters" id="mcletters" :isShowPop="showLocationPage" @cancleLoacationCallback="cancleLoacationCallback" @loacationCallback="locationCallback"></mc-letters>
    </view>
  </view>
</template>

<script>
  import mcLetters from './components/mc-letters/mc-letters'
  import MescrollMixin from '@/components/mc-pull-refresh/mescroll-uni/mescroll-mixins.js'
  import MescrollUni from '@/components/mc-pull-refresh/mescroll-uni/mescroll-uni.vue'
  export default {
    mixins: [MescrollMixin],
    data() {
      return {
        sortArr: [
          {
            id: 0,
            name: '北京市',
          },
          {
            id: 1,
            name: '最新',
            flag: 0,
            status: true,
            dstatus: true,
          },
          {
            id: 2,
            name: '价格',
            flag: 0,
            status: true,
            dstatus: true,
          },
          {
            id: 3,
            name: '销量',
            flag: 0,
            status: false,
            dstatus: false,
          },
        ],
        currentSort: 0,
        sorttype: 1,
        shopList: [],
        top: 48,
        sheight: '',
        isFixed: false,
        isfixedsearch: false,
        //固定搜索头
        searchHeight: 0,
        refids: [],
        //满减的id数组
        locationObj: {
          Prce: '北京',
          City: '北京市',
          Area: '',
          PrceId: 110000,
          CityId: 110100,
          AreaId: '',
        },
        showLocationPage: false,
        sortItem: {
          status: [],
        },
        jifen: '',
        parentName: '',
        topheight: '',
        canclename: '',
        upOption: { onScroll: true },
      }
    },

    components: { MescrollUni, mcLetters },
    props: {},
    onLoad: function () {
      const options = this.$Route.query
      if (!this.$common.isNullOrEmpty(options.refids)) {
        this.refids = JSON.parse(options.refids)
      }
      this.jifen = this.$store.getters.ext.jifen
    },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
      return {
        title: '享库存',
        path: this.$Route.fullPath,
      }
    },
    methods: {
      downCallback() {
        this.mescroll.resetUpScroll()
      },
      /*上拉加载的回调: 其中page.num:当前页 从1开始, page.size:每页数据条数,默认10 */
      upCallback(page) {
        //联网加载数据
        this.getShops(page)
      },
      cancleLoacationCallback() {
        this.showLocationPage = false
      },
      locationCallback(e) {
        let catelocationStr = ''
        if (e.detail?.all) {
          catelocationStr = '全部城市'
        } else {
          catelocationStr = `${this.$common.isNullOrEmpty(e.detail.Area) ? '' : e.detail.Area}${e.detail.City}${e.detail.Prce}`
        }
        catelocationStr = catelocationStr.length > 3 ? `${catelocationStr.substring(0, 3)}...` : catelocationStr
        this.locationObj = e.detail
        this.sortArr[0].name = catelocationStr
        this.showLocationPage = false
        this.loadfun()
        this.mescroll.resetUpScroll()
      },
      //搜索
      bindlinkto() {
        this.$common.goRoutePage({ url: `/v/shopping/search?shipID=${this.shopID}` })
      },
      loadfun() {
        this.getTopHeight()
        this.getSearchHeight()
      },
      //获取tab菜单距离头部高度
      getTopHeight() {
        const query = uni.createSelectorQuery()
        query
          .select('#tabsort')
          .boundingClientRect((res) => {
            this.top = res?.top
          })
          .exec()
      },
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
        const topheight = 'top:' + this.statusBarHeight + 'px'
        const barheight = this.statusBarHeight + 44
        if (e.scrollTop > this.top - barheight && !this.isFixed) {
          this.isFixed = true
          this.sheight = barheight
        } else if (e.scrollTop <= this.top - barheight && this.isFixed) {
          this.isFixed = false
          this.sheight = ''
        }
        if (e.scrollTop >= this.searchHeight && !this.isfixedsearch) {
          this.isfixedsearch = true
          this.topheight = topheight
        } else if (e.scrollTop < this.searchHeight && this.isfixedsearch) {
          this.isfixedsearch = false
          this.topheight = ''
        }
        // #endif
      },
      // 商品列表
      async getShops(page) {
        const postData = {
          MallId: this.$store.getters.mid,
          SortType: this.sorttype,
          PageIndex: page.num,
          PageSize: page.size,
          refids: this.refids,
          PrceId: this.locationObj.PrceId,
          CityId: this.locationObj.CityId,
          AreaId: this.locationObj.AreaId,
        }
        if (this.refids?.length > 0) {
          postData.includeCommon = false //是否包含公共商品库
        }
        const res = await this.$axios({ url: `api/shopping/product/xkcun/getlist?_mid=${this.$store.getters.mid}`, data: postData })
        if (res.m === 1) {
          this.mescroll.endSuccess(res?.d?.length || 0, res?.d?.length === page.size)
          if (page.num === 1) this.shopList = []
          const list = this.shopList
          const goodsIds = []
          res.d.forEach((data, index) => {
            goodsIds.push(data.ID)
            data.ProductId = data.ID
            if (!this.$common.isNullOrEmpty(data.PhotoDefault)) {
              data.img = this.$common.formatImgUrl(data.PhotoDefault.replace('//i1.mallcoo.cn/', ''), 165 * 2, 165 * 2, 1, 80, 'jpg')
            }
            data.url = `/v/shopping/detail/detail?id=${data.ID}&sid=${data.ShopID}`
            list.push(data)
          })
          this.$common
            .handleOrignalData(
              {
                goodsMark: 'imageLabal',
                goodsIds: goodsIds,
                dataType: '',
              },
              res.d
            )
            .then((res) => {
              this.shopList = list
            })
        } else {
          uni.hideLoading()
          uni.showToast({
            icon: 'none',
            image: 'https://i1.mallcoo.cn/sp_mall/6dgdyf6c-fc18-4ec2-a2af-4dfdfc463cac.png',
            title: '加载超时',
          })
          this.mescroll.endErr()
        }
      },
      sorttypeFun: function (item) {
        let sorttype = 1
        if (item.status) {
          //status= true 为升序否则为降序
          switch (item.id) {
            case 1:
              sorttype = 102
              break
            case 2:
              sorttype = 202
              break
            case 3:
              sorttype = 402
              break
          }
        } else {
          switch (item.id) {
            case 1:
              sorttype = 101
              break
            case 2:
              sorttype = 201
              break
            case 3:
              sorttype = 401
              break
          }
        }
        return sorttype
      },
      preventTouchMove: function () {},
      // 排序
      checksort: function (event) {
        let sortType = 1 //1默认全部
        const cur = event.currentTarget.dataset.current
        this.sortArr.forEach((item, index) => {
          if (item.id == cur) {
            if (item.flag == 0) {
              item.status = item.dstatus
            } else {
              item.status = !item.status
            }
            item.flag = item.flag + 1
            sortType = this.sorttypeFun(item)
          } else {
            item.flag = 0
          }
        })
        if (cur == 0) {
          this.showLocationPage = true
          this.currentSort = cur
          this.sorttype = sortType
          this.$refs.mcletters.handlelocationF({ ...this.locationObj, sortClick: true })
        } else {
          this.currentSort = cur
          this.sorttype = sortType
          this.mescroll.resetUpScroll()
        }
      },
      onShareTimeline: function () {
        return {
          title: '享库存',
        }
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
  @import './asset/common.scss';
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
  .tabsort {
    &.sortFixed {
      position: fixed;
      z-index: 11;
    }
  }
  //排序
  .sortmodule {
    height: 96rpx;
    background: #fff;

    border-top: 1rpx solid $bg-gray-color;

    .sortBox {
      position: relative;
      overflow: hidden;
      margin: 0 15rpx;
      background: #fff;
      .item {
        float: left;
        width: 152rpx;
        height: 56rpx;
        background: $bg-gray-color;
        border-radius: 28rpx;
        margin: 20rpx 14rpx;
        color: #444;
        text-align: center;
        line-height: 56rpx;
        display: flex;
        align-items: center;
        justify-content: center;
        .trangle {
          width: 0;
          height: 0;
          border-right: 6rpx solid transparent;
          border-left: 6rpx solid transparent;
          border-top: 8rpx solid #aaa;
          margin: 5rpx 0 0 5rpx;
          &.activet {
            border-top: 8rpx solid $theme-color;
          }
        }
        &:first-child {
          text {
            display: none;
          }
        }
        text {
          position: relative;
          &::before {
            display: inline-block;
            content: '';
            width: 0;
            height: 0;
            border-left: 6rpx solid transparent;
            border-right: 6rpx solid transparent;
            border-bottom: 8rpx solid #aaa;
            margin-left: 10rpx;
            position: absolute;
            left: 0;
            top: -9rpx;
          }
          &::after {
            display: inline-block;
            content: '';
            width: 0;
            height: 0;
            border-left: 6rpx solid transparent;
            border-right: 6rpx solid transparent;
            border-top: 8rpx solid #aaa;
            margin-left: 10rpx;
            position: absolute;
            left: 0;
            top: 3rpx;
          }
        }
        &.active {
          background: rgba(254, 242, 223, 0.8);
          color: $theme-color;
          text {
            &::before {
              border-bottom: 8rpx solid $theme-color;
            }
            &::after {
              border-top: 8rpx solid rgba(250, 167, 34, 0.4);
            }
          }
          &.sort {
            text {
              &::before {
                border-bottom: 8rpx solid rgba(250, 167, 34, 0.4);
              }
              &::after {
                border-top: 8rpx solid $theme-color;
              }
            }
          }
        }
      }
    }
  }
  //列表
  .list-area {
    margin-top: 20rpx;
    background: #fff;
    padding: 0 32rpx;

    .list-h3 {
      color: #000;
      line-height: 40rpx;
      padding: 20rpx 0;

      text {
        float: right;
      }
    }

    .list-type1 {
      overflow: hidden;

      .shop-item {
        width: 330rpx;
        float: left;
        margin-bottom: 40rpx;

        &:nth-of-type(odd) {
          margin-right: 26rpx;
        }

        .shop-img {
          width: 330rpx;
          height: 330rpx;
          border-radius: 16rpx;
          display: flex;
          align-items: center;
          justify-content: center;
          position: relative;
        }
        &.disabled .shop-img:before {
          content: '';
          position: absolute;
          top: 0;
          background: rgba(255, 255, 255, 0.5);
          display: block;
          width: 100%;
          height: 100%;
          z-index: 1;
        }

        .shop-inner {
          .tit {
            color: $gray-500;
            display: -webkit-box;
            -webkit-line-clamp: 2;
            line-clamp: 2;
            -webkit-box-orient: vertical;
            text-overflow: ellipsis;
            overflow: hidden;
            height: 64rpx;
            margin-top: 10rpx;
            margin-bottom: 5rpx;
          }

          .integral {
            color: $theme-color;

            .cleft {
              margin-right: 12rpx;
              font-weight: bold;
              .font12 {
                display: inline-block;
                line-height: 36rpx;
                vertical-align: middle;
              }
            }
            .money {
              display: inline-block;
              margin-right: 6rpx;
            }
          }
          .oldprice {
            text-decoration: line-through;
            color: #b4b4b4;
            display: inline-block;
            font-size: 24rpx;
          }
        }
      }
    }

    .list-type2 {
      margin-top: 20rpx;

      .shop-item {
        margin-bottom: 30rpx;
        padding-bottom: 30rpx;
        overflow: hidden;
        border-bottom: 1rpx solid $bg-gray-color;

        .shop-img {
          float: left;
          width: 180rpx;
          height: 180rpx;
          border-radius: 16rpx;
          background: $bg-gray-color;
          display: flex;
          align-items: center;
          justify-content: center;
          position: relative;
        }
        &.disabled .shop-img:before {
          content: '';
          position: absolute;
          top: 0;
          background: rgba(255, 255, 255, 0.5);
          display: block;
          width: 100%;
          height: 100%;
          z-index: 1;
        }

        .shop-inner {
          float: left;
          width: 460rpx;
          height: 180rpx;
          margin-left: 32rpx;
          display: flex;
          align-items: center;

          .tit {
            color: $gray-500;
            line-height: 34rpx;
          }

          .integral {
            color: $theme-color;
            margin-top: 10rpx;

            text {
              margin-left: 6rpx;
            }

            .money {
              display: inline-block;
            }
          }
        }
      }
    }
    .soldout {
      background: rgba(0, 0, 0, 0.5);
      border-radius: 32px;
      width: 144rpx;
      line-height: 64rpx;
      text-align: center;
      color: #fff;
      position: absolute;
      left: 50%;
      top: 50%;
      transform: translate(-50%, -50%);
      display: none;
      z-index: 1;
    }
    .disabled {
      .shop-img image {
        opacity: 0.5;
      }
      .soldout {
        display: block !important;
      }
    }
  }
  .font15 {
    font-size: 30rpx;
  }
  .freetags {
    margin-top: 8rpx;
    .tag {
      color: #f76a49;
      border-radius: 4rpx;
      font-weight: bold;
      text-align: center;
      padding: 3rpx 5rpx 2rpx;
      display: inline-block;
      margin-right: 8rpx;
      font-size: 20rpx;
      position: relative;
      vertical-align: middle;
      line-height: 22rpx;
      &:before {
        border: 1rpx solid #f76a49;
        content: '';
        position: absolute;
        top: 0;
        left: 0;
        width: 200%;
        height: 200%;
        transform: scale(0.5);
        transform-origin: 0 0;
        box-sizing: border-box;
        border-radius: 16rpx;
      }
    }
  }
</style>
