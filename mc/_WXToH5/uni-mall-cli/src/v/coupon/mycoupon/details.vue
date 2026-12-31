<template>
  <view>
    <!-- 顶部导航 -->
    <mc-head title="券详情"></mc-head>
    <!-- 主体内容 -->
    <view @click.stop="cancelCopy">
      <view class="couponbagDetail" :style="wrapStyle + ';'">
        <view class="list">
          <view class="linner">
            <!-- 顶部 -->
            <view class="detail-head mart10">
              <!-- 券基础信息 -->
              <view :class="'event_bar event_bar2 no-shadow ' + (initData.isShowRight || initData.isSupportMulti ? 'pdr-c' : '')">
                <view :class="'cinner ' + (!(initData.UseState == 1 || initData.UseState == 2 || initData.UseState == 5 || initData.UseState == 6) && (initData.ValidityPeriodDesc || initData.IsPartTimeUse) ? 'cinnerHeight' : '')">
                  <view class="cinner-con">
                    <view class="left_inner">
                      <view class="pics">
                        <view
                          v-for="(itemImg, index) in initData.LogoList"
                          :key="index"
                          :class="
                            'img ' +
                            (itemImg.isDefaultPics ? 'pics-default' : '') +
                            ' ' +
                            (initData.LogoList.length == 1 ? 'pics-only' : '') +
                            ' ' +
                            (initData.UseState == 1 || initData.UseState == 2 || initData.UseState == 5 ? 'disabled' : '')
                          "
                        >
                          <image :src="itemImg.url"></image>
                        </view>
                      </view>
                    </view>
                    <view class="inner">
                      <view class="event_title">{{ initData.Name }}</view>
                      <view class="event_sub" v-if="initData.Subtitle">
                        {{ initData.Subtitle }}
                      </view>
                    </view>
                    <view class="right_inner_wrap" v-if="initData.isShowRight || initData.isSupportMulti">
                      <view class="right_inner" v-if="initData.isShowRight">
                        <view :class="'tit ' + (initData.UseState == 1 || initData.UseState == 2 || initData.UseState == 5 ? 'disabled' : '')">{{ initData.text }}</view>
                        <view class="val">{{ initData.unit }}</view>
                      </view>
                      <view class="right_inner_txt" v-if="initData.isSupportMulti"> 多商户适用 </view>
                    </view>
                  </view>
                  <view v-if="!(initData.UseState == 1 || initData.UseState == 2 || initData.UseState == 5 || initData.UseState == 6) && initData.ValidityPeriodDesc" class="event_tip fc_default">
                    {{ initData.ValidityPeriodDesc }}
                  </view>
                </view>
              </view>
              <!-- 分割线 -->
              <view class="detail-head-line"></view>
              <!-- 券核销信息 -->
              <view :class="'detail-inner'">
                <!-- 未绑定手机号 IsAuth = 1 -->
                <view class="no-login" v-if="IsAuth == 1">
                  <view class="status">
                    <view class="icon icon-phone"></view>
                    <view class="txt-no">
                      <view>尚未绑定手机号</view>
                      <view>绑定后用券</view>
                    </view>
                  </view>
                  <view class="bindtel-btn ellipsis" @click="bindPhone">绑定手机号</view>
                </view>
                <!-- 已绑定 IsAuth = 2 -->
                <template v-else-if="IsAuth == 2">
                  <!-- 该券开启了券核销依据定位限制核销范围功能 并且 用户未授权获取地理位置 -->
                  <view v-if="initData.IsUseDist && showTypeLimit === 1" class="no-login">
                    <view class="status">
                      <view class="icon icon-location"></view>
                      <view class="txt-no">
                        <view>尚未开启手机定位</view>
                        <view>请开启后使用券</view>
                      </view>
                    </view>
                    <!-- #ifdef MP-WEIXIN -->
                    <button class="bindtel-btn" open-type="openSetting">去开启定位</button>
                    <!-- #endif -->
                    <!-- #ifndef MP-WEIXIN -->
                    <view class="bindtel-btn" @click="limitUseByLocation">去开启定位</view>
                    <!-- #endif -->
                  </view>
                  <!-- 该券开启了券核销依据定位限制核销范围功能 并且 距离校验不通过 -->
                  <view v-if="initData.IsUseDist && showTypeLimit === 2" class="no-login">
                    <view class="status">
                      <view class="icon icon-location"></view>
                      <view class="txt-no">
                        <view>您当前未在商场内，无法使用</view>
                        <view>请到场后使用</view>
                      </view>
                    </view>
                  </view>
                  <!-- 该券未开启券核销依据定位限制核销范围功能 或者 开启了限制功能但是距离校验通过 -->
                  <template v-if="!initData.IsUseDist || (initData.IsUseDist && showTypeLimit === 3)">
                    <view class="ercode-inner" v-if="initData.isShowVCode">
                      <!-- wx:else <canvas style='opacity:0;' class='ercode-type1' canvas-id='qrcanvas' wx:if='{{!CavsUrl}}'></canvas> -->
                      <view :class="initData.isBarCode ? 'ercode-type2 mart20' : 'ercode-type1'">
                        <image class="img" :src="CavsUrl"></image>
                      </view>
                      <view class="status-mask" v-if="showStatusMask">
                        <view class="status" v-if="showStatus == 1">
                          <icon type="success" size="65"></icon>
                          <view class="txt c_suc">使用成功</view>
                        </view>
                        <view class="status" v-if="showStatus == 2">
                          <view class="icon icon-time"></view>
                          <view class="txt c_normal">已过期</view>
                        </view>
                        <view class="status" v-if="showStatus == 3">
                          <view class="icon icon-time"></view>
                          <view class="txt c_normal" style="color: #444">当前不在该券可用时间段</view>
                          <view class="detail">
                            {{ initData.PartTimeWeek }}
                            <text v-if="!(initData.PartTimeDate && initData.PartTimeDate.length)">时间段可用</text>
                          </view>
                          <view class="part-time">
                            <text class="time-item" v-for="(t, i) in initData.PartTimeDate" :key="i">{{ t }}</text>
                          </view>
                        </view>
                        <view class="status" v-if="showStatus == 4">
                          <view class="icon icon-void"></view>
                          <view class="txt c_normal">已作废</view>
                        </view>
                        <view class="status" v-if="showStatus == 5">
                          <view class="icon icon-frozen"></view>
                          <view class="txt c_normal">已冻结</view>
                        </view>
                        <view class="status" v-if="showStatus == 6">
                          <view class="icon icon-noeffect"></view>
                          <view class="txt c_normal">尚未生效</view>
                        </view>
                        <view class="status" v-if="showStatus == 7">
                          <icon type="warn" size="65"></icon>
                          <view class="txt c_fail">验证失败</view>
                          <view class="detail">{{ failReson }}</view>
                          <view class="count-time">{{ sec }}s 关闭</view>
                        </view>
                        <view class="status" v-if="showStatus == 8">
                          <view class="icon icon-verify"></view>
                          <view class="txt cur">正在验证中…</view>
                        </view>
                      </view>
                    </view>
                    <view v-if="initData.isShowVCode && initData.UseState == 3" @click.stop="preventTouchMove" :class="'card-no ' + (showStatus == 6 ? 'disabled' : '')" @longtap="showCopyBtn">
                      {{ initData.SplitVCode }}
                      <view v-if="!hiddenCopyBtn" class="card-copy-btn" @click="copyVcode" :data-code="initData.VCode"> 复制券码 </view>
                    </view>
                    <view v-if="IsPwdForVerify && initData.TypeID != 5 && initData.UseState == 3" :class="'command-frame ' + (showSureBtn ? 'active' : '')">
                      <input type="text" class="command-input" placeholder-class="place-holder" placeholder-style="font-weight: normal;" placeholder="请向商场服务人员询问口令" @input="inputBtn" @blur="blurBtn" />
                      <button :data-index="showSureBtn ? '1' : '2'" @click.stop="cfCode" :class="'command-btn animated ' + (showSureBtn ? 'fadeIn' : '') + ' ' + (hideSureBtn ? 'fadeOut' : '')" v-if="showSureBtn" hover-class="none">
                        确认
                      </button>
                    </view>
                    <template v-if="initData.UseState == 3 && initData.State == 3">
                      <view class="btn-wrap">
                        <view v-if="initData.JumpButton && initData.JumpButton.Show" class="gopark-btn" @click="gotoPage" :data-url="initData.JumpButton.Url"> {{ initData.JumpButton.Name }}</view>
                        <view class="tip-btn" v-if="initData.OperationTips != null">
                          <mc-richtext :text="initData.OperationTips"></mc-richtext>
                        </view>
                      </view>
                    </template>
                  </template>
                </template>
                <!-- 有效期状态 -->
                <view class="detail-time">
                  <view v-if="initData.UseState == 5" class="ptag-status">已作废</view>
                  <view v-else-if="initData.UseState == 3 && initData.State == 2" class="ptag-status">已冻结</view>
                  <view v-if="initData.UseState == 1" class="ptag-status">已使用</view>
                  <view v-if="initData.UseState == 2" class="ptag-status">已过期</view>

                  <view class="card-no del-line disabled" v-if="initData.UseState != 3 || (initData.UseState == 3 && initData.State == 2)">{{ initData.SplitVCode }}</view>
                  <view v-if="initData.ValidityPeriodStart && initData.ValidityPeriodEnd" class="useful-date"> 有效期：{{ initData.ValidityPeriodStart }} ~ {{ initData.ValidityPeriodEnd }} </view>
                  <view class="expire-date" v-if="initData.UseState == 1">
                    <view>已于{{ initData.OperatorTime }}使用</view>
                  </view>
                  <view class="expire-date" v-if="initData.UseState == 2">
                    <view>已于{{ initData.OverdueTimeDesc }}过期</view>
                  </view>
                </view>
                <!-- 转赠好友 -->
                <view class="donbox" v-if="initData.IsDonation" @click="openGiftPop">
                  <view class="uiconfont uicon-giftIcon"></view>
                  转赠好友
                </view>
              </view>
            </view>
            <!-- 业务自定义参数 -->
            <view v-if="initData.TypeID === 7 && initData.Remark1 && initData.Remark1.DescValue.length && initData.Remark2 && initData.Remark2.DescValue.length" class="detail-business">
              <view v-for="(item, index) in initData.Remark1.DescValue" :key="index" class="business-item-wrap">
                <view class="business-item">
                  <view class="item-label">{{ initData.Remark1.DescName }}</view>
                  <view class="item-value">{{ item }}</view>
                </view>
                <view class="business-item">
                  <view class="item-label">{{ initData.Remark2.DescName }}</view>
                  <view class="item-value">{{ initData.Remark2.DescValue[index] }}</view>
                </view>
              </view>
            </view>
            <!-- 底部 -->
            <view class="detail-middle">
              <view class="tag-wrap">
                <view class="detail-middle-title font16">券详情</view>
                <view :class="'ltag ' + initData.icon + ' ' + (initData.PlatformType == 3 || initData.PlatformType == 6 ? 'ltag-big' : '')">
                  <image v-if="initData.PlatformType == 3" class="wx-image" src="https://i1.mallcoo.cn/sp_mall/6ehc7ff3-6ae2-4762-9f9f-b94793a5eaa5.png"></image>
                  <image v-if="initData.PlatformType == 6" class="unionpay-image" src="https://i1.mallcoo.cn/sp_mall/7a09c3c3-bedf-46f5-b55e-dc2208de65e0.png"></image>
                  <view>{{ initData.TypeDesc }}</view>
                </view>
              </view>
              <view class="middle-item" v-if="initData.Desc != ''">
                <view class="middle-item-tit font12">券内容</view>
                <view class="middle-item-content rich-text">
                  <mc-richtext :text="initData.Desc"></mc-richtext>
                </view>
              </view>
              <view class="middle-item" v-if="initData.resPartTime && initData.resPartTime.length > 0">
                <view class="middle-item-tit font12">使用时段</view>
                <view class="middle-item-content">
                  <block v-for="(item, index) in initData.resPartTime" :key="index">
                    <view class="text-wrap">
                      <view class="big-text">{{ item.weekText }}</view>
                      <view class="small-text-list" v-if="item.timeText.length > 0">
                        <view v-for="(itemTime, index2) in item.timeText" :key="index2" class="small-text">{{ itemTime }}</view>
                      </view>
                    </view>
                  </block>
                </view>
              </view>
              <view class="middle-item" v-if="initData.EntranceVoucherInfo != ''">
                <view class="middle-item-tit font12">场次信息</view>
                <view class="middle-item-content">{{ initData.EntranceVoucherInfo }}</view>
              </view>
              <view class="middle-item" v-if="initData.ConsumerHotline != ''">
                <view class="middle-item-tit font12">客服电话</view>
                <view class="middle-item-content">{{ initData.ConsumerHotline }}</view>
              </view>
              <template v-if="initData.RemarkList && initData.RemarkList.length">
                <template v-for="(item, index) in initData.RemarkList">
                  <view :key="index" class="middle-item" v-if="item.IsShowOnPage">
                    <view class="middle-item-tit font12">{{ item.DescName }}</view>
                    <view class="middle-item-content">{{ item.DescValue }}</view>
                  </view>
                </template>
              </template>
              <view class="middle-item" v-if="initData.UseDesc != ''">
                <view class="middle-item-tit font12">使用须知</view>
                <view class="middle-item-content rich-text">
                  <mc-richtext :text="initData.UseDesc"></mc-richtext>
                </view>
              </view>
              <block v-if="applyMerchList.length">
                <view class="detail-middle-title font16 middle-up">适用范围</view>
                <view v-for="(item, index) in applyMerchList" :key="index" class="shopItembar">
                  <view :class="'shopitemtog ' + (item.firisOpen ? 'collapse' : 'open')" v-if="item.showMallTitle" @click="handleMallToggle" :data-index="index">
                    <text class="sname">{{ item.MallName }}</text>
                    <text class="showtog" v-if="initData.Verification != 2">{{ item.firisOpen ? '收起' : '展开' }}</text>
                  </view>
                  <view class="shopitemcon" v-if="initData.Verification != 2" :style="item.firisOpen ? 'max-height:4260rpx' : 'max-height:0'">
                    <view :class="'foot-item ' + (item.isOpen ? 'open' : 'collapse')">
                      <view class="foot-item-tit notUsed" v-if="item.TypeName">
                        <view>{{ item.TypeName }}</view>
                        <view class="shop-count">（{{ item.ShopList.length }}）</view>
                      </view>
                      <view class="foot-item-list" :id="'board' + index">
                        <view v-for="(itemS, indexS) in item.ShopList" :key="indexS" class="foot-tag-item" :id="'sbord_' + indexS" @click="gotoDetail" :data-mallid="item.MallID" :data-id="itemS.ShopID">
                          {{ itemS.ShopName }}
                        </view>
                      </view>
                      <view v-if="item.isShow" class="foot-item-tit notUsed foot-item-tit-bt" @click="handleShopMore" :data-index="index">
                        <text class="toggle-name">更多</text>
                      </view>
                      <view v-if="item.isShow" class="foot-mask"></view>
                    </view>
                  </view>
                </view>
              </block>
            </view>
          </view>
        </view>
      </view>
    </view>

    <!-- 弹框 -->
    <view @touchmove.stop.prevent="preventTouchMove" @click.stop="closeAlert" class="cuponAlert" v-if="!isshowAlert">
      <view class="alertBox" @click.stop="preventTouchMove">
        <view class="ewm">
          <view class="ewmTitle">{{ initData.Name }}</view>
          <view :class="initData.isBarCode ? 'ermImg2' : 'ermImg'">
            <image v-if="initData.imgUrl != null" :src="home_mDomain + '/' + initData.imgUrl"></image>
          </view>
          <view class="ewmNum">{{ initData.SplitVCode }}</view>
          <view class="ewmInput" v-if="initData.IsPwdForVerify">
            <input :class="showSureBtn ? 'pdrbtn' : ''" @focus="focusBtn" @input="inputBtn" @blur="blurBtn" placeholder-style="color:#ccc;text-align:center;" placeholder="请向商场服务人员询问口令" />
            <text @click.stop="cfCode" :class="'cfCode animated ' + (showSureBtn ? 'fadeIn' : '') + ' ' + (hideSureBtn ? 'fadeOut' : '')"> 确认 </text>
          </view>
        </view>
        <view class="closeBtn" @click="closeAlert"></view>
      </view>
    </view>

    <!-- 转赠好友弹窗 -->
    <view v-if="isGiftPopShow" class="mask dis_block" @touchmove.stop.prevent="preventTouchMove" disable-scroll="true"></view>
    <view v-if="isGiftPopShow" class="archdonatepop" @touchmove.stop.prevent="preventTouchMove" disable-scroll="true">
      <view class="con">
        <view class="tit">券转赠</view>
        <image src="https://i1.mallcoo.cn/sp_mall/6emdyff5-edec-4e69-ada3-4f0113c75c43.png" class="pic"></image>
        <text class="word">在您使用掉这张券之前好友都可以领取，\n好友领取后将从您的券包中移除本券</text>
        <view class="actbtns">
          <view class="copybtn" @click="copyGiftLink">
            <view class="uiconfont uicon-lianjie"></view>
            复制赠送链接
          </view>
          <mc-share btntype="1" shareType="nativeShare" :shareDataGlobal="shareData">
            <view class="sendbtn">
              <view class="uiconfont uicon-haoyou"></view>
              送给我的好友
            </view>
          </mc-share>
        </view>
      </view>
      <view class="uiconfont uicon-close" @click="closeGiftPop"></view>
    </view>

    <!-- 绑定手机号弹窗 -->
    <!-- <mc-bindmobile id="bindMobile" :isShow.sync="isShow" @closepal="closeBindMobile" :showDataContent="couponBindMobileShowDataContent"></mc-bindmobile> -->
  </view>
</template>

<script>
  import { mapState, mapGetters } from 'vuex'
  const CUtil = require('../utils/index.js')
  export default {
    components: {},
    data() {
      return {
        // 是否点击了核销按钮
        isVeripopClick: false,

        // canvas图片URL
        CavsUrl: '',

        // 验证蒙层相关
        showStatusMask: false, // 是否显示蒙层
        showStatus: 0, // 蒙层状态码
        failReson: '', // 失败原因
        timer_i: null, // 定时器
        secDef: 3, // 定时器默认关闭秒数
        sec: 3, // 倒计时秒数

        // 是否通过手机号码验证 0待验证 ,1未绑定 ,2已绑定
        IsAuth: 0,
        // 是否显示绑定手机号弹窗
        isShow: false,
        couponBindMobileShowDataContent: {},

        // 券显示类型控制 1：显示用户未授权获取地理位置 2：显示距离校验不通过 3：显示距离校验通过
        showTypeLimit: null,

        // 是否启用口令核销 首先根据该券是否开启口令核销，如果开启了在检测当前商场是否开启了口令核销
        IsPwdForVerify: false,

        // 券ID
        couponID: '',

        // 首页基础路径
        home_mDomain: '',

        // 券详情数据
        initData: {},
        // 券适用商户列表
        applyMerchList: [],

        // 定时监听券使用情况定时器
        timer_Get: null,

        // 是否隐藏弹窗
        isshowAlert: true,

        // 是否隐藏复制券码按钮
        hiddenCopyBtn: true,

        //是否显示口令核销确定按钮
        showSureBtn: false,
        hideSureBtn: false,
        //是否点击了口令核销确定按钮 防止点击过快连续触发
        isClick: false,
        //口令数值
        codeVal: '',

        // 是否显示转赠弹框
        isGiftPopShow: false,
        // 转赠标识
        donationNo: '',
        // 转赠链接 - H5
        donationUrl: '',
        // 转赠链接 - 小程序
        donationMiniUrl: '',
      }
    },
    computed: {
      ...mapGetters(['mid', 'domain']),
      ...mapState({}),
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad() {
      this.home_mDomain = `${this.domain}a/home`
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {
      if (this.timer_i) {
        clearInterval(this.timer_i)
      }

      if (this.timer_Cav) {
        // timer_Cav字段无任何地方使用，后面考虑清楚后看看是否删除该段代码
        clearInterval(this.timer_Cav)
      }

      this.showStatusMask = false
      this.couponID = this.$Route.query.couponID || 0
      this.getDetail()
    },
    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide() {
      this.closeGetTimer()
    },
    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload() {
      this.closeGetTimer()
    },
    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh() {
      this.handlePullRefresh()
    },
    /**
     * 用户点击右上角分享
     */
    onShareAppMessage() {
      return this.shareData
    },
    methods: {
      // 根据券ID查询券详情
      async getDetail() {
        const res = await this.$axios({
          url: `${process.env.VUE_APP_API_COUPON}/mycoupon/GetDetailByID`,
          data: {
            CouponID: this.couponID,
            UserID: this.uid,
            MallID: this.mid,
          },
        })
        if (res.d) {
          const tempData = res.d
          let imgData = ''

          if (tempData.ShowType == 1 || tempData.ShowType == 4) {
            const size = this.$common.rpx2px(368)
            imgData = this.domain + 'a/home/' + this.mid + '/service/CreateQrCode?code=' + tempData.VCode + '&w=' + size + '&h=' + size
          } else if (tempData.ShowType == 2 || tempData.ShowType == 3) {
            tempData.isBarCode = true
            imgData = `${this.home_mDomain}/${tempData.imgUrl}`
          }
          this.Sa = {
            ...this.Sa,
            sid: '',
            id: this.couponID,
            tit: '券详情',
          }
          tempData.isShowVCode = tempData.ShowType == 1 || tempData.ShowType == 2 || tempData.ShowType == 3 || tempData.ShowType == 4
          tempData.PlatformType = tempData.PlatformType || 1
          tempData.icon = CUtil.GetCouponTypeIcon(tempData.TypeID, tempData.PlatformType)
          tempData.TypeDesc = CUtil.GetCouponTypeName(tempData.TypeID) //券类型

          tempData.SplitVCode = (tempData.SplitVCode || '').replace(/&nbsp;/gi, ' ')
          tempData.PartTime = CUtil.toNullTrim(tempData.PartTime) //使用时间段

          const resPartTime = CUtil.GetUseTimeObj(tempData.PartTimeList, tempData.DPTList)
          tempData.resPartTime = resPartTime

          tempData.ConsumerHotline = CUtil.toNullTrim(tempData.ConsumerHotline)
          tempData.EntranceVoucherInfo = CUtil.toNullTrim(tempData.EntranceVoucherInfo)
          tempData.UseDesc = CUtil.toNullTrim(tempData.UseDesc) != '' ? this.$common.formatRichText(CUtil.toNullTrim(tempData.UseDesc)) : CUtil.toNullTrim(tempData.UseDesc) //备用字段处理

          tempData.RemarkList = CUtil.GetRemarkList(tempData) //格式化时间

          //券列表右侧描述
          tempData.Type = tempData.TypeID

          //获取商户信息
          if (tempData.Verification == 2 || tempData.Verification == 3) {
            this.GetShop(tempData.MallLogo)
          } else {
            //券列表右侧描述
            const descObj = CUtil.GetRightDesc(tempData)
            tempData.isSupportMulti = descObj.isSupportMulti
            tempData.isShowRight = descObj.isShowRight
            tempData.text = descObj.text
            tempData.unit = descObj.unit
            const defImg = this.initData.TypeID == 5 ? 'https://i1.mallcoo.cn/sp_mall/6cxbp8fd-8404-44dc-993e-83c21e4b38f0.png' : 'https://i1.mallcoo.cn/sp_mall/65x4peed-320f-4bb3-9bf2-4b01b7bd3ec2.png' //商户logo处理

            tempData.LogoList = CUtil.GetLogo(tempData, defImg)
          }

          // 业务自定义参数处理
          if (tempData.TypeID === 7 && tempData.Remark1 && tempData.Remark2) {
            if (tempData.Remark1.DescValue) {
              // 根据Remark1的值来处理
              tempData.Remark1.DescValue = tempData.Remark1.DescValue.split(';')
              tempData.Remark2.DescValue = tempData.Remark2.DescValue.split(';')
            } else {
              tempData.Remark1.DescValue = []
              tempData.Remark2.DescValue = []
            }
          }

          this.initData = tempData
          this.CavsUrl = imgData

          // 要不要定时查券使用情况控制字段
          let isSearch = true
          // 暂未生效
          if (tempData.UseState == 3) {
            if (tempData.State == 2) {
              isSearch = false
            } else {
              var now = new Date(tempData.ServerTime)
              var enableTime = new Date(tempData.EnableTime)
              if (now < enableTime) {
                this.IsAuth = 2
                this.showStatus = 6
                this.showStatusMask = true
                isSearch = false
              } else {
                // 不在可用时段
                if (tempData.PartTimeList && tempData.PartTimeList.length) {
                  let isEnableTime = true
                  const week = now.getDay() || 7
                  const isExistEnableWeek = tempData.PartTimeList.some((jtem) => jtem === week)
                  if (!isExistEnableWeek) {
                    isEnableTime = false
                  } else {
                    const currDayIsExsitTimeControl = tempData.DPTList.filter((jtem) => jtem.Week === week)
                    if (currDayIsExsitTimeControl.length) {
                      const isNotInAllTimeRange = currDayIsExsitTimeControl.reduce((acc, current) => {
                        return acc && !CUtil.isTimeInRange(tempData.ServerTime, current.TimeBegin, current.TimeEnd)
                      }, true)
                      if (isNotInAllTimeRange) {
                        isEnableTime = false
                      }
                    }
                  }
                  if (!isEnableTime) {
                    this.showStatus = 3
                    this.showStatusMask = true
                    this.IsAuth = 2
                    isSearch = false
                    // 格式化接口返回的可用时间段字段为UI设计格式
                    try {
                      const arr = tempData.PartTime.split('  ')
                      tempData.PartTimeWeek = arr[0]
                      tempData.PartTimeDate =
                        arr.slice(1).map((item) => {
                          return item.replace(/、/g, '').replace(/ /g, '')
                        }) || []
                    } catch (error) {}
                  }
                }
              }
            }
          }
          if (isSearch && tempData.UseState == 3) {
            // 待使用券，定时监听券使用情况
            this.openGetTimer()
            // 检查当前登录用户是否绑定了手机号
            this.CheckMobileAuth()
            if (tempData.IsPwdForVerify) {
              // 获取商场口令核销开关
              this.GetMallHasPasswordForVerify()
            }
          }

          // 进入页面就判断是否要生成分享数据，为分享做准备
          if (this.$common.isNullOrEmpty(this.donationNo) && tempData.IsDonation) {
            this.donationCreate()
          }

          // 券核销依据定位限制核销范围
          if (tempData.IsUseDist) {
            this.limitUseByLocation()
          }
        }
      },

      // 根据券ID获取商户信息
      async GetShop(mallLogo) {
        const res = await this.$axios({
          url: `${process.env.VUE_APP_API_COUPON}/mycoupon/GetShopByCouponID?couponID=` + this.couponID + '&MallID=' + this.mid,
          data: {},
        })
        if (res) {
          //判断数据是否获取失败
          if (res.m === 0) {
            this.$common.showToast(res.e)
            return
          }

          const data = res.d || []

          if (data.length == 0) {
            let defImg = this.initData.TypeID == 5 ? 'https://i1.mallcoo.cn/sp_mall/6cxbp8fd-8404-44dc-993e-83c21e4b38f0.png' : 'https://i1.mallcoo.cn/sp_mall/65x4peed-320f-4bb3-9bf2-4b01b7bd3ec2.png' //商户logo处理

            if (mallLogo && this.initData.TypeID != 5) {
              defImg = mallLogo
            } //商户logo处理

            const w = 72
            const h = w
            const LogoList = [
              {
                url: this.$common.formatImgUrl(defImg, w, h, 1, 100, '_raw'),
                isDefaultPics: true,
              },
            ]
            this.initData.LogoList = LogoList
            return
          }

          data.forEach((item) => {
            if (item.ShopList) {
              item.ShopList = item.ShopList.filter(function (item) {
                return item.ShopName != null && item.ShopName != ''
              })
            }
          })
          // let option = {
          //   applyMerchList: data,
          // }
          const JoinShopList = []
          let firstMallId = 0
          data.forEach((item, index) => {
            item.showMallTitle = true

            if (index == 0) {
              firstMallId = item.MallID
              item.firisOpen = true
            } else {
              if (item.MallID == firstMallId) {
                item.firisOpen = true
              } else {
                item.firisOpen = false
              }

              if (item.MallID == data[index - 1].MallID) {
                item.showMallTitle = false
              }
            }

            const list = item.ShopList || []
            list.forEach((itemL) => {
              JoinShopList.push({
                Logo: itemL.Logo,
              })
            })
          })
          const defImg = this.initData.TypeID == 5 ? 'https://i1.mallcoo.cn/sp_mall/6cxbp8fd-8404-44dc-993e-83c21e4b38f0.png' : 'https://i1.mallcoo.cn/sp_mall/65x4peed-320f-4bb3-9bf2-4b01b7bd3ec2.png' //商户logo处理

          this.initData.Type = this.initData.TypeID
          this.initData.JoinShopList = JoinShopList

          //券列表右侧描述
          const descObj = CUtil.GetRightDesc(this.initData)
          this.initData.isSupportMulti = descObj.isSupportMulti
          this.initData.isShowRight = descObj.isShowRight
          this.initData.text = descObj.text
          this.initData.unit = descObj.unit
          this.applyMerchList = data
          this.initData.LogoList = CUtil.GetLogo(this.initData, defImg)

          //处理商户信息展示中超过2行显示更多按钮
          this.$nextTick(async () => {
            for (let i = 0; i < data.length; i++) {
              if (data[i].ShopList && data[i].ShopList.length > 1) {
                let firstOne = 0
                let firstHeight = 0
                const res1 = await this.$common.queryElementInfoSync(`#sbord_${0}`, null)
                const res2 = await this.$common.queryElementInfoSync(`#sbord_${data[i].ShopList.length - 1}`, null)
                if (res1 != null) {
                  firstOne = res1.top
                  firstHeight = res1.height
                }
                if (res2 != null) {
                  data[i].isShow = res2.top - firstOne >= 2 * (firstHeight + 10)
                }
              }
            }
            this.applyMerchList = data.concat()
            this.$forceUpdate() //强制渲染数据要加
          })
        }
      },

      // 定时监听券使用情况
      openGetTimer() {
        if (this.timer_Get != null) {
          return
        }
        this.timer_Get = setInterval(() => {
          this.GetItem()
        }, 1000)
      },

      // 关闭定时监听券使用情况定时器
      closeGetTimer() {
        if (this.timer_Get != null) {
          clearInterval(this.timer_Get)
          this.timer_Get = null
        }
      },

      // 定时监听券使用情况逻辑
      async GetItem() {
        const [err, res] = await this.$axios({
          url: `${process.env.VUE_APP_API_COUPON}/mycoupon/GetDetailByID`,
          data: {
            CouponID: this.couponID,
            UserID: this.uid,
            MallID: this.mid,
          },
        })
          .then((res) => [null, res])
          .catch((err) => [err, null])
        if (res) {
          if (res.d) {
            const tempData = res.d

            if (this.initData.UseState == tempData.UseState && this.initData.State == tempData.State) {
              return
            }

            tempData.TypeDesc = CUtil.GetCouponTypeName(tempData.TypeID) //券类型

            tempData.VCode = CUtil.formatVCode(tempData.VCode)
            tempData.PartTime = CUtil.toNullTrim(tempData.PartTime) //使用时间段

            const resPartTime = CUtil.GetUseTimeObj(tempData.PartTimeList, tempData.DPTList)
            tempData.resPartTime = resPartTime

            tempData.ConsumerHotline = CUtil.toNullTrim(tempData.ConsumerHotline)
            tempData.EntranceVoucherInfo = CUtil.toNullTrim(tempData.EntranceVoucherInfo)
            tempData.LogoList = this.initData.LogoList
            tempData.SplitVCode = (tempData.SplitVCode || '').replace(/&nbsp;/gi, ' ')
            // let isSearch = true
            this.initData = tempData
            this.IsAuth = 0
            this.showStatusMask = false
            //暂未生效
            if (tempData.UseState == 3) {
              if (tempData.State == 2) {
                // isSearch = false
              } else {
                var now = new Date(tempData.ServerTime)
                var enableTime = new Date(tempData.EnableTime)

                if (now < enableTime) {
                  this.IsAuth = 2
                  this.showStatus = 6
                  this.showStatusMask = true
                  // isSearch = false
                } else {
                  // 不在可用时段
                  if (tempData.PartTimeList && tempData.PartTimeList.length) {
                    let isEnableTime = true
                    const week = now.getDay() || 7
                    const isExistEnableWeek = tempData.PartTimeList.some((jtem) => jtem === week)
                    if (!isExistEnableWeek) {
                      isEnableTime = false
                    } else {
                      const currDayIsExsitTimeControl = tempData.DPTList.filter((jtem) => jtem.Week === week)
                      if (currDayIsExsitTimeControl.length) {
                        const isNotInAllTimeRange = currDayIsExsitTimeControl.reduce((acc, current) => {
                          return acc && !CUtil.isTimeInRange(tempData.ServerTime, current.TimeBegin, current.TimeEnd)
                        }, true)
                        if (isNotInAllTimeRange) {
                          isEnableTime = false
                        }
                      }
                    }
                    if (!isEnableTime) {
                      this.showStatus = 3
                      this.showStatusMask = true
                      this.IsAuth = 2
                      try {
                        const arr = tempData.PartTime.split('  ')
                        tempData.PartTimeWeek = arr[0]
                        tempData.PartTimeDate =
                          arr.slice(1).map((item) => {
                            return item.replace(/、/g, '').replace(/ /g, '')
                          }) || []
                      } catch (error) {}
                    }
                  }
                }
              }
            }
            //刷新上一页数据
            this.changeParentData()
            this.closeGetTimer()
          }
        }
        if (err) {
          this.closeGetTimer()
        }
      },

      // 刷新上一页数据
      changeParentData() {
        var pages = getCurrentPages() //当前页面栈
        if (pages.length > 1) {
          var beforePage = pages[pages.length - 2] //获取上一个页面实例对象
          if (beforePage.changeData) {
            beforePage.changeData() //触发父页面中的方法
          }
        }
      },

      /**
       * 检查当前登录用户是否绑定了手机号
       * 根据绑定情况决定是否显示提醒用户绑定手机号内容
       */
      async CheckMobileAuth() {
        const res = await this.$axios({
          url: `${process.env.VUE_APP_API_COUPON}/mycoupon/CheckMobileAuth`,
          data: {
            MallID: this.mid,
          },
        })
        if (res.m == 1) {
          this.IsAuth = res.d ? 2 : 1
        }
      },

      //获取商场口令核销开关
      async GetMallHasPasswordForVerify() {
        const res = await this.$axios({
          url: `${process.env.VUE_APP_API_COUPON}/Mall/GetHasPasswordForVerify?mallID=` + this.mid,
          data: {},
        })
        if (res) {
          //判断数据是否获取失败
          if (res.m == 0) {
            this.$common.showToast(res.e)
            return
          }
          //如果商场关闭啦口令核销功能，则不管券是否启用都将被强制关闭
          this.IsPwdForVerify = res.d
        }
      },

      // 券核销依据定位限制核销范围
      limitUseByLocation() {
        const that = this
        this.$common.getLocation({
          compFunc: function (res) {
            console.log('getLocation  1', res)
            if (res.longitude && res.latitude) {
              that.limitUseByLocationCheck(res)
            } else {
              that.showTypeLimit = 1 // 显示用户未授权获取地理位置
              uni.showToast({
                title: '请开启定位，并于一分钟后重试',
                icon: 'none',
                duration: 2000,
              })
            }
          },
        })
      },

      // 券核销依据定位限制核销范围 - 根据距离校验逻辑
      async limitUseByLocationCheck(userLocation) {
        const res = await this.$axios({
          url: `${process.env.VUE_APP_API_COUPON}/CouponCheck/CheckUseDist`,
          data: {
            MallID: this.mid,
            Loc: {
              Longitude: userLocation.longitude,
              Latitude: userLocation.latitude,
            },
            VCodeList: [this.initData.VCode],
          },
        })
        if (res.d) {
          const checkResult = res.d.CheckUseDistList[0].CheckOK
          if (checkResult) {
            this.showTypeLimit = 3 // 显示距离校验通过
          } else {
            this.showTypeLimit = 2 // 显示距离校验不通过
          }
        }
      },

      // 下拉刷新执行逻辑
      handlePullRefresh() {
        uni.stopPullDownRefresh()
        this.IsAuth = 0
        this.showStatusMask = false
        this.closeGetTimer()
        this.getDetail()
      },

      // 长按券码显示复制券码按钮
      showCopyBtn() {
        this.hiddenCopyBtn = false
      },

      // 点击复制券码按钮
      copyVcode(e) {
        this.$common.setClipboardData(e.currentTarget.dataset.code).then(() => {
          this.hiddenCopyBtn = true
        })
      },

      // 点击其他区域隐藏复制券码按钮
      cancelCopy(e) {
        this.hiddenCopyBtn = true
      },

      // //点击核销
      // VeripopClick() {
      //   this.ShowPwdForVerifyDiv()
      // },
      // //打开口令核销DIV
      // ShowPwdForVerifyDiv() {
      //   if (!this.IsAuth) {
      //     //跳转到绑定手机号码页面
      //     this.$common.goRoutePage({
      //       url: this.domain + 'a/user/' + this.mid + '/bindmobile?redirectUrl=' + encodeURIComponent(this.pageUrl)
      //     })
      //     return
      //   }

      //   this.isVeripopClick = false
      // },

      // 口令核销输入框聚焦
      focusBtn(e) {},

      // 口令核销输入框输入
      inputBtn(e) {
        this.showSureBtn = e.detail.value != ''
        this.hideSureBtn = e.detail.value == ''
        this.codeVal = e.detail.value
      },

      // 口令核销输入框失焦
      blurBtn(e) {
        this.codeVal = e.detail.value
        this.showSureBtn = e.detail.value != ''
        this.hideSureBtn = e.detail.value == ''
      },

      // 隐藏口令核销确定按钮
      closeAlert() {
        this.hideSureBtn = false
      },

      // 点击口令核销确定按钮
      cfCode(e) {
        const index = e.currentTarget.dataset.index
        if (index != 1) {
          return
        }
        this.PwdForVerify()
      },

      //口令核销执行逻辑
      async PwdForVerify() {
        if (this.isClick) return

        this.maskStatusChage(true, 8)
        this.isClick = true

        if (this.codeVal == '' || !this.showSureBtn) {
          this.$common.showToast('核销口令不能为空')
          this.isClick = false
          return
        }

        this.closeAlert()
        const [err, res] = await this.$axios({
          url: `${process.env.VUE_APP_API_COUPON}/mycoupon/PasswordVerification`,
          data: {
            vcode: CUtil.formatCon(this.initData.VCode),
            pwd: this.codeVal,
            mallID: this.mid,
            ChangeChannel: this._type,
          },
        })
          .then((res) => [null, res])
          .catch((err) => [err, null])
        if (res) {
          //核销成功
          this.showStatusMask = true
          this.showStatus = 1
          this.$common.showToast('核销成功')
          this.getDetail()
          //刷新上一页数据
          this.changeParentData()
        }
        if (err) {
          this.isClick = false
          let failReson = ''

          if (err == undefined && err.m == undefined) {
            failReson = '核销失败'
            this.maskStatusChage(true, 7, failReson)
            return
          }

          switch (err.m) {
            //判断是否启用啦口令核销功能，而手机没有通过验证
            case 29:
              //跳转到登录页面
              this.$common.goAuthPage({ url: this.pageUrl })
              return
            case 634:
              failReson = '口令核销功能已关闭'
              break
            default:
              failReson = err.e
          }

          this.maskStatusChage(true, 7, failReson)
        }
      },

      // 验证蒙层状态控制
      maskStatusChage(showStatusMask, showStatus, failReson) {
        this.showStatusMask = showStatusMask || false
        this.showStatus = showStatus || 0
        this.failReson = failReson || ''

        if (showStatusMask && showStatus == 7) {
          if (this.timer_i) {
            clearInterval(this.timer_i)
          }
          let i = this.secDef - 1
          this.timer_i = setInterval(() => {
            if (i == 0) {
              clearInterval(this.timer_i)
              this.maskStatusChage(false)
              this.sec = this.secDef
              return
            }
            this.sec = i
            i -= 1
          }, 1000)
        }
      },

      // 商场 - 展开/收起
      handleMallToggle(e) {
        var idx = e.currentTarget.dataset.index
        var applyMerchList = this.applyMerchList
        var mallid = applyMerchList[idx].MallID
        var firisOpen = applyMerchList[idx].firisOpen
        applyMerchList.forEach((item) => {
          if (item.MallID == mallid) {
            item.firisOpen = !firisOpen
          }
        })
        this.applyMerchList = applyMerchList
      },

      // 商户 - 更多
      handleShopMore(e) {
        var idx = e.currentTarget.dataset.index
        this.applyMerchList[idx].isOpen = !this.applyMerchList[idx].isOpen
        this.applyMerchList[idx].isShow = false
        this.applyMerchList = this.applyMerchList.concat()
      },

      // 点击商户跳转到商户详情页
      gotoDetail(e) {
        const id = e.currentTarget.dataset.id
        const mallid = e.currentTarget.dataset.mallid
        if (mallid == this.mid) {
          const url = 'v/shop/detail/detail?id=' + id
          this.$common.goRoutePage({
            url,
          })
        }
      },

      // 点击绑定手机号按钮
      bindPhone(e) {
        // this.isShow = true
        this.$common.goRoutePage({
          url: this.domain + 'a/user/' + this.mid + '/bindmobile?redirectUrl=' + encodeURIComponent(this.pageUrl),
        })
      },

      // 绑定手机号时候合并积分等情况
      showDataBindMobile() {
        this.couponBindMobileShowDataContent = Object.assign({}, this.couponBindMobileShowDataContent)
      },

      // 关闭绑定手机号弹框并刷新当前页面
      closeBindMobile() {
        this.getDetail()
      },

      // 点击转赠好友按钮
      openGiftPop() {
        this.isGiftPopShow = true
      },

      // 券创建转赠
      async donationCreate() {
        const [err, res] = await this.$axios({
          url: `${process.env.VUE_APP_API_COUPON}/donation/create`,
          data: {
            MallID: this.mid,
            CouponID: this.initData.ID,
          },
        })
          .then((res) => [null, res])
          .catch((err) => [err, null])
        if (res) {
          if (res.m == 1) {
            this.donationNo = res.d.DonationNo
            this.donationUrl = `${this.domain}v/coupon/mycoupon/couponReceive?donationno=${res.d.DonationNo}&mid=${this.mid}`
            this.donationMiniUrl = `/v/index/index?mid=${this.mid}&url=${encodeURIComponent(`/v/coupon/mycoupon/couponReceive?donationno=${res.d.DonationNo}&mid=${this.mid}`)}`
            // 动态设置分享数据
            this.shareData = Object.assign(
              {},
              {
                title: '送给你一张' + this.initData.TypeDesc,
                path: this.donationMiniUrl,
                imageUrl: 'https://i1.mallcoo.cn/sp_mall/64ne5b0a-069a-4638-944b-88cc81088604.png',
              }
            )
            //刷新上一页数据
            this.changeParentData()
          }
        }
        if (err) {
          this.$common.showToast(err?.e)
        }
      },

      // 关闭转赠好友弹窗
      closeGiftPop() {
        this.isGiftPopShow = false
      },

      // 点击复制赠送链接按钮
      copyGiftLink() {
        this.copyLink()
      },

      // 复制链接
      copyLink() {
        this.$common.setClipboardData(this.donationUrl).then(() => {
          this.$common.showToast('复制成功，快去粘贴送给好友吧')
        })
      },
    },
  }
</script>

<style lang="scss">
  page {
    min-height: 100vh;
    background-color: #fbfbfb;
  }
</style>
<style lang="scss" scoped>
  @import '/assets/coupon.scss';
  .cur {
    color: $theme-color !important;
  }
  .c_fail {
    color: #fe6161;
  }
  .c_suc {
    color: #45bb44;
  }
  .c_normal {
    color: $gray-300;
  }

  .couponbagDetail {
    .linner {
      padding: 20rpx 30rpx 60rpx;
    }
    .detail-head {
      width: 100%;
      background-color: $block-bg-white;
      border-radius: 16rpx;
      box-shadow: 0 0 32rpx 0 rgba(0, 0, 0, 0.06);
      .detail-head-line {
        width: 100%;
        height: 2rpx;
        border-bottom: 2rpx dashed $bg-gray-color;
        position: relative;

        &::before {
          position: absolute;
          content: '';
          width: 20rpx;
          height: 20rpx;
          top: -9rpx;
          left: -10rpx;
          background: $bg-gray-color;
          border-radius: 10rpx;
          z-index: 3;
        }

        &::after {
          position: absolute;
          content: '';
          width: 20rpx;
          height: 20rpx;
          top: -9rpx;
          right: -10rpx;
          background: $bg-gray-color;
          border-radius: 10rpx;
          z-index: 3;
        }
      }

      // .detail-head-time {
      //   padding-bottom: 27rpx;

      //   .detail-head-notUsed {
      //     padding: 30rpx 0 0 30rpx;
      //     line-height: 44rpx;
      //     color: $gray-300;
      //     font-size: $h5-font-size;
      //   }

      //   .detail-head-hasUsed {
      //     padding: 30rpx 0 0 30rpx;
      //     line-height: 44rpx;
      //     color: $gray-300;
      //     font-size: $h5-font-size;
      //     position: relative;

      //     > view {
      //       text {
      //         color: $gray-300;
      //       }

      //       .sj {
      //         color: $theme-color;
      //       }
      //     }

      //     image {
      //       position: absolute;
      //       bottom: -26rpx;
      //       right: 0;
      //       width: 100rpx;
      //       height: 100rpx;
      //       opacity: 0.5;
      //     }
      //   }

      //   .detail-head-beOver {
      //     padding: 50rpx 0 0 30rpx;
      //     line-height: 44rpx;
      //     color: $gray-300;
      //     font-size: $h5-font-size;
      //     position: relative;

      //     image {
      //       position: absolute;
      //       bottom: -50rpx;
      //       right: 0;
      //       width: 100rpx;
      //       height: 100rpx;
      //       opacity: 0.5;
      //     }
      //   }
      // }
    }

    .detail-middle {
      margin-top: 16rpx;
      background-color: $block-bg-white;
      border-radius: 16rpx;
      padding: 38rpx 32rpx;
      box-shadow: 0 0 32rpx 0 rgba(0, 0, 0, 0.06);
      .detail-middle-title {
        font-weight: bold;
      }
      .middle-up {
        margin-top: 68rpx;
      }
      .middle-item {
        margin: 32rpx 0 0;

        .middle-item-tit {
          color: $gray-300;
          line-height: 24rpx;
          margin-bottom: 12rpx;
        }

        .middle-item-content {
          color: $gray-500;
          font-size: $h4-font-size;
          &:not(.rich-text) {
            line-height: 34rpx;
          }
          .rich-text {
            line-height: 1.4;
          }
          .text-wrap {
            margin-bottom: 16rpx;
            color: #444;
            &:last-child {
              margin-bottom: 0;
            }
            .big-text {
              font-size: 28rpx;
            }
            .small-text-list {
              font-size: 20rpx;
              margin-top: 12rpx;
              display: flex;
              align-items: center;
              flex-wrap: wrap;
              .small-text {
                display: flex;
                align-items: center;
                justify-content: center;
                background: #f1f1f1;
                border: 2rpx solid #e8e8e8;
                border-radius: 18rpx;
                margin-right: 10rpx;
                padding: 0 10rpx;
              }
            }
          }
        }
      }

      .foot-item {
        margin: 36rpx 0 0;
        position: relative;
        .foot-item-tit {
          display: flex;
          align-items: flex-end;
          font-size: $h4-font-size;
          color: $gray-300;
          // margin: 0 30rpx;
          position: relative;
          .shop-count {
            color: $gray-200;
            font-size: $h5-font-size;
          }
          // &.hasUsed {
          //   display: inline-block;
          //   padding-right: 25rpx;

          //   &::after {
          //     display: block;
          //     content: '';
          //     width: 12rpx;
          //     height: 12rpx;
          //     border: #999 solid;
          //     border-width: 1rpx 1rpx 0 0;
          //     transform: rotate(-45deg);
          //     position: absolute;
          //     top: 12rpx;
          //     right: 0;
          //   }
          // }

          &.notUsed {
            .toggle-name {
              float: right;
              padding-right: 25rpx;
              position: relative;

              &::after {
                display: block;
                content: '';
                width: 12rpx;
                height: 12rpx;
                border: #999 solid;
                border-width: 1rpx 1rpx 0 0;
                transform: rotate(-45deg);
                position: absolute;
                top: 12rpx;
                right: 0;
              }
            }
          }
        }
        .foot-item-tit-bt {
          margin-top: 10rpx;
          display: flex;
          align-items: center;
          justify-content: center;
          .toggle-name {
            float: none;
          }
        }
        .foot-item-list {
          margin-top: 32rpx;
          max-height: 6000rpx;
          transition: max-height 2s cubic-bezier(0, 0, 0.5, 1);

          .foot-tag-item {
            display: inline-block;
            font-size: $h5-font-size;
            color: $theme-color;
            background: rgba(254, 242, 223, 0.8);
            padding: 0 20rpx;
            margin: 0 20rpx 24rpx 0;
            border-radius: 20rpx;
            line-height: 36rpx;
          }
        }

        &.collapse {
          // .hasUsed {
          //   &::after {
          //     top: 6rpx;
          //     transform: rotate(135deg);
          //   }
          // }

          .notUsed {
            .toggle-name {
              &::after {
                top: 6rpx;
                transform: rotate(135deg);
              }
            }
          }

          .foot-item-list {
            max-height: 120rpx;
            overflow: hidden;
            transition: max-height 0.6s cubic-bezier(0, 0, 0.1, 1);
          }
        }
      }
    }

    .detail-foot {
      margin-top: 20rpx;
      background-color: $block-bg-white;
      border-radius: 16rpx;
      padding: 30rpx $padlr_normal;

      .detail-foot-h2 {
        font-weight: bold;
      }

      .foot-item {
        margin: 20rpx 0 0;

        .foot-item-tit {
          display: flex;
          align-items: flex-end;
          font-size: $h4-font-size;
          color: $gray-300;
          position: relative;
          .shop-count {
            color: $gray-200;
            font-size: $h5-font-size;
          }
          // &.hasUsed {
          //   display: inline-block;
          //   padding-right: 25rpx;

          //   &::after {
          //     display: block;
          //     content: '';
          //     width: 12rpx;
          //     height: 12rpx;
          //     border: #999 solid;
          //     border-width: 1rpx 1rpx 0 0;
          //     transform: rotate(-45deg);
          //     position: absolute;
          //     top: 12rpx;
          //     right: 0;
          //   }
          // }

          &.notUsed {
            .toggle-name {
              float: right;
              padding-right: 25rpx;
              position: relative;

              &::after {
                display: block;
                content: '';
                width: 12rpx;
                height: 12rpx;
                border: #999 solid;
                border-width: 1rpx 1rpx 0 0;
                transform: rotate(-45deg);
                position: absolute;
                top: 12rpx;
                right: 0;
              }
            }
          }
        }
        .foot-item-tit-bt {
          margin-top: 22rpx;
          display: flex;
          align-items: center;
          justify-content: center;
          .toggle-name {
            float: none;
          }
        }
        .foot-item-list {
          margin-top: 20rpx;
          max-height: 6000rpx;
          transition: max-height 2s cubic-bezier(0, 0, 0.5, 1);

          .foot-tag-item {
            display: inline-block;
            font-size: $h5-font-size;
            color: $theme-color;
            background: rgba(254, 242, 223, 1);
            padding: 0 20rpx;
            margin: 0 10rpx 20rpx 0;
            border-radius: 20rpx;
            line-height: 40rpx;
          }
        }

        &.collapse {
          // .hasUsed {
          //   &::after {
          //     top: 6rpx;
          //     transform: rotate(135deg);
          //   }
          // }

          .notUsed {
            .toggle-name {
              &::after {
                top: 6rpx;
                transform: rotate(135deg);
              }
            }
          }

          .foot-item-list {
            max-height: 120rpx;
            overflow: hidden;
            transition: max-height 0.6s cubic-bezier(0, 0, 0.1, 1);
          }
        }
      }
    }
  }

  // .couponbag-btn {
  //   width: 100%;
  //   padding: 20rpx $padlr_normal;
  //   position: fixed;
  //   bottom: 0;
  //   background-color: $block-bg-white;

  //   .use-btn {
  //     width: 100%;
  //     height: 80rpx;
  //     line-height: 80rpx;
  //     text-align: center;
  //     font-size: $h3-font-size;
  //     border-radius: 40rpx;
  //     color: $white;
  //     background: $btn-bg;
  //   }

  //   &.couponbag-btn-two {
  //     overflow: hidden;

  //     .cancel-btn {
  //       background: none;
  //       border: 1rpx solid #ddd;
  //       color: #333;
  //     }

  //     .use-btn {
  //       float: left;
  //       width: 44%;
  //       margin-left: 4%;
  //     }
  //   }
  // }

  .cuponAlert {
    position: fixed;
    top: 0;
    left: 0;
    width: 100%;
    height: 100%;
    background: rgba(0, 0, 0, 0.6);

    .alertBox {
      width: 86%;
      background-color: $block-bg-white;
      border-radius: 32rpx;
      position: relative;
      transform: translate(-50%, -50%);
      top: 50%;
      left: 50%;

      .ewm {
        width: 74%;
        margin: 0 auto;
        padding: 60rpx 0;
        text-align: center;

        .ewmTitle {
          margin: 0 10rpx;
          font-size: 44rpx;
          color: $gray-500;
        }

        .ermImg {
          width: 368rpx;
          height: 368rpx;
          margin: 40rpx auto 0;

          image {
            width: 100%;
            height: 100%;
          }
        }

        .ermImg2 {
          height: 148rpx;
          margin: 40rpx auto 20rpx;

          image {
            width: 100%;
            height: 100%;
          }
        }

        .ewmNum {
          margin-top: 10rpx;
          color: $gray-500;
          font-size: $h3-font-size;
        }

        .ewmInput {
          margin-top: 40rpx;
          height: 88rpx;
          border-radius: 44rpx;
          border: 1rpx solid #ddd;
          position: relative;

          input {
            margin: 0 40rpx;
            height: 100%;
            font-size: $h3-font-size;
            color: $black;
            text-align: left;
          }

          .cfCode {
            position: absolute;
            right: 10rpx;
            top: 10rpx;
            line-height: 68rpx;
            padding: 0 30rpx;
            border-radius: 40rpx;
            font-size: $h5-font-size;
            color: $white;
            background: $btn-bg;
          }
        }
      }

      .closeBtn {
        position: absolute;
        bottom: -150rpx;
        left: 50%;
        margin-left: -40rpx;
        width: 80rpx;
        height: 80rpx;
        border-radius: 40rpx;
        border: 1rpx solid #fff;

        &::before {
          display: block;
          content: '';
          width: 40rpx;
          height: 4rpx;
          background-color: $block-bg-white;
          transform: rotate(135deg);
          margin: 36rpx 0 0 18rpx;
          position: absolute;
        }

        &::after {
          display: block;
          content: '';
          width: 40rpx;
          height: 4rpx;
          background-color: $block-bg-white;
          transform: rotate(45deg);
          margin: 36rpx 0 0 18rpx;
          position: absolute;
        }
      }
    }
  }

  // .couponbag-btn {
  //   padding-bottom: calc(20rpx + var(--safe-bottom)) !important;
  // }

  .pdrbtn {
    padding-right: 116rpx;
  }

  .animated {
    animation-duration: 1s;
    animation-fill-mode: both;
  }

  .cfCode {
    opacity: 0;
  }

  @keyframes fadeIn {
    from {
      opacity: 0;
    }

    to {
      opacity: 1;
    }
  }

  .fadeIn {
    animation-name: fadeIn;
  }

  @keyframes fadeOut {
    from {
      opacity: 1;
    }

    to {
      opacity: 0;
    }
  }

  .fadeOut {
    animation-name: fadeOut;
  }

  .pdrbtn {
    padding-right: 116rpx;
  }

  .XBottmon {
    padding-bottom: 68rpx;
  }

  // 券详情
  @keyframes rotation_animate {
    from {
      transform: rotate(0deg);
    }
    to {
      transform: rotate(360deg);
    }
  }

  .detail-inner {
    position: relative;
    padding: 40rpx 0;
    .card-no {
      position: relative;
      padding: 18rpx 0 24rpx;
      font-size: $h1-font-size;
      text-align: center;
      color: $gray-500;
      word-break: break-all;
      font-weight: 550;
      &.del-line {
        text-decoration: line-through;
      }
      &.disabled {
        color: $gray-300;
      }
      &.card-no--long {
        font-size: $h5-font-size;
      }
      .card-copy-btn {
        position: absolute;
        bottom: 100%;
        left: 50%;
        transform: translateX(-50%);
        font-size: 29rpx;
        color: $white;
        background: rgba(0, 0, 0, 0.8);
        padding: 10rpx 20rpx;
        border-radius: 30rpx;
        &::after {
          content: '';
          width: 0;
          height: 0;
          position: absolute;
          left: 50%;
          top: 100%;
          transform: translateX(-50%);
          border-style: solid;
          border-width: 8rpx;
          border-top-color: rgba(0, 0, 0, 0.8);
          border-left-color: transparent;
          border-right-color: transparent;
        }
      }
    }
    .status {
      text-align: center;
      .txt-no {
        margin-top: 16rpx;
        line-height: 1.4;
        font-size: $h4-font-size;
        color: $gray-500;
        word-break: break-all;
      }
      .txt {
        margin-top: 16rpx;
        font-size: $h4-font-size;
        word-break: break-all;
      }
      .detail {
        margin-top: 12rpx;
        font-size: $h4-font-size;
        color: $gray-400;
        word-break: break-all;
      }
      .count-time {
        font-size: $h4-font-size;
        color: $gray-300;
        margin-top: 27rpx;
      }
      .part-time {
        margin-top: 12rpx;
        font-size: 28rpx;
        color: #666;
        display: flex;
        flex-wrap: wrap;
        justify-content: center;
        padding: 0 88rpx;
        .time-item:not(:last-child)::after {
          content: '；';
        }
        .time-item:last-child::after {
          content: ' 时间段内可用';
        }
      }
      .icon {
        display: inline-block;
        vertical-align: middle;
        width: 130rpx;
        height: 130rpx;
        background-repeat: no-repeat;
        background-size: 130rpx;
        &.icon-phone {
          background-image: url('https://i1.mallcoo.cn/sp_mall/75u3r6c6-5351-4968-8f58-5e6643e64a5f.png');
        }
        &.icon-location {
          background-image: url('https://i1.mallcoo.cn/sp_mall/67z7s387-55fe-4e8d-ad1a-682b390ee20a.png');
        }
        &.icon-verify {
          background-image: url('https://i1.mallcoo.cn/sp_mall/78u6r62b-6a34-42a0-881c-1dcbcffa2abb.png');
          width: 110rpx;
          height: 120rpx;
          background-size: 110rpx;
          transform: rotate(360deg);
          animation: rotation_animate 1.2s linear infinite;
        }
        &.icon-time {
          background-image: url('https://i1.mallcoo.cn/sp_mall/75uer96b-0b86-47b0-85d9-afb05ff3fd76.png');
        }
        &.icon-void {
          background-image: url('https://i1.mallcoo.cn/sp_mall/77u9r69c-d27f-446f-8715-069a17381e31.png');
        }
        &.icon-frozen {
          background-image: url('https://i1.mallcoo.cn/sp_mall/71u7r893-1954-4218-97fd-f0be644557a7.png');
        }
        &.icon-noeffect {
          background-image: url('https://i1.mallcoo.cn/sp_mall/7cu3rbdb-af65-4dde-848d-91050b6e76b4.png');
        }
      }
    }
    .no-login {
      padding: 20rpx 0 73rpx;
      text-align: center;
      .bindtel-btn {
        display: inline-block;
        min-width: 247rpx;
        max-width: 100%;
        @extend %ellipsis;
        height: 80rpx;
        line-height: 80rpx;
        text-align: center;
        border-radius: 40rpx;
        font-size: $h3-font-size;
        color: $white;
        background: $btn-bg;
        margin-top: 57rpx;
      }
    }
    .ercode-inner {
      position: relative;
      display: flex;
      align-items: center;
      justify-content: center;
      min-height: 368rpx;
      .img {
        width: 100%;
        height: 100%;
      }
      .ercode-type1 {
        display: inline-block;
        width: 368rpx;
        height: 368rpx;
      }
      .ercode-type2 {
        display: inline-block;
        width: 100%;
        height: 148rpx;
      }
      .status-mask {
        position: absolute;
        top: 0;
        left: 0;
        right: 0;
        bottom: 0;
        width: 100%;
        height: 100%;
        display: flex;
        align-items: center;
        justify-content: center;
        background: rgba(255, 255, 255, 0.95);
      }
    }
    .detail-time {
      text-align: center;
      .useful-date {
        font-size: $h5-font-size;
        color: $gray-300;
      }
      .expire-date {
        font-size: $h5-font-size;
        color: $gray-300;
        margin-top: 15rpx;
      }
      .ptag-status {
        font-size: $h4-font-size;
        color: $gray-300;
      }
    }
    .donbox {
      text-align: center;
      color: $theme-color;
      padding: 60rpx 0 10rpx;
      font-size: 28rpx;
      font-weight: bold;
      @include flexform();
      .uicon-giftIcon {
        font-size: 30rpx;
        margin-right: 10rpx;
      }
    }
  }
  .archdonatepop {
    position: fixed;
    top: 50%;
    left: 10%;
    margin-top: -474rpx;
    // transform: translate(-50%, -50%);
    z-index: 100;
    width: 80%;
    .con {
      background: #fff;
      border-radius: 16px;
      padding: 21px 15px 18px;
      text-align: center;
      .tit {
        color: #333;
        font-weight: bold;
        text-align: center;
        font-size: 18px;
      }
      .pic {
        width: 182px;
        height: 141px;
        display: block;
        margin: 20px auto;
      }
      .word {
        font-size: 14px;
        color: #999;
        text-align: center;
        line-height: 20px;
      }
      .actbtns {
        .copybtn {
          display: flex;
          width: 190px;
          height: 40px;
          justify-content: center;
          align-items: center;
          font-size: 16px;
          color: $theme-color;
          background: transparent;
          border: 1px $theme-color solid;
          border-radius: 40px;
          margin: 16px auto 0;
          .uicon-lianjie {
            margin-right: 15rpx;
          }
        }
        .sendbtn {
          display: flex;
          width: 190px;
          height: 40px;
          justify-content: center;
          align-items: center;
          font-size: 16px;
          font-weight: bold;
          color: #fff;
          background-image: $btn-bg;
          border-radius: 40px;
          margin: 16px auto 0;
          position: relative;
          .uicon-haoyou {
            margin-right: 15rpx;
          }
        }
      }
    }
    .uicon-close {
      margin: 40px auto 0;
      text-align: center;
      display: block;
      &:before {
        font-size: 70rpx;
        color: #fff;
      }
    }
  }

  .command-frame {
    display: flex;
    align-items: center;
    border-radius: 44rpx;
    border: 2rpx solid #ddd;
    height: 88rpx;
    padding: 0 10rpx;
    width: 486rpx;
    margin: 6rpx auto 30rpx;
    font-size: $h4-font-size;
    &.active {
      border-color: $theme-color;
    }
    .command-input {
      flex: 1;
      height: 100%;
      border: 0;
      color: $gray-500;
      font-weight: bold;
      padding: 0 20rpx;
    }
    .command-btn {
      min-width: 128rpx;
      height: 64rpx;
      line-height: 64rpx;
      border-radius: 48rpx;
      background: $btn-bg;
      color: $white;
      text-align: center;
      font-size: $h4-font-size;
    }
  }
  .btn-wrap {
    display: flex;
    justify-content: center;
    .gopark-btn {
      min-width: 200rpx;
      padding: 0 32rpx;
      height: 80rpx;
      margin: 8rpx auto 30rpx;
      line-height: 80rpx;
      font-size: $h3-font-size;
      font-weight: bold;
      color: $white;
      text-align: center;
      background: $btn-bg;
      border-radius: 48rpx;
      @extend %ellipsis;
    }
    .tip-btn {
      color: #444;
      font-size: 28rpx;
      margin: 0 0 10rpx 0;
      text-align: center;
      padding: 0 32rpx;
    }
  }
  .foot-mask {
    position: absolute;
    left: 0;
    bottom: 32rpx;
    width: 100%;
    height: 60rpx;
    background-image: linear-gradient(180deg, rgba(255, 255, 255, 0.5) 0%, white 100%);
  }

  .shopitemtog {
    display: flex;
    justify-content: space-between;
    padding-top: 28rpx;
    &.open .showtog::after {
      content: '';
      transform: rotate(135deg);
      top: 6rpx;
    }
    .sname {
      color: #333;
      font-size: 28rpx;
    }
    .showtog {
      color: #999;
      padding-right: 32rpx;
      position: relative;
      &::after {
        display: block;
        content: '';
        width: 12rpx;
        height: 12rpx;
        position: absolute;
        border: #999 solid;
        border-width: 1rpx 1rpx 0 0;
        transform: rotate(-45deg);
        top: 14rpx;
        right: 8rpx;
      }
    }
  }
  .shopitemcon {
    transition: max-height ease 0.5s;
    overflow: hidden;
  }

  // 业务自定义参数
  .detail-business {
    margin-top: 16rpx;
    background-color: $block-bg-white;
    border-radius: 16rpx;
    padding: 38rpx 32rpx;
    box-shadow: 0 0 32rpx 0 rgba(0, 0, 0, 0.06);
    .business-item-wrap {
      margin-bottom: 24rpx;
      &:last-child {
        margin-bottom: 0;
      }
      .business-item {
        margin-bottom: 12rpx;
        &:last-child {
          margin-bottom: 0;
        }
        .item-label {
          font-size: 24rpx;
          color: #999;
          margin-bottom: 12rpx;
        }
        .item-value {
          font-size: 28rpx;
          color: #444;
        }
      }
    }
  }
</style>
