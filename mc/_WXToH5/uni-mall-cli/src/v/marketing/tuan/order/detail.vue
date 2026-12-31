<template>
  <view>
    <mc-head title="订单详情"></mc-head>
    <view class="grp pagebottom190" :style="wrapStyle">
      <view v-if="orderData.Order.OrderStatus == 10" class="flm-prot font14"> <text class="uiconfont uicon-wait"></text>温馨提示:请您在{{ time.m }}分{{ time.s }}秒内去支付,逾时将取消订单 </view>
      <view class="grp-item">
        <view class="flm-inner dis_flex">
          <view class="pic">
            <image :src="orderData.Order.imgSrc"></image>
          </view>
          <view class="flm-box box_flex">
            <text class="tit font16">{{ tuanName }}</text>
            <view class="spgrp-pirce">
              <text class="fc_default font18">￥{{ orderData.Order ? orderData.Order.TuanPrice : '' }}</text>
              <text class="type font14">×{{ orderData.Order ? orderData.Order.Count : '' }}</text>
            </view>
          </view>
        </view>
      </view>
      <view class="flm-con">
        <view class="flm-detaillist font14">
          <view class="item f_color999">
            <text>小计</text>
            <text class="fr">￥{{ orderData.Order ? orderData.Order.tuanTotalPrice : '' }}</text>
          </view>
          <view class="item f_color999" v-if="orderData.Order.TuanType == 2 && orderData.Order.GroupId > 0">
            <text>拼单优惠{{ orderData.Order.IsGroupMaster ? '（拼主）' : '' }}</text>
            <text class="fr">-￥{{ orderData.Order.discountTotalPrice }}</text>
          </view>
          <view class="item f_color999" v-if="orderData.Order.disPrice > 0">
            <text>会员优惠{{ orderData.Order.isVipCard ? '(付费会员)' : '' }}</text>
            <text class="fr">-￥{{ orderData.Order.disPrice }}</text>
          </view>
          <view class="item f_color999" v-if="orderData.Order.ScorePrice > 0">
            <text>{{ jifen }}抵扣</text>
            <text class="fr">-￥{{ orderData.Order.ScorePrice }}（{{ orderData.Order.UsedScore }}{{ jifen }})</text>
          </view>
        </view>
      </view>
      <view class="grptotal bor_t_none">
        <!--成功f-green 退款中f_tipcolor-->
        <text :class="'fstate ' + orderData.Order.orderStateClass">{{ orderData.Order.orderStateText }}</text>
        <text v-if="orderData.Order.couponStatus" :class="'fstate ' + orderData.Order.orderStateClass">（{{ orderData.Order.couponStatus }}）</text>
        <!-- <text wx:if="{{orderData.Order.orderStateText != '已支付'}}" class="cor-blue lword">{{orderData.Order.orderStateText}}</text> -->
        <text class="fr num"
          >实付：<text class="fc_default" style="font-size: 35rpx">{{ orderData.Order.payInfo }}</text></text
        >
      </view>
      <!-- 拼单 -->
      <view class="fighting" v-if="orderData.Order.TuanType == 2 && groupDetail && (orderData.Order.GroupStatus == 20 || orderData.Order.GroupStatus == 40)">
        <template v-if="orderData.Order.GroupStatus == 20 && groupDetail.OfferedNumber == groupDetail.GroupPeopleNumber">
          <!--等待结果-->
          <view class="waitres taC">
            <image src="https://i1.mallcoo.cn/sp_mall/6edbo307-066c-4328-a66a-8306f7ccc253.png"></image>
            <text>请耐心等待拼单结果</text>
          </view>
        </template>
        <template v-else>
          <view class="item marb_none">
            <view class="lattend dis_flex">
              <view :class="(orderData.Order.GroupStatus == 40 ? 'taC' : '') + ' box_flex'">
                <view class="flord">
                  <view class="tag">拼主</view>
                  <image :src="groupDetail.LeaderAvatar"></image>
                </view>
                <view class="faudience">
                  <view class="imgs">
                    <template v-for="(item, index) in groupDetail.GroupMemberInfos" :data-idx="index">
                      <image v-if="index < 4" :key="index" :src="item.Avatar"></image>
                    </template>
                    <image
                      v-if="orderData.Order.GroupStatus == 20 && groupDetail.OfferedNumber < groupDetail.GroupPeopleNumber && groupDetail.OfferedNumber < 4"
                      src="https://i1.mallcoo.cn/sp_mall/6ed71bc7-ada1-44cc-8222-e830fb1a634f.png"
                    ></image>
                  </view>
                </view>
              </view>
              <mc-share :shareDataGlobal="shareData" v-if="orderData.Order.GroupStatus == 20 && groupDetail.OfferedNumber < groupDetail.GroupPeopleNumber" btntype="2">
                <text class="invitebtn">邀请好友</text>
              </mc-share>
            </view>
            <view class="taC font14" v-if="orderData.Order.GroupStatus == 40">{{ groupDetail.formSuccessTime }}</view>
            <view class="pad16" v-if="orderData.Order.GroupStatus == 20 && groupDetail.OfferedNumber < groupDetail.GroupPeopleNumber">
              <text
                >还差<text class="fc_default">{{ groupDetail.GroupPeopleNumber - groupDetail.OfferedNumber }}人</text>即可拼单成功</text
              >
              <text class="f_color999 fr">{{ groupDetail.lastTime }}</text>
            </view>
          </view>
        </template>
      </view>
      <!--团购物品-->
      <view class="groupwords mart8">
        <view class="tit font16">团购物品</view>
        <mc-quan ref="mcquan" class="bind-moblie" :customQuanData="customQuanData"></mc-quan>
      </view>
      <!--订单明细-->
      <view class="flm-con">
        <view class="tit">订单明细</view>
        <view class="flm-detaillist font14">
          <view class="item">
            <text class="f_color999">订单号</text>
            <text class="fr">{{ orderData.Order.Id }}</text>
          </view>
          <view class="item">
            <text class="f_color999">下单时间</text>
            <text class="fr">{{ orderData.Order.createTime }}</text>
          </view>
          <view class="item">
            <text class="f_color999">类型</text>
            <text class="fr">{{ orderData.Order.tuanTypeName }}</text>
          </view>
          <view v-if="orderData.Order.orderStateText != '' && orderData.Order.orderStateText != '已支付'" class="item">
            <text class="f_color999">状态</text>
            <view style="display: flex">
              <text class="fr fc_default" v-if="orderData.Order.orderStateTextRe">（{{ orderData.Order.orderStateTextRe }})</text>
              <text class="fr">{{ orderData.Order.orderStateText }}</text>
            </view>
          </view>
          <view class="item buyer_msg_lay" v-if="orderData.IsOpenBuyerMsg">
            <text class="f_color999">买家留言</text>
            <text class="fr msg">{{ orderData.Order.BuyerMsg ? orderData.Order.BuyerMsg : '无' }}</text>
          </view>
        </view>
      </view>
      <view v-if="orderData.Order.ispaysuccess && orderData.Order.PayCash > 0" class="sp-grp mart10" @tap="gotoPage" :data-url="orderData.Order.payDetail">
        <view class="refsuc clearfixed f_color666">查看支付明细{{ orderData.Order.payEx }}</view>
      </view>
      <view class="tuan-btn-wrap">
        <view v-if="orderData.phone != '' && orderData.Order.OrderStatus != 10" @tap="callPhone" :data-tel="orderData.phone" class="custel"> <text class="uiconfont uicon-linetel"></text>客服电话 </view>
        <view v-if="qrCodeConfig.businessConfigId && orderData.Order && orderData.Order.OrderStatus != 10" class="qycode-btn" @tap="handleOpenQrCode"><view class="qycode-logo"></view>加入企微</view>
      </view>
      <view v-if="orderData.Order.orderStateText == '已支付' || orderData.Order.orderStateText == '拼单成功'" class="fixb_btn" @tap="gotoPage" :data-url="orderData.Order.tuanOrderDetail">
        <button class="btn2">查看团购单</button>
      </view>
      <view v-if="btnTitle == '去支付'" class="fixb_btn">
        <button class="btn1" @tap="cancelOrderShowFun">取消订单</button>
        <button class="btn2" @tap="tapProxy" data-tap="paytab" :data-msgkey="orderData.Order.TuanType == 2 ? 102 : ''">去支付</button>
      </view>

      <!-- 券码弹窗 -->
      <mc-modal ref="codeModal">
        <view class="depop">
          <view class="taC font16 mart20">{{ toastCodeData.name }}</view>
          <image :src="toastCodeData.imageurl" mode="widthFix"></image>
          <view class="taC font14">{{ toastCodeData.code }}</view>
        </view>
      </mc-modal>
      <!-- 取消订单弹窗 -->
      <mc-modal ref="cancelModal"></mc-modal>
    </view>
    <!--mc-poppay组件-->
    <mc-poppay ref="popPay"></mc-poppay>
    <!-- 企微码组件 -->
    <mc-qycode ref="mcQyCode"></mc-qycode>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        oid: '',
        //团购订单编号
        btndatahref: '',
        //底部按钮跳转链接
        btnTitle: '',
        //底部按钮名称
        payButtonStatus: '',
        orderData: {
          Order: 0,
          phone: '',
        },
        //订单信息
        time: {
          s: '',
          m: '',
        },
        //倒计时消息
        intervalStarted: false,
        //定时器是否开启
        setTimeInterval: '',
        //券码展示
        toastCodeData: {
          name: '',
          imageurl: '',
          code: '',
        },
        //券码展示内容
        customQuanData: {},
        //券组件数据
        setPinInterval: '',
        timeDiff: 0,
        timer: 0,
        beginShare: false,
        isHiddenFriends: false,
        posterdata: {}, //海报分享数据
        tuanName: '',
        jifen: '',
        groupDetail: {
          OfferedNumber: false,
          GroupPeopleNumber: false,
          LeaderAvatar: '',
          GroupMemberInfos: [],
          formSuccessTime: '',
          lastTime: '',
        },
        tuanDetailRes: {
          GroupPrice: '',
          showPriceOnly: false,
          payment: '',
        },
        serverTime: '',
        canInvite: '',
        imgUrl: '',
        qrCodeConfig: {},
        subscribeMessageConfig: [
          {
            msgkey: 102,
            template: null,
          },
        ],
      }
    },
    computed: {
      ...mapGetters(['platform', 'isInsideWechat']),
    },

    components: {},
    props: {},

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (option) {
      this.options = this.$Route.query
      this.oid = this.options.oid || ''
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
      this.getdata()
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {
      this.intervalStarted = false
      this.timer = 0
      clearInterval(this.setPinInterval)
      clearInterval(this.setTimeInterval)
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {
      this.intervalStarted = false
      this.timer = 0
      clearInterval(this.setPinInterval)
      clearInterval(this.setTimeInterval)
    },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {},

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
      this.closepal()
      return this.shareData
    },
    methods: {
      async getdata() {
        const self = this
        var postData = {
          MallID: self.$store.getters.mid,
          OrderId: this.oid,
        }
        const res = await this.$axios({ url: `api/tuan/Order/Detail`, data: postData })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          self.tuanName = res.d.Order.TuanName
          this.Sa = {
            ...this.Sa,
            id: res.d.Order.Id,
            tit: res.d.Order.TuanName,
          }
          if (res.d.Order.OrderStatus == 0 || res.d.Order.OrderStatus == 10) {
            if (res.d.NewPay) {
              //显示底部去支付按钮
              if (res.d.Order.PayOrderCreated) {
                self.btndatahref = `v/payment/detail?id=${self.oid}` //支付页
                self.btnTitle = '去支付'
              } else {
                self.createPayOrder()
              }
            } else {
              //跳转到未付款状态页
              const routeUrl = `${self.$store.getters.domain}a/tuan/${self.$store.getters.mid}/order/Payment?oid=${self.oid}`
              self.$common.goRoutePage({ url: routeUrl })
              return
            }
          }

          let order_status = ''
          switch (res.d.Order.OrderStatus) {
            case 0: //初始化
            case 10:
              //待支付
              order_status = '待支付'
              break

            case 20:
              //用户取消
              order_status = '订单关闭'
              res.d.Order.orderStateTextRe = '已取消'
              break

            case 40: //已支付
            case 60:
              //已完成
              order_status = '已支付'
              break

            case 70:
              order_status = '订单关闭'
              res.d.Order.orderStateTextRe = self.jifen + '扣减失败'
              break

            case 80:
              order_status = '订单关闭'
              res.d.Order.orderStateTextRe = '拼团过期'
              break

            default:
              order_status = '订单关闭'
              res.d.Order.orderStateTextRe = '支付超时'
              break
          }

          self.getTuanDetail(res.d.Order)
          self.handel_item(res.d, order_status)
          self.handleQuanData(res.d, order_status)
          self.getTuanQrCodeConfig(res.d.Order.TuanId)
        }
      },
      async getTuanDetail(order) {
        const self = this
        var postData = {
          MallID: self.$store.getters.mid,
          TuanId: order.TuanId,
          DataSource: this.$store.getters.tuanDataSource,
        }
        const res = await this.$axios({ url: `api/tuan/Tuan/Detail`, data: postData })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const dataResult = res.d.Tuan
          dataResult.GroupPrice = dataResult.GroupPrice.toFixed(2)
          dataResult.showPriceOnly = true

          if (dataResult.IsCompatFullScore) {
            if (dataResult.IsAllowScoreDeduct) {
              dataResult.showPriceOnly = false

              if (dataResult.Type == 2) {
                dataResult.payScore = dataResult.GroupPayScore
                dataResult.payAmount = dataResult.GroupPayAmount
              }

              if (dataResult.payAmount > 0) {
                dataResult.payment = '￥' + dataResult.payAmount

                if (dataResult.payScore > 0) {
                  dataResult.payment += ' +' + dataResult.payScore + self.jifen
                }
              } else {
                if (dataResult.payScore > 0) {
                  dataResult.payment = dataResult.payScore + self.jifen
                }
              }
            }
          }
          dataResult.bigImageShare = self.$common.formatImgUrl(dataResult.BigImage, 680, 380, 1)
          dataResult.qrSharePath = `/${self.$store.getters.mid}/tu/de?id=${dataResult.Id}-${order.GroupId}` //跳转链接
          dataResult.qrShare = `${process.env.VUE_APP_API_LITEAPP}/WxMiniAppCode/GetWxaCodeUnlimit2?appid=${self.$store.getters.appId}&path=`
          const postdataImg = dataResult.BigImage //生成海报需要
          let postBiImage = 'https://i1.mallcoo.cn/sp_mall/63scw028-2ddb-4f6a-a7bc-fc0f3e4a0483.png'
          dataResult.BigImage = self.$common.formatImgUrl(dataResult.BigImage, 738, 410, 1)
          let postdataBouns = 0
          let postdataPrice = 0
          if (dataResult.Type == 2) {
            postdataPrice = dataResult.GroupPrice
            postBiImage = 'https://i1.mallcoo.cn/sp_mall/66s7wbce-6d18-41da-b0ad-1f311feebbeb.png'
          } else {
            if (dataResult.Type == 3) {
              postBiImage = 'https://i1.mallcoo.cn/sp_mall/65s1wfe4-8488-452d-841d-8b815e7c2a14.png'
            }
            dataResult.qrPrice = dataResult.Price
            postdataPrice = dataResult.Price
          }
          if (dataResult.IsCompatFullScore && dataResult.IsAllowScoreDeduct) {
            if (dataResult.Type == 2 && !dataResult.IsAllowDynamicDeduct) {
              if (dataResult.TuanPayAmount > 0) {
                postdataPrice = dataResult.TuanPayAmount

                if (dataResult.TuanPayScore > 0) {
                  postdataBouns = dataResult.TuanPayScore
                }
              } else {
                postdataBouns = dataResult.TuanPayScore
              }

              if (dataResult.GroupPayAmount > 0) {
                postdataPrice = dataResult.GroupPayAmount

                if (dataResult.GroupPayScore > 0) {
                  postdataBouns = dataResult.GroupPayScore
                }
              } else {
                postdataBouns = dataResult.GroupPayScore
              }

              if (dataResult.GroupMasterPayAmount > 0) {
                postdataPrice = dataResult.GroupMasterPayAmount

                if (dataResult.GroupMasterPayScore > 0) {
                  postdataBouns = dataResult.GroupMasterPayScore
                }
              } else {
                if (dataResult.GroupMasterPayScore > 0) {
                  postdataBouns = dataResult.GroupMasterPayScore
                }
              }
            }
          }
          const detailUrl = `${self.$store.getters.domain}v/marketing/tuan/detail?tid=${dataResult.Id}&gid=${order.GroupId}`
          self.tuanDetailRes = dataResult
          self.posterdata = {
            titType: dataResult.Type,
            //团购 秒杀 拼团
            Bonus: postdataBouns,
            SkuPrice: postdataPrice,
            MarketPrice: dataResult.MarketPrice,
            shareTitle: dataResult.Name,
            //商品名称
            goodsImg: self.$common.formatImgUrl(postdataImg, 750, 750, 4, 80, 'jpg'),
            //商品图片
            miniQrcode: `${self.$store.getters.domain}${process.env.VUE_APP_API_LITEAPP}/WxMiniAppCode/GetWxaShortCode?appId=${self.$store.getters.appId}&path=${encodeURIComponent(detailUrl)}&mallId=${self.$store.getters.mid}`, //分享链接地址
            unionQrcode: encodeURIComponent(`${self.$store.getters.domain}v/index/index?mid=${this.$store.getters.mid}&url=${encodeURIComponent(detailUrl)}`), //非微信环境二维码地址
            //分享链接地址
            bImg: postBiImage, //爆款图标
          }
          self.getShareData(order.TuanId)
          // #ifdef MP-WEIXIN
          dataResult.AllowShare ? uni.showShareMenu({}) : uni.hideShareMenu({})
          // #endif
        }
      },
      getUid: function () {
        return this.$store.getters.uid || ''
      },
      async getGroupDetail(groupId, tuanId) {
        const self = this
        var postData = {
          MallID: self.$store.getters.mid,
          TuanId: tuanId,
          GroupId: groupId,
          UserId: this.getUid(),
        }
        const res = await this.$axios({ url: `api/tuan/Tuan/GetGroupDetail`, data: postData })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const groupDetail = res.d.GroupInfo

          if (groupDetail) {
            if (self.$common.isNullOrEmpty(groupDetail.LeaderAvatar)) {
              groupDetail.LeaderAvatar = 'https://i1.mallcoo.cn/mc/56465fb0-7d5f-4940-bb9e-a09cb3002f0b_158x159_0_0_80.jpg'
            } else {
              if (groupDetail.LeaderAvatar.indexOf('http') == -1) {
                groupDetail.LeaderAvatar = self.$common.formatImgUrl(groupDetail.LeaderAvatar, 48, 48, 1, 80)
              }
            }

            const groupMemberInfos = groupDetail.GroupMemberInfos

            if (groupMemberInfos.length > 0) {
              for (var n in groupMemberInfos) {
                if (self.$common.isNullOrEmpty(groupMemberInfos[n].Avatar)) {
                  groupMemberInfos[n].Avatar = 'https://i1.mallcoo.cn/mc/56465fb0-7d5f-4940-bb9e-a09cb3002f0b_158x159_0_0_80.jpg'
                } else {
                  if (groupMemberInfos[n].Avatar.indexOf('http') == -1) {
                    groupMemberInfos[n].Avatar = self.$common.formatImgUrl(groupMemberInfos[n].Avatar, 48, 48, 1, 80)
                  }
                }
              }
            }

            const groupStatus = self.orderData.Order.GroupStatus

            if (groupStatus == 20) {
              if (!self.$common.isNullOrEmpty(groupDetail.ExpireTime)) {
                groupDetail.ExpireTime = groupDetail.ExpireTime * 1000
              }

              self.serverTime = res.d.ServerTime * 1000
              self.timeDiff = Date.now() - self.serverTime
              clearInterval(self.setPinInterval)
              self.timer = 0
              self.pinInterval()

              if (groupDetail.OfferedNumber < groupDetail.GroupPeopleNumber) {
                self.canInvite = true
              }
            } else if (groupStatus == 40) {
              groupDetail.formSuccessTime = self.$common.dateFormat(new Date(groupDetail.FormSuccessTime * 1000), 'yyyy-MM-dd HH:mm:ss')
            }
            self.groupDetail = groupDetail

            // 动态设置分享地址 跳转到团购详情
            let url = `/v/marketing/tuan/detail?tid=${self.orderData.Order.TuanId}` //跳转链接;
            const canInvite = self.canInvite
            if (canInvite) {
              url += '&gid=' + self.orderData.Order.GroupId
            }
            const shareUrl = `/v/index/index?mid=${self.$store.getters.mid}&url=${encodeURIComponent(url)}`
            self.shareData = Object.assign({}, self.shareData, {
              title: self.groupDetail.TuanName,
              path: shareUrl,
            })
          }
        } else {
          self.$common.showToast(res.e)
        }
      },
      //获取分享数据
      async getShareData(tuanId) {
        const self = this
        var postData = {
          MallId: self.$store.getters.mid,
          TuanId: tuanId,
        }

        const res = await this.$axios({ url: `api/tuan/Tuan/Share`, data: postData })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          var data = res.d
          self.shareData = Object.assign({}, self.shareData, self.posterdata, {
            imageUrl: self.$common.formatImgUrl(data.Picture, 300, 240, 1, 100, '_raw'),
          })
        }
      },
      pinInterval: function () {
        const self = this
        this.setPinInterval = setInterval(function () {
          self.pinCountDown()
        }, 100)
      },
      pinCountDown: function () {
        let groupDetail = this.groupDetail

        if (groupDetail == null) {
          return
        }

        let timer = this.timer
        const serverTime = this.serverTime
        const expire = groupDetail.ExpireTime

        if (!this.$common.isNullOrEmpty(expire)) {
          const timeDifference = expire - serverTime - timer //时间差的毫秒数

          if (timeDifference > 0) {
            var ms = Math.floor((timeDifference % 1000) / 100)
            var sec = Math.floor((timeDifference / 1000) % 60)
            var min = Math.floor((timeDifference / 1000 / 60) % 60)
            var hour = Math.floor((timeDifference / 1000 / 60 / 60) % 24)
            var days = Math.floor(timeDifference / 1000 / 60 / 60 / 24)

            if (sec < 10) {
              sec = '0' + sec
            }

            if (min < 10) {
              min = '0' + min
            }

            if (hour < 10) {
              hour = '0' + hour
            }

            var day = ''

            if (days > 0) {
              day = days + '天'
            }

            groupDetail.lastTime = '剩余' + day + hour + ':' + min + ':' + sec + '.' + ms //console.log("groupDetail.lastTime = " + groupDetail.lastTime)
            this.$forceUpdate()
          } else if (timeDifference == 0) {
            groupDetail = null
            this.getdata()
          }
        }

        timer += 100
        this.timer = timer
        this.groupDetail = groupDetail
      },
      getCouponStatus: function (status) {
        let statusStr = ''
        switch (status) {
          case 10: //未发券
            statusStr = '未发券'
            break
          case 20: //发券失败
            statusStr = '发券失败'
            break
          case 40: //部分发券
            statusStr = '部分发券'
            break
          case 50: //发券中
            statusStr = '发券中'
            break
          default:
            statusStr = ''
            break
        }
        return statusStr
      },
      handel_item: function (data, order_status) {
        //处理详单
        const self = this
        const order = data.Order
        const orders = data.GoodsInfos
        let imgSrc = '' //Logo

        if (!this.$common.isNullOrEmpty(order.TuanSmallImage)) {
          imgSrc = this.$common.formatImgUrl(order.TuanSmallImage, 80, 80)
        } else {
          imgSrc = this.$common.formatImgUrl(order.TuanBigImage, 80, 80, 1)
        }
        order.imgSrc = imgSrc
        order.TotalPrice = order.TotalPrice.toFixed(2)
        order.TuanPrice = order.TuanPrice.toFixed(2)
        order.GroupPrice = order.GroupPrice.toFixed(2)
        order.PayCash = order.PayCash.toFixed(2)
        order.ScorePrice = order.ScorePrice.toFixed(2)
        order.tuanTotalPrice = (order.TuanPrice * order.Count).toFixed(2)

        if (order.IsGroupMaster) {
          order.discountTotalPrice = ((order.TuanPrice - order.GroupMasterPrice) * order.Count).toFixed(2)
        } else {
          order.discountTotalPrice = ((order.TuanPrice - order.GroupPrice) * order.Count).toFixed(2)
        }

        order.isVipCard = false
        if (order.PaidMemberDiscountPrice > 0) {
          order.isVipCard = true
          order.disPrice = (order.TuanPrice * order.Count - order.PaidMemberDiscountPrice * order.Count).toFixed(2)
        }
        if (!order.isVipCard && order.MemberDiscountPrice > 0) {
          order.disPrice = (order.TuanPrice * order.Count - order.MemberDiscountPrice * order.Count).toFixed(2)
        }

        if (order.PayCash == 0) {
          order.payInfo = order.UsedScore + self.jifen
        } else {
          order.payInfo = '￥' + order.PayCash

          if (order.UsedScore > 0) {
            order.payInfo += '+' + order.UsedScore + self.jifen
          }
        }

        let order_status_class = ''
        let order_status_text = order_status

        if (order_status == '已支付') {
          order_status_text = '已支付'
          order_status_class = 'f-green'
        }

        if (order_status_text == '待支付') {
          order_status_class = 'fc_default'
        }

        if (order_status_text == '订单关闭') {
          order_status_class = ''
        }

        if (order.TuanType == 2 && order.GroupId > 0 && order_status_text != '订单关闭') {
          switch (order.GroupStatus) {
            case 0:
              //初始化
              self.getGroupDetail(order.GroupId, order.TuanId)
              break

            case 10:
              //待开团
              order_status_text = '待支付'
              order_status_class = 'fc_default'
              self.getGroupDetail(order.GroupId, order.TuanId)
              break

            case 20:
              //拼单中
              order_status_text = '已支付，待拼单'
              order_status_class = 'fc_default'
              self.getGroupDetail(order.GroupId, order.TuanId)
              break

            case 30:
              //拼单失败
              order_status_text = '拼单失败'
              order_status_class = 'f_tipcolor'
              break

            case 40:
              //拼单成功
              order_status_text = '拼单成功'
              order_status_class = 'f-green'
              self.getGroupDetail(order.GroupId, order.TuanId)
              break
          }
        }

        order.orderStateText = order_status_text
        order.orderStateClass = order_status_class
        order.couponStatus = self.getCouponStatus(order.SendCouponStatus)

        for (var i in orders) {
          var dataorder = orders[i]
          if (order_status == '已支付') {
            dataorder.ImageUrl = self.$store.getters.domain + 'a/home/' + dataorder.ImageUrl
          }

          orders[i] = dataorder
        }

        const tuandetailurl = `v/marketing/tuan/order/tuandetail?oid=${self.oid}` // if (order_status == '待支付') {
        //   self.handleInterval();
        //   //self.countdown(+new Date(order.ExpireTimestamp * 1000));
        // }

        if (order_status == '已支付') {
          order.payDetail = `v/payment/detail?id=${self.oid}`
          order.tuanOrderDetail = tuandetailurl
        }

        if (order.PayOrderCreated && order.OrderStatus != 0 && (order.OrderStatus != 10) & (order_status != '订单关闭')) {
          //显示支付明细链接
          order.ispaysuccess = true
        }

        if (order.OrderStatus == 70) {
          order.ispaysuccess = true
          order.payDetail = `v/payment/detail?id=${self.oid}`
        }

        if (order.OrderStatus == 80 && !self.$common.isNullOrEmpty(order.SystemRefundOrderId)) {
          order.ispaysuccess = true
          order.payDetail = `v/payment/detail?id=${self.oid}`
        }
        order.payEx = !self.$common.isNullOrEmpty(order.SystemRefundOrderId) ? '(有退款)' : ''
        const tuan_type = order.TuanType == 2 ? '拼团' : order.TuanType == 1 ? '团购' : '秒杀'
        order.tuanTypeName = tuan_type
        order.createTime = self.$common.dateFormat(new Date(order.CreateTimestamp * 1000), 'yyyy-MM-dd HH:mm:ss') //商场电话

        if (!self.$common.isNullOrEmpty(data.Phone) && order.OrderStatus != 10) {
          data.phone = data.Phone
        }

        for (const i in orders) {
          let icontext, cardtype

          switch (orders[i].CardVoucherTypeShort) {
            case '代':
              cardtype = 1
              icontext = '代金券'
              break

            case '折':
              cardtype = 2
              icontext = '折扣券'
              break

            case '兑':
              cardtype = 3
              icontext = '兑换券'
              break

            case '惠':
              cardtype = 4
              icontext = '优惠券'
              break

            case '停':
              cardtype = 5
              icontext = '停车券'
              break

            case '团':
              cardtype = 7
              icontext = '团购券'
              break

            case '入':
              cardtype = 7
              icontext = '入场券'
              break
          }

          orders[i].icontext = icontext
          orders[i].cardtype = cardtype
        }
        self.orderData.IsOpenBuyerMsg = data.IsOpenBuyerMsg
        self.orderData.Order = order
        self.orderData.GoodsInfos = orders
        self.orderData.phone = data.phone
        if (order_status == '待支付') {
          self.handleInterval() //self.countdown(+new Date(order.ExpireTimestamp * 1000));
        }
      },

      //处理券组件数据
      handleQuanData(data, order_status) {
        const GoodsInfos = data.GoodsInfos

        if (order_status == '已支付') {
          if (this.orderData.Order.TuanType == 2 && this.orderData.Order.GroupId > 0 && this.orderData.Order.GroupStatus != 40) {
            const quanList = GoodsInfos.map((item) => {
              return {
                ID: item.CouponPutId,
                showCustomText: true,
                quanText: `X${data.Order.Count || 1}`,
              }
            })
            this.customQuanData = {
              maxDisplay: 2,
              //最大展示条数
              quanList,
            }
          } else {
            this.customQuanData = {
              maxDisplay: 2,
              //最大展示条数
              BusinessIDList: (GoodsInfos && GoodsInfos.length > 0 && GoodsInfos[0].BusinessIDList) || [],
              showCustomCode: true,
              pageUrl: this.pageUrl,
            }
          }
        } else {
          const quanList = GoodsInfos.map((item) => {
            return {
              ID: item.CouponPutId,
              showCustomText: true,
              quanText: `X${data.Order.Count || 1}`,
            }
          })
          this.customQuanData = {
            maxDisplay: 2,
            //最大展示条数
            quanList,
          }
        }
      },

      async createPayOrder() {
        const self = this
        var postData = {
          MallId: self.$store.getters.mid,
          SSL: true,
          Id: self.oid,
        } // var paybtn = $('#paybtn');
        self.payButtonStatus = false
        const res = await this.$axios({ url: `api/tuan/Order/CreatePayOrder`, data: postData })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const payUrl = `v/payment/detail?id=${self.oid}` //支付页
          self.$common.goRoutePage({ url: payUrl })
        } else {
          self.btnTitle = '去支付'
        }
      },
      //打电话
      callPhone: function (e) {
        uni.makePhoneCall({
          phoneNumber: e.currentTarget.dataset.tel,
        })
      },
      //券码展示
      codeBtnClicked: function (e) {
        this.toastCodeData = e.currentTarget.dataset
        self.$showModal({
          name: 'codeModal',
          title: '',
          showCancel: false,
          confirmText: '关闭',
          success: (res) => {
            if (res.confirm) {
              this.toastCodeData = {
                name: '',
                imageurl: '',
                code: '',
              }
              this.getdata()
            }
          },
        })
      },
      //倒计时处理
      countdown: function () {
        //obj:dom对象 end:过期时间
        const self = this
        const end = +new Date(self.orderData.Order.ExpireTimestamp * 1000)
        const now = +new Date()

        if (now < end) {
          const leftTime = parseInt((end - now) / 1000)
          const s = leftTime % 60 //秒
          const m = parseInt(leftTime / 60) //分
          self.time.m = m
          self.time.s = s
        } else {
          clearInterval(self.setTimeInterval)
          uni.showModal({
            title: '订单已经取消，请重新下单',
            showCancel: false,
            // cancelText:"取消",
            confirmText: '确定',
            success: function (res) {
              uni.navigateBack({}) //self.getdata();
            },
          })
        }
      },
      //处理定时器
      handleInterval: function () {
        if (this.orderData.Order == null || this.orderData.Order.OrderStatus != 10) {
          return
        }

        if (this.intervalStarted) {
          return
        }
        this.intervalStarted = true
        this.timeInterval()
      },
      timeInterval: function () {
        var self = this
        this.setTimeInterval = setInterval(function () {
          self.countdown()
        }, 1000)
      },
      //弹框
      paytab: function () {
        const self = this

        if (self.orderData.Order.TuanType == 2 && self.orderData.Order.GroupId > 0) {
          const now = Date.now()
          const expireTime = this.groupDetail.ExpireTime * 1000
          const isMaster = this.groupDetail.IsMaster

          if (now >= expireTime && !isMaster) {
            self.$common.showToast('拼单已过期，请重新下单')
            return
          }
        }
        self.$refs.popPay.accquireOrderInfo(this.oid)
      },
      closepal: function () {
        this.beginShare = false
      },
      cancelOrderShowFun: function () {
        this.$showModal({
          name: 'cancelModal',
          content: '确定要取消订单吗？',
          cancelText: '取消',
          confirmText: '确定',
          success: (res) => {
            if (res.confirm) {
              //验证码提交
              this.cancelOrder()
            }
          },
        })
      },
      async cancelOrder() {
        const self = this
        const postData = {
          MallId: self.$store.getters.mid,
          OrderId: this.oid,
        }
        const res = await this.$axios({ url: `api/tuan/Order/CancelOrder`, data: postData })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          if (res.d.OrderCanceled == true) {
            self.btnTitle = ''
            self.getdata()
          }
        } else {
          self.$common.showToast(res.e)
        }
      },

      onShareTimeline: function () {
        return {
          title: this.shareData.title,
          query: 'oid=' + this.oid + '&changeMid=' + this.$store.getters.mid,
        }
      },
      //点击分享操作
      shareThis: function () {
        this.beginShare = true
      },
      closeShare: function () {
        this.beginShare = false
      },
      async getTuanQrCodeConfig(tuanId) {
        let dataSource = 0
        if (this.platform === 'mp-weixin') {
          dataSource = 10
        } else if (this.isInsideWechat) {
          dataSource = 5
        } else {
          return
        }
        const res = await this.$axios({
          url: 'api/tuan/Enterprise/QueryEnterpriseConfig',
          data: {
            MallId: this.mid,
            TuanId: tuanId,
            Channel: 1,
            DataSource: dataSource,
            PageLocation: 1, // 1：订单详情页
          },
        })
        if (res.m === 1 && res.d) {
          if (res.d.BusinessConfigId) {
            this.qrCodeConfig = {
              businessConfigId: res.d.BusinessConfigId,
              extend: {
                codeType: 3,
                codeTitle: res.d.Extend.MainTitle,
                codeDesc: res.d.Extend.SubTitle,
              },
            }
          }
        }
      },
      handleOpenQrCode() {
        this.$refs.mcQyCode.init(this.qrCodeConfig)
      },
    },
  }
</script>
<style lang="scss" scoped>
  .grp {
    padding-bottom: 120rpx;
  }
  .flm-inner {
    .pic {
      margin-right: 36rpx;
      image {
        width: 160rpx;
        height: 160rpx;
        border-radius: 10rpx;
      }
    }
    .flm-box {
      .tit {
        line-height: 44rpx;
        height: 88rpx;
        word-break: break-all;
        overflow: hidden;
        text-overflow: ellipsis;
        display: -webkit-box;
        -webkit-box-orient: vertical;
        -webkit-line-clamp: 2;
      }
      .price {
        margin-top: 30rpx;
      }
      .spgrp-pirce {
        display: flex;
        align-items: center;
        margin-top: 30rpx; //50rpx
      }
      .type {
        color: $gray-400;
        font-size: $h4-font-size;
        margin-left: auto;
      }
    }
  }
  .grp-item {
    background-color: $white;
    .flm-inner {
      padding: 20rpx $padlr_normal; //32rpx
    }
  }
  .grp {
    .s_btn_lg {
      border-radius: 0 !important;
    }
    .grp-mardo {
      padding: 30rpx $padlr_normal 40rpx; //32rpx
      background-color: $block-bg-white;
      width: 100%;
      border: none;
      word-break: break-all;
      color: $gray-500;
      font-size: $h3-font-size;
      height: 370rpx;
      position: relative;
      .reviewicon {
        width: 174rpx;
        height: 170rpx;
        position: absolute;
        bottom: 1;
        right: 0;
        z-index: 1;
      }
    }
  }
  .flm-con .tit {
    padding: 20rpx $padlr_normal; //32rpx
    font-size: $h4-font-size;
    color: $gray-400;
  }
  .flm-detaillist {
    padding: 10rpx 0;
    background-color: $block-bg-white;
    position: relative;
    &:before {
      content: '';
      position: absolute;
      top: 0;
      left: 32rpx;
      right: 32rpx;
      height: 1rpx;
      background: $page-main-bg;
    }
    &:after {
      content: '';
      position: absolute;
      bottom: 0;
      left: 32rpx;
      right: 32rpx;
      height: 2rpx;
      background: $page-main-bg;
    }
    .item {
      padding: 14rpx $padlr_normal; //32rpx
      line-height: 32rpx;
      display: flex;
      justify-content: space-between;
    }
  }
  .grptotal {
    overflow: hidden;
    background-color: $block-bg-white;
    color: $gray-300;
    border-top: 1rpx $border-gray-color solid;
    padding: 20rpx $padlr_normal; //32rpx
    .fstate {
      display: inline-block;
      margin-top: 10rpx;
      font-size: 28rpx;
    }
    .num text {
      font-weight: bold;
      font-size: 44rpx;
    }
    .lword {
      line-height: 48rpx;
      font-size: $h4-font-size;
    }
  }
  /*拼团*/
  .fighting {
    background: $white;
    margin-top: 16rpx;
    font-size: 28rpx;
    padding-bottom: 16rpx;
    .tit {
      padding: 32rpx;
      color: $gray-500;
      .arrow-r {
        display: inline-block;
      }
    }
    .con {
      padding: 0 32rpx;
    }
    .item {
      overflow: auto;
      background: $white;
      box-shadow: 0 0 32rpx 0 rgba(0, 0, 0, 0.06);
      border-radius: 16rpx;
      margin-bottom: 20rpx;
      .flord {
        padding: 28rpx 40rpx 28rpx 0;
        display: inline-block;
        image {
          border-radius: 100%;
          width: 48rpx;
          height: 48rpx;
          margin-top: 15rpx;
        }
        .tag {
          width: 48rpx;
          line-height: 28rpx;
          background-image: $btn-bg;
          font-size: 20rpx;
          color: $white;
          border-radius: 4rpx;
          text-align: center;
          position: relative;
          &:after {
            display: block;
            content: '';
            position: absolute;
            bottom: -10rpx;
            left: 10rpx;
            border: 6rpx solid;
            border-color: #febf5a transparent transparent transparent;
          }
        }
      }
      .lattend {
        justify-content: space-between;
        padding-left: 40rpx;
        /deep/ .btns {
          margin-top: 80rpx !important;
          .sharebar1 {
            display: contents;
          }
        }
      }
      .faudience {
        position: relative;
        display: inline-block;
        top: 16rpx;
        .tag {
          color: $theme-color;
          border: 1rpx $theme-color solid;
          border-radius: 8rpx;
          text-align: center;
          font-size: 20rpx;
          width: 80rpx;
          padding: 2rpx 0;
          position: absolute;
        }
        .imgs {
          margin-left: 10rpx;
          margin-top: 45rpx;
          white-space: nowrap;
        }
        image {
          width: 48rpx;
          height: 48rpx;
          border-radius: 100%;
          margin-left: -10rpx;
        }
      }
      .lastscore {
        margin-left: 40rpx;
        margin-right: 34rpx;
        white-space: nowrap;
        .lasttime {
          display: inline-block;
          // width:100rpx;
          color: $gray-300;
          font-size: 20rpx;
          margin-top: 12rpx;
          white-space: nowrap;
          text-align: left;
        }
      }
      .invitebtn {
        background: #efa600;
        border-radius: 24rpx;
        color: $white;
        text-align: center;
        font-size: 20rpx;
        line-height: 46rpx;
        white-space: nowrap;
        margin-right: 32rpx;
        margin-top: 50rpx;
        width: 100rpx;
        padding: 6rpx 16rpx;
        font-weight: bold;
      }
      .gofightbtn {
        background: #faf6ee;
        border-radius: 24rpx;
        font-weight: bold;
        color: $theme-color;
        text-align: center;
        font-size: 24rpx;
        line-height: 46rpx;
        white-space: nowrap;
        margin-right: 32rpx;
        width: 100rpx;
        padding: 0;
      }
    }
  }
  .groupwords {
    background-color: $block-bg-white;
    padding: 20rpx $padlr_normal 32rpx; //32rpx
    .tit {
      margin-bottom: 36rpx;
      font-weight: bold;
    }
    .more {
      text-align: center;
      margin: 0 -10px;
      padding: 11px 0 5px;
      color: $gray-300;
    }
    .richcon {
      display: block;
      margin-top: -14rpx;
    }
    .con {
      display: block;
      color: $gray-300;
      font-size: $h4-font-size;
      line-height: 40rpx;
      margin-top: 20rpx;
      overflow: hidden;
      image {
        max-width: 100%;
      }
    }
  }
  .flm-prot {
    padding: 0 $padlr_normal;
    background-color: $theme-color;
    vertical-align: middle;
    height: 76rpx;
    line-height: 76rpx;
    color: $white;
  }
  .flm-detaillist {
    padding: 10rpx 0;
    background-color: $block-bg-white;
    position: relative;
    &:before {
      content: '';
      position: absolute;
      top: 0;
      left: 32rpx;
      right: 32rpx;
      height: 1rpx;
      background: $page-main-bg;
    }
    &:after {
      content: '';
      position: absolute;
      bottom: 0;
      left: 32rpx;
      right: 32rpx;
      height: 2rpx;
      background: $page-main-bg;
    }
    .item {
      padding: 14rpx $padlr_normal; //32rpx
      line-height: 32rpx;
    }
  }
  .sp-grp {
    background-color: $white;
    button {
      background-color: transparent;
      -webkit-appearance: none;
    }
    .refsuc {
      position: relative;
      padding: 34rpx $padlr_normal; //32rpx
      font-size: 32rpx;
      font-weight: bold;
      &:after {
        content: '';
        position: absolute;
        right: 15px;
        top: 50%;
        transform: translateY(-50%) rotate(-45deg);
        width: 8px;
        height: 8px;
        border-width: 1rpx;
        border-style: solid;
        border-color: transparent $gray-500 $gray-500 transparent;
      }
      .state {
        color: $gray-400;
      }
    }
  }
  .custel {
    color: #5970a0;
    font-size: 26rpx;
    text-align: center;
    margin: 52rpx 0;
    .uicon-linetel {
      font-size: 24rpx;
      &:before {
        display: inline-block;
        color: #5970a0;
        margin-right: 10rpx;
        vertical-align: middle;
        font-size: 26rpx;
        margin-top: -1rpx;
      }
    }
  }
  .depop image {
    display: block;
    width: 320rpx;
    margin: 28rpx auto;
  }
  .grp {
    min-height: 100vh;
    position: relative;
  }
  .bor_t_none {
    border-top: 0;
  }
  .pad16 {
    padding: 0 $padlr_normal;
  }
  .marb_none {
    margin-bottom: 0 !important;
  }
  .fighting {
    padding-bottom: 38rpx;
    .waitres {
      padding-top: 52rpx;
      padding-bottom: 10rpx;
      image {
        display: block;
        width: 120rpx;
        height: 120rpx;
        margin: 0 auto 20rpx;
      }
    }
    .item {
      box-shadow: none;
      .lattend {
        justify-content: center;
        .box_flex.taC {
          margin-left: -40rpx;
        }
      }
      .flord image,
      .faudience image {
        width: 80rpx;
        height: 80rpx;
      }
      .flord .tag {
        width: 80rpx;
        height: 42rpx;
        line-height: 42rpx;
        font-size: 28rpx;
        border-radius: 7rpx;
        &:after {
          bottom: -14rpx;
          border-width: 8rpx;
        }
      }
    }
  }
  .share {
    /deep/ .btns .sharebar1 {
      margin-top: 80rpx !important;
    }
  }
  .buyer_msg_lay {
    display: flex;
    justify-content: space-between;
    .msg {
      width: 70%;
      text-align: right;
    }
  }

  .tuan-btn-wrap {
    display: flex;
    align-items: center;
    justify-content: center;
  }
  .qycode-btn {
    font-size: 24rpx;
    margin: 52rpx 0;
    display: flex;
    align-items: center;
    .qycode-logo {
      display: inline-block;
      width: 32rpx;
      height: 32rpx;
      margin-right: 10rpx;
      background-image: url('https://i1.mallcoo.cn/sp_mall/70dcmefe-24b0-42b0-9f67-efccaf042a5b.png');
      background-repeat: no-repeat;
      background-size: cover;
    }
  }
  .custel + .qycode-btn {
    margin-left: 30rpx;
  }
</style>
