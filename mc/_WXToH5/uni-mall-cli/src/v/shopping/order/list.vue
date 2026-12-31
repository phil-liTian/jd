<template>
  <view>
    <!--views/integralMall/order/index.wxml-->
    <mc-head backdelta="1" homeurl="123" title="我的订单"></mc-head>
    <view class="mallOrder mallList" :style="wrapStyle">
      <view class="tabs dis_flex">
        <block v-for="(item, index) in categories" :key="index">
          <view :class="'item ' + (indexNum == index ? 'selected' : '')" @tap="orderstateBtnClicked" :data-state="item.Id" :data-index="index">{{ item.Name }} </view>
        </block>
      </view>
      <!-- <view class="mallList"> -->
      <mescroll-uni ref="mescrollRef" @init="mescrollInit" :up="upOption" @up="upCallback" @down="downCallback" top="44px" @emptyclick="emptyClick">
        <block v-for="(itemlist, itemlistidx) in listdata" :key="itemlistidx">
          <view v-for="(shopiditem, shopididx) in itemlist.ShopIDList" :key="shopididx" :class="'mallItem ' + itemlist.dealStatusClass">
            <view class="mall-name dis_flex">
              <view class="tit-box" @tap="goshopURL" :data-shopid="itemlist.ShopOrderDetailDic[shopiditem][0].ShopID">
                <view class="tit ellipsis">{{ itemlist.ShopOrderDetailDic[shopiditem][0].ShopName }}</view>
                <view class="arrow-r"></view>
              </view>
              <view class="tips">{{ itemlist.OrderStatusName }}</view>
            </view>
            <block v-for="(shopdetailitem, shopdetailidx) in itemlist.ShopOrderDetailDic[shopiditem]" :key="shopdetailidx">
              <view class="item-list" :data-url="itemlist.orderhref" @tap="gotoPage">
                <view class="item dis_flex">
                  <view class="left dis_flex">
                    <view class="tips" v-if="itemlist.DeliverType == 1"><text>自提</text></view>
                    <image :src="shopdetailitem.img"></image>
                  </view>
                  <view class="right">
                    <view class="name">{{ shopdetailitem.ProductName }}</view>
                    <view class="info">
                      <text>{{ shopdetailitem.PropertyValueNamesNew }}</text>
                    </view>
                    <view class="right-bottom">
                      <view class="right-sum">
                        <text v-if="shopdetailitem.Bonus > 0"
                          >{{ shopdetailitem.Bonus }}<text class="money">{{ jifen }}</text
                          ><text v-if="shopdetailitem.Price > 0">+</text></text
                        >
                        <text v-if="shopdetailitem.Price > 0">{{ shopdetailitem.Price }}<text class="money">元</text></text>
                        <text v-if="shopdetailitem.Price <= 0 && shopdetailitem.Bonus <= 0">{{ shopdetailitem.Price }}<text class="money">元</text></text>
                      </view>
                      <view class="right-quantity">
                        <text> ×{{ shopdetailitem.Quantity }}</text>
                      </view>
                    </view>
                  </view>
                </view>
              </view>
            </block>
            <view class="all-money dis_flex">
              <view class="num">共{{ itemlist.ShopOrderDetailDic[shopiditem].length }}件 总金额：</view>
              <view class="money">
                <text v-if="itemlist.TotalPoints > 0">{{ itemlist.TotalPoints }}<text class="moneys">{{ jifen }}</text><text v-if="itemlist.TotalPrice > 0">+</text></text>
                <text v-if="itemlist.TotalPrice > 0">{{ itemlist.TotalPrice }}<text class="moneys">元</text></text>
                <text v-if="itemlist.TotalPrice <= 0 && itemlist.TotalPoints <= 0">{{ itemlist.TotalPrice }}<text class="moneys">元</text></text>
              </view>
              <view class="freight" v-if="itemlist.PostFee > 0">(含运费{{ itemlist.PostFee }}元)</view>
            </view>
            <!-- 待付款 -->
            <block v-if="itemlist.OrderStatus == 1 && !!itemlist.time">
              <view class="foot-btns dis_flex">
                <view class="counttime">{{ itemlist.time.minute }}分{{ itemlist.time.second }}秒后订单关闭</view>
                <button :data-orderid="itemlist.OrderTradeID" @tap="btnCanleOrder">取消</button><button class="topay" :data-url="itemlist.orderhref" @tap="gotoPage">去支付</button>
              </view>
            </block>
            <view class="foot-btns dis_flex" v-if="itemlist.OrderStatus != 1">
              <button @tap="buyagain" :data-shopitem="itemlist.ShopOrderDetailDic[shopiditem]" v-if="!itemlist.HideShoppingCart">再次购买</button>
              <!-- 待收货 -->
              <block v-if="itemlist.DeliverType != 1">
                <!-- //该订单填写了物流单号和快递公司编码才会显示查看物流的按钮 -->
                <button
                  v-if="(itemlist.OrderStatus == 4 || itemlist.OrderStatus == 8) && itemlist.ExpressComCode != null && itemlist.ExpressComCode != '' && itemlist.ExpressNumber != null && itemlist.ExpressNumber != ''"
                  @tap="gotoPage"
                  :data-url="itemlist.urlExpressList"
                  >查看物流</button
                >
                <button v-if="itemlist.OrderStatus == 4" :data-orderid="itemlist.ID" @tap="confirmReceive">确认收货</button>
              </block>

              <block v-if="itemlist.CanPickUp">
                <!-- 提货 -->
                <view class="pickewm" @tap="pickUpCode" :data-oid="itemlist.ID">
                  <view class="uiconfont uicon-code"></view>
                  提货码
                </view>
              </block>
              <block v-else-if="itemlist.isShowNewCoponCode">
                <!-- 提货 -->
                <view class="pickewm" @tap="couponCode" :data-item="itemlist.couponList">
                  <view class="uiconfont uicon-code"></view>
                  兑换券
                </view>
              </block>
              <block v-else-if="itemlist.ShowCouponCode">
                <!-- 享库存 -->
                <view class="pickewm" @tap="xiangkucunCouponCode" :data-id="itemlist.ID">
                  <view class="uiconfont uicon-code"></view>
                  兑换券
                </view>
              </block>
              <block v-if="itemlist.OrderStatus == 8 && !itemlist.IsComment">
                <button class="toev-btn" @tap="gotoPage" :data-url="itemlist.commenturl">评价</button>
              </block>
              <block v-if="itemlist.OrderType == 2 && !itemlist.GroupOrderStatus == 2">
                <button class="toev-btn" @tap="sharepop" :data-item="itemlist">邀请好友</button>
              </block>
            </view>
          </view>
        </block>
      </mescroll-uni>
      <!-- </view> -->
    </view>
    <!-- 券码弹窗 -->
    <mc-modal ref="mcquanModal">
      <view class="depop">
        <view class="taC font16 mart20">提货券</view>
        <image :src="toastCodeData.VCode_href" mode="widthFix"></image>
        <view class="taC font14">{{ toastCodeData.VCode }}</view>
      </view>
    </mc-modal>
    <!-- 删除提示框 -->
    <mc-modal ref="mcModal"></mc-modal>
    <!-- 兑换券弹窗 -->
    <mc-modal ref="mcModal1">
      <view class="quanpop">
        <view class="infortitle">可直接点击以下券进行核销</view>
        <view :style="'height: 800rpx; overflow: auto;' + (!mcQuanIsShowModal ? '-webkit-overflow-scrolling:touch;' : '')">
          <template v-if="!!couponList && couponList.length">
            <view v-for="(item, index) in couponList" :key="index" class="quanlist">
              <view class="quantitle">{{ item.title }}</view>
              <mc-quan ref="mcquan" :customQuanData="item.coupon" @handleIsShowModal="handleIsShowModal"></mc-quan>
            </view>
          </template>
          <view v-for="(item, index) in xiangkucunCodeList" :key="index" class="xkcs">
            <view :class="'xkc ' + (item.Status != 0 ? 'item_disable' : '')" @tap="xiangkucunCouponCode" :data-item="item">
              <view class="xkc-lft">
                <image :src="item.Photo" class="img" mode="widthFix"></image>
                <view class="lft-rig">
                  <view class="rig-tp" :style="item.Status != 0 ? 'text-decoration: line-through;' : ''"> {{ item.Code }}</view>
                  <view class="rig-btm">{{ item.timeS }}</view>
                </view>
              </view>
              <view class="xkc-rig">
                <view class="uiconfont uicon-code" v-if="item.Status == 0"></view>
                <view class="rig-txt" v-else>{{ item.statusname }}</view>
              </view>
            </view>
          </view>
        </view>
      </view>
    </mc-modal>
    <mc-quan ref="mcquanToast" :customQuanData="quanCode" :singleQuanShowToast="true"></mc-quan>
    <userQRCCode :hideCode="codeJson" @closeCode="closeCode"></userQRCCode>
  </view>
</template>

<script>
  import MescrollMixin from '@/components/mc-pull-refresh/mescroll-uni/mescroll-mixins.js'
  import MescrollUni from '@/components/mc-pull-refresh/mescroll-uni/mescroll-uni.vue'
  import userQRCCode from '../../home/template/userQRCCode.vue'
  export default {
    mixins: [MescrollMixin],
    data() {
      return {
        //currentorderType: 0,//全部0:全部，1：待付款，2：待发货，3：待收货，4：已收货，5：待评价)
        orderStatus: 0,
        //是否加载列表，如果列表已到达尾部，不需要再加载
        listdata: [],
        //倒计时时间
        dateNow: 0,
        //服务器当前时间
        timeDiff: 0,
        //服务器当前时间与手机当前时间差
        intervalStarted: false,
        //定时器是否开启
        setTimeInterval: '',
        statusText: '',
        //订单状态
        statusClass: '',
        //订单状态颜色
        categories: [
          {
            Id: 0,
            Name: '全部',
          },
          {
            Id: '1',
            Name: '待付款',
          },
          {
            Id: '3',
            Name: '待收货',
          },
          {
            Id: '6',
            Name: '售后',
          },
          {
            Id: '4',
            Name: '已收货',
          },
          {
            Id: '5',
            Name: '待评价',
          },
        ],
        indexNum: 0,
        toastCodeData: {
          VCode_href: '',
          VCode: '',
        },

        //提货码弹框
        mnot: 0,
        //其他页面跳转到订单列表的参数 分别对应categories的分类
        posterdata: {},
        couponList: [],
        quanCode: {},
        upOption: {
          empty: {
            tip: '目前没有任何订单哦...', // 提示
          },
        },
        codeJson: {
          codeHide: true,
        },
        //享库存核销码
        xiangkucunCodeList: [],
        jifen: '积分',
        mcQuanIsShowModal: false, // 券组件中是否显示了弹窗
      }
    },

    components: { MescrollUni, userQRCCode },
    props: {},
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function () {
      const option = this.$Route.query
      this.mnot = this.$common.isNullOrEmpty(option._mnot) ? 0 : option._mnot
      this.jifen = this.$store.getters.ext.jifen
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      this.indexNum = this.mnot
      this.orderStatus = this.categories[this.mnot].Id
      const hasIncoutdown = this.listdata?.find((item) => {
        return item.orderStatus === 1
      })
      if (this.listdata?.length > 0 && hasIncoutdown > -1) {
        this.dateNow = Date.now() - this.timeDiff
        this.handleInterval()
      }
    },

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
    methods: {
      handleIsShowModal(e) {
        this.mcQuanIsShowModal = e
      },
      preventTouchMove() {},
      goshopURL: function (e) {
        this.$common.goRoutePage({ url: `/v/shopping/productlist?shopID=${e.currentTarget.dataset.shopid}` })
      },
      async getList(page) {
        //first:是否初次加载
        const res = await this.$axios({ url: `api/shopping/order/GetList?_mid=${this.$store.getters.mid}&pi=${page.num}&ps=${page.size}&orderType=${this.orderStatus}`, data: {} })
        if (res.m === 1) {
          this.mescroll.endSuccess(res?.d?.length || 0, res?.d?.length === page.size)
          if (page.num === 1) this.listdata = []
          if (res.d.length) {
            this.handelResult(res.d)
          }
        } else {
          this.$common.showToast(res?.e || '暂无订单')
        }
      },
      handelResult: function (data) {
        const dateServer = +new Date(data[0].ServerTime)
        this.timeDiff = Date.now() - dateServer //console.log(JSON.stringify(result));
        this.dateNow = Date.now() - this.timeDiff
        let hasCountdown = false
        data.forEach((item, i) => {
          let orderhref = ''
          if (item.OrderStatus == 1) {
            orderhref = `/v/shopping/order/detail?orderTradeId=${item.OrderTradeID}`
          } else {
            orderhref = `/v/shopping/order/detail?orderId=${item.ID}`
          }
          item.orderhref = orderhref //聚合售后内容
          item.ShopIDList.forEach((items, j) => {
            const couponlist = []
            item.isShowNewCoponCode = false
            item.ShopOrderDetailDic[items].forEach((orderDetail, m) => {
              orderDetail.img = this.$common.formatImgUrl(orderDetail.Photo.replace('//i1.mallcoo.cn/', ''), 71 * 2, 65 * 2, 1, 100)
              orderDetail.Price = parseFloat(orderDetail.Price).toFixed(2)
              orderDetail.Bonus = parseFloat(orderDetail.Bonus).toFixed(2)
              orderDetail.PropertyValueNamesNew = orderDetail.PropertyValueNames.replace(',', ' ; ')
              if (item.IsCouponOrder && !item.IsAllRefund && orderDetail?.BusinessIDList?.length) {
                item.isShowNewCoponCode = true
                couponlist.push({
                  title: orderDetail.PropertyValueNames,
                  coupon: {
                    BusinessIDList: orderDetail.BusinessIDList,
                    showCustomCode: true,
                    // pageRef: self,
                    pageUrl: this.$Route.fullPath,
                    maxDisplay: '',
                    isOnlyQuanToast: orderDetail?.BusinessIDList.length < 2,
                  },
                })
              } else {
                item.isShowNewCoponCode = false
              }
            })
            item.couponList = couponlist
          })
          item.TotalPrice = parseFloat(item.TotalPrice).toFixed(2)
          item.TotalPoints = parseFloat(item.TotalPoints).toFixed(2)
          item.PostFee = parseFloat(item.PostFee).toFixed(2)
          if (!this.$common.isNullOrEmpty(item.ExpressComCode) && !this.$common.isNullOrEmpty(item.ExpressNumber)) {
            item.urlExpressList = `/v/shopping/order/logistics?orderId=${item.ID}`
          }
          if (item.OrderStatus == 8 && !item.IsComment) {
            item.commenturl = `/v/shopping/commentadd?orderId=${item.ID}`
          }
          item.dealStatusClass = this.handleStatusClass(item)
          if (item.OrderStatus == 1) {
            hasCountdown = true
          }
        })
        this.listdata = this.listdata.concat(data)
        if (hasCountdown) {
          this.handleInterval()
        }
      },
      handleStatusClass(item) {
        let dealStatusClass = ''
        switch (item.OrderStatus) {
          case 1:
            //待支付
            dealStatusClass = 'waitpay'
            break
          case 2: //2已经支付 4已经发货
          case 4:
            dealStatusClass = 'waitreceiv'
            break
          case 5:
            //5退款申请中 退款审核失败
            dealStatusClass = 'aftersale'
            break
        }
        if ((item.OrderStatus == 2 || item.OrderStatus == 3 || item.OrderStatus == 4) && item.GroupOrderStatus == 3) {
          dealStatusClass = 'haspayed'
        }
        if (item.OrderType == 2) {
          if (item.OrderStatus == 2 && item.GroupOrderStatus == 2) {
            //黄色
            dealStatusClass = 'waitreceiv'
          } else if (item.GroupOrderStatus == 4 && (item.OrderStatus == 3 || item.OrderStatus == 2) && (item.IsRefunding == true || (item.IsAllRefund == true && item.IsRefunding == false))) {
            //红色
            dealStatusClass = 'aftersale'
          } else if (item.GroupOrderStatus == 3 && (((item.orderStatus == 2 || item.orderStatus == 3) && item.IsRefund == false && item.IsRefunding == false) || item.orderStatus == 4)) {
            //绿色
            dealStatusClass = 'haspayed'
          }
        }
        return dealStatusClass
      },
      //享库存兑换码
      async xiangkucunCouponCode(e) {
        const itemdata = e.currentTarget.dataset.item
        if (!this.$common.isNullOrEmpty(itemdata)) {
          //多个券码弹框点击
          if (itemdata.codeDisable) return
          itemdata.codeHide = false
          this.codeJson = itemdata
          this.$store.dispatch('userCard/setCodeJson', this.codeJson)
          return
        }
        const oid = e.currentTarget.dataset.id
        const postData = {
          OrderId: oid,
          MallId: this.$store.getters.mid,
        }
        const res = await this.$axios({ url: `api/shopping/Order/GetOrderVercode`, data: postData })
        if (res.m === 1 && res?.d) {
          const data = res.d
          data.forEach((item) => {
            item.barCodeUrl = this.$store.getters.domain + 'a/home/' + this.$store.getters.mid + '/service/CreateBarCode?code=' + item.Code + '&w=710&h=140'
            item.qrCodeUrl = this.$store.getters.domain + 'a/home/' + this.$store.getters.mid + '/service/CreateQrCode?code=' + item.Code + '&w=440&h=440'
            let statusname = ''
            item.codeDisable = true
            if (item.Status == 1) {
              statusname = '已核销'
            } else if (item.Status == 2) {
              statusname = '已退款'
            } else {
              item.codeDisable = false
            }
            item.statusname = statusname
            item.Photo = this.$common.formatImgUrl(item.Photo, 160, 160, 1, 100)
            item.timeS = `${this.$common.dateFormat(item.StartTime, 'MM-dd HH:ss')}-${this.$common.dateFormat(item.EndTime, 'MM-dd HH:ss')}`
            item.cardNo = data[0].Code
            item.codeHide = true
            item.RefreshTime = 0
            item.cardTitle = ''
            item.VerificationCode = item.Code
          })
          if (data.length === 1) {
            data[0].codeHide = false
            this.codeJson = data[0]
            this.$store.dispatch('userCard/setCodeJson', this.codeJson)
          } else {
            this.xiangkucunCodeList = data
            this.$showModal({
              name: 'mcModal1',
              showCancel: false,
              confirmText: '关闭',
              success: (res) => {},
            })
          }
        }
      },
      closeCode() {
        this.codeJson.codeHide = true
      },
      //兑换码
      couponCode: function (e) {
        var couponlist = e.currentTarget.dataset.item
        this.couponList = couponlist
        if (!couponlist[0].coupon.isOnlyQuanToast) {
          this.$showModal({
            name: 'mcModal1',
            showCancel: false,
            confirmText: '关闭',
            success: (res) => {},
          })
        } else {
          this.quanCode = Object.assign({ key: new Date().getTime() }, couponlist[0].coupon)
        }
      },
      //提货券
      async pickUpCode(e) {
        var oid = e.currentTarget.dataset.oid
        const res = await this.$axios({ url: `api/shopping/Coupon/GetCoupon?_mid=${this.$store.getters.mid}&oid=${oid}`, data: {} })
        if (res?.d?.Coupon) {
          const data = res.d.Coupon
          data.VCode_href = `${this.$store.getters.domain}a/home/${this.$store.getters.mid}/service/CreateQrCode?code=${data.VCode}&w=440&h=440`
          this.toastCodeData = data
          this.$showModal({
            name: 'mcquanModal',
            showCancel: false,
            confirmText: '关闭',
            success: (res) => {},
          })
        } else {
          this.$$common.showToast(res?.e || '券获取失败，请重试')
        }
      },
      //确认收货
      confirmReceive(e) {
        var orderTradeId = e.currentTarget.dataset.orderid
        this.$showModal({
          name: 'mcModal',
          title: '提示',
          content: '确认已收货？',
          success: (res1) => {
            if (res1.confirm) {
              this.handleModal({ type: 'confirm', id: orderTradeId })
            }
          },
        })
      },
      //取消订单
      btnCanleOrder: function (e) {
        var orderTradeId = e.currentTarget.dataset.orderid
        this.$showModal({
          name: 'mcModal',
          title: '提示',
          content: '确认取消订单？',
          success: (res1) => {
            if (res1.confirm) {
              this.handleModal({ type: 'cancle', id: orderTradeId })
              // 点击确定
            }
          },
        })
      },
      async handleModal(modalData) {
        let url = `api/shopping/Order/CancelOrder?_mid=${this.$store.getters.mid}&orderTradeId=${modalData.id}`
        let tit = '取消成功'
        let err = '取消订单失败请重试！'
        if (modalData.type === 'confirm') {
          url = `api/shopping/Order/ConfirmReceive?_mid=${this.$store.getters.mid}&orderId=${modalData.id}`
          tit = '确认收货成功'
          err = '确认收货失败请重试！'
        }
        const res = await this.$axios({ url, data: {} })
        if (res.m === 1) {
          uni.showToast({
            title: tit,
            icon: '',
            image: '',
            duration: 10,
            mask: true,
            success:  (res)=> {
              this.confirmType = 0
              this.mescroll.resetUpScroll()
            },
          })
        } else {
          this.$common.showToast(res?.e || err)
        }
      },
      // 再次购买
      async buyagain(e) {
        const shopOderDetailList = e.currentTarget.dataset.shopitem
        const oderShoplist = []
        shopOderDetailList.forEach((data) => {
          oderShoplist.push({
            propertyValueIds: data.PropertyValueIds,
            productId: data.ProductID,
            quantity: data.Quantity,
          })
        })
        const res = await this.$axios({ url: `api/shopping/Userinfo/AddShoppingCartBatch?_mid=${this.$store.getters.mid}&sid=${shopOderDetailList[0].ShopID}&itemsStr=${JSON.stringify(oderShoplist)}`, data: {} })
        if (res.m === 1) {
          this.$common.goRoutePage({ url: '/v/shopping/shoppingcart' })
        } else {
          this.$common.showToast(res?.e || '请求失败请重试！')
        }
      },
      //处理定时器
      handleInterval: function () {
        if (this.listdata == null || this.listdata.length === 0) {
          return
        }
        if (this.intervalStarted) {
          return
        }
        this.intervalStarted = true
        this.timeInterval()
      },
      timeInterval: function () {
        this.setTimeInterval = setInterval(() => {
          this.countdown()
        }, 1000)
      },
      countdown() {
        const list = this.listdata
        const dateNow = +new Date() - this.timeDiff
        if (list?.length === 0) return
        list.forEach((order, i) => {
          if (order.OrderStatus === 1) {
            const exprietime = +new Date(order.PayRemainTime)
            if (dateNow < exprietime) {
              order.statusText = '待支付'
              order.statusClass = 'cor-blue'
              const leftTime = (exprietime - dateNow) / 1000
              const s = parseInt(leftTime % 60) //秒
              const m = parseInt((leftTime / 60) % 60) //分
              this.$set(order,'time',{
                minute: m,
                second: s,
              })
            } else {
              order.OrderStatus = 12
              order.OrderStatusName = '交易关闭'
              order.dealStatusClass = ''
            }
          }
        })
        if (list.length > 0) {
          this.listdata =  list
          this.dateNow = dateNow
        }
      },
      //订单状态按钮点击
      orderstateBtnClicked(e) {
        setTimeout(() => {
          this.indexNum = e != undefined ? e.currentTarget.dataset.index : this.indexNum
          this.orderStatus = this.categories[this.indexNum].Id
          this.mescroll.resetUpScroll()
        }, 300)
      },
      onShareTimeline: function () {
        return {
          title: this.resultData.GProductDetail.ProductName,
        }
      },
      downCallback() {
        this.mescroll.resetUpScroll()
      },
      /*上拉加载的回调: 其中page.num:当前页 从1开始, page.size:每页数据条数,默认10 */
      upCallback(page) {
        //联网加载数据
        this.getList(page)
      },
    },
  }
</script>
<style lang="scss" scoped>
  .mallOrder {
    background-color: #eee;
    height: 100%;
    position: relative;
    .tabs {
      border-bottom: 1rpx solid $bg-gray-color;
      background: #fff;
      position: fixed;
      top: 0;
      width: 100%;
      z-index: 10;
      .item {
        flex: 1;
        font-size: 28rpx;
        color: #999;
        height: 96rpx;
        line-height: 96rpx;
        text-align: center;
        position: relative;
        &:first-of-type {
          color: #000;
        }
        &.selected {
          position: relative;
          &::after {
            display: block;
            content: '';
            width: 40rpx;
            height: 6rpx;
            background: $theme-color;
            position: absolute;
            bottom: 0;
            left: 50%;
            margin-left: -20rpx;
            border-radius: 4rpx;
          }
        }
        text {
          position: absolute;
          top: 35rpx;
          margin-top: -10rpx;
          line-height: 28rpx;
          padding: 0 10rpx;
          background: #f76a49;
          border-radius: 30rpx;
          color: #fff;
          font-size: 20rpx;
        }
      }
    }
  }
  .mallList {
    .mallItem {
      padding: 0 32rpx;
      background: #fff;
      margin: 20rpx;
      border-radius: 16rpx;
      .mall-name {
        line-height: 70rpx;
        border-bottom: 1rpx solid #eee;
        display: flex;
        justify-content: space-between;
        .tit-box {
          display: flex;
          align-items: center;
          .tit {
            max-width: 450rpx;
            color: #999;
          }
          .arrow-r {
            width: 16rpx;
            height: 16rpx;
            border: #999 solid;
            border-width: 1rpx 1rpx 0 0;
            transform: rotate(45deg);
          }
        }

        .tips {
          color: #999;
        }
      }
      .item-list {
        padding: 20rpx;
        margin-bottom: 10rpx;
        border-radius: 16rpx;
        background: #fafafa;
        .item {
          margin-bottom: 20rpx;
          &:last-of-type {
            margin-bottom: 0;
          }
          .left {
            width: 120rpx;
            height: 120rpx;
            margin-right: 32rpx;
            position: relative;
            .tips {
              width: 60rpx;
              height: 30rpx;
              position: absolute;
              left: 0;
              top: 0;
              background-image: linear-gradient(90deg, #3c3c3c 0%, #040404 100%);
              border-radius: 16rpx 4rpx 16rpx 4rpx;
              display: flex;
              align-items: center;
              justify-content: center;
              text {
                font-size: 20rpx;
                background: linear-gradient(to right, #ffdcb2 0%, #ffb47a 100%);
                -webkit-background-clip: text;
                color: transparent;
              }
            }

            image {
              width: 120rpx;
              height: 120rpx;
              border-radius: 16rpx;
              background: $bg-gray-color;
              margin: 0 auto;
            }
          }
          .right {
            width: 470rpx;
            .name {
              overflow: hidden;
              white-space: nowrap;
              text-overflow: ellipsis;
              color: #444;
              font-size: 28rpx;
              margin-bottom: 10rpx;
            }
            .info {
              color: $gray-300;
              font-size: 24rpx;
              overflow: hidden;
              white-space: nowrap;
              text-overflow: ellipsis;
            }
            .right-bottom {
              display: flex;
              justify-content: space-between;
              align-items: center;
              margin-top: 24rpx;
              width: 460rpx;
              .right-sum {
                overflow: hidden;
                white-space: nowrap;
                text-overflow: ellipsis;
                font-size: 34rpx;
                color: #444;
                font-weight: bold;
                .money {
                  font-size: 22rpx;
                }
              }
              .right-quantity {
                font-size: 24rpx;
                color: $gray-300;
                line-height: 24rpx;
              }
            }
          }
        }
      }
      .all-money {
        margin: 20rpx 0;
        &::before {
          display: block;
          content: '';
          flex: 1;
        }
        .num {
          color: #444;
          font-size: 24rpx;
          white-space: nowrap;
        }
        .money {
          color: #000;
          font-size: 40rpx;
          font-weight: bold;
          white-space: nowrap;
          .moneys {
            font-size: 24rpx;
          }
        }
        .freight {
          color: #999;
          white-space: nowrap;
          font-size: 24rpx;
        }
      }
      .foot-btns {
        padding: 20rpx 0;
        border-top: 1rpx solid #eee;
        &::before {
          display: block;
          content: '';
          flex: 1;
        }
        button {
          min-width: 160rpx;
          line-height: 64rpx;
          background: #f9f9f9;
          border: 1rpx solid rgba(5, 5, 5, 0.1);
          padding: 0 20rpx;
          margin-left: 20rpx;
          border-radius: 32rpx;
          font-size: 24rpx;
          color: #444;
          height: 64rpx;
          &.toev-btn {
            background: rgba(#d6b072, 0.12);
            color: $theme-color;
            border-color: transparent;
          }
        }
      }
      .pickewm {
        color: #fff;
        // background: linear-gradient(-132deg, #ff9f5a 0%, #fecd56 100%);
        background: $btn-bg;
        min-width: 160rpx;
        margin-left: 20rpx;
        padding: 0 20rpx;
        border-radius: 28rpx;
        min-width: 160rpx;
        line-height: 64rpx;
        height: 64rpx;
        text-align: center;
        .uiconfont {
          display: inline-block;
          font-size: 24rpx;
          margin-right: 4rpx;
          vertical-align: top;
        }
      }
    }
    .waitpay {
      .mall-name {
        .tips {
          color: #4a90e2;
        }
      }

      .all-money {
        .money {
          color: $theme-color;
        }
      }
      .foot-btns {
        &::before {
          display: block;
          content: '';
          flex: 0;
        }
        .counttime {
          flex: 1;
          color: #999;
          font-size: 24rpx;
        }
        .topay {
          background: rgba(212, 174, 113, 0.12);
          border: 1rpx solid rgba(212, 174, 113, 0.12);
          color: $theme-color;
        }
      }
    }
    .waitreceiv {
      .mall-name {
        .tips {
          color: $theme-color;
        }
      }
    }
    .aftersale {
      .mall-name {
        .tips {
          color: #f76a49;
          &.refunded {
            color: #999;
          }
        }
      }
    }
    .waitreceiv,
    .aftersale {
      .all-money {
        .money {
          color: $gray-500;
        }
      }
    }
    .haspayed {
      .mall-name {
        .tips {
          color: $redtip-color;
        }
      }
    }
  }

  .depop {
    image {
      display: block;
      width: 320rpx;
      height: 320rpx;
      margin: 20rpx auto;
    }
  }

  .concact {
    padding: 30rpx;
    text-align: center;
    text {
      color: #5970a0;
      font-size: 26rpx;
    }
  }
  .uiconfont {
    font-size: 12px;
  }
  .quanpop {
    height: 85%;
    z-index: 100;
    .infortitle {
      background: rgba(247, 106, 73, 0.12);
      color: #f76a49;
      font-weight: bold;
      font-size: 24rpx;
      text-align: center;
      height: 64rpx;
      line-height: 64rpx;
    }
    .quanlist {
      background: #ffff;
      padding: 24rpx;
      .quantitle {
        font-size: 28rpx;
        color: #999;
        line-height: 28rpx;
        margin: 24rpx 0 16rpx 0rpx;
      }
    }
    .xkcs {
      margin: 24rpx;
      box-shadow: 0 0 32px 0 rgba(0, 0, 0, 0.06);
      border-radius: 16px;
      .item_disable {
        filter: grayscale(100%);
        opacity: 0.5;
      }
      .xkc {
        display: flex;
        align-items: center;
        justify-content: space-between;
        padding: 24rpx;
        margin-bottom: 16rpx;
        &-lft {
          display: flex;
          align-items: center;
          .img {
            width: 80rpx;
            height: 80rpx;
            border-radius: 16rpx;
            margin-right: 24rpx;
          }
          .lft-rig {
            display: flex;
            flex-direction: column;
            .rig-tp {
              font-size: 28rpx;
              color: #444444;
              margin-bottom: 8rpx;
            }
            .rig-btm {
              font-size: 24rpx;
              color: #999999;
            }
          }
        }
        &-rig {
          .uiconfont {
            font-size: 32rpx;
            color: #666;
            padding: 16rpx;
          }
          .rig-txt {
            font-size: 24rpx;
            color: #999999;
          }
        }
      }
    }
  }
</style>
