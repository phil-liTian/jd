<template>
  <view>
    <mc-head backdelta="1" homeurl="123123" backgroundValue="rgba(255, 255, 255, 0)"></mc-head>
    <scroll-view class="wrap" scroll-with-animation="true" :scroll-into-view="toView" scroll-y @scroll="pageScroll">
      <view class="normal-body">
        <view class="normal-header">
          <view class="top-header" :style="'background-image: url(' + couponData.Photo + ')'"></view>
          <view class="header-title" v-if="couponData.Name"
            ><text class="name">{{ couponData.Name }}</text></view
          >
          <view class="myorder">
            <view class="bar" @click="gotoOrderList"><text class="uiconfont uicon-order"></text>我的订单</view>
            <view class="bar" v-if="couponData.IsSupportShare" @click="sharepop"><text class="uiconfont uicon-share"></text>分享礼包</view>
          </view>
        </view>
        <view class="menu-group" v-for="(item, groupindex) in Packages" :key="groupindex" :id="'view' + groupindex">
          <view class="title">{{ item.PackageName }}</view>
          <view class="intro" :class="item.NumType == 2 ? 'fc_default' : ''">
            <block v-if="item.NumType == 3">以下券默认全选</block>
            <block v-else>{{ couponData.IsForceSelect && item.NumType == 2 ? '需要' : '最多可' }}选择{{ item.Num }}种</block>
          </view>
          <view class="menu-list">
            <block v-for="(item2, index) in item.PutInCoupons" :key="index">
              <view
                :class="item2.CouponStatus == 2 ? 'sale-out-box' : item2.IsSelected ? 'selected-box' : 'no-checked'"
                @touchstart="mytouchstart"
                @touchend="mytouchend"
                @click.stop.prevent="checkevent"
                @longpress="popdetail"
                :data-status="item2.CouponStatus"
                :data-groupindex="groupindex"
                :data-index="index"
                :data-isselected="item2.IsSelected"
                :data-num="item.Num"
                :hidden="item.maxDisplay && index + 1 > item.maxDisplay"
              >
                <view class="menu-list-item">
                  <view class="item-content">
                    <view class="item-content-left">
                      <view :class="'cb-icon gcb-icon icon-' + item2.VoucherType + ' ' + (item2.CouponStatus == 2 ? 'disabled' : '')">
                        <view class="cb-icon-box-text"><text></text></view>
                      </view>
                      <view class="text">
                        <view class="name">{{ item2.VorcherName }}</view>
                        <view class="desc">
                          <view class="num" v-if="item2.CountPerTimes">{{ item2.CountPerTimes }}张</view>
                          <view class="price" v-if="couponData.Hasunitprice">
                            单价: <text v-if="item2.Price > 0">{{ item2.Price }}元</text><text v-if="couponData.IsMixedPay"><text v-if="item2.Price > 0">+</text>{{ item2.Bonus }}积分</text>
                          </view>
                        </view>
                      </view>
                    </view>
                    <block v-if="item2.CouponStatus == 1">
                      <block v-if="item.NumType == 1">
                        <view class="check-box">
                          <view class="checked-round"></view>
                        </view>
                      </block>
                      <block v-else-if="item.NumType == 2">
                        <view class="select-box">
                          <view class="uiconfont uicon-duihao"></view>
                        </view>
                      </block>
                      <block v-else>
                        <view class="uiconfont uicon-duihao"></view>
                      </block>
                    </block>
                    <block v-if="item2.CouponStatus == 2">
                      <!--已领完-->
                      <view class="stamp">
                        <image src="https://i1.mallcoo.cn/sp_mall/6em7k3ef-5669-4024-8279-16a1b0899483.png"></image>
                      </view>
                    </block>
                  </view>
                  <view v-if="item2.VoucherType == 7">
                    <view
                      class="choose-session"
                      :data-id="item2.ID"
                      :data-pid="item.PackageID"
                      :data-groupindex="groupindex"
                      :data-index="index"
                      :data-status="item2.CouponStatus"
                      :data-num="item.Num"
                      :data-dateindex="item2.sessionItem.dateIndex"
                      :data-sessionindex="item2.sessionItem.sessionIndex"
                      @click.stop="checkedBox"
                      v-if="item2.sessionItem"
                    >
                      <text class="bar" v-if="item2.sessionItem"> {{ item2.sessionItem.Date }} {{ item2.sessionItem.session.StartTime }}-{{ item2.sessionItem.session.EndTime }} </text>
                      <text class="text-link">修改场次</text>
                    </view>
                    <view
                      class="choose-session"
                      :data-id="item2.ID"
                      :data-pid="item.PackageID"
                      :data-groupindex="groupindex"
                      :data-index="index"
                      :data-status="item2.CouponStatus"
                      :data-num="item.Num"
                      data-dateindex="0"
                      data-sessionindex="-1"
                      @click.stop="checkedBox"
                      v-else
                    >
                      <text class="text-link">请先选择场次</text>
                    </view>
                  </view>
                </view>
              </view>
            </block>
            <view class="click-more" :hidden="item.hiddenDisplayBtn" @click="clickMore" :data-groupindex="groupindex">查看更多<text class="iconfont iconjiantou-copy-copy iconjiantou"></text></view>
          </view>
        </view>

        <view class="menu-group groupget" v-if="couponData.StartTime">
          <view class="mtit">领取有效期</view>
          <view class="mwords">{{ couponData.StartTime }} 至 {{ couponData.EndTime }}</view>
        </view>

        <view class="menu-group groupget" v-if="couponData.Description">
          <view class="mtit">领取说明</view>
          <view class="mwords taL"><mc-richtext :text="couponData.Description"></mc-richtext></view>
        </view>
      </view>
    </scroll-view>

    <view class="fixed-bottom">
      <!--新人专享友情提醒-->
      <view class="remidbox" v-if="islogin && couponData.IsNewUserExclusive && showtip1">
        <view class="rinner">
          <view class="word" style="margin: 0 auto">{{ couponData.ExclusiveTips }}</view>
        </view>
        <view class="uiconfont uicon-close" @click="closeremind1"></view>
      </view>
      <!--非新人专享友情提醒-->
      <view class="remidbox" v-if="showtip2 && !couponData.IsNewUserExclusive && couponData.ShowActivityTip && couponData.ActivityTip">
        <view class="rinner">
          <view class="iconfont iconremind"></view>
          <text class="word">{{ couponData.ActivityTip }}</text>
        </view>
        <view class="uiconfont uicon-close" @click="closeremind2"></view>
      </view>

      <view class="inner">
        <!--未登录 或 已登录且关闭新人专享开关时维持老逻辑-->
        <!--IsNewUserExclusive新人专享开关，IsUserCanBuy购买资格-->
        <block v-if="!islogin || (islogin && !couponData.IsNewUserExclusive)">
          <block v-if="couponData.RuleStatus == 1">
            <block v-if="filnum == 0">
              <view class="fixd-button-gray">
                <text v-if="couponData.IsForVIP">会员支付</text>
                <text v-else>立即支付</text>
              </view>
            </block>
            <block v-else>
              <view class="fixd-button" @click="gotoPay" v-if="isPayClick" :data-price="couponData.Hasunitprice ? couponData.calculatePrice : couponData.Price">
                <text v-if="couponData.IsForVIP">会员支付</text>
                <text v-else>立即支付:</text>
                {{ strword }}
              </view>
              <view class="fixd-button" v-else>
                <text v-if="couponData.IsForVIP">会员支付</text>
                <text v-else>立即支付:</text>
                {{ strword }}
              </view>
            </block>
          </block>
          <block v-else>
            <view class="fixd-button-gray">{{ couponData.RuleStatusName }}</view>
          </block>
        </block>

        <!--已登录-->
        <block v-else>
          <view class="fixd-button" @click="gotoPay" v-if="couponData.IsUserCanBuy && isPayClick" :data-price="couponData.Hasunitprice ? couponData.calculatePrice : couponData.Price">新人专享 {{ strword }}</view>
          <view class="fixd-button-gray" v-else><text>新人专享</text></view>
        </block>
      </view>
    </view>

    <!-- 券详情弹框 -->
    <mc-quan  :customQuanData="customQuanData" ref="mcquan"></mc-quan>

    <!-- 购买机会弹窗 -->
    <mc-modal ref="purchaseModal">
      <scroll-view class="custom-modal-box" scroll-y>
        <view class="notice">参与机会说明</view>
        <view class="content">
          <block v-if="mallPhone"
            >{{ noPurchaseChanceNotice || '要获取本礼包购买机会可咨询商场客服' }} 客服电话: <span class="phone" @click="takePhone">{{ mallPhone }}</span></block
          >
          <block v-else>{{ noPurchaseChanceNotice }}</block>
        </view>
      </scroll-view>
    </mc-modal>

    <!-- res.m == 0 -->
    <mc-modal ref="defaultModal"></mc-modal>

    <!-- res.m == 321 -->
    <mc-modal ref="vipcardModal"></mc-modal>

    <!-- 打电话 -->
    <mc-phonemodal :isShow="isShowPhoneModal" :phone="mallPhone" @close="closePhoneModal"></mc-phonemodal>

    <!-- 支付 -->
    <mc-poppay :isShow="isPayShow" @closeCB="closepay" ref="popPay"></mc-poppay>

    <!-- 选择场次 -->
    <mc-popsession :isShow="isPopSessionShow" @closeCB="closeChooseSession" @checkSession="checkSession" ref="popSession"></mc-popsession>

    <!--分享-->
    <mc-share v-if="beginShare" :isShow="beginShare" btntype="2" :shareDataGlobal="shareData" @closeCB="closepal"></mc-share>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  import mcPopsession from './components/mc-popsession.vue'
  export default {
    data() {
      return {
        couponData: '',
        Packages: [],
        isPayShow: false,
        isPayClick: true,
        confirmTitle: '',
        isPopSessionShow: false,
        packageId: '',
        session: '',
        toView: '', //支付时报提示跳转到指定位置
        isShowPhoneModal: false, // 是否显示电话弹窗
        groupindex: '',
        mallPhone: '',
        noPurchaseChanceNotice: '',
        id: '',
        checkDiaplay: '',
        //点击触发时间
        starttime: '',
        //触发结束时间
        endtime: '',
        //底部按钮显示
        strword: '',
        //选中条个数
        filnum: '',
        //分享弹框
        beginShare: false,
        //海报数据
        postData: {},
        shareData: {},
        // 是否登录
        islogin: false,
        //新人专享友情提醒
        showtip1: true,
        //非新人专享友情提醒
        showtip2: true,
        //订阅消息模板配置
        subscribeMessageConfig: [{ msgkey: 1500, template: null }],
      }
    },

    components: {
      mcPopsession,
    },
    computed: {
      ...mapGetters(['mid', 'domain', 'appId']),
    },
    props: {},

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad(options) {
      this.options = this.$Route.query
      this.id = this.options.id
      this.getCouponPackage()
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {
      this.isPayShow = false
      this.islogin = this.$common.isLogin() ? true : false
      this.getCouponPackage()
    },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh() {
      this.getCouponPackage()
    },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage() {
      if (this.beginShare) {
        this.beginShare = false
      }
      return this.shareData
    },

    methods: {
      //点击触发时间
      mytouchstart(e) {
        //记录触屏开始时间
        this.starttime = e.timeStamp
      },

      //点击结束时间
      mytouchend(e) {
        //记录触屏结束时间
        this.endtime = e.timeStamp
      },

      //长按出券详情
      popdetail(e) {
        const groupIndex = e.currentTarget.dataset.groupindex //券种类父数组索引

        const index = e.currentTarget.dataset.index //子数组的当前券索引

        const quanbar = this.Packages[groupIndex].PutInCoupons[index]
        const quanzj = this.$refs.mcquan.$refs.mcQuanInfoToast
        quanzj.GetRuleTemplate(quanbar.ID)
      },

      //点击事件
      checkevent(e) {
        const tiff = this.endtime - this.starttime

        if (tiff < 500) {
          //单击事件内容
          this.checkedBox(e)
        }
      },

      //CouponStatus 1：未领完 2：已领完
      //NumType 券选择种类（默认全部选择）1：单选券 2：多选券 3：全选券

      //选择券
      checkedBox(e) {
        const CouponStatus = e.currentTarget.dataset.status //券种类状态
        const IsSelected = e.currentTarget.dataset.isselected //当前券是否选中
        const groupIndex = e.currentTarget.dataset.groupindex //券种类父数组索引
        const index = e.currentTarget.dataset.index //子数组的当前券索引
        const num = e.currentTarget.dataset.num //可最大显示个数
        const pid = e.currentTarget.dataset.pid //是否点击选择场次
        const Packages = this.Packages

        if (Packages[groupIndex].NumType == 1) {
          //单选

          //如果已领完或已选中
          if (CouponStatus == 2 || IsSelected) {
            return
          }

          //点击单选
          Packages.map((item, x) => {
            item.PutInCoupons.map((sitem, y) => {
              if (x == groupIndex) {
                sitem.IsSelected = false
              }

              if (x == groupIndex && y == index) {
                if (pid) {
                  this.chooseSession(e)
                }
                sitem.IsSelected = true
              }
            })
          })
        } else if (Packages[groupIndex].NumType == 2) {
          //多选

          if (CouponStatus == 2) {
            return
          }
          //筛选选中条数
          const filterList = Packages[groupIndex].PutInCoupons.filter((x) => {
            return x.IsSelected === true
          })

          //点击多选
          Packages.map((item, x) => {
            item.PutInCoupons.map((sitem, y) => {
              if (x == groupIndex && y == index) {
                //如果选中的条数大于最多可选中的个数时 || 选中条数等于可选个数同时勾选掉已勾选的条时
                if (filterList.length < num || (filterList.length == num && sitem.IsSelected)) {
                  //当前选中且选择的是选择场次时 排除这种情况
                  if (!(sitem.IsSelected && pid)) {
                    sitem.IsSelected = !sitem.IsSelected
                  }
                } else {
                  uni.showToast({
                    icon: 'none',
                    duration: 2000,
                    title: `最多选择${num}种`,
                  })
                  return
                }

                //当前未选中且点击选择场次时才出选择场次弹框
                if (pid) {
                  this.chooseSession(e)
                }
              }
            })
          })
        } else {
          //全选
          if (CouponStatus == 2) {
            return
          }
          if (pid) {
            this.chooseSession(e)
          } else {
            uni.showToast({
              icon: 'none',
              duration: 2000,
              title: `默认全选`,
            })
          }
        }

        this.filterSelect(Packages)
        this.Packages = Packages

        //展示券详情弹框
        const quanbar = Packages[groupIndex].PutInCoupons[index]

        if (quanbar) {
          const quanList = {
            ID: quanbar.ID,
            showCustomText: true,
          }
          this.customQuanData = { quanList }
        }

        //如果开启了优惠按钮，则重新计算价格
        if (this.couponData.Hasunitprice) {
          this.calculateUnitPrice()
        }

        //底部按钮显示
        this.showstr(this.couponData)
      },

      /**
       * 获取礼包数据
       */
      async getCouponPackage() {
        const postData = {
          ID: this.id,
          Mallid: this.mid,
        }
        const res = await this.$axios({
          url: `api/giftbag/CouponPackage/GetCouponPackage`,
          data: postData,
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const resData = res.d
          resData.PhotoRaw = resData.Photo
          resData.Photo = this.$common.formatImgUrl(resData.Photo)
          const checkDiaplay = []
          resData.Packages.forEach((item) => {
            item.maxDisplay = 3
            item.hiddenDisplayBtn = item.PutInCoupons.length > 3 ? false : true
          })
          this.filterSelect(resData.Packages)

          const miniurl = `/v/marketing/giftbag/index?id=${this.id}`
          const shareUrl = `/v/index/index?mid=${this.mid}&url=${encodeURIComponent(miniurl)}`
          this.posterdata = {
            titType: 9,
            Bonus: resData.Hasunitprice ? 0 : resData.Bonus,
            SkuPrice: resData.Hasunitprice ? 0 : resData.Price,
            Name: resData.Name,
            goodsImg: this.$common.formatImgUrl(resData.Photo, 750, 750, 4, 80, 'jpg'),
            miniQrcode: `${process.env.VUE_APP_API_LITEAPP}/WxMiniAppCode/GetWxaShortCode?appId=` + this.appId + '&path=' + encodeURIComponent(miniurl) + '&mallId=' + this.mid, //分享链接地址
            bImg: 'https://i1.mallcoo.cn/sp_mall/7f5af728-3c57-4364-ad02-3175ef4d46c9.png',
            title: this.couponData.Name,
            imageUrl: this.$common.formatImgUrl(this.couponData.Photo, 300, 300, 3, 100, '_raw'),
          }

          this.shareData = Object.assign({}, this.posterdata, { title: resData.Name, path: shareUrl, imageUrl: this.$common.formatImgUrl(resData.Photo, 300, 300, 3, 100, '_raw') })

          this.couponData = resData
          this.Packages = resData.Packages
          this.checkDiaplay = checkDiaplay

          if (resData.IsSupportShare) {
            //这个不用特意打开，支付宝端会进入页面就打开分享和微信小程序不同
            // uni.showShareMenu()
            // uni.showShareTimeline()
          } else {
            // 禁止分享好友
            uni.hideShareMenu()
            // 禁止分享朋友圈
            uni.hideShareTimeline()
          }

          //开启优惠价格按钮
          if (resData.Hasunitprice) {
            this.calculateUnitPrice()
          }
          //底部按钮显示
          this.showstr(resData)
        } else if (res.m == 0) {
          this.confirmTitle = res.e ? res.e : res.errMsg
          this.$showModal({
            name: 'defaultModal',
            content: this.confirmTitle,
            confirmText: '知道了',
            showCancel: false,
            success: (res) => {
              if (res.confirm) {
                //返回上一页
                uni.navigateBack({
                  delta: 1,
                })
              }
            },
          })
        }
      },

      //筛选总共选中条数
      filterSelect(data) {
        const arr = []
        const filterList = data.filter((item) => {
          const b = item.PutInCoupons.filter((x) => {
            return x.IsSelected === true
          })
          return arr.push(...b)
        })
        this.filnum = arr.length
      },

      //底部按钮内容显示
      showstr(resData) {
        let strword = ''
        let p = ''
        let b = ''

        if (this.filnum == 0) {
          strword = ''
          return
        }

        if (resData.IsMixedPay) {
          //打开优惠开关则显示计算后的价格,否则显示礼包的总价与积分
          p = resData.Hasunitprice ? resData.calculatePrice : resData.Price
          b = resData.Hasunitprice ? resData.calculateBonus : resData.Bonus
          strword = p != 0 ? `${p}元+${b}积分` : `${b}积分`
        } else {
          //关闭混合支付
          //关闭优惠价格开关则只显示当前礼包价格，否则显示当前所有选中礼包总价格
          p = resData.Hasunitprice ? resData.calculatePrice : resData.Price
          strword = `${p}元`
        }
        this.strword = strword
      },

      /**
       * 计算自定义价格券总价
       */
      calculateUnitPrice() {
        const list = this.Packages
        let price = 0
        let bonus = 0

        if (list && list.length > 0) {
          list.forEach((item) => {
            if (item.NumType === 1 || item.NumType === 2) {
              item.PutInCoupons.forEach((item) => {
                if (item.IsSelected) {
                  price = (price * 100 + item.Price * 100 * item.CountPerTimes) / 100
                  bonus = bonus + item.Bonus * item.CountPerTimes
                }
              })
            } else if (item.NumType === 3) {
              item.PutInCoupons.forEach((item) => {
                if (item.CouponStatus !== 2) {
                  price = (price * 100 + item.Price * 100 * item.CountPerTimes) / 100
                  bonus = bonus + item.Bonus * item.CountPerTimes
                }
              })
            }
          })
          price = price.toFixed(2)
          this.couponData.calculatePrice = price
          this.couponData.calculateBonus = bonus
        }
      },

      //跳转我的订单页
      gotoOrderList() {
        this.$common.goRoutePage({ url: '/v/marketing/giftbag/order' })
      },

      //去支付
      async gotoPay(e) {
        //新人专享未选择券时点击提示
        if (this.filnum == 0) {
          this.$common.showToast('请先选择优惠券')
          return
        }
        this.isPayClick = false

        const BuyPackages = []
        const Packages = this.Packages
        Packages.forEach((item) => {
          const o = {
            Num: 1,
          }
          const CouponIDs = []
          const SessionIDs = []
          o.PackageID = item.PackageID
          item.PutInCoupons.forEach((item2) => {
            if (item2.IsSelected) {
              CouponIDs.push(item2.ID)

              if (item2.VoucherType == 7) {
                if (item2.sessionItem) {
                  SessionIDs.push(item2.sessionItem.session.SessionID)
                }
              }
            }
          })
          o.CouponIDs = CouponIDs
          o.SessionIDs = SessionIDs
          BuyPackages.push(o)
        })
        const Price = ''
        const Bonus = ''
        const postData = {
          ID: this.id,
          Mallid: this.mid,
          BuyPackages,
          Price,
          Bonus,
          CallbackUrl: '/v/marketing/giftbag/payresult?id=',
        } // 自定义计价时传入Price金额字段验证

        if (this.couponData.Hasunitprice) {
          postData.Price = this.couponData.calculatePrice
        } else {
          postData.Price = this.couponData.Price
        }

        if (this.couponData.Hasunitprice && this.couponData.IsMixedPay) {
          postData.Bonus = this.couponData.calculateBonus
        } else {
          postData.Bonus = this.couponData.Bonus
        }

        const res = await this.$axios({
          url: `api/giftbag/CouponPackage/BuyCouponPackage`,
          data: postData,
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const price = e.currentTarget.dataset.price
          // 用户购买礼包支付成功且发券成功后请求订阅消息
          const applyId = await this.$common.requestSubscribeMessageByMsgkey(1500) // eslint-disable-line no-unused-vars

          if (price > 0) {
            this.isPayShow = true
            this.isPayClick = true

            this.$refs.popPay.accquireOrderInfo(res.d.PayOrderID)
          } else {
            const url = '/v/marketing/giftbag/payresult?pid=' + this.id + '&id=' + res.d.OrderID
            this.$common.goRoutePage({ url })
          }
        } else {
          if (res.m == 0) {
            uni.showToast({
              icon: 'none',
              duration: 2000,
              title: res.e ? res.e : res.errMsg,
            })
          }

          if (res.m == 110) {
            this.$showModal({
              name: 'purchaseModal',
              title: '抱歉，暂无购买机会',
              confirmText: '知道了',
              showCancel: false,
            })
            this.noPurchaseChanceNotice = res.e
            this.mallPhone = res.et && res.et[0]?.V
          }

          //根据接口返回信息判断漏填信息位置并定位到指定位置
          if (res.et) {
            const et = res.et
            const fItem = et.filter((item) => {
              return item.K == 'PackageID'
            })
            const fIndex = Packages.findIndex((item) => {
              return item.PackageID == fItem[0].V
            })
            this.toView = 'view' + fIndex
          }

          this.isPayClick = true
          if (res.m === 321) {
            this.$showModal({
              name: 'vipcardModal',
              content: '本活动仅限会员购买',
              confirmText: '会员开卡',
              cancelText: '知道了',
              success: (res) => {
                if (res.confirm) {
                  this.gotoVipCardPage()
                }
              },
            })
          }
        }
      },

      //监听scroll-view滚动
      pageScroll() {
        this.toView = ''
      },

      // 拨打电话
      takePhone() {
        uni.makePhoneCall({
          phoneNumber: this.mallPhone + '',
        })
      },

      //展开更多
      clickMore(e) {
        const groupIndex = e.currentTarget.dataset.groupindex
        this.Packages[groupIndex].maxDisplay = false
        this.Packages[groupIndex].hiddenDisplayBtn = true
      },

      //关闭支付弹框
      closepay() {
        this.isPayShow = false
        this.gotoOrderList()
      },

      //选择场次弹框
      chooseSession(e) {
        this.isPopSessionShow = true
        const id = this.id //礼包id
        const packageId = e.currentTarget.dataset.pid //套餐ID
        const ruleId = e.currentTarget.dataset.id //券规则ID
        const groupIndex = e.currentTarget.dataset.groupindex //套餐索引
        const couponIndex = e.currentTarget.dataset.index //券索引
        const dateIndex = e.currentTarget.dataset.dateindex //日期索引
        const sessionIndex = e.currentTarget.dataset.sessionindex //场次索引

        const o = {
          id,
          packageId,
          ruleId,
          groupIndex,
          couponIndex,
          dateIndex,
          sessionIndex,
        }

        this.$refs.popSession.getCouponSessionList(o)
      },

      //关闭选择场次弹框
      closeChooseSession() {
        this.isPopSessionShow = false
      },

      //选择场次
      checkSession(event) {
        const e = event.detail
        const groupIndex = e.groupIndex
        const couponIndex = e.couponIndex

        this.Packages[groupIndex].PutInCoupons[couponIndex].sessionItem = e
      },

      //跳去开卡
      gotoVipCardPage() {
        const redirect = '/v/marketing/giftbag/index?id=' + this.id
        const obcUrl = '/v/user/obc/index?_ops_id=2000&_ops_data=' + this.id + '&redirectUrl=' + encodeURIComponent(redirect)
        this.$common.goRoutePage({ url: obcUrl })
      },

      //关闭提示框
      closeremind() {
        this.couponData.ShowActivityTip = false
      },

      //关闭新人专享提示框
      closeremind1() {
        this.showtip1 = false
      },

      //关闭非新人专享提示框
      closeremind2() {
        this.showtip2 = false
      },

      //分享弹框
      sharepop() {
        if (!this.$common.isLogin()) {
          this.$common.goAuthPage({ url: this.pageUrl })
          return
        }
        this.beginShare = true
      },
      //关闭分享弹框
      closepal() {
        this.beginShare = false
      },
    },
  }
</script>
<style scoped lang="scss">
  .wrap {
    height: 100vh;
  }

  .normal-body {
    padding-bottom: calc(180rpx + var(--safe-bottom));
  }

  .normal-header {
    position: relative;
    overflow: hidden;

    .top-header {
      width: 950rpx;
      height: 419rpx;
      margin-left: -100rpx;
      background: transparent url('https://i1.mallcoo.cn/sp_mall/64m4ja1d-0987-4887-9944-3d63ddc72ec4.png') center top no-repeat;
      background-size: 752rpx 419rpx;
      border-radius: 0 0 60% 60%;
    }

    .header-title {
      text-align: center;
      width: 638rpx;
      margin: 32rpx auto;
      .name {
        background: linear-gradient(to bottom, transparent 60%, #ccc 40%);
        padding: 0 10rpx 4rpx;
        word-break: break-all;
        font-weight: $font-weight-bold;
        font-size: 40rpx;
        line-height: 64rpx;
        color: $level1-font-color;
      }
    }

    .myorder {
      position: absolute;
      right: 0;
      top: 270rpx;

      .bar {
        margin-bottom: 24rpx;
        border-radius: 100px 0 0 100px;
        background-color: $block-bg-white;
        color: $theme-color;
        padding: 17rpx 24rpx;
        .uiconfont {
          font-size: 24rpx;
          margin-right: 8rpx;
        }
      }
    }
  }

  .menu-group {
    background: $white;
    border-radius: 16rpx;
    margin: 0 32rpx 24rpx 32rpx;
    padding-top: 40rpx;
    padding-bottom: 20rpx;
    position: relative;

    .title {
      padding: 3rpx 24rpx 10rpx;
      font-size: 36rpx;
      color: #444;
      text-align: center;
    }

    .intro {
      padding: 24rpx;
      font-size: $h4-font-size;
      color: $level2-font-color;
      text-align: center;
      line-height: 28rpx;
    }

    .no-data {
      color: transparent;
    }

    .menu-list {
      .menu-list-item {
        position: relative;
        overflow: hidden;
        background: $white;
        border-radius: 16rpx;
        box-shadow: 0 0 32rpx 0 rgba(0, 0, 0, 0.08);
        margin: 0 24rpx 20rpx 24rpx;
        border: 2px solid $white;
        .item-content,
        .item-content-left {
          display: flex;
          align-items: center;

          .text {
            .name {
              font-size: $h3-font-size;
              color: $level1-font-color;
              opacity: 0.5;
            }

            .desc {
              display: flex;
              align-items: center;
              margin-top: 10rpx;
              font-size: 24rpx;

              .num {
                color: $level2-font-color;
              }

              .price {
                color: $theme-color;
                margin-left: 24rpx;
              }
            }
          }

          @each $type, $color, $text in ('', #56b9f2, '停'), ('.icon-1', #f8c52f, '代'), ('.icon-2', #f37497, '折'), ('.icon-3', #d798e9, '兑'), ('.icon-4', #52d7b7, '惠'), ('.icon-5', #56b9f2, '停'), ('.icon-7', #86d332, '入') {
            .gcb-icon#{$type} {
              @if $type== '' {
                margin-right: 24rpx;
              }
              .cb-icon-box-text {
                width: 56rpx;
                height: 40rpx;
                &:before,
                &:after {
                  background: #fff;
                  top: 16rpx;
                }
                text {
                  background: $color;
                  border-radius: 6rpx;
                  height: 40rpx;
                  line-height: 40rpx;
                  &:after {
                    color: #fff;
                  }
                }
              }
              &.disabled {
                .cb-icon-box-text {
                  text {
                    background-color: rgba(#ccc, 0.5);
                    &::after {
                      color: #999;
                    }
                  }
                }
              }
            }
          }
        }

        .item-content {
          padding: 22rpx 32rpx;
          justify-content: space-between;
        }
        .choose-session {
          background-color: #f4f4f4;
          height: 80rpx;
          display: flex;
          align-items: center;
          justify-content: center;
          opacity: 0.4;
          .bar {
            margin: 0 84rpx 0 42rpx;
          }
          .text-link {
            color: #5970a0;
            font-weight: bold;
          }
        }
        .rl42 {
          margin-left: 42rpx;
        }
        .rl84 {
          margin-left: 84rpx;
        }
        .check-box {
          width: 40rpx;
          height: 40rpx;
          border: 2px solid $gray-100;
          border-radius: 40rpx;
          display: flex;
          align-items: center;
          justify-content: center;
          background-color: $white;
          flex-shrink: 0;

          .checked-round {
            display: none;
            width: 20rpx;
            height: 20rpx;
            border-radius: 20rpx;
            background-color: $theme-color;
          }
        }

        .select-box {
          width: 40rpx;
          height: 40rpx;
          border: 2px solid $gray-100;
          border-radius: 40rpx;
          display: flex;
          align-items: center;
          justify-content: center;
          background-color: $white;
          flex-shrink: 0;

          .uicon-duihao {
            color: $white;
            font-size: 24rpx;
          }
        }
      }

      .selected-box {
        .menu-list-item {
          border: 2px solid $theme-color;
        }
        .choose-session {
          opacity: 1;
        }
        .item-content-left {
          .text {
            .name {
              font-weight: bold;
            }
          }
        }
        .uicon-duihao:before {
          color: $theme-color;
          font-size: 20px;
        }

        .select-box {
          border: 2px solid $theme-color;
          background-color: $theme-color;

          .uicon-duihao:before {
            color: #fff;
            display: block;
            font-size: 24rpx;
          }
        }
      }

      .selected-box {
        .menu-list-item {
          border: 2px solid $theme-color;
          box-shadow: 0 0 0 0;
        }

        .check-box {
          border: 2px solid $theme-color;
          box-shadow: 0 0 0 0;

          .checked-round {
            display: block;
          }
        }
      }

      .sale-out-box {
        .item-content-left {
          .text {
            color: $level1-font-color;
            opacity: 0.5;
          }
        }

        .stamp {
          position: absolute;
          top: 30rpx;
          right: -20rpx;

          image {
            width: 124rpx;
            height: 124rpx;
          }
        }
      }

      .click-more {
        text-align: center;
        color: $theme-color;
        font-size: 26rpx;
        padding: 10rpx 0;
        &:after {
          content: '';
          display: inline-block;
          @include kxtriangle(bottom, 12rpx, $theme-color);
          margin-top: 6rpx;
          margin-left: 10rpx;
          vertical-align: top;
        }
      }
    }

    &.groupget {
      padding: 40rpx 32rpx;

      .mtit {
        font-size: 30rpx;
        font-weight: 500;
        text-align: center;
        margin-bottom: 16rpx;
        color: $level1-font-color;
      }

      .mwords {
        font-size: 26rpx;
        color: $level2-font-color;
        text-align: center;

        &.taL {
          text-align: left;
        }
      }
    }
  }

  .fixed-bottom {
    width: 100%;
    position: fixed;
    bottom: 0;
    z-index: 10;
    .remidbox {
      display: flex;
      align-items: center;
      justify-content: space-between;
      background-color: #fff7d6;
      padding: 16rpx 24rpx;
      margin: 0 24rpx 16rpx;
      color: #c8924b;
      border-radius: 16rpx;
      .rinner {
        width: calc(100% - 40rpx);
        display: flex;
        align-items: center;
      }
      .iconremind {
        margin-right: 10rpx;
      }
      .word {
        max-width: 90%;
      }
    }
    .inner {
      background-color: $block-bg-white;
      padding: 24rpx 32rpx calc(var(--safe-bottom) + 26rpx);
      box-shadow: 0 2rpx 16rpx 0 rgba(0, 0, 0, 0.08);
      border-radius: 16rpx 16rpx 0 0;
    }
    .fixd-button {
      width: 100%;
      height: 96rpx;
      line-height: 96rpx;
      text-align: center;
      background-image: $btn-bg;
      border-radius: 48rpx;
      color: $white;
      font-size: $h2-font-size;
    }

    .fixd-button-gray {
      width: 100%;
      height: 96rpx;
      line-height: 96rpx;
      text-align: center;
      background-color: $gray-200;
      border-radius: 48rpx;
      color: $white;
      font-size: $h2-font-size;
    }
  }

  .custom-modal-box {
    margin: 40rpx 0 0;
    padding: 0 32rpx 20rpx;
    height: 320rpx;

    .notice {
      font-size: $h3-font-size;
      color: $level1-font-color;
      margin-bottom: 16rpx;
    }

    .content {
      font-size: $h4-font-size;
      color: #999;
      line-height: 36rpx;
      white-space: pre-line;

      .phone {
        color: #5970a0;
        font-weight: bold;
        margin-top: 8rpx;
        display: inline-block;
      }
    }
  }
</style>
