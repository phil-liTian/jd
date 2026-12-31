<template>
  <view>
    <mc-head title="团购详情"></mc-head>
    <view class="groupdetail" :style="wrapStyle">
      <view class="toppic">
        <image class="toppic-banner" :src="detailData.Tuan.BigImage" mode="widthFix" style="width: 100%"></image>
        <view v-if="detailTuanTime.dateNow < detailTuanTime.end || updateStatusData < tuanEndTime" :class="'tag3 ' + detailTuanTime.lastTimeClass + ' lasttime ' + detailTuanTime.lastTimeClass2">
          <template v-if="detailTuanTime.day == 0">
            <template v-if="detailTuanTime.type2 == 3">
              <view :class="'infor-time ' + (detailTuanTime.type == 1 ? '' : 'going')">
                <view class="tit">{{ detailTuanTime.lastTimeClassStr }}</view>
                <view v-if="detailTuanTime.leftTme.hour != null" class="time">
                  <text id="h">{{ detailTuanTime.leftTme.hour }}</text> : <text id="m">{{ detailTuanTime.leftTme.minute }}</text> :
                  <text id="s">{{ detailTuanTime.leftTme.second }}</text>
                </view>
              </view>
            </template>
            <template v-else>
              <view class="fc_default font14 time" v-if="detailTuanTime.leftTme.hour != null">
                <view class="tit">{{ detailTuanTime.lastTimeClassStr }}</view>
                <view class="time">
                  <text id="h">{{ detailTuanTime.leftTme.hour }}</text> : <text id="m">{{ detailTuanTime.leftTme.minute }}</text> :
                  <text id="s">{{ detailTuanTime.leftTme.second }}</text>
                </view>
              </view>
            </template>
          </template>
          <!-- 距离团购大于一天 -->
          <template v-else>
            <view v-if="detailTuanTime.type2 == 3" :class="'infor-time ' + (detailTuanTime.type == 1 ? '' : 'end')">
              <template v-if="detailTuanTime.type == 1">
                <view class="tit">开抢剩余时间</view>
                <view class="time">
                  <text class="font14">{{ detailTuanTime.day }}</text> 天
                </view>
              </template>
              <template v-else>
                <view class="tit">距离结束时间</view>
                <view class="time">
                  <text class="font14">{{ detailTuanTime.day }}</text> 天
                </view>
              </template>
            </view>
            <template v-else>
              <template v-if="detailTuanTime.type == 1">
                <view class="tit">距开始时间</view>
                <view class="time">
                  <text class="font14">{{ detailTuanTime.day }}</text> 天
                </view>
              </template>
              <template v-else>
                <view class="tit">距离结束时间</view>
                <view class="time">
                  <text class="font14">{{ detailTuanTime.day }}</text> 天
                </view>
              </template>
            </template>
          </template>
        </view>
        <view v-else></view>
        <view v-if="detailData.Tuan.Remarks != null && detailData.Tuan.Remarks.length > 0" class="labeltags">
          <text v-for="(item, index) in detailData.Tuan.Remarks" :key="index" class="tag" :style="'color:' + item.Color + ';'">{{ item.Text }}</text>
        </view>
        <!-- <template wx:if="{{detailData.ServerTime >= detailData.Tuan.EndTime}}">
      <image class="groupstate" src='https://i1.mallcoo.cn/sp_mall/60g5y86d-f5b1-4a71-a7a3-af5bf666490a.png'></image>
    </template>
    <template wx:elif="{{detailData.Tuan.Stock <= 0}}">
      <image class="groupstate" src='https://i1.mallcoo.cn/sp_mall/64g7yf39-3c87-4712-be05-5964830e7725.png'></image>
    </template> -->
        <!-- 拼团失败是groupstate1 -->
      </view>
      <view class="groupinfor">
        <view class="gtit dis_flex">
          <view class="box_flex">
            <view class="name font18">{{ detailData.Tuan.Name }}</view>
            <view class="Spike-state">
              <template v-if="detailData.Tuan.ActivityInfo && detailData.Tuan.ActivityInfo.activityDetails.length > 0">
                <view class="limitags" v-for="(item, index) in detailData.Tuan.ActivityInfo.activityDetails" :key="index">{{ item.ActivityTagName }}</view>
              </template>
              <template v-if="statusRemarks.length > 0">
                <text class="fc_default" v-for="(item, index) in statusRemarks" :key="index">{{ item }}</text>
              </template>
            </view>
          </view>
          <mc-share :isShow="beginShare" @closeCB="closepal" btntype="2" :shareDataGlobal="shareData">
            <view hover-class="none" class="sharebar">
              <view class="uiconfont uicon-share"></view>
              <text>分享</text>
            </view>
          </mc-share>
        </view>
      </view>
      <!--浮层-->
      <view :class="'floatbar ' + (isfloatShow ? 'dis_flex' : 'dis_none')" @tap="showActivitys">该商品正在参与商场活动，点击查看详情<text class="closebtn" @tap.stop="closefloat">×</text></view>
      <!-- 拼单 -->
      <view class="fighting" v-if="groupOrder.GroupOrders.length > 0">
        <view class="tit">
          {{ groupOrder.TotalOfferedNumber }}人正在拼单，可直接参与
          <view class="fr f_color999" @click="checkMore" v-if="groupOrder.GroupOrders.length > 2">
            查看更多
            <view class="arrow-r"></view>
          </view>
        </view>
        <view class="con">
          <template v-if="groupOrder.GroupOrders.length <= 2">
            <template v-for="(item, idx) in groupOrder.GroupOrders">
              <view class="item" :key="idx" :data-gid="item.ID" :data-offered="item.IsOffered" @tap="getGroupOrder">
                <view class="lattend dis_flex">
                  <view class="box_flex">
                    <view class="flord">
                      <view class="tag">拼主</view>
                      <image :src="item.LeaderAvatar"></image>
                    </view>
                    <view class="faudience">
                      <view class="tag" v-if="item.IsOffered && !item.IsMaster">已参与</view>
                      <view class="imgs">
                        <template v-if="item.GroupMemberInfos">
                          <template v-for="(item, index) in item.GroupMemberInfos">
                            <image :key="index" v-if="index < 4" :src="item.Avatar"></image>
                          </template>
                        </template>
                        <image v-if="item.OfferedNumber < item.GroupPeopleNumber && item.OfferedNumber < 4" src="https://i1.mallcoo.cn/sp_mall/6ed71bc7-ada1-44cc-8222-e830fb1a634f.png"></image>
                      </view>
                    </view>
                  </view>
                  <view class="lastscore">
                    <view
                      >还差
                      <text class="fc_default">{{ item.GroupPeopleNumber - item.OfferedNumber }}人</text>
                      拼成
                    </view>
                    <view class="lasttime" v-if="item.lastTime">{{ item.lastTime }}</view>
                  </view>
                  <view :class="item.IsOffered ? 'invitebtn' : 'gofightbtn'">{{ item.IsOffered ? '邀请好友' : '去拼单' }}</view>
                </view>
              </view>
            </template>
          </template>
          <template v-else>
            <swiper :indicator-dots="false" :autoplay="groupOrders.length > 2" :interval="intervalTime" duration="2000" vertical="true" circular="true" :display-multiple-items="multiple" class="pswiper">
              <swiper-item :key="idx" v-for="(item, idx) in groupOrders" class="Item">
                <view class="item" :data-gid="item.ID" :data-offered="item.IsOffered" @click="getGroupOrder">
                  <view class="lattend dis_flex">
                    <view class="box_flex">
                      <view class="flord">
                        <view class="tag">拼主</view>
                        <image :src="item.LeaderAvatar"></image>
                      </view>
                      <view class="faudience">
                        <view class="tag" v-if="item.IsOffered && !item.IsMaster">已参与</view>
                        <view class="imgs">
                          <template v-if="item.GroupMemberInfos">
                            <template v-for="(item, index) in item.GroupMemberInfos">
                              <image v-if="index < 4" :key="index" :src="item.Avatar"></image>
                            </template>
                          </template>
                          <image v-if="item.OfferedNumber < item.GroupPeopleNumber && item.OfferedNumber < 4" src="https://i1.mallcoo.cn/sp_mall/6ed71bc7-ada1-44cc-8222-e830fb1a634f.png"></image>
                        </view>
                      </view>
                    </view>
                    <view class="lastscore">
                      <view
                        >还差
                        <text class="fc_default">{{ item.GroupPeopleNumber - item.OfferedNumber }}人</text>
                        拼成
                      </view>
                      <view class="lasttime" v-if="item.lastTime">{{ item.lastTime }}</view>
                    </view>
                    <view :class="item.IsOffered ? 'invitebtn' : 'gofightbtn'">{{ item.IsOffered ? '邀请好友' : '去拼单' }}</view>
                  </view>
                </view>
              </swiper-item>
            </swiper>
          </template>
        </view>
      </view>
      <!-- 会员专享 -->
      <view class="sp-grp mart10 clearfixed" v-if="(detailData.Tuan.CardTypes && detailData.Tuan.CardTypes.length > 0) || detailData.Tuan.PaidMembersOnly" @click="memberLimit">
        <view class="refsuc clearfixed">会员专享</view>
      </view>
      <!-- 团购物品 -->
      <view class="groupwords mart10">
        <view class="tit font16">团购物品</view>
        <mc-quan ref="mcquan" :customQuanData="customQuanData"></mc-quan>
      </view>
      <!-- 购买须知 -->
      <view class="groupwords">
        <view class="tit font16">购买须知</view>
        <view class="xheditorReset">
          <mc-richtext :text="detailData.Tuan.Readme"></mc-richtext>
        </view>
      </view>
      <!-- 团购说明 -->
      <view class="groupwords">
        <view v-if="detailData.Tuan.Type == 3" class="tit font16">秒杀详情</view>
        <view v-else class="tit font16">团购说明</view>
        <view class="xheditorReset">
          <mc-richtext :text="detailData.Tuan.Detail"></mc-richtext>
        </view>
      </view>
      <!-- 退款说明 -->
      <view v-if="detailData.DisplayRefund" class="sp-grp mart10" @click="showRefuse">
        <view class="refsuc clearfixed">退款说明</view>
      </view>
    </view>
    <view class="flm-footers">
      <view class="linner">
        <view class="box_flex">
          <view class="prices fc_default" v-if="detailData.Tuan.showPriceOnly"
            >¥<text class="font18">{{ detailData.Tuan.Type == 2 ? detailData.Tuan.GroupPrice : detailData.Tuan.Price }}</text></view
          >
          <view class="prices fc_default" v-if="!detailData.Tuan.showPriceOnly" @click="levelpop"
            ><text class="font18">{{ detailData.Tuan.payment }}</text
            ><text v-if="detailData.Tuan.Type == 2" :class="'arrow-r ' + (isLevel ? 'transb' : 'transt')"></text
          ></view>
          <view v-if="detailData.Tuan.MarketPrice != null && detailData.Tuan.MarketPrice > 0" class="oprice">￥{{ detailData.Tuan.MarketPrice }}</view>
        </view>
        <template v-if="detailData.ServerTime > detailData.Tuan.BeginTime && detailData.Tuan.Type != 2">
          <template v-if="detailData.Tuan.Type == 3 && updateStatusData < tuanEndTime">
            <text class="fc_default soldnum">仅剩{{ detailData.Tuan.Stock }}件</text>
          </template>
          <template v-else>
            <text v-if="detailData.Tuan.IsHidePresetBuy == null || detailData.Tuan.IsHidePresetBuy != true" class="soldnum">
              <text
                >已售出<text class="fc_default">{{ detailData.Tuan.TotalSaled }}</text
                >件</text
              >
            </text>
          </template>
        </template>
      </view>
      <button v-if="detailData.ServerTime >= detailData.Tuan.EndTime || updateStatusData >= detailData.Tuan.EndTime" class="flm-pay-btn fr disabled"> 已结束 </button>

      <template v-else-if="detailData.Tuan.Stock <= 0">
        <button v-if="groupAllEndType == 1" class="flm-pay-btn fr disabled">已售罄</button>
        <button v-else-if="groupAllEndType == 2" @click="joinGroup" class="flm-pay-btn fr">去拼单</button>
      </template>
      <template v-else-if="detailData.IsLimit && detailData.BuyLimit == 0 && detailData.Tuan.Stock > 0">
        <button @click="alreadyJion" class="flm-pay-btn fr disabled">已参与</button>
      </template>
      <template v-else-if="detailData.ServerTime <= detailData.Tuan.BeginTime || updateStatusData < tuanStartTime">
        <button v-if="applied" class="flm-pay-btn fr" id="2" @click="remindclick">
          {{ payButtonText }}
        </button>
        <button v-else class="flm-pay-btn fr" id="1" @click="remindclick">{{ payButtonText }}</button>
      </template>
      <template v-else-if="detailButton || (updateStatusData < tuanEndTime && updateStatusData >= tuanStartTime)">
        <button v-if="detailData.Tuan.Type == 3" :disabled="payButtonStatus" class="flm-pay-btn fr" @click="pay"> 马上抢 </button>
        <view v-else-if="detailData.Tuan.Type == 1" class="flm-pay-btn fr" :disabled="payButtonStatus" @click="pay">立即抢购</view>
        <!--拼团按钮-->
        <view v-else class="fixed_fight">
          <view class="btns">
            <view class="bar" @click="pay">
              <view>单独购买</view>
              <view>￥{{ detailData.Tuan.Price }}</view>
            </view>
            <view :class="'bar ' + pinState" data-type="2" data-id="0" @click="pay">
              <view>{{ detailData.Tuan.isHaveGMPrice ? '拼主优惠价' : '发起拼单' }}</view>
              <view>￥{{ detailData.Tuan.isHaveGMPrice ? detailData.Tuan.GroupMasterPrice : detailData.Tuan.GroupPrice }}</view>
            </view>
          </view>
        </view>
      </template>
    </view>

    <!-- 会员专享提示框 -->
    <mc-modal ref="memberLimitModal">
      <view class="taC" style="padding: 32rpx">
        <view class="font16">以下等级卡可购买</view>
        <view class="font14 mart20" v-if="meberCard">{{ meberCard }}</view>
        <view v-if="detailData.Tuan.PaidMembersOnly" class="font14 f_color999 mart20"> 本活动仅限{{ detailData.Tuan.PaidMembersName }}可参与 </view>
      </view>
    </mc-modal>
    <!-- 退款详情提示框 -->
    <mc-modal ref="refuseModal">
      <scroll-view style="height: 250rpx; margin: 32rpx" :scroll-y="true">
        <view class="font16 refuse_con">{{ refuseCon }}</view>
      </scroll-view>
    </mc-modal>
    <!-- 设置或取消提醒提示框 -->
    <mc-modal ref="applyModal">
      <view class="taC" style="padding: 32rpx">
        <view class="font16">{{ applyMessageResult }}</view>
        <view class="font14 f_color999 mart20">{{ applyMessageCon }}</view>
      </view>
    </mc-modal>
    <!-- 参与机会提醒提示框 -->
    <mc-modal ref="chanceModal">
      <scroll-view class="taC" style="padding: 25rpx; max-height: 350rpx" :scroll-y="true">
        <text class="font14 f_color999 mart20" style="text-align: left; display: inline-block">{{ chanceDes }}</text>
      </scroll-view>
    </mc-modal>
    <!-- 活动详情提示框 -->
    <mc-modal ref="activityModal">
      <scroll-view class="activity-con" :scroll-y="true" v-if="detailData.Tuan.ActivityInfo">
        <template v-for="(item, idx) in detailData.Tuan.ActivityInfo.activityDetails">
          <view class="activity-con-tit" :key="idx">【{{ item.ActivityTagName }}】</view>
          <view class="activity-con-des" :key="idx">说明：{{ item.ActivityDes }}</view>
        </template>
      </scroll-view>
    </mc-modal>
    <!--正在拼单弹框-->
    <view :class="'mask ' + (maskShow ? 'dis_block' : 'dis_none')" @touchmove.stop.prevent="preventTouchMove" disable-scroll="true"></view>
    <view :class="'pinpop ' + (groupListShow ? 'dis_block' : 'dis_none')" @touchmove.stop.prevent="preventTouchMove">
      <view class="ping">
        <view class="tit">{{ groupOrder.TotalOfferedNumber }}人正在拼单，可直接参与</view>
        <scroll-view class="con" scroll-y @touchmove.stop.prevent="preventTouchMove">
          <template v-for="(item, idx) in groupOrder.GroupOrders" class="dis_none">
            <view class="bar dis_flex" :key="idx">
              <view class="infor">
                <image :src="item.LeaderAvatar"></image>
                <text class="name">{{ item.LeaderNickName }}</text>
              </view>
              <view class="box_flex taR">
                <view class="last">
                  <view
                    >还差
                    <text class="fc_default">{{ item.GroupPeopleNumber - item.OfferedNumber }}人</text>
                    拼成
                  </view>
                  <view class="time" v-if="item.lastTime">{{ item.lastTime }}</view>
                </view>
                <view :class="item.IsOffered ? 'pbtn' : 'bbtn'" :data-gid="item.ID" :data-offered="item.IsOffered" @click="getGroupOrder">{{ item.IsOffered ? '邀请好友' : '去拼单' }}</view>
              </view>
            </view>
          </template>
        </scroll-view>
        <view v-if="groupOrder.GroupOrders.length >= 10" class="memo">仅显示10个进行中的拼单</view>
      </view>
      <view class="uiconfont uicon-close" @click="closepinpop"></view>
    </view>

    <!--拼团弹框-->
    <view :class="'pinpop ' + (groupOrderShow ? 'dis_block' : 'dis_none')" @touchmove.stop.prevent="preventTouchMove">
      <view class="actit">参与{{ groupDetail.LeaderNickName }}的拼单</view>
      <view class="fighting">
        <view class="item">
          <view class="lattend dis_flex">
            <view class="flord">
              <view class="tag">拼主</view>
              <image :src="groupDetail.LeaderAvatar"></image>
            </view>
            <view class="faudience">
              <view class="imgs">
                <template v-if="groupDetail.GroupMemberInfos">
                  <template v-for="(item, index) in groupDetail.GroupMemberInfos">
                    <image v-if="index < 4" :key="index" :src="item.Avatar"></image>
                  </template>
                </template>
                <image v-if="groupDetail.OfferedNumber < groupDetail.GroupPeopleNumber && groupDetail.OfferedNumber < 4" src="https://i1.mallcoo.cn/sp_mall/6ed71bc7-ada1-44cc-8222-e830fb1a634f.png"></image>
              </view>
            </view>
          </view>
        </view>
      </view>
      <view class="onlynum"
        >仅剩{{ groupDetail.GroupPeopleNumber - groupDetail.OfferedNumber }}个名额
        <text v-if="groupDetail.lastTime">，{{ groupDetail.lastTime }}</text>
      </view>
      <view class="s_btn_mg" data-type="2" :data-id="groupDetail.ID" @click="pay">确定参与</view>
      <view class="uiconfont uicon-close" @click="closeorderpop"></view>
    </view>
    <mc-modal ref="cancleModal"></mc-modal>
    <mc-modal ref="activityLimitModal"></mc-modal>
    <!-- <mc-livingsymbol :isShow="isShowLivingSymbol" :roomid="roomid"></mc-livingsymbol> -->
    <mc-modal ref="backPreModal">
      <view class="sorrypop">
        <image src="https://i1.mallcoo.cn/sp_mall/7du1lf45-0f10-4aec-9eda-0b1d570bd6b3.png"></image>
        <view class="txt">抱歉，该团购已被删除或下架</view>
      </view>
    </mc-modal>
    <!--全积分弹框-->
    <view :class="'popmask ' + (isLevel ? 'dis_block' : 'dis_none')" @click="popmask"></view>
    <view :class="'poplevel ' + (isLevel ? 'dis_block animated fadeInUp' : 'dis_none')" @touchmove.stop.prevent="preventTouchMove">
      <view class="tit">拼单优惠</view>
      <scroll-view scroll-y class="con">
        <view v-for="(item, index) in groupDiscountList" :key="index" class="bar dis_flex" :data-index="index">
          <view class="box_flex">
            <text class="f-bold">{{ item.Name }}</text>
            <text class="f-bold"> {{ item.NameInfo }}</text>
          </view>
          <text class="fc_default">{{ item.payment }}</text>
        </view>
      </scroll-view>
    </view>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        multiple: 2,
        tid: 0,
        st_rid: 0,
        st_title: '',
        applied: false,
        tuanType: 1,
        detailData: {
          Tuan: '',
          DisplayRefund: false,
          ServerTime: 0,
          IsLimit: false,
          BuyLimit: 0,
        },
        detailTuanTime: {
          lastTimeClassStr: '',
          leftTme: '',
          type: 0,
          type2: 0,
          day: 0,
          lastTimeClass2: '',
          lastTimeClass: '',
          dateNow: 0,
          end: 0,
        },
        tuanStartTime: 0,
        tuanEndTime: 0,
        paidMembersOnly: false,
        detailButton: false,
        updateStatusData: '',
        meberCard: '',
        newPay: false,
        purchaseList: [],
        payButtonText: '设置提醒',
        payButtonStatus: false,
        beginShare: false,
        refuseCon: '',
        applyMessageResult: '',
        applyMessageCon: '',
        chanceTitle: '',
        chanceDes: '',
        statusRemarks: [],
        isOpen: false,
        groupListShow: false,
        maskShow: false,
        groupOrderShow: false,
        groupOrder: {
          TotalOfferedNumber: '',
          GroupOrders: [],
          ServerTime: '',
        },
        groupOrders: [],
        //拼单信息
        groupDetail: {
          LeaderNickName: '',
          LeaderAvatar: '',
          GroupMemberInfos: [],
          OfferedNumber: 0,
          GroupPeopleNumber: 0,
          lastTime: '',
          ID: '',
        },
        //拼单详情
        serverTime: '',
        //系统时间
        setTimeInterval: '',
        setListInterval: '',
        timeDiff: 0,
        timer: 0,
        pinTuanEndShow: false,
        pinState: '',
        isHiddenFriends: false,
        //canvas所需变量
        isfloatShow: false,
        isLevel: false,
        //拼团优惠弹框
        groupAllEndType: 0,
        //拼团虚拟库存按钮 0，缺省 1，已售罄 2，还有未完成的拼单
        isShowLivingSymbol: false,
        //商品是否直播中
        isHaveNoChance: false,
        tuanTypeName: '',
        //团购分享朋友圈名称
        roomid: 0,
        //直播中的房间id
        logoUrl: '',
        posterdata: {}, //海报分享数据
        null: '',
        customQuanData: {},
        isShow: false,
        groupDiscountList: [],
        imgUrl: '',
        jifen: '',
        gid: '',
        intervalTime: '3000',
      }
    },

    components: {},
    props: {},
    computed: {
      ...mapGetters(['platform']),
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (option) {
      // #ifdef MP-ALIPAY
      this.intervalTime = '90'
      // #endif
      this.options = this.$Route.query
      this.jifen = this.$store.getters.ext.jifen
      const id = this.options.id
      if (id) {
        this.payButtonText = '设置提醒'
        this.tid = id

        if (id.indexOf('-') > -1) {
          const array = id.split('-')
          this.tid = array[0]
          this.gid = array[1]
          this.getGroupDetail(array[1])
        } else {
          this.tid = id
        }
      } else {
        //提醒按钮
        this.payButtonText = '设置提醒'
        this.tid = this.options.tid || 0
        const gid = this.options.gid
        if (gid) {
          this.getGroupDetail(gid)
          this.gid = gid
        }
      }
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {
      this.getdata()
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      if (this.groupOrder != null && this.groupOrder.GroupOrders && this.groupOrder.GroupOrders.length > 0) {
        const timeDiff = this.timeDiff
        this.serverTime = Date.now() - timeDiff
        this.timeInterval()
      }
      if (this.detailData != null && this.detailData.Tuan && this.detailData.Tuan.Type == 2) {
        this.groupOrderListInterval()
      }
      this.getDetailLiving()
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {
      this.timer = 0
      clearInterval(this.setTimeInterval)
      clearInterval(this.setListInterval)
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {
      this.timer = 0
      clearInterval(this.setTimeInterval)
      clearInterval(this.setListInterval)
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
          MallID: this.$store.getters.mid,
          TuanId: this.tid,
          DataSource: this.$store.getters.tuanDataSource,
        }
        const res = await this.$axios({
          url: `api/tuan/Tuan/Detail`,
          data: postData,
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          var dataResult = res.d
          this.Sa = {
            ...this.Sa,
            id: dataResult.Tuan.Id,
            tit: dataResult.Tuan.Name,
          }
          self.applied = dataResult.Applied
          self.newPay = dataResult.NewPay
          self.tuanStartTime = dataResult.Tuan.BeginTime
          self.tuanEndTime = dataResult.Tuan.EndTime
          self.tuanType = dataResult.Tuan.type
          self.paidMembersOnly = dataResult.Tuan.PaidMembersOnly
          self.handel_Tuan(dataResult.Tuan, dataResult.IsLimit, dataResult.Tuan.ActivityDes)
          self.handel_Goods(dataResult.TuanGoods)
          dataResult.Tuan.bigImageShare = self.$common.formatImgUrl(dataResult.Tuan.BigImage, 680, 380, 1)
          const postdataImg = dataResult.Tuan.BigImage //生成海报需要

          let postBiImage = 'https://i1.mallcoo.cn/sp_mall/63scw028-2ddb-4f6a-a7bc-fc0f3e4a0483.png'
          dataResult.Tuan.BigImage = self.$common.formatImgUrl(dataResult.Tuan.BigImage, 750, 0, 3)
          dataResult.Tuan.Price = self.ShowMoney(dataResult.Tuan.Price)
          dataResult.Tuan.MarketPrice = self.ShowMoney(dataResult.Tuan.MarketPrice)
          dataResult.Tuan.GroupPrice = self.ShowMoney(dataResult.Tuan.GroupPrice)
          let postdataBouns = 0
          let postdataPrice = 0
          self.isfloatShow = !!(dataResult.Tuan.ActivityInfo && dataResult.Tuan.ActivityInfo.activityDetails.length > 0)

          let tuanTypeName = ''
          let logoUrl = ''

          if (dataResult.Tuan.Type == 2) {
            tuanTypeName = '拼单'
            logoUrl = 'https://i1.mallcoo.cn/sp_mall/61f564df-2bff-4e44-9ec0-693f9be29f25_500x1_3_0_0.png'
            dataResult.Tuan.qrPrice = dataResult.Tuan.GroupPrice
            postdataPrice = dataResult.Tuan.GroupPrice
            postBiImage = 'https://i1.mallcoo.cn/sp_mall/66s7wbce-6d18-41da-b0ad-1f311feebbeb.png'
            self.isHiddenFriends = false

            if (dataResult.Tuan.GroupMasterPrice > 0) {
              dataResult.Tuan.isHaveGMPrice = true
              dataResult.Tuan.GroupMasterPrice = self.ShowMoney(dataResult.Tuan.GroupMasterPrice)
            } else {
              dataResult.Tuan.isHaveGMPrice = false
            }
          } else {
            if (dataResult.Tuan.Type == 1) {
              tuanTypeName = '团购'
              logoUrl = 'https://i1.mallcoo.cn/sp_mall/60l9l209-4a85-4847-b3a7-0253dbe53200.png'
            } else {
              tuanTypeName = '秒杀'
              postBiImage = 'https://i1.mallcoo.cn/sp_mall/65s1wfe4-8488-452d-841d-8b815e7c2a14.png'
              logoUrl = 'https://i1.mallcoo.cn/sp_mall/6clel71f-5a27-4c9a-b50e-804043c93324.png'
            }

            dataResult.Tuan.qrPrice = dataResult.Tuan.Price
            postdataPrice = dataResult.Tuan.Price
          }

          var strbuy = ''
          var text = dataResult.Tuan.Type == 3 ? '马上抢' : '立即抢购'
          var str = ''

          if (dataResult.IsLimit && dataResult.BuyLimit == 0) {
            str = '<button class="flm-pay-btn fr" id="btngopay" style="background-color: #cccccc !important;">已达上限</button>'
          } else {
            if (dataResult.IsBuyChanceLimit && dataResult.CanUseBuyChance == 0) {
              let chanceTitle = '很抱歉'
              let chanceDes = dataResult.Tuan.ActivityTagName

              if (!self.$common.isNullOrEmpty(chanceDes)) {
                chanceDes += '活动商品，您最多可选购' + dataResult.BuyChanceTotalLimit + '件'
              } else {
                chanceDes = '活动商品，您最多可选购' + dataResult.BuyChanceTotalLimit + '件'
              }

              if (!self.$common.isNullOrEmpty(dataResult.ExtraChanceDesc)) {
                chanceDes = dataResult.ExtraChanceDesc
                chanceTitle = '本团购仅限特殊机会参与'
              }
              self.isHaveNoChance = true
              self.chanceDes = chanceDes
              self.chanceTitle = chanceTitle
              self.$showModal({
                name: 'chanceModal',
                title: self.chanceTitle,
                showCancel: false,
                confirmText: '知道了',
                disableScroll: false,
              })
            }
          }

          if (dataResult.ServerTime <= dataResult.Tuan.BeginTime) {
            text = self.applied ? '取消提醒' : '设置提醒'
            self.payButtonText = text
            var style = self.applied ? ' style="background-color: #f4f4f4 !important;color:#ff8500"' : ''
            str = '<button class="flm-pay-btn fr" id="btngopay" onclick="detail.applyMsg()"' + style + '>' + text + '</button>'
          } else {
            if (dataResult.Tuan.IsHidePresetBuy == null || dataResult.Tuan.IsHidePresetBuy != true) {
              strbuy = '<em class="fc_default font14">' + dataResult.Tuan.TotalSaled + '</em>人已团'
            }

            // str2 =
            //   dataResult.Tuan.Type == 3
            //     ? '<em class="fc_default font14">仅剩' + dataResult.Tuan.Stock + '</em>件'
            //     : strbuy
          }

          if (dataResult.Tuan.Stock <= 0) {
            str = '<button class="flm-pay-btn fr" id="btngopay" style="background-color: #cccccc !important;">已售罄</button>'
          }

          if (dataResult.ServerTime >= dataResult.Tuan.EndTime) {
            str = '<button class="flm-pay-btn fr" id="btngopay" style="background-color: #cccccc !important;">已结束</button>'
          }

          if (str.length < 1) {
            self.detailButton = true
          }

          let pinState = ''
          let groupAllEndType = self.groupAllEndType

          if (dataResult.Tuan.Type == 2) {
            self.groupOrderListInterval()

            if (dataResult.Tuan.EndTime - dataResult.ServerTime < dataResult.Tuan.ExpireSeconds) {
              pinState = 'disabled'
            }

            if (dataResult.Tuan.GroupPeopleNumber > dataResult.Tuan.Stock) {
              pinState = 'disabled'
            }
          } else {
            if (dataResult.Tuan.Stock <= 0) {
              groupAllEndType = 1
            }
          }

          dataResult.Tuan.showPriceOnly = true

          if (dataResult.Tuan.IsAllowScoreDeduct) {
            const json = {}
            json.Text = '支持' + self.jifen + '抵扣'
            json.Order = 0
            json.Color = null
            dataResult.Tuan.Remarks.push(json)
          }

          if (dataResult.Tuan.IsCompatFullScore && dataResult.Tuan.IsAllowScoreDeduct) {
            dataResult.Tuan.showPriceOnly = false

            if (dataResult.Tuan.Type == 2 && !dataResult.Tuan.IsAllowDynamicDeduct) {
              const groupDiscountList = []
              const tuanJson = {}
              tuanJson.Name = '团购价'
              tuanJson.NameInfo = '(单独购买)'

              if (dataResult.Tuan.TuanPayAmount > 0) {
                tuanJson.payment = '￥' + dataResult.Tuan.TuanPayAmount
                postdataPrice = dataResult.Tuan.TuanPayAmount

                if (dataResult.Tuan.TuanPayScore > 0) {
                  tuanJson.payment += '+' + dataResult.Tuan.TuanPayScore + self.jifen
                  postdataBouns = dataResult.Tuan.TuanPayScore
                }
              } else {
                tuanJson.payment = dataResult.Tuan.TuanPayScore + self.jifen
                postdataBouns = dataResult.Tuan.TuanPayScore
              }

              groupDiscountList.push(tuanJson)
              const groupJson = {}
              groupJson.Name = '拼团价'
              groupJson.NameInfo = ''

              if (dataResult.Tuan.GroupPayAmount > 0) {
                groupJson.payment = '￥' + dataResult.Tuan.GroupPayAmount
                postdataPrice = dataResult.Tuan.GroupPayAmount

                if (dataResult.Tuan.GroupPayScore > 0) {
                  groupJson.payment += '+' + dataResult.Tuan.GroupPayScore + self.jifen
                  postdataBouns = dataResult.Tuan.GroupPayScore
                }
              } else {
                groupJson.payment = dataResult.Tuan.GroupPayScore + self.jifen
                postdataBouns = dataResult.Tuan.GroupPayScore
              }

              groupDiscountList.push(groupJson)
              const groupMasterJson = {}
              groupMasterJson.Name = '拼主优惠价'
              groupMasterJson.NameInfo = '(发起拼单)'

              if (dataResult.Tuan.GroupMasterPayAmount > 0) {
                groupMasterJson.payment = '￥' + dataResult.Tuan.GroupMasterPayAmount
                postdataPrice = dataResult.Tuan.GroupMasterPayAmount

                if (dataResult.Tuan.GroupMasterPayScore > 0) {
                  groupMasterJson.payment += '+' + dataResult.Tuan.GroupMasterPayScore + self.jifen
                  postdataBouns = dataResult.Tuan.GroupMasterPayScore
                }

                groupDiscountList.push(groupMasterJson)
              } else {
                if (dataResult.Tuan.GroupMasterPayScore > 0) {
                  groupMasterJson.payment = dataResult.Tuan.GroupMasterPayScore + self.jifen
                  postdataBouns = dataResult.Tuan.GroupMasterPayScore
                  groupDiscountList.push(groupMasterJson)
                }
              }
              self.isLevel = true
              self.groupDiscountList = groupDiscountList
              dataResult.Tuan.payAmount = dataResult.Tuan.GroupPayAmount
              dataResult.Tuan.payScore = dataResult.Tuan.GroupPayScore
            } else if (dataResult.Tuan.Type == 2 && dataResult.Tuan.IsAllowDynamicDeduct) {
              dataResult.Tuan.showPriceOnly = true
            } else {
              if (dataResult.Tuan.IsAllowDynamicDeduct) {
                dataResult.Tuan.showPriceOnly = true
              } else {
                dataResult.Tuan.payAmount = dataResult.Tuan.TuanPayAmount
                dataResult.Tuan.payScore = dataResult.Tuan.TuanPayScore
              }
            }

            if (dataResult.Tuan.payAmount > 0) {
              dataResult.Tuan.payment = '￥' + dataResult.Tuan.payAmount
              postdataPrice = dataResult.Tuan.payAmount

              if (dataResult.Tuan.payScore > 0) {
                dataResult.Tuan.payment += '+' + dataResult.Tuan.payScore + self.jifen
                postdataBouns = dataResult.Tuan.payScore
              }
            } else {
              if (dataResult.Tuan.payScore > 0) {
                postdataBouns = dataResult.Tuan.payScore
                dataResult.Tuan.payment = dataResult.Tuan.payScore + self.jifen
              }
            }
          }
          self.detailData = dataResult
          self.pinState = pinState
          self.groupAllEndType = groupAllEndType
          self.tuanTypeName = tuanTypeName
          self.logoUrl = logoUrl
          self.updateStatusData = dataResult.ServerTime
          self.posterdata = {
            titType: dataResult.Tuan.Type,
            //团购 秒杀 拼团
            Bonus: postdataBouns,
            SkuPrice: postdataPrice,
            MarketPrice: dataResult.Tuan.MarketPrice,
            //商品名称
            goodsImg: self.$common.formatImgUrl(postdataImg, 750, 750, 4, 80, 'jpg'),
            //商品图片
            miniQrcode: `${self.$store.getters.domain}${process.env.VUE_APP_API_LITEAPP}/WxMiniAppCode/GetWxaShortCode?appId=${self.$store.getters.appId}&path=${self.pageUrl}&mallId=${self.$store.getters.mid}`, //分享链接地址
            unionQrcode: encodeURIComponent(`${self.$store.getters.domain}v/index/index?mid=${this.$store.getters.mid}&url=${self.pageUrl}`), //非微信环境二维码地址
            bImg: postBiImage, //爆款图标
          }

          self.getShareData()
        } else {
          if (res.m == 1601 || res.m == 1602 || res.m == 1607 || res.m == 1608) {
            self.$showModal({
              name: 'backPreModal',
              title: '',
              showCancel: false,
              confirmText: '返回',
              success: (res) => {
                if (res.confirm) {
                  self.backToPre()
                }
              },
            })
          } else {
            self.$common.showToast(res.e)
          }
        }
      },
      //获取商品是否直播中
      async getDetailLiving() {
        const self = this
        var postData = {
          MallId: this.$store.getters.mid,
          AppId: this.$store.getters.appId,
          SystemId: 13,
          GoodsId: self.tid,
        }
        const res = await this.$axios({
          url: `${process.env.VUE_APP_API_LITEAPP}/LiveInfo/GoodsIsLive`,
          data: postData,
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          self.isShowLivingSymbol = res.d.IsLive
          self.roomid = res.d.RoomId
        }
      },
      //拼团优惠弹框
      levelpop: function () {
        if (this.groupDiscountList.length > 0) {
          this.isLevel = !this.isLevel
        }
      },
      chooseItem: function (e) {
        if (this.groupDiscountList && this.groupDiscountList.length > 0) {
          const index = e.currentTarget.dataset.index
          const detailData = this.detailData
          detailData.Tuan.payment = this.groupDiscountList[index].payment
          this.isLevel = false
          this.detailData = detailData
        }
      },
      popmask: function () {
        this.isLevel = false
      },
      async getGroupOrderList() {
        const self = this
        var postData = {
          MallID: this.$store.getters.mid,
          TuanId: this.tid,
          UserId: this.getUid(),
          Count: 10,
        }
        const res = await this.$axios({
          url: `api/tuan/Tuan/GetGroupOrderList`,
          data: postData,
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const serverTime = res.d.ServerTime * 1000
          const now = Date.now()
          const timeDiff = now - serverTime
          const groupOrders = res.d.GroupOrders
          let groupAllEndType = 1
          if (groupOrders.length > 0) {
            clearInterval(self.setTimeInterval)
            self.timer = 0

            for (var i in groupOrders) {
              if (groupOrders[i].OfferedNumber < groupOrders[i].GroupPeopleNumber) {
                groupAllEndType = 2
              }

              if (self.$common.isNullOrEmpty(groupOrders[i].LeaderAvatar)) {
                groupOrders[i].LeaderAvatar = 'https://i1.mallcoo.cn/mc/56465fb0-7d5f-4940-bb9e-a09cb3002f0b_158x159_0_0_80.jpg'
              } else {
                if (groupOrders[i].LeaderAvatar.indexOf('http') == -1) {
                  groupOrders[i].LeaderAvatar = self.$common.formatImgUrl(groupOrders[i].LeaderAvatar, 48, 48, 1, 80)
                }
              }

              if (!self.$common.isNullOrEmpty(groupOrders[i].ExpireTime)) {
                groupOrders[i].ExpireTime = groupOrders[i].ExpireTime * 1000
              }

              const groupMemberInfos = groupOrders[i].GroupMemberInfos

              if (groupMemberInfos && groupMemberInfos.length > 0) {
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
            }
            self.timeInterval()
          }

          const groupOrder = res.d
          self.serverTime = serverTime
          self.timeDiff = timeDiff
          self.groupOrder = groupOrder
          self.groupOrders = groupOrders
          self.groupAllEndType = groupAllEndType
        } else {
          self.$common.showToast(res.e)
        }
      },

      touchmoveTap(e) {},

      getUid: function () {
        return this.$store.getters.uid || ''
      },
      groupOrderListInterval: function () {
        var self = this
        self.getGroupOrderList()
        var setListInterval = setInterval(function () {
          self.getGroupOrderList()
        }, 30000)
        self.setListInterval = setListInterval
      },
      timeInterval: function () {
        var self = this
        var setTimeInterval = setInterval(function () {
          self.countDown()
        }, 100)
        self.setTimeInterval = setTimeInterval
      },
      countDown: function () {
        const groupOrder = this.groupOrder
        if (groupOrder == null) {
          return
        }
        const list = this.groupOrders
        if (list.length == 0) {
          return
        }
        const groupDetail = this.groupDetail
        let timer = this.timer
        const serverTime = this.serverTime
        let isDetailInList = false

        for (var i in list) {
          const expire = list[i].ExpireTime

          if (!this.$common.isNullOrEmpty(expire)) {
            const timeDifference = expire - serverTime - timer //时间差的毫秒数
            //console.log("timeDifference = " + timeDifference)

            if (timeDifference > 0) {
              const ms = Math.floor((timeDifference % 1000) / 100)
              let sec = Math.floor((timeDifference / 1000) % 60)
              let min = Math.floor((timeDifference / 1000 / 60) % 60)
              let hour = Math.floor((timeDifference / 1000 / 60 / 60) % 24)
              const days = Math.floor(timeDifference / 1000 / 60 / 60 / 24)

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

              list[i].lastTime = '剩余' + day + hour + ':' + min + ':' + sec + '.' + ms

              if (groupDetail) {
                if (list[i].ID == groupDetail.ID) {
                  isDetailInList = true
                  groupDetail.lastTime = list[i].lastTime
                }
              } //console.log(list[i].lastTime)
            } else if (timeDifference == 0) {
              this.getGroupOrderList()
            }
          }
        }

        if (groupDetail && !isDetailInList) {
          const expire = groupDetail.ExpireTime

          if (!this.$common.isNullOrEmpty(expire)) {
            const timeDifference = expire - serverTime - timer //时间差的毫秒数
            //console.log("timeDifference = " + timeDifference)

            if (timeDifference > 0) {
              const ms = Math.floor((timeDifference % 1000) / 100)
              let sec = Math.floor((timeDifference / 1000) % 60)
              let min = Math.floor((timeDifference / 1000 / 60) % 60)
              let hour = Math.floor((timeDifference / 1000 / 60 / 60) % 24)
              const days = Math.floor(timeDifference / 1000 / 60 / 60 / 24)

              if (sec < 10) {
                sec = '0' + sec
              }

              if (min < 10) {
                min = '0' + min
              }

              if (hour < 10) {
                hour = '0' + hour
              }

              let day = ''

              if (days > 0) {
                day = days + '天'
              }
              groupDetail.lastTime = '剩余' + day + hour + ':' + min + ':' + sec + '.' + ms
            } //else if (timeDifference == 0) {}
          }
        }

        //groupOrder.GroupOrders = list
        timer += 100
        //this.groupOrder = groupOrder
        this.timer = timer
        this.groupDetail = groupDetail
        this.$forceUpdate()
      },
      checkMore: function () {
        this.groupListShow = true
        this.maskShow = true
      },
      joinGroup: function () {
        this.checkMore()
        this.$common.showToast('当前库存不足，无法开团，可参与其他用户的拼单。')
      },
      alreadyJion: function () {
        this.$common.showToast('已达购买数量上限。')
      },
      //关闭浮层
      closefloat: function () {
        this.isfloatShow = false
      },
      showActivitys: function () {
        this.$showModal({
          name: 'activityModal',
          title: '本商品正在参与以下商场活动',
          showCancel: false,
          confirmText: '确定',
          disableScroll: false,
        })
      },
      //正在拼单弹框
      closepinpop: function () {
        this.groupListShow = false
        this.maskShow = false
      },
      getGroupOrder: function (e) {
        const groupId = e.currentTarget.dataset.gid
        const isOffered = e.currentTarget.dataset.offered
        if (isOffered) {
          this.getCanvasImg(groupId)
          this.beginShare = true
          this.groupListShow = false
          this.maskShow = false
          // 动态设置分享数据
          this.shareData = Object.assign({}, this.shareData, this.posterdata, {
            path: this.$common.getShareUrl({ url: decodeURIComponent(this.pageUrl), parameter: `gid=${groupId}` }),
          })
          return
        }

        this.getGroupDetail(groupId)
        this.groupListShow = false
        this.groupOrderShow = true
        this.maskShow = true
      },
      async getGroupDetail(groupId) {
        const self = this
        var postData = {
          MallID: this.$store.getters.mid,
          TuanId: this.tid,
          GroupId: groupId,
          UserId: this.getUid(),
        }
        const res = await this.$axios({
          url: `api/tuan/Tuan/GetGroupDetail`,
          data: postData,
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const groupDetail = res.d.GroupInfo
          let pinTuanEndShow = false
          const gid = self.gid //console.log("gid = " + gid)

          if (groupDetail) {
            if (self.$common.isNullOrEmpty(groupDetail.LeaderAvatar)) {
              groupDetail.LeaderAvatar = 'https://i1.mallcoo.cn/mc/56465fb0-7d5f-4940-bb9e-a09cb3002f0b_158x159_0_0_80.jpg'
            } else {
              if (groupDetail.LeaderAvatar.indexOf('http') == -1) {
                groupDetail.LeaderAvatar = self.$common.formatImgUrl(groupDetail.LeaderAvatar, 48, 48, 1, 80)
              }
            }

            const groupMemberInfos = groupDetail.GroupMemberInfos

            if (groupMemberInfos && groupMemberInfos.length > 0) {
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

            if (!self.$common.isNullOrEmpty(groupDetail.ExpireTime)) {
              groupDetail.ExpireTime = groupDetail.ExpireTime * 1000
            }

            if (gid && gid == groupDetail.ID) {
              if (groupDetail.IsOffered) {
                const orderDetailUri = `v/marketing/tuan/order/detail?oid=${groupDetail.OfferedOrderID}`
                self.$common.goRoutePage({ url: orderDetailUri, routeType: 'replace' })
                return
              } else {
                if (groupDetail.ExpireTime <= res.d.ServerTime * 1000 || groupDetail.OfferedNumber >= groupDetail.GroupPeopleNumber) {
                  pinTuanEndShow = true
                  this.$showModal({
                    name: 'cancleModal',
                    title: '很抱歉',
                    content: '该拼团已结束',
                    cancelText: '确定',
                    confirmText: '发起拼单',
                    success: (res) => {
                      if (res.confirm) {
                        const data = {
                          currentTarget: {
                            dataset: {
                              type: 2,
                              id: 0,
                            },
                          },
                        }
                        self.pay(data)
                      } else if (res.cancel) {
                        self.canclePay()
                      }
                    },
                  })
                }
              }
              if (!pinTuanEndShow) {
                self.groupListShow = false
                self.groupOrderShow = true
                self.maskShow = true
              }
            }
          }
          self.groupDetail = groupDetail
          self.pinTuanEndShow = pinTuanEndShow
        } else {
          self.$common.showToast(res.e)
        }
      },
      closeorderpop: function () {
        this.groupOrderShow = false
        this.maskShow = false
      },
      ShowMoney: function (money) {
        return money.toFixed(2)
      },
      handel_Tuan: function (data, isLimit, activityDes) {
        const self = this
        var memberCard1 = ''

        if (data.CardTypes != undefined && data.CardTypes != null && data.CardTypes.length > 0) {
          for (var i = 0; i < data.CardTypes.length; i++) {
            memberCard1 += data.CardTypes[i] + '、'
          }

          memberCard1 = memberCard1.substring(0, memberCard1.length - 1)
        }
        self.meberCard = memberCard1
        self.arrangeState(data, isLimit, activityDes)
        self.handelTime(data.BeginTime, data.EndTime, data.Type)
      },
      //团购相关状态标记
      arrangeState: function (data, isLimit, activityDes) {
        //团购类型标记
        var self = this
        var type = ''
        var remarkarr = []

        switch (data.Type) {
          case 1:
            type = ''
            break

          case 3:
            type = '[秒杀]'
            remarkarr.push(type)
            break

          default:
            type = '[多人拼团]'
            remarkarr.push(type)
        } //限购标记

        if (this.$common.isNullOrEmpty(data.ActivityTagName)) {
          var buylimit = ''
          const bLiParams = data.BuyLimitParams
          if (isLimit) {
            let limitStr = bLiParams.DayBuyLimit > 0 ? '[每日限购' + bLiParams.DayBuyLimit + '件]' : ''
            limitStr = bLiParams.WeekBuyLimit > 0 ? '[每周限购' + bLiParams.WeekBuyLimit + '件]' : limitStr
            limitStr = bLiParams.MonthBuyLimit > 0 ? '[每月限购' + bLiParams.MonthBuyLimit + '件]' : limitStr
            var maxLimit = bLiParams.GeneralBuyLimit
            buylimit = limitStr || '[限购' + maxLimit + '件]'
          } else {
            buylimit = '[不限购]'
          }

          remarkarr.push(buylimit)
        } //任性退标记

        var refundFree = ''

        if (data.CanRefund) {
          refundFree = '[任性退]'
          remarkarr.push(refundFree)
        } //过期退标记

        var expireRefund = ''

        if (data.ExpireAutoRefund) {
          expireRefund = '[过期退]'
          remarkarr.push(expireRefund)
        } //不可退逻辑

        var notAllowRefund = ''

        if (!refundFree && !expireRefund) {
          notAllowRefund = '[不可退]'
          remarkarr.push(notAllowRefund)
        }
        self.statusRemarks = remarkarr
      },
      //团购时间状态处理
      async handelTime(beginTime, endTime, type) {
        const self = this
        var correct = null
        var dateNow = Math.round(new Date() / 1000)
        var postData = {}
        const res = await this.$axios({
          url: `api/tuan/Common/ServerTime`,
          data: postData,
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          dateNow = res.d
          correct = res.d - Math.round(new Date() / 1000)
          var begin = beginTime
          var end = endTime

          if (dateNow < begin) {
            //团购未开始
            self.countdown(begin, 1, type, correct)
          } else {
            self.countdown(end, 2, type, correct)
          }
        }
      },
      //团购倒计时处理
      countdown: function (end, type, type2, correct) {
        //type: 1:团购未开始 2：团购已开始
        const self = this
        var dateNow = Math.round(new Date() / 1000)
        var lastTimeClassStr
        var lastTimeClass
        var lastTimeClass2

        if (correct != null) {
          dateNow = dateNow + correct
        }

        if (dateNow < end) {
          var leftTime = parseInt(end - dateNow)
          var day = parseInt(leftTime / 3600 / 24)

          if (day == 0) {
            //团购开始倒计时
            if (type2 == 3) {
              lastTimeClassStr = type == 1 ? '距开始时间' : '距结束时间'
              lastTimeClass = type == 1 ? '' : 'going'
            } else {
              lastTimeClassStr = type == 1 ? '即将开始' : '距结束'
            }

            if (type == 1) {
              //团购未开始
              lastTimeClass2 = 'start'
            } else {
              lastTimeClass2 = 'over'
            }
          } else {
            //距团购开始大于一天
            if (type2 == 3) {
              lastTimeClass = type == 1 ? '' : 'end'
            }
            // else {
            //   var text = type == 1 ? '开始' : '结束'
            // }
          }

          setTimeout(function () {
            self.countdown(end, type, type2, correct)
          }, 1000)
        } else {
          self.UpdateStatus(type)
        }

        var wen = function (leftTime) {
          var s = leftTime % 60
          var m = parseInt((leftTime / 60) % 60)
          var h = parseInt((leftTime / 3600) % 24)
          var ss = s < 10 ? '0' + s : s
          var mm = m < 10 ? '0' + m : m
          var hh = h < 10 ? '0' + h : h
          const time = {
            hour: hh,
            minute: mm,
            second: ss,
          }
          return time
        }
        self.detailTuanTime = {
          dateNow: dateNow,
          end: end,
          type: type,
          type2: type2,
          day: day,
          leftTme: wen(leftTime),
          lastTimeClassStr: lastTimeClassStr,
          lastTimeClass: lastTimeClass,
          lastTimeClass2: lastTimeClass2,
        }
      },
      async UpdateStatus(type) {
        const self = this
        var postData = {}
        const res = await this.$axios({
          url: `api/tuan/Common/ServerTime`,
          data: postData,
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          var data = res.d
          var begin = self.tuanStartTime
          var end = self.tuanEndTime
          var correct = res.d - Math.round(new Date() / 1000)
          self.updateStatusData = data
          if (data < self.tuanStartTime) {
            self.payButtonText = self.applied ? '取消提醒' : '设置提醒'
            self.countdown(begin, 1, self.tuanType, correct)
          }

          if (data < self.tuanEndTime && data >= self.tuanStartTime) {
            self.countdown(end, 2, self.tuanType, correct)
          }
        } else {
          uni.showToast({
            title: res.e,
            icon: 'none',
            duration: 2000,
          })
          if (res != null) {
            if (res.m == 1601 || res.m == 1602 || res.m == 1607) {
              const routeUrl = `v/marketing/tuan/index`
              self.$common.goRoutePage({ url: routeUrl })
            }
          }
        }
      },
      handel_Goods: function (data) {
        if (data != null && data.length > 0) {
          const quanList = data.map((item) => {
            return {
              ID: item.CouponPutId,
              showCustomText: true,
              quanText: 'X1',
            }
          })
          this.customQuanData = {
            maxDisplay: 2,
            //最大展示条数
            quanList,
          }
        }
      },
      checkMarketActivityLimit: function () {},
      async applyMsg() {
        const self = this
        var postData = {
          TuanId: self.tid,
          Canceled: self.applied,
        }
        const res = await this.$axios({
          url: `api/tuan/TuanMessage/ApplyMessage`,
          data: postData,
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          self.applied = !self.applied
          self.payButtonText = self.applied ? '取消提醒' : '设置提醒'
          self.applyMessageResult = self.applied ? '设置成功' : '取消提醒成功'
          self.applyMessageCon = self.applied ? '将于开抢前5分钟提醒您！' : '您可能会错失抢购机会哦~'
          self.$showModal({
            name: 'applyModal',
            title: '',
            showCancel: false,
            confirmText: '知道了',
          })
        } else {
          self.$common.showToast(res.e.replace(/<[^>]+>/g, ''))
        }
      },
      //会员专享弹框
      memberLimit: function () {
        this.$common.throttle(() => {
          this.$showModal({
            name: 'memberLimitModal',
            title: '',
            showCancel: false,
            confirmText: '知道了',
          })
        })()
      },
      showRefuse: function () {
        this.$common.throttle(() => {
          this.showRefuseHandle()
        })()
      },
      async showRefuseHandle() {
        var postData = {
          MallId: this.$store.getters.mid,
        }
        const res = await this.$axios({
          url: `api/tuan/Tuan/RefundReadme`,
          data: postData,
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          this.refuseCon = res.d
          this.$showModal({
            name: 'refuseModal',
            title: '退款详情',
            showCancel: false,
            confirmText: '知道了',
            disableScroll: false,
          })
        }
      },
      pay: function (e) {
        const type = e.currentTarget.dataset.type
        const gid = e.currentTarget.dataset.id
        const self = this
        this.$common.throttle(() => {
          if (type == 2 && gid == 0) {
            if (self.detailData.Tuan.EndTime * 1000 - (Date.now() - self.timeDiff) < self.detailData.Tuan.ExpireSeconds * 1000) {
              uni.showToast({
                icon: 'none',
                title: '开团有效期已过',
                duration: 2000,
              })
              return
            }

            if (self.detailData.Tuan.GroupPeopleNumber > self.detailData.Tuan.Stock) {
              uni.showToast({
                icon: 'none',
                title: '当前库存不足 无法开团',
                duration: 2000,
              })
              return
            }
          }
          if (!self.isHaveNoChance) {
            self.payButtonStatus = true
          }

          if (!self.$common.isLogin()) {
            const pageUrl = self.pageUrl
            self.$common.goAuthPage({ url: pageUrl }) // 去登陆界面
          } else {
            if (self.isHaveNoChance) {
              self.$showModal({
                name: 'chanceModal',
                title: self.chanceTitle,
                showCancel: false,
                confirmText: '知道了',
              })
              return
            }
            self.payHandle(e)
          }
        })()
      },
      async payHandle(e) {
        var postData = {
          TuanId: this.tid,
          MallID: this.$store.getters.mid,
        }
        const res = await this.$axios({
          url: `api/tuan/Tuan/CheckMarketActivityLimit`,
          data: postData,
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          if (res.d.IsCanBuy) {
            this.checkUserMember(e)
          }
        } else {
          this.payButtonStatus = false
          if (res.m == 1631) {
            this.$showModal({
              name: 'activityLimitModal',
              title: '很抱歉',
              content: res.e,
              showCancel: false,
              confirmText: '确定',
            })
          } else {
            this.$common.showToast(res.e)
          }
        }
      },
      async checkUserMember(e) {
        const self = this
        var postData = {
          MallID: this.$store.getters.mid,
          TuanId: self.tid,
        }
        const res = await this.$axios({
          url: `api/tuan/Tuan/CheckUserMember`,
          data: postData,
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          self.payButtonStatus = false
          var data = res.d
          var isPaidMembersOnlySucces = !self.paidMembersOnly || (self.paidMembersOnly && data.IsPaidMembersOnly)

          if (data.IsMember && data.IsMatchMallCard && isPaidMembersOnlySucces) {
            const type = e.currentTarget.dataset.type
            const gid = e.currentTarget.dataset.id
            var href = self.$store.getters.domain + 'a/tuan/' + self.$store.getters.mid + '/order/confirm?tid=' + self.tid + (type == 2 ? '&type=' + self.detailData.Tuan.Type + '&gid=' + gid : '') //参团跳转链接
            if (self.newPay) {
              href = 'v/marketing/tuan/order/create?tid=' + self.tid + (type == 2 ? '&type=' + self.detailData.Tuan.Type + '&gid=' + gid : '') //参团跳转链接
            }
            self.$common.goRoutePage({ url: href })
            self.groupOrderShow = false
            self.maskShow = false
            return
          }

          if (!data.IsMember) {
            uni.showModal({
              content: '该团购需要开通会员卡后才能购买',
              showCancel: true,
              cancelText: '取消',
              confirmText: '立即开卡',
              success: function (res) {
                if (res.confirm) {
                  //这里是点击了确定以后
                  const local = `v/marketing/tuan/detail?tid=${self.tid}` //跳转链接
                  const routeUrl = `v/user/obc/index?redirectUrl=${encodeURIComponent(local)}`
                  self.$common.goRoutePage({ url: routeUrl })
                }
              },
            })
            return
          }

          if (!data.IsMatchMallCard || !isPaidMembersOnlySucces) {
            self.memberLimit()
            return
          }
        } else {
          self.payButtonStatus = false
        }
      },
      //获取分享数据
      async getShareData() {
        const self = this
        var postData = {
          MallId: self.$store.getters.mid,
          TuanId: self.tid,
        }
        const res = await self.$axios({
          url: `api/tuan/Tuan/Share`,
          data: postData,
        })
        if (res.m === 1 && !self.$common.isNullOrEmpty(res.d)) {
          var data = res.d
          if (data.Picture != '') {
            data.imageUrl = self.$common.formatImgUrl(data.Picture, 300, 240, 1, 100, '_raw')
          } else {
            data.imageUrl = self.$common.formatImgUrl(self.detailData.Tuan.BigImage, 680, 380, 1)
          }
          self.shareData = Object.assign({}, self.shareData, self.posterdata, {
            title: data.Title || self.detailData.Tuan.Name,
            imageUrl: data.imageUrl,
          })
        }
      },

      /**
       * 点击展开适用商户
       */
      checkapply: function (e) {
        this.isOpen = !this.isOpen
      },
      //设置提醒
      remindclick: function (e) {
        const self = this
        this.$common.throttle(() => {
          self.applyMsg()
        })()
      },
      getCanvasImg: function (gid) {
        let url = decodeURIComponent(this.pageUrl)
        if (gid) {
          url += '&gid=' + gid
        }
        this.posterdata.miniQrcode = `${this.$store.getters.domain}${process.env.VUE_APP_API_LITEAPP}/WxMiniAppCode/GetWxaShortCode?appId=${this.$store.getters.appId}&path=${encodeURIComponent(url)}&mallId=${this.$store.getters.mid}` //分享链接地址
        this.posterdata.unionQrcode = encodeURIComponent(`${this.$store.getters.domain}v/index/index?mid=${this.$store.getters.mid}&url=${encodeURIComponent(url)}`) //非微信环境二维码地址
        return
      },

      //点击分享操作
      shareThis: function () {
        if (!this.isHiddenFriends) {
          this.getCanvasImg()
        }
        this.beginShare = true
      },
      sharePoster: function () {
        this.beginShare = false
        this.isShow = true
      },
      closepal: function () {
        this.beginShare = false
        // 动态设置分享数据
        this.shareData = Object.assign({}, this.shareData, this.posterdata, {
          path: this.$common.getShareUrl({ url: decodeURIComponent(this.pageUrl) }),
        })
        this.posterdata.miniQrcode = `${this.$store.getters.domain}${process.env.VUE_APP_API_LITEAPP}/WxMiniAppCode/GetWxaShortCode?appId=${this.$store.getters.appId}&path=${this.pageUrl}&mallId=${this.$store.getters.mid}` //分享链接地址
        this.posterdata.unionQrcode = encodeURIComponent(`${this.$store.getters.domain}v/index/index?mid=${this.$store.getters.mid}&url=${this.pageUrl}`) //非微信环境二维码地址
      },
      closepop: function () {
        this.isShow = false
      },
      onShareTimeline: function () {
        this.closepal()
        let title = this.shareData.title

        if (!title || this.$common.isNullOrEmpty(title)) {
          title = this.detailData.Tuan.Name
        }
        return {
          title: title,
        }
      },
      backToPre: function () {
        const routeUrl = 'v/marketing/tuan/index' //跳转链接
        this.$common.goRoutePage({ url: routeUrl, routeType: 'replace' })
      },

      canclePay() {
        this.pinTuanEndShow = false
      },
    },
  }
</script>
<style lang="scss" scoped>
  /*团购详情*/
  .groupdetail {
    padding-bottom: calc(200rpx + var(--safe-bottom));
    .labeltags {
      position: absolute;
      left: 36rpx;
      bottom: 32rpx;
      .tag {
        background-color: rgba(0, 0, 0, 0.5);
        font-size: 16rpx;
        color: $white;
        padding: 7rpx 20rpx;
        margin-right: 20rpx;
        border-radius: 20rpx;
      }
    }
    .fighting .item .invitebtn {
      margin-top: 10rpx;
    }
  }
  .floatbar {
    position: fixed;
    width: 100%;
    background: #fff7d6;
    color: #c8924b;
    padding: 10rpx 32rpx 11rpx;
    z-index: 1;
    display: flex;
    justify-content: space-between;
    align-items: center;
    bottom: calc(128rpx + var(--safe-bottom));
    .closebtn {
      font-size: 40rpx;
    }
  }
  .toppic {
    position: relative;
    .toppic-banner {
      width: 100%;
    }
    .tag3 {
      left: 32rpx;
      top: 32rpx;
    }
  }
  .limitag {
    display: inline-block;
    font-size: 20rpx;
    color: $white;
    background: $theme-color;
    border-radius: 8rpx;
    line-height: 30rpx;
    height: 32rpx;
    vertical-align: middle;
    margin-top: -7rpx;
    padding: 3rpx 7rpx;
    margin-right: 20rpx;
  }
  .limitags {
    border: 2rpx solid $redtip-color;
    display: inline-block;
    border-radius: 8rpx;
    color: $redtip-color;
    padding: 2rpx 4rpx;
    margin-right: 10rpx;
    font-size: $font-size-base;
  }
  .tag3 {
    position: absolute;
    top: 16rpx;
    left: 16rpx;
    font-size: $h5-font-size;
    color: $white;
    background: rgba(0, 0, 0, 0.5);
    padding: 8rpx 15rpx;
    border-radius: 10rpx;
    text-align: center;
    &::after {
      content: '';
      width: 0;
      height: 0;
      border-top: 16rpx solid rgba(0, 0, 0, 0.5);
      border-left: 16rpx solid transparent;
      display: inline-block;
      position: absolute;
      bottom: -16rpx;
      left: 16rpx;
    }
    &.end::after {
      border-top-color: $theme-color;
    }
    .time .bar {
      color: $theme-color;
      font-size: $h4-font-size;
      font-weight: bold;
      padding: 0 4rpx;
    }
    .time text {
      font-size: $h4-font-size;
      font-weight: bold;
      padding: 0 4rpx;
    }
    &.end {
      background: $theme-color;
      color: $white;
      .time .bar {
        color: $white;
      }
    }
  }
  .groupinfor {
    background-color: $block-bg-white;
    margin-bottom: 16rpx;
    .gtit {
      padding: 40rpx $padlr_normal 38rpx $padlr_normal; //32rpx
      border-bottom: 1rpx $border-gray-color solid;
      .name {
        padding-right: 40rpx;
        line-height: 40rpx;
        font-weight: bold;
      }
      .Spike-state {
        margin-top: 20rpx;
        text {
          color: $theme-color;
          margin-right: 10rpx;
        }
      }
    }
    .sharebar {
      border-left: 1rpx $bg-gray-color solid;
      text-align: center;
      padding-left: 20rpx;
      font-size: $font-size-base;
      color: $gray-500;
      .uicon-share {
        display: block;
        margin-bottom: 4rpx;
        &:before {
          color: $gray-500;
          font-size: $h2-font-size;
        }
      }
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
        /*   #ifdef  H5   */
        width: 95%;
        /*   #endif   */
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
        padding: 0;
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
  .fixed_fight {
    background: $white;
    display: flex;
    justify-content: space-between;
    align-items: center;
    .oldprice {
      text-decoration: line-through;
      flex: 1;
      text-align: right;
      color: $gray-300;
      margin-right: 20rpx;
    }
    .btns {
      display: flex;
      border-radius: 44rpx;
      overflow: hidden;
      line-height: 30rpx;
      .bar {
        padding: 10rpx 32rpx;
        color: $white;
        &:nth-child(1) {
          background-image: linear-gradient(132deg, #fecd56 0%, #ff9f5a 100%);
        }
        &:nth-child(2) {
          background-image: linear-gradient(132deg, #f77404 0%, #f65103 100%);
        }
        &.disabled {
          background-image: linear-gradient(132deg, #d8d8d8 0%, #d8d8d8 100%);
        }
      }
    }
  }
  .flm-footers {
    position: fixed;
    left: 0;
    bottom: 0;
    right: 0;
    padding: 24rpx $padlr_normal; //32rpx
    padding-bottom: calc(24rpx + var(--safe-bottom));
    border-top: 1rpx $border-gray-color solid;
    z-index: 10;
    background-color: $white;
    color: $gray-300;
    padding-top: 26rpx;
    display: flex;
    align-items: center;
    .flm-pay-btn {
      width: 200rpx;
      font-size: 32rpx;
      height: 80rpx;
      line-height: 80rpx;
      color: $white;
      background-image: $btn-bg;
      text-align: center;
      border-radius: 50rpx;
    }
    .linner {
      flex: 1;
      display: flex;
      align-items: center;
      .oprice {
        text-decoration: line-through;
      }
      .soldnum {
        margin-right: 20rpx;
        float: right;
        margin-top: 6rpx;
      }
    }
    .remind_sm_btn {
      background: $lg-btn-bg;
    }
    .remind_hw_btn {
      background: #f9f9f9;
      border: 1rpx #e0e0e0 solid;
      color: $gray-500;
      line-height: 70rpx;
    }
  }
  .pinpop .bar .infor {
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
  }
  .pinpop {
    position: fixed;
    top: 50%;
    left: 50%;
    width: 90%;
    transform: translate(-50%, -50%);
    z-index: 100;
    background: $white;
    border-radius: 32rpx;
    padding: 43rpx 32rpx;
    .tit {
      font-size: 28rpx;
      color: $gray-500;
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
        border-top: 1rpx #f4f4f4 solid;
      }
      .infor {
        font-size: 28rpx;
        color: $gray-500;
        display: inline-block;
        max-width: 50%;
        @extend %ellipsis;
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
          color: $gray-300;
          margin-top: 10rpx;
        }
      }
      .pbtn,
      .bbtn {
        display: inline-block;
        background: $theme-color;
        width: 102rpx;
        line-height: 46rpx;
        color: $white;
        font-size: 20rpx;
        text-align: center;
        border-radius: 24rpx;
        padding: 0;
        margin-top: 10rpx;
        vertical-align: top;
        font-weight: bold;
      }
      .bbtn {
        background: #faf6ee;
        color: $theme-color;
        font-size: 24rpx;
      }
    }
    .memo {
      border-top: 1rpx #f4f4f4 solid;
      padding-top: 30rpx;
      text-align: center;
    }
    .uicon-close {
      position: absolute;
      bottom: -200rpx;
      left: 50%;
      transform: translateX(-50%);
      &:before {
        font-size: 80rpx;
        color: $white;
      }
    }
    .fighting {
      .item {
        box-shadow: none;
        .lattend {
          justify-content: center;
          padding-top: 12rpx;
          height: auto !important;
        }
        .flord image,
        .faudience image {
          width: 96rpx;
          height: 96rpx;
        }
        .flord image {
          margin-top: 20rpx;
          margin-left: -20rpx;
        }
        .faudience .imgs {
          margin-top: 74rpx;
        }
        .faudience {
          top: 0;
        }
        .flord .tag {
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
  .actit {
    font-size: 28rpx;
    color: $gray-500;
    text-align: center;
    margin-top: 20rpx;
  }
  .onlynum {
    font-size: 28rpx;
    color: $gray-300;
    margin-bottom: 68rpx;
    text-align: left;
    padding: 0 88rpx;
    // text-indent:20rpx;
  }
  .s_btn_mg {
    width: 50%;
  }
  .sorrypop {
    text-align: center;
    image {
      width: 217rpx;
      height: 163rpx;
      margin: 108rpx auto 37rpx;
    }
    .txt {
      font-size: 32rpx;
      color: $gray-300;
      margin-bottom: 60rpx;
    }
  }
  .pswiper {
    margin: 0 -32rpx;
    .sitem {
      width: 100%;
      left: 32rpx;
      right: 32rpx;
      margin-bottom: 0;
      padding-bottom: 20rpx;
    }
    .Item {
      width: 100%;
      height: 140rpx !important;
      left: 32rpx;
      right: 32rpx;
      .item {
        margin-bottom: 0;
        padding-bottom: 20rpx;
      }
    }
  }

  .prices .transt,
  .prices .transb {
    display: inline-block;
    transform: rotate(-45deg);
    width: 16rpx;
    height: 16rpx;
    margin-top: 4rpx;
    margin-left: 16rpx;
    border-color: $gray-300;
    vertical-align: middle;
  }
  .prices .transb {
    transform: rotate(135deg);
    margin-top: -10rpx;
    vertical-align: middle;
  }
  .popmask {
    position: fixed;
    top: 0;
    bottom: 0;
    width: 100%;
    background: rgba(0, 0, 0, 0);
  }
  .poplevel {
    position: fixed;
    bottom: calc(109rpx + var(--safe-bottom));
    left: 0;
    right: 0;
    background-color: $white;
    padding: 0 32rpx;
    box-shadow: 0 0 20rpx 5rpx rgba(0, 0, 0, 0.1);
    .tit {
      color: $gray-500;
      font-size: 28rpx;
      font-weight: bold;
      text-align: center;
      padding: 26rpx 0;
    }
    .con {
      color: $gray-300;
      padding: 10rpx 0;
      max-height: 300rpx;
      min-height: 200rpx;
      overflow-y: scroll;
      .bar {
        margin-bottom: 38rpx;
        .levelname {
          font-size: 28rpx;
        }
      }
    }
  }
  .f-bold {
    font-weight: bold;
  }
  .refuse_con {
    /* #ifdef H5 */
    max-width: 90%;
    /* #endif */
    /* #ifndef H5 */
    max-width: 100%;
    /* #endif */
  }

  @keyframes fadeInUp {
    0% {
      transform: translate3d(0, 100%, 0);
    }
    to {
      transform: translateZ(0);
    }
  }
  .fadeInUp {
    animation-name: fadeInUp;
  }
  @keyframes fadeInDown {
    0% {
      transform: translate3d(0, 100%, 0);
    }
    to {
      transform: translateZ(0);
    }
  }
  .fadeInDown {
    animation-name: fadeInDown;
  }
  .animated {
    animation-duration: 0.5s;
    animation-fill-mode: both;
  }
  .activity-con {
    max-height: 400rpx;
    min-height: 220rpx;
    padding: 35rpx;
    margin-bottom: 40rpx;
    .activity-con-tit {
      font-size: 35rpx;
      color: #f4a700;
      font-weight: 600;
      margin: 20rpx 0 0 5rpx;
    }
    .activity-con-des {
      font-size: 30rpx;
      color: $gray-500;
      font-weight: 400;
      margin-top: 10rpx;
    }
  }

  /*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbIiUzQ2lucHV0JTIwY3NzJTIwdDlobFY5JTNFIiwiPG5vIHNvdXJjZT4iXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUE7RUFDRSxnQkFBZ0I7RUFDaEIsdUJBQXVCO0VBQ3ZCLG1CQUFtQixFQUFFOztBQUV2Qix1Q0FBdUM7QUFDdkMsMENBQTBDO0FBQzFDLDJDQUEyQztBQUMzQztFQUNFLGVBQWU7RUFDZixRQUFRO0VBQ1IsU0FBUztFQUNULFVBQVU7RUFDVixnQ0FBZ0M7RUFDaEMsWUFBWTtFQUNaLGdCQUFnQjtFQUNoQixvQkFBb0I7RUFDcEIsb0JBQW9CLEVBQUU7RUFDdEI7SUFDRSxnQkFBZ0I7SUFDaEIsV0FBVztJQUNYLHFCQUFxQixFQUFFO0VBQ3pCO0lBQ0Usa0JBQWtCO0lBQ2xCLGtCQUFrQixFQUFFO0VBQ3RCO0lBQ0Usc0JBQXNCO0lBQ3RCLG1CQUFtQjtJQUNuQixnQkFBZ0IsRUFBRTtJQUNsQjtNQUNFLDhCQUE4QixFQUFFO0lBQ2xDO01BQ0UsZ0JBQWdCO01BQ2hCLFdBQVc7TUFDWCxxQkFBcUI7TUFDckIsY0FBYyxFQUFFO01BQ2hCO1FBQ0UsWUFBWTtRQUNaLGFBQWE7UUFDYixtQkFBbUI7UUFDbkIsbUJBQW1CO1FBQ25CLHNCQUFzQixFQUFFO0lBQzVCO01BQ0UscUJBQXFCO01BQ3JCLG1CQUFtQjtNQUNuQixrQkFBa0IsRUFBRTtNQUNwQjtRQUNFLGdCQUFnQjtRQUNoQixXQUFXO1FBQ1gsaUJBQWlCLEVBQUU7SUFDdkI7O01BRUUscUJBQXFCO01BQ3JCLG1CQUFtQjtNQUNuQixhQUFhO01BQ2Isa0JBQWtCO01BQ2xCLFdBQVc7TUFDWCxnQkFBZ0I7TUFDaEIsa0JBQWtCO01BQ2xCLG9CQUFvQjtNQUNwQixVQUFVO01BQ1YsaUJBQWlCO01BQ2pCLG1CQUFtQjtNQUNuQixpQkFBaUIsRUFBRTtJQUNyQjtNQUNFLG1CQUFtQjtNQUNuQixjQUFjO01BQ2QsZ0JBQWdCLEVBQUU7RUFDdEI7SUFDRSw4QkFBOEI7SUFDOUIsa0JBQWtCO0lBQ2xCLGtCQUFrQixFQUFFO0VBQ3RCO0lBQ0Usa0JBQWtCO0lBQ2xCLGVBQWU7SUFDZixTQUFTO0lBQ1QsMkJBQTJCLEVBQUU7SUFDN0I7TUFDRSxnQkFBZ0I7TUFDaEIsV0FBVyxFQUFFO0VBQ2pCO0lBQ0UsZ0JBQWdCLEVBQUU7SUFDbEI7TUFDRSx1QkFBdUI7TUFDdkIsa0JBQWtCO01BQ2xCLHVCQUF1QixFQUFFO0lBQzNCOztNQUVFLFlBQVk7TUFDWixhQUFhLEVBQUU7SUFDakI7TUFDRSxpQkFBaUI7TUFDakIsbUJBQW1CLEVBQUU7SUFDdkI7TUFDRSxpQkFBaUIsRUFBRTtJQUNyQjtNQUNFLE1BQU0sRUFBRTtJQUNWO01BQ0UsWUFBWTtNQUNaLGFBQWE7TUFDYixrQkFBa0I7TUFDbEIsZ0JBQWdCO01BQ2hCLG1CQUFtQjtNQUNuQixtQkFBbUIsRUFBRTtNQUNyQjtRQUNFLGNBQWM7UUFDZCxtQkFBbUIsRUFBRTs7QUFFN0I7RUFDRSxnQkFBZ0I7RUFDaEIsV0FBVztFQUNYLGtCQUFrQjtFQUNsQixpQkFBaUIsRUFBRTs7QUFFckI7RUFDRSxnQkFBZ0I7RUFDaEIsV0FBVztFQUNYLG9CQUFvQjtFQUNwQixnQkFBZ0I7RUFDaEIsZ0JBQWdCLEVBQUU7O0FBRXBCO0VBQ0UsVUFBVSxFQUFFOztBQUVkO0VBQ0Usa0JBQWtCLEVBQUU7RUFDcEI7SUFDRSxhQUFhO0lBQ2IsY0FBYztJQUNkLHlCQUF5QixFQUFFO0VBQzdCO0lBQ0UsZ0JBQWdCO0lBQ2hCLFdBQVc7SUFDWCxvQkFBb0IsRUFBRTs7QUFFMUI7RUFDRSxnQkFBZ0IsRUFBRTtFQUNsQjtJQUNFLG9DQUFvQztJQUNwQyxXQUFXO0lBQ1gsWUFBWSxFQUFFO0lBQ2Q7TUFDRSx5QkFBeUI7TUFDekIsZ0JBQWdCO01BQ2hCLHFCQUFxQixFQUFFOztBQUU3Qjs7RUFFRSxxQkFBcUI7RUFDckIseUJBQXlCO0VBQ3pCLFlBQVk7RUFDWixhQUFhO0VBQ2IsZ0JBQWdCO0VBQ2hCLGtCQUFrQjtFQUNsQixrQkFBa0I7RUFDbEIsc0JBQXNCLEVBQUU7O0FBRTFCO0VBQ0UseUJBQXlCO0VBQ3pCLGtCQUFrQjtFQUNsQixzQkFBc0IsRUFBRTs7QUFFMUI7RUFDRSxlQUFlO0VBQ2YsTUFBTTtFQ3BLUixvQkFBQTtFQUFBLGlEQUFBO0VBQUEsNENBQUE7RUFBQSxnQkFBQTtFRHFLRSxTQUFTO0VBQ1QsV0FBVztFQUNYLDRCQUE0QixFQUFFOztBQUVoQztFQUNFLGVBQWU7RUFDZix5Q0FBeUM7RUFDekMsT0FBTztFQUNQLFFBQVE7RUFDUixzQkFBc0I7RUFDdEIsZ0JBQWdCO0VBQ2hCLDZDQUE2QyxFQUFFO0VBQy9DO0lBQ0UsaUJBQWlCLEVBQUU7RUFDckI7SUFDRSxnQkFBZ0I7SUFDaEIsY0FBYztJQUNkLHNCQUFzQjtJQUN0QixzQkFBc0IsRUFBRTtFQUMxQjtJQUNFLFdBQVc7SUFDWCxnQkFBZ0I7SUFDaEIsaUJBQWlCO0lBQ2pCLGtCQUFrQjtJQUNsQixnQkFBZ0IsRUFBRTtFQUNwQjtJQUNFLFdBQVc7SUFDWCxnQkFBZ0I7SUFDaEIsa0JBQWtCO0lBQ2xCLGtCQUFrQjtJQUNsQixrQkFBa0IsRUFBRTtJQUNwQjtNQUNFLG9CQUFvQixFQUFFO01BQ3RCO1FBQ0UsZ0JBQWdCLEVBQUU7O0FBRTFCO0VBQ0UsaUJBQWlCLEVBQUU7O0FBRXJCO0VBQ0U7SUFDRSxrQ0FBa0MsRUFBRTtFQUN0QztJQUNFLHdCQUF3QixFQUFFLEVBQUU7O0FBRWhDO0VBQ0Usd0JBQXdCLEVBQUU7O0FBRTVCO0VBQ0U7SUFDRSxrQ0FBa0MsRUFBRTtFQUN0QztJQUNFLHdCQUF3QixFQUFFLEVBQUU7O0FBRWhDO0VBQ0UsMEJBQTBCLEVBQUU7O0FBRTlCO0VBQ0Usd0JBQXdCO0VBQ3hCLHlCQUF5QixFQUFFIiwiZmlsZSI6InRvLmNzcyIsInNvdXJjZXNDb250ZW50IjpbIi5waW5wb3AgLmJhciAuaW5mb3Ige1xuICBvdmVyZmxvdzogaGlkZGVuO1xuICB0ZXh0LW92ZXJmbG93OiBlbGxpcHNpcztcbiAgd2hpdGUtc3BhY2U6IG5vd3JhcDsgfVxuXG5AaW1wb3J0ICcuLi8uLi8uLi9zdGF0aWMvYXNzZXQvc21jZm9udCc7XG5AaW1wb3J0ICcuLi8uLi8uLi9zdGF0aWMvYXNzZXQvc21jZm9udF92Mic7XG5AaW1wb3J0ICcuLi8uLi8uLi9zdGF0aWMvYXNzZXQvc21jX2dyb3Vwb24nO1xuLnBpbnBvcCB7XG4gIHBvc2l0aW9uOiBmaXhlZDtcbiAgdG9wOiA1MCU7XG4gIGxlZnQ6IDUwJTtcbiAgd2lkdGg6IDkwJTtcbiAgdHJhbnNmb3JtOiB0cmFuc2xhdGUoLTUwJSwgLTUwJSk7XG4gIHotaW5kZXg6IDEwMDtcbiAgYmFja2dyb3VuZDogI2ZmZjtcbiAgYm9yZGVyLXJhZGl1czogMzJycHg7XG4gIHBhZGRpbmc6IDQzcnB4IDMycnB4OyB9XG4gIC5waW5wb3AgLnRpdCB7XG4gICAgZm9udC1zaXplOiAyOHJweDtcbiAgICBjb2xvcjogIzQ0NDtcbiAgICBwYWRkaW5nLWJvdHRvbTogNDBycHg7IH1cbiAgLnBpbnBvcCAuY29uIHtcbiAgICBtYXgtaGVpZ2h0OiA2MDBycHg7XG4gICAgb3ZlcmZsb3cteTogc2Nyb2xsOyB9XG4gIC5waW5wb3AgLmJhciB7XG4gICAganVzdGlmeS1jb250ZW50OiBjZXRlcjtcbiAgICBhbGlnbi1pdGVtczogY2VudGVyO1xuICAgIHBhZGRpbmc6IDMycnB4IDA7IH1cbiAgICAucGlucG9wIC5iYXI6bm90KDpmaXJzdC1jaGlsZCkge1xuICAgICAgYm9yZGVyLXRvcDogMXJweCAjZjRmNGY0IHNvbGlkOyB9XG4gICAgLnBpbnBvcCAuYmFyIC5pbmZvciB7XG4gICAgICBmb250LXNpemU6IDI4cnB4O1xuICAgICAgY29sb3I6ICM0NDQ7XG4gICAgICBkaXNwbGF5OiBpbmxpbmUtYmxvY2s7XG4gICAgICBtYXgtd2lkdGg6IDUwJTsgfVxuICAgICAgLnBpbnBvcCAuYmFyIC5pbmZvciBpbWFnZSB7XG4gICAgICAgIHdpZHRoOiA2NHJweDtcbiAgICAgICAgaGVpZ2h0OiA2NHJweDtcbiAgICAgICAgYm9yZGVyLXJhZGl1czogMTAwJTtcbiAgICAgICAgbWFyZ2luLXJpZ2h0OiAxM3JweDtcbiAgICAgICAgdmVydGljYWwtYWxpZ246IG1pZGRsZTsgfVxuICAgIC5waW5wb3AgLmJhciAubGFzdCB7XG4gICAgICBkaXNwbGF5OiBpbmxpbmUtYmxvY2s7XG4gICAgICBtYXJnaW4tcmlnaHQ6IDMycnB4O1xuICAgICAgdGV4dC1hbGlnbjogY2VudGVyOyB9XG4gICAgICAucGlucG9wIC5iYXIgLmxhc3QgLnRpbWUge1xuICAgICAgICBmb250LXNpemU6IDIwcnB4O1xuICAgICAgICBjb2xvcjogIzk5OTtcbiAgICAgICAgbWFyZ2luLXRvcDogMTBycHg7IH1cbiAgICAucGlucG9wIC5iYXIgLnBidG4sXG4gICAgLnBpbnBvcCAuYmFyIC5iYnRuIHtcbiAgICAgIGRpc3BsYXk6IGlubGluZS1ibG9jaztcbiAgICAgIGJhY2tncm91bmQ6ICNmNWE2MjM7XG4gICAgICB3aWR0aDogMTAycnB4O1xuICAgICAgbGluZS1oZWlnaHQ6IDQ2cnB4O1xuICAgICAgY29sb3I6ICNmZmY7XG4gICAgICBmb250LXNpemU6IDIwcnB4O1xuICAgICAgdGV4dC1hbGlnbjogY2VudGVyO1xuICAgICAgYm9yZGVyLXJhZGl1czogMjRycHg7XG4gICAgICBwYWRkaW5nOiAwO1xuICAgICAgbWFyZ2luLXRvcDogMTBycHg7XG4gICAgICB2ZXJ0aWNhbC1hbGlnbjogdG9wO1xuICAgICAgZm9udC13ZWlnaHQ6IGJvbGQ7IH1cbiAgICAucGlucG9wIC5iYXIgLmJidG4ge1xuICAgICAgYmFja2dyb3VuZDogI2ZhZjZlZTtcbiAgICAgIGNvbG9yOiAjZjVhNjIzO1xuICAgICAgZm9udC1zaXplOiAyNHJweDsgfVxuICAucGlucG9wIC5tZW1vIHtcbiAgICBib3JkZXItdG9wOiAxcnB4ICNmNGY0ZjQgc29saWQ7XG4gICAgcGFkZGluZy10b3A6IDMwcnB4O1xuICAgIHRleHQtYWxpZ246IGNlbnRlcjsgfVxuICAucGlucG9wIC5TaWNvbi1jbG9zZSB7XG4gICAgcG9zaXRpb246IGFic29sdXRlO1xuICAgIGJvdHRvbTogLTIwMHJweDtcbiAgICBsZWZ0OiA1MCU7XG4gICAgdHJhbnNmb3JtOiB0cmFuc2xhdGVYKC01MCUpOyB9XG4gICAgLnBpbnBvcCAuU2ljb24tY2xvc2U6YmVmb3JlIHtcbiAgICAgIGZvbnQtc2l6ZTogODBycHg7XG4gICAgICBjb2xvcjogI2ZmZjsgfVxuICAucGlucG9wIC5maWdodGluZyAuaXRlbSB7XG4gICAgYm94LXNoYWRvdzogbm9uZTsgfVxuICAgIC5waW5wb3AgLmZpZ2h0aW5nIC5pdGVtIC5sYXR0ZW5kIHtcbiAgICAgIGp1c3RpZnktY29udGVudDogY2VudGVyO1xuICAgICAgcGFkZGluZy10b3A6IDEycnB4O1xuICAgICAgaGVpZ2h0OiBhdXRvICFpbXBvcnRhbnQ7IH1cbiAgICAucGlucG9wIC5maWdodGluZyAuaXRlbSAuZmxvcmQgaW1hZ2UsXG4gICAgLnBpbnBvcCAuZmlnaHRpbmcgLml0ZW0gLmZhdWRpZW5jZSBpbWFnZSB7XG4gICAgICB3aWR0aDogOTZycHg7XG4gICAgICBoZWlnaHQ6IDk2cnB4OyB9XG4gICAgLnBpbnBvcCAuZmlnaHRpbmcgLml0ZW0gLmZsb3JkIGltYWdlIHtcbiAgICAgIG1hcmdpbi10b3A6IDIwcnB4O1xuICAgICAgbWFyZ2luLWxlZnQ6IC0yMHJweDsgfVxuICAgIC5waW5wb3AgLmZpZ2h0aW5nIC5pdGVtIC5mYXVkaWVuY2UgLmltZ3Mge1xuICAgICAgbWFyZ2luLXRvcDogNzRycHg7IH1cbiAgICAucGlucG9wIC5maWdodGluZyAuaXRlbSAuZmF1ZGllbmNlIHtcbiAgICAgIHRvcDogMDsgfVxuICAgIC5waW5wb3AgLmZpZ2h0aW5nIC5pdGVtIC5mbG9yZCAudGFnIHtcbiAgICAgIHdpZHRoOiA5OHJweDtcbiAgICAgIGhlaWdodDogNTJycHg7XG4gICAgICBsaW5lLWhlaWdodDogNTJycHg7XG4gICAgICBmb250LXNpemU6IDM0cnB4O1xuICAgICAgYm9yZGVyLXJhZGl1czogOHJweDtcbiAgICAgIG1hcmdpbi1sZWZ0OiAtMjBycHg7IH1cbiAgICAgIC5waW5wb3AgLmZpZ2h0aW5nIC5pdGVtIC5mbG9yZCAudGFnOmFmdGVyIHtcbiAgICAgICAgYm90dG9tOiAtMThycHg7XG4gICAgICAgIGJvcmRlci13aWR0aDogMTBycHg7IH1cblxuLmFjdGl0IHtcbiAgZm9udC1zaXplOiAyOHJweDtcbiAgY29sb3I6ICM0NDQ7XG4gIHRleHQtYWxpZ246IGNlbnRlcjtcbiAgbWFyZ2luLXRvcDogMjBycHg7IH1cblxuLm9ubHludW0ge1xuICBmb250LXNpemU6IDI4cnB4O1xuICBjb2xvcjogIzk5OTtcbiAgbWFyZ2luLWJvdHRvbTogNjhycHg7XG4gIHRleHQtYWxpZ246IGxlZnQ7XG4gIHBhZGRpbmc6IDAgODhycHg7IH1cblxuLnNfYnRuX21nIHtcbiAgd2lkdGg6IDUwJTsgfVxuXG4uc29ycnlwb3Age1xuICB0ZXh0LWFsaWduOiBjZW50ZXI7IH1cbiAgLnNvcnJ5cG9wIGltYWdlIHtcbiAgICB3aWR0aDogMjE3cnB4O1xuICAgIGhlaWdodDogMTYzcnB4O1xuICAgIG1hcmdpbjogMTA4cnB4IGF1dG8gMzdycHg7IH1cbiAgLnNvcnJ5cG9wIC50eHQge1xuICAgIGZvbnQtc2l6ZTogMzJycHg7XG4gICAgY29sb3I6ICM5OTk7XG4gICAgbWFyZ2luLWJvdHRvbTogNjBycHg7IH1cblxuLnBzd2lwZXIge1xuICBtYXJnaW46IDAgLTMycnB4OyB9XG4gIC5wc3dpcGVyIC5JdGVtIHtcbiAgICB3aWR0aDogY2FsYygxMDAlIC0gNjRycHgpICFpbXBvcnRhbnQ7XG4gICAgbGVmdDogMzJycHg7XG4gICAgcmlnaHQ6IDMycnB4OyB9XG4gICAgLnBzd2lwZXIgLkl0ZW0gLml0ZW0ge1xuICAgICAgaGVpZ2h0OiAxNDBycHggIWltcG9ydGFudDtcbiAgICAgIG1hcmdpbi1ib3R0b206IDA7XG4gICAgICBwYWRkaW5nLWJvdHRvbTogMjBycHg7IH1cblxuLnByaWNlcyAudHJhbnN0LFxuLnByaWNlcyAudHJhbnNiIHtcbiAgZGlzcGxheTogaW5saW5lLWJsb2NrO1xuICB0cmFuc2Zvcm06IHJvdGF0ZSgtNDVkZWcpO1xuICB3aWR0aDogMTZycHg7XG4gIGhlaWdodDogMTZycHg7XG4gIG1hcmdpbi10b3A6IDRycHg7XG4gIG1hcmdpbi1sZWZ0OiAxNnJweDtcbiAgYm9yZGVyLWNvbG9yOiAjOTk5O1xuICB2ZXJ0aWNhbC1hbGlnbjogbWlkZGxlOyB9XG5cbi5wcmljZXMgLnRyYW5zYiB7XG4gIHRyYW5zZm9ybTogcm90YXRlKDEzNWRlZyk7XG4gIG1hcmdpbi10b3A6IC0xMHJweDtcbiAgdmVydGljYWwtYWxpZ246IG1pZGRsZTsgfVxuXG4ucG9wbWFzayB7XG4gIHBvc2l0aW9uOiBmaXhlZDtcbiAgdG9wOiAwO1xuICBib3R0b206IDA7XG4gIHdpZHRoOiAxMDAlO1xuICBiYWNrZ3JvdW5kOiByZ2JhKDAsIDAsIDAsIDApOyB9XG5cbi5wb3BsZXZlbCB7XG4gIHBvc2l0aW9uOiBmaXhlZDtcbiAgYm90dG9tOiBjYWxjKDEwOXJweCArIHZhcigtLXNhZmUtYm90dG9tKSk7XG4gIGxlZnQ6IDA7XG4gIHJpZ2h0OiAwO1xuICBiYWNrZ3JvdW5kLWNvbG9yOiAjZmZmO1xuICBwYWRkaW5nOiAwIDMycnB4O1xuICBib3gtc2hhZG93OiAwIDAgMjBycHggNXJweCByZ2JhKDAsIDAsIDAsIDAuMSk7IH1cbiAgLnBvcGxldmVsIC5TaWNvbi1jaGVja2VyIHtcbiAgICBtYXJnaW4tdG9wOiAtOHJweDsgfVxuICAucG9wbGV2ZWwgLlNpY29uLWNoZWNrZXI6YmVmb3JlIHtcbiAgICBmb250LXNpemU6IDIycnB4O1xuICAgIGNvbG9yOiAjNDViYjQ0O1xuICAgIG1hcmdpbjogMCA2cnB4IDAgMTBycHg7XG4gICAgdmVydGljYWwtYWxpZ246IG1pZGRsZTsgfVxuICAucG9wbGV2ZWwgLnRpdCB7XG4gICAgY29sb3I6ICM0NDQ7XG4gICAgZm9udC1zaXplOiAyOHJweDtcbiAgICBmb250LXdlaWdodDogYm9sZDtcbiAgICB0ZXh0LWFsaWduOiBjZW50ZXI7XG4gICAgcGFkZGluZzogMjZycHggMDsgfVxuICAucG9wbGV2ZWwgLmNvbiB7XG4gICAgY29sb3I6ICM5OTk7XG4gICAgcGFkZGluZzogMTBycHggMDtcbiAgICBtYXgtaGVpZ2h0OiAzMDBycHg7XG4gICAgbWluLWhlaWdodDogMjAwcnB4O1xuICAgIG92ZXJmbG93LXk6IHNjcm9sbDsgfVxuICAgIC5wb3BsZXZlbCAuY29uIC5iYXIge1xuICAgICAgbWFyZ2luLWJvdHRvbTogMzhycHg7IH1cbiAgICAgIC5wb3BsZXZlbCAuY29uIC5iYXIgLmxldmVsbmFtZSB7XG4gICAgICAgIGZvbnQtc2l6ZTogMjhycHg7IH1cblxuLmYtYm9sZCB7XG4gIGZvbnQtd2VpZ2h0OiBib2xkOyB9XG5cbkBrZXlmcmFtZXMgZmFkZUluVXAge1xuICAwJSB7XG4gICAgdHJhbnNmb3JtOiB0cmFuc2xhdGUzZCgwLCAxMDAlLCAwKTsgfVxuICB0byB7XG4gICAgdHJhbnNmb3JtOiB0cmFuc2xhdGVaKDApOyB9IH1cblxuLmZhZGVJblVwIHtcbiAgYW5pbWF0aW9uLW5hbWU6IGZhZGVJblVwOyB9XG5cbkBrZXlmcmFtZXMgZmFkZUluRG93biB7XG4gIDAlIHtcbiAgICB0cmFuc2Zvcm06IHRyYW5zbGF0ZTNkKDAsIDEwMCUsIDApOyB9XG4gIHRvIHtcbiAgICB0cmFuc2Zvcm06IHRyYW5zbGF0ZVooMCk7IH0gfVxuXG4uZmFkZUluRG93biB7XG4gIGFuaW1hdGlvbi1uYW1lOiBmYWRlSW5Eb3duOyB9XG5cbi5hbmltYXRlZCB7XG4gIGFuaW1hdGlvbi1kdXJhdGlvbjogMC41cztcbiAgYW5pbWF0aW9uLWZpbGwtbW9kZTogYm90aDsgfVxuIixudWxsXX0= */
</style>
