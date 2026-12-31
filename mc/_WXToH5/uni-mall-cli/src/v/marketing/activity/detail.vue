<template>
  <view>
    <mc-head title="活动详情"></mc-head>
    <view class="activityDetail pagebottomS2" :style="'padding-top:' + navigationBarHeight + 'px'">
      <view class="actt">
        <view class="toppic">
          <image class="toppic-banner" v-if="!activityInfo.VideoUrl" :src="activityInfo.Photo"></image>
          <video
            class="toppic-banner"
            id="video"
            v-if="activityInfo.VideoUrl"
            :enable-progress-gesture="false"
            :src="activityInfo.VideoUrl"
            :poster="activityInfo.Photo"
            object-fit="contain"
            controls
            show-progress
            show-center-play-btn
            show-mute-btn
          ></video>
          <view class="tags" v-if="activityInfo.ActLabels && activityInfo.ActLabels.length">
            <view class="item" v-for="(item, idx) in activityInfo.ActLabels" :key="idx">{{ item }}</view>
          </view>
        </view>
        <view class="actt-desc">
          <view class="inforbox dis_flex">
            <view class="title box_flex">
              <view class="title-h4 font18">{{ activityInfo.Name }}</view>
              <view class="title-p font14 f_color999">{{ activityInfo.SubTitle }}</view>
            </view>
            <mc-share btntype="2" shareType="normal" :shareDataGlobal="shareData" v-if="activityInfo.IsSupportAppletShare">
              <view hover-class="none" class="sharefield">
                <view class="uiconfont uicon-share"></view>
                <text>分享</text>
              </view>
            </mc-share>
          </view>
          <view class="actt-rule-box">
            <view class="actt-desc-rule font14">
              <!-- <text class="rule-label">活动时间：</text> -->
              <image class="rule-img" src="https://i1.mallcoo.cn/sp_mall/720dfc47-689f-4bed-8be4-551cec8cda1f.png"></image>
              <text class="rule-span">{{ activityInfo.time }}</text>
            </view>
            <view class="actt-desc-rule font14" v-if="activityInfo.ActAddress">
              <image class="rule-img" src="https://i1.mallcoo.cn/sp_mall/81bfl909-fca0-4b09-a32a-4a896209ffd8.png"></image>
              <text class="rule-span">{{ activityInfo.ActAddress }}</text>
            </view>
            <view class="actt-desc-rule font14" v-if="activityInfo.IsNeedCardType">
              <image class="rule-img" src="https://i1.mallcoo.cn/sp_mall/7207faef-7dcf-4777-b69d-3e574c339559.png"></image>
              <text class="rule-span">{{ activityInfo.mallCardTypeNameStr }}</text>
            </view>
            <view class="actt-desc-rule font14" v-if="activityInfo.IsNeedSignUp">
              <!-- <text class="rule-label">活动名额：</text> -->
              <image class="rule-img" src="https://i1.mallcoo.cn/sp_mall/7905f039-6d51-42ae-abb2-b026b1b0a872.png"></image>
              <view class="imgs" v-if="activityInfo.AvatarList && activityInfo.AvatarList.length > 0">
                <template v-for="(item, index) in activityInfo.AvatarList">
                  <image data-idx="index" :key="index" :src="item"></image>
                </template>
              </view>
              <text class="rule-span">{{ activityInfo.actNumber }}</text>
            </view>
          </view>
        </view>
      </view>
      <view class="prodetail_inner">
        <view class="acttfield">
          <view class="actt-tit font16">活动详情</view>
          <view class="xheditorReset">
            <mc-richtext :text="activityInfo.Article"></mc-richtext>
          </view>
        </view>
        <view class="acttfield">
          <view class="actt-tit font16">活动规则</view>
          <view class="xheditorReset xheditorBreak">
            <text>{{ activityInfo.Pact }}</text>
          </view>
        </view>
        <view class="acttfield" :style="'display:' + div_signUpInfo + ';'">
          <view class="actt-tit font16">报名说明</view>
          <view class="xheditorReset xheditorBreak" :style="'display:' + p_AuditInfo + ';'">
            <text class="rule-label">审核要求：</text>
            <text class="rule-span">报名后需要通过审核才能参加活动</text>
          </view>
          <view class="xheditorReset xheditorBreak" :style="'display:' + p_DeductionBonusInfo + ';'">
            <text class="rule-label">报名要求：{{ spanSignUp }}</text>
            <!-- <text class="rule-span"></text>
            <text class="rule-span" :style="'display:' + span_DeductionBonus + ';'">{{ activityInfo.DeductionBonus }}</text>
            <text class="rule-span" :style="'display:' + span_DeductionBonusUnit + ';'">{{ span_DeductionBonusUnitDec }}</text>
            <text class="rule-span" :style="'display:' + span_DeductionPrice + ';'">{{ activityInfo.PayAmount }}</text>
            <text class="rule-span" :style="'display:' + span_DeductionPriceUnit + ';'">元</text>
            <text class="rule-span" :style="'display:' + span_DeductionBonus2 + ';'">{{ span_DeductionBonus2Dec }}</text> -->
          </view>
          <view class="xheditorReset xheditorBreak" :style="'display:' + p_ConditionInfo + ';'">
            <text class="rule-label">报名条件：</text>
            <text class="rule-span">{{ activityInfo.conditionDesc }}</text>
          </view>
        </view>
      </view>
    </view>

    <view class="flm-footer" v-if="activityInfo.IsNeedSignUp">
      <view class="tip" v-if="activityInfo.isShowUserSignLimit">已达报名人次上限</view>
      <view class="flm-footer-signup">
        <button :class="'acct-btn font16 ' + btnStartStyle" @tap="tapProxy" data-tap="startTap" :data-msgkey="startMsgkey" :style="'display:' + btnStart + ';'">{{ btnStartDec }}</button>
        <!-- 卡等级优惠价格展示 -->
        <view class="flm-footer-points" v-if="activityInfo.IsOpenMemberPrice && selectedMemberPrice">
          <text class="flm-footer-points-num" v-if="selectedMemberPrice.DeductionBonus">{{ selectedMemberPrice.DeductionBonus }}</text>
          <text v-if="selectedMemberPrice.DeductionBonus">{{ jifen }}</text>
          <text v-if="selectedMemberPrice.DeductionBonus && selectedMemberPrice.PayAmount"> + </text>
          <text class="flm-footer-points-num" v-if="selectedMemberPrice.PayAmount">{{ selectedMemberPrice.PayAmount }}</text>
          <text v-if="selectedMemberPrice.PayAmount">元</text>
          <text class="flm-footer-points-num" v-if="!selectedMemberPrice.DeductionBonus && !selectedMemberPrice.PayAmount">免费报名</text>
        </view>
        <!-- 默认价格展示（非卡等级优惠时） -->
        <view class="flm-footer-points" v-else>
          <text class="flm-footer-points-num" :style="'display:' + freeOrScore + ';'">{{ freeOrScoreDec }}</text>
          <text :style="'display:' + scoreUnit + ';'">{{ scoreUnitDec }}</text>
          <text class="flm-footer-points-num" :style="'display:' + price + ';'">{{ activityInfo.PayAmount }}</text>
          <text :style="'display:' + priceUnit + ';'">元</text>
        </view>
      </view>
      <!-- 卡等级选择器（底部展示当前选中的卡） -->
      <view class="member-price-bar" v-if="activityInfo.IsOpenMemberPrice" @tap="toggleMemberPriceList">
        <view class="member-price-bar-col">
          <view class="member-price-bar-left">
            <text class="member-card-name">{{ selectedMemberPrice ? selectedMemberPrice.MemberName : '会员优惠价' }}</text>
            <view :class="'member-price-arrow ' + (showMemberPriceList ? 'up' : '')"></view>
          </view>
          <view class="member-price-bar-origin" v-if="selectedMemberPrice">
            <text class="origin-price-text">{{ memberPriceOriginText }}</text>
          </view>
        </view>
      </view>
    </view>
    <view class="flm-footer" v-if="activityInfo.IsShowActivityRemindBtn">
      <view class="flm-footer-signup">
        <button class="acct-btn font16" @tap="tapProxy" data-tap="activityRemind" data-msgkey="1001">活动开始提醒</button>
      </view>
    </view>
    <!-- 卡等级优惠弹出列表 -->
    <view class="member-price-mask" v-if="showMemberPriceList" @tap="closeMemberPriceList"></view>
    <view :class="'member-price-popup ' + (showMemberPriceList ? 'show' : '')">
      <view class="member-price-popup-header">
        <view class="member-price-popup-close" @tap="closeMemberPriceList">
          <view class="member-price-arrow"></view>
        </view>
        <view class="member-price-popup-title">会员卡级优惠</view>
        <view class="member-price-popup-origin">原价：{{ memberPriceOriginText }}</view>
      </view>
      <scroll-view scroll-y class="member-price-popup-list">
        <view
          v-for="(item, index) in activityInfo.MemberPriceList"
          :key="item.MemberID"
          :class="'member-price-item ' + (item.MemberID == selectedMemberPriceId ? 'selected' : '') + ' ' + (item.Disabled ? 'disabled' : '')"
          @tap="item.Disabled ? null : selectMemberPrice($event)"
          :data-index="index"
        >
          <view class="member-price-item-left">
            <view class="member-price-item-info">
              <text class="member-price-item-name">{{ item.MemberName }}</text>
              <text class="member-price-item-tag" v-if="activityInfo.DisabledReason && item.MemberID == selectedMemberPriceId">{{ activityInfo.DisabledReason || '12' }}</text>
            </view>
          </view>
          <view class="member-price-item-right">
            <block v-if="!item.Disabled">
              <text class="member-price-item-price" v-if="item.DeductionBonus">{{ item.DeductionBonus }}</text>
              <text class="member-price-item-unit" v-if="item.DeductionBonus">{{ jifen }}</text>
              <text class="member-price-item-unit" v-if="item.DeductionBonus && item.PayAmount"> + </text>
              <text class="member-price-item-price" v-if="item.PayAmount">{{ item.PayAmount }}</text>
              <text class="member-price-item-unit" v-if="item.PayAmount">元</text>
              <text class="member-price-item-price free" v-if="!item.DeductionBonus && !item.PayAmount">免费报名</text>
            </block>
            <block v-else>
              <text class="member-price-item-price disabled-price" v-if="item.DeductionBonus">{{ item.DeductionBonus }}</text>
              <text class="member-price-item-unit disabled-price" v-if="item.DeductionBonus">{{ jifen }}</text>
              <text class="member-price-item-unit disabled-price" v-if="item.DeductionBonus && item.PayAmount"> + </text>
              <text class="member-price-item-price disabled-price" v-if="item.PayAmount">{{ item.PayAmount }}</text>
              <text class="member-price-item-unit disabled-price" v-if="item.PayAmount">元</text>
            </block>
          </view>
          <view class="member-price-item-check" v-if="item.MemberID == selectedMemberPriceId"></view>
        </view>
      </scroll-view>
    </view>
    <!-- 防刷图形验证码 -->
    <view class="veribox-mask" v-if="showCaptchkey" @tap="captchkeyCancel">
      <view class="veribox" @tap.stop>
        <view class="veribox-title">输入验证码</view>
        <view class="inner">
          <input type="text" @input="captchTextarea" placeholder="右侧验证符" :focus="showCaptchkey" />
          <image @tap="refreshCaptch" :src="codeImage" mode="widthFix"></image>
        </view>
        <view class="veribox-btns">
          <view class="veribox-btn cancel" @tap="captchkeyCancel">取消</view>
          <view class="veribox-btn confirm" @tap="captchkeyConfirm">提交</view>
        </view>
      </view>
    </view>
    <!--mc-poppay组件-->
    <mc-poppay @closeCB="closepay" ref="popPay"></mc-poppay>
    <mc-modal ref="showDiscountMcModal">
      <view class="result">
        <view class="infoendMain">
          <view class="infoend-top">
            <!--失败时加infoend-fail-->
            <view class="infoend-top-img"></view>
            <text class="infoend-statu">{{ signUpTitle }}</text>
            <text class="f_color999 font14">{{ signUpResult }}</text>
          </view>
        </view>
      </view>
    </mc-modal>
    <!-- 支付确认弹窗 -->
    <mc-alert :isShow="scorePayPop">
      <view class="main main2">
        <view class="title">活动报名需支付</view>
        <view class="main-content">
          <view class="text1">
            <text class="f1">{{ freeOrScoreDec }}</text>
            <text class="f2">{{ jifen }}</text>
          </view>
        </view>
        <view class="bottom-btn">
          <view class="left-btn" @tap="scorePayCancel">取消</view>
          <view class="right-btn" @tap="scorePayConfirm">确认支付</view>
        </view>
      </view>
    </mc-alert>
  </view>
</template>

<script>
  import Storage from '@/libs/utils/util/storage'
  export default {
    data() {
      return {
        promotionID: -1,
        promotionStartTime: '',
        //活动开始时间
        div_signUpInfo: 'none',
        //报名说明是否隐藏
        p_AuditInfo: 'none',
        //审核要求是否隐藏
        p_DeductionBonusInfo: 'none',
        //报名要求是否隐藏
        p_ConditionInfo: 'none',
        //报名条件是否隐藏
        span_DeductionBonus: 'block',
        span_DeductionBonusUnit: 'none',
        span_DeductionPrice: 'none',
        span_DeductionPriceUnit: 'none',
        span_DeductionBonus2: 'none',
        btnStart: 'none',
        freeOrScore: '',
        scoreUnit: 'none',
        price: 'none',
        priceUnit: 'none',
        btnStartStyle: '',
        scoreUnitDec: '积分+ ',
        freeOrScoreDec: '免费参与',
        btnStartDec: '立即报名',
        spanSignUp: '报名需扣减',
        span_DeductionBonus2Dec: '，若未通过审核，则会返还积分',
        span_DeductionBonusUnitDec: '积分+',
        activityInfo: {
          Photo: '',
          Name: '',
          SubTitle: '',
          time: '',
          actNumber: '',
          IsNeedSignUp: false,
          IsHideActivityQuota: false,
          Article: '',
          Pact: '',
          DeductionBonus: '',
          PayAmount: '',
          conditionDesc: '',
          isShowUserSignLimit: false,
        },
        beginShare: false,
        isLogin: false,
        signUpTitle: '提交成功',
        scorePayPop: false,
        onlyScore: false,
        signUpResult: '',
        customdata: '',
        jifen: '',
        isCanSignUp: false,
        signUpDetail: '',
        signResult: '',
        shareData: {},
        posterdata: {}, //海报分享数据
        authApplyId: '',
        subscribeMessageConfig: [
          {
            msgkey: 1000,
            template: null,
          },
          {
            msgkey: 1001,
            template: null,
          },
          {
            msgkey: 1002,
            template: null,
          },
        ],
        showCaptchkey: false,
        codeImage: '',
        imageKeyword: '',
        inputText: '',
        showMemberPriceList: false,
        selectedMemberPrice: null,
        selectedMemberPriceId: '',
        memberPriceOriginText: '',
      }
    },

    components: {},
    props: {},

    computed: {
      startMsgkey() {
        if (this.btnStartDec === '立即报名') return 1002
        if (this.btnStartDec === '报名开始提醒') return 1000
        return ''
      },
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.jifen = this.$store.getters.ext.jifen
      this.scoreUnitDec = this.$store.getters.ext.jifen + '+'
      this.span_DeductionBonus2Dec = '，若未通过审核，则会返还' + this.$store.getters.ext.jifen
      this.span_DeductionBonusUnitDec = this.$store.getters.ext.jifen + '+'
      this.options = this.$Route.query
      this.promotionID = this.options.id || -1
      if (this.options.mallId && this.options.mallId != this.$store.getters.mid) {
        this.$common.setCookie('selectMallId', this.options.mallId)
        this.$store.commit('base/setMid', this.options.mallId)
      }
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
      this.isCanSignUp = false
      this.getActivityInfo()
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
    onReachBottom: function () {},

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
      return this.shareData
    },
    methods: {
      async getActivityInfo() {
        let div_signUpInfo = this.div_signUpInfo
        let p_AuditInfo = this.p_AuditInfo
        let p_DeductionBonusInfo = this.p_DeductionBonusInfo
        let p_ConditionInfo = this.p_ConditionInfo
        let span_DeductionBonus = this.span_DeductionBonus
        let span_DeductionBonusUnit = this.span_DeductionBonusUnit
        let span_DeductionPrice = this.span_DeductionPrice
        let span_DeductionPriceUnit = this.span_DeductionPriceUnit
        let span_DeductionBonus2 = this.span_DeductionBonus2
        let span_DeductionBonus2Dec = this.span_DeductionBonus2Dec
        let span_DeductionBonusUnitDec = this.span_DeductionBonusUnitDec
        let spanSignUp = '报名需扣减'
        let btnStart = this.btnStart
        let freeOrScore = this.freeOrScore
        let scoreUnit = this.scoreUnit
        let price = this.price
        let priceUnit = this.priceUnit
        let scoreUnitDec = this.scoreUnitDec
        let freeOrScoreDec = this.freeOrScoreDec
        Storage.removeCookie('SignInfo')
        const that = this
        const postData = {
          MallID: this.$store.getters.mid,
          PromotionID: this.promotionID,
          UserToken: this.$common.getAuthToken(),
          Version: 2,
        }
        const res = await this.$axios({
          url: `api/hui/Activity/GetActivityInfoV2`,
          data: postData,
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          this.Sa = {
            ...this.Sa,
            id: res.d.ID,
            tit: res.d.Name,
          }
          const promo = res.d
          promo.Photo = that.$common.formatImgUrl(promo.Photo, 750, 338, 1, 100, '_raw')
          const promotionStartTime = promo.StartTime
          const time = that.$common.dateFormat(promo.StartTime, 'yyyy.MM.dd HH:mm:ss') + '-' + that.$common.dateFormat(promo.EndTime, 'yyyy.MM.dd HH:mm:ss')
          promo.time = time

          if (promo.IsNeedSignUp) {
            let actNumber = ''

            if (promo.IsAudit) {
              actNumber = '限' + promo.TotalCountLimit + '人'
            } else {
              if (promo.TotalCountLimit) {
                actNumber = promo.TotalSurplusCount > 0 ? '剩余' + promo.TotalSurplusCount + '人' : ''
              }

              if (promo.IsFulled) {
                //报名是否已经报满(True：已满；False：未满)
                actNumber = '已满额'
              }
            }

            if (promo.IsSessionSignFull) {
              actNumber = '活动名额已满'
            }
            if (promo.IsHideActivityQuota) {
              actNumber = '参与名额有限，快来报名吧'
            }
            promo.actNumber = actNumber
          } //活动规则
          //var reg = new RegExp("\r\n", "g");
          //var reg1 = new RegExp("\n", "g");
          //var reg2 = new RegExp(" ", "g");
          //promo.Pact = promo.Pact.replace(reg2, "&nbsp;").replace(reg, "<br />").replace(reg1, "<br />");
          // promo.Article = promo.Article.replace(/\<img/gi, '<img style="width:100%;height:auto;display:block;margin: 0 auto; "');

          if (promo.IsNeedSignUp && (promo.IsNeedCardType || promo.IsBindMobile || promo.IsDeductionBonus || promo.IsAudit || promo.IsNeedFee)) {
            div_signUpInfo = 'block' //报名条件 start

            let conditionDesc = '' //绑定手机号

            if (promo.IsBindMobile) {
              p_ConditionInfo = 'block'
              conditionDesc = '报名时需提供手机号'
            } //付费会员

            if (promo.IsIncludeVipCard) {
              conditionDesc += '限' + promo.VipCardName
            } //会员等级

            if (promo.IsNeedCardType) {
              p_ConditionInfo = 'block'

              if (conditionDesc.length > 0) {
                conditionDesc += '，'
              }

              if (promo.IsIncludeVipCard) {
                if (promo.IsAllCardType) {
                  conditionDesc += '且为会员可参与'
                } else {
                  conditionDesc += '且类型为:' + promo.MallCardTypeName.substring(0, promo.MallCardTypeName.length - 1) + '参与。' //报名要求
                }
              } else {
                if (promo.IsAllCardType) {
                  conditionDesc += '限会员参与'
                } else {
                  conditionDesc += '限' + promo.MallCardTypeName.substring(0, promo.MallCardTypeName.length - 1) + '参与。' //报名要求
                }
              }
            }
            promo.mallCardTypeNameStr = promo.MallCardTypeName.replace(/,/g, '、').substring(0, promo.MallCardTypeName.length - 1)

            promo.conditionDesc = conditionDesc

            if (promo.IsAudit) {
              p_AuditInfo = 'block'
            }

            if (promo.IsDeductionBonus && promo.IsNeedFee) {
              p_DeductionBonusInfo = 'block'
              span_DeductionBonusUnit = 'block'
              span_DeductionPrice = 'block'
              span_DeductionPriceUnit = 'block' //审核要求

              if (promo.IsAudit) {
                //需要审核的报名则在“积分扣减”说明后面加上“，若未通过审核，则会返还积分跟支付金额。”这段话
                span_DeductionBonus2 = 'block'
                span_DeductionBonus2Dec = '，若未通过审核，则会返还' + that.jifen + '和金额'
              }
            } else {
              if (promo.IsDeductionBonus) {
                p_DeductionBonusInfo = 'block'
                span_DeductionBonusUnit = 'block'
                span_DeductionBonusUnitDec = that.jifen //审核要求

                if (promo.IsAudit) {
                  //需要审核的报名则在“积分扣减”说明后面加上“，若未通过审核，则会返还积分。”这段话
                  span_DeductionBonus2 = 'block'
                  span_DeductionBonus2Dec = '，若未通过审核，则会返还' + that.jifen
                }
              }

              if (promo.IsNeedFee) {
                p_DeductionBonusInfo = 'block'
                span_DeductionBonus = 'none'
                span_DeductionPrice = 'block'
                span_DeductionPriceUnit = 'block'
                spanSignUp = '报名需支付' //审核要求

                if (promo.IsAudit) {
                  //需要审核的报名则在“积分扣减”说明后面加上“，若未通过审核，则会返还支付金额。”这段话
                  span_DeductionBonus2 = 'block'
                  span_DeductionBonus2Dec = '，若未通过审核，则会返还金额'
                }
              }
            }
          }
          if (promo.AvatarList && promo.AvatarList.length > 0) {
            for (var n in promo.AvatarList) {
              if (that.$common.isNullOrEmpty(promo.AvatarList[n])) {
                promo.AvatarList[n] = 'https://i1.mallcoo.cn/sp_mall/770cf7d5-33e7-453c-a0a0-e38660829cbb.png'
              } else {
                if (promo.AvatarList[n].indexOf('http') == -1) {
                  promo.AvatarList[n] = that.$common.formatImgUrl(promo.AvatarList[n], 60, 60, 1, 80)
                }
              }
            }
          } //报名按钮的各种状态（已报名（又分为：待审核、报名失败（审核不通过）、已报名）、未报名、即将开始、报名结束）

          let btnStartDec = '立即报名'
          let btnStartStyle = ''
          let btnStart = 'display'
          switch (promo.AnotherStatus) {
            case 0:
              btnStart = 'none'
              break
            case 1:
              btnStartDec = promo.IsShowSignRemindBtn ? '报名开始提醒' : '报名即将开始'
              btnStartStyle = promo.IsShowSignRemindBtn ? '' : 'disabled'
              break
            case 2:
              btnStartDec = '立即报名'
              break
            case 3:
              btnStartDec = '报名已截止'
              btnStartStyle = 'disabled'
              promo.actNumber = ''
              break
            case 4:
              btnStartDec = '活动结束'
              btnStartStyle = 'disabled'
              btnStart = 'display'
              promo.actNumber = ''
              break
            case 5:
              btnStartDec = '已报满'
              btnStartStyle = 'disabled'
              break
            case 6:
              btnStartStyle = 'disabled'
              promo.isShowUserSignLimit = true
              break
            case 7:
              btnStartDec = '查看券详情'
              break
            case 8:
              btnStartDec = '查看订单列表'
              break
            case 9:
              btnStartDec = '查看订单详情'
              break
            case 10:
              btnStartDec = that.jifen + '不足'
              btnStartStyle = 'disabled'
              break
          }

          freeOrScoreDec = promo.IsHideFeeTip ? '' : freeOrScoreDec
          if (promo.IsDeductionBonus && promo.IsNeedFee) {
            scoreUnit = 'block'
            price = 'block'
            priceUnit = 'block'
            freeOrScoreDec = promo.DeductionBonus
          } else {
            if (promo.IsDeductionBonus) {
              freeOrScoreDec = promo.DeductionBonus
              scoreUnit = 'block'
              scoreUnitDec = ' ' + that.jifen

              if (!promo.IsMultiSession && !promo.IsWriteRI) {
                that.onlyScore = true
              }
            }

            if (promo.IsNeedFee) {
              freeOrScore = 'none'
              price = 'block'
              priceUnit = 'block'
            }
          }
          spanSignUp += span_DeductionBonus == 'block' ? promo.DeductionBonus : ''
          spanSignUp += span_DeductionBonusUnit == 'block' ? span_DeductionBonusUnitDec : ''
          spanSignUp += span_DeductionPrice == 'block' ? promo.PayAmount : ''
          spanSignUp += span_DeductionPriceUnit == 'block' ? '元' : ''
          spanSignUp += span_DeductionBonus2 == 'block' ? span_DeductionBonus2Dec : ''
          // 初始化卡等级优惠
          if (promo.IsOpenMemberPrice && promo.MemberPriceList && promo.MemberPriceList.length > 0) {
            that.initMemberPrice(promo)
          }
          that._freeOrScoreDec = freeOrScoreDec
          if (that.selectedMemberPrice?.DeductionBonus) {
            freeOrScoreDec = that.selectedMemberPrice.DeductionBonus
          }
          that.promotionStartTime = promotionStartTime
          that.div_signUpInfo = div_signUpInfo
          that.p_AuditInfo = p_AuditInfo
          that.p_DeductionBonusInfo = p_DeductionBonusInfo
          that.p_ConditionInfo = p_ConditionInfo
          that.span_DeductionBonus = span_DeductionBonus
          that.span_DeductionBonusUnit = span_DeductionBonusUnit
          that.span_DeductionPrice = span_DeductionPrice
          that.span_DeductionPriceUnit = span_DeductionPriceUnit
          that.span_DeductionBonus2 = span_DeductionBonus2
          that.span_DeductionBonus2Dec = span_DeductionBonus2Dec
          that.span_DeductionBonusUnitDec = span_DeductionBonusUnitDec
          that.spanSignUp = spanSignUp
          that.btnStart = btnStart
          that.btnStartStyle = btnStartStyle
          that.btnStartDec = btnStartDec
          that.freeOrScore = freeOrScore
          that.freeOrScoreDec = freeOrScoreDec
          that.scoreUnit = scoreUnit
          that.price = price
          that.priceUnit = priceUnit
          that.scoreUnitDec = scoreUnitDec
          that.activityInfo = promo
          that.isCanSignUp = true
          that.posterdata = {
            titType: 5, //团购 秒杀 拼团 储值卡 活动 优惠
            Bonus: promo.DeductionBonus,
            SkuPrice: promo.PayAmount,
            MarketPrice: 0,
            Name: promo.Name, //商品名称
            //商品名称
            goodsImg: promo.Photo, //商品图片
            //商品图片
            miniQrcode: `${that.$store.getters.domain}${process.env.VUE_APP_API_LITEAPP}/WxMiniAppCode/GetWxaShortCode?appId=${that.$store.getters.appId}&path=${that.pageUrl}&mallId=${that.$store.getters.mid}`, //分享链接地址
            unionQrcode: encodeURIComponent(`${that.$store.getters.domain}/v/index/index?mid=${that.$store.getters.mid}&url=${that.pageUrl}`), //非微信环境二维码地址
            //分享链接地址
            bImg: 'https://i1.mallcoo.cn/sp_mall/750a19e8-07e2-4f6c-a9e0-e141c37d21d4.png', //爆款图标
          }
          that.getShareData(promo)
        } else {
          that.isCanSignUp = true
          uni.showModal({
            content: res.e,
            showCancel: false,
            success: function (res) {
              if (res.confirm) {
                //这里是点击了确定以后
                uni.navigateBack({
                  delta: 1,
                })
              }
            },
          })
        }
      },
      signUp: function () {
        const isLogin = this.isLogin
        const isCanSignUp = this.isCanSignUp

        if (!isCanSignUp) {
          return
        }

        if (!isLogin) {
          const url = this.pageUrl
          this.$common.goAuthPage({ url })
          return
        }

        const promo = this.activityInfo
        const SignUpRecord = 'v/marketing/activity/record/index'
        const self = this
        if (promo.IsSignUp) {
          //是否已报名
          if (promo.IsMultiSession) {
            //多场次
            // uni.showModal({
            //   content: '您所有场次均已报名，请前往我的活动查看',
            //   success: function (res) {
            //     if (res.confirm) {
            //       //这里是点击了确定以后
            //       self.$common.goRoutePage({ url: SignUpRecord })
            //     }
            //   },
            // })
            // return
          } else {
            if (!promo.IsPayMent) {
              uni.showModal({
                content: '您已报名该场次，请前往我的活动查看',
                success: function (res) {
                  if (res.confirm) {
                    //这里是点击了确定以后
                    self.$common.goRoutePage({ url: SignUpRecord })
                  }
                },
              })
              return
            }

            if (promo.IsAudit) {
              //需要审核
              if (promo.AuditStatus == 1) {
                //待审核
                uni.showToast({
                  icon: 'none',
                  duration: 2000,
                  title: '您已报名，请耐心等待审核结果',
                })
                return
              }
            }
          }
        } //有会员等级限制且当前用户还不是会员

        if (promo && promo.IsNeedCardType) {
          if (!promo.IsMallCard) {
            const that = this
            uni.showModal({
              content: '您还不是会员，无法报名此活动。是否先去开通会员卡？',
              success: function (res) {
                if (res.confirm) {
                  //这里是点击了确定以后
                  const redirectUrl = encodeURIComponent(`v/marketing/activity/detail?id=${that.promotionID}`)
                  const Obc = `v/user/obc/index?redirectUrl=${redirectUrl}`
                  that.$common.goRoutePage({ url: Obc })
                }
              },
            })
            return
          } else {
            this.getMallCard(promo)
          }
        } else {
          this.checkOnlyScore()
        }
      },
      async getMallCard(promo) {
        const res = await this.$axios({
          url: `api/user/MallCard/Get`,
          data: {
            MallID: this.$store.getters.mid,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          if (promo.IsAllCardType) {
            //不需要判断会员卡等级
            this.checkOnlyScore()
          } else {
            //需要判断会员卡等级
            if (promo.MallCardTypeIDList.indexOf(res.d.CardTypeID) > -1) {
              this.checkOnlyScore()
            } else {
              uni.showToast({
                icon: 'none',
                duration: 2000,
                title: '对不起，您的会员卡等级不符合报名条件',
              })
              return
            }
          }
        } else {
          uni.showToast({
            icon: 'none',
            duration: 2000,
            title: '对不起，获取会员卡信息失败',
          })
        }
      },
      checkOnlyScore: function () {
        const onlyScore = this.onlyScore

        if (onlyScore) {
          this.scorePayPop = true
        } else {
          this.DeductionBonus()
        }
      },
      scorePayCancel: function () {
        this.scorePayPop = false
      },
      scorePayConfirm: function () {
        this.scorePayPop = false
        this.DeductionBonus()
      },
      DeductionBonus: function () {
        const promo = this.activityInfo
        const that = this //是否需要扣减积分

        if (promo && (promo.IsDeductionBonus || promo.IsNeedFee)) {
          if (promo.IsDeductionBonus && promo.Bonus < promo.DeductionBonus) {
            //积分不够
            uni.showToast({
              icon: 'none',
              duration: 2000,
              title: '您的' + that.jifen + '不足，无法报名',
            })
            return
          } else {
            //积分足够
            if (promo.IsMultiSession) {
              //多场次
              if (promo.IsSessionTimeEnd) {
                //报名结束
                uni.showToast({
                  icon: 'none',
                  duration: 2000,
                  title: '来晚了一步，所有场次报名时间已结束',
                })
                return
              } else {
                if (promo.IsSessionSignFull) {
                  //场次已爆满
                  uni.showToast({
                    icon: 'none',
                    duration: 2000,
                    title: '太火爆了，所有场次均已报满',
                  })
                  return
                }

                if (promo.IsUserNotSign) {
                  //用户未报完所有场次，跳转场次选择
                  const signUpResult = `v/marketing/activity/join?id=${this.promotionID}&writeri=${promo.IsWriteRI}`
                  that.$common.goRoutePage({ url: signUpResult })
                } else {
                  //用户已报完所有场次
                  uni.showToast({
                    icon: 'none',
                    duration: 2000,
                    title: '所有剩余场次您均已报名参与',
                  })
                  return
                }
              }

              return
            }

            if (promo && promo.IsWriteRI) {
              //跳转到报名信息填写页面（或展示填写报名信息的DIV）
              const ActivitySignUp = `v/marketing/activity/signup?id=${this.promotionID}&isAudit=${promo.IsAudit}&isWriteRI=${promo.IsWriteRI}`
              that.$common.goRoutePage({ url: ActivitySignUp })
              return
            }

            this.SignPost()
          }
        } else {
          if (promo.IsMultiSession) {
            //多场次
            if (promo.IsSessionTimeEnd) {
              //报名结束
              uni.showToast({
                icon: 'none',
                duration: 2000,
                title: '来晚了一步，所有场次报名时间已结束',
              })
              return
            } else {
              if (promo.IsSessionSignFull) {
                //场次已爆满
                uni.showToast({
                  icon: 'none',
                  duration: 2000,
                  title: '太火爆了，所有场次均已报满',
                })
                return
              }

              if (promo.IsUserNotSign) {
                //用户未报完所有场次，跳转场次选择
                var signUpResult = `v/marketing/activity/join?id=${this.promotionID}&writeri=${promo.IsWriteRI}&showBrushing=${promo.IsShowAntiBrushing}`
                this.$common.goRoutePage({ url: signUpResult })
              } else {
                //用户已报完所有场次
                uni.showToast({
                  icon: 'none',
                  duration: 2000,
                  title: '所有剩余场次您均已报名参与',
                })
                return
              }
            }

            return
          }

          this.SignPost()
        }
      },
      async SignPost() {
        const promo = this.activityInfo
        const that = this
        let ActivitySignUp = `v/marketing/activity/signup?id=${this.promotionID}&isAudit=${promo.IsAudit}&isWriteRI=${promo.IsWriteRI}`
        ActivitySignUp += this.authApplyId ? `&authApplyId=${this.authApplyId}` : ''
        if (this.selectedMemberPriceId) {
          ActivitySignUp += `&memberId=${this.selectedMemberPriceId}`
        }
        if (promo && promo.IsWriteRI) {
          //跳转到报名信息填写页面（或展示填写报名信息的DIV）
          this.$common.goRoutePage({ url: ActivitySignUp })
          return
        } else {
          const isShowAntiBrushing = promo.IsShowAntiBrushing
          if (isShowAntiBrushing && this.$common.isNullOrEmpty(this.inputText)) {
            this.showCaptchkey = true
            this.refreshCaptch()
            return
          }
          this.btnStartDec = '提交中…'
          this.btnStartStyle = 'disabled'
          const postData = {
            MallID: this.$store.getters.mid,
            PromotionID: this.promotionID,
            PromotionName: this.activityInfo.Name,
            PromotionStartTime: this.promotionStartTime,
          }
          if (!this.activityInfo.DisabledReason && this.selectedMemberPriceId) {
            postData.MemberLevelCardTypeID = this.activityInfo.MemberTypeID
          }
          if (this.authApplyId) {
            postData.AuthApplyId = this.authApplyId
          }
          if (isShowAntiBrushing) {
            postData.InputCode = this.inputText
            postData.ImageKeyword = this.imageKeyword
          }
          if (this.activityInfo.IsOpenMemberPrice && this.selectedMemberPriceId) {
            postData.MemberID = this.selectedMemberPriceId
          }
          const res = await this.$axios({
            url: `api/hui/Activity/SignUp`,
            data: postData,
          })
          if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
            this.showCaptchkey = false
            if (res.d.SignResult) {
              let parUrl = ''
              const activityInfo = that.activityInfo
              let signUpResult = ''
              let _free = true
              let _bonus = false
              let _price = false
              let _audit = false
              let isShowDiscountMcComfirm = true
              let signUpTitle = '提交成功'

              if (activityInfo.IsDeductionBonus) {
                _free = false
                _bonus = true
              }

              if (activityInfo.IsNeedFee) {
                _free = false
                _price = true
              }

              if (activityInfo.IsAudit) {
                _audit = true
              }

              if (_free) {
                //无积分无金额
                if (_audit) {
                  //需要审核
                  signUpResult = '请耐心等待审核结果'
                } else {
                  //无需审核
                  signUpTitle = '报名成功'
                  signUpResult = '已成功报名，请留意入场时间以免错过精彩活动'
                }
              } else {
                //有支付积分金额
                if (_audit) {
                  //需审核
                  if (_bonus) {
                    //单积分支付
                    signUpResult = '请耐心等待审核结果，若未审核成功，系统将自动退还已支付的' + that.jifen
                  }

                  if (_price) {
                    //单金额支付
                    parUrl = res.d.PayUrl
                    isShowDiscountMcComfirm = false
                    const id = that.getQueryString(parUrl, 'id')
                    that.$refs.popPay.accquireOrderInfo(id)
                  }
                } else {
                  if (_price) {
                    //单金额支付
                    parUrl = res.d.PayUrl
                    isShowDiscountMcComfirm = false
                    const id = that.getQueryString(parUrl, 'id')
                    that.$refs.popPay.accquireOrderInfo(id)
                  } //无需审核

                  signUpResult = '已成功报名，请留意入场时间以免错过精彩活动'
                }
              }

              that.signUpDetail = `v/marketing/activity/record/detail?id=${that.promotionID}&oid=${res.d.OrderID}&sessionid=${res.d.SessionID}`
              that.signUpTitle = signUpTitle
              that.signUpResult = signUpResult
              that.signResult = res.d
              if (isShowDiscountMcComfirm) {
                that.$showModal({
                  name: 'showDiscountMcModal',
                  cancelText: '返回列表首页',
                  confirmText: '查看报名详情',
                  success: (res) => {
                    if (res.confirm) {
                      that.checkDetail()
                    } else if (res.cancel) {
                      that.backToList()
                    }
                  },
                })
              }
            }
          } else if (res.m === 329) {
            uni.showModal({
              content: '您还没有绑定手机号，无法报名此活动。是否去绑定手机号？',
              success: function (res) {
                if (res.confirm) {
                  //这里是点击了确定以后
                  const redirectUrl = encodeURIComponent(`v/marketing/activity/detail?id=${that.promotionID}`)
                  const Bindmobile = `${that.$store.getters.domain}a/user/${that.$store.getters.mid}/bindmobile?redirectUrl=${redirectUrl}`
                  that.$common.goRoutePage({ url: Bindmobile })
                }
              },
            })
          } else if (res.m === 403) {
            uni.showModal({
              content: '您还不是会员，无法报名此活动。是否先去开通会员卡？',
              success: function (res) {
                if (res.confirm) {
                  //这里是点击了确定以后
                  const redirectUrl = encodeURIComponent(`v/marketing/activity/detail?id=${that.promotionID}`)
                  const Obc = `v/user/obc/index?redirectUrl=${redirectUrl}`
                  that.$common.goRoutePage({ url: Obc })
                }
              },
            })
          } else if (res.m === 332) {
            //验证码失败
            uni.showToast({
              icon: 'none',
              duration: 2000,
              title: res.e ? res.e : res.errMsg,
            })
            that.inputText = ''
            that.btnStartDec = '立即报名'
            that.btnStartStyle = ''
          } else {
            that.ShowFail(res)
          }
        }
      },
      getQueryString: function (parUrl, name) {
        var reg = new RegExp('(^|&)' + name + '=([^&]*)(&|$)', 'i')
        var num = parUrl.indexOf('?')
        parUrl = parUrl.substr(num + 1).match(reg)
        if (parUrl != null) return unescape(parUrl[2])
        return null
      },
      closepay: function () {
        if (!this.$common.isNullOrEmpty(this.signUpDetail)) {
          this.$common.goRoutePage({ url: this.signUpDetail })
        }
      },
      checkDetail: function () {
        if (!this.$common.isNullOrEmpty(this.signUpDetail)) {
          this.$common.goRoutePage({ url: this.signUpDetail })
        }
      },
      backToList: function () {
        var pages = getCurrentPages() //当前页面栈
        let index = 0
        for (var i in pages) {
          if (pages[i].route == 'v/marketing/promotion/index') {
            index = i
          }
        }

        if (index != 0) {
          const number = pages.length - index - 1
          uni.navigateBack({
            delta: number,
          })
        } else {
          const list = 'v/marketing/promotion/index?t=1'
          this.$common.goRoutePage({ url: list, routeType: 'replace' })
        }
      },
      ShowFail: function (res, message) {
        if (message) {
          uni.showToast({
            icon: 'none',
            duration: 2000,
            title: message,
          })
        } else {
          const that = this

          if (res.m == 505) {
            uni.showToast({
              icon: 'none',
              duration: 2000,
              title: '所有剩余场次您均已报名参与',
            })
          } else if (res.m == 508) {
            uni.showToast({
              icon: 'none',
              duration: 2000,
              title: '太火爆了，所有场次均已报满',
            })
          } else if (res.m == 520) {
            uni.showToast({
              icon: 'none',
              duration: 2000,
              title: '来晚了一步，所有场次报名时间已结束',
            })
          } else if (res.m == 523) {
            uni.showToast({
              icon: 'none',
              duration: 2000,
              title: '您的' + that.jifen + '不足，无法报名',
            })
          } else {
            uni.showToast({
              icon: 'none',
              duration: 2000,
              title: res.e ? res.e : res.errMsg,
            })
          }
        }
        this.btnStartDec = '提交失败'
        this.btnStartStyle = 'disabled'
      },
      startTap: function (e) {
        const quanDetailUrl = `v/coupon/mycoupon/details?couponID=${this.activityInfo.CouponID}`
        const orderDetailUrl = `v/marketing/activity/record/detail?id=${this.activityInfo.ID}&oid=${this.activityInfo.OrderID}&sessionid=${this.activityInfo.SessionID}`
        const orderUrl = `v/marketing/activity/record/index`
        switch (this.btnStartDec) {
          case '立即报名':
            if (this.btnStartStyle != 'disabled') {
              this.authApplyId = e?.applyId || ''
              if (this.activityInfo.IsSatisfyDiscount) {
                this.signUp()
              } else {
                this.$common.showToast(this.activityInfo.DiscountDesc)
              }
            }
            break
          case '报名开始提醒':
            this.signRemind(e?.applyId)
            break
          case '查看券详情':
            this.$common.goRoutePage({ url: quanDetailUrl })
            break
          case '查看订单详情':
            this.$common.goRoutePage({ url: orderDetailUrl })
            break
          case '查看订单列表':
            this.$common.goRoutePage({ url: orderUrl })
            break
        }
      },
      async activityRemind(e) {
        this.startRemind(e?.applyId)
      },
      async signRemind(authApplyId) {
        const res = await this.$axios({
          url: `api/hui/Activity/SignStartRemind`,
          data: {
            MallID: this.$store.getters.mid,
            PromotionID: this.promotionID,
            AuthApplyId: authApplyId,
          },
        })
        if (res.m === 1) {
          this.getActivityInfo()
        }
      },
      async startRemind(authApplyId) {
        const res = await this.$axios({
          url: `api/hui/Activity/ActivityStartRemind`,
          data: {
            MallID: this.$store.getters.mid,
            PromotionID: this.promotionID,
            AuthApplyId: authApplyId,
          },
        })
        if (res.m === 1) {
          this.getActivityInfo()
        }
      },
      captchTextarea: function (e) {
        this.inputText = e.detail.value
      },
      captchkeyConfirm: function () {
        this.SignPost()
      },
      captchkeyCancel: function () {
        this.showCaptchkey = false
        this.inputText = ''
      },
      async refreshCaptch() {
        const res = await this.$axios({
          url: `api/hui/Common/RefreshVCode`,
          data: {
            MallID: this.$store.getters.mid,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          this.codeImage = res.d.CodeImage
          this.imageKeyword = res.d.ImageKeyword
        } else {
          uni.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        }
      },
      initMemberPrice: function (promo) {
        const memberPriceList = promo.MemberPriceList
        memberPriceList.forEach(function (item) {
          item.Disabled = item.MemberID != promo.MemberTypeID
        })
        let selectedItem = memberPriceList.find((item) => item.MemberID == promo.MemberTypeID && !item.Disabled)
        if (!selectedItem) {
          selectedItem = memberPriceList.find((item) => !item.Disabled)
        }
        let originText = ''
        if (promo.IsDeductionBonus && promo.IsNeedFee) {
          originText = promo.DeductionBonus + this.jifen + '+' + promo.PayAmount + '元'
        } else if (promo.IsDeductionBonus) {
          originText = promo.DeductionBonus + this.jifen
        } else if (promo.IsNeedFee) {
          originText = promo.PayAmount + '元'
        } else {
          originText = '免费'
        }
        this.selectedMemberPrice = selectedItem || null
        this.selectedMemberPriceId = selectedItem ? selectedItem.MemberID : ''
        this.memberPriceOriginText = originText
      },
      toggleMemberPriceList: function () {
        this.showMemberPriceList = !this.showMemberPriceList
      },
      closeMemberPriceList: function () {
        this.showMemberPriceList = false
      },
      selectMemberPrice: function (e) {
        const index = e.currentTarget.dataset.index
        const item = this.activityInfo.MemberPriceList[index]
        if (item && !item.Disabled) {
          if (this.selectedMemberPriceId == item.MemberID) {
            if (this._freeOrScoreDec) {
              this.freeOrScoreDec = this._freeOrScoreDec
            }
            this.selectedMemberPrice = null
            this.selectedMemberPriceId = ''
            this.showMemberPriceList = false
          } else {
            this.selectedMemberPrice = item
            this.selectedMemberPriceId = item.MemberID
            this.showMemberPriceList = false
          }
        }
      },
      openMemberCard: function () {
        const redirectUrl = encodeURIComponent(`v/marketing/activity/detail?id=${this.promotionID}`)
        const Obc = `v/user/obc/index?redirectUrl=${redirectUrl}`
        this.$common.goRoutePage({ url: Obc })
      },
      getShareData: function (data) {
        if (this.$common.isNullOrEmpty(data.ShareTitle)) {
          this.shareData.title = data.Name
        } else {
          this.shareData.title = data.ShareTitle
        }
        if (this.$common.isNullOrEmpty(data.SharePhoto)) {
          this.shareData.imageUrl = data.Photo
        } else {
          this.shareData.imageUrl = data.SharePhoto
        }
        if (this.$common.isNullOrEmpty(data.ShareContent)) {
          this.shareData.shareContent = data.SubTitle
        } else {
          this.shareData.shareContent = data.ShareContent
        }
        this.shareData.imageUrl = this.$common.formatImgUrl(this.shareData.imageUrl, 200, 200, 3, 100, '_raw')
        // 动态设置分享数据
        this.shareData = Object.assign({}, this.shareData, this.posterdata)
      },
      onShareTimeline: function () {
        return {
          title: this.shareData.title,
        }
      },
    },
  }
</script>
<style lang="scss" scoped>
  page {
    background: $white;
    .activityDetail {
      padding-bottom: 125rpx;
      .actt .toppic {
        position: relative;
        .toppic-banner {
          width: 100%;
          height: 340rpx;
        }
        .tags {
          display: flex;
          position: absolute;
          left: 40rpx;
          bottom: 40rpx;
          .item {
            background-image: linear-gradient(139deg, #ff9397 0%, #ffc397 100%);
            border-radius: 35rpx;
            padding: 8rpx 12rpx;
            font-size: 20rpx;
            color: #fff;
            margin-right: 20rpx;
          }
        }
      }
      .actt-desc {
        background-color: $white;
        width: 90%;
        margin-top: -40rpx;
        box-shadow: 0px 0px 20px 0px rgba(204, 204, 204, 0.3);
        border-radius: 30rpx;
        position: relative;
        margin-left: 5%;
        .inforbox {
          padding: 32rpx 30rpx 32rpx 0;
          .title {
            padding: 0 24rpx 0 32rpx;
            .title-h4 {
              color: $gray-500;
              font-weight: bold;
              line-height: 40rpx;
            }
            .title-p {
              margin-top: 10rpx;
            }
          }
          .sharefield {
            border-left: 1rpx $bg-gray-color solid;
            padding-left: 20rpx;
            text-align: center;
            font-size: $font-size-base;
            color: $gray-500;
            padding-right: 0;
          }
        }
        .actt-rule-box {
          padding: 0 32rpx 20rpx;
          .actt-desc-rule {
            display: flex;
            align-items: center;
            margin-top: 26rpx;
            .rule-label {
              display: inline-block;
              vertical-align: top;
              color: $gray-500;
              width: 140rpx;
            }
            .rule-img {
              width: 40rpx;
              height: 40rpx;
              flex-shrink: 0;
            }
            .rule-span {
              margin-left: 12rpx;
              color: $gray-500;
              overflow: hidden;
              text-overflow: ellipsis;
              white-space: nowrap;
            }
            .imgs {
              display: inline-block;
              margin-left: 20rpx;
              image {
                display: inline-block;
                width: 60rpx;
                height: 60rpx;
                background: $gray-200;
                border-radius: 100%;
                border: 1rpx $block-bg-white solid;
                margin-left: -10rpx;
              }
            }
          }
        }
      }
      .prodetail_inner {
        width: 90%;
        background: $white;
        box-shadow: 0px 0px 20px 0px rgba(204, 204, 204, 0.3);
        border-radius: 30rpx;
        position: relative;
        margin: 26rpx 5% 60rpx;
        .acttfield {
          padding: 0 32rpx;
          .actt-tit {
            font-weight: bold;
            word-break: break-word;
            padding: 28rpx 0;
          }
          .xheditorReset {
            padding-bottom: 12rpx;
          }
        }
      }
      .event_wrap {
        .event_bar {
          padding: 26rpx 0;
          display: flex;
          position: relative;
          align-items: center;
          &:not(:nth-child(1)) {
            border-top: 1rpx $bg-gray-color solid;
          }
          .event_icon {
            margin-right: 30rpx;
            width: 56rpx;
            height: 56rpx;
            line-height: 50rpx;
            border: 1rpx $theme-color solid;
            color: $theme-color;
            border-radius: 100%;
            text-align: center;
          }
          .inner {
            padding-right: 80rpx;
            flex: 1;
          }
          .event_title {
            line-height: 38rpx;
          }
          .event_titletip {
            line-height: 38rpx;
            color: $gray-300;
          }
          .event_time {
            line-height: 38rpx;
            color: $gray-300;
          }
        }
        .eventbtn {
          vertical-align: middle;
          color: $white;
          text-align: center;
          width: 140rpx;
          line-height: 50rpx;
          border-radius: 64rpx;
          background: $btn-bg;
        }
        .disabled.eventbtn {
          background: $gray-100;
        }
      }
    }
    .flm-footer {
      position: fixed;
      width: 100%;
      background: $white;
      bottom: 0;
      left: 0;
      padding-bottom: calc(18rpx + var(--safe-bottom));
      border-top: 1rpx solid #e4e4e4;
    }
    .flm-footer .tip {
      width: 100%;
      padding: 20rpx 0;
      background: #fff7d6;
      font-size: 24rpx;
      color: #c8924b;
      text-align: center;
      line-height: 24rpx;
    }
    .flm-footer .flm-footer-signup {
      width: 100%;
      height: 100%;
      padding: 0 32rpx;
    }
    .flm-footer .flm-footer-points {
      display: flex;
      float: right;
      height: 88rpx;
      line-height: 88rpx;
      margin-top: 18rpx;
      margin-right: 20rpx;
      color: $gray-300;
    }
    .flm-footer .flm-footer-points .flm-footer-points-num {
      color: $theme-color;
      font-size: $h1-font-size;
      vertical-align: center;
    }
    .flm-footer .acct-btn {
      float: right;
      min-width: 240rpx;
      height: 88rpx;
      line-height: 88rpx;
      margin-top: 18rpx;
      border-radius: 44rpx;
      color: $white;
      background: $btn-bg;
    }
    .warmtips {
      height: 80rpx;
      background: $theme-color;
      line-height: 80rpx;
      padding: 0 32rpx;
      opacity: 0.8;
      .warmtips-icon {
        float: left;
        width: 30rpx;
        height: 30rpx;
        margin-top: 27rpx;
        margin-right: 10rpx;
        border: 1rpx solid $white;
        border-radius: 20rpx;
        position: relative;
        &:after {
          display: block;
          content: '';
          width: 12rpx;
          height: 8rpx;
          position: absolute;
          top: 6rpx;
          left: 10rpx;
          border-color: $white;
          border-width: 0 1rpx 1rpx 0;
          border-style: solid;
          transform: rotate(90deg);
        }
      }
      text {
        font-size: $h4-font-size;
        color: $white;
      }
    }
  }
  .result {
    padding: 25rpx 0;
  }
  .infoendMain {
    .infoend-top {
      text-align: center;
      &.infoend-fail {
        .infoend-top-img {
          background: url('https://res.mallcoo.net/mobile/css/1.0.0/images/handlefail-v3.png');
          background-size: 100% 100%;
        }
        .infoend-statu {
          color: $redtip-color;
        }
      }
      .infoend-top-img {
        width: 128rpx;
        height: 128rpx;
        border-radius: 70rpx;
        background: url('https://res.mallcoo.net/mobile/css/1.0.0/images/handlesuc-v3.png');
        background-size: 100% 100%;
        margin: 0 auto;
        font-size: 100rpx;
      }
      > text {
        display: block;
        text-align: center;
        width: 80%;
        margin: 30rpx auto 0;
      }
      > .infoend-statu {
        font-size: $h3-font-size;
        color: $common-color;
      }
      > .infoend-tips {
        font-size: $h4-font-size;
        margin-top: 20rpx;
        color: $gray-300;
        line-height: 40rpx;
      }
    }
  }
  //2019-12-02加
  // 2019-12-02新加弹窗
  .main {
    padding: 0 31rpx;
    width: 590rpx;
    padding-bottom: 36rpx;
    background: $white;
    border-radius: 32rpx;
    box-sizing: border-box;
    overflow: hidden;
    .title {
      font-family: PingFangSC-Regular;
      font-size: 36rpx;
      color: #a09090;
      letter-spacing: 0;
      text-align: center;
      line-height: 32rpx;
      margin-top: 60rpx;
    }
    .main-content {
      margin-top: 81rpx;
    }
  }
  .main2 {
    .main-content {
      margin-top: 100rpx;
      .text1 {
        text-align: center;
        .f1 {
          font-family: PingFangSC-Regular;
          font-size: 64rpx;
          color: $theme-color;
          letter-spacing: 0;
        }
        .f2 {
          font-family: PingFangSC-Regular;
          font-size: 36rpx;
          color: $gray-300;
          letter-spacing: 0;
          margin-left: 6rpx;
        }
      }
    }
    .bottom-btn {
      display: flex;
      justify-content: space-between;
      margin-top: 101rpx;
      align-items: center;
      .left-btn {
        width: 247rpx;
        height: 80rpx;
        background: #f8f8f8;
        border: 2rpx solid rgba(6, 6, 6, 0.06);
        border-radius: 40rpx;
        font-family: PingFangSC-Regular;
        font-size: 32rpx;
        color: $gray-300;
        letter-spacing: 0;
        text-align: center;
        line-height: 80rpx;
      }
      .right-btn {
        background-image: linear-gradient(132deg, #fecd56 0%, #ff9f5a 100%);
        border-radius: 40rpx;
        font-family: PingFangSC-Regular;
        font-size: 32rpx;
        color: $white;
        letter-spacing: 0;
        text-align: center;
        line-height: 80rpx;
        width: 247rpx;
        height: 80rpx;
      }
    }
  }
  .member-price-bar {
    padding: 12rpx 32rpx;
    min-height: 80rpx;
    box-sizing: border-box;
  }
  .member-price-bar-col {
    display: flex;
    flex-direction: column;
    justify-content: center;
    min-height: 56rpx;
  }
  .member-price-bar-left {
    display: flex;
    align-items: center;
    .member-card-name {
      font-size: 28rpx;
      color: #333;
      font-weight: bold;
      margin-right: 8rpx;
    }
    .member-price-arrow {
      width: 40rpx;
      height: 40rpx;
      border-radius: 50%;
      background: #f0f0f0;
      display: flex;
      align-items: center;
      justify-content: center;
      position: relative;
      transition: transform 0.3s;
      &::after {
        content: '';
        width: 12rpx;
        height: 12rpx;
        border-left: 3rpx solid #666;
        border-top: 3rpx solid #666;
        transform: rotate(45deg);
        margin-top: 4rpx;
      }
      &.up::after {
        transform: rotate(225deg);
        margin-top: -4rpx;
      }
    }
  }
  .member-price-bar-origin {
    margin-top: 8rpx;
  }
  .member-price-bar .origin-price-text {
    font-size: 24rpx;
    color: #999;
    text-decoration: line-through;
  }
  .member-price-mask {
    position: fixed;
    top: 0;
    left: 0;
    right: 0;
    bottom: 0;
    background: rgba(0, 0, 0, 0.5);
    z-index: 999;
  }
  .member-price-popup {
    position: fixed;
    left: 0;
    right: 0;
    bottom: 0;
    background: #fff;
    border-radius: 30rpx 30rpx 0 0;
    z-index: 1000;
    transform: translateY(100%);
    transition: transform 0.3s ease;
    max-height: 70vh;
    padding-bottom: calc(20rpx + var(--safe-bottom));
    &.show {
      transform: translateY(0);
    }
  }
  .member-price-popup-header {
    text-align: center;
    padding: 30rpx 32rpx 20rpx;
    position: relative;
  }
  .member-price-popup-close {
    position: absolute;
    left: 32rpx;
    top: 30rpx;
    width: 60rpx;
    height: 60rpx;
    border-radius: 50%;
    background: #f0f0f0;
    display: flex;
    align-items: center;
    justify-content: center;
    .member-price-arrow {
      width: 16rpx;
      height: 16rpx;
      border-left: 4rpx solid #333;
      border-bottom: 4rpx solid #333;
      transform: rotate(-45deg);
      margin-top: -6rpx;
    }
  }
  .member-price-popup-title {
    font-size: 32rpx;
    font-weight: bold;
    color: #333;
  }
  .member-price-popup-origin {
    font-size: 24rpx;
    color: #999;
    margin-top: 8rpx;
  }
  .member-price-popup-list {
    max-height: 55vh;
    padding: 0 32rpx;
  }
  .member-price-item {
    display: flex;
    align-items: center;
    justify-content: space-between;
    padding: 24rpx 20rpx;
    position: relative;
    border-radius: 16rpx;
    margin-bottom: 12rpx;
    border: 2rpx solid #eee;
    background: #fff;
    box-sizing: border-box;
    &.selected {
      background: #fff9f0;
      border: 2rpx solid #f5a623;
    }
    &.disabled {
      background: #f7f7f7;
      border: 2rpx solid transparent;
    }
  }
  .member-price-item-left {
    display: flex;
    align-items: center;
  }
  .member-price-item-info {
    display: flex;
    flex-direction: column;
  }
  .member-price-item-name {
    font-size: 28rpx;
    color: #333;
    font-weight: bold;
  }
  .member-price-item-tag {
    font-size: 20rpx;
    color: #999;
    border: 1rpx solid #ccc;
    border-radius: 4rpx;
    padding: 2rpx 8rpx;
    margin-top: 6rpx;
    display: inline-block;
  }
  .member-price-item-right {
    display: flex;
    align-items: baseline;
  }
  .member-price-item-price {
    font-size: 36rpx;
    color: #f5a623;
    font-weight: bold;
    &.free {
      color: #f76a49;
      font-size: 28rpx;
    }
    &.disabled-price {
      color: #999;
    }
  }
  .member-price-item-unit {
    font-size: 24rpx;
    color: #666;
    margin: 0 4rpx;
    &.disabled-price {
      color: #999;
    }
  }
  .member-price-item-check {
    position: absolute;
    right: 0rpx;
    bottom: 0rpx;
    width: 28rpx;
    height: 24rpx;
    border-radius: 14px 0 8px 0;
    background: #f5a623;
    display: flex;
    align-items: center;
    justify-content: center;
    &::after {
      content: '';
      width: 14rpx;
      height: 8rpx;
      border-left: 3rpx solid #fff;
      border-bottom: 3rpx solid #fff;
      transform: rotate(-45deg);
      margin-top: -4rpx;
    }
  }
  .veribox-mask {
    position: fixed;
    top: 0;
    left: 0;
    right: 0;
    bottom: 0;
    background: rgba(0, 0, 0, 0.5);
    z-index: 1001;
    display: flex;
    align-items: center;
    justify-content: center;
  }
  .veribox {
    width: 560rpx;
    background: #fff;
    border-radius: 16rpx;
    padding: 40rpx;
    box-sizing: border-box;
    .veribox-title {
      font-size: 32rpx;
      font-weight: bold;
      text-align: center;
      margin-bottom: 30rpx;
    }
    .inner {
      display: flex;
      align-items: center;
      input {
        flex: 1;
        height: 72rpx;
        border: 1rpx solid #ddd;
        border-radius: 8rpx;
        padding: 0 20rpx;
        margin-right: 20rpx;
      }
      image {
        width: 200rpx;
        height: 72rpx;
      }
    }
    .veribox-btns {
      display: flex;
      justify-content: space-between;
      margin-top: 40rpx;
      .veribox-btn {
        width: 47%;
        height: 80rpx;
        line-height: 80rpx;
        text-align: center;
        border-radius: 40rpx;
        font-size: 30rpx;
        &.cancel {
          background: #f5f5f5;
          color: #666;
        }
        &.confirm {
          background: linear-gradient(132deg, #fecd56 0%, #ff9f5a 100%);
          color: #fff;
        }
      }
    }
  }
</style>
