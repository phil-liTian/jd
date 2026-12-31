<template>
  <view class="list-area-l" v-if="dtoData.isShowShopList">
    <view class="list-h3 font16"
      >{{ dtoData.showShopTitle }}
      <view class="more font14 f_color999" v-if="dtoData.shopCount > 8" @click="goshoplist">更多<text class="righticon"></text></view>
    </view>
    <view class="malllist">
      <view v-for="(item, index) in dtoData.dtolist" :key="index" class="item" @click="gotoPage" :data-url="item.gourl">
        <view class="mallimg">
          <image :src="item.ShopLogo"></image>
        </view>
        <view class="mallname ellipsis">{{ item.ShopName }}</view>
      </view>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        dtoData: {
          isShowShopList: false,
          showShopTitle: '品牌推荐',
          dtolist: [],
          shopCount: 0,
        },
      }
    },
    mounted() {
      this.loadfuc()
    },

    methods: {
      loadfuc: function () {
        this.getdtoList()
      },
      goshoplist: function () {
        var url = 'v/shopping/shoplist?parentName=' + this.dtoData.showShopTitle
        this.$common.goRoutePage({ url: url })
      },
      async getdtoList() {
        const self = this
        var url = 'api/shopping/shop/getshowshopList?_mid=' + self.$store.getters.mid + '&ps=8'
        const res = await this.$axios({
          url: url,
        })
        if (res != null && res.d != null && res.d.ShowShopConfigModelList != null && res.d.ShowShopConfigModelList.length > 0) {
          var data = res.d
          var urlold = 'i1.mallcoo.cn/'

          for (var i = 0; i < data.ShowShopConfigModelList.length; i++) {
            var dataitem = data.ShowShopConfigModelList[i]
            dataitem.ShopName = self.$common.isNullOrEmpty(dataitem.ShopName) ? '' : dataitem.ShopName
            var gourl = 'v/shopping/productlist?cateID=""' + '&shopID=' + dataitem.ShopID

            if (self.$common.isNullOrEmpty(dataitem.ShopLogo)) {
              dataitem.ShopLogo = 'https://i1.mallcoo.cn/sp_mall/6ai5i8fb-46a9-40e1-a98d-dd551299ef86.png'
            } else {
              let url = dataitem.ShopLogo

              if (url.indexOf(urlold) !== -1) {
                url = url.substring(url.indexOf(urlold) + urlold.length)
              }

              dataitem.ShopLogo = self.$common.formatImgUrl(url, 200, 100, 0, 100, 'jpg', 1)
            }

            dataitem.gourl = gourl
          }

          var title = '品牌推荐'

          if (!self.$common.isNullOrEmpty(res.d.ShowShopTitle)) {
            title = res.d.ShowShopTitle
          }

          self.dtoData = {
            isShowShopList: data.IsShowShopList,
            showShopTitle: title,
            dtolist: data.ShowShopConfigModelList,
            shopCount: res.d.ShowShopCount,
          }
        }
      },
    },
  }
</script>

<style lang="scss" scoped>
  @import './mc-shopping-list.scss';
</style>
