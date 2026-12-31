<template>
  <view>
    <mc-head :title="jifen + '换礼'"></mc-head>
    <view class="touch-mask" v-if="isShowTouchMask" @catchtouchmove="handleTouchMove"></view>
    <view class="bodyClass" :style="wrapStyle">
      <view :style="'height:calc(100vh - ' + navigationBarHeight + 'px);'">
        <view class="interhd" style="z-index: 12">
          <view class="inner dis_flex" v-if="isShowRain" style="z-index: 10000">
            <view class="font14 ltext"
              >当前{{ jifen }}
              <text class="font18 marl10">{{ perInforNum }}</text>
            </view>
            <view class="rorder" @click="gotoPage" :data-url="recordHref">我的订单<text class="uiconfont uicon-arrow" style="transform: rotate(180deg)"></text></view>
          </view>
          <view class="inner dis_flex" v-if="!isShowRain" style="z-index: 10000">
            <view class="font14 ltext" @click="gotoauthPage">
              <text class="font18">请登录/注册</text>
            </view>
            <view class="rorder" @click="gotoauthPage">登录注册<text class="uiconfont uicon-arrow" style="transform: rotate(180deg)"></text></view>
          </view>
          <!-- 波浪 -->
          <view class="rain-body">
            <mc-ani-rain></mc-ani-rain>
          </view>
        </view>
        <!--推荐位-->
        <mc-featured :linkUrl="recommendData.ResUrl" :customStyle="'padding: 24rpx 32rpx;background: #fff;'" :imgUrlList="recommendData.ResUrlModelList"></mc-featured>
        <view class="placeholderFixed" :hidden="!isFixed"></view>
        <view id="d1" :class="isFixed ? 'topFixed' : ''" :style="'top:' + navigationBarHeight + 'px ' + (isFixed ? '' : 'height: 88rpx')">
          <!--头部菜单-->
          <view class="hd_nav">
            <view class="nav-sear" :hidden="!hiddenMask && navBarData.length == 0">
              <view v-for="(item, index) in navBarData" :key="index" :class="'section font14 ' + (item.selected ? 'cur' : '')" :data-type="item.type" :data-index="item.index" :data-tapname="item.eventName" @click="handleClickNav">
                <view class="iconPar">
                  <view v-if="index == 3 && item.title == '分类'">
                    <view class="uiconfont uicon-fenlei"></view>
                  </view>
                  <view v-if="index != 3 && index != 2" :class="item.iconName + ' sicon seciton-icon uiconfont'"></view>
                  <view v-if="index == 2" :class="item.selected ? 'cur' : ''">
                    <view class="uiconfont uicon-duihuan sicon seciton-icon"></view>
                  </view>
                  <view class="section-txt"
                    ><view class="section-txt-f1">{{ item.title }}</view
                    ><view v-if="index == 3" class="uiconfont uicon-arrow font20 sicon seciton-icon" style="padding-right: 0; transform: rotate(-90deg)"></view
                  ></view>
                  <view v-if="index == 3" class="left-line"></view>
                </view>
                <view :class="'up-down ' + Cname + ' ' + (index == 1 ? 'dis_block' : 'dis_none')">
                  <view class="icon-up-down"></view>
                  <view class="icon-up-down"></view>
                </view>
              </view>
            </view>
            <!--业态-->
            <scroll-view scroll-y :scroll-top="scrollTop" class="tag-all" v-if="!hiddenCateBox" id="showbox_1" catchtouchmove="true">
              <!-- 选择分类时的title -->
              <view class="nav-select" @click="hiddenMaskFun">
                <view>选择分类</view>
                <view class="uiconfont uicon-arrow font20" @click="resetBoxStatus" style="transform: rotate(-90deg); padding-right: 0"></view>
              </view>
              <view :class="'list ' + (categoryImgCate ? '' : 'list1')" id="thelistCate">
                <block v-if="cateData.length > 0">
                  <view v-for="(item, index) in cateData" :key="index" @click="selectedCateMenu" :class="'item ' + (item.selected ? 'cur' : '') + ' ' + (item.Name == '全部' ? 'colorBlack' : '')" :data-key="item.Code" :data-name="item.Name">
                    {{ item.Name }}
                  </view>
                </block>
                <block v-else>
                  <view class="nodata">暂无数据</view>
                </block>
              </view>
            </scroll-view>
          </view>
        </view>
        <!-- 遮罩 -->
        <view class="all-mask" @click="resetBoxStatus" v-if="!hiddenMask" style="z-index: 3"></view>
        <!--列表-->
        <view class="intgr-shoplist">
          <block v-if="items.length > 0">
            <view v-for="(item, index) in items" :key="index" :class="'inter-itme ' + (item.stock <= 0 || (item.LimitStockType != 0 && item.LimitStockCount <= 0) ? 'disabled' : '')" :data-index="index" @click="gotoPage" :data-url="item.href">
              <view class="pic">
                <view class="tips" v-if="item.IsAboutBegin"><text>即将开始</text></view>
                <image :src="item.img" mode="aspectFill"></image>
                <view class="soldout" v-if="item.stock <= 0 || (item.LimitStockType != 0 && item.LimitStockCount <= 0)">已售罄</view>
                <view class="tags-lay" v-if="item.Labels">
                  <text class="tags" v-for="(label, idx) in item.Labels.slice(0, 2)" :key="idx">{{ label }}</text>
                </view>
              </view>
              <view class="des">{{ item.title }}</view>
              <view class="price">
                <text class="fc_default" v-if="item.payType == 0 || item.integralOrg > 0">{{ item.integral }}</text
                ><text v-if="item.payType == 0 || item.integralOrg > 0">{{ jifen }}</text
                ><block v-if="item.payType == 1"
                  ><text v-if="item.integralOrg > 0">+</text><text class="fc_default">{{ item.payMoney }}</text
                  >元</block
                >
                <view class="marketprice" v-if="item.marketPrice">{{ item.marketPrice }}元</view>
                <view v-if="item.IsVipPrice" class="vipicon"></view>
              </view>
            </view>
          </block>
        </view>
        <view class="datanone" style="height: 50%; background-color: #f4f4f4" :style="{ display: dataNone }">
          <view class="inner">
            <image src="https://i1.mallcoo.cn/sp_mall/6dgdyf6c-fc18-4ec2-a2af-4dfdfc463cac.png"></image>
            <view class="state font16">暂无数据</view>
          </view>
        </view>
        <view class="loadnew" id="loadmsg">{{ loadText }}</view>
      </view>
    </view>
     <mc-popad id="mcPopAd" current-control="gift" current-action="List"></mc-popad>
    <mc-floatad @floatadevent="addfAdBottom" current-control="Gift" current-action="List" :bottom="bottomMenuHeight"></mc-floatad>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        // windowHeight: '',
        hiddenCateBox: true,
        //是否隐藏分类弹窗框
        hiddenMask: true,
        //是否隐藏遮罩层
        categoryID: 0,
        // 初始业态
        cateData: [],
        // 分类数据
        pageIndex: 1,
        pageSize: 10,
        loadText: '',
        //加载提醒文案
        loading: false,
        //加载状态   true表示加载中
        scrollTop: 0,
        //滚动条置顶,
        Cname: '',
        //d-san:升序
        bonusSort: '',
        // 积分排序 0:asc,1:desc
        canexchange: 0,
        //1时展示我可兑换
        indicatorDots: true,
        //是否显示点
        items: [],
        over: false,
        //是否加载完成  true表示加载全部
        isLogin: true,
        //表示是否登录
        perInforNum: '',
        //积分
        recordHref: '',
        //兑换记录的链接
        categoryImgCate: false,
        //分类是否有图
        isShowRain: false,
        //表示显示波浪
        dataNone: 'none',
        autoplay: true,
        //是否自动轮播
        isFixed: false,
        //筛选部分菜单是否吸顶
        top: 0,
        jifen: '',
        navBarData: [],
        hiddenSortBox: false,
        hiddenFloorBox: false,
        hiddenfilterBox: false,
        st: '',
        isShowTouchMask: true,
        bottomMenuHeight: '',
        recommendData: '',
      }
    },

    components: {},
    props: {},
    computed: {
      ...mapGetters(['mid', 'domain', 'ext', 'mainClass', 'bottomHeight', 'disabledScrollPage', 'platform', 'appId']),
      bottomHeightStyle: {
        get() {
          return `padding-bottom: ${this.$store.getters.bottomHeight.custom}px;`
        },
        set(val) {
          this.bottomMenuHeight = val
        },
      },
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.options = this.$Route.query
      var defaultNavData = [
        {
          type: 'sort',
          index: '0',
          title: '默认',
          iconName: 'uicon-sort',
          eventName: 'getSortData',
          selected: true,
        },
        {
          type: 'integral',
          index: '1',
          title: this.ext.jifen,
          iconName: 'uicon-exchange',
          eventName: 'getPointData',
          selected: false,
        },
        {
          type: 'canexchange',
          index: '3',
          title: '我可兑换',
          iconName: 'uicon-allpos',
          eventName: 'getCanExchangeData',
          selected: false,
        },
        {
          type: 'cate',
          index: '4',
          title: '分类',
          iconName: 'uicon-allpos',
          eventName: 'getCateData',
          selected: false,
        },
      ]

      this.navBarData = defaultNavData
      this.recordHref = '/v/marketing/gift/order/list'
      this.jifen = this.ext.jifen
      this.$common.setNavigationBarTitle({
        title: this.jifen + '换礼',
      })
      this.basicInit() //初始化获取数据(分类以及推荐位图)
      //获取顶部的高度

      setTimeout((res) => {
        this.getTopHeight()
      }, 1000)
      this.getShareContent()
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      this.isLogin = this.$common.isLogin()
      this.isShowRain = this.$common.isLogin()

      if (this.isLogin) {
        this.getMallCard()
      }
      this.getRecommend()
    },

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
      this.loadMore()
    },
    onPageScroll: function (e) {
      const scrollTop = e.scrollTop
      const navigationBarHeight = this.navigationBarHeight
      if (scrollTop >= this.top - navigationBarHeight) {
        this.isFixed = true
        return
      } else {
        this.isFixed = false
        return
      }
    },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
      return this.shareData
    },
    methods: {
      //获取吸顶元素距离顶部的高度
      getTopHeight() {
        const query = uni.createSelectorQuery(this)
        query
          .select('#d1')
          .boundingClientRect((res) => {
            this.top = res.top
          })
          .exec()
      },
      handleTouchMove: function () {
        return
      },
      /**
       * 加载更多
       */
      loadMore: function () {
        this.getData(false)
      },

      /**
       * 加载全部数据
       */
      async getData(first) {
        //first:表示是否从第一页重新加载
        if (this.loading) {
          //加载中
          return
        }

        if (first) {
          //如果重新加载则初始化pageIndex=1；items=[]
          this.pageIndex = 1
          this.items = []
          this.over = false
          this.dataNone = 'none'
        }

        if (this.over) {
          //加载完成
          return
        }

        const postData = {
          mid: this.mid,
          pi: this.pageIndex,
          ps: this.pageSize,
          cid: this.categoryID,
          bs: this.bonusSort,
          ce: this.canexchange,
        } // 加载中

        this.loading = true
        this.loadText = '正在加载中...'

        uni.showLoading({
          title: '加载中',
          mask: true,
        })
        const res = await this.$axios({
          url: 'api/gift/giftmanager/GetGiftInfoList',
          data: postData,
        })
        if (res.m === 1) {
          uni.hideLoading()
          const result = res.d
          const list = this.items
          this.dataNone = 'none'

          if (result == null || result.length === 0) {
            //没有数据的时候
            if (this.pageIndex === 1) {
              this.loadText = ''
              this.dataNone = ''
            } else {
              this.loadText = '以上为全部'
            }

            this.over = true
          } else {
            for (let i = 0; i < result.length; i++) {
              let imgUrl = this.$common.formatImgUrl(result[i].p, 750, 375, 4)

              if (result[i].iht) {
                imgUrl = this.$common.formatImgUrl(result[i].tn, 750, 375, 4)
              }

              var integral = result[i].IsVipPrice ? result[i].DiscountBonus : result[i].b
              var payMoney = result[i].IsVipPrice ? result[i].DiscountPayMoney : result[i].PayMoney
              var marketPrice = result[i].MarketPrice
              list.push({
                id: result[i].id,
                img: imgUrl,
                title: result[i].n,
                integralOrg: integral,
                integral: this.$common.numSeparateFormat(integral),
                href: '/v/marketing/gift/detail?gid=' + result[i].id,
                stock: result[i].sc,
                payType: result[i].PayType,
                payMoneyOrg: payMoney,
                payMoney: this.$common.numSeparateFormat(payMoney),
                IsVipPrice: result[i].IsVipPrice,
                marketPrice: marketPrice,
                IsAboutBegin: result[i].IsAboutBegin,
                LimitStockType: result[i].LimitStockType,
                LimitStockCount: result[i].LimitStockCount,
                Labels: result[i].Labels,
              })
            }

            this.loadText = ''

            if (result.length < this.pageSize) {
              this.loadText = '以上为全部'
              this.over = true
            }
          }

          this.pageIndex = this.pageIndex + 1
          this.items = list
          this.loading = false
          this.isShowTouchMask = false
        } else {
          uni.hideLoading()
          this.isShowTouchMask = false
          this.loading = false
          this.loadText = ''

          uni.showToast({
            title: typeof res.e === 'undefined' ? '访问异常,请重试' : res.e,
            icon: 'none',
            duration: 2000,
          })
        }
      },
      hiddenMaskFun: function () {
        this.hiddenMask = true
        this.hiddenCateBox = true
      },

      /**
       * 全部商户
       */
      selectedCateMenu: function (e) {
        this.hiddenCateBox = true
        this.hiddenSortBox = true
        this.categoryID = e.currentTarget.dataset.key

        const navBarSelectItem = this.navBarData.filter(function (x) {
          return x.selected === true
        })

        if (navBarSelectItem.length > 0) {
          const navBarItem = navBarSelectItem.find((item) => item.type == 'cate')
          navBarItem.selected = true
          const data = this.navBarData

          this.navBarData = data
        }

        this.filterCatekey(this.categoryID)
      },

      handleClickNav(e) {
        const { tapname } = e.currentTarget.dataset
        this[tapname](e)
      },

      /**
       * 获取分类数据
       */
      getCateData: function (event) {
        if (this.cateData.length > 0) {
          const navBarItem = this.navBarData.find((item) => item.type === 'cate')
          if (navBarItem.selected) {
            //判断“cate”的select的状态如果是选中的则变成不选中的
            navBarItem.selected = true
            this.hiddenCateBox = false
            this.hiddenMask = false
            // this.navBarData = this.data.navBarData
          } else {
            //如果不是选中的则变成选中的
            navBarItem.selected = true
            this.hiddenCateBox = false
            this.hiddenMask = false
            // this.navBarData = this.data.navBarData
          }
        }
      },

      /*积分排序 */
      getPointData: function () {
        this.navBarData.forEach(function (item, index) {
          if (item.type === 'integral') {
            item.selected = true
          } else if (item.type === 'sort') {
            item.selected = false
          }
        })
        const data = this.navBarData
        let cname = 'd-san'
        let bonusSort = '0'

        if (this.Cname === 'd-san') {
          cname = 's-san'
          bonusSort = '1'
        }

        this.Cname = cname
        this.bonusSort = bonusSort
        this.navBarData = data
        this.hiddenCateBox = true
        this.hiddenMask = true

        this.getData(true) // }
      },

      /*默认排序*/
      getSortData: function () {
        const navBa_sort = this.navBarData.find((item) => item.type == 'sort')
        const navBarsortSelect = navBa_sort.selected
        this.navBarData.forEach(function (item, index) {
          if (item.type === 'sort') {
            item.selected = true
          } else if (item.type === 'integral') {
            item.selected = false
          }
        })
        const data = this.navBarData
        this.hiddenCateBox = true
        this.hiddenMask = true
        this.navBarData = data
        this.Cname = ''
        this.bonusSort = ''
        if (!navBarsortSelect) {
          this.getData(true)
        }
      },

      /**
       * 选择排序-子项
       */
      selectedSortMenu: function (e) {},

      /**
       * 点击遮罩层时,重置显示状态
       */
      resetBoxStatus: function () {
        this.hiddenFloorBox = true
        this.hiddenCateBox = true
        this.hiddenSortBox = true
        this.hiddenMask = true

        const navBarSelectItem = this.navBarData.filter(function (x) {
          return x.selected === true
        })

        if (navBarSelectItem.length > 0) {
          const navBarItem = navBarSelectItem.find((item) => item.type === 'cate')
          navBarItem.selected = false
          const data = this.navBarData

          this.navBarData = data
        }
      },

      /**
       * 绑定选中的分类
       */
      filterCatekey: function (categoryID) {
        //更改分类的选择
        const cateDatas = this.cateData
        this.categoryID = categoryID
        cateDatas.forEach(function (item) {
          item.selected = false
        })
        const cateItem = cateDatas.find((item) => item.Code === parseInt(categoryID))

        if (cateItem) {
          cateItem.selected = true //更改分类选择之后的名称

          const navBarDatas = this.navBarData
          const navBarItem = navBarDatas.find((item) => item.type === 'cate')
          navBarItem.title = cateItem.Name

          this.cateData = cateDatas
          this.navBarData = navBarDatas
          this.hiddenMask = true
        } //每次更改选中的分类都重新加载数据

        this.getData(true)
      },
      async basicInit() {
        this.getGiftCategorylist()
      },
      async getGiftCategorylist() {
        const postData = {
          mid: this.mid,
        } //获取推荐图
        const res = await this.$axios({
          url: 'api/gift/giftmanager/GetGiftCategoryList',
          data: postData,
        })
        if (res.m === 1) {
          const cateDatas = this.cateData
          const result = res.d

          for (let i = 0; i < result.length; i++) {
            cateDatas.push({
              Code: result[i].ID,
              Name: result[i].n,
              imgURL: !res.isp ? '' : this.$common.formatImgUrl(result[i].p, 150, 150, 4),
              selected: i == 0 ? true : false,
            })
          }

          this.cateData = cateDatas
          this.categoryImgCate = res.isp
          if (this.options.cid) {
            this.filterCatekey(this.options.cid)
          } else {
            this.getData(true)
          }
        }
      },
      //查询会员信息
      async getMallCard() {
        const postData = {
          MallID: this.mid,
          ISRealBonus: true,
        } //获取分类
        const res = await this.$axios({
          url: 'api/gift/giftmanager/GetMallCard',
          data: postData,
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const bonus = res.d.Bonus

          this.perInforNum = bonus.toString().indexOf('.') > -1 ? bonus.toFixed(2) : bonus
        } else {
          if (res.m === -1 || res.m === -909) {
            // 超时
            this.perInforNum = '0'
          } else {
            this.perInforNum = '0'

            if (res.m === 320) {
              const pageUrl = this.pageUrl
              this.$common.goAuthPage({ url: pageUrl })
            }
          }
        }
      },
      //获取可兑换
      getCanExchangeData: function () {
        if (!this.isLogin) {
          this.$common.goAuthPage({ url: this.pageUrl })
          return
        }

        const navBa_sort = this.navBarData.find((item) => item.type === 'canexchange')
        const navBarsortSelect = navBa_sort.selected
        var canexchange = 0
        this.navBarData.forEach(function (item, index) {
          if (item.type === 'canexchange') {
            item.selected = !item.selected

            if (item.selected) {
              canexchange = 1
            }
          } // else {
          // 	item.selected = false;
          // }
        }) //this.resetInitdata();
        this.hiddenCateBox = true
        // this.hiddenfilterBox = true
        //是否隐藏分类弹窗框
        this.hiddenMask = true
        //是否隐藏遮罩层
        this.pageIndex = 1
        this.pageSize = 10
        this.loadText = ''
        //加载提醒文案
        this.loading = false
        //加载状态   true表示加载中
        this.over = false
        //是否加载完成  true表示加载全部
        this.dataNone = 'none'
        this.items = []
        //；列表数据
        this.st = ''
        this.Cname = ''
        //d-san:升序
        // 积分排序 0:asc;1:desc
        this.canexchange = canexchange
        this.getData(true)
      },
      //去注册登录
      gotoauthPage: function () {
        this.$common.goAuthPage({ url: this.pageUrl })
      },
      async getShareContent() {
        const postData = {
          MallID: this.mid,
        } //获取推荐图
        const res = await this.$axios({
          url: 'api/gift/giftmanager/GetShareContent',
          data: postData,
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const result = res.d
          if (result.Photo) {
            result.Photo = this.$common.formatImgUrl(result.Photo, 500, 400, 1)
          }
          // 动态设置分享数据
          this.shareData = Object.assign({}, this.shareData, {
            title: result.Title || this.jifen + '换礼',
            imageUrl: result.Photo || '',
          })
        } else {
          // 动态设置分享数据
          this.shareData = Object.assign({}, this.shareData, {
            title: this.jifen + '换礼',
          })
        }
      },
      onShareTimeline: function () {
        const title = this.shareData && this.shareData.Title ? this.shareData.Title : this.jifen + '换礼'
        return {
          title: title,
        }
      },
      async getRecommend() {
        var postData = {
          MallID: this.mid,
          ModuleID: 8,
          RefID: '',
          SubModuleID: 81,
          AppId: this.appId,
        }
        const res = await this.$axios({
          url: 'api/content/Recommend/GetRecommend',
          data: postData,
        })
        if (res != null && res.d != null) {
          res.d.Photo = this.$common.formatImgUrl(res.d.Photo, 750, 200, 1, 100, '_raw')
          res.d.ResUrlModelList.forEach((item) => {
            var imgUrl = this.$common.formatImgUrl(item.Photo, 750, 200, 1, 100, '_raw')
            item.Photo = imgUrl
          })
          if (this.$common.isNullOrEmpty(res.d.ResUrl)) {
            res.d.ResUrl = ''
          }
          this.recommendData = res.d
        }
      },
    },
  }
</script>
<style lang="scss" scoped>
  @import './assets/css/_gift.scss';
  page {
    background-color: #f4f4f4;
  }
  .touch-mask {
    position: fixed;
    width: 100%;
    height: 100vh;
    z-index: 1000;
    background-color: rgba($color: #fff, $alpha: 0.1);
  }
  .hd_nav {
    overflow: visible;
  }
  .intgr-shoplist {
    display: flex;
    flex-wrap: wrap;
  }
  .intgr-shoplist .inter-itme {
    padding-bottom: 0;
  }
  .intgr-shoplist .inter-itme .pic image {
    height: 330rpx;
    width: 330rpx;
  }
  .intgr-shoplist .inter-itme .pic .tips {
    width: 102rpx;
    height: 36rpx;
    position: absolute;
    background-image: $btn-bg;
    border-radius: 16rpx 4rpx 16rpx 4rpx;
    top: 0;
    left: 0;
  }

  .intgr-shoplist .inter-itme .pic .tips text {
    font-size: 20rpx;
    color: #fff;
    line-height: 36rpx;
    margin-left: 10rpx;
  }
  .intgr-shoplist .inter-itme .pic .tags-lay {
    position: absolute;
    left: 10rpx;
    bottom: 20rpx;
  }
  .intgr-shoplist .inter-itme .pic .tags {
    background-image: linear-gradient(139deg, #ff9397 0%, #ffc397 100%);
    border-radius: 35rpx;
    padding: 8rpx 12rpx;
    font-size: 20rpx;
    color: #fff;
    margin-right: 20rpx;
  }
  .intgr-shoplist .inter-itme .price {
    height: 96rpx;
    padding: 14rpx 0 0 0;
  }

  .intgr-shoplist .vipicon {
    margin-left: 20rpx;
    margin-right: 0;
  }

  .nav-sear .section {
    width: auto;
  }

  .sicon {
    line-height: inherit;
  }

  .nav-sear {
    padding: 6rpx 32rpx;
    display: flex;
    justify-content: space-between;
  }

  .up-down {
    right: -22rpx;
  }

  .font20 {
    font-size: 26rpx;
  }

  .classify {
    margin-right: 12rpx;
    width: 34rpx;
    height: 34rpx;
    .iconfont {
      margin-top: -20rpx;
      &:before {
        color: #ddd;
      }
    }
    &.cur .iconfont:before {
      color: $theme-color;
    }
  }

  .tag-all .list .item {
    width: 25%;
    display: block;
    padding: 20rpx 0;
    border: none;
    height: auto;
    text-align: left;
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
  }

  .tag-all .list .item.cur {
    color: $theme-color;
  }

  .tag-all .list {
    display: flex;
    flex-wrap: wrap;
    background: #fff;
    font-size: 28rpx;
    color: #999;
    text-align: left;
    padding: 0 32rpx;
    padding-bottom: 160rpx;
  }

  .iconPar {
    display: flex;
    justify-content: center;
    align-items: center;
  }

  .colorBlack {
    color: #000;
  }

  .nav-select {
    display: flex;
    padding: 0 32rpx;
    justify-content: space-between;
    font-size: 28rpx;
    position: relative;
    z-index: 12;
    height: 87rpx;
    align-items: center;
    background: #fff;
  }

  .topFixed {
    position: fixed;
    top: 115rpx;
    left: 0;
    z-index: 100;
    width: 100%;
  }

  .left-line {
    position: absolute;
    left: -46rpx;
    top: 17rpx;
    width: 2rpx;
    height: 42rpx;
    background: #f4f4f4;
  }

  .placeholderFixed {
    height: 88rpx;
  }

  .nav-sear .section .section-txt {
    max-width: 140rpx;
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
    display: flex;
    align-items: center;
  }
  .section-txt-f1 {
    max-width: 140rpx;
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
  }
  .inner {
    position: relative;
  }
</style>
