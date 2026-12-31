<template>
  <view>
    <mc-head v-if="basicInfo.hiddenHispanel" title="商户列表"></mc-head>
    <mc-head v-if="!basicInfo.hiddenHispanel" title="商户列表" :showHome="false" :showBack="!basicInfo.hiddenHispanel"
      backdelta="-1" @goBack="showShopWrap"></mc-head>
    <view :style="'position:' + (isshownav ? 'fixed' : 'static') + ';width:100%'">
      <view ontouchstart class="dz_shop_list" :style="wrapStyle">
        <view class="wrap shopwrap" v-if="!basicInfo.hiddenShopWrap">
          <!--潮牌&推荐位-->
          <view id="topheadId" :catchtouchmove="true" disable-scroll="true">
            <!-- 潮牌推荐 -->
            <view v-if="hotitemObj.IsBranWallEnable" id="hotobj">
              <mc-shop-hotbrand :hotitemsData="hotitemObj"></mc-shop-hotbrand>
            </view>
            <!-- 推荐位 -->
            <view v-if="recommendData.Photo" id="adpic">
              <mc-featured :linkUrl="recommendData.ResUrl" :customStyle="'padding: 20rpx 32rpx 0;'"
                :imgUrl="recommendData.Photo" @load="getFeaturedHeight"></mc-featured>
            </view>
          </view>

          <!-- 搜索菜单 -->
          <view id="searchbarId">
            <searchbar :basicInfo="basicInfo" :NavtopHeight="navtopHeight" @searchange="searchange"
              @getbasicInfo="getbasicInfo" @getshownav="getshownav" />
          </view>

          <!-- 列表模式 -->
          <shoplist v-if="searchdata" :shopListDisplayType="shopListDisplayType" :searchdata="searchdata"
            ref="shoplistref" />
        </view>

        <!-- 搜索历史记录页 -->
        <history :basicInfo="basicInfo" />
      </view>
    </view>
  </view>
</template>

<script>
import mcShopHotbrand from '../components/mc-shop-hotbrand/mc-shop-hotbrand'
import searchbar from './components/searchbar.vue'
import shoplist from './components/shoplist.vue'
import history from './components/history.vue'

export default {
  data() {
    return {
      shopListDisplayType: 0, //列表展现形式

      basicInfo: {
        hiddenShopWrap: false, //是否隐藏内容主体
        hiddenHispanel: true, //是否隐藏搜索
        focus: false, //搜索框是否获取焦点
      },

      recommendData: {}, //推荐位图片
      hotitemObj: {}, //潮牌推荐
      // index: 0,
      searchdata: null,
      hiddenMask: '',
      options: {},
      isshownav: false,
      resHeight: {
        rHeight1: 0,
        rHeight2: 0,
        rHeight3: 0,
      },
    }
  },

  components: { mcShopHotbrand, searchbar, shoplist, history },
  props: {},
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.options = this.$Route.query
    //设置默认街区
    if (this.options.cid) {
      this.searchdata = {
        categoryID: this.options.cid,
      }
    }

    //设置默认搜索值
    if (this.options.bid) {
      if (this.searchdata) {
        this.searchdata.blockID = this.options.bid
      } else {
        this.searchdata = {
          blockID: this.options.bid,
        }
      }
    }

    //获取推荐位数据
    if (this.options.key) {
      const key = decodeURIComponent(this.options.key)
      if (this.searchdata) {
        this.searchdata.key = key
      } else {
        this.searchdata = {
          key: key,
        }
      }
    }

    this.watchHeight()
    this.getRecommend()
    this.getHotData()
  },
  //关闭窗口,重置数据
  onHide: function () { },
  onShow: function () { },
  computed: {
    navtopHeight() {
      const { rHeight1, rHeight2, rHeight3 } = this.resHeight
      return rHeight1 + rHeight2 + rHeight3
    },
  },
  methods: {
    async getFeaturedHeight() {
      const res = await this.$common.queryElementInfoSync('#adpic')
      if (res != null) {
        this.resHeight.rHeight2 = res.height
      }
    },
    watchHeight() {
      setTimeout(async () => {
        const res = await this.$common.queryElementInfoSync('#searchbarId')
        if (res != null) {
          this.resHeight.rHeight3 = res.height
        }
      }, 100)
    },
    //获取商场推荐位
    async getRecommend() {
      const res = await this.$axios({
        url: 'api/content/Recommend/GetRecommendEn',
        data: {
          Data: this.$common.encryptJson({
            MallID: this.$store.getters.mid,
            ModuleID: 1,
            RefID: '',
            SubModuleID: 12,
            photoWidth: 750,
            photoHeight: 200,
          })
        },
      })
      if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
        const imgUrl = this.$common.formatImgUrl(res.d.Photo, 750, 200, 1, 100, '_raw')
        res.d.Photo = imgUrl

        if (this.$common.isNullOrEmpty(res.d.ResUrl)) {
          res.d.ResUrl = ''
        }
        this.recommendData = res.d
      }
    },

    //获取潮牌推荐&排序数据
    async getHotData() {
      const res = await this.$axios({
        url: 'api/home/MallConfig/GetByMallID',
        data: {
          MallID: this.$store.getters.mid,
        },
      })
      if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
        //潮牌推荐数据
        const { ShopConfigExt } = res.d
        if (ShopConfigExt.IsBranWallEnable) {
          if (ShopConfigExt.BranWallPhoto) {
            ShopConfigExt.BranWallPhoto = this.$common.formatImgUrl(ShopConfigExt.BranWallPhoto)
          } else {
            ShopConfigExt.BranWallPhoto = 'https://i1.mallcoo.cn/sp_mall/64gae204-4a1f-438c-b9cf-764df583c2ed.png'
          }
          if (ShopConfigExt.RecommendShopList == null) ShopConfigExt.RecommendShopList = []
          ShopConfigExt.RecommendShopList = ShopConfigExt.RecommendShopList.map((item) => {
            return {
              Photo: this.$common.formatImgUrl(item.Photo, 160, 160, 2),
              Name: item.Name,
              Url: `/v/shop/detail/detail?id=${item.ID}`,
            }
          })
          this.hotitemObj = ShopConfigExt
        }
        this.shopListDisplayType = ShopConfigExt.ShopListDisplayType

        this.$nextTick(async () => {
          const res = await this.$common.queryElementInfoSync('#hotobj')
          if (res != null) {
            this.resHeight.rHeight1 = res.height
          }
        })
      }
    },
    /**
     * 显示主体内容
     */
    showShopWrap() {
      this.basicInfo.hiddenShopWrap = false
      this.basicInfo.hiddenHispanel = true
    },

    //筛选菜单筛选出的值传给父组件
    searchange(data) {
      // 保留从URL参数获取的所有值
      const urlParams = {}
      if (this.searchdata) {
        if (this.searchdata.categoryID) urlParams.categoryID = this.searchdata.categoryID
        if (this.searchdata.blockID) urlParams.blockID = this.searchdata.blockID
        if (this.searchdata.key) urlParams.key = this.searchdata.key
      }
      
      this.searchdata = data
      
      // 将URL参数值重新设置回去
      Object.assign(this.searchdata, urlParams)

      setTimeout(() => {
        this.$refs.shoplistref.getData()
      }, 300)
    },

    getshownav(data) {
      this.hiddenMask = data
      //解决搜索菜单弹框滚动时整个页面滚动的问题
      if (!this.hiddenMask) {
        this.isshownav = true
      } else {
        this.isshownav = false
      }
    },
    //把baseInfo传到父组件
    getbasicInfo(data) {
      this.basicInfo = data
    },
  },
  onReachBottom() {
    this.$refs['shoplistref'].loadMore()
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
#topheadId {
  position: relative;
  z-index: 100;
}

.shopwrap {
  position: relative;
}
</style>
