<template>
  <view>
    <mc-head backdelta="1" homeurl="123123" title="会员权益" backgroundValue="rgba(255,255,255,0)"></mc-head>
    <view class="privpg">
      <!--风格1-->
      <view class="privstyle1" v-if="privilegeData.MemberPrivilegeStyle == null || privilegeData.MemberPrivilegeStyle.StyleType == 1">
        <!--头部-->
        <view class="privhd" :style="(platform === 'mp-weixin' ? privhdStyle2 : privhdStyle1) + privilegeData.cusStyle" id="privhd1" v-if="userData.Avatar">
          <view class="userpic">
            <image :src="userData.Avatar"></image>
          </view>

          <!--会员等级进度条-->
          <scroll-view class="cardstps" scroll-x="true" :scroll-left="processData.scrollLeft" scroll-with-animation="true" v-if="privilegeData.LevelList.length > 1 && isOcard">
            <view class="cprogress" :style="'width:' + processData.progressWh + 'rpx'">
              <view :style="'width:' + processData.cpercent + '%'" class="cur"></view>
            </view>
            <view class="inner">
              <view
                v-for="(item, index) in privilegeData.LevelList"
                :key="index"
                :class="'item ' + (index <= curLevel ? 'unlock' : '') + ' ' + (index == curLevel ? 'cur' : '') + ' ' + (currenttab == index ? 'fontLarge' : '')"
                @click="checklevel"
                :data-index="index"
              >
                <view class="cname">{{ item.Title }}</view>
                <view class="cstate">
                  <view class="uiconfont uicon-suo"></view>
                </view>
                <view :class="'clevel ' + (index == curLevel && currenttab == index && isOcard ? '' : 'dis_none')">• 当前等级 •</view>
              </view>
            </view>
          </scroll-view>
          <view class="curCardbox" v-if="!isOcard || privilegeData.LevelList.length == 1">
            <view class="name">{{ userData.curCardName }}</view>
            <view class="clevel" v-if="isOcard">• 当前等级 •</view>
          </view>
          <!--未开卡提示-->
          <view class="ocardtip" v-if="isShowOtip">⭐ 开通会员卡，解锁更多权益 ⭐</view>
          <!--升级条件提示-->
          <view class="ocardtip" v-if="privilegeData.isShowTip">⭐ 升级会员卡，解锁更多权益 ⭐</view>
          <!--升级攻略-->
          <view class="upbtn" data-tap="gotoPage" :data-msgkey="204" @click="tapProxy" :data-url="privilegeData.rurl" v-if="privilegeData.rurl">
            <text>升级攻略</text>
            <view class="uiconfont uicon-shangzhang"></view>
          </view>
        </view>
        <view class="privlist" :class="privilegeData.LevelList.length>1 ? '' : 'primartop'" :style="platform === 'mp-alipay' ? privlistHgt1 : privlistHgt2">
          <!--权益列表-->
          <view :class="'plist + ' + (currenttab > curLevel ? 'disabled ' : '') + privilegeData.pinnerClass" v-if="privilegeData.MemberPrivilegeList.length > 0">
            <view v-for="(item, index) in privilegeData.MemberPrivilegeList" :key="index" class="item" @click="goPriviDetail" :data-index="item.ID" :data-memberid="item.memberid">
              <image :src="item.IconUrl" class="pic"></image>
              <view class="name">{{ item.Title }}</view>
            </view>
          </view>
          <!--暂无权益-->
          <view class="pnodata" v-else>
            <image src="/@sources_i1/sp_mall/7f22a16f-2115-4540-911d-e607069f0adc.png"></image>
            <view class="word">暂无权益可享受<text v-if="!isOcard">，快去开通会员卡吧</text></view>
          </view>
          <!--立即开卡-->
          <block v-if="!isOcard">
            <view class="ocardBox">
              <view class="ocardtip" v-if="privilegeData.MemberPrivilegeList.length > 0 && currenttab == 0">⭐ 开通会员卡，解锁更多权益 ⭐</view>
              <view class="s_btn_lg" @click="gotoObc">立即开卡</view>
            </view>
          </block>
        </view>
      </view>

      <!--风格2-->
      <view class="privstyle2" v-else>
        <view class="privhd">
          <!--开了升降级开关才显示进度条-->
          <block v-if="privilegeData.LevelList.length>=1">
            <!--会员卡翻页-->
            <view class="privhdSwiper" :style="privilegeData.cusStyle">
              <!--不能滑动的部分-->
              <view class="disSwiperbox" v-if="currentswiper == curLevelSwiper && isOcard" :style="platform === 'mp-alipay' ? 'top:172rpx' : ''">
                <image :src="privilegeData.disabledLevelList.Photo"></image>
              </view>
              <!--可以滑动的部分-->
              <swiper class="swiper-block" :previous-margin="swiperDistance" :next-margin="swiperDistance" :current="curLevelSwiper" @change="swiperChange">
                <block v-for="(item, index) in privilegeData.swiperLevelList" :key="index">
                  <swiper-item :class="'swiper-item ' + (currentswiper == index ? 'active' : '')">
                    <view class="inner">
                      <image mode="aspectFill" :src="item.Photo" class="pic"></image>
                      <view class="curtag" v-if="index == curLevelSwiper && isOcard">当前等级</view>
                    </view>
                  </swiper-item>
                </block>
              </swiper>
            </view>
            <!--升级攻略-->
            <view class="upbtn" data-tap="gotoPage" @click="tapProxy" :data-msgkey="204" :data-url="privilegeData.rurl" v-if="privilegeData.rurl">
              <text>升级攻略</text>
              <view class="uiconfont uicon-shangzhang"></view>
            </view>
          </block>
          <!--关闭开关只显示当前等级-->
          <block v-else>
            <view class="privhdSwiper singmarb">
              <view class="singleImgbox">
                <image :src="userData.curCardPhoto" class="img"></image>
                <view class="curtag" v-if="isOcard">当前等级</view>
              </view>
            </view>
          </block>
        </view>
        <view class="privlist">
          <view class="privTit" v-if="userData.isShowTit"
            ><view class="word"><i class="star1"></i>{{ userData.swiperCardName }}会员可享受以下{{ userData.worddif }}权益<i class="star2"></i></view
          ></view>
          <!--权益列表-->
          <view :class="'plist + ' + (currentswiper > curLevelSwiper ? 'disabled' : '')" v-if="privilegeData.MemberPrivilegeList.length > 0">
            <view v-for="(item, index) in privilegeData.MemberPrivilegeList" :key="index" class="item" @click="goPriviDetail" :data-index="item.ID" :data-memberid="item.memberid">
              <view class="pic">
                <image :src="item.IconUrl"></image>
              </view>
              <view class="con">
                <view class="name">{{ item.Title }}</view>
                <view class="stit">{{ item.SubTitle }}</view>
              </view>
            </view>
          </view>
          <!--暂无权益-->
          <view class="pnodata" v-else>
            <image src="/@sources_i1/sp_mall/7f22a16f-2115-4540-911d-e607069f0adc.png"></image>
            <view class="word">暂无权益可享受<text v-if="!isOcard">，快去开通会员卡吧</text></view>
          </view>
          <!--立即开卡-->
          <block v-if="!isOcard">
            <view class="ocardtip" v-if="privilegeData.MemberPrivilegeList.length > 0">⭐ 开通会员卡，解锁更多权益 ⭐</view>
            <view class="s_btn_lg" @click="gotoObc">立即开卡</view>
          </block>
        </view>
      </view>
    </view>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        //支付宝和微信环境头部高度的差异导致的页面样式区分
        privhdStyle1: 'padding-top:40px;height:280px;',
        privhdStyle2: 'padding-top:110px;height:324px;',
        privlistHgt1: 'height: calc(100% - 280px)',
        privlistHgt2: 'height: calc(100% - 324px)',
        privilegeData: {
          //会员等级列表
          LevelList: [],
          //权益列表
          MemberPrivilegeList: [],
          //升级攻略地址
          raidersUrl: '',
          //是否显示升级条件
          isShowTip: false,
          //展示风格
          MemberPrivilegeStyle: {},
          //自定义展示风格数据
          cusStyle: {},
          //升降级开关
          IsAutoUpgrade: false,
        },
        //用户信息
        userData: {},
        //是否开卡状态
        isOcard: true,
        //是否显示开卡提示语
        isShowOtip: false,
        processData: {
          //升级到下一级进度
          propercent: 0,
          //升级到下一级条件
          upcondition: '',
          //进度条宽度
          progressWh: '',
          //当前进度
          cpercent: 0,
          //向左滚动距离
          scrollLeft: 0,
        },
        //当前会员等级
        curLevel: 0,
        //当前点击等级索引
        currenttab: '',
        //当前swiper等级索引
        currentswiper: '',
        //可滑动swiper的当前等级索引
        curLevelSwiper: 0,
        swiperDistance: '',
        subscribeMessageConfig: [
          {
            msgkey: 204,
            template: null,
          },
        ],
      }
    },

    computed: {
      ...mapGetters(['platform', 'mid', 'domain']),
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad() {
      this.privilegeData.raidersUrl = `${this.domain}a/user/${this.mid}/Right/Raiders`
      this.getUserAndMallCard()
      this.getMemberRaidersCard()
      this.getMemberGradeSetting()
      if (this.platform == 'mp-weixin') {
        this.hd = this.$store.getters.systemInfo.statusBarHeight == 20 ? 85 : 110
      }
      this.swiperDistance = this.platform == 'h5' ? '60px' : '60rpx'
      console.log('this.platform', this.platform)
    },
    onShow() {},

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {},
    methods: {
      //获取升降级规则
      async getMemberGradeSetting() {
        const res = await this.$axios({
          url: 'api/user/user/GetMemberGradeSetting',
          data: {
            MallId: this.$store.getters.mid,
          },
        })
        if (res && res.m === 1 && res.d) {
          let result = res.d
          let rurl = ''
          let privilegeData = this.privilegeData
          if(result.StrategyType==1){
            rurl = privilegeData.raidersUrl
          }else if(result.StrategyType==2){
            rurl = result.StrategyURL
          }else{
            rurl = ''
          }
          privilegeData.rurl = rurl
          this.privilegeData = privilegeData
        }else{
          uni.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg
          });
        }
      },
      //获取会员的头像信息
      async getUserAndMallCard() {
        if (!this.$common.isLogin()) {
          return
        }
        const res = await this.$axios({
          url: 'api/user/user/GetUserAndMallCard',
          data: {
            MallId: this.mid,
          },
        })

        if (res.d) {
          let result = res.d
          let userData = this.userData
          if (this.$common.isNullOrEmpty(result.Avatar)) {
            userData.Avatar = '/@sources_i1/sp_mall/64gdy208-0058-4630-a986-8cc32ebb1a12.png'
          } else if (result.Avatar.indexOf('http') < 0) {
            userData.Avatar = this.$common.formatImgUrl(result.Avatar, 120, 120, 1, 100, '_raw')
          } else {
            userData.Avatar = result.Avatar
          }
          this.userData = userData
        }
      },

      //获取会员等级
      async getMemberRaidersCard() {
        const res = await this.$axios({
          url: 'api/memberight/user/getMemberCardConfigsAndPrivilegeStyle2',
          data: {
            MallId: this.mid,
          },
        })

        if (res.m === 1 && res.d.bizCode === 1) {
          let result = res.d.data
          let LevelList = result.MemberCardConfigs
          let privilegeData = this.privilegeData
          let processData = this.processData
          let userData = this.userData

          if (result.MemberCardConfigId != null) {
            //该用户已开卡
            //当前会员等级
            let curLevel = LevelList.findIndex((item) => {
              return item.ID === result.MemberCardConfigId
            })

            //当前等级&下一个会员等级
            userData.curCardName = result.MemberCardName
            userData.nextCardName = result.NextMemberCardName
            userData.swiperCardName = result.MemberCardName
            userData.MemberCardConfigId = result.MemberCardConfigId

            //当前卡等级进度
            let cpercent = (curLevel / (LevelList.length - 1)) * 100

            //升级到下一个等级条件
            if (result.GradeConditionList && result.GradeConditionList.length > 0) {
              let narr = result.GradeConditionList.map((item) => {
                return item.ConditionTitle + item.ConditionValue
              })

              //GradeConditionType 1：或 2：且
              if (result.GradeConditionType == 2) {
                //且关系：风格2进度条进度，分成n个100%的进度（各部分按照百分比显示）
                const ncondition = []
                result.GradeConditionList.map((item) => {
                  ncondition.push((item.ProgressRate / 360) * 100)
                })
                processData.ncondition = ncondition
                let sum = 0
                processData.ncondition.forEach((item) => {
                  sum = sum + item
                })
                processData.propercent = (sum / 300) * 100
                processData.upcondition = narr.join(' 且 ')
                processData.procondition = narr.join(' 且 ')
              } else {
                //或关系：风格2进度条进度，取多个升级条件中数值最大的,条件也对应进度最大的那个值
                const rarr = result.GradeConditionList.map((item) => {
                  return item.ProgressRate
                })
                const maxcondition = Math.max(...rarr)
                const proIndex = result.GradeConditionList.findIndex((item) => {
                  return item.ProgressRate === maxcondition
                })
                processData.propercent = (maxcondition / 360) * 100
                processData.upcondition = narr.join(' 或 ')
                processData.procondition = narr[proIndex]
              }
            }

            //进度条长度
            const Levelwh = (LevelList.length - 1) * 250 - 10

            //定位到当前等级所需滑动距离
            const vt = uni.getSystemInfoSync().windowWidth / 375
            const scrollLeft = 125 * (curLevel - 1) * vt

            //处理会员卡图片
            LevelList.map((item) => {
              item.Photo = this.$common.formatImgUrl(item.Photo, 437, 265, 1, 100, '_raw')
            })

            //当前等级会员卡
            userData.curCardPhoto = LevelList[curLevel].Photo

            //获取风格2中swiper的可滑动数据和不可滑动数据
            if(curLevel==0){
              privilegeData.disabledLevelList = []
              privilegeData.swiperLevelList = LevelList
            }else{
              let arr = LevelList.slice(0, curLevel)
              privilegeData.disabledLevelList = arr[arr.length - 1]
              privilegeData.swiperLevelList = LevelList.slice(curLevel, LevelList.length)
            }

            privilegeData.LevelList = LevelList
            processData.scrollLeft = scrollLeft
            processData.cpercent = cpercent
            processData.progressWh = Levelwh
            this.curLevel = curLevel
            this.currenttab = curLevel
            this.currentswiper = 0
            this.processData = processData
            userData.worddif = '专属'
            this.getUserPrivilege(result.MemberCardConfigId)
          } else {
            //该用户未开卡
            let curLevelSwiper = this.curLevelSwiper
            let str = {
              CardLevel: 0,
              ID: null,
              Photo: '/@sources_i1/sp_mall/7427e507-66d0-4c13-88a5-81b71c609677.png',
              Title: '非会员',
            }
            LevelList.unshift(str)
            this.isOcard = false

            userData.curCardName = '非会员'
            userData.swiperCardName = '非'
            userData.worddif = '基础'
            userData.curCardPhoto = '/@sources_i1/sp_mall/7427e507-66d0-4c13-88a5-81b71c609677.png'
            //进度条长度
            processData.progressWh = (LevelList.length - 1) * 250 //非会员等级获取权益列表参数传0

            //风格2可滑动部分数据
            privilegeData.disabledLevelList = str
            privilegeData.swiperLevelList = LevelList.slice(curLevelSwiper, LevelList.length)

            this.getUserPrivilege(0)
          }

          //风格1下会员权益列表显示高度
          privilegeData.pinnerClass = this.isOcard ? 'pinnerHgt1' : 'pinnerHgt2'

          //处理会员卡图片
          LevelList.map((item) => {
            item.Photo = this.$common.formatImgUrl(item.Photo, 437, 265, 1, 100, '_raw')
          })

          //升降级开关
          privilegeData.IsAutoUpgrade = result.IsAutoUpgrade

          //处理配置风格样式 背景||背景色
          let rStyle = result.MemberPrivilegeStyle
          if (rStyle) {
            if (rStyle.StyleType == 1) {
              rStyle.BgImageUrl = rStyle.BgImageUrl ? this.$common.formatImgUrl(rStyle.BgImageUrl, 750, 658, 1, 100, '_raw') : null
            } else {
              rStyle.BgImageUrl = rStyle.BgImageUrl ? this.$common.formatImgUrl(rStyle.BgImageUrl, 750, 406, 1, 100, '_raw') : null
            }

            if (rStyle.BgImageUrl == null) {
              privilegeData.cusStyle = `background-color:${rStyle.BgColor};background-image:none`
            } else {
              privilegeData.cusStyle = `background-color:${rStyle.BgColor};background-image:url(${rStyle.BgImageUrl})`
            }
          }

          privilegeData.MemberPrivilegeStyle = rStyle
          privilegeData.LevelList = LevelList
          this.processData = processData
          this.userData = userData
          this.privilegeData = privilegeData
        }
      },

      //获取会员权益列表
      async getUserPrivilege(MemberCardConfigID) {
        const res = await this.$axios({
          url: 'api/memberight/user/getAvailablePrivileges',
          data: {
            MallID: this.mid,
            MemberCardConfigID: MemberCardConfigID,
          },
        })
        if (res.m == 1) {
          let privilegeData = this.privilegeData
          let userData = this.userData

          //已开卡才有权益数据
          if (res.d.bizCode == 1) {
            let result = res.d.data
            if (result.length > 0) {
              result.map((item) => {
                item.IconUrl = item.IconUrl ? this.$common.formatImgUrl(item.IconUrl, 200, 200, 1, 100, '_raw') : '/@sources_i1/sp_mall/7727s390-febe-4648-b597-e2f09b3c9f96.png'
                item.memberid = MemberCardConfigID
              })
              privilegeData.MemberPrivilegeList = result
            } else {
              privilegeData.MemberPrivilegeList = []
            }

            //非会员等级且没有权益时不显示
            this.userData.isShowTit = !this.isOcard && privilegeData.MemberPrivilegeList.length == 0 ? false : true
          }
          this.privilegeData = privilegeData
          this.userData = userData
        }
      },

      //跳转权益详情
      goPriviDetail(e) {
        let id = e.currentTarget.dataset.index
        let MemberCardConfigID = e.currentTarget.dataset.memberid ? e.currentTarget.dataset.memberid : '0'
        let privilegeData = this.privilegeData
        const Style = privilegeData.MemberPrivilegeStyle
        let a = (Style == null || (Style != null && Style.StyleType == 1)) && this.currenttab <= this.curLevel
        let b = Style !== null && Style.StyleType == 2 && this.currentswiper <= this.curLevelSwiper //如果是未达到的会员等级 权益置灰 无法跳转

        if (a || b) {
          let prividetailUrl = `/v/user/right/privilege/detail?id=${id}&MemberCardConfigID=${MemberCardConfigID}`
          this.$common.goRoutePage({ url: prividetailUrl })
        }
      },

      //风格1进度条切换等级
      checklevel(e) {
        let curidx = e.currentTarget.dataset.index
        let curLevel = this.curLevel
        let privilegeData = this.privilegeData
        let MemberCardConfigID = privilegeData.LevelList[curidx].ID ? privilegeData.LevelList[curidx].ID : 0
        let processData = this.processData
        let isShowOtip = this.isShowOtip

        //如果点击等级小于当前等级 则不能点击
        if (curidx < curLevel) return false

        //如果点击等级大于会员当前等级则显示升级文案
        let isShowTip = (curidx > curLevel) && this.isOcard ? true : false

        //进度条滑动距离
        const vt = uni.getSystemInfoSync().windowWidth / 375
        processData.scrollLeft = 125 * (curidx - 1) * vt

        //显示是否开卡提示语
        isShowOtip = privilegeData.LevelList[curLevel].ID == null && curidx > curLevel ? true : false

        //显示升级到下一级的条件
        privilegeData.isShowTip = isShowTip
        this.privilegeData = privilegeData
        this.processData = processData
        this.isShowOtip = isShowOtip
        this.currenttab = curidx

        //当前点击等级对应的权益列表
        this.getUserPrivilege(MemberCardConfigID)
      },

      //风格2切换会员卡
      swiperChange(e) {
        let curidx = e.detail.current
        let isOcard = this.isOcard
        let userData = this.userData
        let swiperLevelList = this.privilegeData.swiperLevelList
        let MemberCardConfigID = swiperLevelList[curidx].ID ? swiperLevelList[curidx].ID : 0
        userData.swiperCardName = !isOcard && curidx === 0 ? '非' : swiperLevelList[curidx].Title
        userData.worddif = !isOcard && curidx === 0 ? '基础' : '专属'

        this.currentswiper = curidx
        this.userData = userData
        //获取对应权益列表
        this.getUserPrivilege(MemberCardConfigID)
      },

      //跳转开卡页
      gotoObc() {
        var local = '/v/user/rightnew/priviIndex'
        var url = '/v/user/obc/index?redirectUrl=' + encodeURIComponent(local)
        this.$common.goRoutePage({ url })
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
  @import '../assets/index.scss';
</style>
