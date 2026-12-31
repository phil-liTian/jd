<template>
  <view>
    <mc-head :title="parentName" backdelta="1" homeurl="123"></mc-head>
    <mescroll-uni class="categorylist" :style="wrapStyle" ref="mescrollRef" @init="mescrollInit" :up="upOption" @up="upCallback" @down="downCallback" :top="navigationBarHeight + 'px'">
      <!-- 排序 -->
      <view class="sortmodule" v-if="shopList.length > 0 && searchType != 1">
        <view class="sortBox">
          <block v-for="(sortItem, idx) in sortArr" :key="idx">
            <view :class="'item ' + (currentSort == idx && !sortItem.status ? 'sort' : '') + ' ' + (currentSort == idx ? 'active' : '')" :data-current="idx" @tap="checksort">
              {{ sortItem.name }}
              <text></text>
            </view>
          </block>
        </view>
      </view>
      <!-- 商品列表 -->
      <view class="list-area" v-if="searchType != 1">
        <view class="list-type1">
          <!-- list-type1 矩阵模式 -->
          <view v-for="(item, index) in shopList" :key="index" :class="'shop-item ' + (item.StoreCount == 0 ? 'disabled' : '')">
            <view @tap="gotoPage" :data-url="item.pageurl">
              <view :class="'shop-img ' + (item.showExtantLabel ? 'extanttips' : '')" :style="'background: ' + (item.img ? 'url(' + item.img + ') no-repeat center / 100% 100%' : ';')">
                <view class="soldout">已售罄</view>
                <view v-if="!!item.goodsLable" class="goodslable">
                  <image class="goodslabelimage" :src="item.goodsLable" mode="aspectFit"></image>
                </view>
              </view>
              <view class="shop-inner">
                <view class="tit font14">{{ item.Name }}</view>
                <view class="integral font15">
                  <text class="cleft">
                    <text v-if="item.Bonus > 0"
                      >{{ item.Bonus }}<text class="font12">{{ jifen }}</text></text
                    >
                    <text class="money" v-if="item.Price > 0 && item.Bonus > 0">+{{ item.Price }}<text class="font12">元</text></text>
                    <text class="money" v-if="item.Price >= 0 && item.Bonus <= 0">{{ item.Price }}<text class="font12">元</text></text>
                  </text>
                </view>
                <view class="freetags" v-if="item.PromotionTypeList != null"
                  ><text v-for="(promotionItem, index2) in item.PromotionTypeList" :key="index2" class="tag">{{ promotionItem.PromotionName }}</text></view
                >
              </view>
            </view>
          </view>
        </view>
      </view>
      <!-- 商户列表 -->
      <view class="list-area" v-if="searchType == 1">
        <view class="malllist">
          <view v-for="(item, index) in shopList" :key="index" class="item" @tap="gotoPage" :data-url="item.pageurl">
            <view class="mallimg">
              <image :src="item.img"></image>
            </view>
            <view class="mallname">{{ item.ShopName }}</view>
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
        parentName: '',
        sortArr: [
          {
            id: 0,
            name: '默认',
          },
          {
            id: 1,
            name: '最新',
          },
          {
            id: 2,
            name: '积分',
          },
          {
            id: 3,
            name: '销量',
          },
        ],
        currentSort: 0,
        sorttype: 1,
        shopList: [],
        txtInput: '',
        searchType: 0,
        //0表示搜索的具体商品，1 表示搜索的商户名称
        shopID: 0,
        sortItem: {
          status: [],
        },
        jifen: '',
        upOption: {
          empty: {
            tip: '暂无商品。。。', // 提示
          },
        },
      }
    },

    components: { MescrollUni },
    props: {},
    onLoad: function () {
      const options = this.$Route.query
      const searchType = this.$common.isNullOrEmpty(options.searchType) ? 0 : options.searchType
      const shopid = this.$common.isNullOrEmpty(options.shopID) ? 0 : options.shopID
      this.txtInput = options.txtInput
      this.searchType = searchType
      this.shopID = shopid
      this.jifen = this.$store.getters.ext.jifen
      if (searchType == 1) {
        this.upOption.empty.tip = '暂无商户'
        this.parentName = '商户列表'
      } else {
        this.upOption.empty.tip = '暂无商品'
        this.parentName = '商品列表'
      }
      if (!this.$common.isNullOrEmpty(this.parentName)) {
        this.$common.setNavigationBarTitle({
          title: this.parentName,
        })
      }
    },
    methods: {
      async getDataList(page) {
        let url = `api/shopping/Product/GetList?_mid=${this.$store.getters.mid}&pi=${page.num}&ps=${page.size}&pNameLike=${this.txtInput}&categoryId=0&typeId=${this.sorttype}&_sid=${this.shopID}`
        if (this.searchType == 1) {
          url = `api/shopping/shop/getshowshopList?_mid=${this.$store.getters.mid}&pi=${page.num}&ps=${page.size}&shopName=${this.txtInput}&categoryId=0`
        }
        const res = await this.$axios({ url, data: {} })
        if (res.m === 1) {
          uni.hideLoading()
          if (this.searchType == 1) {
            this.mescroll.endSuccess(res?.d?.ShowShopConfigModelList?.length || 0, res?.d?.ShowShopConfigModelList?.length === page.size)
            if (page.num === 1) this.shopList = []
            const list = this.shopList
            res.d.ShowShopConfigModelList?.forEach((dataitem, index) => {
              dataitem.ShopName = this.$common.isNullOrEmpty(dataitem.ShopName) ? '' : dataitem.ShopName
              dataitem.pageurl = `/v/shopping/productlist?parentName=${dataitem.ShopName}&shopID=${dataitem.ShopID}`
              dataitem.ShopLogo = this.$common.isNullOrEmpty(dataitem.ShopLogo)
                ? 'https://i1.mallcoo.cn/sp_mall/6ai5i8fb-46a9-40e1-a98d-dd551299ef86.png'
                : this.$common.formatImgUrl(dataitem.ShopLogo.replace('//i1.mallcoo.cn/', ''), 200, 100, 0, 100, 'jpg', 1)
              list.push(dataitem)
            })
            this.shopList = list
          } else {
            this.mescroll.endSuccess(res?.d?.ProducList?.length || 0, res?.d?.ProducList?.length === page.size)
            if (page.num === 1) {
              this.shopList = []
            }
            const list = this.shopList
            const goodsIds = []
            res.d.ProducList?.forEach((data) => {
              goodsIds.push(data.ID)
              data.ProductId = data.ID
              data.pageurl = `/v/shopping/detail/detail?id=${data.ID}&sid=${data.ShopID}`
              data.img = this.$common.formatImgUrl(data.PhotoDefault.replace('//i1.mallcoo.cn/', ''), 165 * 2, 165 * 2, 0, 100, 'png')
              list.push(data)
            })
            this.$common
              .handleOrignalData(
                {
                  goodsMark: 'imageLabal',
                  goodsIds: goodsIds,
                  dataType: '',
                },
                res.d.ProducList
              )
              .then((res1) => {
                this.shopList = list
              })
          }
        } else {
          uni.hideLoading()
          this.mescroll.endErr()
        }
      },
      sorttypeFun: function (item) {
        let sorttype = 1
        if (item.status) {
          switch (item.id) {
            case 1:
              sorttype = 102
              break
            case 2:
              sorttype = 302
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
              sorttype = 301
              break
            case 3:
              sorttype = 401
              break
          }
        }
        return sorttype
      },
      // 排序
      checksort: function (event) {
        let sortType = 1 //1默认全部
        const cur = event.currentTarget.dataset.current
        this.sortArr.forEach((item, index) => {
          if (item.id == cur) {
            if (item.status) {
              item.status = false
            } else {
              item.status = true
            }
            sortType = this.sorttypeFun(item)
          }
        })
        this.currentSort = cur
        this.sorttype = sortType
        this.mescroll.resetUpScroll()
      },
      downCallback() {
        this.mescroll.resetUpScroll()
      },
      /*上拉加载的回调: 其中page.num:当前页 从1开始, page.size:每页数据条数,默认10 */
      upCallback(page) {
        //联网加载数据
        this.getDataList(page)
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
  //排序
  .sortmodule {
    position: relative;

    .sortBox {
      overflow: hidden;
      margin: 20rpx 15rpx;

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
        &:first-child {
          text {
            display: none;
          }
        }
        text {
          position: absolute;
          top: 24rpx;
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
            top: 14rpx;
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
            top: 26rpx;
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
            margin-top: 10rpx;
            display: -webkit-box;
            -webkit-line-clamp: 2;
            line-clamp: 2;
            -webkit-box-orient: vertical;
            text-overflow: ellipsis;
            overflow: hidden;
            height: 64rpx;
            margin-bottom: 5rpx;
            word-break: break-all;
          }

          .integral {
            color: $theme-color;
            font-weight: bold;

            .cleft {
              margin-right: 12rpx;
              font-weight: bold;
              .font12 {
                display: inline-block;
                line-height: 36rpx;
                vertical-align: top;
              }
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
        opacity: 0.2;
      }
      .soldout {
        display: block !important;
      }
    }
  }
  .font15 {
    font-size: 30rpx;
  }
  //列表
  .malllist {
    display: flex;
    flex-wrap: wrap;
    .item {
      width: 25%;
      text-align: center;
      .mallimg {
        border: 1rpx $border-gray-color solid;
        width: 120rpx;
        height: 120rpx;
        margin: 0 auto;
        image {
          width: 120rpx;
          height: 120rpx;
          border-radius: 14rpx;
        }
      }
      .mallname {
        font-size: 20rpx;
        margin: 16rpx 0 32rpx;
      }
    }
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
