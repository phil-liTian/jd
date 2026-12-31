<template>
  <view>
    <!-- 拼团详情页展示-->
    <!-- 拼单 -->
    <view class="fighting" v-if="showPinOrderList">
      <view class="tit">
        {{ groupOrderSummary.TotalJoined }}人正在拼单，可直接参与
        <view class="fr f_color999" @click="checkMore" v-if="groupOrder.GroupOrders.length > 2">
          更多
          <view class="arrow-r"></view>
        </view>
      </view>
      <view class="item-box colorlist clearfix" style="padding-left: 20rpx; padding-bottom: 20rpx">
        <view v-for="(item, index) in groupOrderSummary.GroupLadderList" :key="index" :class="'color ' + (detailcolorIndex == index ? 'active' : '')" @click="checkcolordetail" :data-current="index"
          >{{ item.Size }}人团({{ item.GroupCount }})</view
        >
      </view>
      <view class="con">
        <block v-if="groupOrder.GroupOrders.length <= 2">
          <block v-for="(item, idx) in groupOrder.GroupOrders" :key="idx">
            <view class="item" :data-gid="item.ID" :data-offered="item.IsOffered" @click.stop="pintuanBtn" :data-itemdata="idx">
              <view class="lattend dis_flex">
                <view class="box_flex box_flexdetal">
                  <view class="flord flordd">
                    <image :src="item.LeaderAvatar"></image>
                  </view>
                  <view class="faudience faudienced">
                    <view class="tag" v-if="item.IsOffered && !item.IsMaster">已参与</view>
                    <view class="imgs">
                      {{ item.LeaderName }}
                    </view>
                  </view>
                </view>
                <view class="lastscore">
                  <view
                    >还差 <text class="fc_default">{{ item.RemainCount }}人</text> 拼成</view
                  >
                  <view class="lasttime" v-if="item.lastTime">{{ item.lastTime }} </view>
                </view>
                <view :class="item.btnnewtype == 2 || item.btnnewtype == 3 ? 'invitebtn' : 'gofightbtn'">{{ item.btntitle }}</view>
              </view>
            </view>
          </block>
        </block>
        <block v-else>
          <swiper :indicator-dots="false" :autoplay="groupOrder.GroupOrders.length != 2" :interval="3000" :duration="1000" vertical="true" circular="true" display-multiple-items="2" style="height: 320rpx" class="pswiper">
            <block v-for="(item, idx) in groupOrder.GroupOrders" :key="idx">
              <swiper-item class="Item" :data-gid="item.ID" :data-offered="item.IsOffered" @click.stop="pintuanBtn" :data-itemdata="idx">
                <view class="item" @click.stop="pintuanBtn" :data-itemdata="idx">
                  <view class="lattend dis_flex">
                    <view class="box_flex box_flexdetal">
                      <view class="flord flordd">
                        <image :src="item.LeaderAvatar"></image>
                      </view>
                      <view class="faudience faudienced">
                        <view class="tag" v-if="item.IsOffered && !item.IsMaster">已参与</view>
                        <view class="imgs">
                          {{ item.LeaderName }}
                        </view>
                      </view>
                    </view>
                    <view class="lastscore">
                      <view
                        >还差 <text class="fc_default">{{ item.RemainCount }}人</text> 拼成</view
                      >
                      <view class="lasttime" v-if="item.lastTime">{{ item.lastTime }} </view>
                    </view>
                    <view :class="item.btnnewtype == 2 || item.btnnewtype == 3 ? 'invitebtn' : 'gofightbtn'">{{ item.btntitle }}</view>
                  </view>
                </view>
              </swiper-item>
            </block>
          </swiper>
        </block>
      </view>
    </view>
    <view class="normask" @click="showAlertPintuan" @touchmove.stop.prevent="preventTouchMove"></view>
    <!--正在拼单弹框-->
    <view class="normAlert" v-if="showPinTuannorm">
      <view class="normask" @click="showAlertPintuan" catchtouchmove="true"></view>
      <view :class="'main  mainpin ' + (showPinTuannorm1 ? 'movetop' : 'movedown')">
        <view class="close" @click="closePintuannorm"><text class="cicon"></text></view>
        <view class="fighting">
          <view class="tit">{{ groupOrderSummary.TotalJoined }}人正在拼单，可直接参与</view>
          <view class="item-box colorlist clearfix" style="padding-left: 20rpx">
            <view v-for="(item, index) in groupOrderSummary.GroupLadderList" :key="index" :class="'color ' + (detailcolorIndex == index ? 'active' : '')" @click="checkcolordetail" :data-current="index"
              >{{ item.Size }}人团({{ item.GroupCount }})</view
            >
          </view>
          <view class="con" style="height: 300px; padding: 0 15rpx; overflow-y: scroll">
            <block v-for="(item, idx) in groupOrder.GroupOrders" :key="idx" class="dis_none">
              <view class="item" :data-gid="item.ID" @click="pintuanBtn" :data-itemdata="idx">
                <view class="lattend dis_flex">
                  <view class="box_flex box_flexdetal">
                    <view class="flord flordd">
                      <image :src="item.LeaderAvatar"></image>
                    </view>
                    <view class="faudience faudienced">
                      <view class="tag" v-if="item.IsOffered && !item.IsMaster">已参与</view>
                      <view class="imgs">
                        {{ item.LeaderName }}
                      </view>
                    </view>
                  </view>
                  <view class="lastscore">
                    <view
                      >还差 <text class="fc_default">{{ item.RemainCount }}人</text> 拼成</view
                    >
                    <view class="lasttime" v-if="item.lastTime">{{ item.lastTime }} </view>
                  </view>
                  <view :class="item.btnnewtype == 2 || item.btnnewtype == 3 ? 'invitebtn' : 'gofightbtn'">{{ item.btntitle }}</view>
                </view>
              </view>
            </block>
          </view>
        </view>
      </view>
    </view>

    <view :class="'mask ' + (maskShow ? 'dis_block' : 'dis_none')" @touchmove.stop.prevent="preventTouchMove"></view>
    <!--拼团弹框 参与xxx 的拼团-->
    <view class="pinpop" @touchmove.stop.prevent="preventTouchMove" v-if="groupOrderShow">
      <view class="actit"
        >还差<text class="fc_redColor">{{ groupOrderDetailData.RemainCount }}</text
        >人拼团成功，还剩 <text class="fc_redColor">{{ groupOrderDetailData.lastTime }}</text></view
      >
      <view class="fighting">
        <view class="item">
          <view class="lattend dis_flex">
            <view class="flord">
              <view class="tag">团长</view>
              <image :src="groupOrderDetailData.LeaderAvatar"></image>
            </view>
            <view class="faudience">
              <view class="imgs">
                <image src="https://i1.mallcoo.cn/sp_mall/6ed71bc7-ada1-44cc-8222-e830fb1a634f.png"></image>
              </view>
            </view>
          </view>
        </view>
      </view>
      <view class="onlynum">参与{{ groupOrderDetailData.LeaderName }}的拼单</view>
      <view class="s_btn_mg" data-type="2" :data-id="groupDetail.ID" @click="joinPin">我要参团</view>
      <view class="uiconfont uicon-close" @click="closeorderpop"></view>
    </view>
    <!-- 订单详情页拼团 未成团-->
    <view class="fighting" v-if="viewType == 2">
      <view class="tit">
        <view class="actit actitleft"
          >还差<text class="fc_redColor">{{ viewData.RemainCount }}人</text>拼团成功，还剩 <text class="fc_redColor">{{ viewData.lastTime }}</text></view
        >
      </view>
      <view class="item marb_none">
        <view class="lattend dis_flex">
          <view class="box_flex box_flexdetal">
            <view class="flord flordc">
              <view class="tag tagc">团长</view>
              <image :src="viewData.LeaderAvatar"></image>
            </view>
            <view class="faudience faudienced">
              <view class="tag" v-if="viewData.IsOffered && !viewData.IsMaster">已参与</view>
              <view class="imgs">
                <image v-for="(item, index) in viewData.JoinList.slice(0, 3)" :key="index" :data-idx="index" :src="item.Avator"></image>
                <image v-if="viewData.RemainCount > 0" src="https://i1.mallcoo.cn/sp_mall/6ed71bc7-ada1-44cc-8222-e830fb1a634f.png"></image>
              </view>
            </view>
          </view>
          <view class="invitebtn invitebtnd" @click.stop="pintuanDetailBtn">邀请好友参团</view>
        </view>
      </view>
    </view>
    <!-- 订单详情页拼团 已经成团成团-->
    <view class="fighting fightingc" v-if="viewType == 3">
      <view class="item marb_none fixbox">
        <view class="actit cor-green"><image :src="successImag" class="imgclass"></image> 拼单成功</view>
        <view class="lattend lattendc dis_flex">
          <view class="box_flex">
            <view class="flord flordc">
              <view class="tag tagcc">团长</view>
              <image :src="viewData.LeaderAvatar"></image>
            </view>
            <view class="faudience faudiencec">
              <view class="imgs imgsc">
                <image v-for="(item, index) in viewData.JoinList.slice(0, 4)" :key="index" :data-idx="index" :src="item.Avator"></image>
              </view>
            </view>
          </view>
        </view>
        <view class="leftitem">{{ viewData.EndTimeorg }}</view>
      </view>
    </view>
    <!-- 规格弹框-->
    <view class="normAlert" v-if="shownorm" @touchmove.stop.prevent="preventTouchMove">
      <view class="normask" @click="showAlert"></view>
      <view :class="'main ' + (shownorm1 ? 'movetop' : 'movedown')" :style="attributes.length > 1 ? 'padding-bottom:140rpx' : ''">
        <view class="close" @click="closenorm"><text class="cicon"></text></view>
        <view class="top">
          <view class="top-l">
            <image :src="defauleimage"></image>
          </view>
          <view class="top-r" v-if="!skuInfoBoxTemp.notChoose">
            <view class="tit">
              <text v-if="!!skuInfoBoxTemp.GroupJoinPrices[currentPinColor] && skuInfoBoxTemp.GroupJoinPrices[currentPinColor].Point > 0">{{ skuInfoBoxTemp.GroupJoinPrices[currentPinColor].Point }}{{ jifen }}</text>
              <text v-if="skuInfoBoxTemp.GroupJoinPrices[currentPinColor].Price > 0 && !!skuInfoBoxTemp.GroupJoinPrices[currentPinColor] && skuInfoBoxTemp.GroupJoinPrices[currentPinColor].Point > 0"
                >+{{ skuInfoBoxTemp.GroupJoinPrices[currentPinColor].Price }}元</text
              >
              <text v-if="skuInfoBoxTemp.GroupJoinPrices[currentPinColor].Price >= 0 && !!skuInfoBoxTemp.GroupJoinPrices[currentPinColor] && skuInfoBoxTemp.GroupJoinPrices[currentPinColor].Point <= 0"
                >{{ skuInfoBoxTemp.GroupJoinPrices[currentPinColor].Price }}元</text
              >
            </view>
          </view>
          <view class="pinstyle" v-if="skuInfoBoxTemp.GroupJoinPrices[currentPinColor].GLItemType == 1">拼团价</view>
          <view class="joinstyle" v-if="skuInfoBoxTemp.GroupJoinPrices[currentPinColor].GLItemType == 2">团长价</view>
        </view>
        <scroll-view scroll-y class="scrollcontentclass">
          <view class="items">
            <view class="item">
              <view class="item-h3">拼团人数</view>
              <view class="item-box colorlist clearfix" v-if="skuInfoBoxTemp.GroupJoinPrices.length > 0">
                <block v-for="(item, idxpin) in skuInfoBoxTemp.GroupJoinPrices" :key="idxpin">
                  <view :class="'color ' + (currentPinColor == idxpin ? 'active' : '') + ' '" @click="checkcolorpin" :data-current="idxpin" :data-currentid="item">{{ item.Size }}人团</view>
                </block>
              </view>
            </view>
            <block v-for="(fitem, idxitem) in attributes" :key="idxitem">
              <view class="item">
                <view class="item-h3"
                  >{{ fitem.an }}<text class="f_tipcolor" v-if="fitem.showTips">请选择{{ fitem.an }}</text></view
                >
                <view class="item-box colorlist clearfix" v-if="attributes.length == 1 && fitem.pp.length > 0">
                  <block v-if="idxitem == 0">
                    <view
                      :class="'color ' + (currentColor[idxitem] == idx && !fitem.showTips ? 'active' : '') + ' ' + (skuInfoBoxTemp.StoreCount < 0 ? 'disabled' : '')"
                      :disabled="skuInfoBoxTemp.StoreCount < 0 ? true : false"
                      @click="checkcolor"
                      :data-current="[idxitem, idx]"
                      :data-currentid="item"
                      v-for="(item, idx) in fitem.pp"
                      :key="idx"
                      >{{ item.pn }}</view
                    >
                  </block>
                </view>
                <view class="item-box colorlist clearfix" v-if="attributes.length > 1 && fitem.pp.length > 0">
                  <block v-if="idxitem == 0">
                    <view
                      :class="'color ' + (currentColor[idxitem] == idx && item.canSelected && !fitem.showTips ? 'active' : '') + ' ' + (skuInfoBoxTemp.StoreCount < 0 || (!item.canSelected && !fitem.allSelect) ? 'disabled' : '')"
                      :disabled="skuInfoBoxTemp.StoreCount < 0 || !item.canSelected ? true : false"
                      @click="checkcolor"
                      :data-current="[idxitem, idx]"
                      :data-currentid="item"
                      v-for="(item, idx) in skuone"
                      :key="idx"
                      >{{ item.pn }}</view
                    >
                  </block>
                  <block v-if="idxitem == 1">
                    <view
                      :class="'color ' + (currentColor[idxitem] == idx && item.canSelected && !fitem.showTips ? 'active' : '') + ' ' + (skuInfoBoxTemp.StoreCount < 0 || (!item.canSelected && !fitem.allSelect) ? 'disabled' : '')"
                      :disabled="skuInfoBoxTemp.StoreCount < 0 || !item.canSelected ? true : false"
                      @click="checkcolor"
                      :data-current="[idxitem, idx]"
                      :data-currentid="item"
                      v-for="(item, idx) in skutwo"
                      :key="idx"
                      >{{ item.pn }}</view
                    >
                  </block>
                </view>
              </view>
            </block>
            <view class="item">
              <view class="item-h3">数量</view>
              <view class="item-box">
                <view class="numbox clearfix">
                  <mc-count :v="skuInfoBoxTemp.countvalue" countType="small" :min="skuInfoBoxTemp.minLimit" :max="skuInfoBoxTemp.maxlimit" @callback="callbackA" :isTrue="islimite"></mc-count>
                </view>
                <view class="limitdes" v-if="viewData.HasQtyLimit">{{ viewData.QtyLimitDesc }}</view>
              </view>
            </view>
          </view>
        </scroll-view>

        <view class="fixb_btn" style="display: block" v-if="!skuInfoBoxTemp.notChoose">
          <button class="btn2" v-if="skuInfoBoxTemp.notChoose || (skuInfoBoxTemp.StoreCount > 0 && skuInfoBoxTemp.maxlimit > 0)" @click="sure">确定</button>
          <button v-if="skuInfoBoxTemp.StoreCount < 1" class="disabled fl" disabled="disabled">已售罄</button>
          <button v-if="skuInfoBoxTemp.maxlimit < 1 && skuInfoBoxTemp.StoreCount > 0" class="disabled fl" disabled="disabled">库存紧张,无法购买</button>
          <view class="name">
            <text v-if="allprice.bouns > 0"
              ><text class="f-bold">{{ allprice.bouns }}</text
              >{{ jifen }}</text
            >
            <text v-if="allprice.price > 0 && allprice.bouns > 0"
              >+<text class="f-bold">{{ allprice.price }}</text
              >元</text
            >
            <text v-if="allprice.price >= 0 && allprice.bouns <= 0"
              ><text class="f-bold">{{ allprice.price }}</text
              >元</text
            >
          </view>
        </view>
      </view>
    </view>
    <!-- 新会员专享弹框 -->
    <mc-modal ref="mcModal"></mc-modal>
  </view>
</template>

<script>
  import shoppingUtil from '../../util.js'
  export default {
    data() {
      return {
        sharedata: {},
        //分享或者海报需要的数据
        groupOrderSummary: {
          TotalJoined: '',
          GroupLadderList: [],
        },
        groupOrder: {
          GroupOrders: [],
        },
        //拼单的订单
        showPinOrderList: false,
        groupListShow: true,
        showPinTuannorm1: false,
        showPinTuannorm: false,
        shownorm: false,
        shownorm1: false,
        detailcolorIndex: 0,
        //商品详情页拼团阶梯选择color
        groupOrderShow: false,
        //参加拼团
        successImag: 'https://i1.mallcoo.cn/sp_mall/7fs7jc28-12e8-4481-9cd6-805f08c861f4.png',
        viewType: 0,
        viewData: Object,
        defauleimage: '',
        attributes: [],
        //拼团规格
        //商品规格的参数
        currentColor: [],
        //颜色选择
        chooseStr: '',
        skuone: [],
        skutwo: [],
        chooseIdarr: [],
        //选中的id
        skuInfoBoxTemp: {
          GroupJoinPrices: '',
          notChoose: false,
          StoreCount: 0,
          maxlimit: '',
          minLimit: '',
          countvalue: '',
        },
        //积分元标题
        allprice: {
          bouns: '',
          price: '',
        },
        pinDetailData: {},
        jifen: '积分',
        skuList: [],
        currentPinColor: 0,
        sellnum: 1,
        //购买数量
        pinTuanEndShow: false,
        backPreShow: false,
        timer: 0,
        timeDiff: '',
        serverTime: '',
        //系统时间
        setTimeInterval: '',
        setTimeIntervalPop: '',
        //用于区分详情页的两个倒计时
        timepop: 0,
        groupOrderDetailData: '',
        //我要参团数据
        coutdownType: 0,
        //需要倒计时的数据  1 详情页拼单列表倒计时  2 详情页点击更多弹框倒计时    4 订单详情页倒计时
        coutdeownTypeDetail: false, // 参与xxx 的拼团倒计时
        maskShow: false,
        groupDetail: {
          ID: '',
        },
        idxpin: '',
        fitem: {
          showTips: [],
          pp: [],
        },
        idxitem: 0,
        islimite: '',
      }
    },

    components: {},
    props: {
      // 接口数据
      mviewData: {
        type: Object,
        default: () => {},
      },
      //页面类型 1 商品详情页拼团展示 2表示订单详情页未成团 3 订单详情页已经成团 4 拼团规格 5 参加xxx拼团
      mviewType: {
        type: Number,
        default: 0,
      },
    },
    watch: {
      mviewData: {
        handler: function (val, oldval) {
          this.viewData = val
        },
        immediate: true,
        deep: true,
      },
      mviewType: {
        handler: function (val, oldval) {
          this.viewType = val
          if (val == 1) {
            this.getLadderOrderList()
          } else if (val == 2) {
            this.getServerTime1()
            this.coutdownType = 4
          } else if (val == 4) {
            this.getPinOrderDetail()
          } else if (val == 5) {
            this.getPinOrderInfor()
          }
        },
        immediate: true,
      },
    },
    // 组件所在页面的生命周期函数
    onPageShow: function () {
      this.currentPinColor = 0
    },
    onPageHide: function () {},
    onPageResize: function () {},
    methods: {
      preventTouchMove() {},
      closePintuannorm: function (e) {
        this.showPinTuannorm1 = false
        this.showPinTuannorm = false
        this.$emit('closepinTuanAlert')
      },
      //点击弹框隐藏
      showAlertPintuan() {
        this.showPinTuannorm1 = false
        this.showPinTuannorm = false
        this.$emit('closepinTuanAlert')
      },

      //详情页展示拼团时候选择团购阶梯
      checkcolordetail: function (e) {
        const currentIndex = e.currentTarget.dataset.current
        this.viewData.GLadderID = this.groupOrderSummary.GroupLadderList[currentIndex].GLadderID
        this.detailcolorIndex = currentIndex
        this.getLadderOrderList(0, this.viewData.GAID, this.groupOrderSummary.GroupLadderList[currentIndex].GLadderID)
      },
      //点击查看更多
      checkMore: function () {
        this.showPinTuannorm1 = true
        this.showPinTuannorm = true
        this.$emit('openalert')
      },
      //订单详情页拼团邀请
      pintuanDetailBtn: function () {
        this.$emit('sharepop')
      },
      //邀请好友 拼团
      pintuanBtn: function (e) {
        const currentindex = e.currentTarget.dataset.itemdata
        const dataitem = this.groupOrder.GroupOrders[currentindex]
        const btntype = dataitem.btnnewtype
        this.viewData.GAID = dataitem.GAID
        this.viewData.GLadderID = dataitem.GLadderID
        this.viewData.gorderid = dataitem.ID
        //获取参团信息 1 去拼单   2 邀请好友  3  去支付
        if (this.showPinTuannorm) {
          this.closePintuannorm()
        }
        if (btntype == 1) {
          this.timepop = 0
          this.setTimeIntervalPop = ''

          clearInterval(this.setTimeIntervalPop)
          this.getPinOrderInfor()
        } else if (btntype == 2) {
          //邀请好友
          this.$emit('sharepop', {
            detail: dataitem,
          })
        } else if (btntype == 3) {
          this.$common.goRoutePage({ url: `/v/shopping/order/detail?rderTradeId=${dataitem.OrderTradeID}` })
        }
      },
      //我要参团
      joinPin: function () {
        this.viewData.gorderid = this.groupOrderDetailData.ID
        this.viewData.GLadderID = this.groupOrderDetailData.GLadderID
        this.viewData.GAID = this.groupOrderDetailData.GAID
        this.viewData.pintuantype = 1
        clearInterval(this.setTimeIntervalPop)
        this.showPinTuannorm1 = false
        this.showPinTuannorm = false
        this.maskShow = false
        this.groupOrderShow = false
        this.shownorm = true
        this.shownorm1 = true
        this.timepop = 0
        this.setTimeIntervalPop = ''
        this.$emit('openalert')
        this.getPinOrderDetail('joinSku')
      },
      closeorderpop: function () {
        clearInterval(this.setTimeIntervalPop)
        this.maskShow = false
        this.groupOrderShow = false
        this.timepop = 0
        this.setTimeIntervalPop = ''
      },
      //点击弹框隐藏
      showAlert() {
        this.shownorm = false
        this.shownorm1 = false
        this.$emit('closepinTuanAlert')
      },

      closenorm: function () {
        this.shownorm = false
        this.shownorm1 = false
        this.$emit('closepinTuanAlert', {
          detail: '1',
        })
      },
      timeInterval1: function () {
        this.timepop = 0
        clearInterval(this.setTimeIntervalPop)
        this.setTimeIntervalPop = setInterval(() => {
          this.countDownpop()
        }, 100)
      },
      timeInterval: function () {
        if (this.coutdownType == 1) {
          this.timer = 0
          clearInterval(this.setTimeInterval)
          this.setTimeInterval = setInterval(() => {
            this.countDown()
          }, 100)
        } else if (this.coutdownType == 4) {
          this.timepop = 0
          clearInterval(this.setTimeIntervalPop)
          this.setTimeIntervalPop = setInterval(() => {
            this.countDownpop()
          }, 100)
        }
      },
      countDownpop: function () {
        let groupDetail = this.groupOrderDetailData
        if (this.coutdownType == 4) {
          groupDetail = this.viewData
        }
        let timer = this.timepop
        const serverTime = this.serverTime
        if (groupDetail == null) {
          return
        }
        const expire = +new Date(this.$common.dateFormat(groupDetail.EndTime, 'yyyy/MM/dd HH:mm:ss'))
        if (!this.$common.isNullOrEmpty(expire)) {
          const timeDifference = expire - serverTime - timer //时间差的毫秒数
          if (timeDifference > 0) {
            const timesObj = shoppingUtil.handleCoutdownTimes(timer, expire - serverTime)
            groupDetail.lastTime = timesObj.day > 0 ? `${timesObj.day}天` : '' + `${timesObj.hour}:${timesObj.min}:${timesObj.sec}.${timesObj.ms}`
          } else {
            clearInterval(this.setTimeIntervalPop)
            if (this.coutdeownTypeDetail) {
              //我要拼单倒计时结束 隐藏当前拼团的弹框并重新拉取阶梯订单接口
              this.groupOrderShow = false
              this.maskShow = false
              this.coutdeownTypeDetail = false
              this.timepop = 0
              this.setTimeIntervalPop = ''
            } //如果订单详情页倒计时结束，则通知重新拉取数据

            if (this.coutdownType == 4) {
              this.$emit('getdata')
            }
          }
        }

        timer += 100
        this.timepop = timer
        if (this.coutdeownTypeDetail) {
          this.groupOrderDetailData = groupDetail
        }

        if (this.coutdownType == 4) {
          this.viewData = groupDetail
        }
      },
      //列表倒计时
      countDown: function () {
        let timer = this.timer
        const serverTime = this.serverTime
        const list = this.groupOrder.GroupOrders
        if (list.length > 0) {
          for (var i in list) {
            const expire = +new Date(this.$common.dateFormat(list[i].EndTime, 'yyyy/MM/dd HH:mm:ss'))
            if (!this.$common.isNullOrEmpty(expire)) {
              const timeDifference = expire - serverTime - timer //时间差的毫秒数
              if (timeDifference > 0) {
                const timesObj = shoppingUtil.handleCoutdownTimes(timer, expire - serverTime)
                list[i].lastTime = timesObj.day > 0 ? `剩余${timesObj.day}天${timesObj.hour}:${timesObj.min}:${timesObj.sec}` : `剩余${timesObj.hour}:${timesObj.min}:${timesObj.sec}`
              } else {
                list.splice(i, 1)
                this.groupOrderSummary.TotalJoined -= 1
                this.groupOrderSummary.GroupLadderList[this.detailcolorIndex].GroupCount -= 1
              }
            }
          }
          timer += 100
          this.timer = timer
        } else {
          this.timer = 0
          this.showPinOrderList = false
          clearInterval(this.setTimeInterval) // this.getPinTuanOrderSummary();
          //如果是查看更多弹框时候则关闭
          if (this.showPinTuannorm) {
            this.closePintuannorm()
          }
          setTimeout(() => {
            this.getPinTuanOrderSummary()
          }, 3000)
        }
      },
      //获取服务器时间 1 参加xxx的拼团倒计时
      async getServerTime1(timetype) {
        const res = await this.$axios({ url: `api/shopping/seckill/getservertime`, data: {} })
        if (res?.d) {
          const serverTime = +new Date(this.$common.dateFormat(res.d, 'yyyy/MM/dd HH:mm:ss'))
          const now = Date.now()
          const timeDiff = now - serverTime
          this.serverTime = serverTime
          this.timeDiff = timeDiff
          if (timetype == 1) {
            this.timeInterval1()
          } else {
            this.timeInterval()
          }
        }
      },
      //拼团订单信息汇总
      async getPinTuanOrderSummary() {
        const res = await this.$axios({ url: `api/shopping/Group/GroupOrderSummary?_mid=${this.$store.getters.mid}&pid=${this.viewData.id}&propertyValueIds=${this.viewData.propertyValueIds}`, data: {} })
        if (res?.d) {
          if (res.d.TotalJoined > 0) {
            this.viewData.GAID = res.d.GAID
            const newsortdata = res.d.GroupLadderList.sort(this.dscompare('JoinCount'))
            this.viewData.GLadderID = newsortdata[0].GLadderID
            this.showPinOrderList = true
            this.groupOrderSummary = res.d
            this.getLadderOrderList(0, res.d.GAID, newsortdata[0].GLadderID)
          } else {
            this.showPinOrderList = false
          }
        }
      },
      //根据拼单梯度信息获取拼单数据
      async getLadderOrderList(gorderid, gaid, gladderid) {
        const res = await this.$axios({
          url: `api/shopping/Group/GroupOrderListByLadder?_mid=${this.$store.getters.mid}&pid=${this.viewData.id}
              &propertyValueIds=${this.viewData.propertyValueIds}&gaID=${gaid}&gaLadderID=${gladderid}&pi=1&ps=10&uid=${this.$store.getters.uid || 0}`,
          data: {},
        })
        if (res?.d) {
          const orderdata = res.d.GroupOrders
          const defaultimg = 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
          orderdata.forEach((itemdata) => {
            itemdata.LeaderAvatar = this.$common.isNullOrEmpty(itemdata?.LeaderAvatar) ? defaultimg : this.$common.formatImgUrl(itemdata.LeaderAvatar, 48, 48, 1, 80)
            let btntitle = ''
            let btnnewtype = 0
            if (itemdata.CurrentJoinType == 0) {
              //0 未参与
              btntitle = '去拼单'
              btnnewtype = 1
            }
            if ((itemdata.CurrentJoinType == 1 || itemdata.CurrentJoinType == 2) && itemdata.CurrentJoinStatus == 2) {
              //团长开团成功
              btntitle = '邀请好友'
              btnnewtype = 2
            }
            if (itemdata.CurrentJoinType == 2 && itemdata.CurrentJoinStatus == 1) {
              // 去支付
              btntitle = '去支付'
              btnnewtype = 3
            }
            itemdata.btntitle = btntitle
            itemdata.btnnewtype = btnnewtype
            itemdata.LeaderName = this.$common.truncated(itemdata.LeaderName)
            for (let j in itemdata.JoinList) {
              const itemjdata = itemdata.JoinList[j]
              itemjdata.LeaderAvatar = this.$common.isNullOrEmpty(itemjdata.Avator) ? defaultimg : this.$common.formatImgUrl(itemjdata.Avator, 48, 48, 1, 80)
            }
          })
          this.groupOrder = res.d
          this.coutdownType = 1
          clearInterval(this.setTimeInterval)
          if (res?.d?.GroupOrders?.length > 0) {
            this.getServerTime1()
          }
        }
      },
      //获取拼单的人数 拼单人数 剩余天数
      async getPinOrderInfor() {
        const res = await this.$axios({ url: `api/shopping/Group/GroupOrderDetail?_mid=${this.$store.getters.mid}&uid=${this.$store.getters.uid || 0}&gOrderID=${this.viewData.gorderid}`, data: {} })
        if (res?.d?.groupOrderDetail) {
          const defaultimg = 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
          res.d.groupOrderDetail.LeaderAvatar = this.$common.isNullOrEmpty(res.d?.groupOrderDetail?.LeaderAvatar) ? defaultimg : this.$common.formatImgUrl(res.d.groupOrderDetail.LeaderAvatar, 48, 48, 1, 80)
          if (res.d.groupOrderDetail?.JoinList?.length) {
            for (let j in res.d.groupOrderDetail.JoinList) {
              const itemjdata = res.d.groupOrderDetail.JoinList[j]
              itemjdata.LeaderAvatar = this.$common.isNullOrEmpty(itemjdata.Avator) ? defaultimg : this.$common.formatImgUrl(itemjdata.Avator, 48, 48, 1, 80)
            }
          }
          res.d.groupOrderDetail.LeaderName = this.$common.truncated(res.d.groupOrderDetail.LeaderName)
          this.groupOrderDetailData = res.d.groupOrderDetail
          this.groupOrderShow = true
          this.maskShow = true
          this.showPinTuannorm1 = false
          this.showPinTuannorm = false
          this.coutdeownTypeDetail = true
          this.timepop = 0
          clearInterval(this.setTimeIntervalPop)
          this.getServerTime1(1)
        }
      },
      //获取拼单的规格数据 规格弹框对应
      async getPinOrderDetail(type) {
        const res = await this.$axios({
          url: `api/shopping/Group/GroupJoinStyles?_mid=${this.$store.getters.mid}&pid=${this.viewData.id}
              &gorderID=${this.viewData.pintuantype == 2 ? 0 : this.viewData.gorderid}&gaID=${this.viewData.GAID}&uid=${this.$store.getters.uid || 0}`,
          data: {},
        })
        if (res?.d) {
          if (type === 'joinSku') {
            this.shownorm = true
            this.shownorm1 = true
            this.timepop = 0
            this.setTimeIntervalPop = ''
            this.$emit('openalert')
          } //用于区分开团还是拼团 拼团有gorderid
          if (this.viewData.gorderid > 0) {
            res.d.pintype = 1
          }
          this.pinDetailData = res.d
          this.skuList = res.d.GroupJoinStyleList
          this.initAttributeData(this.skuList) //设置默认规则自动选中
          this.setDefaultSku(this.skuList, res.d.PropertyValueList)
          this.defauleimage = this.viewData.defaultimage
        } else {
          if (res.m == 5003) {
            //新会员活动专享如果没开卡直接跳转到开卡页面
            this.$common.goRoutePage({ url: `/v/user/obj/index?redirectUrl=${encodeURIComponent(this.viewData.pageURL)}` })
          } else {
            this.$showModal({
              name: 'mcModal',
              title: '需要符合以下参与条件',
              content: res?.e || '请求失败',
              showCancel: false,
              confirmText: '知道了',
              success: (res) => {},
            })
          }
        }
      },
      //数量获取
      callbackA: function (e) {
        const sellnum = parseInt(e.detail.count)
        if (!!this.skuInfoBoxTemp && sellnum > this.skuInfoBoxTemp.maxlimit) {
          this.$common.showToast('当前商品已达到购买上限')
        }
        const currentPinColor = this.currentPinColor
        if (!!this.skuInfoBoxTemp && !!this.skuInfoBoxTemp.GroupJoinPrices) {
          const allprice1 = sellnum * parseFloat(this.skuInfoBoxTemp.GroupJoinPrices[currentPinColor].Price)
          const allbons = sellnum * parseFloat(this.skuInfoBoxTemp.GroupJoinPrices[currentPinColor].Point)
          this.sellnum = sellnum
          this.allprice = {
            price: allprice1.toFixed(2),
            bouns: allbons,
          }
        }
      },
      //设置默认规则自动选中
      setDefaultSku: function (skuData, propertyValueData) {
        const defaultSku = skuData.find((item) => {
          if (item.IsDefault) {
            return item
          }
        })
        if (!this.$common.isNullOrEmpty(defaultSku)) {
          defaultSku.countvalue = defaultSku.StoreCount < 1 ? 0 : 1
          defaultSku.minLimit = defaultSku.StoreCount < 1 ? 0 : 1
          defaultSku.QtyLimit = this.$common.isNullOrEmpty(defaultSku.QtyLimit) ? defaultSku.StoreCount : defaultSku.QtyLimit
          defaultSku.maxlimit = defaultSku.StoreCount < 1 ? 0 : Math.min(defaultSku.StoreCount, defaultSku.QtyLimit)
          var proidArray = defaultSku.PropertyValueIds.split(',')
          this.viewData.GAID = defaultSku.GAID
          this.viewData.GLadderID = defaultSku.GroupJoinPrices[0].GLadderID

          this.skuInfoBoxTemp = defaultSku
          this.chooseIdarr = proidArray
          this.selectedDeal(proidArray, '')
        }
      },
      //处理商品规格
      initAttributeData: function (skul) {
        const attrl = this.pinDetailData.PropertyValueList

        if (this.$common.isNullOrEmpty(attrl)) {
          return
        }
        this.defauleimage = this.pinDetailData?.PhotoDefault
        const attributesarr = []
        const skuarr = skul
        attrl.forEach((item, i) => {
          let index = 0
          const needpush = skuarr.some((items) => {
            return items.PropertyValueIds.indexOf(item.ID) > -1
          })
          if (needpush) {
            index = attributesarr.findIndex((item1) => {
              return item1.ai === item.PropertyID
            })
            index = index >= 0 ? index : 0
            if (attributesarr.length > 0 && attributesarr[index].ai === item.PropertyID) {
              attributesarr[index].pp.push({
                avi: item.ID,
                pn: item.PropertyValue,
                img: item.PropertyImg,
                infor: [],
              })
              attributesarr[index].ids.push({
                id: item.ID,
                infor: [],
                avi: item.ID,
                pn: item.PropertyValue,
                img: item.PropertyImg,
              })
            } else {
              attributesarr.push({
                ai: item.PropertyID,
                an: item.PropertyName,
                pp: [],
                ids: [],
              })
              attributesarr.length !== 1 ? index++ : ''
              attributesarr[index].pp.push({
                avi: item.ID,
                pn: item.PropertyValue,
                img: item.PropertyImg,
              })
              attributesarr[index].ids.push({
                id: item.ID,
                infor: [],
                avi: item.ID,
                pn: item.PropertyValue,
                img: item.PropertyImg,
              })
            }
          }
        })
        attributesarr.forEach((item, i) => {
          const idsecd = item.ids
          item.pp?.forEach((items, g) => {
            let inforpushArray = []
            const idsg = items.avi
            skuarr.forEach((item0, j) => {
              const proidia = item0.PropertyValueIds
              if (attributesarr.length < 2 && proidia.indexOf(idsg) > -1) {
                inforpushArray = attributesarr[0].pp
              }
              if (proidia.indexOf(idsg) > -1 && attributesarr.length > 1) {
                let indexi = 0
                if (i === 1) {
                  indexi = 0
                }
                if (i === 0) {
                  indexi = 1
                }
                const ppArray = JSON.parse(JSON.stringify(attributesarr[indexi].pp))
                ppArray.forEach((item2) => {
                  const secids = item2.avi
                  if (proidia.indexOf(secids) > -1) {
                    item2.canSelected = true
                    inforpushArray.push(JSON.parse(JSON.stringify(item2)))
                  }
                })
              }
            })
            idsecd[g].infor = inforpushArray
          })
        })
        if (attributesarr.length > 1) {
          attributesarr.forEach((item, i) => {
            const idsecd = item.ids
            let indexi
            if (i === 1) {
              indexi = 0
            }
            if (i === 0) {
              indexi = 1
            }
            const ppArray = JSON.parse(JSON.stringify(attributesarr[indexi].pp))
            ppArray.forEach((items, m) => {
              const secids = items.avi
              idsecd.forEach((item2, w) => {
                let iscontain = false
                const inforArray = JSON.parse(JSON.stringify(item2.infor))
                inforArray.forEach((item3, p) => {
                  const inforAvi = item3.avi
                  if (inforAvi == secids) {
                    iscontain = true
                  }
                  if (p == inforArray.length - 1 && !iscontain) {
                    items.canSelected = false
                    inforArray.push(items)
                  }
                })
                item2.infor = inforArray.sort(this.compare('avi'))
              })
            })
          })
        }
        this.attributes = attributesarr
        this.shownorm1 = true
        this.shownorm = true
      },
      compare: function (property) {
        return function (a, b) {
          var value1 = a[property]
          var value2 = b[property]
          return value1 - value2
        }
      },
      dscompare: function (property) {
        return function (a, b) {
          var value1 = a[property]
          var value2 = b[property]
          return value2 - value1
        }
      },
      //拼团人数选择后
      checkcolorpin: function (e) {
        const nowselectindex = e.currentTarget.dataset.current
        const nowsku = this.skuInfoBoxTemp.GroupJoinPrices[nowselectindex]
        const data = this.viewData
        data.GLadderID = nowsku.GLadderID
        this.currentPinColor = nowselectindex
        const sellnum = this.sellnum
        const currentPinColor = this.currentPinColor
        const allprice1 = sellnum * parseFloat(this.skuInfoBoxTemp.GroupJoinPrices[currentPinColor].Price)
        const allbons = sellnum * parseFloat(this.skuInfoBoxTemp.GroupJoinPrices[currentPinColor].Point)
        this.allprice = {
          price: allprice1.toFixed(2),
          bouns: allbons,
        }
      },
      //  color选择
      checkcolor: function (e) {
        const defaultChooseIdArr = this.chooseIdarr
        const defaultChooseIndex = this.currentColor
        const nowdata = e.currentTarget.dataset.currentid
        const nowid = nowdata.avi
        const nowselectindex = e.currentTarget.dataset.current
        defaultChooseIdArr.splice(nowselectindex[0], 1, nowid)
        if (this.attributes.length > 1) {
          if (this.skuInfoBoxTemp.StoreCount < 0 || (!nowdata.canSelected && !this.skuInfoBoxTemp.notChoose) || !nowdata.canSelected) {
            return
          }
          if (nowselectindex[1] == defaultChooseIndex[nowselectindex[0]] && !this.attributes[nowselectindex[0]].showTips) {
            this.attributes[nowselectindex[0]].showTips = true // nowid = 0;
            defaultChooseIdArr[nowselectindex[0]] = 0
            this.currentColor[nowselectindex[0]] = -1
          } else {
            this.attributes[nowselectindex[0]].showTips = false
          }
          if (this.attributes[0].showTips && this.attributes[1].showTips) {
            this.attributes[0].allSelect = true
            this.attributes[1].allSelect = true
          } else {
            this.attributes[0].allSelect = false
            this.attributes[1].allSelect = false
          }
        } else {
          if (this.skuInfoBoxTemp.StoreCount < 0) {
            return
          }
        }
        this.aVSelected(defaultChooseIdArr)
        this.selectedDeal(defaultChooseIdArr, nowselectindex, nowid)
        this.chooseIdarr = defaultChooseIdArr
      },
      //商品规格选中处理
      aVSelected: function (choseidarr) {
        const proidstr = choseidarr.join(',')
        const arr = this.skuList
        const defaultSku = arr?.find((item) => {
          if (proidstr == item.PropertyValueIds) return item
        })
        if (defaultSku == null || this.attributes[0].showTips || this.attributes[0].allSelect || this.attributes[0].showTips || this.attributes[0].allSelect) {
          this.skuInfoBoxTemp = {
            notChoose: true,
          }
          return
        }
        if (this.attributes.length > 1) {
          const canContinue = this.attributes[0].showTips || this.attributes[0].allSelect || this.attributes[1].showTips || this.attributes[1].allSelect
          if (canContinue) {
            defaultSku.notChoose = true
          } else {
            defaultSku.notChoose = false
          }
        }
        defaultSku.countvalue = defaultSku.StoreCount < 1 ? 0 : 1
        defaultSku.minLimit = defaultSku.StoreCount < 1 ? 0 : 1
        defaultSku.maxlimit = defaultSku.StoreCount < 1 ? 0 : Math.min(defaultSku.StoreCount, defaultSku.QtyLimit)
        if (this.viewData.GAID != defaultSku.GAID) {
          this.viewData.GLadderID = defaultSku.GroupJoinPrices[0].GLadderID
          this.currentPinColor = 0
        } else {
          this.viewData.GLadderID = defaultSku.GroupJoinPrices[this.currentPinColor].GLadderID
        }

        this.viewData.GAID = defaultSku.GAID
        this.skuInfoBoxTemp = defaultSku

        const currentPinColor = this.currentPinColor
        let allprice = this.sellnum * parseFloat(defaultSku.GroupJoinPrices[currentPinColor].Price)
        let allbons = this.sellnum * parseFloat(defaultSku.GroupJoinPrices[currentPinColor].Point)
        if (defaultSku.StoreCount < 1) {
          allbons = 0
          allprice = 0.0
        }
        this.allprice = {
          price: allprice.toFixed(2),
          bouns: allbons,
        }
      },
      // 选中商品处理
      selectedDeal: function (chooseidarr, nowselectindex, nowid) {
        const proidArray = chooseidarr
        const arr = this.attributes
        let indexarr = []
        let skuNameStr = []
        let skuone = this.skuone
        let skutwo = this.skutwo
        let nowindex = []
        if (!this.$common.isNullOrEmpty(nowid)) {
          nowindex = this.checkID(nowselectindex, nowid)
        }
        if (nowselectindex[0] == 0) {
          if (!this.$common.isNullOrEmpty(skuone[nowindex[1]].img)) {
            this.defauleimage = this.$common.formatImgUrl(skuone[nowindex[1]].img, 160, 160, 0, 100, 'png')
          }
          skutwo = JSON.parse(JSON.stringify(arr[0].ids[nowindex[1]].infor))
          if (chooseidarr[nowselectindex[0]] == 0) {
            skutwo.forEach((item) => {
              if (!item.canSelected) {
                item.canSelected = true
              }
            })
            if (this.attributes[0].allSelect) {
              skuone.forEach((item) => {
                if (!item.canSelected) {
                  item.canSelected = true
                }
              })
            }
          }
          const datanow = this.chooseid(chooseidarr, skutwo)
          if (arr.length > 1) {
            skuNameStr = [skuone[nowselectindex[1]].pn, datanow.skuNameStr]
            indexarr = [nowselectindex[1], datanow.id]
          }
        }
        if (nowselectindex[0] == 1) {
          skuone = JSON.parse(JSON.stringify(arr[1].ids[nowindex[1]].infor))
          //如果关联规格全部没选中则当前规格可全部选中
          if (chooseidarr[nowselectindex[0]] == 0) {
            skuone.forEach((item) => {
              if (!item.canSelected) {
                item.canSelected = true
              }
            })

            if (this.attributes[0].allSelect) {
              skutwo.forEach((item) => {
                if (!item.canSelected) {
                  item.canSelected = true
                }
              })
            }
          }
          const datanow = this.chooseid(chooseidarr, skuone)
          skuNameStr = [datanow.skuNameStr, skutwo[nowselectindex[1]].pn]
          indexarr = [datanow.id, nowselectindex[1]]
        }

        if (nowselectindex == '' || arr.length < 2) {
          proidArray.forEach((item) => {
            const proid = parseInt(item)
            arr.forEach((items, j) => {
              items.pp.forEach((item1, k) => {
                if (item1.avi === proid) {
                  indexarr.push(k)
                  skuNameStr.push(item1.pn)
                  if (!this.$common.isNullOrEmpty(item1.img)) {
                    this.defauleimage = this.$common.formatImgUrl(item1.img, 160, 160, 0, 100, 'png')
                  }
                  return
                }
              })
            })
          })
          skuone = arr.length > 1 ? arr[1].ids[indexarr[1]].infor : arr[0].ids
          skutwo = arr.length > 1 ? arr[0].ids[indexarr[0]].infor : []
        }
        this.currentColor = indexarr
        this.chooseStr = skuNameStr.join(';')
        this.skuone = skuone
        this.skutwo = skutwo
      },
      checkID: function (nowselectindex, nowid) {
        const selectedindexarr = [nowselectindex[0]]
        let index = 0
        index = this.attributes[nowselectindex[0]].ids.findIndex((item) => {
          return nowid === item.id
        })
        selectedindexarr.push(index)
        return selectedindexarr
      },
      //处理选中的id
      chooseid: function (chooseidarr, arr) {
        const chooseidstr = chooseidarr.join(',')
        let handlereturnobj = {}
        arr.forEach((items, indexs) => {
          if (chooseidstr.indexOf(items.avi) > -1) {
            handlereturnobj = { id: indexs, skuNameStr: items.pn }
          }
        })
        return handlereturnobj
      },
      sure() {
        this.shownorm = false
        this.shownorm1 = false
        this.$emit('closepinTuanAlert') //库存数据校验
        if (!this.checkStoreCount(this.sellnum)) {
          return false
        }
        if (this.skuInfoBoxTemp.StoreCount <= 0) {
          this.$common.showToast('抱歉，当前规格已经没有库存了!')
          return false
        }
        let urls = `/v/shopping/order/confirm?productId=${this.skuInfoBoxTemp.ProductID}&propertyValueIds=${this.skuInfoBoxTemp.PropertyValueIds}&quantity=${this.sellnum}&fx=${this.viewData.fx}&room_id=${this.viewData.room_id}&gaID=${
          this.viewData.GAID
        }&gLadderID=${this.viewData.GLadderID}&confirmType=1&gOrderID=${this.viewData.pintuantype == 2 ? 0 : this.viewData.gorderid}`
        if (this.viewData.disProptertyID == this.skuInfoBoxTemp.PropertyValueIds) {
          urls = urls + '&distributerNo=' + this.viewData.distributerNo + '&daid=' + this.viewData.daid
        }
        this.$common.goRoutePage({ url: urls })
      },
      //库存数据校验
      checkStoreCount: function (quantity) {
        if (quantity <= 0) {
          this.$common.showToast('请选择购买的商品数量!')
          return false
        }
        if (this.skuInfoBoxTemp.StoreCount <= 0) {
          this.$common.showToast('抱歉，当前规格已经没有库存了!')
          return false
        }
        if (quantity > this.skuInfoBoxTemp.StoreCount) {
          this.$common.showToast('抱歉，当前规格库存不足，请重新选择要购买的库存!')
          return false
        }
        return true
      },
    },
    mounted() {
      this.jifen = this.$store.getters.ext.jifen
    },
  }
</script>
<style lang="scss" scoped>
  @import '../../asset/smc_pintuan.scss';
  .pinpop {
    position: fixed;
    top: 50%;
    left: 50%;
    width: 90%;
    transform: translate(-50%, -50%);
    z-index: 100;
    background: #fff;
    border-radius: 32rpx;
    padding: 43rpx 32rpx;
    .tit {
      font-size: 28rpx;
      color: #444;
      padding-bottom: 40rpx;
    }
    .con {
      max-height: 600rpx;
      overflow-y: scroll;
    }
    .bar {
      justify-content: ceter;
      align-items: center;
      padding: 32rpx 0;
      &:not(:first-child) {
        border-top: 1rpx $border-gray-color solid;
      }
      .infor {
        font-size: 28rpx;
        color: #444;
        display: inline-block;
        max-width: 50%;
        overflow: hidden;
        text-overflow: ellipsis;
        white-space: nowrap;
        image {
          width: 64rpx;
          height: 64rpx;
          border-radius: 100%;
          margin-right: 13rpx;
          vertical-align: middle;
        }
      }
      .last {
        display: inline-block;
        margin-right: 32rpx;
        text-align: center;
        .time {
          font-size: 20rpx;
          color: #999;
          margin-top: 10rpx;
        }
      }
      .pbtn {
        display: inline-block;
        background: $theme-color;
        width: 102rpx;
        line-height: 46rpx;
        color: #fff;
        font-size: 20rpx;
        text-align: center;
        border-radius: 24rpx;
        padding: 0;
        margin-top: 10rpx;
        vertical-align: top;
        font-weight: bold;
      }
      .bbtn {
        display: inline-block;
        background: $theme-color;
        width: 102rpx;
        line-height: 46rpx;
        color: #fff;
        font-size: 20rpx;
        text-align: center;
        border-radius: 24rpx;
        padding: 0;
        margin-top: 10rpx;
        vertical-align: top;
        font-weight: bold;
        background: #faf6ee;
        color: $theme-color;
        font-size: 24rpx;
      }
    }
    .memo {
      border-top: 1rpx $border-gray-color solid;
      padding-top: 30rpx;
      text-align: center;
    }
    .uiconfont {
      position: absolute;
      bottom: -200rpx;
      left: 44%;
      font-size: 80rpx;
      color: #eee;
      display: flex;
      align-items: center;
      justify-content: center;
      margin-top: 20rpx;
    }
    .fighting {
      .item {
        box-shadow: none;
        .lattend {
          justify-content: center;
          padding-top: 12rpx;
          height: auto !important;
        }
        .faudience {
          top: 0;
          image {
            width: 96rpx;
            height: 96rpx;
          }
          .imgs {
            margin-top: 54rpx;
            white-space: nowrap;
          }
        }
        .flord {
          image {
            width: 96rpx;
            height: 96rpx;
            margin-top: 20rpx;
            margin-left: -20rpx;
          }
          .tag {
            width: 98rpx;
            height: 52rpx;
            line-height: 52rpx;
            font-size: 34rpx;
            border-radius: 8rpx;
            margin-left: -20rpx;
            &:after {
              bottom: -18rpx;
              border-width: 10rpx;
            }
          }
        }
      }
    }
  }
  .fighting {
    .fixbox {
      width: 100%;
      display: flex;
      flex-direction: column;
      justify-content: center;
      align-content: center;
      align-items: center;
      padding-bottom: 20rpx;
      box-shadow: 0;
      .leftitem {
        font-size: 24rpx;
        color: #999999;
      }
      .faudiencec {
        image {
          width: 80rpx;
          height: 80rpx;
        }
      }
      .faudience {
        .imgsc {
          margin-top: 0;
        }
      }
    }
    .item {
      .flord {
        .tagc {
          width: 60rpx;
          margin-bottom: -10rpx;
          margin-left: 15rpx;
        }
        .tagcc {
          width: 60rpx;
          margin-bottom: 0;
          margin-left: 15rpx;
        }
      }
      .flordd {
        padding: 0 16rpx 0 0;
        image {
          width: 80rpx;
          height: 80rpx;
        }
      }
      .flordc {
        image {
          width: 80rpx;
          height: 80rpx;
        }
      }
      .lattendc {
        padding-left: 0;
      }
      .faudienced {
        image {
          width: 80rpx;
          height: 80rpx;
        }
      }
      .invitebtn {
        background-image: linear-gradient(90deg, #ff0e49 0%, #ff4609 100%);
        width: 136rpx;
        height: 56rpx;
        font-size: 26rpx;
        margin-top: 0;
        border-radius: 28rpx;
        display: flex;
        align-items: center;
        justify-content: center;
      }
      .invitebtnd {
        width: 184rpx;
        height: 64rpx;
        border-radius: 32rpx;
      }
      .gofightbtn {
        background-image: $btn-bg;
        color: white;
        width: 136rpx;
        height: 56rpx;
        font-size: 26rpx;
        padding-top: 15rpx;
        margin-top: 0;
        border-radius: 28rpx;
        line-height: 26rpx;
      }
    }
    .tit {
      .arrow-r {
        display: inline-block;
        width: 8px;
        height: 8px;
        border: #999 solid;
        border-width: 1rpx 1rpx 0 0;
        transform: rotate(45deg);
      }
    }
  }
  .fightingc {
    padding-bottom: 0;
  }
  .box_flexdetal {
    display: flex;
    padding-bottom: 15rpx;
  }
  /** 阶梯团人数 */
  .item-box {
    display: flex;
    flex-direction: row;
    align-content: space-between;
    &.colorlist {
      .color {
        float: left;
        background: #eeeeee;
        padding: 0 25rpx;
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
  .actit {
    font-size: 28rpx;
    font-weight: bold;
    color: #444;
    text-align: center;
    margin-top: 50rpx;
  }
  .fc_redColor {
    color: rgba(251, 76, 68, 1);
  }
  .actitleft {
    text-align: left;
    margin-top: 0;
  }
  .imgclass {
    width: 32rpx;
    height: 32rpx;
    object-fit: contain;
  }
  .onlynum {
    font-size: 28rpx;
    color: #999;
    margin-bottom: 68rpx;
    text-align: center;
    padding: 0 88rpx;
  }
  .s_btn_mg {
    width: 200rpx;
    background-image: $btn-bg;
    border-radius: 48rpx;
    font-size: 36rpx;
    color: white;
    height: 88rpx;
    line-height: 88rpx;
    margin: 0 auto;
  }
  /** 规格弹框 */
  .normAlert {
    position: fixed;
    top: 0;
    left: 0;
    z-index: 101;
    width: 100%;
    height: 100%;
    .normask {
      background: rgba(0, 0, 0, 0.6);
      position: fixed;
      top: 0;
      left: 0;
      z-index: 101;
      width: 100%;
      height: 100%;
    }
    .main {
      width: 100%;
      position: absolute;
      left: 0;
      bottom: -100%;
      padding: 32rpx;
      background: #ffffff;
      border-radius: 24rpx 24rpx 0 0;
      padding-bottom: 100rpx;
      z-index: 101;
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
        z-index: 222;
        &:before {
          position: absolute;
          left: 20rpx;
          content: ' ';
          height: 42rpx;
          width: 2rpx;
          background-color: #999;
          transform: rotate(45deg);
        }
        &:after {
          position: absolute;
          left: 20rpx;
          content: ' ';
          height: 42rpx;
          width: 2rpx;
          background-color: #999;
          transform: rotate(-45deg);
        }
      }
    }
    .mainpin {
      padding-bottom: var(--safe-bottom);
    }
    .top {
      display: flex;
      align-items: center;
      padding-bottom: 32rpx;
      border-bottom: 1px solid $border-gray-color;
      .pinstyle {
        border: 1rpx solid #f76a49;
        margin-top: -6rpx;
        margin-left: 10rpx;
        width: 76rpx;
        height: 30rpx;
        font-size: 20rpx;
        color: #f76a49;
        opacity: 0.5;
        border-radius: 8rpx;
        text-align: center;
        padding-top: 3rpx;
      }
      .joinstyle {
        border: 1rpx solid #7b1fa2;
        margin-top: -6rpx;
        margin-left: 10rpx;
        width: 76rpx;
        height: 30rpx;
        font-size: 20rpx;
        color: #7b1fa2;
        opacity: 0.5;
        border-radius: 8rpx;
        text-align: center;
        padding-top: 3rpx;
      }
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
      }
    }
    .items {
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
          display: flex;
          flex-direction: row;
          align-content: space-between;
          flex-wrap: wrap;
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
          .numbox {
            margin-left: 14rpx;
          }
          .limitdes {
            font-size: 24rpx;
            color: #f76a49;
            padding-top: 35rpx;
            padding-left: 20rpx;
          }
        }
      }
    }
    .fixb_btn {
      position: absolute;
      .name {
        float: right;
        line-height: 80rpx;
        font-size: 24rpx;
        color: #999;
        text {
          font-size: 32rpx;
          color: $theme-color;
          text-align: right;
          margin: 0 6rpx;
        }
      }
      button {
        width: 232rpx;
        float: right;
        margin-left: 20rpx;
        font-size: 32rpx;
        &.disabled {
          color: #fff;
        }
      }
    }
    .scrollcontentclass {
      height: 560rpx;
      padding-bottom: calc(32rpx + var(--safe-bottom));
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
</style>
