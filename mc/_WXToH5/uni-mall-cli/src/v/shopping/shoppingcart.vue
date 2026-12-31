<template>
  <view>
    <mc-head backdelta="1" homeurl="123" title="购物车"></mc-head>
    <view :style="wrapStyle + ' ' + (!isShowdiscount ? '' : typeclass)">
      <mescroll-uni id="pulldown" ref="mescrollRef" :safearea="true" bottom="88" @init="mescrollInit" :up="upOption" @up="upCallback" @down="downCallback" :top="navigationBarHeight + 'px'" @emptyclick="emptyClick">
        <!-- 购物车不为空 -->
        <block v-if="shopCartList.length > 0">
          <view class="hadshop">
            <view class="edit">
              <text @click="cartedit">{{ isEdit ? '完成' : '编辑' }}</text>
            </view>
            <!-- 店铺列表 -->
            <block v-for="(storeItem, storeidx) in shopCartList" :key="storeidx">
              <view class="store-item">
                <view class="store-tit" v-if="storeItem.shopList.length > 0">
                  <view class="box_flex">
                    <view :class="'checkBtn ' + (storeItem.ischeckstore ? 'checked' : '')" :data-curstore="storeidx" :data-curstatus="storeItem.ischeckstore" @click="checkstore">
                      <view class="checkcircle"></view>
                    </view>
                    <view class="tit-text ellipsis">{{ storeItem.shopList[0].ShopName }}</view>
                  </view>
                  <view class="counpbtn" @click="discountbar" :data-shopids="storeItem.shopid" :data-index="storeidx" v-if="storeItem.shopList[0].couponarry != null && storeItem.shopList[0].couponarry.length > 0 && isHaveNoSeckill">
                    优惠券</view
                  >
                </view>
                <view class="discountbox ellipsis" v-if="storeItem.shopList[0].discountStr != '' && isHaveNoSeckill" @click="gotoPage" :data-url="storeItem.shopList[0].discountPageUrl">
                  <view class="symbolbox">满减</view>
                  <text class="word">{{ storeItem.shopList[0].discountStr }}</text>
                  <view class="dfr">
                    <view class="arrow-r"></view>
                  </view>
                </view>
                <!-- 商品列表 -->
                <view class="shop-list">
                  <block v-for="(shopItem, shopidx) in storeItem.shopList" :key="shopidx">
                    <view class="sItem">
                      <view class="striketip" v-if="shopItem.OnSaleStatus == 1 && shopItem.Status == 1 && shopItem.StoreCount > 0 && shopItem.IsInSeckill">
                        <view class="tag">限时秒杀</view>距离活动时间还剩
                        <view class="countdown" v-if="!!shopItem.surTime">
                          <view class="days" v-if="shopItem.surTime.day > 0"> {{ shopItem.surTime.day }}天</view>
                          <text>{{ shopItem.surTime.hour }}</text
                          >:<text>{{ shopItem.surTime.min }}</text
                          >:<text>{{ shopItem.surTime.sec }}</text>
                        </view>
                      </view>
                      <mcswipeaction>
                        <mcswipeactionitem :right-options="itemoptions" @click="swipeClick($event, [storeidx, shopidx])">
                          <view
                            :class="
                              'shop-item ' +
                              (shopItem.OnSaleStatus == 1 && shopItem.Status == 1 && shopItem.StoreCount > 0 && shopItem.Quantity > shopItem.StoreCount ? 'noenough-shop' : '') +
                              '  ' +
                              ((shopItem.Status != 1 || shopItem.OnSaleStatus != 1 || shopItem.StoreCount < 1) && !isEdit ? 'no-shop' : '')
                            "
                            :style="shopItem.txtStyle"
                          >
                            <!-- "no-shop" -->
                            <view class="item-box move">
                              <view class="leftbox">
                                <view :class="'checkBtn  ' + (shopItem.ischeckshop ? 'checked' : '')" :data-curstore="storeidx" :data-curstatus="shopItem.ischeckshop" :data-curshop="shopidx" @click="checkshop">
                                  <view class="checkcircle"></view>
                                </view>
                                <view class="shop-img" @click="gotoPage" :data-url="isEdit ? '' : shopItem.url">
                                  <image :src="shopItem.Photo"></image>
                                </view>
                              </view>
                              <view class="shop-infor">
                                <view class="name" @click="gotoPage" :data-url="isEdit ? '' : shopItem.url">{{ shopItem.ProductName }} </view>
                                <view class="norm ellipsis" :data-currentdata="shopItem" :data-nowcurrentindexs="[storeidx, shopidx]" @click="shownormFun">
                                  {{ shopItem.PropertyValueNames }}
                                  <text class="righticon"></text>
                                </view>
                                <view class="price-num">
                                  <view class="price" v-if="shopItem.OnSaleStatus == 1 && shopItem.Status == 1 && shopItem.StoreCount > 0 && shopItem.Quantity <= shopItem.StoreCount">
                                    <text v-if="shopItem.Bonus > 0">{{ shopItem.Bonus }}{{ jifen }}</text
                                    ><text class="f_color999" v-if="shopItem.Price > 0 && shopItem.Bonus > 0">+{{ shopItem.Price }}元 </text>
                                    <text v-if="shopItem.Price >= 0 && shopItem.Bonus <= 0">{{ shopItem.Price }}元</text>
                                    <text class="oldprice" v-if="shopItem.IsInSeckill">{{ shopItem.MarketPrice }}元</text>
                                  </view>
                                  <view class="noshoptips" v-if="shopItem.Status != 1 || shopItem.OnSaleStatus != 1"> 抱歉，该商品已下架 </view>
                                  <view class="noshoptips" v-if="shopItem.OnSaleStatus == 1 && shopItem.Status == 1 && shopItem.StoreCount < 1"> 抱歉，该商品已售罄 </view>
                                  <view class="noshoptips" v-if="shopItem.OnSaleStatus == 1 && shopItem.Status == 1 && shopItem.StoreCount > 0 && shopItem.Quantity > shopItem.StoreCount"> 库存不足，请调整数量 </view>
                                  <view class="numbox">
                                    <mc-count
                                      :v="shopItem.Quantity"
                                      countType="small"
                                      :min="minLimit"
                                      :max="shopItem.maxlimit"
                                      @callback="callbackA({ curstore: storeidx, curshop: shopidx }, $event)"
                                      :isTrue="islimite"
                                      id="mcCount"
                                    ></mc-count>
                                  </view>
                                </view>
                              </view>
                            </view>
                          </view>
                        </mcswipeactionitem>
                      </mcswipeaction>
                    </view>
                  </block>
                </view>
              </view>
            </block>
          </view>
        </block>
      </mescroll-uni>
    </view>
    <view class="flm-footer fixb_btn" id="bottomid" style="display: block" v-if="shopCartList.length > 0">
      <view class="checkall fl">
        <view :class="'checkBtn ' + (ischeckall ? 'checked' : '')" @click="checkallbtn">
          <view class="checkcircle"></view>
        </view>
        <text>全选</text>
      </view>
      <!-- 结算 -->
      <block v-if="!isEdit">
        <view class="checkall-r fr">
          <view class="allprice fl">
            <view class="price">
              总计:
              <text v-if="shopTotalBonus > 0">{{ shopTotalBonus }}{{ jifen }}</text>
              <text v-if="shopTotalPrice > 0 && shopTotalBonus > 0">+{{ shopTotalPrice }}元</text>
              <text v-if="shopTotalPrice >= 0 && shopTotalBonus <= 0">{{ shopTotalPrice }}元</text>
            </view>
            <text class="tips">(不含运费)</text>
          </view>
          <button :class="'settle fr ' + (shopTotalCount ? '' : 'disabled') + ' btn2'" :disabled="shopTotalCount > 0 ? false : true" data-tap="" @click="settleBtn" data-eventarg="DSCartClickBill" data-iconname="购物车">
            结算
            <text>({{ shopTotalCount }})</text>
          </button>
        </view>
      </block>
      <block v-else>
        <view class="delete-r fr">
          <view class="del-tips fl" v-if="disablecoutn > 0" @click="dealdisabledBtn">一键清理失效商品</view>
          <button :class="'delete fr ' + (deleteList.length < 1 ? 'disabled' : '')" @click="deleteBtn"> 删除 </button>
        </view>
      </block>
    </view>
    <!-- 规格弹框 -->
    <mcSkuAlert ref="skuAlert" :isShow="showSkuAlert" @cancleSkuAlert="cancleSkuAlert" :detailObj="shopdetail" @chooseSkuObjFuc="chooseSkuObjFuc"></mcSkuAlert>
    <!-- 提示框 -->
    <mc-modal ref="bounsModal">
      <view class="error-modal">
        <view class="content">
          <view class="con">当前可用{{ jifen }}：{{ userBouns }}</view>
        </view>
        <!-- <view class="model-btn">
          <button @click="hideErrModel">关闭</button>
        </view> -->
      </view>
    </mc-modal>

    <!-- 删除提示框 -->
    <mc-modal ref="mcModal"></mc-modal>
    <!--优惠弹框-->
    <view :class="'mask ' + (isShowdiscount ? 'dis_block' : 'dis_none')" catchtouchmove="true" @click="closediscount"></view>
    <view class="poppay_panel" :style="isShowdiscount ? 'bottom:0' : 'bottom:-100%'" catchtouchmove="true">
      <view class="inner">
        <!--标题-->
        <view class="tit font16"
          >领取优惠券
          <text class="closebtn" @click="closediscount">×</text>
        </view>
        <view class="discon" style="height: 650rpx">
          <view class="item" v-if="discountItemData.discountStr != ''">
            <view class="dtit">满减</view>
            <view class="lineContainer" @click="gotoDiscountShopList" :data-url="discountItemData.discountPageUrl">
              <view class="acon">{{ discountItemData.discountStr }}</view>
              <view class="dfr">
                <view class="arrow-r"></view>
              </view>
            </view>
          </view>
          <view class="item">
            <view class="dtit" v-if="!!promotionCouponList && promotionCouponList.length > 0">可领优惠券</view>
            <scroll-view class="con" scroll-y v-if="!!promotionCouponList && promotionCouponList.length > 0">
              <view class="dcon">
                <view v-for="(item, index) in promotionCouponList" :key="index" :class="'bar dis_flex ' + (item.IsReceived || item.NonStock ? 'disabled' : '')">
                  <view class="rightbox">
                    <view :class="'rightbox-top ' + (item.IsReceived || item.NonStock ? 'top-status--gray' : '')">
                      <view class="top-sign" v-if="item.CouponType == 1">￥</view>
                      <view :class="item.priceClass">{{ item.Price }}</view>
                      <view class="top-dismoney" v-if="item.CouponType == 2">折</view>
                    </view>
                    <view class="rightbox-bottom">{{ item.Deductible == 0 ? '无门槛' : '满' + item.Deductible + '可用' }}</view>
                  </view>
                  <view class="box_flex">
                    <view class="archname">{{ item.CouponName }}</view>
                    <view class="word">{{ item.CouponExp }}</view>
                  </view>
                  <view class="getbtn" v-if="item.NonStock">券已领光</view>
                  <view class="getbtn" @click="userGetCoupon" v-else-if="!item.IsReceived" :data-couponid="item.Id">立即领取</view>
                  <view class="getbtn" v-else-if="item.IsReceived">已领取</view>
                </view>
              </view>
            </scroll-view>
            <!--券领完-->
            <view class="sorrypop" v-if="promotionCouponList == null || promotionCouponList.length < 1">
              <image src="https://i1.mallcoo.cn/sp_mall/7du1lf45-0f10-4aec-9eda-0b1d570bd6b3.png"></image>
              <view class="txt">优惠券领完了</view>
            </view>
          </view>
        </view>
      </view>
    </view>
    <view id="w" style="width: 180rpx">{{ test }}</view>
  </view>
</template>

<script>
  import mcSkuAlert from './components/mc-skualert/mc-skualert.vue'
  import MescrollMixin from '@/components/mc-pull-refresh/mescroll-uni/mescroll-mixins.js'
  import MescrollUni from '@/components/mc-pull-refresh/mescroll-uni/mescroll-uni.vue'
  import shoppingUtil from './util.js'
  import mcswipeaction from '@/components/mc-swipeaction/uni-swipe-action/uni-swipe-action.vue'
  import mcswipeactionitem from '@/components/mc-swipeaction/uni-swipe-action-item/uni-swipe-action-item.vue'
  export default {
    mixins: [MescrollMixin],
    data() {
      return {
        shopCartList: [],
        //页面显示列表
        // settleList: [], //结算列表
        deleteList: [],
        //编辑删除列表
        ischeckall: true,
        //全选
        isEdit: false,
        //是否编辑状态
        shownorm: false,
        //是否显示规格弹框
        shownorm1: false,
        currentColor: 0,
        //颜色选择
        shopTotalPrice: 0,
        shopTotalBonus: 0,
        shopTotalCount: 0,
        attributes: [],
        //颜色选择
        chooseIdarr: [],
        //选中的id
        chooseStr: '',
        shopdetail: {},
        id: '',
        shopItemdata: {
          Bonus: '',
          Price: '',
          PropertyValueNames: '',
          notChoose: false,
          StoreCount: 0,
          customQuanData: '',
          maxlimit: 0,
        },
        minLimit: 1,
        maxLimit: 9999,
        islimite: false,
        userBouns: 0,
        nowcurrentindexs: [],
        delBtnWidth: 180,
        //删除按钮的宽度
        startX: '',
        //触摸开始滑动的位置
        disablecoutn: 0,
        deletedType: 1,
        //1.编辑底部删除按钮2一键清理失效商品3 左滑删除
        deletedlistLeft: [],
        //左滑删除数据只有一条
        disablelist: [],
        //失效商品数组
        typeclass: '',
        isShowdiscount: false,
        promotionCouponList: [],
        //优惠券
        selectedPromotionCouponShopID: 0,
        intervalStarted: false,
        //定时器是否开启
        setTimeInterval: '',
        discountItemData: {
          discountStr: '',
          discountPageUrl: '',
        },
        //满减弹框
        CheckBonus: true,
        //用于积分抵扣是否检查当前积分
        channelCode: '', //用于卓越大屏显示id
        storeidx: '',
        shopidx: '',
        jifen: '',
        shopItem: {
          Status: 0,
          OnSaleStatus: 0,
          StoreCount: 0,
        },
        fitem: {
          showTips: [],
          pp: [],
        },
        idxitem: 0,
        test: '',
        isHaveNoSeckill: '',
        serverTime: '',
        showSkuAlert: false,
        upOption: {
          empty: {
            tip: '购物车空空如也哦...', // 提示
            btnText: '这就去购物', // 按钮
          },
        },
        itemoptions: [
          {
            text: '删除',
            style: {
              backgroundColor: '#f76a49',
            },
          },
        ],
      }
    },
    components: { mcSkuAlert, MescrollUni, mcswipeaction, mcswipeactionitem },
    props: {},
    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {
      this.intervalStarted = false
      clearInterval(this.setTimeInterval)
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {
      this.intervalStarted = false
      clearInterval(this.setTimeInterval)
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function () {
      const option = this.$Route.query
      this.channelCode = option?.channelCode || ''
      this.jifen = this.$store.getters.ext.jifen
      this.typeclass = 'overflow: hidden;height:' + uni.getSystemInfoSync().windowHeight + 'px;'
    },
    methods: {
      downCallback() {
        this.mescroll.resetUpScroll()
      },
      /*上拉加载的回调: 其中page.num:当前页 从1开始, page.size:每页数据条数,默认10 */
      upCallback(page) {
        //联网加载数据
        this.loadfun()
      },
      // 券弹框

      loadfun() {
        //获取用户积分
        if (this.$common.isLogin()) {
          this.getUserbonus()
        }
        this.initEleWidth()
        this.getShopList(true)
      },
      //点击弹框隐藏
      showAlert() {
        this.shownorm = false
      },
      gotoDiscountShopList: function (e) {
        if (this.$common.isNullOrEmpty(e.currentTarget.dataset.url)) {
          return
        }
        this.$common.goRoutePage({ url: e.currentTarget.dataset.url })
        this.isShowdiscount = false
      },
      //获取商户券
      async getShopCoupon(shopid) {
        const shopids = []
        shopids.push(shopid)
        const postData = {
          shopIds: shopids,
        }
        const res = await this.$axios({ url: `api/shopping/Promotion/GetReceiveCouponList?_mid=${this.$store.getters.mid}`, data: postData })
        if (res.m === 1 && res?.d?.length) {
          res.d.forEach((item) => {
            item.priceClass = (item.Price + '').length >= 5 ? 'top-moneys' : 'top-money'
          })
          this.promotionCouponList = res.d
          this.selectedPromotionCouponShopID = shopid
        } else {
          this.promotionCouponList = []
        }
      },
      //用户领取优惠券
      async userGetCoupon(e) {
        const couponid = e.currentTarget.dataset.couponid
        const res = await this.$axios({ url: `api/shopping/Promotion/UserGetCoupon?_mid=${this.$store.getters.mid}&id=${couponid}&openid=${this.$store.getters.miniOpenId || ''}`, data: {} })
        if (res?.m === 1) {
          this.getShopCoupon(this.selectedPromotionCouponShopID)
          this.$common.showToast('领取成功')
        } else {
          this.$common.showToast(res?.e ? res.e : '领取失败')
        }
      },

      //优惠弹框
      discountbar(e) {
        this.getShopCoupon(e.currentTarget.dataset.shopids)
        this.isShowdiscount = true
        this.discountItemData = this.shopCartList[e.currentTarget.dataset.index].shopList[0]
      },
      closediscount() {
        this.isShowdiscount = false
      },
      emptyClick: function () {
        this.$common.goRoutePage({ url: `/v/home/shopping/index`, routeType: 'replaceAll' })
      },
      //获取用户积分
      async getUserbonus() {
        const res = await this.$axios({ url: `api/shopping/UserInfo/GetUserAndBonus?_mid=${this.$store.getters.mid}`, data: {} })
        if (res.m === 1 && res?.d?.Bonus) {
          this.userBouns = res.d.Bonus
        }
      },
      //获取商品详情
      async getdetail(id, defaultData) {
        const res = await this.$axios({ url: `api/shopping/Product/GetProductDetail?_mid=${this.$store.getters.mid}&id=${id}&supportSeckill=true&propertyValueIds=${defaultData.propertyValueIds}`, data: {} })
        if (res.m === 1 && res?.d) {
          const data = res.d
          data.isShoppingCartPage = true
          const swiperList = data.PhotoList
          data.PhotoDefault = this.$common.formatImgUrl(swiperList[0].Url.replace('//i1.mallcoo.cn/', ''), 160, 160, 0, 100, 'png')
          this.shopdetail = data
          this.$nextTick(() => {
            this.$refs.skuAlert?.initAttributeData()
            this.$refs.skuAlert?.setDefaultSku()
          })
          this.showSkuAlert = true
        }
      },
      //获取购物列表
      async getShopList(isfirst) {
        uni.showLoading({
          title: '加载中...',
          mask: true,
        })
        const res = await this.$axios({ url: `api/shopping/UserInfo/GetListShoppingCart?_mid=${this.$store.getters.mid}&supportSeckill=true`, data: {} })
        if (res.m === 1 && res?.d?.ShoppingCartList?.length) {
          this.mescroll.endSuccess(10, false)
          uni.hideLoading()
          const cartlist = []
          const setlist = []
          let shopTotalPrice = 0
          let shopTotalBonus = 0
          let shopTotalCount = 0
          let isHaveSeckill = false
          let isHaveNoSeckill = false //是否有非秒杀商品
          this.CheckBonus = res.d.CheckBonus
          for (let i = 0; i < res.d.ShoppingCartList.length; i++) {
            const arr = res.d.ShoppingCartList[i]
            arr.discountStr = ''
            arr.couponarry = [] // 有优惠去获取商户的券
            if (arr.PromotionTypeList != null) {
              let discountStr = ''
              const discountID = []
              const couponarry = []
              for (const promotion in arr.PromotionTypeList) {
                const itemPro = arr.PromotionTypeList[promotion]
                if (itemPro.PromotionType == 200) {
                  couponarry.push(itemPro)
                }
                if (itemPro.PromotionType == 300) {
                  discountStr += itemPro.PromotionName
                  discountID.push(itemPro.RefId)
                }
              }
              arr.couponarry = couponarry
              arr.discountStr = discountStr
              arr.discountPageUrl = `/v/shopping/productlist?refids=${JSON.stringify(discountID)}`
            }
            if (arr.IsInSeckill) {
              isHaveSeckill = true
            } else {
              isHaveNoSeckill = true
            }
            arr.maxlimit = Math.min(arr.StoreCount, arr.QtyLimit)
            if (arr.OnSaleStatus == 1 && arr.StoreCount > 0 && arr.Status == 1 && arr.Quantity <= arr.StoreCount) {
              if (arr.Quantity >= arr.StoreCount) {
                shopTotalCount += arr.StoreCount
              } else {
                shopTotalCount += arr.Quantity
              }
            }
            arr.Photo = this.$common.isNullOrEmpty(arr.Photo) ? '' : this.$common.formatImgUrl(arr.Photo.replace('//i1.mallcoo.cn/', ''), 146 * 2, 134 * 2, 0, 100, 'jpg')
            arr.Price = arr.Price.toFixed(2)
            arr.Bonus = arr.Bonus.toFixed(0)
            arr.url = `/v/shopping/detail/detail?id=${arr.ProductID}&sid=${arr.ShopID}`
            if (arr.OnSaleStatus == 1 && arr.Status == 1 && arr.StoreCount > 0 && arr.Quantity <= arr.StoreCount) {
              //在售 并且有库存且选中的数量大于库存才计算总价arr.Quantity <= arr.StoreCount
              if (isfirst) {
                arr.ischeckshop = true
                setlist.push(arr.ID)
              }
              if (((arr.ExpensesType & 1) == 1 || arr.ExpensesType == 4) && arr.Price > 0) {
                shopTotalPrice += arr.Price * arr.Quantity
              }
              if (((arr.ExpensesType & 2) == 2 || arr.ExpensesType == 4) && arr.Bonus > 0) {
                shopTotalBonus += arr.Bonus * arr.Quantity
              }
            } // 分类处理数据
            let index = 0
            index = cartlist.findIndex((item) => {
               return item.shopid == arr.ShopID
            })
            index = index > -1 ? index : 0
            if (cartlist.length > 0 && cartlist[index].shopid == arr.ShopID) {
              cartlist[index].shopList.push(arr)
            } else {
              isfirst
                ? cartlist.push({
                    shopid: arr.ShopID,
                    shopList: [],
                    ischeckstore: true,
                  })
                : cartlist.push({
                    shopid: arr.ShopID,
                    shopList: [],
                  })
              cartlist.length != 1 ? (index = cartlist.length - 1) : ''
              cartlist[index].shopList.push(arr)
            }
          } //计算失效商品
          let countdis = 0
          const disablelist = []
          for (const i in cartlist) {
            const secdata = cartlist[i].shopList
            for (const j in secdata) {
              if (secdata[j].OnSaleStatus != 1 || secdata[j].StoreCount < 1 || secdata[j].Status != 1) {
                //下架或者没有库存的时候 禁用冻结时候
                countdis++
                disablelist.push(secdata[j])
              }
            }
          }
          this.disablecoutn = countdis
          this.shopCartList = cartlist
          this.shopTotalBonus = shopTotalBonus.toFixed(0)
          this.shopTotalPrice = shopTotalPrice.toFixed(2)
          this.shopTotalCount = shopTotalCount
          this.disablelist = disablelist
          this.isHaveNoSeckill = isHaveNoSeckill
          if (isHaveSeckill) {
            this.getServerTime()
          }
        } else {
          uni.hideLoading()
          this.mescroll.endSuccess(0, false)
          this.shopCartList = []
        }
      },
      //处理定时器
      handleInterval: function () {
        if (this.intervalStarted) {
          return
        }
        this.intervalStarted = true //todo 开启定时器
        this.timeInterval()
      },
      timeInterval: function () {
        this.setTimeInterval = setInterval(() => {
          this.countdown()
        }, 1000)
      },
      //倒计时处理
      countdown: function () {
        //obj:dom对象 end:过期时间
        const shopCartList = this.shopCartList
        let now = this.serverTime
        for (const i in shopCartList) {
          for (const n in shopCartList[i].shopList) {
            const item = shopCartList[i].shopList[n]
            if (item.IsInSeckill) {
              const endTime = item.SeckillEndTime
              const end = +new Date(this.$common.dateFormat(endTime, 'yyyy/MM/dd HH:mm:ss'))
              if (now < end) {
                item.surTime = shoppingUtil.handleCoutdownTimes(now, end)
              } else {
                item.IsInSeckill = false
              }
            }
            shopCartList[i].shopList[n] = item
          }
        }
        now += 1000
        this.serverTime = now
        this.$forceUpdate()
      },
      //获取服务器时间
      async getServerTime() {
        const res = await this.$axios({ url: `api/shopping/seckill/getservertime`, data: {} })
        if (res.m === 1 && res?.d) {
          this.serverTime = +new Date(this.$common.dateFormat(res.d, 'yyyy/MM/dd HH:mm:ss'))
          this.handleInterval()
        }
      },
      //计算总价
      countTotallparametes: function (shopCartList) {
        let shopTotalPrice = 0
        let shopTotalBonus = 0
        let shopTotalCount = 0
        const deledatearr = []
        for (const i in shopCartList) {
          const data = shopCartList[i].shopList
          for (const j in data) {
            const listdata = data[j]
            if (listdata.OnSaleStatus == 1 && listdata.Status == 1 && listdata.StoreCount > 0 && listdata.Quantity <= listdata.StoreCount) {
              if (((listdata.ExpensesType & 1) == 1 || listdata.ExpensesType == 4) && listdata.Price > 0) {
                if (listdata.ischeckshop) {
                  //选中
                  shopTotalPrice += parseFloat(listdata.Price) * listdata.Quantity
                }
              }
              if (((listdata.ExpensesType & 2) == 2 || listdata.ExpensesType == 4) && listdata.Bonus > 0) {
                if (listdata.ischeckshop) {
                  //选中
                  shopTotalBonus += parseFloat(listdata.Bonus) * listdata.Quantity
                }
              }
              if (listdata.ischeckshop) {
                //选中)
                shopTotalCount += listdata.Quantity
              }
            }
            if (this.isEdit && listdata.ischeckshop) {
              deledatearr.push({
                indexitem: shopCartList[i].shopList[j],
                id: shopCartList[i].shopList[j].ID,
                index: [i, j],
              })
            }
            data[j] = listdata
          }
          shopCartList[i].shopList = data
        }
        this.deleteList = deledatearr
        this.shopTotalBonus = shopTotalBonus.toFixed(0) > 0 ? shopTotalBonus.toFixed(0) : 0
        this.shopTotalPrice = shopTotalPrice.toFixed(2) > 0 ? shopTotalPrice.toFixed(2) : 0.0
        this.shopTotalCount = shopTotalCount > 0 ? shopTotalCount : 0
      },
      //店铺选择
      checkstore: function (e) {
        const storeidx = e.currentTarget.dataset.curstore
        const status = e.currentTarget.dataset.curstatus //当前状态
        const shopCartList = this.shopCartList
        status ? (shopCartList[storeidx].ischeckstore = false) : (shopCartList[storeidx].ischeckstore = true)
        let checkall = true
        for (let i = 0; i < shopCartList.length; i++) {
          const data = shopCartList[i].shopList
          checkall = checkall && shopCartList[i].ischeckstore
          const checkstore = shopCartList[i].ischeckstore
          for (const j in data) {
            const listdata = data[j]
            if (listdata.OnSaleStatus == 1 && listdata.Status == 1 && listdata.StoreCount > 0 && listdata.Quantity <= listdata.StoreCount) {
              if (storeidx == i) {
                listdata.ischeckshop = checkstore
              }
            }
            if (this.isEdit) {
              listdata.ischeckshop = checkstore
            }
            data[j] = listdata
          }
          shopCartList[i].shopList = data
        }
        this.shopCartList = shopCartList
        this.ischeckall = checkall
        this.countTotallparametes(shopCartList) //计算总价格
      },
      storeFunc: function (arr, store) {
        if (arr[store].ischeckstore) {
          arr[store].shopList.forEach((item) => {
            item.ischeckshop = false
          })
        } else {
          arr[store].shopList.forEach((item) => {
            item.ischeckshop = true
          })
        }
        arr[store].ischeckstore = !arr[store].ischeckstore
        return arr
      },
      //编辑状态删除某项
      editDelete: function (shopCartList, storeidx, shopidx) {
        const data = this.deleteList
        if (data.length < 1) {
          data.push({
            indexitem: shopCartList[storeidx].shopList[shopidx],
            id: shopCartList[storeidx].shopList[shopidx].ID,
            index: [storeidx, shopidx],
          })
        } else {
          let ishave = false
          for (const i in data) {
            const idstr = data[i].id
            if (shopCartList[storeidx].shopList[shopidx].ID == idstr) {
              ishave = true
              data.splice(i, 1)
              break
            }
          }
          if (!ishave) {
            data.push({
              indexitem: shopCartList[storeidx].shopList[shopidx],
              id: shopCartList[storeidx].shopList[shopidx].ID,
              index: [storeidx, shopidx],
            })
          }
        }
        this.deleteList = data
      },
      //商品选择
      checkshop: function (e) {
        const storeidx = e.currentTarget.dataset.curstore
        const shopidx = e.currentTarget.dataset.curshop
        const shopCartList = this.shopCartList
        const status = e.currentTarget.dataset.curstatus //当前状态
        status ? (shopCartList[storeidx].shopList[shopidx].ischeckshop = false) : (shopCartList[storeidx].shopList[shopidx].ischeckshop = true)
        status ? '' : (shopCartList[storeidx].ischeckstore = false)
        this.shopFunc(shopCartList, storeidx, shopidx)
        this.ischeckallshop(shopCartList)
        this.shopCartList = shopCartList
        // 计算总价
        this.countTotallparametes(shopCartList) //选中删除项
      },
      shopFunc: function (arr, store, stop) {
        //若全部选中 店铺选中 否则店铺不选中
        const notcheck = arr[store].shopList.find((item) => {
          return item.ischeckshop == false
        })
        arr[store].ischeckstore = !notcheck
        return arr
      },
      // 全选
      checkallbtn: function () {
        let ischeckall = this.ischeckall
        let shopCartList = this.shopCartList
        shopCartList = this.checkallFun(shopCartList)
        ischeckall = !ischeckall
        this.shopCartList = shopCartList
        this.ischeckall = ischeckall
        this.countTotallparametes(shopCartList) //计算总价
      },
      checkallFun: function (arr) {
        const ischeckall = this.ischeckall
        if (ischeckall) {
          arr.forEach((store) => {
            store.ischeckstore = false
            store.shopList.forEach((shop) => {
              if (shop.OnSaleStatus == 1 && shop.Status == 1 && shop.StoreCount > 0 && shop.Quantity <= shop.StoreCount) {
                shop.ischeckshop = false
              }
            })
          })
        } else {
          arr.forEach((store) => {
            store.ischeckstore = true
            store.shopList.forEach((shop) => {
              if (shop.OnSaleStatus == 1 && shop.Status == 1 && shop.StoreCount > 0 && shop.Quantity <= shop.StoreCount) {
                shop.ischeckshop = true
              }
            })
          })
        }
        return arr
      },
      //检查是否全部选中
      ischeckallshop: function (arr) {
        let ischeckall = this.ischeckall
        const notcheckall = arr.find((item) => {
          return item.ischeckstore == false
        })
        ischeckall = !notcheckall
        this.ischeckall = ischeckall
      },
      //数量获取
      callbackA: function (e, e1) {
        const storeidx = e.curstore
        const shopidx = e.curshop
        const quantity = parseInt(e1.detail.count)
        const nowdata = this.shopCartList[storeidx].shopList[shopidx]
        const oldquantity = nowdata.Quantity
        if (quantity != 0 && quantity != oldquantity && nowdata.OnSaleStatus == 1 && nowdata.Status == 1 && nowdata.StoreCount > 0) {
          this.updateQuantity(storeidx, shopidx, quantity)
        }
      },
      //更新购物车数量
      async updateQuantity(storeidx, shopidx, quantity) {
        const shopCartList = this.shopCartList
        const data = shopCartList[storeidx].shopList[shopidx]
        shopCartList[storeidx].shopList[shopidx] = data // if (quantity < 1 ){
        if (quantity > data.StoreCount) {
          this.$common.showToast('当前商品已超出库存')
          return
        }
        if (quantity > data.QtyLimit) {
          this.$common.showToast('当前商品已到达购买上限')
          return
        }
        const oldquantity = data.Quantity
        const id = this.shopCartList[storeidx].shopList[shopidx].ID
        const url = 'api/shopping/UserInfo/UpdateQuantityShoppingCart?_mid=' + this.$store.getters.mid + '&id=' + id + '&quantity=' + quantity
        const res = await this.$axios({ url: url, data: {} })
        if (res.m === 1) {
          const margin = quantity - oldquantity
          data.Quantity = quantity
          if (shopCartList[storeidx].shopList[shopidx].ischeckshop) {
            const shopTotalPrice = parseFloat(this.shopTotalPrice) + parseFloat(data.Price) * margin
            const shopTotalBonus = parseFloat(this.shopTotalBonus) + parseFloat(data.Bonus) * margin
            const shopTotalCount = this.shopTotalCount + margin
            this.shopTotalPrice = shopTotalPrice.toFixed(2)
            this.shopTotalBonus = shopTotalBonus.toFixed(0)
            this.shopTotalCount = shopTotalCount
          }
          this.shopCartList = shopCartList
        } else {
          this.shopCartList = shopCartList
          this.$common.showToast(res?.e || '更新失败')
        }
      },
      //显示规格
      shownormFun: function (e) {
        var currentdata = e.currentTarget.dataset.currentdata
        var nowcurrentindexs = e.currentTarget.dataset.nowcurrentindexs
        this.getdetail(currentdata.ProductID, {
          propertyValueIds: currentdata.PropertyValueIds,
        })
        this.shopItemdata = currentdata
        this.nowcurrentindexs = nowcurrentindexs
      },
      //确认更改所选规格
      async makesurechoose() {
        const currentindex = this.nowcurrentindexs
        const propertyValuesid = this.chooseIdarr.join(',')
        const dealdata = this.shopCartList[currentindex[0]].shopList
        const olddata = dealdata[currentindex[1]]
        const data = this.shopItemdata
        const productid = olddata.ProductID
        const shopid = olddata.ShopID
        const id = olddata.ID //选中规格与当前规格相同直接关闭规格弹框
        if (olddata.PropertyValueIds === propertyValuesid) {
          this.showSkuAlert = false
          return
        }
        const quantity = olddata.Quantity
        const nowprice = this.$common.isNullOrEmpty(data.SkuPrice) ? 0 : data.SkuPrice
        const nowBonus = this.$common.isNullOrEmpty(data.Bonus) ? 0 : data.Bonus
        const url = 'api/shopping/UserInfo/UpdateSku?_mid=' + this.$store.getters.mid + '&productID=' + productid + '&shopID=' + shopid + '&id=' + id + '&propertyvalueIds=' + propertyValuesid + '&quantity=' + quantity
        const res = await this.$axios({ url: url, data: {} })
        if (res.m === 1) {
          olddata.StoreCount = data.StoreCount
          olddata.minLimit = olddata.StoreCount < 1 ? 0 : 1
          olddata.QtyLimit = this.$common.isNullOrEmpty(olddata.QtyLimit) ? olddata.StoreCount : olddata.QtyLimit
          olddata.maxlimit = olddata.StoreCount < 1 ? 0 : Math.min(olddata.StoreCount, olddata.QtyLimit) //如果选择规格后现有购物车里面有当前规格则合并，没有则执行以下操作
          let iscontainNowPropertys = false
          let sameIndex = 0
          let checkshopIsChoose = false
          let isallCheck = false
          let quantityNew = 0 // 当前选中的商品 ProductID 与列表中的ProductID相同 并且当前选中的 PropertyValueIds 与当前列表中的PropertyValueIds相同，则认定为选中的规格与当前列表有相同规格的商品 需要合并
          for (const m in dealdata) {
            if (dealdata[m].ProductID == dealdata[currentindex[1]].ProductID && dealdata[m].PropertyValueIds == propertyValuesid) {
              iscontainNowPropertys = true
              sameIndex = m
              quantityNew += dealdata[m].Quantity
              if (dealdata[m].ischeckshop || olddata.ischeckshop) {
                checkshopIsChoose = true
              }
              if (dealdata[m].ischeckshop && olddata.ischeckshop) {
                isallCheck = true
              }
            }
          }
          const oldprice = this.$common.isNullOrEmpty(olddata.Price) ? 0 : olddata.Price
          const oldBonus = this.$common.isNullOrEmpty(olddata.Bonus) ? 0 : olddata.Bonus
          const marginprice = nowprice - oldprice
          const marginBouns = nowBonus - oldBonus
          if (olddata.ischeckshop) {
            const shopTotalPrice = parseFloat(this.shopTotalPrice) + parseFloat(marginprice) * quantity
            const shopTotalBonus = parseFloat(this.shopTotalBonus) + parseFloat(marginBouns) * quantity
            this.shopTotalPrice = shopTotalPrice.toFixed(2)
            this.shopTotalBonus = shopTotalBonus.toFixed(0)
          }
          if (checkshopIsChoose && !isallCheck) {
            const shopTotalPrice = parseFloat(this.shopTotalPrice) + (olddata.ischeckshop ? parseFloat(nowprice) * quantityNew : parseFloat(nowprice) * quantity)
            const shopTotalBonus = parseFloat(this.shopTotalBonus) + (olddata.ischeckshop ? parseFloat(nowBonus) * quantityNew : parseFloat(nowBonus) * quantity)
            this.shopTotalPrice = shopTotalPrice.toFixed(2)
            this.shopTotalBonus = shopTotalBonus.toFixed(0)
            this.shopTotalCount = this.shopTotalCount + (olddata.ischeckshop ? quantityNew : quantity)
          }
          olddata.Price = nowprice
          olddata.Bonus = nowBonus
          olddata.IsInSeckill = data.IsInSeckill
          olddata.SeckillBeginTime = data.SeckillBeginTime
          olddata.SeckillEndTime = data.SeckillEndTime
          olddata.SeckillID = data.SeckillID
          if (iscontainNowPropertys) {
            this.shopCartList[currentindex[0]].shopList[sameIndex].ischeckshop = checkshopIsChoose
            this.shopCartList[currentindex[0]].shopList[sameIndex].Quantity = quantity + quantityNew
            this.shopCartList[currentindex[0]].shopList[sameIndex].ID = this.shopCartList[currentindex[0]].shopList[currentindex[1]].ID
            this.shopCartList[currentindex[0]].shopList.splice(currentindex[1], 1)
          } else {
            olddata.PropertyValueNames = this.chooseStr
            olddata.PropertyValueIds = propertyValuesid
            this.shopCartList[currentindex[0]].shopList[currentindex[1]] = olddata
          }
          if (iscontainNowPropertys) {
            var shoplistnew = this.shopFunc(this.shopCartList, currentindex[0])
            this.ischeckallshop(shoplistnew)
            this.shopCartList = shoplistnew
          }
          if (data.IsInSeckill) {
            this.getServerTime()
          }
          this.shownorm = false // //确认更改以后如果在售默认数量为1
        } else {
          this.$common.showToast(res?.e || '更新失败')
        }
      },
      //商品规格更改后去重 // 目前不做处理
      //编辑
      cartedit: function () {
        const isEdit = !this.isEdit
        if (isEdit) {
          this.ischeckall = true
          this.deleteList = []
          this.checkallbtn() //点击编辑会默认全部未选中此时不计算价格
        } else {
          //编辑模式选中失效商品后点击完成需要把选中去掉
          const shopCartList = this.shopCartList
          for (const i in shopCartList) {
            const data = shopCartList[i].shopList
            let shopindex = 0
            for (const j in data) {
              const listdata = data[j]
              if (listdata.OnSaleStatus != 1 || listdata.Status != 1 || listdata.StoreCount < 1 || listdata.Quantity > listdata.StoreCount) {
                listdata.ischeckshop = false
                shopindex++
              }
              data[j] = listdata
            }
            if (shopindex == data.length) {
              shopCartList[i].ischeckstore = false
            }
            shopCartList[i].shopList = data
          }
          this.shopCartList = shopCartList
        }
        this.isEdit = isEdit
      },
      //删除
      deleteBtn: function (e) {
        const count = this.deleteList.length
        if (count < 1) {
          return
        }
        this.$showModal({
          name: 'mcModal',
          title: `确定删除这${count}件商品吗?`,
          confirmText: '删除',
          success: (res1) => {
            if (res1.confirm) {
              this.hideRefuseConModal(1)
            }
          },
        })
      },
      //一键清理失效商品
      dealdisabledBtn: function () {
        if (this.disablecoutn > 0) {
          this.$showModal({
            name: 'mcModal',
            title: `确定删除这${this.disablecoutn}件商品吗?`,
            confirmText: '删除',
            success: (res1) => {
              if (res1.confirm) {
                this.hideRefuseConModal(2)
              }
            },
          })
        }
      },
      async hideRefuseConModal(deletedType) {
        if (deletedType === 2) {
          //一键删除失效商品
          const res = await this.$axios({ url: `api/shopping/UserInfo/OneClearFail?_mid=${this.$store.getters.mid}`, data: {} })
          if (res.m === 1) {
            const data = this.shopCartList
            const deepData = JSON.parse(JSON.stringify(data))
            const disbelid = []
            for (let i = deepData.length - 1; i >= 0; i--) {
              const secdata = deepData[i].shopList
              for (let j = secdata.length - 1; j >= 0; j--) {
                if (secdata[j].Status != 1 || secdata[j].OnSaleStatus != 1 || secdata[j].StoreCount < 1) {
                  //下架或者没有库存的时候
                  data[i].shopList.splice(j, 1)
                  disbelid.push(secdata[j].ID)
                }
              }
              if (data[i].shopList.length < 1) {
                data.splice(i, 1)
              }
            } // 编辑选中的删除数组中是否包含失效商品如果清理了需要从编辑的删除数组中删除
            for (const i in disbelid) {
              const letfid = disbelid[i]
              for (const j in this.deleteList) {
                const id = this.deleteList[j].id
                if (id == letfid) {
                  this.deleteList.splice(j, 1)
                }
              }
            }
            this.shopCartList = data
            this.disablecoutn = 0
            this.deletedType = 1
            if (data.length < 1) {
              this.shopCartList = []
              this.mescroll.endSuccess(0, false)
            }
          }
        }
        if (deletedType === 3) {
          //左滑删除
          this.countdeledataparamets(this.deletedlistLeft)
          for (const i in this.deleteList) {
            //编辑数组冲删除此项
            const id = this.deleteList[i].id
            if (this.deletedlistLeft.length > 0) {
              const letfid = this.deletedlistLeft[0].id
              if (id == letfid) {
                this.deleteList.splice(i, 1)
              }
            }
          }
          for (const i in this.disablelist) {
            //失效商品中删除此项
            const id = this.disablelist[i].ID
            if (this.deletedlistLeft.length > 0) {
              const letfid = this.deletedlistLeft[0].id
              if (id == letfid) {
                this.disablelist.splice(i, 1)
              }
            }
          }
          this.deletedlistLeft = []
          this.disablecoutn = this.disablelist.length
        }
        if (deletedType === 1) {
          //编辑选中删除
          this.countdeledataparamets(this.deleteList)
          this.deletedlistLeft = []
        }
      },
      // 左滑删除 跟编辑模式选中删除
      async countdeledataparamets(arr) {
        //编辑后的删除按钮
        let id = ''
        const count = arr.length
        let nowprice = 0.0
        let nowbonus = 0
        let nowcount = 0
        if (count == 1) {
          id = arr[0].id
          nowprice = arr[0].indexitem.Price * arr[0].indexitem.Quantity
          nowbonus = arr[0].indexitem.Bonus * arr[0].indexitem.Quantity
          nowcount = arr[0].indexitem.Quantity
        } else {
          for (const i in arr) {
            id += arr[i].id + (i == count - 1 ? '' : ',')
            nowprice += arr[i].indexitem.Price * arr[i].indexitem.Quantity
            nowbonus += arr[i].indexitem.Bonus * arr[i].indexitem.Quantity
            nowcount += arr[0].indexitem.Quantity
          }
        }
        const res = await this.$axios({ url: `api/shopping/UserInfo/deleteShoppingCart?_mid=${this.$store.getters.mid}&ids=${id}`, data: {} })
        if (res.m === 1) {
          const data = this.shopCartList
          const deledata = arr
          for (const g in deledata) {
            const firdata = deledata[g].id
            for (const i in data) {
              const shoplist = data[i].shopList
              for (const j in shoplist) {
                const secdata = shoplist[j]
                if (firdata == secdata.ID) {
                  shoplist.splice(j, 1)
                }
              }
              if (shoplist.length < 1) {
                data.splice(i, 1)
              }
            }
          }
          let isHaveNoSeckill = false //是否有非秒杀商品
          for (const i in data) {
            const shoplist = data[i].shopList
            for (const j in shoplist) {
              if (!shoplist[j].IsInSeckill) {
                isHaveNoSeckill = true
              }
            }
          }
          if (data.length < 1) {
            this.isEdit = false
            this.ischeckall = false
            this.isHaveNoSeckill = isHaveNoSeckill
          }
          let shopTotalPrice = parseFloat(this.shopTotalPrice)
          let shopTotalBonus = parseFloat(this.shopTotalBonus)
          let shopTotalCount = this.shopTotalCount
          if (this.deletedType == 3 && arr.length > 0 && arr[0].indexitem.ischeckshop) {
            //不是编辑模式并且是左滑删除没有选中的商品时候 1编辑删除 2 失效商品删除 3 左滑删除
            shopTotalPrice = parseFloat(this.shopTotalPrice) - parseFloat(nowprice)
            shopTotalBonus = parseFloat(this.shopTotalBonus) - parseFloat(nowbonus)
            shopTotalCount = this.shopTotalCount - nowcount
          }
          if (this.deletedType == 2 || this.deletedType == 1) {
            shopTotalPrice = parseFloat(this.shopTotalPrice) - parseFloat(nowprice)
            shopTotalBonus = parseFloat(this.shopTotalBonus) - parseFloat(nowbonus)
            shopTotalCount = this.shopTotalCount - nowcount
          }
          this.shopCartList = data
          this.shopTotalPrice = shopTotalPrice > 0 ? shopTotalPrice.toFixed(2) : 0.0
          this.shopTotalBonus = shopTotalBonus > 0 ? shopTotalBonus.toFixed(0) : 0
          this.shopTotalCount = shopTotalCount > 0 ? shopTotalCount : 0
          if (data.length < 1) {
            this.shopCartList = []
            this.mescroll.endSuccess(0, false)
          }
        }
      },
      //结算
      settleBtn() {
        if (this.CheckBonus && this.userBouns < this.shopTotalBonus) {
          this.$showModal({
            name: 'bounsModal',
            title: '',
            showCancel: true, // 是否显示取消按钮
            cancelText: '关闭',
            showConfirm: false, // 是否显示确定按钮
            success: (res1) => {},
          })
        } else {
          const idlist = []
          for (const i in this.shopCartList) {
            for (const j in this.shopCartList[i].shopList) {
              const data = this.shopCartList[i].shopList[j]
              if (data.ischeckshop && data.OnSaleStatus == 1 && data.StoreCount > 0 && data.Status == 1) {
                idlist.push(data.ID)
              }
            }
          }
          let url = `/v/shopping/order/confirm?shoppingCartIdsStr=${idlist.join(',')}&propertyValueIds=0`
          if (this.channelCode) {
            url += 'channelCode=' + this.channelCode
          }
          this.$common.goRoutePage({ url })
        }
      },
      //获取元素自适应后的实际宽度
      getEleWidth: function (w) {
        let real = 0
        try {
          const res = uni.getSystemInfoSync().windowWidth
          const scale = 750 / 2 / (w / 2) //以宽度750px设计稿做宽度的自适应
          real = Math.floor(res / scale)
          return real
        } catch (e) {
          return false
        }
      },
      initEleWidth: function () {
        const query = uni.createSelectorQuery()
        query.select('#w').boundingClientRect()
        query.exec((res) => {
          this.delBtnWidth = res[0].width
        })
      },
      touchS: function (e) {
        if (e.touches.length == 1) {
          //设置触摸起始点水平方向位置
          this.startX = e.touches[0].clientX
        }
      },
      touchM: function (e) {
        if (e.touches.length == 1) {
          //手指移动时水平方向位置
          const moveX = e.touches[0].clientX //手指起始点位置与移动期间的差值
          const disX = this.startX - moveX
          let txtStyle = ''
          if (disX == 0 || disX < 0) {
            //如果移动距离小于等于0，说明向右滑动，文本层位置不变
            txtStyle = 'left:0px'
          } else if (disX > 0) {
            txtStyle = `transform: translateX(-${disX}px)`
          } //获取手指触摸的是哪一项
          const storeidx = e.currentTarget.dataset.storeidx
          const shopidx = e.currentTarget.dataset.shopidx //
          const list = this.shopCartList
          list[storeidx].shopList[shopidx].txtStyle = txtStyle //更新列表的状态
          this.shopCartList = list
        }
      },
      touchE: function (e) {
        if (e.changedTouches.length == 1) {
          //手指移动结束后水平位置
          const endX = e.changedTouches[0].clientX //触摸开始与结束，手指移动的距离
          const disX = this.startX - endX
          const delBtnWidth = this.delBtnWidth //如果距离小于删除按钮的1/2，不显示删除按钮
          const txtStyle = disX > delBtnWidth / 2 ? `transform: translateX(-${delBtnWidth}px)` : `transform: translateX(0px)` //获取手指触摸的是哪一项
          const storeidx = e.currentTarget.dataset.storeidx
          const shopidx = e.currentTarget.dataset.shopidx
          const shopCartList = this.shopCartList
          shopCartList[storeidx].shopList[shopidx].txtStyle = txtStyle //更新列表的状态
          this.shopCartList = shopCartList
        }
      },
      swipeClick(e, indexarr) {
        const { content } = e
        if (content.text === '删除') {
          this.delShopItem(indexarr)
        }
      },
      delShopItem: function (e) {
        //获取手指触摸的是哪一项
        const storeidx = e[0]
        const shopidx = e[1]
        const shopCartList = this.shopCartList //编辑和结算的都要删除
        const deleteList = []
        deleteList.push({
          indexitem: shopCartList[storeidx].shopList[shopidx],
          id: shopCartList[storeidx].shopList[shopidx].ID,
          index: [storeidx, shopidx],
        })
        this.deletedlistLeft = deleteList
        if (this.deletedlistLeft.length > 0) {
          this.$showModal({
            name: 'mcModal',
            title: `确定删除这${this.deletedlistLeft.length}件商品吗?`,
            confirmText: '删除',
            success: (res1) => {
              if (res1.confirm) {
                this.hideRefuseConModal(3)
              }
            },
          })
        }
      },
      //sku 选择，取消
      cancleSkuAlert() {
        this.showSkuAlert = false
      },
      //选中的sku 数据
      chooseSkuObjFuc(e) {
        this.chooseSkuObj = e
        this.chooseIdarr = e.chooseIdarr
        this.chooseStr = e.chooseStr
        this.shopItemdata = e.skuObj
        if (e.isSure) {
          this.makesurechoose()
        }
      },
    },
  }
</script>
<style>
  page {
    background: #f8f8f8;
    min-height: 100vh;
  }
</style>
<style lang="scss" scoped>
  .hadshop {
    padding: 0 32rpx;
    padding-bottom: var(--safe-bottom);
    .edit {
      height: 80rpx;
      line-height: 80rpx;
      text-align: right;

      text {
        font-size: 28rpx;
        color: $theme-color;
      }
    }

    .store-item {
      // background: #fff;

      .store-tit {
        height: 80rpx;
        background: $bg-gray-color;
        color: #444;
        font-size: 24rpx;
        display: flex;
        align-items: center;
        justify-content: space-between;
        padding-right: 24rpx;

        .box_flex {
          width: calc(100% - 104rpx);
        }
        // .checkBtn {
        //   margin: 0 12rpx;
        // }
        .tit-text {
          display: inline-block;
          margin-right: 10rpx;
          vertical-align: top;
          margin-top: 20rpx;
          max-width: 80%;
        }
        .counpbtn {
          background: #ffefd4;
          border-radius: 28rpx;
          color: $theme-color;
          font-weight: bold;
          font-size: 24rpx;
          text-align: center;
          width: 104rpx;
          line-height: 40rpx;
        }
      }
      .discountbox {
        padding-left: 80rpx;
        padding-bottom: 20rpx;
        display: flex;
        flex-direction: row;
        background: $bg-gray-color;

        .symbolbox {
          border-radius: 4rpx;
          width: 56rpx;
          height: 30rpx;
          background: #f76a49;
          font-size: 20rpx;
          opacity: 0.96;
          color: #fff;
          text-align: center;
          padding-top: 5rpx;
        }
        .word {
          margin-left: 15rpx;
          font-size: 24rpx;
          color: #444444;
          overflow: hidden;
          text-overflow: ellipsis; //超出部分以省略号显示
          white-space: nowrap;
          width: 500rpx;
        }
        .dfr {
          padding-top: 5rpx;
        }
      }

      .shop-list {
        border-radius: 0 0 16rpx 16rpx;
        overflow: hidden;
        background: #fff;
        .sItem {
          position: relative;

          &:not(:first-child):after {
            content: '';
            display: block;
            height: 2rpx;
            background: $bg-gray-color;
            position: absolute;
            left: 20rpx;
            right: 0;
            top: 0;
            z-index: 5;
          }
        }
        .shop-item {
          position: relative;
          overflow: hidden;
          width: 100%;
          transition: transform 0.2s;
          &:nth-last-of-type(1) {
            border: none;
            .del {
              border-radius: 0 0 20rpx 0;
            }
          }
          .item-box {
            background: #fff;
            display: flex;
            align-items: center;
            .leftbox {
              width: 200rpx;
              display: flex;
              align-items: center;
              .checkBtn {
                margin: 0 12rpx;
              }
              .shop-img {
                width: 152rpx;
                height: 152rpx;
                image {
                  width: 152rpx;
                  height: 152rpx;
                  border-radius: 16rpx;
                }
              }
            }

            .shop-infor {
              padding: 14rpx 0;
              display: flex;
              flex-direction: column;
              margin-left: 30rpx;
              width: calc(100% - 240rpx);
              .name {
                font-size: 14px;
                color: #444;
                line-height: 14px;
                overflow: hidden;
                text-overflow: ellipsis;
                display: -webkit-box;
                -webkit-box-orient: vertical;
                -webkit-line-clamp: 2;
                max-height: 28px;
                word-break: break-all;
              }
              .norm {
                display: inline-block;
                height: 40rpx;
                line-height: 40rpx;
                text-align: center;
                color: #999;
                background: #eee;
                font-size: 24rpx;
                border-radius: 28rpx;
                margin: 14rpx 0;
                padding: 0 30rpx 0 20rpx;
                position: relative;
                max-width: 88rpx;
                .righticon {
                  position: absolute;
                  top: 16rpx;
                  right: 14rpx;
                  &::before {
                    content: '';
                    display: block;
                    position: absolute;
                    top: 0;
                    left: -5rpx;
                    width: 1rpx;
                    height: 8rpx;
                    background: #ccc;
                    transform: rotate(-45deg);
                  }
                  &::after {
                    content: '';
                    display: block;
                    position: absolute;
                    top: 0;
                    left: 0;
                    width: 1rpx;
                    height: 8rpx;
                    background: #ccc;
                    transform: rotate(45deg);
                  }
                }
              }

              .price-num {
                display: flex;
                align-items: center;
                justify-content: space-between;
                .price {
                  color: $theme-color;
                  font-size: 28rpx;
                  line-height: 40rpx;
                }
                .oldprice {
                  text-decoration: line-through;
                  color: #999;
                  margin-left: 8rpx;
                  font-size: 24rpx;
                }
                .noshoptips {
                  color: $redtip-color;
                  font-size: 24rpx;
                  z-index: 666;
                  line-height: 40rpx;
                }
              }
            }

            &.move {
              z-index: 5;
              transition: left 0.2s ease-in-out;
            }
            &.del {
              width: 180rpx;
              z-index: 4;
              right: 0;
              top: 0;
              position: absolute;
              line-height: 210rpx;
              font-size: 28rpx;
              background: #f76a49;
              color: #fff;
              text-align: center;
            }
          }
          &.noenough-shop {
            .checkBtn {
              .checkcircle {
                background: none;
                border: none;
                pointer-events: none;
              }
            }
          }
          &.no-shop {
            &::after {
              display: block;
              content: '';
              width: 686rpx;
              height: 220rpx;
              position: absolute;
              top: 0;
              left: 0;
              background: rgba(255, 255, 255, 0.3);
              z-index: 99;
            }
            .checkBtn {
              .checkcircle {
                background: none;
                border: none;
                pointer-events: none;
              }
            }
          }
        }
      }
    }
  }
  .checkBtn {
    display: inline-block;
    width: 64rpx;
    height: 64rpx;
    .checkcircle {
      width: 40rpx;
      height: 40rpx;
      border-radius: 20rpx;
      border: 1rpx solid #ccc;
      margin: 12rpx auto;
    }
    &.checked {
      .checkcircle {
        background: $theme-color;
        position: relative;
        border: 1rpx solid $theme-color;
        &::after {
          display: block;
          content: '';
          width: 8rpx;
          height: 20rpx;
          border-color: #fff;
          border-style: solid;
          border-width: 0 5rpx 4rpx 0;
          transform: rotate(45deg);
          position: absolute;
          top: 4rpx;
          left: 14rpx;
        }
      }
    }
  }

  .fixb_btn {
    border-top: 1rpx solid $bg-gray-color;
    z-index: 999;
    .checkall {
      text-align: center;
      margin-left: 12rpx;
      .checkBtn {
      }

      text {
        display: block;
        font-size: 20rpx;
        color: #999;
        margin-top: -10rpx;
      }
    }

    .checkall-r {
      .allprice {
        text-align: right;
        margin-right: 16rpx;
        margin-top: 8rpx;

        .price {
          font-size: 22rpx;
          color: #999;

          text {
            font-size: 30rpx;
            color: $theme-color;
            font-weight: bold;
          }
        }

        .tips {
          display: block;
          font-size: 20rpx;
          color: #999;
          margin-top: 10rpx;
        }
      }

      button {
        width: 200rpx;
        font-size: 32rpx;
        padding: 0;
        &.settle {
        }
        &.disabled {
          background: $gray-100;
        }
      }
    }
    .delete-r {
      .del-tips {
        color: $theme-color;
        font-size: 26rpx;
        line-height: 80rpx;
        margin-right: 20rpx;
        text-align: right;
      }
      button {
        width: 200rpx;
        background: #f76a49;
        color: #fff;
        &.disabled {
          background: $gray-100;
        }
      }
    }
  }

  .normAlert {
    position: fixed;
    top: 0;
    left: 0;
    z-index: 9999;
    width: 100%;
    height: 100%;
    .normask {
      background: rgba(0, 0, 0, 0.6);
      position: fixed;
      top: 0;
      left: 0;
      z-index: 1000;
      width: 100%;
      height: 100%;
    }

    .main {
      width: 100%;
      position: absolute;
      left: 0;
      bottom: -100%;
      padding: 32rpx;
      padding-bottom: calc(100rpx + var(--safe-bottom));
      background: #ffffff;
      border-radius: 24rpx 24rpx 0 0;
      z-index: 1001;
      &.movetop {
        animation: movetop 0.5s forwards;
      }
      &.movedown {
        animation: movedown 0.5s forwards;
      }
      .close {
        position: absolute;
        top: 30rpx;
        right: 20rpx;
        width: 50rpx;
        height: 50rpx;
        &:before,
        &:after {
          position: absolute;
          left: 20rpx;
          content: ' ';
          height: 42rpx;
          width: 2rpx;
          background-color: #999;
        }
        &:before {
          transform: rotate(45deg);
        }
        &:after {
          transform: rotate(-45deg);
        }
      }
    }

    .top {
      display: flex;
      align-items: center;
      padding-bottom: 32rpx;
      border-bottom: 1px solid $bg-gray-color;

      .top-l {
        width: 160rpx;
        height: 160rpx;
        border-radius: 16rpx;
        image {
          width: 160rpx;
          height: 160rpx;
          border-radius: 16rpx;
        }
      }

      .top-r {
        margin-left: 20rpx;
        .tit {
          font-size: 32rpx;
          color: #444;
          margin-bottom: 10rpx;
        }
        .hascheck {
          font-size: 24rpx;
          color: #444;
          text {
            font-size: 22rpx;
            color: #999;
            margin-right: 10rpx;
          }
        }
      }
    }

    .items {
      min-height: 400rpx;
      .item {
        padding-top: 32rpx;
        .item-h3 {
          font-size: 28rpx;
          color: #666;
          line-height: 50rpx;
          .f_tipcolor {
            margin-left: 20rpx;
          }
        }
        .item-box {
          &.colorlist {
            .color {
              float: left;
              background: #eeeeee;
              padding: 0 35rpx;
              line-height: 56rpx;
              border-radius: 28rpx;
              font-size: 28rpx;
              color: #444444;
              border: 1px solid #eeeeee;
              margin: 14rpx;
              &.active {
                background: rgba(245, 166, 35, 0.08);
                border: 1px solid $theme-color;
                color: $theme-color;
              }
              &.disabled {
                opacity: 0.3;
                text-decoration: line-through;
              }
            }
          }
        }
      }
    }
    .fixb_btn {
      position: absolute;
      padding-bottom: var(--safe-bottom);
    }
  }
  @keyframes movetop {
    0% {
      bottom: -100%;
    }
    100% {
      bottom: 0;
    }
  }
  @keyframes movedown {
    0% {
      bottom: 0;
    }
    100% {
      bottom: -100%;
    }
  }

  .error-modal {
    padding: 32rpx 0;
    .content {
      margin-top: 30rpx;
      .con {
        font-size: 32rpx;
        color: $theme-color;
        text-align: center;
        line-height: 32rpx;
      }
    }
    .model-btn {
      padding: 32rpx 0 50rpx;
      text-align: center;
      button {
        display: inline-block;
        width: 232rpx;
        height: 80rpx;
        line-height: 80rpx;
        border-radius: 40rpx;
        background: #f8f8f8;
        color: $gray-500;
        border: 1rpx solid rgba(5, 5, 5, 0.1);
      }
    }
  }
  .normAlert .main {
    padding-bottom: calc(100rpx + var(--safe-bottom)) !important;
  }
  .mask {
    z-index: 1000;
  }
  /*弹框*/
  .poppay_panel {
    transition: bottom 0.5s ease;
    height: calc(764rpx + var(--safe-bottom));
    border-radius: 30rpx 30rpx 0 0;
    background-color: $block-bg-white;
    position: fixed;
    bottom: -100%;
    left: 0;
    right: 0;
    z-index: 1000;
    padding-bottom: var(--safe-bottom);

    .tit {
      text-align: center;
      font-size: $h3-font-size;
      line-height: 32rpx;
      color: $gray-500;
      position: relative;
      padding: 30rpx 0;
      .closebtn {
        display: block;
        position: absolute;
        top: 16rpx;
        right: 16rpx;
        width: 60rpx;
        line-height: 60rpx;
        text-align: center;
        color: $gray-300;
        z-index: 101;
        font-size: 50rpx;
      }
    }

    .discon {
      padding: 32rpx 0;
      .item {
        margin-bottom: 28rpx;
        font-size: 28rpx;
        .dtit {
          margin-bottom: 16rpx;
          padding: 0 32rpx;
          font-size: 26rpx;
          color: #999999;
        }
        .lineContainer {
          display: flex;
          flex-direction: row;
          justify-content: space-between;
          .acon {
            padding: 0 0 0 32rpx;
          }
          .dfr {
            padding-right: 30rpx;
            padding-top: 8rpx;
          }
        }
        .acon {
          padding: 0 32rpx;
        }
        .con {
          .bar {
            background: #fff;
            box-shadow: 0 0 32rpx 0 rgba(0, 0, 0, 0.06);
            border-radius: 16rpx;
            padding: 44rpx 20rpx;
            margin-top: 16rpx;
            justify-content: space-between;
            .rightbox {
              border-right: 1rpx solid #e8e8f1;
              display: flex;
              flex-direction: column;
              margin-right: 20rpx;
              padding-right: 20rpx;
              width: 150rpx;
              .rightbox-top {
                display: flex;
                color: $theme-color;
                margin-bottom: 10rpx;
                justify-content: center;
                .top-sign {
                  font-size: 28rpx;
                  padding-top: 10rpx;
                }
                .top-money {
                  font-size: 60rpx;
                  font-weight: bold;
                }
                .top-moneys {
                  font-size: 40rpx;
                  font-weight: bold;
                }
                .top-dismoney {
                  font-size: 28rpx;
                  padding-top: 28rpx;
                  margin-left: 5rpx;
                }
              }
              .top-status--gray {
                color: #999;
              }
              .rightbox-bottom {
                font-size: 20rpx;
                color: #666;
                text-align: center;
              }
            }
            .box_flex {
              max-width: 50%;
            }
            .archname {
              color: #444;
              font-size: 28rpx;
              margin-bottom: 16rpx;
              font-weight: bold;
              @extend %ellipsis;
            }
            .word {
              color: #999;
              font-size: 22rpx;
              @extend %ellipsis;
            }
            .word--red {
              color: #f76a49;
            }
            .getbtn {
              background-image: $btn-bg;
              color: #fff;
              border-radius: 200rpx;
              text-align: center;
              padding: 16rpx 22rpx;
              font-size: 24rpx;
            }
            &.disabled {
              .archname {
                color: #444;
                opacity: 0.5;
              }
              .word {
                color: #444;
                opacity: 0.5;
              }
              .getbtn {
                background-image: none;
                background: $gray-100;
              }
            }
          }
        }
        .dcon {
          height: 520rpx;
          padding: 0 32rpx;
        }
      }
    }
  }
  .sorrypop {
    text-align: center;
    image {
      width: 217rpx;
      height: 163rpx;
      margin: 108rpx auto 37rpx;
    }
    .txt {
      font-size: 28rpx;
    }
  }
  .striketip {
    display: flex;
    align-items: center;
    margin-left: 88rpx;
    padding-top: 32rpx;
    padding-bottom: 8rpx;
    position: relative;
    z-index: 6;
    .tag {
      display: inline-block;
      border-radius: 4rpx;
      color: #f76a49;
      text-align: center;
      padding: 3rpx 5rpx 2rpx;
      margin-right: 16rpx;
      font-size: 20rpx;
      position: relative;
      vertical-align: top;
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
    .countdown {
      color: #999;
      display: flex;
      .days {
        color: #444444;
        margin: 4rpx 6rpx;
        font-weight: bold;
        font-size: 24rpx;
      }
      text {
        border: 1rpx #ccc solid;
        border-radius: 8rpx;
        font-weight: bold;
        padding: 0 3rpx;
        margin: 0 6rpx;
        color: #444;
        width: 36rpx;
        display: inline-block;
        text-align: center;
      }
    }
  }
</style>
