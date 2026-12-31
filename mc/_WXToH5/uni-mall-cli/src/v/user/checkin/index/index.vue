<template>
  <view>
    <mc-head :title="pageTitle"></mc-head>
    <view class="checkindex" :style="wrapStyle">
      <view class="checkhd">
        <image src="https://i1.mallcoo.cn/sp_mall/7e1fydb4-b44c-4fa5-a8ec-96652eb31f23.png" mode="widthFix" class="pic"></image>
        <view class="inner">
          <view class="tbar dis_flex">
            <view class="licon">
              {{ checkinTypeName }}签到<text class="font14">{{ checkindata.ContinueDay }}</text
              >天
            </view>
            <view class="ricon" @tap="gotoPage" :data-url="ruleurl"> 签到规则 </view>
          </view>
          <view class="totalbox">
            <text class="wtext">累计获得</text>
            <view class="num"
              ><text>{{ checkindata.CheckinBonusSum }}</text></view
            >
            <text class="wtext">奖励{{ jifen }}</text>
          </view>
        </view>
        <!-- 波浪 -->
        <mc-ani-rain></mc-ani-rain>
      </view>
      <!--日历-->
      <mc-calendar-show ref="canlender" @select="getSelectData" :activeDays="activedata" :isSignin="isSignin"></mc-calendar-show>
      <view class="s_btn_mg" @tap="goChekin" v-if="!ischeckin || !isLogin">立即签到</view>

      <!--签到奖励说明-->
      <view class="checkinfor" v-if="checkrewardslist.length > 0">
        <view class="tit">
          <text class="name">{{ checkinTypeName }}签到奖励</text
          ><text class="date"
            >有效期：<text>{{ rewardsdata.EffectTime }}-{{ rewardsdata.EffectEndTime }}</text></text
          >
        </view>
        <scroll-view scroll-x="true" show-scrollbar="false" v-if="checkrewardslist.length > 0">
          <view class="checklasts dis_flex">
            <view v-for="(item, index) in checkrewardslist" :key="index" :class="'item item' + item.iconclass" @tap="showdetail" :data-itemdata="item">
              <image :src="item.img"></image>
              <view class="con">
                <view class="lastdays">{{ item.title }}</view>
                <view class="lastgifts">{{ item.subtitle }}</view>
              </view>
            </view>
          </view>
        </scroll-view>
      </view>
      <!--列表-->
      <view class="prizelist">
        <block v-for="(item, idindex) in rewardslistdata" :key="idindex" v-if="idindex < 3">
          <view class="item" v-if="item.RewardType == 3">
            <view class="ptit"><view class="cicons cicon1"></view>{{ item.CheckinDateString }} 签到奖励</view>
            <view class="purchaselist">
              <view class="event_bar">
                <view class="cinner">
                  <view class="cinner-con">
                    <view class="pics">
                      <view class="ciconbg"><view class="cicons cicon2"></view></view>
                    </view>
                    <view class="inner">
                      <view class="event_title"
                        >{{ item.LotteryName }} <text class="f_color999 font12">×{{ item.LotteryCount }}</text></view
                      >
                      <view class="event_sub">{{ item.LotteryExpiration }}</view>
                    </view>
                    <view class="viewbtn" @tap="gotoPage" :data-url="item.url">去抽奖</view>
                  </view>
                </view>
              </view>
            </view>
          </view>
          <view class="item" v-if="item.RewardType == 1">
            <view class="ptit"><view class="cicons cicon1"></view>{{ item.CheckinDateString }} 签到奖励</view>
            <view class="purchaselist">
              <view class="event_bar">
                <view class="cinner">
                  <view class="cinner-con">
                    <view class="pics">
                      <view class="ciconbg"><view class="cicons cicon4"></view></view>
                    </view>
                    <view class="inner">
                      <view class="event_title">{{ item.Points }}</view>
                    </view>
                  </view>
                </view>
              </view>
            </view>
          </view>
          <view class="item" v-if="item.RewardType == 2">
            <view class="ptit"><view class="cicons cicon1"></view>{{ item.CheckinDateString }} 签到奖励</view>
            <view class="purchaselist">
              <view class="event_bar" @tap="gotoPage" :data-url="item.url">
                <view :class="'ptag ' + item.icon">{{ item.typeName }}</view>
                <view class="cinner">
                  <view class="cinner-con">
                    <view class="pics">
                      <view class="img pics-default pics-only">
                        <image class="img pics-only" :src="item.defaultShopLogo"></image>
                      </view>
                    </view>
                    <view class="inner">
                      <view class="event_title">{{ item.Name }}</view>
                      <view class="event_sub">{{ item.TimeBeginAEnd }}</view>
                    </view>
                    <view class="viewbtn" v-if="item.Status == 1">查看券包</view>
                    <view class="viewbtn" v-if="item.Status == 2" @tap.stop="getcoupon" :data-itemdata="item">立即领取</view>
                  </view>
                </view>
              </view>
            </view>
          </view>
        </block>
        <view v-if="rewardslistdata.length > 3" class="getmore" @tap="getmorerewards">查看更多</view>
      </view>
    </view>

    <mc-featured :linkUrl="recommendData.ResUrl" customStyle="padding: 24rpx 32rpx;background: #fff;" :imgUrlList="recommendData.ResUrlModelList" :wechatAdID="recommendData.WechatAdID"></mc-featured>

    <!--签到提示页-->
    <view class="signwait" :style="wrapStyle" v-if="!isOpenCheckIn">
      <image src="https://i1.mallcoo.cn/sp_mall/7du1lf45-0f10-4aec-9eda-0b1d570bd6b3.png" class="pic"></image>
      <text class="f_color999 font16">签到暂未开始，敬请期待！</text>
      <view class="backbtn" @tap="goback">返回</view>
    </view>

    <!-- 弹框 -->
    <mc-modal ref="mcModalCheckIn">
      <view class="archpop">
        <view class="tit">{{ alertData.title }}</view>
        <image :src="alertData.img" class="pic"></image>
        <view class="wtxt f_color999" style="padding-bottom: 64rpx">{{ alertData.desc }}</view>
      </view>
    </mc-modal>

    <!-- 弹出框1 -->
    <mc-modal ref="mcModalTips">
      <view class="main">
        <view class="title">很抱歉</view>
        <view class="main-content">
          <view class="text1">该商场不支持多次签到</view>
          <view class="text2">已签到商场：{{ checkedMall }}</view>
        </view>
      </view>
    </mc-modal>

    <!-- 弹出框2 -->
    <mc-modal ref="mcModal">
      <view class="main main2">
        <view class="title">友情提示</view>
        <view class="main-content">
          <view class="text1" v-if="groupTips">{{ groupTips }}</view>
          <view class="text1" v-else>在任一集团商场签到后，无法在该集团下其他商场签到</view>
        </view>
        <view class="tips" @tap="changeBtnStatus">
          <view class="left"><image v-if="btnStatus" mode="widthFix" src="http://i1.mallcoo.cn/sp_mall//6bg4i7f1-5cd2-46ee-bfc1-40e94fac86ce.png"></image></view>
          <view class="right">不再提示</view>
        </view>
      </view>
    </mc-modal>
    <!-- 弹出框3 -->
    <mc-modal ref="mcModalInfo">
      <view class="main">
        <view class="title">以下卡等级可参与签到</view>
        <view class="main-content">
          <view class="text1">{{ memberCardListStr }}</view>
        </view>
      </view>
    </mc-modal>

    <!-- 地理位置弹出框 -->
    <mc-modal ref="locateoverPop">
      <view class="main">
        <image src="https://i1.mallcoo.cn/sp_mall/77h36a7e-918c-4738-a794-c98164487cf8.png" class="spic"></image>
        <view class="text3">抱歉，您当前不在签到定位范围内，详情请咨询商场客服</view>
      </view>
    </mc-modal>

    <!-- 企微签到弹框 -->
    <view class="mask" :class="isshowqwpop?'dis_block':''"></view>
    <view class="qwcheckPop" v-if="isshowqwpop">
      <view class="qwcon">
        <view class="tit">{{ wecomdata.Title }}</view>
        <view class="stit">{{ wecomdata.SubTitle }}</view>
        <mc-qycode ref="mcQyCode"></mc-qycode>
      </view>
      <view class="uiconfont uicon-close" @tap="closepop"></view>
    </view>
  </view>
</template>

<script>
  import siteCommon from '@/libs/utils/config/site.js'
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        isShowDiscountMcComfirm: false,
        rewardslistdata: [],
        //所有奖品列表
        checkindata: {
          ContinueDay: '',
          CheckinBonusSum: '',
        },
        //签到数据
        ruleurl: '',
        //签到规则url
        checkinresultdata: {},
        ischeckin: null, //是否已经签到
        //是否已经签到
        alertData: {},
        resultdata: {},
        activedata: [],
        isSignin: true,
        isOpenCheckIn: 1,
        checkrewardslist: [],
        rewardsdata: {
          EffectEndTime: '',
          EffectTime: '',
        },
        groupCheckedPop: false,
        groupCheckPop: false,
        groupTips: '',
        checkedMall: '',
        btnStatus: false,
        memberCardListStr: '',
        isOpenMemberCard: false,
        pageTitle: '签到首页',
        jifen: '',
        idindex: 0,
        pageIndex: 0,
        type: '',
        // domain: '',
        checkinTypeName: '',
        isLogin: false,
        recommendData: {}, //推荐位
        location: {
          latitude: 0,
        }, //地理位置
        locationMall: {},
        dis: '0',
        la: '',
        isshowqwpop: false,
        wecomdata: {}, //企微配置
        isinterednum: 1, //为了等加好企微后返回页面延迟拿到加企微状态设置的因为接口返回比较慢
      }
    },
    props: {},
    computed: {
      ...mapGetters(['mid', 'domain', 'ext']),
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.jifen = this.ext.jifen
      this.isLogin = this.$common.isLogin() ? true : false
      this.ruleurl = '/v/user/checkin/rule/index'
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {
      //执行日历初始化
      this.checkindata.ContinueDay = ' -- '
      this.checkindata.CheckinBonusSum = ' -- '
      setTimeout(() => {
        this.$refs.canlender.showCalendar()
      }, 500)
      this.isshowqwpop = false
      this.isinterednum = 1

      this.initclick()
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      //执行日历初始化
      this.getCheckinType().then((res) => {
        if (this.$common.isLogin()) {
          this.getMallSetting()
          if (!this.ischeckin) {
            //未签到
            if (this.IsOpenCheckinForPosition) {
              //打开了地理位置要去授权地理位置权限
              this.getlocate()
            } else {
              //未打开授权地理位置则老逻辑，自动签到
              this.getIsOpencheckin()
            }
          } else {
            //如果今天已经签到了则不需要再去获取地理位置
            this.getIsOpencheckin()
          }
        }
        this.getRecommend()
        this.getcheckRewards()
      })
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
    methods: {
      //获取推荐位
      async getRecommend() {
        var postData = {
          MallID: this.mid,
          ModuleID: 110,
          RefID: '',
          SubModuleID: 1101,
        }
        const res = await this.$axios({
          url: 'api/content/Recommend/GetRecommend',
          data: postData,
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          let result = res.d
          result.Photo = this.$common.formatImgUrl(result.Photo, 750, 200, 1, 100, '_raw')
          result.ResUrlModelList.forEach((item) => {
            var imgUrl = this.$common.formatImgUrl(item.Photo, 750, 200, 1, 100, '_raw')
            console.log(imgUrl, 'imgUrl')
            item.Photo = imgUrl
          })

          if (this.$common.isNullOrEmpty(result.ResUrl)) {
            result.ResUrl = ''
          }
          this.recommendData = result
        }
      },
      //改变checkbox的状态
      changeBtnStatus() {
        this.btnStatus = !this.btnStatus
      },

      groupCheckedPopConfirm() {
        this.groupCheckedPop = false
      },

      groupCheckPopCancel() {
        // this.groupCheckPop = false
        this.$hideModal({ name: 'mcModal' })
      },

      memberCardPopConfirm() {
        this.hideModalInfo()
      },

      groupCheckPopConfirm() {
        const btnStatus = this.btnStatus
        // this.groupCheckPop = false
        this.$hideModal({ name: 'mcModal' })
        this.$common.setCookie(siteCommon.Cookie_User_Checkin_Group, btnStatus ? '1' : '0')
        this.checkin()
      },

      //返回
      goback: function () {
        if (getCurrentPages().length == 1) {
          //说明当前是第一页
          this.$common.goHomePage()
        } else {
          uni.navigateBack({
            delta: 1,
          })
        }
      },
      //获取是否关注企微
      async getIsFollowWecom(callback) {
        let postData = {
          MallId: this.mid,
          IsCheckMemberCard: true,
        }
        const res = await this.$axios({
          url: 'api/user/Checkin/FollowStatusForWecom',
          data: postData,
        })
        uni.showLoading({
          title: '加载中',
        })
        if (res.m === 1) {
          uni.hideLoading()
          let result = res.d
          this.IsFollowedUserForWecom = result.IsFollowedUserForWecom
          console.log('IsFollowedUserForWecom',this.IsFollowedUserForWecom)
          callback()
        }
      },
      //获取是否开启签到
      //会强登，带用户信息的
      async getIsOpencheckin() {
        var postData = {
          MallId: this.mid,
          IsCheckMemberCard: true,
        }
        uni.showLoading({
          title: '加载中',
        })
        const res = await this.$axios({
          url: 'api/user/user/CheckinBefore',
          data: postData,
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          uni.hideLoading()
          this.groupCheck(res)
        } else {
          uni.hideLoading()

          if (res.m == 2054) {
            this.groupCheck(res)
          } else if (res.m == 2000) {
            this.isOpenCheckIn = 0
          } else if (res.m == 2058) {
            const isOpenMemberCard = res.d.IsOpenMemberCard

            if (isOpenMemberCard) {
              const memberCardListStr = res.d.MemberCardListStr
              this.isOpenMemberCard = res.d.IsOpenMemberCard
              this.memberCardListStr = memberCardListStr
              this.showModalInfo()
            }
          } else {
            this.getUserAndMallCard() //this.$common.showToast(err.e);
          }
        }
      },
      // 获取签到奖励预览
      async getcheckRewards() {
        var postData = {
          MallId: this.mid,
        }
        const res = await this.$axios({
          url: 'api/user/User/GetCheckinRuleSummary',
          data: postData,
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          if (res.d.RuleList != null && res.d.RuleList.length > 0) {
            var data = res.d
            data.EffectTime = this.$common.dateFormat(data.EffectTime, 'yyyy.MM.dd')
            data.EffectEndTime = this.$common.dateFormat(data.EffectEndTime, 'yyyy.MM.dd')

            for (var i in data.RuleList) {
              var rewardsdata = data.RuleList[i]

              if (rewardsdata.RewardType == 1) {
                //积分
                rewardsdata.img = 'https://i1.mallcoo.cn/sp_mall/6chcab6d-fcae-451f-85a1-55e64cd7a1c6.png'
                rewardsdata.title = this.checkinTypeName + '签到' + rewardsdata.RewardTitle
                rewardsdata.subtitle = '送' + rewardsdata.RewardContent
                rewardsdata.iconclass = '1'
              } else if (rewardsdata.RewardType == 2) {
                //券
                rewardsdata.img = 'https://i1.mallcoo.cn/sp_mall/69hfaa6e-0fd3-416d-baec-644493f42740.png'
                rewardsdata.title = this.checkinTypeName + '签到' + rewardsdata.RewardTitle
                rewardsdata.subtitle = '送' + rewardsdata.RewardSummary + rewardsdata.Num
                rewardsdata.iconclass = '2'
              } else if (rewardsdata.RewardType == 3) {
                //抽奖机会
                rewardsdata.img = 'https://i1.mallcoo.cn/sp_mall/61h2a001-b4b9-4570-ac4f-76101ac76787.png'
                rewardsdata.title = this.checkinTypeName + '签到' + rewardsdata.RewardTitle
                rewardsdata.subtitle = '送抽奖机会' + rewardsdata.Num
                rewardsdata.iconclass = '3'
              }
            }

            var lastdata = {
              img: 'https://i1.mallcoo.cn/sp_mall/69h0aa45-157e-4ad7-8fe1-f760fdb9d089.png',
              title: '更多签到奖励',
              subtitle: '敬请期待!',
              iconclass: '4',
              RewardType: 100,
            }
            data.RuleList.push(lastdata)
            this.rewardsdata = data
            this.checkrewardslist = data.RuleList
          }
        }
      },
      /**
       * 显示签到成功弹框
       */
      showModalCheckIn() {
        const modalData = this.alertData
        const hasCancel = modalData.type > 1 ? true : false
        this.$showModal({
          name: 'mcModalCheckIn',
          // title: modalData.title,
          // content: this.resultdata,
          showCancel: hasCancel,
          cancelText: modalData.cancelText,
          confirmText: modalData.btnname,
          success: (res) => {
            // 如果不需回调函数可删除
            if (res.confirm) {
              this.confirmBtnEventName()
            } else if (res.cancel) {
              this.cancel()
            }
          },
        })
      },
      /**
       * 隐藏签到弹框
       */
      hideModalCheckIn() {
        this.$hideModal({ name: 'mcModalCheckIn' })
      },
      /**
       * 显示签到提示
       */
      showModalTips() {
        this.$showModal({
          name: 'mcModalTips',
          showCancel: false,
          confirmText: '确定',
          success: (res) => {
            if (res.confirm) {
              this.groupCheckedPopConfirm()
            }
          },
        })
      },
      /**
       * 隐藏签到提示
       */
      hideModalTips() {
        this.$hideModal({ name: 'mcModalTips' })
      },
      /**
       * 是否限制会员等级签到
       */
      showModalInfo() {
        this.$showModal({
          name: 'mcModalInfo',
          showCancel: false,
          confirmText: '确定',
          success: (res) => {},
        })
      },
      /**
       * 隐藏会员等级签到
       */
      hideModalInfo() {
        this.$hideModal({ name: 'mcModalInfo' })
      },
      /**
       * 集团签到弹框
       */
      showGroupCheckModal() {
        this.$showModal({
          name: 'mcModal',
          cancelText: '再想想', // 取消按钮文案
          confirmText: '确认签到', // 确定按钮文案
          success: (res) => {
            // 如果不需回调函数可删除
            if (res.confirm) {
              this.groupCheckPopConfirm()
            } else if (res.cancel) {
              this.groupCheckPopCancel()
            }
          },
        })
      },
      showdetail: function (e) {
        var data = e.currentTarget.dataset.itemdata
        var rewardType = data.RewardType
        var desc = this.checkinTypeName + '签到后将获得以上奖品'
        var img = 'https://i1.mallcoo.cn/sp_mall/6cu952d4-6dee-4c81-8542-221f80eb5707.png'
        var canceltext = ''
        var btntype = 1
        var buttonName = '确定'
        var content = data.RewardContent

        if (rewardType == 1 || rewardType == 100) {
          //积分
          return
        }

        // this.isShowDiscountMcComfirm = true
        const alertData = {
          title: content,
          img: img,
          desc: desc,
          btnname: buttonName,
          cancelText: canceltext,
          type: btntype,
        }
        this.alertData = Object.assign({}, this.alertData, alertData)
        this.type = -1
        this.showModalCheckIn()
      },
      groupCheck: function (res) {
        var isOpenCheckIn = res.d.IsOpenCheckin
        const isCheckInForGroup = res.d.IsCheckInForGroup
        const isOpenCheckinForGroup = res.d.IsOpenCheckinForGroup
        const isCheckIn = res.d.IsCheckIn //isOpenCheckinForGroup = true
        const groupTips = res.d.GroupTips
        if (!isOpenCheckIn) {
          //没有配置
        } else {
          //开启签到的时候查看会员卡然后获取相关信息
          const isHideCheckinGroupPop = this.$common.getCookie(siteCommon.Cookie_User_Checkin_Group) == '1' ? true : false

          if (isOpenCheckinForGroup) {
            if (isCheckIn) {
              this.getUserAndMallCard()
            } else {
              if (!isCheckInForGroup) {
                if (!isHideCheckinGroupPop) {
                  this.groupCheckedPop = false
                  this.groupTips = groupTips
                  // this.groupCheckPop = true
                  this.showGroupCheckModal()
                  this.getUserAndMallCard(true)
                } else {
                  this.getUserAndMallCard()
                }
              } else {
                this.groupCheckedPop = true
                this.groupTips = ''
                // this.groupCheckPop = false
                this.$hideModal({ name: 'mcModal' })
                this.this.checkedMall = res.d.MallName
                this.getUserAndMallCard()
              }
            }
          } else {
            this.getUserAndMallCard()
          }
        }
      },
      async getUserAndMallCard(isGroupCheck) {
        var postData = {
          MallId: this.mid
        }
        const res = await this.$axios({
          url: 'api/user/user/GetUserAndMallCard',
          data: postData,
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const info = res.d

          if (info.SyncState != 2) {
            var redirect = this.pageUrl
            this.$common.goRoutePage({
              url: '/v/user/obc/index',
              query: { redirectUrl: encodeURIComponent(redirect) },
              routeType: 'replace',
            })
          } else {
            setTimeout(() => {
              this.$refs.canlender.showCalendar()
            }, 1000)

            if (!isGroupCheck) {
              this.checkin()
            } else {
              this.getCheckinDetail()
              this.couponList()
            }

            this.getcheckdata()
          }
        } else {
          uni.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
          uni.navigateBack({})
        }
      },

      changeName(type) {
        this.type = type
      },
      confirmBtnEventName() {
        var type = this.type
        if (type === 1) {
          this.showpoint()
        } else if (type === 2) {
          this.getcouponbtn()
        } else if (type === 3) {
          this.golottery()
        }
      },
      showpoint() {
        this.hideModalCheckIn()
      },

      getcouponbtn() {
        this.hideModalCheckIn()
        var url = '/v/coupon/mycoupon/index'
        this.$common.goRoutePage({ url })
      },

      golottery() {
        this.hideModalCheckIn()
        let url = ''
        if (this.resultdata.LotteryVersion == 2 && !this.$common.isNullOrEmpty(this.resultdata.LotteryUrl)) {
          url = this.resultdata.LotteryUrl
        } else {
          url = this.domain + 'a/lottery/' + this.mid + '?biid=' + this.resultdata.LotteryID + '&_needLogin=1'
        }
        this.$common.goRoutePage({ url })
      },

      async getcheckdata() {
        var postData = {
          MallID: this.mid,
          UserID: 15264
        }
        var url = 'api/user/User/GetUserCheckInList'
        const res = await this.$axios({
          url,
          data: postData,
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          var data = res.d
          var list = []

          for (var i = data.length - 1; i >= 0; i--) {
            var datelist = this.$common.dateFormat(data[i].CheckInTime, 'yyyy-MM-dd')
            list.push(datelist)
          }

          this.activedata = list
          this.$refs.canlender.showCalendar()
        }
      },
      async checkin() {
        var postData = {
          MallID: this.mid
        }
        var url = 'api/user/User/CheckinV2'
        const res = await this.$axios({
          url,
          data: postData,
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          this.showCurCheckin(res.d.RewardType, res.d.TranID, res.d.PutInID, res.d.Content, res.d.LotteryCount, res.d.LotteryID, res.d.Desc, res.d.IsGiveSucess, res.GetCouponResponse) //签到ID
          this.ischeckin = true
          this.resultdata = res.d
          this.changeName(res.d.RewardType)
        } else {
          this.ischeckin = true
          this.$common.showToast(res?.e)
        }
        this.getCheckinDetail()
        this.couponList()
      },
      //签到弹框
      showCurCheckin: function (rewardType, tranID, putOnID, content, lotterycount, lotteryID, Desc, isgivesucess, couponResponse) {
        var buttonName = ''
        // rewardType 奖励类型（1：积分，2：券，3抽奖）
        if ((rewardType != 1 && rewardType != 2 && rewardType != 3) || isgivesucess == false) {
          //本次签到无奖励
          uni.showToast({
            icon: 'none',
            duration: 2000,
            title: '恭喜您\r\n签到成功',
          })
          return
        }

        let showDiscountMcComfirm = true
        var desc = Desc
        var title = ''
        var img = ''
        var canceltext = ''
        var btntype = 2

        if (rewardType == 1) {
          //积分
          buttonName = '确定'
          content = '恭喜您获得' + content + this.ext.jifen
          img = 'https://i1.mallcoo.cn/sp_mall/79ubrb3a-1713-4b40-993a-430336a385af.png'
          btntype = 1
        } else if (rewardType == 2) {
          //券
          //desc = content;
          //content= "恭喜您获得" + content;
          if (couponResponse != null) {
            if (couponResponse.m == 1) {
              buttonName = '查看券包'
              img = 'https://i1.mallcoo.cn/sp_mall/71u2re98-df78-40c1-9376-243bf7deb8c1.png'
              canceltext = '取消'
              btntype = 2
            } else {
              showDiscountMcComfirm = false

              if (this.$common.isNullOrEmpty(couponResponse.e)) {
                this.$common.showToast('领券失败')
              } else {
                this.$common.showToast('领券失败，' + couponResponse.e)
              }
            }
          } else {
            showDiscountMcComfirm = false
            this.$common.showToast('领券失败')
          }
        } else if (rewardType == 3) {
          //抽奖
          buttonName = '去抽奖'
          img = 'https://i1.mallcoo.cn/sp_mall/7budrde5-f3ec-4a80-afa4-572ec0624781.png'
          canceltext = '取消'
          btntype = 2
          content = '恭喜您获得抽奖机会'
          desc = lotterycount + '次抽奖机会'
        }

        // this.isShowDiscountMcComfirm = showDiscountMcComfirm
        const alertData = {
          title: content,
          img: img,
          desc: desc,
          btnname: buttonName,
          cancelText: canceltext,
          type: btntype,
        }
        this.alertData = Object.assign({}, this.alertData, alertData)
        if (showDiscountMcComfirm) {
          this.showModalCheckIn()
        } else {
          this.hideModalCheckIn()
        }
      },
      //连续签到天数、日期、签到总积分
      async getCheckinDetail() {
        var postData = {
          MallID: this.mid,
        }
        var url = 'api/user/User/GetCheckinDetail'
        const res = await this.$axios({
          url,
          data: postData,
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          var d = res.d

          if (this.$common.isNullOrEmpty(d.CheckinBonusSum)) {
            d.CheckinBonusSum = 0
          }

          if (this.$common.isNullOrEmpty(d.ContinueDay)) {
            d.ContinueDay = 0
          }

          this.checkindata = d
        } else {
          this.checkindata = {
            CheckinBonusSum: 0,
            ContinueDay: 0,
          }
        }
      },
      async couponList() {
        //券列表页面
        var postData = {
          MallID: this.mid,
          pageIndex: 1,
          pageSize: 100,
          LotteryVersion: 0,
          LotteryUrl: null,
        }
        var url = 'api/user/User/GetRewardList'
        const res = await this.$axios({
          url,
          data: postData,
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          if (res.d.length > 0) {
            var data = res.d
            for (var i in data) {
              var strdata = data[i].CheckinDateString
              strdata = strdata.replace(/\./g, '-')
              data[i].CheckinDateString = strdata //this.$common.dateFormat(data[i].CheckinDateString, 'yyyy-MM-dd');

              if (data[i].RewardType == 1) {
                //领积分
              } else if (data[i].RewardType == 3) {
                //抽奖
                if (data[i].LotteryVersion == 2 && !this.$common.isNullOrEmpty(data[i].LotteryUrl)) {
                  data[i].url = data[i].LotteryUrl
                } else {
                  data[i].url = this.domain + 'a/lottery/' + this.mid + '?biid=' + data[i].LotteryID + '&_needLogin=1'
                }
              } else if (data[i].RewardType === 2) {
                //券 或者直接领取
                const url = '/v/coupon/mycoupon/index' // + "/MyCoupon/Details?couponID=" + data[i].CouponID;

                data[i].url = url
                data[i].Name = this.$common.isNullOrEmpty(data[i].Name) ? '' : data[i].Name
                data[i].SubTitle = this.$common.isNullOrEmpty(data[i].SubTitle) ? '' : data[i].SubTitle
                var iconTypeName = data[i].IconTypeName
                data[i].defaultShopLogo = iconTypeName == '停' ? 'https://i1.mallcoo.cn/sp_mall/74u3zc27-f62b-4780-bd3d-9ebd7e60368c.png' : 'https://i1.mallcoo.cn/sp_mall/76ubz900-b32c-45d2-9c18-15a1f8221c64.png'

                if (iconTypeName == '代') {
                  data[i].typeName = '代金券'
                  data[i].icon = 'ptag-1'
                } else if (iconTypeName == '折') {
                  data[i].typeName = '折扣券'
                  data[i].icon = 'ptag-2'
                } else if (iconTypeName == '兑') {
                  data[i].typeName = '兑换券'
                  data[i].icon = 'ptag-3'
                } else if (iconTypeName == '惠') {
                  data[i].typeName = '优惠券'
                  data[i].icon = 'ptag-4'
                } else if (iconTypeName == '停') {
                  data[i].typeName = '停车券'
                  data[i].icon = 'ptag-5'
                } else if (iconTypeName == '团') {
                  data[i].typeName = '团购券'
                  data[i].icon = 'ptag-6'
                }
              }
            }

            this.rewardslistdata = data
          }
        }
      },
      //领取券
      async getcoupon(e) {
        var currentdata = e.currentTarget.dataset.itemdata

        if (this.$common.isNullOrEmpty(currentdata.TranID) || this.$common.isNullOrEmpty(currentdata.PutOnID)) {
          this.$common.showToast('签到id或投放id为空')
          return
        }

        var postData = {
          MallID: this.mid,
          TranID: currentdata.TranID,
          PutOnID: currentdata.PutOnID,
          IsFromWX: false,
        }
        var url = 'api/user/' + 'User/GetCoupon'
        const res = await this.$axios({
          url,
          data: postData,
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          this.pageIndex = 1
          this.checkin()
        } else {
          this.$common.showToast('领券失败')
        }
      },
      getSelectData: function () {},
      //查看更多
      getmorerewards() {
        const url = '/v/user/checkin/list/index'
        this.$common.goRoutePage({ url })
      },
      archpop: function () {
        this.showModalCheckIn()
        // this.isShowDiscountMcComfirm = true
      },

      cancel(e) {
        this.hideModalCheckIn()
        // this.isShowDiscountMcComfirm = false
      },
      /**
       * 获取签到类型，连续||累计
       */
      getCheckinType() {
        return new Promise(async (resolve, reject) => {
          var postData = {
            MallID: this.mid,
          }
          var url = 'api/user/Checkin/GetCheckinRuleBasicInfo'
          const res = await this.$axios({
            url,
            data: postData,
          })

          if (res.d && res.m == 1) {
            let result = res.d
            if (!this.$common.isNullOrEmpty(result.WecomConfigInfo)) {
              let qrCodeConfig = {
                businessConfigId: result.WecomConfigInfo.ConfigID,
                extend: {
                  codeType: 4,
                  width: 324,
                  height: 324,
                },
              }
              this.qrCodeConfig = qrCodeConfig
              this.wecomdata = result.WecomConfigInfo
            }
            this.checkinTypeName = res.d.CheckinRewardRuleType == 2 ? '累计' : '连续'
            this.IsOpenCheckinForPosition = res.d.IsOpenCheckinForPosition
            this.PositionAreaLimit = result.PositionAreaLimit
            this.IsOpenCheckinForWecom = result.IsOpenCheckinForWecom

            resolve()
          } else {
            this.$common.showToast(res.e)
            reject(res)
          }
        })
      },
      //获取商场配置信息
      async getMallSetting() {
        var postData = {
          ID: this.mid,
        }
        const res = await this.$axios({
          url: 'api/home/Mall/Get',
          data: postData,
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          this.locationMall = res.d.Location
        }
      },
      //获取用户地理位置
      getlocate() {
        //登录以后根据IsOpenCheckinForPosition判断用户是否在可签到的地址范围内
        let that = this
        uni.getLocation({
          type: 'wgs84',
          success(res) {
            // that.location = res
            getApp().globalData.location = res
            that.joinFn()
          },
          fail(res) {
            that.$showModal({
              title: '提示',
              content: '请您打开地理位置授权',
              success(res) {
                if (res.confirm) {
                  uni.openSetting({
                    success(res) {
                      if (res['scope.userLocation']) {
                        console.log('打开了')
                      }
                    },
                  })
                }
              },
            })
          },
        })
      },

      async joinFn() {
        const data = this.locationMall
        const lo = getApp().globalData.location
        const dis = this.$common.getDistance(lo.latitude, lo.longitude, data?.lat ? data?.lat : data.latitude, data?.lon ? data?.lon : data.longitude)
        this.dis = dis
        //限制在5km内
        if (this.dis > this.PositionAreaLimit) {
          this.$showModal({
            name: 'locateoverPop',
            showCancel: false,
            confirmText: '确定',
            success: (res) => {
              this.$hideModal({ name: 'locateoverPop' })
            },
          })
        } else {
          this.getIsOpencheckin()
        }
      },

      //点击去签到
      goChekin() {
        if (!this.isLogin) {
          //如果未登录则去登录
          var redirect = this.domain + 'a/user/' + this.mid + '/checkin/detail'
          const url = this.domain + 'a/user/' + this.mid + '/login?redirectUrl=' + encodeURIComponent(redirect)
          this.$common.goRoutePage({ url })
          return
        } else {
          //已登录
          this.isinterednum = 2
          this.initclick()
        }
      },

      //点击去登录
      goLogin() {
        var redirect = this.domain + 'a/user/' + this.mid + '/checkin/detail'
        const url = this.domain + 'a/user/' + this.mid + '/login?redirectUrl=' + encodeURIComponent(redirect)
        this.$common.goRoutePage({ url })
        return
      },

      //签到逻辑初始化
      initclick() {
        this.getCheckinType().then((res) => {
          if (this.$common.isLogin()) {
            Promise.all([this.getMallSetting()]).then(() => {
              if (this.IsOpenCheckinForWecom) {
                //如果打开企微开关
                this.getIsFollowWecom(() => {
                  this.checkAct()
                })
              } else {
                //如果未打开企微开关则是老逻辑
                if (!this.ischeckin) {
                  //未签到
                  //地理位置和企微，企微优先级更高
                  if (this.IsOpenCheckinForPosition) {
                    //打开了地理位置要去授权地理位置权限
                    this.getlocate()
                  } else {
                    //未打开授权地理位置则老逻辑，自动签到
                    this.getIsOpencheckin()
                  }
                } else {
                  //如果今天已经签到了则不需要再去获取地理位置
                  this.getIsOpencheckin()
                }
              }
            })
          }

          this.getRecommend()
          this.getcheckRewards()
        })
      },

      //企微签到逻辑判断
      checkAct() {
        //登录回来先看是否已经签到
        if (!this.ischeckin) {
          //先展示loading
          if (this.isinterednum <= 2) {
            uni.showLoading({
              mask: true,
              title: '加载中',
            })
          }

          setTimeout(() => {
            //没有关注过则弹企微弹框去关注
            if (!this.IsFollowedUserForWecom) {
              this.handleInterval(() => {
                console.log('isinterednum', this.isinterednum)
                if (this.isinterednum == 2) {
                  uni.hideLoading()
                  this.isshowqwpop = true
                  //生成企微二维码
                  console.log('qrCodeConfig', this.qrCodeConfig)
                  this.$nextTick(()=>{
                    this.$refs.mcQyCode.init(this.qrCodeConfig)
                  })
                }
              })
            } else {
              uni.hideLoading()
              //已关注企微则再授权地理位置
              if (this.IsOpenCheckinForPosition) {
                //打开了地理位置要去授权地理位置权限
                this.getlocate()
              } else {
                //未打开授权地理位置则老逻辑，自动签到
                this.getIsOpencheckin()
              }
            }
          }, 2000)
        } else {
          //如果今天已经签到了则不需要再去关注企微和获取地理位置
          this.getIsOpencheckin()
        }
      },

      //处理定时器
      handleInterval(callback) {
        if (this.IsFollowedUserForWecom || this.isinterednum > 2) {
          return
        }
        this.timeInterval()

        callback()
      },

      timeInterval() {
        this.getIsFollowWecom(() => {
          this.isinterednum = ++this.isinterednum
          setTimeout(() => {
            this.checkAct()
          }, 1000)
        })
      },

      //关闭企微弹框
      closepop() {
        this.isshowqwpop = false
      },
    },
  }
</script>
<style>
  page {
    background-color: #fff;
  }
</style>
<style lang="scss" scoped>
  @import '../assets/coupon.scss';
  .s_btn_mg {
    margin: 40rpx auto;
    font-size: 32rpx;
  }
  .checkindex {
    padding-bottom: var(--safe-bottom);
    .checkhd {
      position: relative;
      overflow: hidden;
      height: 372rpx;
      width: 100%;
      background-image: $btn-bg;
      .pic {
        width: 100%;
      }
      .inner {
        position: absolute;
        top: 28rpx;
        left: 0;
        right: 20rpx;
        .tbar {
          display: flex;
          justify-content: space-between;
          .licon {
            background: rgba(255, 255, 255, 0.2);
            border-radius: 0 200rpx 200rpx 0;
            text-align: center;
            color: $block-bg-white;
            padding: 10rpx 16rpx 10rpx 20rpx;
          }
          .ricon {
            background: rgba(255, 255, 255, 0.2);
            color: $block-bg-white;
            text-align: center;
            padding: 10rpx 12rpx;
            border: 1rpx $block-bg-white solid;
            border-radius: 24rpx;
          }
        }
        .totalbox {
          color: $block-bg-white;
          text-align: center;
          font-size: $h4-font-size;
          margin-top: 60rpx;
          .wtext {
            margin: 0 120rpx;
          }
          .num {
            display: inline-block;
            font-size: 48rpx;
            color: $theme-color;
            position: absolute;
            left: 50%;
            transform: translate(-50%, -18%);
            text {
              position: relative;
              z-index: 12;
            }
            &:before {
              content: '';
              display: inline-block;
              background: $block-bg-white;
              width: 190rpx;
              height: 190rpx;
              border-radius: 100%;
              position: absolute;
              top: 50%;
              left: 50%;
              transform: translate(-50%, -50%);
              border: 10rpx #fbb3a4 solid;
            }
          }
        }
      }
    }
  }
  .checkinfor {
    padding: 0 $padlr_normal;
    .tit {
      padding: 20rpx 0;
      .name {
        font-size: 32rpx;
      }
      .date {
        color: #999;
        float: right;
      }
    }
    .checklasts {
      display: flex;
      flex-wrap: nowrap;
      overflow-y: hidden;
      height: 150rpx;
      overflow-x: scroll;
      .item {
        border-radius: 12rpx;
        padding: 28rpx 20rpx;
        margin-right: 14rpx;
        width: 266rpx;
        height: 140rpx;
        display: flex;
        align-items: center;
        float: left;
        image {
          width: 60rpx;
          height: 60rpx;
          border-radius: 100%;
          margin-right: 10rpx;
        }
        .con {
          color: #fff;
          font-size: 20rpx;
          .lastgifts {
            background: rgba(0, 0, 0, 0.1);
            border-radius: 20rpx;
            margin-top: 10rpx;
            padding: 8rpx 7rpx;
            min-width: 148rpx;
            text-align: center;
            white-space: nowrap;
          }
        }
      }
      .item1 {
        background-image: linear-gradient(139deg, #ff9397 0%, #ffc397 100%);
      }
      .item2 {
        background-image: linear-gradient(132deg, #ffcd8e 0%, #ffc172 100%);
      }
      .item3 {
        background-image: linear-gradient(150deg, #c2d97e 0%, #98d47b 100%);
      }
      .item4 {
        background-image: linear-gradient(154deg, #bca5ed 0%, #a8a9fd 100%);
      }
    }
  }

  .prizelist {
    margin-top: 10rpx;
    .ptit {
      display: flex;
      align-items: center;
      padding: 30rpx $padlr_normal;
      color: $gray-300;
    }
  }
  .cicons {
    background: url(https://i1.mallcoo.cn/sp_mall/7aubr6b1-1b38-499e-926f-f318b471a56b.png) no-repeat;
    background-size: 234rpx auto;
    display: inline-block;
  }
  .cicon1 {
    width: 34rpx;
    height: 34rpx;
    background-position: -4rpx -4rpx;
    margin-left: 8rpx;
    margin-right: 24rpx;
    margin-top: -2rpx;
    vertical-align: middle;
  }
  .cicon2 {
    width: 46rpx;
    height: 46rpx;
    background-position: -60rpx 5rpx;
    margin: 16rpx 0 0 16rpx;
  }
  .cicon3 {
    width: 46rpx;
    height: 46rpx;
    background-position: -126rpx 5rpx;
    margin: 16rpx 0 0 16rpx;
  }
  .cicon4 {
    width: 46rpx;
    height: 46rpx;
    background-position: -190rpx 5rpx;
    margin: 16rpx 0 0 16rpx;
  }

  .archpop {
    text-align: center;
    margin-top: -40rpx;
    .tit {
      font-size: $h2-font-size;
      color: $gray-500;
      margin-top: 113rpx;
    }
    .pic {
      display: block;
      width: 300rpx;
      height: 190rpx;
      margin: 100rpx auto 50rpx;
    }
  }
  .getmore {
    color: $gray-300;
    font-size: $h4-font-size;
    padding: 32rpx 0;
    text-align: center;
  }

  .signwait {
    text-align: center;
    .pic {
      width: 217rpx;
      height: 163rpx;
      display: block;
      margin: 270rpx auto 47rpx;
    }
    .backbtn {
      width: 232rpx;
      line-height: 78rpx;
      background: #f9f9f9;
      border: 1rpx solid rgba(5, 5, 5, 0.1);
      border-radius: 80rpx;
      display: block;
      margin: 106rpx auto 0;
      font-size: 32rpx;
      color: #333;
    }
  }
  // 2019-12-02新加弹窗
  .main {
    padding: 0 31rpx;
    width: 590rpx;
    padding-bottom: 36rpx;
    background: #fff;
    border-radius: 32rpx;
    box-sizing: border-box;
    overflow: hidden;
    .title {
      font-family: PingFangSC-Regular;
      font-size: 36rpx;
      color: #444444;
      letter-spacing: 0;
      text-align: center;
      line-height: 32rpx;
      margin-top: 60rpx;
    }
    .spic {
      width: 200rpx;
      height: 171rpx;
      margin: 70rpx auto 24rpx;
      display: block;
    }
    .text3 {
      font-size: 28rpx;
      color: #444;
      padding: 0 30rpx;
      line-height: 40rpx;
      text-align: center;
    }
    .main-content {
      margin-top: 81rpx;
      .text1 {
        color: #999;
        font-family: PingFangSC-Regular;
        font-size: 34rpx;
        letter-spacing: 0;
        text-align: center;
        line-height: 38rpx;
      }
      .text2 {
        font-family: PingFangSC-Regular;
        font-size: 28rpx;
        color: #fecd56;
        letter-spacing: 0;
        text-align: center;
        line-height: 50rpx;
      }
    }
    .alert-btn {
      background-image: $btn-bg;
      border-radius: 40rpx;
      text-align: center;
      line-height: 80rpx;
      font-family: PingFangSC-Regular;
      font-size: 32rpx;
      color: #ffffff;
      letter-spacing: 0;
      width: 247rpx;
      text-align: center;
      margin: 0 auto;
      margin-top: 50rpx;
    }
  }
  .main2 {
    .main-content {
      margin-top: 51rpx;
      .text1 {
        font-family: PingFangSC-Regular;
        font-size: 36rpx;
        color: #999999;
        letter-spacing: 0;
        text-align: center;
        line-height: 50rpx;
      }
    }
    .bottom-btn {
      display: flex;
      justify-content: space-between;
      margin-top: 31rpx;
      align-items: center;
      .left-btn {
        width: 247rpx;
        height: 80rpx;
        background: #f8f8f8;
        border: 2rpx solid rgba(6, 6, 6, 0.06);
        border-radius: 40rpx;
        font-family: PingFangSC-Regular;
        font-size: 32rpx;
        color: #999999;
        letter-spacing: 0;
        text-align: center;
        line-height: 80rpx;
      }
      .right-btn {
        background-image: linear-gradient(132deg, #fecd56 0%, #ff9f5a 100%);
        border-radius: 40rpx;
        font-family: PingFangSC-Regular;
        font-size: 32rpx;
        color: #ffffff;
        letter-spacing: 0;
        text-align: center;
        line-height: 80rpx;
        width: 247rpx;
        height: 80rpx;
      }
    }
    .tips {
      display: flex;
      align-items: center;
      margin-top: 49rpx;
      .left {
        border: 2rpx solid #e9e9e9;
        border-radius: 4rpx;
        width: 26rpx;
        height: 28rpx;
        margin-right: 9rpx;
        margin-left: 30rpx;
        image {
          width: 26rpx;
          height: 28rpx;
        }
      }
      .right {
        font-family: PingFangSC-Regular;
        font-size: 24rpx;
        color: #999999;
        line-height: 33rpx;
      }
    }
  }

  // 签到弹框
  .mask {
    z-index: 1000;
  }
  .qwcheckPop {
    position: fixed;
    top: 50%;
    left: 50%;
    width: 80%;
    background: #fff;
    border-radius: 32rpx;
    transform: translate(-50%, -50%);
    z-index: 1001;
    .qwcon {
      text-align: center;
      padding: 60rpx 45rpx;
      height: 560rpx;
      .tit {
        color: #444;
        font-size: 36rpx;
        font-weight: 500;
        margin-bottom: 25rpx;
      }
      .stit {
        color: #666;
        font-size: 26rpx;
        margin-bottom: 20rpx;
      }
    }
    .uicon-close {
      position: absolute;
      bottom: -184rpx;
      left: 50%;
      transform: translate(-50%, 0);
      color: #fff;
      font-size: 80rpx;
    }
  }
</style>
