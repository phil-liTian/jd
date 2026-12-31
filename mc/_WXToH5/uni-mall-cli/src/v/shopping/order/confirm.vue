<template>
  <view>
    <mc-head backdelta="1" homeurl="123" title="确认信息"></mc-head>
    <view :class="'confirm ' + (isIos ? 'iospage' : '')" :style="wrapStyle + (pr_isShow || isShowInvoice ? typeclass : '')">
      <view class="confirm-head" v-if="!currentDeliveryMode.isAllStorePickup && showaddress && userAddressBox.ishow" @click="gotoPage" :data-url="chooseAddressUrl">
        <!--有数据时-->
        <view>
          <view class="user dis_flex">
            <view class="name">{{ userAddressBox.data.un }}</view>
            <text>{{ userAddressBox.data.mobile }}</text>
          </view>
          <view class="address">
            <text>收货地址：{{ userAddressBox.data.province }}{{ userAddressBox.data.city }}{{ userAddressBox.data.county }}{{ userAddressBox.data.town }}{{ userAddressBox.data.addr }}</text>
            <view class="righticon"></view>
          </view>
        </view>
        <view class="headborder dis_flex">
          <view v-for="(item, index) in headborder" :key="index" class="item"></view>
        </view>
      </view>
      <view class="confirm-head" v-if="!currentDeliveryMode.isAllStorePickup && showaddress && !userAddressBox.ishow" @click="gotoPage" :data-url="chooseAddressUrl">
        <!--没数据时-->
        <view class="waitinput">
          <view class="box_flex"> <image src="https://i1.mallcoo.cn/sp_mall/6ci0x9b7-57b2-4f92-8cc7-06299620d180.png"></image>请先完善地址资料 </view>
          <view class="arrow-r"></view>
        </view>
        <view class="headborder dis_flex">
          <view v-for="(item, index) in headborder" :key="index" class="item"></view>
        </view>
      </view>
      <!-- 订单列表 -->
      <block>
        <view class="mallList">
          <view v-for="(mallItem, mallidx) in shopGroup" :key="mallidx" class="mallItem">
            <view class="mall-name dis_flex">
              <icon class="uiconfont uicon-dianpu"></icon>
              <view class="ellipsis box_flex">{{ mallItem.sName }}</view>
            </view>
            <!-- 快递邮递 -->
            <view class="item-list" v-if="mallItem.deliveryGroup">
              <block v-for="(shopItem, shopidx) in mallItem.deliveryGroup" :key="shopidx">
                <view v-for="(iidItem, iididx) in shopItem.iidListnew" :key="iididx" class="item" @click="gotoPage" :data-url="iidItem.detailurl">
                  <view class="striketip" v-if="iidItem.isinseckill">
                    <view class="tag">限时秒杀</view>距离活动时间还剩
                    <view class="countdown" v-if="!!iidItem.surTime">
                      <view class="days" v-if="iidItem.surTime.day">{{ iidItem.surTime.day }}天</view>
                      <text>{{ iidItem.surTime.hour }}</text
                      >:<text>{{ iidItem.surTime.min }}</text
                      >:<text>{{ iidItem.surTime.sec }}</text>
                    </view>
                  </view>
                  <view class="dis_flex">
                    <view class="left dis_flex">
                      <image :src="iidItem.img"></image>
                    </view>
                    <view class="right">
                      <view class="name">{{ iidItem.iName }}</view>
                      <view class="info">
                        <text>{{ iidItem.proNamesNew }}</text>
                      </view>
                      <view class="right-bottom">
                        <view class="right-sum" v-if="!iidItem.isinseckill">
                          <text v-if="iidItem.b > 0"
                            >{{ iidItem.b }}<text class="money">{{ jifen }} </text><text v-if="iidItem.p > 0">+</text>
                          </text>
                          <text v-if="iidItem.p > 0">{{ iidItem.p }}<text class="money">元 </text></text>
                          <text v-if="iidItem.p <= 0 && iidItem.b <= 0">{{ iidItem.p }}<text class="money">元 </text></text>
                        </view>
                        <view class="right-sum" v-if="iidItem.isinseckill">
                          <text v-if="iidItem.b2 > 0"
                            >{{ iidItem.b2 }}<text class="money">{{ jifen }} </text><text v-if="iidItem.p2 > 0">+</text>
                          </text>
                          <text v-if="iidItem.p2 > 0">{{ iidItem.p2 }}<text class="money">元 </text></text>
                          <text v-if="iidItem.p2 <= 0 && iidItem.b2 <= 0">{{ iidItem.p2 }}<text class="money">元 </text></text>
                          <text class="oldprice">{{ iidItem.p }}元</text>
                        </view>
                        <view class="right-quantity">
                          <text> ×{{ iidItem.qua }}</text>
                        </view>
                      </view>
                    </view>
                  </view>
                </view>
                <view
                  class="shiping-mode dis_flex"
                  :data-deliverykey="shopItem.deliverKey"
                  :data-shopid="mallItem.sid"
                  :data-defaultvalue="shopItem.defaultvalue"
                  :data-tftype="shopItem"
                  :data-shopitemindex="shopidx"
                  data-tap="checkmail"
                  @click="tapProxy"
                  data-eventarg="DSOrderClickShippingMethod"
                  v-if="shopItem.dtl != 4"
                >
                  <text class="type">配送方式</text>
                  <text class="f-bold">{{ shopItem.deliveryName }}</text>
                  <view class="righticon"></view>
                </view>
                <view
                  class="shiping-mode dis_flex"
                  @click="sendtime"
                  :data-deliverykey="shopItem.deliverKey"
                  :data-shopid="mallItem.sid"
                  :data-defaultvalue="shopItem.defaultvalue"
                  :data-tftype="shopItem"
                  :data-shopitemindex="shopidx"
                  v-if="shopItem.defaultvalue[1] == 4 && shopItem.l[shopItem.defaultvalue[0]].JDSendCheckCode == 0 && shopItem.isshowsend"
                >
                  <text class="type">期望配送时段</text>
                  <text class="f-bold fc_default" v-if="shopItem.SBDTimeStart == '' || shopItem.SBDTimeStart == null">请选择配送时段</text>
                  <text class="f-bold fc_default" v-if="shopItem.SBDTimeStart != '' || shopItem.SBDTimeStart != null">{{ shopItem.showtime }}</text>
                  <view class="righticon"></view>
                </view>
                <view class="shiping-tip" v-if="!shopItem.currentDeliveryMode.deliveryModelCanUse && addrId" :data-shopItemIndex="shopidx" :data-mallidx="mallidx" @click="showErrorCode">
                  {{ shopItem.currentDeliveryMode.deliveryModelCannotUseDisplay }}</view
                >
              </block>
            </view>
            <view class="mall-message">
              <text class="tit">留言</text>
              <textarea
                class="tremark"
                v-if="!mallItem.isShowText && ishowinput"
                @blur="clientremark"
                :value="mallItem.remark"
                :focus="!mallItem.onFocus"
                placeholder-style="font-weight:normal"
                auto-height
                placeholder-class="place-holder"
                maxlength="50"
                :placeholder="placeholderval"
                :data-id="mallItem.sid"
              ></textarea>
              <view :class="'tremark ' + (mallItem.remark ? '' : 'place-holder')" v-else @click="onShowTextare" :data-id="mallItem.sid">{{ mallItem.remark ? mallItem.remark : '选填，填写内容需与商家协商并确认' }}</view>
            </view>
          </view>
        </view>
        <view class="discountmargin">
          <mc-discount
            v-if="seckill.isHaveNoSeckill && confirmType != 1"
            id="discountModal"
            ref="discountModal"
            :dType="-1"
            :mallID="mallID"
            :busiType="1"
            :extraData="extraData"
            :zeroTip="false"
            :refreshData="refreshData"
            @RefreshEvent="discountRefresh"
          ></mc-discount>
        </view>

        <view class="all-money">
          <view class="money dis_flex">
            <text class="tit">小计</text>
            <text class="val" v-if="totalInfo.b > 0 && totalInfo.p > 0">{{ totalInfo.b }}{{ jifen }}+{{ totalInfo.p }}元</text>
            <text class="val" v-if="totalInfo.b > 0 && totalInfo.p <= 0">{{ totalInfo.b }}{{ jifen }}</text>
            <text class="val" v-if="totalInfo.b <= 0 && totalInfo.p >= 0">{{ totalInfo.p }}元</text>
          </view>
          <template v-if="promList && promList.length > 0">
            <view v-for="(item, index) in promList" :key="index" class="money dis_flex">
              <template v-if="item.PromotionType != 0 && item.PromotionType != 100">
                <text class="tit">{{ item.PromotionName }}</text>
                <text class="val f_tipcolor"
                  ><text v-if="item.PromotionPoints > 0">-{{ item.PromotionPoints }}{{ jifen }}</text>
                  <text v-if="item.PromotionPrice > 0">-{{ item.PromotionPrice }}元</text>
                </text>
              </template>
            </view>
          </template>
          <view class="money dis_flex">
            <text class="tit f-bold">商品总价</text>
            <text class="val f-bold" v-if="totalInfo.b2 > 0 && totalInfo.p2 > 0">{{ totalInfo.b2 }}{{ jifen }}+{{ totalInfo.p2 }}元</text>
            <text class="val f-bold" v-if="totalInfo.b2 > 0 && totalInfo.p2 <= 0">{{ totalInfo.b2 }}{{ jifen }}</text>
            <text class="val f-bold" v-if="totalInfo.b2 <= 0 && totalInfo.p2 >= 0">{{ totalInfo.p2 }}元</text>
          </view>
          <view class="freight dis_flex">
            <text class="tit">运费</text>
            <text class="val" v-if="!currentDeliveryMode.deliveryModelCanUse">--元</text>
            <text class="val" v-if="currentDeliveryMode.deliveryModelCanUse">+{{ totalInfo.del_TotalPrice }}元</text>
          </view>
        </view>
        <view class="invocie" @click="showInvoice" v-if="!!responsdata && !!responsdata.config && responsdata.config.SupportInvoice">
          <view class="left">发票</view>
          <view class="right">{{ switchStatus ? '商品明细' : '不开发票' }}<view class="arrow-r"></view> </view>
        </view>

        <view class="customClear" v-if="responsdata.judge.HasCustomClear">
          <view class="tit">清关信息</view>
          <view class="detailinfo">
            <view class="infoitem dis_flex">
              <view class="name">姓名</view>
              <input :enableNative="false" type="text" @blur="nameinput" placeholder="请输入真实姓名" :varlue="txtIdentityName" placeholder-class="placeholderclass" />
            </view>
            <view class="infoitem dis_flex">
              <view class="name">身份证</view>
              <input :enableNative="false" type="text" @blur="idinput" placeholder="请输入身份证号" :varlue="txtIdentityNo" placeholder-class="placeholderclass" />
            </view>
          </view>
        </view>

        <!--优惠 拼团不显示优惠 confirmtype == 1 表示拼团-->
        <view class="couponlist" v-if="couplist.length > 0 && confirmType != 1">
          <view class="tit">商场优惠</view>
          <view class="inner">
            <view v-for="(item, index) in couplist" :key="index" class="item" @click="checktap" :data-key="index">
              <view class="box_flex">
                <view class="ftit">{{ item.ftit }}</view>
                <view class="settit">{{ item.settit }}</view>
              </view>
              <view :class="'checkBtn ' + (item.ischecked ? 'checked' : '')"></view>
            </view>
          </view>
        </view>
      </block>
    </view>
    <!-- 友情提示框 wx:if="{{promotionTips}}"-->
    <view class="tipsbox">
      <view class="tipsitem" v-if="showTips">
        <view class="tipstwocontainer">
          <view class="tipsimage"></view>
          <view class="tipsname">友情提示：{{ responsdata.remind }}</view>
        </view>
        <view class="btntips" @click="closedTips">
          <view class="tipsclose" @click="closedTips"></view>
        </view>
      </view>
      <view class="tipsitem" v-if="promotionTips">
        <view class="tipscontent">{{ promotionTipContent }}</view>
      </view>
    </view>

    <view class="foot_btn fixb_btn">
      <view class="fl">
        <view class="name dis_flex">
          合计：
          <block v-if="currentDeliveryMode.deliveryModelCanUse">
            <text v-if="totalInfo.b2 > 0">{{ totalInfo.b2 }}{{ jifen }}</text>
            <text v-if="totalInfo.totalPrice > 0 && totalInfo.b2 > 0">+</text>
            <text v-if="totalInfo.totalPrice > 0">{{ totalInfo.totalPrice }}元</text>
            <text v-if="totalInfo.totalPrice <= 0 && totalInfo.b2 <= 0">{{ totalInfo.totalPrice }}元 </text>
          </block>
          <block v-if="!currentDeliveryMode.deliveryModelCanUse">
            <text>--元</text>
          </block>
        </view>
        <view class="freecost fr" v-if="totalInfo.alldiscountPrice > 0 && gaID > 0">为你节省了{{ totalInfo.alldiscountPrice }}元 </view>
      </view>
      <button :disabled="!currentDeliveryMode.deliveryModelCanUse" :class="!currentDeliveryMode.deliveryModelCanUse ? 'disabled' : ''" data-tap="submitOrder" @click="tapProxy" data-eventarg="DSOrderClickPay">去支付</button>
    </view>

    <!-- 配送方式弹框 -->
    <view class="choicemail" v-if="showmail" @click="hidemail">
      <view class="main" @click.stop="catchtapfuc">
        <view class="title">配送方式</view>
        <scroll-view scroll-y style="max-height: 600rpx" catchtouchmove="true">
          <view class="list">
            <view v-for="(item, index) in modearray.l" :key="index" class="item dis_flex" @click="selectmode" :data-secletcdata="modearray" :data-secletcindex="index" :currentval="item">
              <view class="item-name">{{ item.showname }}</view>
              <view class="uiconfont uicon-duihao" v-if="modearray.seclectindex == index"></view>
            </view>
          </view>
        </scroll-view>
      </view>
    </view>

    <!-- 配送时间弹框 -->
    <view :class="'mask ' + (pr_isShow || isShowInvoice ? 'dis_block' : 'dis_none')" catch:touchmove="stopPageScroll"></view>
    <view class="poppay_panel" :style="'bottom:' + pr_bottom" :isShow="pr_isShow" catchtouchmove="stopPageScroll">
      <view class="inner">
        <!--标题-->
        <view class="tit font16"
          >选择配送时段
          <text class="closebtn" @click="closepal">×</text>
        </view>

        <!--内容-->
        <view class="tcon">
          <!--左列-->
          <view class="ldate">
            <view v-for="(item, index) in leftlist" :key="index" :class="'bar ' + (indexNum == index ? 'cur' : '')" :data-index="index" @click="chosedate">{{ item.date }}</view>
          </view>
          <!--右列-->
          <view class="rtime">
            <block v-for="(item, index) in rigthlist" :key="index">
              <view :class="'bar ' + (indexNumright == index ? 'cur' : '')" :data-index="index" @click="rightselected">
                {{ item.name }}
                <view class="uiconfont uicon-duihao"></view>
              </view>
            </block>
          </view>
        </view>
      </view>
      <!--按钮-->
      <view class="sbtn">
        <button class="s_btn_lg" @click="makesureTime">确定</button>
      </view>
    </view>
    <!-- 发票弹框-->
    <view class="normAlert" v-if="isShowInvoice">
      <view class="normask" @click="closenorm" @touchmove.stop.prevent="preventTouchMove" disable-scroll="true"></view>
      <view :class="'main invoice ' + (isShowInvoice ? 'movetop' : 'movedown')" style="height: 73%" id="invoicePop">
        <view class="tit">发票</view>
        <view class="close" @click="closenorm"><text class="cicon"></text></view>
        <view class="infor">纸质发票或电子发票的开具均由商场商家根据自身情况决定，商场作为平台不做干预。为响应环保，建议全面启用电子发票。</view>
        <scroll-view scroll-y class="content-box" :style="'height:' + invoiceContentHeight + 'px;width: auto'">
          <view class="switchbtn">
            <view :class="'title ' + (switchStatus ? '' : 'op')">开发票</view>
            <!-- #ifndef  MP-ALIPAY -->
            <switch class="switch" color="#45bb44" :checked="switchStatus" @change="switchChange"></switch>
            <!-- #endif -->
            <!-- #ifdef  MP-ALIPAY -->
            <switch class="switch" :checked="switchStatus" @change="switchChange"></switch>
            <!-- #endif -->
          </view>
          <view class="subtitle" v-if="!switchStatus">发票内容将显示详细商品名称与价格信息，发票金额为实际支付金额，不含虚拟资产、优惠等扣减金额。 </view>
          <view class="subtitle" v-if="!switchStatus">关于增值税发票：增值税发票的开具完全取决于商家商品本身的属性，不具备发票开具的普遍适用性，若必须开具请联系商家单独处理。 </view>
          <view class="mid-box" v-if="switchStatus">
            <view class="midtit">
              发票内容
              <view class="midproduct">商品明细</view>
            </view>
            <view class="subtitle">发票内容将显示详细商品名称与价格信息，发票金额为实际支付金额，不含虚拟资产、优惠等扣减金额。</view>
          </view>
          <view class="third" v-if="switchStatus" @click="goWXInvoiceCenter">
            <view class="thirdtit">发票抬头</view>
            <!--#ifdef MP-WEIXIN-->
            <view class="right">
              <view class="uiconfont uicon-wxpay"></view>
              获取微信发票抬头
            </view>
            <!--#endif-->
            <!-- #ifdef MP-ALIPAY -->
            <!-- <view class="right">
              <view class="uiconfont uicon-alipay"></view>
              获取支付宝发票抬头
            </view> -->
            <!-- #endif -->
          </view>
          <view class="item" v-if="switchStatus">
            <label>抬头名称</label>
            <input
              type="text"
              class="inputclass"
              placeholder="请输入姓名或公司名称"
              :placeholder-class="'place-holder ' + (saveBtnclick && !invoiceData.tit ? 'place-holder--red' : '') + ' '"
              maxlength="30"
              @input="inputname"
              placeholder-style="font-weight:normal"
              data-type="Title"
              :value="invoiceData.Title"
            />
          </view>
          <view class="item" v-if="switchStatus">
            <label>税号(选填)</label>
            <input type="text" class="inputclass" placeholder="公司报销时必填" placeholder-class="place-holder " maxlength="30" @input="inputname" data-type="TaxNO" placeholder-style="font-weight:normal" :value="invoiceData.TaxNO" />
          </view>
          <view class="item" v-if="switchStatus">
            <label>Emai</label>
            <input
              type="text"
              class="inputclass"
              placeholder="请输入接收电子邮箱"
              :placeholder-class="'place-holder ' + (saveBtnclick && !invoiceData.Emai ? 'place-holder--red' : '')"
              maxlength="30"
              @input="inputname"
              data-type="Email"
              placeholder-style="font-weight:normal"
              :value="invoiceData.Email"
            />
          </view>
          <view class="item item1" v-if="switchStatus" @click="gotoPage" :data-url="chooseAddressUrl + '&pageType=1'">
            <label>邮寄地址</label>
            <view class="box_flex" style="width: 70%">
              <view :class="(!!invoiceData.Address ? 'addresstext' : 'place-holder') + ' ' + (saveBtnclick && !invoiceData.Address ? 'place-holder--red' : '')">
                {{ !!invoiceData.Address ? invoiceData.UserName + ' ' + invoiceData.Mobile : '请选择接收纸质发票地址' }}</view
              >
              <view :class="'editfull ' + (!!invoiceData.Address ? 'dis_block' : 'dis_none')">{{ invoiceData.Address }}</view>
            </view>
            <view class="arrow-r"></view>
          </view>
        </scroll-view>
        <view id="invoiceBtm" :class="'btn-box ' + (btndisable == '' ? '' : 'btn-gray')" :disabled="btndisable" v-if="switchStatus" @click="saveInvoiceClick">保存</view>
      </view>
    </view>
    <mc-poppay @closeCB="closepayToast" ref="popPay"></mc-poppay>
  </view>
</template>

<script>
  import shoppingCommon from '../util.js'
  export default {
    data() {
      return {
        responsdata: {
          config: false,
          judge: false,
          remind: '',
        },
        headborder: [],
        modearray: {
          l: [],
          seclectindex: '',
        },
        showmail: false,
        shoppingCartIdsStr: '',
        propertyValueIds: '',
        productId: '',
        quantity: 1,
        addrId: '',
        userAddressBox: {
          data: '',
          ishow: false,
        },
        //用户地址模块
        showaddress: false,
        shopGroup: {},
        //商户聚合（key：shopID）
        deliveryInfosForItem: {},
        rawDeliveryInfosForItem: [],
        itemList: [],
        chooseAddressUrl: '',
        totalInfo: {
          p: '',
          b: '',
          b2: '',
          p2: 0,
          del_TotalPrice: '',
          totalPrice: 0,
          alldiscountPrice: '',
        },
        //所有商品总价格
        canSubmit: true,
        params: {},
        shopItemIndex: 0,
        submitOrderFlag: false,
        txtIdentityName: '',
        //清关信息名字
        txtIdentityNo: '',
        //清关信息身份证
        // hasCustomClear:false,
        // userBonus:0,
        clientRemark: {},
        placeholderval: '选填，填写内容需与商家协商并确认',
        onFocus: true,
        //textarea焦点是否选中
        isShowText: true,
        //控制显示 textarea 还是 text
        remark: '',
        //用于存储textarea输入内容
        ishowinput: false,
        pr_isShow: false,
        pr_bottom: '-100%',
        indexNum: 0,
        leftlist: [],
        rigthlist: [
          {
            index: 0,
            isselected: true,
            name: '上午 10:00-12:00',
            neednamestart: '10:00:00',
            neednameend: '12:00:00',
            showname: '10:00-12:00',
          },
          {
            index: 1,
            isselected: false,
            name: '下午 17:00-19:00',
            neednamestart: '17:00:00',
            neednameend: '19:00:00',
            showname: '17:00-19:00',
          },
        ],
        indexNumright: 0,
        choosetimeindex: 0,
        choosetimedata: [],
        currentDeliveryMode: {
          deliveryModelCanUse: false, //选择第几个配送方式
          isAllStorePickup: false,
        },
        tapData: [],
        deliverySelectedArray: [],
        //选中的物流数组 选择地址后只更新地址 保存之前选择的物流方式
        //ischecked: false, //优惠是否选中
        couplist: [],
        extraData: {},
        refreshData: {},
        intervalStarted: false,
        //定时器是否开启
        setTimeInterval: '',
        seckill: {
          isHaveNoSeckill: true,
        },
        showTips: false,
        //友情提醒
        confirmType: 0,
        // 0 表示正常 不传默认0  1 表示拼团
        gaID: 0,
        gLadderID: 0,
        gOrderID: 0,
        promotionTips: false,
        //电商补差提醒
        promotionTipContent: '',
        distributerNo: '',
        daid: 0,
        isShowInvoice: false,
        //发票展示
        switchStatus: false,
        invoiceData: {
          Title: '',
          TaxNO: '',
          Email: '',
          AddrId: '',
          ID: '0',
          Mobile: '',
          UserName: '',
          Address: '',
          tit: '',
          Emai: '',
        },
        //发票数据
        btndisable: '',
        saveBtnclick: false,
        jifen: '积分',
        iidItem: {
          isinseckill: false,
          detailurl: '',
        },
        shopidx: '',
        mallidx: '',
        shopItem: {
          currentDeliveryMode: {
            deliveryModelCanUse: false,
          },
        },
        mallItem: {
          onFocus: [],
          isShowText: false,
        },
        mallID: '',
        promList: [],
        fx: '',
        room_id: '',
        promListTemp: '',
        serverTime: '',
        orderTradeID: '',
        selectmodeleindex: '',
        invoiceContentHeight: '300',
        typeclass: '',
      }
    },

    components: {},
    props: {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      if (this.seckill.isHaveSeckill) {
        this.getServerTime()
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

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad() {
      const options = this.$Route.query
      const shoppingCartIdsStr = this.$common.isNullOrEmpty(options?.shoppingCartIdsStr) ? '' : options.shoppingCartIdsStr
      const propertyValueIds = this.$common.isNullOrEmpty(options?.propertyValueIds) ? '' : options.propertyValueIds
      const productId = this.$common.isNullOrEmpty(options?.productId) ? '' : options.productId
      const quantity = this.$common.isNullOrEmpty(options?.quantity) ? 0 : options.quantity 
      const addrId = this.$common.isNullOrEmpty(options?.addrId) ? '' : options.addrId //先从cookie 获取
      const confirmType = this.$common.isNullOrEmpty(options?.confirmType) ? 0 : options.confirmType
      this.jifen = this.$store.getters.ext.jifen
      this.shoppingCartIdsStr = shoppingCartIdsStr
      this.propertyValueIds = propertyValueIds
      this.productId = productId
      this.quantity = quantity
      this.addrId = addrId
      this.fx = options?.fx || ''
      this.room_id = options?.room_id || ''
      this.confirmType = confirmType
      this.gLadderID = this.$common.isNullOrEmpty(options?.gLadderID) ? 0 : options.gLadderID
      this.gaID = this.$common.isNullOrEmpty(options?.gaID) ? 0 : options.gaID
      this.gOrderID = this.$common.isNullOrEmpty(options?.gOrderID) ? 0 : options.gOrderID
      this.distributerNo = this.$common.isNullOrEmpty(options?.distributerNo) ? '' : options.distributerNo
      this.daid = this.$common.isNullOrEmpty(options?.daid) ? 0 : options.daid
      this.headborder = Array.prototype.map.call([...Array(22)], (_, i) => {
        return i
      })
      this.params = {
        shoppingCartIdsStr: shoppingCartIdsStr,
        productId: productId,
        propertyValueIds: propertyValueIds,
        quantity: quantity,
        addrId: addrId,
        payType: null,
        deliveryTypes: {},
      }
      this.typeclass = 'overflow: hidden;height:' + uni.getSystemInfoSync().windowHeight + 'px;'
      this.getdates()
      this.getdata()
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {
      this.discountModal = this.$refs.discountModal
    },
    methods: {
      async saveInvoiceClick() {
        this.saveBtnclick = true
        const indata = this.invoiceData
        if (this.$common.isNullOrEmpty(indata.Title)) {
          this.$common.showToast('抬头不能为空')
          return
        }
        if (this.$common.isNullOrEmpty(indata.Email)) {
          this.$common.showToast('邮箱不能为空')
          return
        } else {
          if (!this.$common.isEmail(indata.Email)) {
            this.$common.showToast('邮箱填写错误，请重新填写')
            return
          }
        }
        if (this.$common.isNullOrEmpty(indata.Address)) {
          this.$common.showToast('邮寄地址不能为空')
          return
        }
        const { TaxNO, Title, AddrId, Email } = this.invoiceData
        const postData = {
          TaxNO,
          Title,
          AddrId,
          Email,
        }
        const res = await this.$axios({ url: `api/shopping/UserInfo/SaveInvoice?_mid=${this.$store.getters.mid}`, data: postData })
        if (res.m === 1) {
          this.closenorm()
          this.$common.showToast('保存成功')
          this.invoiceData.ID = res.d.ID
        } else {
          this.$common.showToast(this.$$common.isNullOrEmpty(res?.e) ? '保存失败' : res.e)
        }
      },
      checkBtn() {
        if (!this.$common.isNullOrEmpty(this.invoiceData.Title) || !this.$common.isNullOrEmpty(this.invoiceData.TaxNO) || !this.$common.isNullOrEmpty(this.invoiceData.Email) || !this.$common.isNullOrEmpty(this.invoiceData.Address)) {
          this.btndisable = ''
        } else {
          this.btndisable = 'disabled'
          this.saveBtnclick = false
        }
      },
      inputname: function (e) {
        const types = e.currentTarget.dataset.type
        this.invoiceData[types] = e.detail.value
        this.checkBtn()
      },
      //获取微信发票信息
      goWXInvoiceCenter() {
        uni.chooseInvoiceTitle({
          success: (result) => {
            if (!this.$common.isNullOrEmpty(result)) {
              this.invoiceData.TaxNO = result.taxNumber
              this.invoiceData.Title = result.title
              this.checkBtn()
            }
          },
          fail: (res) => {},
        })
      },
      switchChange() {
        this.switchStatus = !this.switchStatus
        if (this.switchStatus) {
          this.$nextTick(() => {
            this.handleInvoiceHeight()
          })
        } else {
          this.invoiceContentHeight = 300
        }
      },
      closenorm() {
        this.isShowInvoice = false
      },
      showInvoice() {
        this.isShowInvoice = true
        this.getInvoiceData()
      },
      handleInvoiceHeight() {
        // #ifdef MP-ALIPAY
        uni
          .createSelectorQuery()
          .select('#invoicePop')
          .boundingClientRect((rect) => {
            uni
              .createSelectorQuery()
              .select('#invoiceBtm')
              .boundingClientRect((rect1) => {
                setTimeout(() => {
                  this.invoiceContentHeight = parseInt(rect?.height - rect1?.height) - 140
                }, 500)
              })
              .exec()
          })
          .exec()
        // #endif
        // #ifndef MP-ALIPAY
        uni
          .createSelectorQuery()
          .in(this)
          .select('#invoicePop')
          .boundingClientRect((rect) => {
            uni
              .createSelectorQuery()
              .in(this)
              .select('#invoiceBtm')
              .boundingClientRect((rect1) => {
                setTimeout(() => {
                  this.invoiceContentHeight = parseInt(rect?.height - rect1?.height) - 140
                }, 500)
              })
              .exec()
          })
          .exec()
        // #endif
      },
      async getInvoiceData() {
        const res = await this.$axios({ url: `api/shopping/UserInfo/GetUserInvoice?_mid=${this.$store.getters.mid}`, data: {} })
        if (res.m === 1) {
          if (res?.d) {
            this.invoiceData = res.d
          }
          this.checkBtn()
        }
      },
      //友情提醒
      closedTips: function () {
        this.showTips = false
      },
      changeAddress(addressId) {
        if (this.addrId == addressId) {
          this.getdata()
        }
      },
      //选择优惠
      checktap(e) {
        const index = e.currentTarget.dataset.key
        if (this.couplist[index].ischecked == false) {
          this.couplist[index].ischecked = true
        } else {
          this.couplist[index].ischecked = false
        }
      },

      //获取配送时间
      getdates: function () {
        const currentDate = new Date(Date.now())
        const currenHours = currentDate.getHours()
        const indext = currenHours >= 18 ? 2 : 1
        const timesStamp = currentDate.getTime()
        const dates = []
        for (let i = 0; i < 7; i++) {
          const nowstamp = timesStamp + 24 * 60 * 60 * 1000 * (i + indext)
          const week = '周' + '日一二三四五六'.charAt(new Date(nowstamp).getDay())
          const month = new Date(nowstamp).getMonth() + 1
          const days = new Date(nowstamp).getDate()
          const str = month + '月' + days + '日' + week
          const datestr = this.$common.dateFormat(new Date(nowstamp), 'yyyy-MM-dd')
          dates.push({
            index: i,
            isselect: i === 0,
            date: str,
            needdate: datestr,
            week: week,
          })
        }
        this.leftlist = dates
      },

      onShowTextare(e) {
        const sid = e.currentTarget.dataset.id
        this.shopGroup[sid].isShowText = false
        this.ishowinput = true
      },
      async getdata() {
        uni.showLoading({
          title: '加载中',
          mask: true,
        })
        const typeurl = this.confirmType == 1 ? 'Group/GroupOrderConfirm' : 'order/OrderConfirm'
        let url =
          'api/shopping/' +
          typeurl +
          '?_mid=' +
          this.$store.getters.mid +
          '&propertyValueIds=' +
          this.propertyValueIds +
          '&productId=' +
          this.productId +
          '&quantity=' +
          this.quantity +
          '&addrId=' +
          this.addrId +
          '&backupfield1=' +
          this.fx +
          '&backupfield2=' +
          this.room_id
        if (this.confirmType != 1) {
          url += '&supportSeckill=true' + '&shoppingCartIdsStr=' + this.shoppingCartIdsStr
        }
        let postdata = {}
        if (this.confirmType == 1) {
          postdata = {
            propertyValueIds: this.propertyValueIds,
            productId: this.productId,
            quantity: this.quantity,
            addrId: this.addrId,
            gaID: this.gaID,
            gLadderID: this.gLadderID,
            gOrderID: this.gOrderID,
          }
        }
        const res = await this.$axios({ url: url, data: postdata })

        if (res?.d) {
          uni.hideLoading()
          let isHaveSeckill = false //是否有秒杀商品
          let isHaveNoSeckill = false //是否有秒杀商品
          const addid = this.$common.isNullOrEmpty(res.d.addr) ? '' : res.d.addr.id
          this.chooseAddressUrl = `/v/shopping/address/manage?type=1&attrId=${addid}&callbackUrl=${encodeURIComponent(this.pageUrl)}`
          if (!this.$common.isNullOrEmpty(res.d.addr)) {
            if (!this.$common.isNullOrEmpty(res.d.addr.mobile)) {
              res.d.addr.mobile = this.$common.mobileDimmed(res.d.addr.mobile)
            }
            this.addrId = res.d.addr.id
            this.userAddressBox = {
              data: res.d.addr,
              ishow: true,
              btndisable: '',
            }
          } else {
            this.addrId = ''
            this.userAddressBox = {
              data: {},
            }
          }
          this.isAllStorePickup = !res.d.judge.isOneExistsLogistics
          this.showaddress = true
          const seckill = {}
          res.d?.ol.forEach((item) => {
            if (item.isinseckill) {
              isHaveSeckill = true
            } else {
              isHaveNoSeckill = true
            }
          })
          seckill.isHaveSeckill = isHaveSeckill
          seckill.isHaveNoSeckill = isHaveNoSeckill
          res.d.remind = this.$common.isNullOrEmpty(res.d.remind) ? '' : res.d.remind
          this.showTips = !this.$common.isNullOrEmpty(res.d.remind)
          this.seckill = seckill
          this.itemList = res.d.ol
          this.promList = res.d.psm
          this.promListTemp = res.d.psm
          this.rawDeliveryInfosForItem = res.d.fl
          this.responsdata = res.d
          this.dealShop(res.d)
        } else {
          uni.hideLoading()
          this.showaddress = false
          if (res?.m == 803 || res?.m == 800 || res?.m == 8051) {
            uni.showModal({
              title: res?.e,
              content: '',
              showCancel: false,
              cancelText: '',
              cancelColor: '',
              confirmText: '确定',
              confirmColor: '',
              success: (res) => {
                uni.navigateBack({})
              },
              fail: function (res) {},
              complete: function (res) {},
            })
          } else {
            this.$common.showToast(res?.e)
          }
        }
      },
      //处理定时器
      handleInterval: function () {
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
      //倒计时处理
      countdown: function () {
        const shopGroup = this.shopGroup
        let now = this.serverTime
        for (const i in shopGroup) {
          const itemi = shopGroup[i]
          itemi.deliveryGroup.forEach((items, n) => {
            items.iidListnew.forEach((item, m) => {
              if (item.isinseckill) {
                const endTime = item.seckillnedTime
                const end = +new Date(this.$common.dateFormat(endTime, 'yyyy/MM/dd HH:mm:ss'))
                if (now < end) {
                  item.surTime = shoppingCommon.handleCoutdownTimes(now, end)
                } else {
                  item.isinseckill = false
                  this.intervalStarted = false
                  clearInterval(this.setTimeInterval)
                  this.getdata()
                }
              }
            })
          })
        }
        now += 1000
        this.shopGroup = shopGroup
        this.serverTime = now
        this.$forceUpdate()
      },
      //获取服务器时间
      async getServerTime() {
        const res = await this.$axios({ url: `api/shopping/seckill/getservertime`, data: {} })
        if (res?.d) {
          this.serverTime = +new Date(this.$common.dateFormat(res.d, 'yyyy/MM/dd HH:mm:ss'))
          this.handleInterval()
        }
      },
      //处理商品
      dealShop(resdata) {
        const shopGroup = {}
        const itemList = resdata.ol
        const deliveryInfosForItem = {}
        resdata.ol.forEach((item, i) => {
          if (!shopGroup.hasOwnProperty(item.sid)) {
            shopGroup[item.sid] = {
              sid: item.sid,
              sName: item.sName,
              totalPrice: 0,
              totalBonus: 0,
              totalQua: 0,
              totalDiscountBonus: 0,
              totalBonusAfterDiscount: 0,
              totalDiscountPrice: 0,
              totalPriceAfterDiscount: 0,
              itemGroup: {},
              //此商户所属的商品集合（key：productID）
              deliveryGroup: [],
              //此商户所属的运输方式聚合
              remark: '',
              //留言
              isShowText: true,
            }
          }
          const shop = shopGroup[item.sid]
          if (((item.et & 2) == 2 || item.et == 4) && item.b >= 0) {
            shop.totalBonus += item.qua * parseFloat(item.b)
            shop.totalDiscountBonus += item.qua * parseFloat(item.dbonus)
            shop.totalBonusAfterDiscount += item.qua * parseFloat(item.b2)
          } //商户总金额计算

          if (((item.et & 1) == 1 || item.et == 4) && item.p > 0) {
            shop.totalPrice += item.qua * parseFloat(item.p)
            shop.totalDiscountPrice += item.qua * parseFloat(item.dprice)
            shop.totalPriceAfterDiscount += item.qua * parseFloat(item.p2)
          } //商户总商品数量
          shop.totalQua += item.qua //根据item聚合的sku
          if (!shop.itemGroup.hasOwnProperty(item.iid)) {
            shop.itemGroup[item.iid] = []
          }
          shop.itemGroup[item.iid].push(i)
        })
        //处理配送
        //配送方式
        resdata.fl.forEach((freight, i) => {
          if (freight.sid <= 0) {
            //表示有商品仅支持物流，且用户未选择收货地址，所以此处直接提示用户
            uni.showModal({
              title: '',
              content: '抱歉，有选中商品不支持自提，请先填写收货地址',
              showCancel: false,
              cancelText: '',
              cancelColor: '',
              confirmText: '确定',
              confirmColor: '',
              success: function (res) {},
              fail: function (res) {},
              complete: function (res) {},
            })
            return
          }
          const deliveryItemList = this.getItemListByiidsList(freight.iidList, itemList)
          let isshowsend = false
          deliveryItemList.forEach((item, j) => {
            item.p = this.getPrice({
              value: item.p,
            })
            isshowsend = item.isSBDTime
            item.b = this.getBonus({
              value: item.b,
            })
            item.proNamesNew = item.proNames.indexOf(',') > -1 ? item.proNames.replace(',', ' ; ') : item.proNames
            item.img = this.$common.formatImgUrl(item.img.replace('//i1.mallcoo.cn/', ''), 71 * 2, 67 * 2, 1, 80)
            item.detailurl = `/v/shopping/detail/detail?id=${item.iid}`
          })
          freight.isshowsend = isshowsend
          freight.iidListnew = deliveryItemList //商户配送方式聚合 START
          shopGroup[freight.sid].deliveryGroup.push(freight) //商户配送方式聚合 END
          //配送方式处理 START
          deliveryInfosForItem[freight.deliverKey] = {}
          freight.l.forEach((item, j) => {
            const a = item.tfn + (item.JDSendCheckCode == 0 ? (item.amount == 0 ? '  (免费)' : '  (' + this.$common.numFormat(item.amount, 2) + '元' + ')') : '(--元)')
            item.showname = (item.tf == 0 || this.addrId) && item.JDSendCheckCode == 0 ? a : item.tfn + '(--元)'
            deliveryInfosForItem[freight.deliverKey][item.tf] = item
          })
          let deyindex = this.deliverySelectedArray.find((items) => {
            if (freight.deliverKey == items.deliverKey) {
              return items.seclectindex
            }
          })
          deyindex = !this.$common.isNullOrEmpty(deyindex) ? deyindex : 0
          freight.currentDeliveryMode = {
            deliveryModelCanUse: (freight.l[deyindex].tf <= 0 || this.addrId) && freight.l[deyindex].JDSendCheckCode == 0,
            deliveryModelCannotUseDesc: freight.l[deyindex].JDSendCheckMessage,
            //当前配送方式是否支持
            deliveryModelCannotUseCode: freight.l[deyindex].JDSendCheckCode,
            //配送不支持code
            deliveryModelCannotUseDisplay: freight.l[deyindex].JDSendCheckMessage,
            //当前配送方式是否支持
            deliveryModelNeedAddress: freight.l[deyindex].tf > 0,
          } //配送方式处理 END
        })
        this.setCustomClear(resdata.judge.HasCustomClear)
        this.shopGroup = shopGroup
        this.deliveryInfosForItem = deliveryInfosForItem
        if (this.seckill.isHaveSeckill) {
          this.getServerTime()
        }
        //设置配送方式默认选中及选择事件绑定
        this.setTransportForm()
      },

      //拼接接口所需商品信息
      getDiscountArr() {
        const tempEArr = []
        this.itemList.forEach((item) => {
          //if (!item.isinseckill){
          tempEArr.push({
            ShopID: item.sid,
            PropertyValueIds: item.proIds,
            //要求传proIds替代skuid
            BuyCount: item.qua,
            Price: item.p,
            Points: item.b,
            SumPrice: item.sp,
            RefID: item.seckillid,
          }) //}
        })
        return {
          ExtendIn_Items: tempEArr,
        }
      },
      //优惠核心回调
      discountRefresh(e) {
        const data = e.detail.data
        const type = e.detail.type
        if (type == 0) {
          this.getPromotionPrice(data)
        }
      },
      //实时获取优惠金额
      async getPromotionPrice(data) {
        uni.showLoading({
          title: '加载中',
          mask: true,
          success: function (res) {},
          fail: function (res) {},
          complete: function (res) {},
        })
        const tempE = this.getDiscountArr()
        const result = this.$refs.discountModal.getRightsModelList()
        let Vcodes = []
        result.list.forEach((item) => {
          const tempA = item.RightsID.split(',')
          Vcodes = Vcodes.concat(tempA)
        })
        const res = await this.$axios({
          url: `api/shopping/Order/GetPromotionPriceWithTips?_mid=${this.$store.getters.mid}`,
          data: {
            ExtendIn: JSON.stringify(tempE),
            Vcodes: Vcodes,
            DiscountList: JSON.stringify(result.list),
          },
        })
        uni.hideLoading()
        if (res?.d) {
          const newPromList = []
          let alldiscountPrice = 0 //总的优惠金额
          let alldiscountPoints = 0 //总的优惠积分
          this.promotionTips = !this.$common.isNullOrEmpty(res.d.Tips)
          this.promotionTipContent = res.d.Tips
          this.promList.forEach((item, index) => {
            if (item.PromotionType == 100) {
              //秒杀的单独提出来
              newPromList.push(item)
            }
          })
          res.d.Promotions?.forEach((item, index) => {
            newPromList.push(item)
          })
          newPromList.forEach((item, index) => {
            alldiscountPrice += item.PromotionPrice
            alldiscountPoints += item.PromotionPoints
          })
          let totalPrice = parseFloat(this.totalInfo.p) - parseFloat(alldiscountPrice)
          let totalPoints = this.totalInfo.b - alldiscountPoints
          totalPrice = totalPrice >= 0 ? totalPrice : 0
          alldiscountPrice = totalPrice <= 0 ? parseFloat(this.totalInfo.p) : alldiscountPrice
          alldiscountPrice = this.getPrice({
            value: alldiscountPrice,
          })
          totalPrice = this.getPrice({
            value: parseFloat(this.totalInfo.p) - parseFloat(alldiscountPrice),
          })
          totalPoints = this.totalInfo.b - alldiscountPoints
          this.promList = newPromList
          this.totalInfo.p2 = totalPrice
          this.totalInfo.b2 = totalPoints
          this.totalInfo.totalPrice = this.getPrice({
            value: parseFloat(totalPrice) + parseFloat(this.totalInfo.del_TotalPrice),
          })
          this.alldiscountPrice = alldiscountPrice
        }
      },
      //设置订单金额小计
      setOrderTotalInfo: function () {
        let canSubmit = true
        let totalPrice = 0
        let totalDiscountPrice = 0
        let totalPriceAfterDiscount = 0
        let totalBonus = 0
        let totalDiscountBonus = 0
        let totalBonusAfterDiscount = 0
        let totalQuantity = 0 //总配送金额
        let del_TotalPrice = 0 //总配送积分
        let del_TotalBonus = 0 //秒杀节省的总金额
        let seckillTotalPrice = 0 //console.log(JSON.stringify(this.data.shopGroup))
        for (const i in this.shopGroup) {
          if (!this.shopGroup.hasOwnProperty(i)) {
            continue
          }
          const item = this.shopGroup[i]
          totalBonus += item.totalBonus //小计金额
          //积分兑换
          totalDiscountBonus += item.totalDiscountBonus //优惠金额
          //积分兑换
          totalBonusAfterDiscount += item.totalBonusAfterDiscount //优惠之后的金额
          //金额兑换
          totalPrice += parseFloat(
            this.getPrice({
              value: item.totalPrice,
            })
          )
          totalDiscountPrice += parseFloat(
            this.getPrice({
              value: item.totalDiscountPrice,
            })
          )
          totalPriceAfterDiscount += parseFloat(
            this.getPrice({
              value: item.totalPriceAfterDiscount,
            })
          ) //购买数量
          totalQuantity += item.totalQua
        }
        this.promList.forEach((item, index) => {
          if (item.PromotionType == 100) {
            seckillTotalPrice = item.PromotionPrice
          }
        })
        //处理配送费用
        for (const i in this.deliveryInfosForItem) {
          const tf = this.params.deliveryTypes[i]
          const item = this.deliveryInfosForItem[i]
          if (!this.$common.isNullOrEmpty(tf)) {
            try {
              del_TotalBonus += item[tf].amountToBonus
              del_TotalPrice += item[tf].amount
            } catch (e) {
              canSubmit = canSubmit && false
            }
          } else {
            canSubmit = canSubmit && false
          }
        }
        const allprice = parseFloat(totalPriceAfterDiscount) + parseFloat(del_TotalPrice)
        const alldiscountPrice = this.getPrice({
          value: totalPrice - parseFloat(totalPriceAfterDiscount),
        })
        seckillTotalPrice = this.getPrice({
          value: seckillTotalPrice,
        })
        this.totalInfo = {
          b: this.getBonus({
            value: totalBonus,
          }),
          b2: this.getBonus({
            value: totalBonusAfterDiscount,
          }),
          dbonus: this.getBonus({
            value: totalDiscountBonus,
          }),
          q: parseInt(totalQuantity),
          p: this.getPrice({
            value: totalPrice,
          }),
          p2: this.getPrice({
            value: totalPriceAfterDiscount,
          }),
          dprice: this.getPrice({
            value: totalDiscountPrice,
          }),
          del_TotalPrice: this.getPrice({
            value: del_TotalPrice,
          }),
          del_TotalBonus: this.getBonus({
            value: del_TotalBonus,
          }),
          totalPrice: this.getPrice({
            value: allprice,
          }),
          seckillTotalPrice: this.getPrice({
            value: seckillTotalPrice,
          }),
          alldiscountPrice: this.getPrice({
            value: alldiscountPrice,
          }),
        }
        this.canSubmit = canSubmit
        const showPromotionCoupon = this.getPrice({
          value: this.totalInfo.totalPrice - this.totalInfo.del_TotalPrice,
        })
        this.extraData = {
          MallID: this.$store.getters.mid,
          NeedPayAmount: showPromotionCoupon * 100,
          canUse: this.currentDeliveryMode.deliveryModelCanUse && this.confirmType != 1,
          ExtendFields: JSON.stringify(this.getDiscountArr()),
          mType: 0,
          timetip: new Date().valueOf(),
        }
      },
      //设置配送方式默认选中
      setTransportForm: function () {
        this.rawDeliveryInfosForItem.forEach((deliveryItem, i) => {
          const item = this.getItemByID(deliveryItem.iidList[0])
          let tftype = ''
          let deliverykey = deliveryItem.deliverKey
          if (item.dtl.indexOf(1) != -1 && item.dtl.indexOf(2) != -1) {
            //只显示物流
            deliveryItem.defaultvalue = [0, deliveryItem.l[0].tf]
            tftype = deliveryItem.l[0].tf
          } else if (item.dtl.indexOf(1) == -1) {
            //获取物流中第一个物流方式，并将其作为默认选中
            deliveryItem.defaultvalue = [0, deliveryItem.l[0].tf]
            tftype = deliveryItem.l[0].tf
          } else if (item.dtl.indexOf(2) == -1) {
            //只显示自提
            deliveryItem.defaultvalue = [0, 0]
            tftype = 0
          }
          //选择地址后重新处理物流
          let selectmodeleindex = 0
          this.deliverySelectedArray.forEach((item, index) => {
            if (deliveryItem.deliverKey == item.deliverKey) {
              tftype = item.tftype
              deliverykey = item.deliverKey
              deliveryItem.defaultvalue = [0, tftype]
              selectmodeleindex = item.seclectindex
            }
          })
          if (this.deliveryInfosForItem[deliverykey]) {
            const _deli = this.deliveryInfosForItem[deliverykey][tftype]
            if (!_deli) {
              this.$common.showToast('请选择您的收货地址')
              return
            } //显示人民币
            deliveryItem.deliveryName = _deli.showname
            deliveryItem.seclectindex = selectmodeleindex
            this.currentDeliveryMode.selectmodeleindex = selectmodeleindex
          }
          this.params.deliveryTypes[deliverykey] = tftype
        })
        this.currentDeliveryModelGet() //设置订单金额小计
        this.setOrderTotalInfo()
      },
      //订单提交
      async submitOrder() {
        if (this.submitOrderFlag) {
          this.$common.showToast('请勿重复提交订单')
          return
        }
        const data = {}
        if (!this.canSubmit) {
          this.$common.showToast('请选择配送方式')
          return
        }
        data.addrId = this.addrId || '' //真实姓名
        data.identityName = this.$common.isNullOrEmpty(this.txtIdentityName) ? '' : this.txtIdentityName //身份证号
        data.identityNo = this.$common.isNullOrEmpty(this.txtIdentityNo) ? '' : this.txtIdentityNo //若有商品开启了清关信息填写，则必须要填写真实姓名和身份证号
        if (this.responsdata.judge.HasCustomClear) {
          if (this.$common.isNullOrEmpty(data.identityName)) {
            this.$common.showToast('请填写真实姓名（购买的商品中，需要过海关）') //$("#txtIdentityName").focus;
            return
          }
          if (this.$common.isNullOrEmpty(data.identityNo)) {
            this.$common.showToast('请填写身份证号（购买的商品中，需要过海关）') //$("#txtIdentityNo").focus;
            return
          }
        } //若填写了真实姓名和身份证号，则必须对其格式进行验证
        if (!this.$common.isNullOrEmpty(data.identityName)) {
          //验证真实姓名是否符合要求的格式（2到20位汉字）
          const reg = /^[\u4E00-\u9FA5]{2,20}$/
          if (!reg.test(data.identityName)) {
            this.$common.showToast('您输入的真实姓名不正确，请重新输入') //("#txtIdentityName").focus;
            return
          }
        }
        if (!this.$common.isNullOrEmpty(data.identityNo)) {
          //验证身份证号是否符合要求的格式
          if (!this.$common.checkIDCard(this.txtIdentityNo)) {
            this.$common.showToast('您输入的身份证无效，请重新输入有效证件')
            return
          }
        } //选购的商品
        const buyItems = []
        this.itemList.forEach((ele, i) => {
          let transportFormType = -1
          this.rawDeliveryInfosForItem.map((deliveryItem, index) => {
            if (deliveryItem.iidList.indexOf(ele.iid) > -1) {
              transportFormType = this.params.deliveryTypes[deliveryItem.deliverKey]
            }
          })
          const itempushdata = {
            propertyValueIds: ele.proIds,
            productID: ele.iid,
            qiantity: ele.qua,
            productName: ele.iName,
            clientRemark: this.$common.isNullOrEmpty(this.clientRemark[ele.sid]) ? '' : this.clientRemark[ele.sid], //处理用户选择的配送方式,
            transportFormType: transportFormType,
            backupfield1: ele.backupfield1,
            backupfield2: ele.backupfield2,
            seckillid: ele.seckillid,
            distributerNo: ele.disno,
            daid: ele.daid,
          }
          if (this.confirmType == 1) {
            itempushdata.gaid = this.gaID
            itempushdata.gladderid = this.gLadderID
            itempushdata.gorderid = !this.$common.isNullOrEmpty(this.gOrderID) ? this.gOrderID : 0
          }
          if (!this.$common.isNullOrEmpty(this.distributerNo)) {
            itempushdata.distributerNo = this.distributerNo + ''
            itempushdata.daid = parseInt(this.daid)
          }
          buyItems.push(itempushdata)
        })
        //是否都支持自提
        if (!this.responsdata.judge.isAllSp && this.$common.isNullOrEmpty(data.addrId)) {
          this.$common.showToast('请选择收货地址')
          return
        }
        let isgoon = true
        for (const i in this.shopGroup) {
          const datasend = this.shopGroup[i].deliveryGroup
          for (const j in datasend) {
            const itemdata = datasend[j]
            if (itemdata?.defaultvalue?.length > 1) {
              const type = itemdata.defaultvalue[1]
              const starttime = itemdata.SBDTimeStart
              const endtime = itemdata.SBDTimeEnd
              if (type == 4 && itemdata.isshowsend) {
                if (this.$common.isNullOrEmpty(starttime)) {
                  this.$common.showToast('请选择配送时段')
                  isgoon = false
                  break
                } else {
                  buyItems[j].SBDTimeStart = starttime
                  buyItems[j].SBDTimeEnd = endtime
                }
              }
            }
          }
        }
        if (!isgoon) {
          return
        } //需要用积分抵扣则判断用户积分是否充足
        if (this.totalInfo.b2 > 0 && this.totalInfo.b2 > this.responsdata.judge.UserBonus) {
          this.$common.showToast(this.jifen + '不足（总共需要' + this.jifen + '：' + this.totalInfo.b2 + ',您当前' + this.jifen + '：' + this.responsdata.judge.UserBonus + '）')
          return
        }
        data.itemsStr = JSON.stringify(buyItems)
        data.guid = this.$common.Guid.newGuid().toString() //
        data.type = 0 //区分平台？
        this.submitOrderFlag = true
        //提交 _mid=' + this.$store.getters.mid +
        uni.showLoading({
          title: '提交中',
          mask: true,
          success: function (res) {},
          fail: function (res) {},
          complete: function (res) {},
        })
        if (this.$common.isNullOrEmpty(data.identityName) || data.identityName == 'null' || data.identityName == 'undefined') {
          data.identityName = ''
        }
        if (this.$common.isNullOrEmpty(data.identityNo) || data.identityNo == 'null' || data.identityNo == 'undefined') {
          data.identityNo = ''
        }
        data.shoppingCartIds = this.params.shoppingCartIdsStr
        if (this.$common.isNullOrEmpty(data.shoppingCartIds)) {
          data.shoppingCartIds = ''
        }
        let tempE = ''
        if (this.seckill.isHaveNoSeckill && this.confirmType != 1) {
          const result = this.$refs.discountModal.getRightsModelList()
          tempE = result.list.length > 0 ? JSON.stringify(result.list) : ''
        }
        let urlrootStr = 'api/shopping/order/OrderSubmit'
        if (this.confirmType == 1) {
          urlrootStr = 'api/shopping/Group/GroupSubmit'
        }
        const url = urlrootStr + '?_mid=' + this.$store.getters.mid
        const postData = {
          shoppingCartIds: data.shoppingCartIds,
          dataSource: 11,
          guid: data.guid,
          itemsStr: data.itemsStr,
          addrId: this.addrId,
          identityName: data.identityName,
          identityNo: data.identityNo,
          promotionData: tempE,
        }

        if (!!this.responsdata.config && this.responsdata.config.SupportInvoice) {
          postData.userInvoiceId = this.invoiceData.ID
        }
        const res = await this.$axios({ url, data: postData })

        if (res.m === 1) {
          this.submitOrderFlag = false
          uni.hideLoading()
          this.goPay(res)
        } else {
          uni.hideLoading()
          this.submitOrderFlag = false
          if (res?.m == 3 || res?.m == 800) {
            uni.showToast({
              icon: 'none',
              duration: 1500,
              title: res.e,
              mask: true,
            })
            setTimeout(function () {
              this.$common.goRoutePage({ url: 'v/home/shopping/index', routeType: 'replaceAll' })
            }, 1500)
            return
          }
          this.$common.showToast(res?.e)
        }
      },
      //跳转支付
      goPay(res) {
        //仅积分抵扣（没有支付方式、有积分抵扣、处于已支付状态）
        if (res.d.PayType == 0 && res.d.OrderPayStatus == 2) {
          this.$common.goRoutePage({ url: `/v/shopping/order/payresult?shoppingTradeNo=${res.d.OrderTradeNo}`, routeType: 'replace' })
        } else {
          this.$refs.popPay.accquireOrderInfo(res.d.PayOrderID)
          this.ishowinput = false
          this.orderTradeID = res.d.OrderTradeID
        }
      },
      closepayToast: function () {
        this.ishowinput = true
        this.$common.goRoutePage({ url: `/v/shopping/order/detail?orderTradeId=${this.orderTradeID}&distributerNo=${this.distributerNo}&daid=${this.daid}`, routeType: 'replace' })
      },
      //姓名填写
      nameinput: function (e) {
        var text = e.detail.value
        this.txtIdentityName = text
      },
      //身份证输入
      idinput: function (e) {
        this.txtIdentityNo = e.detail.value
      },
      //清关信息展示及自动填写（如果之前填写过的话）
      async setCustomClear(hasCustomClear) {
        if (!hasCustomClear) {
          return
        }
        const res = await this.$axios({ url: `api/shopping/UserInfo/GetCustomClearanceInfoByUid`, data: {} })
        if (res?.d) {
          this.txtIdentityName = res.d.IdentityName
          this.txtIdentityNo = res.d.IdentityNo
        }
      },
      //留言输入
      clientremark: function (e) {
        const text = e.detail.value
        const sid = e.currentTarget.dataset.id
        const textdata = this.clientRemark
        textdata[sid] = text
        const newshopGroup = this.shopGroup
        newshopGroup[sid].remark = text
        newshopGroup[sid].isShowText = true
        newshopGroup[sid].onFocus = false
        this.clientRemark = textdata
        this.onFocus = false
        this.shopGroup = newshopGroup
      },
      //打开配送方式
      checkmail: function (e) {
        const tfdata = e.currentTarget.dataset.tftype
        tfdata.l.forEach((deli, index) => {
          if (deli.tf != 0) {
            deli.amount = this.$common.numFormat(deli.amount, 2)
          }
        })
        this.modearray = e.currentTarget.dataset.tftype
        this.shopItemIndex = e.currentTarget.dataset.shopitemindex
        this.showmail = true //placeholderval: '',
      },
      //配送时间
      sendtime(e) {
        this.choosetimedata = e.currentTarget.dataset.tftype
        this.choosetimeindex = e.currentTarget.dataset.shopitemindex
        this.pr_isShow = true
        this.pr_bottom = '0'
        this.ishowinput = false
      },

      closepal() {
        this.pr_isShow = false
        this.pr_bottom = '-100%'
        setTimeout(() => {
          this.ishowinput = true
        }, 100)
      },
      chosedate(e) {
        this.indexNum = e != undefined ? e.currentTarget.dataset.index : this.indexNum
      },
      //选择具体时间 上午下午
      rightselected(e) {
        this.indexNumright = e != undefined ? e.currentTarget.dataset.index : this.indexNumright
      },
      makesureTime() {
        const secletcindex = this.choosetimeindex
        const sbdtimestart = this.leftlist[this.indexNum].needdate + ' ' + this.rigthlist[this.indexNumright].neednamestart
        const sbdtimeend = this.leftlist[this.indexNum].needdate + ' ' + this.rigthlist[this.indexNumright].neednameend
        const showtime = this.leftlist[this.indexNum].needdate + ' ' + this.leftlist[this.indexNum].week + ' ' + this.rigthlist[this.indexNumright].showname
        for (const i in this.shopGroup) {
          const item = this.shopGroup[i]
          if (item.sid == this.choosetimedata.sid) {
            item.deliveryGroup[secletcindex].SBDTimeStart = sbdtimestart
            item.deliveryGroup[secletcindex].SBDTimeEnd = sbdtimeend
            item.deliveryGroup[secletcindex].showtime = showtime
          }
        }
        this.closepal()
      },
      //关闭
      hidemail() {
        this.showmail = false
        this.placeholderval = '选填，填写内容需与商家协商并确认'
      },
      //阻止冒泡
      catchtapfuc() {},
      //选择配送方式
      selectmode(e) {
        const selectdata = e.currentTarget.dataset.secletcdata
        const selectmodeleindex = e.currentTarget.dataset.secletcindex
        const tftype = selectdata.l[selectmodeleindex].tf
        const secletcindex = this.shopItemIndex
        const deliverykey = selectdata.deliverKey
        const shopid = selectdata.sid
        this.params.deliveryTypes[deliverykey] = tftype
        if (this.deliveryInfosForItem[deliverykey]) {
          var _deli = this.deliveryInfosForItem[deliverykey][tftype]
          if (!_deli) {
            this.$common.showToast('请选择您的收货地址')
            return
          }
          for (const i in this.shopGroup) {
            const item = this.shopGroup[i]
            if (item.sid == shopid) {
              item.deliveryGroup[secletcindex].deliveryName = _deli.showname
              item.deliveryGroup[secletcindex].defaultvalue = [0, tftype]
              item.deliveryGroup[secletcindex].seclectindex = selectmodeleindex
              item.deliveryGroup[secletcindex].currentDeliveryMode = {
                deliveryModelCanUse: (_deli.tf <= 0 || this.addrId) && _deli.JDSendCheckCode == 0,
                deliveryModelCannotUseDesc: _deli.JDSendCheckMessage,
                deliveryModelCannotUseCode: _deli.JDSendCheckCode,
                deliveryModelCannotUseDisplay: _deli.JDSendCheckMessage,
                //当前配送方式是否支持
                deliveryModelNeedAddress: _deli.tf > 0,
              }
            }
          }
        }

        this.currentDeliveryModelGet()

        this.showmail = false
        this.placeholderval = '选填，填写内容需与商家协商并确认'
        this.selectmodeleindex = selectmodeleindex
        const promList = this.promListTemp
        this.promList = promList //设置订单金额小计
        this.setOrderTotalInfo()
        const listde = this.deliverySelectedArray
        if (listde.length > 0) {
          listde.forEach((item) => {
            if (item.deliverKey != selectdata.deliverKey) {
              this.deliverySelectedArray.push({
                shopid: shopid,
                tftype: tftype,
                deliverKey: selectdata.deliverKey,
                seclectindex: selectmodeleindex,
              })
            } else {
              if (item.tftype != tftype) {
                item.tftype = tftype
              }
            }
          })
        } else {
          this.deliverySelectedArray.push({
            shopid: shopid,
            tftype: tftype,
            deliverKey: selectdata.deliverKey,
            seclectindex: selectmodeleindex,
          })
        }
      },
      //判断全局商品是否可以购买，是否需要地址
      currentDeliveryModelGet() {
        let isAllStorePickup = true
        let deliveryModelCanUse = true
        for (const item in this.rawDeliveryInfosForItem) {
          if (this.rawDeliveryInfosForItem[item].currentDeliveryMode && !this.rawDeliveryInfosForItem[item].currentDeliveryMode.deliveryModelCanUse) {
            deliveryModelCanUse = false
          }
          if (this.rawDeliveryInfosForItem[item].currentDeliveryMode && this.rawDeliveryInfosForItem[item].currentDeliveryMode.deliveryModelNeedAddress) {
            isAllStorePickup = false
          }
        }
        this.currentDeliveryMode = {
          deliveryModelCanUse: deliveryModelCanUse,
          isAllStorePickup: isAllStorePickup,
        }
      },
      //根据商品ID获取对应的商品实体
      //itemID：商品ID
      getItemByID(itemID) {
        let item
        const itemList = this.itemList
        for (let itemIndex = 0; itemIndex < itemList.length; itemIndex++) {
          if (this.itemList[itemIndex].iid == itemID) {
            item = this.itemList[itemIndex]
            break
          }
        }
        return item
      },
      //根据商品ID数组获取对应的商品实体数组
      //iidList：商品ID数组
      getItemListByiidsList(iidList, itemList) {
        const d_itemList = []
        if (!iidList || iidList.length == 0) {
          return d_itemList
        }
        for (let i = 0; i < iidList.length; i++) {
          for (let j = 0; j < itemList.length; j++) {
            if (itemList[j].iid == iidList[i]) {
              d_itemList.push(itemList[j])
            }
          }
        }
        return d_itemList
      },

      //获取对应价格
      //price：价格
      //et：商品计费类别
      getPrice(data) {
        let _price = 0
        if (!data.et || (data.et & 1) == 1 || data.et == 4) {
          _price = this.$common.numFormat(data.value, 2)
        }
        return _price
      },
      //获取对应积分
      //bonus：积分
      //et：商品计费类别
      getBonus(data) {
        let _bonus = 0
        if (!data.et || (data.et & 2) == 2 || data.et == 4) {
          _bonus = this.$common.numFormat(data.value, 0)
        }
        return _bonus
      },
      //错误码提示内容
      transportError: function (e) {
        const shopitemindex = e.currentTarget.dataset.shopitemindex
        const mallidx = e.currentTarget.dataset.mallidx
        const currentDeliveryMode = this.shopGroup[mallidx].deliveryGroup[shopitemindex].currentDeliveryMode
        currentDeliveryMode.deliveryModelCannotUseDisplay = currentDeliveryMode.deliveryModelCannotUseDesc + '(' + currentDeliveryMode.deliveryModelCannotUseCode + ')'
      },
      showErrorCode(e) {
        this.tapData.push(new Date())
        if (this.tapData.length >= 5) {
          this.tapData.splice(0, this.tapData.length - 5) //计算第一条数据的时间
          if (new Date() - this.tapData[0] < 5000) {
            this.tapData = []
            this.transportError(e)
          }
        }
      },
      //获取展示在C端页面的型号描述
      getProNames(propertyValueNames) {
        let proNames = ''
        if (this.$common.isNullOrEmpty(propertyValueNames) || propertyValueNames == '-1') {
          return proNames
        }
        const proNameArray = propertyValueNames.split(',')
        for (let k = 0; k < proNameArray.length; k++) {
          proNames += '"' + proNameArray[k] + '" '
        }
        return proNames
      },
    },
  }
</script>
<style lang="scss" scoped>
  @import '../asset/public';
  .confirm {
    padding-bottom: calc(170rpx + var(--safe-bottom));
    .confirm-head {
      background: #fff;
      margin: 0 24rpx 20rpx 24rpx;
      padding: 20rpx 20rpx 0;
      border-radius: 16rpx;
      .waitinput {
        font-size: 32rpx;
        display: flex;
        align-items: center;
        justify-content: space-between;
        padding-top: 15rpx;
        line-height: 44rpx;
        image {
          width: 44rpx;
          height: 44rpx;
          margin-right: 16rpx;
        }
        .arrow-r {
          width: 16rpx;
          height: 16rpx;
          float: right;
        }
      }
      .user {
        color: #000;
        font-size: 32rpx;
        line-height: 50rpx;
        margin-bottom: 6rpx;
        font-weight: bold;
        .name {
          min-width: 120rpx;
        }
        text {
          margin-left: 20rpx;
        }
      }
      .address {
        color: #666;
        font-size: 28rpx;
        line-height: 36rpx;
        display: flex;
        text {
          flex: 1;
        }
        .righticon {
          position: relative;
          margin-right: 20rpx;
          margin-top: 6rpx;
          &::before {
            content: '';
            display: block;
            width: 16rpx;
            height: 16rpx;
            border-top: 2rpx solid #999;
            border-right: 2rpx solid #999;
            transform: rotate(45deg);
          }
        }
      }
      .headborder {
        width: 682rpx;
        margin-left: -10rpx;
        margin-top: 26rpx;
        .item {
          width: 20rpx;
          height: 6rpx;
          background: #ffb5b5;
          transform: skewX(-45deg);
          margin-right: 15rpx;
          &:nth-of-type(odd) {
            background: #97cdff;
          }
          &:last-of-type {
            margin-right: 0;
          }
        }
      }
    }
    .mallList {
      margin: 0 24rpx;
      .mallItem {
        padding: 0 20rpx;
        background: #fff;
        margin-bottom: 20rpx;
        border-radius: 16rpx;
        .mall-name {
          line-height: 70rpx;
          font-size: 28rpx;
          color: #444;
          font-weight: bold;
          icon {
            color: #ddd;
            margin-right: 10rpx;
            font-size: 32rpx;
          }
        }
        .item-list {
          padding: 24rpx 24rpx 1rpx;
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
              border-radius: 16rpx;
              image {
                width: 120rpx;
                height: 120rpx;
                background: $bg-gray-color;
                border-radius: 8rpx;
                margin: 0 auto;
              }
            }
            .right {
              width: 494rpx;
              padding-left: 32rpx;
              .name {
                overflow: hidden;
                white-space: nowrap;
                text-overflow: ellipsis;
                color: #444;
                font-size: 28rpx;
                margin-bottom: 16rpx;
              }
              .info {
                color: #999;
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
                .right-sum {
                  overflow: hidden;
                  white-space: nowrap;
                  text-overflow: ellipsis;
                  font-size: 34rpx;
                  color: $theme-color;
                  font-weight: bold;
                  .oldprice {
                    text-decoration: line-through;
                    color: #999;
                    margin-left: 8rpx;
                    font-size: 24rpx;
                  }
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
        .shiping-mode {
          padding: 40rpx 10rpx;
          font-size: 28rpx;
          border-top: 1rpx $border-gray-color solid;
          &:nth-of-type(2) {
            margin-top: 40rpx;
          }
          .type {
            flex: 1;
          }
          .righticon {
            position: relative;
            &::before {
              content: '';
              display: block;
              width: 14rpx;
              height: 14rpx;
              border-top: 2rpx solid #999;
              border-right: 2rpx solid #999;
              transform: rotate(45deg);
            }
          }
        }
        .shiping-tip {
          background: rgba(247, 106, 73, 0.12);
          border-radius: 8px;
          padding: 12rpx 16rpx;
          font-size: 24rpx;
          color: #f76a49;
          line-height: 32rpx;
          margin: -28rpx 0 24rpx;
        }
        .mall-message {
          padding: 40rpx 10rpx 40rpx;
          display: flex;
          font-size: 28rpx;
          .tit {
            white-space: nowrap;
          }
          .tremark {
            flex: 1;
            margin-left: 40rpx;
            word-break: break-all;
            width: 100%;
          }
          .place-holder {
            color: $gray-200;
          }
        }
      }
    }
    .all-money {
      padding: 32rpx 24rpx;
      background: #fff;
      font-size: 28rpx;
      color: #444;
      line-height: 60rpx;
      border-radius: 16rpx;
      margin: 0 24rpx;
      .tit {
        flex: 1;
      }
      .freight {
        .val {
          color: $theme-color;
          font-weight: bold;
        }
      }
    }
    .discountmargin {
      margin: 32rpx 24rpx;
    }
    .invocie {
      padding: 32rpx 24rpx;
      background: #fff;
      font-size: 28rpx;
      color: #444;
      line-height: 44rpx;
      border-radius: 16rpx;
      margin: 32rpx 24rpx;
      display: flex;
      justify-content: space-between;
      .left {
        font-size: 28rpx;
        color: #444444;
        letter-spacing: 0;
        line-height: 28rpx;
      }
      .right {
        font-size: 28rpx;
        color: #999999;
        letter-spacing: 0;
        text-align: right;
        line-height: 28rpx;
        display: flex;
        align-items: center;
        .arrow-r {
          border: #ddd solid;
          border-width: 2rpx 2rpx 0 0;
          margin-right: 10rpx;
          width: 16rpx;
          height: 16rpx;
        }
      }
    }
    .customClear {
      .tit {
        line-height: 70rpx;
        font-size: 28rpx;
        color: #444;
        font-weight: bold;
        padding: 0 24rpx;
      }
      .detailinfo {
        .infoitem {
          height: 70rpx;
          line-height: 70rpx;
          font-size: 28rpx;
          padding: 10rpx 24rpx;
          background: #fff;
          border-bottom: 1rpx solid $border-gray-color;
          input {
            flex: 1;
            text-align: right;
          }
          .placeholderclass {
            color: $gray-200;
          }
        }
      }
    }
  }

  .tipsbox {
    display: flex;
    flex-direction: column;
    bottom: calc(110rpx + var(--safe-bottom));
    position: fixed;
    align-content: space-between;
    width: 100%;
    .tipsitem {
      display: flex;
      flex-direction: row;
      justify-content: center;
      align-items: center;
      background-color: #fff7d6;
      padding: 15rpx;
      margin-right: 30rpx;
      margin-left: 30rpx;
      border-radius: 16rpx;
      justify-content: space-between;
      margin-bottom: 10rpx;

      .tipstwocontainer {
        display: flex;
        flex-direction: row;
        justify-content: space-between;
        width: 95%;
        .tipsimage {
          background-image: url('https://i1.mallcoo.cn/sp_mall/68l8r692-8b97-4c39-9bde-6958867f5faf.png');
          background-size: cover;
          width: 28rpx;
          height: 28rpx;
        }
        .tipsname {
          color: #c8924b;
          font-size: 24rpx;
          letter-spacing: 0;
          line-height: 32rpx;
          width: 95%;
        }
      }
      .btntips {
        width: 50rpx;
        height: 50rpx;
        align-items: center;
        display: flex;
        padding-left: 10rpx;

        .tipsclose {
          background-image: url('https://i1.mallcoo.cn/sp_mall/67ldsf8a-0053-49f4-b3b7-b6e0c138a6f1.png');
          background-size: cover;
          width: 28rpx;
          height: 28rpx;
        }
      }
      .tipscontent {
        text-align: center;
        color: #c8924b;
        font-size: 24rpx;
        width: 100%;
      }
    }
  }

  .foot_btn {
    width: 100%;
    position: fixed;
    bottom: 0;
    background-color: $white;
    padding: 16rpx 32rpx;
    padding-bottom: calc(16rpx + var(--safe-bottom));
    display: flex;
    align-items: center;
    flex-wrap: wrap;
    &::before {
      display: block;
      content: '';
      flex: 1;
    }
    .name {
      margin-right: 20rpx;
      font-size: 22rpx;
      color: #999;
      display: block;
      text {
        font-size: 36rpx;
        color: $theme-color;
      }
    }
    .freecost {
      border: 1px solid rgba(247, 106, 73, 0.5);
      color: #f76a49;
      border-radius: 8rpx;
      font-weight: bold;
      text-align: center;
      padding: 2rpx 5rpx;
      display: block;
      font-size: 20rpx;
      width: auto;
      margin: 4rpx 20rpx 0 0;
    }
    button {
      width: 224rpx;
      line-height: 80rpx;
      background-image: $btn-bg;
      border-radius: 88rpx;
      color: $white;
      flex: inherit;

      &.disabled {
        background-image: linear-gradient(0, $gray-100 0%, $gray-100 100%);
      }
    }
  }

  .choicemail {
    position: fixed;
    top: 0;
    left: 0;
    z-index: 99;
    width: 100%;
    height: 100%;
    background: rgba(0, 0, 0, 0.6);
    .main {
      width: 100%;
      position: absolute;
      left: 0;
      bottom: -100%;
      padding: 32rpx;
      background: #ffffff;
      border-radius: 24rpx 24rpx 0 0;
      animation: movetop 0.5s forwards;
      .title {
        text-align: center;
        font-size: 32rpx;
        color: #444;
        margin-bottom: 20rpx;
      }
      .list {
        .item {
          border-top: 1rpx solid $bg-gray-color;
          padding: 20rpx 0;
          min-height: 88rpx;
          display: flex;
          justify-content: space-between;
          align-items: center;
          .item-name {
            flex: 1;
            font-size: 32rpx;
            color: #444;
          }
          .uiconfont {
            font-size: 30rpx;
            color: $theme-color;
          }
        }
      }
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

  .iospage {
    .mallList {
      .mallItem {
        .mall-message {
          border-bottom: 1rpx #eee solid;
          textarea {
            position: relative;
            top: -16rpx;
            margin-bottom: -16rpx;
          }
        }
      }
    }
  }

  //配送时间
  .mask {
    position: fixed;
    top: 0;
    left: 0;
    width: 100%;
    height: 100%;
    z-index: 99;
    background: rgba(0, 0, 0, 0.5);
  }
  .dis_none {
    display: none;
  }
  .dis_block {
    display: block;
  }
  .poppay_panel {
    transition: bottom 0.5s ease;
    height: calc(920rpx + var(--safe-bottom));
    border-radius: 30rpx 30rpx 0 0;
    background-color: $block-bg-white;
    position: fixed;
    bottom: -100%;
    left: 0;
    right: 0;
    z-index: 100;
    padding-bottom: var(--safe-bottom);

    .tit {
      text-align: center;
      font-size: $h3-font-size;
      line-height: 32rpx;
      color: $gray-500;
      position: relative;
      padding: 30rpx 0;
    }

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
    .tcon {
      display: flex;
      .ldate {
        background: #f8f8f8;
        overflow-y: scroll;
        .bar {
          padding: 34rpx 33rpx;
          font-size: 28rpx;
          color: #666;
          &.cur {
            background: #fff;
            color: $theme-color;
            font-weight: bold;
          }
        }
      }
      .rtime {
        flex: 1;
        .bar {
          padding: 34rpx 40rpx;
          font-size: 30rpx;
          .iconduihao {
            display: none;
            margin-left: 24rpx;
          }
          &.cur {
            color: $theme-color;
            font-weight: bold;
            .iconduihao {
              display: inline-block;
            }
          }
        }
      }
    }
    .sbtn {
      position: absolute;
      bottom: 0;
      width: 100%;
      padding: 16rpx 32rpx;
    }
  }
  .couponlist {
    margin: 24rpx 24rpx 0;
    border-radius: 16rpx;
    overflow: hidden;
    .tit {
      background: #fbfbfb;
      border-radius: 16rpx 16rpx 0 0;
      padding: 26rpx 24rpx;
      font-size: 28rpx;
      color: #999;
    }
    .inner {
      padding: 0 32rpx;
      background: #fff;
      .item {
        padding: 34rpx 0;
        display: flex;
        align-items: center;
        &:not(:last-child) {
          border-bottom: 1rpx $border-gray-color solid;
        }
        .ftit {
          font-size: 32rpx;
        }
        .settit {
          color: $theme-color;
          margin-top: 16rpx;
          font-size: 28rpx;
        }
        .checkBtn {
          width: 40rpx;
          height: 40rpx;
          border-radius: 100%;
          border: 1rpx #ccc solid;
          &.checked {
            background: $theme-color;
            border: 0;
            &:after {
              display: inline-block;
              content: '\e604';
              font-family: 'iconfont';
              color: #fff;
              margin: 8rpx 0 0 8rpx;
            }
          }
        }
      }
    }
  }
  .striketip {
    display: flex;
    align-items: center;
    padding-bottom: 15rpx;
    position: relative;
    z-index: 2;
    .tag {
      display: inline-block;
      border-radius: 4rpx;
      color: #f76a49;
      text-align: center;
      padding: 0 5rpx;
      margin-right: 16rpx;
      position: relative;
      display: flex;
      align-items: center;
      line-height: normal;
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
  .invoice {
    background: #f5f5f5;
    padding: 32rpx 0;
    .tit {
      font-size: 32rpx;
      color: #444;
      letter-spacing: 0;
      text-align: center;
      line-height: 32rpx;
    }
    .infor {
      background: #fff7d6;
      font-size: 24rpx;
      color: #c8924b;
      letter-spacing: 0;
      line-height: 32rpx;
      margin-top: 32rpx;
      padding: 16rpx;
    }
    .content-box {
      background: #fff;
      border-radius: 16rpx;
      margin: 24rpx;
      padding: 24rpx;
      .switchbtn {
        display: flex;
        padding: 24rpx 0;
        align-items: center;
        .title {
          font-size: 32rpx;
          color: #444;
          letter-spacing: 0;
          line-height: 32rpx;
        }
        .op {
          opacity: 0.3;
        }

        .switch {
          margin-left: 20rpx;
        }
      }
      .subtitle {
        padding: 24rpx 24rpx 0 24prx;
        font-size: 22rpx;
        color: #999;
        letter-spacing: 0;
        line-height: 30rpx;
        margin-bottom: 16rpx;
      }
      .mid-box {
        padding: 32rpx 0;
        border-top: 2rpx solid rgba(68, 68, 68, 0.08);
        .midtit {
          font-size: 26rpx;
          color: #444;
          letter-spacing: 0;
          line-height: 26rpx;
          display: flex;
          padding: 32rpx 0;
          .midproduct {
            margin-left: 32rpx;
            background: #ffefd4;
            border-radius: 4px;
            font-size: 22rpx;
            color: $theme-color;
            letter-spacing: 0;
            line-height: 32rpx;
            width: 108rpx;
            height: 32rpx;
            text-align: center;
          }
        }
      }
      .third {
        display: flex;
        justify-content: space-between;
        margin-top: 24rpx;
        .thirdtit {
          font-size: 26rpx;
          color: #444;
          letter-spacing: 0;
          line-height: 26rpx;
          font-weight: bold;
        }
        .right {
          font-size: 24rpx;
          color: #444;
          letter-spacing: 0;
          line-height: 24rpx;
          .img {
            width: 30rpx;
            height: 30rpx;
            margin-right: 10rpx;
          }
        }
      }
      .item {
        padding: 24rpx 0;
        display: flex;
        align-items: center;
        font-size: 32rpx;
        position: relative;
        &.item1 {
          align-items: flex-start;
        }
        .arrow-r {
          position: relative;
          top: 15rpx;
          right: 5rpx;
          width: 16rpx;
          height: 16rpx;
          transform: rotate(45deg) translate(0, -50%);
        }
        label {
          margin-right: 40rpx;
          width: 128rpx;
          vertical-align: middle;
          font-size: 24rpx;
          color: #444;
          letter-spacing: 0;
          line-height: 24rpx;
          white-space: nowrap;
        }
        input {
          font-weight: bold;
          flex: 1;
        }
        .place-holder {
          font-size: 24rpx;
          color: $gray-200;
          letter-spacing: 0;
          line-height: 24rpx;
        }
        .place-holder--red {
          color: #f76a49;
        }
        .inputclass {
          font-size: 24rpx;
          color: #444;
          letter-spacing: 0;
          line-height: 24rpx;
          font-weight: bold;
        }
        .addresstext {
          font-size: 24rpx;
          color: #444;
          letter-spacing: 0;
          line-height: 24rpx;
          font-weight: bold;
          overflow: hidden;
          white-space: nowrap;
          text-overflow: ellipsis;
        }
        .editfull {
          color: #444;
          font-weight: bold;
          padding: 10rpx 0;
          display: flex;
          margin-top: 12rpx;
          font-size: 24rpx;
          overflow: hidden;
          white-space: nowrap;
          text-overflow: ellipsis;
        }
      }
    }

    .btn-box {
      border-radius: 44px;
      width: 95%;
      height: 80rpx;
      background-image: $btn-bg;
      font-size: 32rpx;
      color: #ffffff;
      letter-spacing: 0;
      text-align: center;
      line-height: 80rpx;
      position: fixed;
      bottom: 0;
      left: 0;
      margin: 12px;
      padding-bottom: var(--safe-bottom);
      &.btn-gray {
        background: $gray-100;
      }
    }
  }
</style>
