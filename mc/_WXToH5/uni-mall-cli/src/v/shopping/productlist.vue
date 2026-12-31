<template>
  <view>
    <mc-head :title="parentName" backdelta="1" homeurl="123"></mc-head>
    <view class="search-inner fixedsearch" :style="isfixedsearch ? topheight : ''" v-if="isfixedsearch">
      <view class="serch-input" @click="bindlinkto">
        <text class="uiconfont uicon-glass"></text>
        <text class="tips f_color999">搜索好物、旺铺</text>
      </view>
    </view>
    <mescroll-uni class="categorylist" ref="mescrollRef" @init="mescrollInit" :up="upOption" @up="upCallback" @down="downCallback" :top="navigationBarHeight + 'px'" @scroll="pageScroll">
      <!-- 搜索 -->
      <view class="search" id="searchbox">
        <view v-if="!isfixedsearch" class="search-inner">
          <view class="serch-input" @click="bindlinkto">
            <text class="uiconfont uicon-glass"></text>
            <text class="tips f_color999">搜索好物、旺铺</text>
          </view>
        </view>
      </view>
      <!--商户介绍-->
      <view class="cateshop dis_flex" v-if="shopID > 0 && !!shopDetail">
        <view class="cateimg" :data-url="shopDetail.detailUrl" @click="gotoPage">
          <image :src="shopDetail.Logo"></image>
        </view>
        <view class="catecon">
          <view class="tit ellipsis" :data-url="shopDetail.detailUrl" @click="gotoPage">{{ shopDetail.Name }}</view>
          <view class="floor">{{ shopDetail.floor }}</view>
          <view class="tel marr10 curqu" v-if="shopDetail.ShowQualify" @click="gotoPage" :data-url="shopDetail.qutificationURL">经营资质</view>
          <view class="tel" v-if="shopDetail.Telphone"> <view class="Sicon-call-3 icon"></view> {{ shopDetail.Telphone }} <text class="callup" @click="callPhone" :data-tel="shopDetail.Telphone">拨打</text> </view>
        </view>
      </view>
      <view class="tabsort" :style="'height: ' + (categories.length ? '196rpx' : '96rpx') + ';'" v-if="isFixed"></view>

      <view :class="'tabsort ' + (isFixed ? 'sortFixed' : '')" :style="top ? 'top:' + sheight + 'px;' : ''" id="tabsort">
        <!-- tab -->
        <view class="tab" v-if="categories.length">
          <view class="prokind">
            <scroll-view style="height: 100rpx" class="swiper-box" scroll-x="true" :current="indexNum" :scroll-into-view="scrollIntoId" scroll-with-animation="true">
              <view v-for="(item, index) in categories" :key="index" :class="'sitem ' + (indexNum == index ? 'cur' : '')" :data-index="index" :id="'scrollid' + index"  @click.stop="checkviolation">
                {{ item.Name }}
              </view>
            </scroll-view>
            <view class="switchbtn" @click.stop="toggletab">
              <text class="righticon"></text>
            </view>
          </view>
          <!-- 下拉菜单 -->
          <view :class="'t_submenu ' + (isShow ? 'dis_none' : 'dis_block')"@click="toggletab" :catchtouchmove="true">
            <view class="tit">
              选择分类
              <text class="righticon"></text>
            </view>
            <scroll-view scroll-y="true" class="list">
              <view v-for="(item, index) in categories" :key="index" :data-index="index" :class="'item ' + (indexNum == index ? 'cur' : '')" @click="checkviolation">
                {{ item.Name }}
              </view>
            </scroll-view>
          </view>
        </view>
        <!-- 排序 -->
        <view class="sortmodule" v-if="sortArr.length">
          <view class="sortBox">
            <block v-for="(sortItem, idx) in sortArr" :key="idx">
              <view :class="'item ' + (currentSort == idx && !sortItem.status ? 'sort' : '') + ' ' + (currentSort == idx ? 'active' : '')" :data-current="idx" @click="checksort">
                {{ sortItem.name }}
                <text></text>
              </view>
            </block>
          </view>
        </view>
      </view>
      <!-- 列表 -->
      <view class="list-area" v-if="shopList.length">
        <view class="list-type1">
          <!-- list-type1 矩阵模式 -->
          <view v-for="(item, index) in shopList" :key="index" :class="'shop-item ' + (item.StoreCount == 0 ? 'disabled' : '')">
            <view@click="gotoPage" :data-url="item.pageurl">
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
  </view>
</template>

<script>
  import MescrollMixin from '@/components/mc-pull-refresh/mescroll-uni/mescroll-mixins.js'
  import MescrollUni from '@/components/mc-pull-refresh/mescroll-uni/mescroll-uni.vue'
  export default {
    mixins: [MescrollMixin],
    data() {
      return {
        hiddenSeachRecording: true,
        //是否隐藏查询记录
        parentID: 0,
        categoryID: 0,
        //分类编号
        shopID: 0,
        parentName: '',
        isShow: true,
        scrollIntoId: '',
        sortArr: [
          {
            id: 0,
            name: '默认',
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
        searchHeight: 40,
        refids: [],
        //满减的id数组
        placeHolder: '',
        topheight: '',
        shopDetail: {},
        sortItem: {
          status: [],
        },
        jifen: '',
        upOption: { onScroll: true },
        refType: 0, //用于区分满减类型1还是勋章类型10
        categories: [],
        indexNum: 0,
      }
    },

    components: {
      MescrollUni,
    },
    props: {},
    onLoad: function () {
      const options = this.$Route.query
      if (!this.$common.isNullOrEmpty(options.refids)) {
        this.refids = options.refids
      }
      this.jifen = this.$store.getters.ext.jifen
      this.parentID = this.$common.isNullOrEmpty(options.parentID) ? 0 : options.parentID
      this.categoryID = options.cateId || options.cateid || options.cateID || 0
      this.shopID = this.$common.isNullOrEmpty(options.shopID) ? 0 : options.shopID
      this.parentName = this.$common.isNullOrEmpty(options.shopID) || options.shopID < 1 ? '商品列表' : this.$common.isNullOrEmpty(options.parentName) ? '商品列表' : options.parentName
      this.refType = options.refType || 0
      if (this.shopID > 0) {
        this.placeHolder = '搜索好物'
      } else {
        this.placeHolder = '搜索好物、旺铺'
      }
      if (!this.$common.isNullOrEmpty(this.parentName)) {
        this.$common.setNavigationBarTitle({
          title: this.parentName,
        })
      }
      this.loadfun()
    },
    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
      return Object.assign({}, this.shareData, { title: this.shopDetail.Name })
    },
    methods: {
      //搜索
      bindlinkto() {
        let url = `/v/shopping/search`
        if (this.shopID > 0) {
          url = url + '?shopID=' + this.shopID
        }
        this.$common.goRoutePage({ url })
      },
      loadfun() {
        this.getTopHeight()
        this.getSearchHeight()
        if (this.shopID > 0) {
          this.getShop()
        }
      },
      //获取tab菜单距离头部高度
      getTopHeight() {
        const query = uni.createSelectorQuery()
        query
          .select('#tabsort')
          .boundingClientRect((res) => {
            this.top = res.top
          })
          .exec()
      },

      getSearchHeight() {
        const query = uni.createSelectorQuery()
        query
          .select('#searchbox')
          .boundingClientRect((res) => {
            this.searchHeight = res.height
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
        const url = 'api/shopping/Product/GetProductList?_mid=' + this.$store.getters.mid + '&categoryId=' + this.categoryID + '&typeId=' + this.sorttype + '&pi=' + page.num + '&ps=' + page.size + '&pNameLike='
        const postData = {
          categoryId: this.categoryID,
          typeId: this.sorttype,
          pi: page.num,
          ps: page.size,
          pNameLike: '',
          refids: this.refids,
          refType: this.refType,
        }
        if (this.refids != null && this.refids.length > 0) {
          postData.includeCommon = false //是否包含公共商品库
        }
        if (this.shopID != 0) {
          postData._sid = this.shopID
        }
        const res = await this.$axios({ url, data: postData })
        if (res.m === 1) {
          this.mescroll.endSuccess(res?.d?.ProducList?.length || 0, res?.d?.ProducList?.length === page.size)
          if (page.num === 1) this.shopList = []
          uni.hideLoading()
          const list = this.shopList
          const goodsIds = []
          if(res.d?.ProducList?.length) {
          res.d?.ProducList?.forEach((data, index) => {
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
            .then((reso) => {
              this.shopList = list
            })
            .catch((err) => {
              console.log(err)
            })
          }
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
      //获取商户信息
      async getShop() {
        const res = await this.$axios({ url: `api/shopping/shop/GetShop?_mid=${this.$store.getters.mid}&sid=${this.shopID}`, data: {} })
        if (res.m === 1 && res?.d) {
          if (this.$common.isNullOrEmpty(res.d.Logo)) {
            res.d.Logo = 'https://i1.mallcoo.cn/sp_mall/6ai5i8fb-46a9-40e1-a98d-dd551299ef86.png'
          } else {
            res.d.Logo = this.$common.formatImgUrl(res.d.Logo.replace('//i1.mallcoo.cn/', ''), 165, 165, 0, 100, 'png')
          }
          let floor = ''
          if (res.d?.ShopFloorList?.length > 0) {
            floor = res.d.ShopFloorList[0].FloorName + ' ' + res.d.ShopFloorList[0].DoorNo
          }
          res.d.floor = floor
          res.d.detailUrl = `v/shop/detail/detail?id=${res.d.ID}`
          res.d.qutificationURL = `/v/shopping/shopqulification?shopid=${this.shopID}`
          this.shopDetail = res.d
          this.parentName = res.d.Name
        }
      },
      //打电话
      callPhone: function (e) {
        uni.makePhoneCall({
          phoneNumber: e.currentTarget.dataset.tel,
        })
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
      // 排序
      checksort: function (event) {
        let sortType = 1 //1默认全部
        const cur = event.currentTarget.dataset.current
        this.sortArr.forEach((item) => {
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
        this.currentSort = cur
        this.sortArr = this.sortArr
        this.sorttype = sortType
        this.mescroll.resetUpScroll()
      },
      onShareTimeline: function () {
        return {
          title: this.shopDetail.Name,
        }
      },
      downCallback() {
        this.mescroll.resetUpScroll()
      },
      /*上拉加载的回调: 其中page.num:当前页 从1开始, page.size:每页数据条数,默认10 */
      upCallback(page) {
        //联网加载数据
        if (this.parentID > 0) {
          this.getCategory(page)
        } else {
          this.getShops(page)
        }
      },
      // 获取分类数据
      async getCategory(page) {
        const res = await this.$axios({ url: `api/shopping/Category/GetChildrenCategoryList?_mid=${this.$store.getters.mid}&parentID=${this.parentID}`, data: {} })
        if (res.m == 1 && res?.d?.length > 0) {
          let categories = res.d
          let cateforyId = this.categoryID
          let indexNum = categories.findIndex((item, index) => {
            return cateforyId == item.ID
          })
          this.categories = categories
          this.indexNum = indexNum > -1 ? indexNum : 0
          this.categoryID = cateforyId > 0 ? cateforyId : this.$common.isNullOrEmpty(this.parentID) || this.parentID == 0 ? 0 : categories[0].ID
          setTimeout(()=>{
           if (indexNum >= 1) {
          this.scrollIntoId = 'scrollid' + (indexNum - 1)
        } else {
          this.scrollIntoId = 'scrollid0'
        }
        },500)
          this.getShops(page)
        } else {
          this.getShops(page)
        }
      },
      //展开导航菜单
      toggletab: function () {
        this.isShow = !this.isShow
      },
      	//导航栏点击事件
      //选项卡
      checkviolation: function (e) {
        const index = e != undefined ? e.currentTarget.dataset.index : this.indexNum
        const categorie = this.categories[index].ID
        this.indexNum = index
        this.categoryID = categorie
        this.shopList = [] //清空列表
        setTimeout(()=>{
           if (index >= 1) {
          this.scrollIntoId = 'scrollid' + (index - 1)
        } else {
          this.scrollIntoId = 'scrollid0'
        }
        },500)
         this.mescroll.resetUpScroll()
      },
    },
  }
</script>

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
  .cateshop {
    padding: 20rpx 32rpx 40rpx;
    background: #fff;
    .cateimg image {
      width: 144rpx;
      height: 144rpx;
      border-radius: 12rpx;
      margin-right: 24rpx;
      border: 1rpx $border-gray-color solid;
      overflow: hidden;
    }
    .catecon {
      width: calc(100% - 168rpx);
      .tit {
        font-size: 36rpx;
        font-weight: bold;
        color: #333;
      }
      .floor {
        color: #999;
        font-size: 24rpx;
        margin-top: 12rpx;
      }
      .tel {
        background: $bg-gray-color;
        border-radius: 200rpx;
        color: #999;
        font-size: 24rpx;
        margin-top: 20rpx;
        padding: 10rpx 16rpx;
        display: inline-block;
        .Sicon-call-3 {
          height: 0;
          &:before {
            font-size: 24rpx;
            color: #aaa;
            vertical-align: top;
            display: inline-block;
            margin-right: 4rpx;
          }
        }
        .callup {
          color: #5970a0;
          font-size: 22rpx;
          margin-left: 10rpx;
        }
      }
      .curqu {
        color: #5970a0;
        font-weight: 600;
      }
    }
  }

  .tabsort {
    &.sortFixed {
      position: fixed;
      z-index: 11;
    }
    .tab {
      position: relative;
      height: 100rpx;
      .prokind {
        background-color: $block-bg-white;
        z-index: 11;
        position: absolute;
        left: 0;
        right: 0;
        border-bottom: 1rpx #eee solid;

        .swiper-box {
          height: 100rpx;
          width: calc(100% - 90rpx);
          white-space: nowrap;

          .sitem {
            font-size: $h4-font-size;
            line-height: 100rpx;
            text-align: center;
            position: relative;
            color: $gray-300;
            display: inline-block;
            padding: 0 40rpx;
            margin-right: 30rpx;
            white-space: nowrap;
            &:last-child {
              margin-right: 100rpx;
            }
            &.cur {
              color: $black;
            }
            &.cur::after {
              content: '';
              display: block;
              position: absolute;
              bottom: 0;
              left: 50%;
              transform: translate(-50%, 0);
              border-radius: 3px;
              width: 40rpx;
              height: 3px;
              background-color: $theme-color;
            }
          }
        }

        .switchbtn {
          position: absolute;
          right: 0;
          top: 0;
          width: 90rpx;
          height: 100rpx;
          padding: 0 20rpx;
          vertical-align: top;
          text-align: right;
          z-index: 1;
          background: linear-gradient(132deg, rgba(255, 255, 255, 0.1) 0%, rgba(255, 255, 255, 1) 40%, rgba(255, 255, 255, 1) 100%);
          .righticon {
            position: absolute;
            top: 45rpx;
            right: 40rpx;
            &::before {
              content: '';
              display: block;
              position: absolute;
              top: 0;
              left: -10rpx;
              width: 1rpx;
              height: 16rpx;
              background: #000;
              transform: rotate(-45deg);
            }
            &::after {
              content: '';
              display: block;
              position: absolute;
              top: 0;
              left: 0;
              width: 1rpx;
              height: 16rpx;
              background: #000;
              transform: rotate(45deg);
            }
          }
        }

        .inner {
          padding: 0 $padlr_normal;
          width: 80%;
          white-space: nowrap;

          & > view {
            display: inline-block;
            line-height: 88rpx;
            font-size: $h4-font-size;
            text-align: center;
            color: $gray-300;
            margin-right: 100rpx;
          }

          & > view.cur {
            color: $black;
          }

          & > view.cur:after {
            content: '';
            display: block;
            margin: 0 auto;
            height: 6rpx;
            width: 40rpx;
            border-radius: 8rpx;
            background-color: $theme-color;
          }
        }
      }

      .prokind::-webkit-scrollbar {
        width: 10rpx;
        height: 4rpx;
      }

      //滚动条样式
      .prokind::-webkit-scrollbar-thumb {
        background: rgba(221, 221, 221, 0.8);
      }
      .t_submenu {
        background-color: rgba(0, 0, 0, 0.5);
        font-size: $h4-font-size;
        height: 100vh;
        position: absolute;
        top: 0;
        left: 0;
        right: 0;
        z-index: 100;
        .tit {
          position: relative;
          padding: 36rpx 60rpx;
          color: $black;
          background: $block-bg-white;
          .righticon {
            position: absolute;
            top: 40rpx;
            right: 50rpx;
            &::before {
              content: '';
              display: block;
              position: absolute;
              top: 0;
              left: 0;
              width: 1rpx;
              height: 16rpx;
              background: #000;
              transform: rotate(-45deg);
            }
            &::after {
              content: '';
              display: block;
              position: absolute;
              top: 0;
              left: -10rpx;
              width: 1rpx;
              height: 16rpx;
              background: #000;
              transform: rotate(45deg);
            }
          }
        }
        .list {
          padding: 0 40rpx 30rpx 60rpx;
          width: 100%;
          background: $block-bg-white;
        }

        .item {
          display: inline-block;
          padding: 30rpx 0 40rpx;
          margin-right: 36rpx;
          color: $gray-300;

          &.cur {
            color: $theme-color;
          }
        }
      }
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
            word-break: break-all;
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
