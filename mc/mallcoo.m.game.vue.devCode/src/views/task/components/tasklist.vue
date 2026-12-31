<template>
  <div class="task-list-main">
    <ul class="list-ul">
      <li class="list-li" v-for="(item, index) in taskList" :key="index">
        <!-- type 1 -->
        <div class="module" v-if="item.MissionRule == 3">
          <div class="m-top">
            <div class="left">
              <!-- <div class="img"><img src="https://i1.mallcoo.cn/sp_mall/65v6p68e-d657-4d79-988a-c7e98fb03514.png" alt=""></div> -->
              <div class="img"><img :src="img(item.Photo)" alt="" /></div>
              <div class="left-text">
                <div class="text-title">{{ item.Name }}</div>
                <div class="text-dec" v-if="item.Content">
                  {{ item.Content }}
                </div>
              </div>
            </div>
            <div class="right-btn" v-if="!item.Status && item.Url && details.IsNormal"
              v-point="'appstorerwcjhdxqclickqwc'" @click="gotoMinApp(item.Url)">
              去完成
            </div>
            <div class="right-btn right-btn-did" v-if="item.Status">已完成</div>
          </div>
          <!-- 任务进度 -->
          <div class="process" v-if="item.IsSetSchedule && item.IsShowProgressBar">
            <div class="process-text">
              任务进度{{ item.CompleteValue + '/' + item.NodeValue }}
            </div>
            <div class="process-main">
              <div :style="{
                width: (item.CompleteValue / item.NodeValue) * 100 + '%',
              }" class="process-main-width"></div>
            </div>
          </div>
        </div>
        <!-- type 4 -->
        <div class="module" v-if="item.MissionRule == 4">
          <div class="m-top">
            <div class="left">
              <!-- <div class="img"><img src="https://i1.mallcoo.cn/sp_mall/65v6p68e-d657-4d79-988a-c7e98fb03514.png" alt=""></div> -->
              <div class="img"><img :src="img(item.Photo)" alt="" /></div>
              <div class="left-text">
                <div class="text-title">{{ item.Name }}</div>
                <div class="text-dec" v-if="item.Content">
                  {{ item.Content }}
                </div>
              </div>
            </div>
            <div class="right-btn" v-if="
              !item.Status && item.WeComContactsQrCode && details.IsNormal
            " v-point="'appstorerwcjhdxqclickqwc'" @click="addUser(item)">
              去添加
            </div>
            <div class="right-btn right-btn-did" v-if="item.Status">已添加</div>
          </div>
          <!-- 任务进度 -->
          <div class="process" v-if="item.IsSetSchedule && item.IsShowProgressBar">
            <div class="process-text">
              任务进度{{ item.CompleteValue + '/' + item.NodeValue }}
            </div>
            <div class="process-main">
              <div :style="{
                width: (item.CompleteValue / item.NodeValue) * 100 + '%',
              }" class="process-main-width"></div>
            </div>
          </div>
        </div>
        <!-- type 2 -->
        <div class="module" v-if="item.MissionRule == 2">
          <div class="m-top">
            <div class="left">
              <!-- <div class="img"><img src="https://i1.mallcoo.cn/sp_mall/61v0p490-636a-417f-be4d-4d117a2b9a59.png" alt=""></div> -->
              <div class="img"><img :src="img(item.Photo)" alt="" /></div>
              <div class="left-text">
                <div class="text-title">{{ item.Name }}</div>
                <div class="text-dec" v-if="item.Content">
                  {{ item.Content }}
                </div>
              </div>
            </div>
            <div class="right-btn" v-if="details.IsNormal" v-point="'appstorerwcjhdxqclickqyq'" @click="invite">
              去邀请
            </div>
          </div>
          <!-- 助力好友 -->
          <div class="help" @click="changeHelpStatus">
            <div>助力好友</div>
            <div class="help-list-img">
              <div v-for="(item1, index) in item.AvatarList" :key="index">
                <!-- <div v-for='(item1, index) in [1,2,3]' :key="index" class=""> -->
                <img :src="img(item1)" alt="" />
              </div>
            </div>
            <div class="help-f1">>></div>
          </div>
        </div>
        <!-- type 3 -->
        <div class="module" v-if="item.MissionRule == 1">
          <div class="m-top">
            <div class="left">
              <!-- <div class="img"><img src="https://i1.mallcoo.cn/sp_mall/61vfp73b-b133-4905-9c74-76932b1cc587.png" alt=""></div> -->
              <div class="img"><img :src="img(item.Photo)" alt="" /></div>
              <div class="left-text">
                <div class="text-title">{{ item.Name }}</div>
                <div class="text-dec" v-if="item.Content">
                  {{ item.Content }}
                </div>
              </div>
            </div>
            <div class="right-btn" v-if="!item.Status && details.IsNormal" v-point="'appstorerwcjhdxqclickqdh'"
              @click="exchangeGift(item)">
              去兑换
            </div>
            <div class="right-btn right-btn-did" v-if="item.Status">已完成</div>
          </div>
          <!-- 任务进度 -->
          <div class="process" v-if="item.IsSetSchedule && item.IsShowProgressBar">
            <div class="process-text">
              任务进度{{ item.CompleteValue + '/' + item.NodeValue }}
            </div>
            <div class="process-main">
              <div :style="{
                width: (item.CompleteValue / item.NodeValue) * 100 + '%',
              }" class="process-main-width"></div>
            </div>
          </div>
        </div>
      </li>
    </ul>
    <!-- 好友列表 -->
    <div class="pop-main" v-if="helpStatus">
      <div class="pop-bg"></div>
      <div class="pop-content2">
        <div class="pop-title">
          <div class="title-text">好友助力列表</div>
          <div class="close" @click="closePop">
            <img src="https://i1.mallcoo.cn/sp_mall/6cral955-364c-441b-bc02-9c747ebe9dd1.png" alt="" />
          </div>
        </div>
        <div class="pop-main-content">
          <div class="friend-ul">
            <div v-if="helpList && helpList.length > 0">
              <div class="friend-li" v-for="(item, index) in helpList" :key="index">
                <div class="left"><img :src="img(item.Avatar)" alt="" /></div>
                <div class="right">
                  <div class="name">{{ parseStringToStar(item.UserName) }}</div>
                  <div class="time">{{ item.AssistTime }}</div>
                </div>
              </div>
            </div>
            <div v-else class="noData">暂无好友助力</div>
          </div>
        </div>
      </div>
    </div>
    <!-- 积分兑换弹窗 -->
    <div class="pop-main" v-if="exchangeStatus">
      <div class="pop-bg" @click="closePop"></div>
      <div class="pop-content2">
        <div class="pop-title">
          <div class="title-text flex1">积分兑换</div>
          <div class="close" @click="closePop">
            <img src="https://i1.mallcoo.cn/sp_mall/6cral955-364c-441b-bc02-9c747ebe9dd1.png" alt="" />
          </div>
        </div>
        <div class="pop-main-content">
          <div class="title">
            本次兑换需要 {{ obj.Bonus * exchangeCount }} 积分
          </div>
          <div class="change-zero">
            <div class="left" @click="changeCount(1)">-</div>
            <div class="center">{{ exchangeCount }}</div>
            <div class="right" @click="changeCount(2)">+</div>
          </div>
          <div class="bonus-text">
            您当前拥有<span style="color: #f5a623"> {{ userInfo.Bonus }} </span>积分
          </div>
          <div class="btn" @click="exChangeChance">确定兑换</div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { isMiniProgram } from '@/utils/index'
const wx = require('weixin-js-sdk')

export default {
  props: {
    details: {
      type: Object,
      default () {
        return {
          IsNormal: true,
        }
      },
    },
  },
  data () {
    return {
      PageIndex: 0,
      helpStatus: false,
      helpList: [],
      taskList: [], //任务列表
      userInfo: {},
      exchangeStatus: false,
      exchangeCount: 1,
      obj: {},
      qrCodeEnv: 1, // 企微码打开环境 1：H5 , 2: 小程序
    }
  },
  computed: {},
  components: {
    // mcRule,
  },
  created () {
    this.routeObj = this.$route.query
    this.getList()
    this.getUserInfo()
    this.getQRCodeEnv()
  },
  methods: {
    getCodeId (code) {
      let data = {
        businessConfigId: code,
        mallId: this.$route.query.mallId,
      }
      return new Promise((resolve, reject) => {
        this.$http({
          url: '/api/enterprisewx/scan/getBizEnterConfig',
          data,
        })
          .then((res) => {
            if (res.m == 1) {
              resolve(res.d)
            }
          })
          .catch(() => {
            alert('配置id换codeid出错')
            reject()
          })
      })
    },
    checkUser (sendType, item) {
      if (item.IsShowTips) {
        this.$toast(item.Tips)
        return
      }

      let data = {
        mallID: this.$route.query.mallId,
        lotteryID: this.$route.query.id,
        lotteryType: 10,
        LotterySubID: item.MissionID,
        sendType,
      }
      this.$http({
        url: '/api/fun/Lottery/V1/WeComRule/IsSendExists',
        data,
      })
        .then(async (res) => {
          if (res.d === false) {
            if (sendType == 1) {
              let code = await this.getCodeId(item.WeComContactsQrCode)
              this.gotoWecomPage(code.data.qrCodeId, 1)
            } else {
              let code = await this.getCodeId(item.WeComCrowdQrCode)
              this.gotoWecomPage(code.data.qrCodeId, 2)
            }
          } else {
            this.$toast(res.e)
          }
        })
        .catch(() => { })
    },
    clearAllCookie () {
      document.cookie = `_token=; expires=Thu, 01 Jan 1970 00:00:00 UTC; path=/;Domain=.${window.location.hostname}`
    },
    addUser (item) {
      this.checkUser(1, item)
    },
    //获取用户的积分
    getUserInfo () {
      let data = {
        MallId: this.routeObj.mallId,
      }

      this.$http({
        url: '/api/user/user/GetUserAndMallCard',
        data,
      }).then((res) => {
        this.userInfo = res.d
        if (this.userInfo.Avatar.indexOf('http') < 0) {
          this.userInfo.Avatar = this.img(this.userInfo.Avatar)
        }
        this.userInfo.Bonus = this.toThousands(this.userInfo.Bonus)
      })
    },
    //改变
    changeCount (status) {
      if (status == 1 && this.exchangeCount > 1) {
        this.exchangeCount--
      } else if (status == 2) {
        this.exchangeCount++
      }
    },
    exChangeChance () {
      this.loading = this.$loading()
      let data = {
        MallID: this.routeObj.mallId,
        LotteryType: 10,
        LotteryID: this.routeObj.id,
        Count: this.exchangeCount,
        IsLockStock: 1,
      }
      let count = this.exchangeCount

      this.$http({
        url: '/api/fun/Lottery/V1/MissionCommon/MissionExchangeChance',
        data,
      })
        .then((res) => {
          this.loading.hideLoading()
          if (res.d) {
            this.$toast(`获得机会券${count}张`)
          }
          this.getList()
          this.closePop()
          this.getUserInfo()
        })
        .catch(() => {
          this.$toast(res.e)
          this.loading.hideLoading()
          this.getUserInfo()
        })
    },
    //兑换礼品
    exchangeGift (obj) {
      this.exchangeStatus = true
      this.exchangeCount = 1
      this.obj = obj
    },
    //邀请好友
    invite () {
      let loading = this.$loading()
      let data = {
        LotteryID: this.routeObj.id,
        LotteryType: 10,
        MallID: this.routeObj.mallId,
        UserID: this.getUid(),
      }
      this.$http({
        url: '/api/fun/Lottery/V1/Common/ShareLottery',
        data,
      })
        .then((res) => {
          loading.hideLoading()
          if (res.m == 1) {
            this.$emit('share', true)
          } else {
            this.$toast(res.e)
          }
        })
        .catch(() => {
          loading.hideLoading()
        })
    },
    getList () {
      this.loading = this.$loading()
      let data = {
        MallID: this.routeObj.mallId,
        LotteryType: 10,
        LotteryID: this.routeObj.id,
        PageIndex: 0,
        PageSize: 100,
      }

      this.$http({
        url: '/api/fun/Lottery/V1/Mission/GetChanceCouponChannel',
        data,
      })
        .then((res) => {
          this.loading.hideLoading()
          if (res.d) {
            this.taskList = res.d
          }
        })
        .catch(() => {
          this.loading.hideLoading()
        })
    },
    closePop () {
      this.helpStatus = false
      this.exchangeStatus = false
    },
    changeHelpStatus () {
      this.helpStatus = true
      this.getUserList()
    },
    //获取帮助好友
    getUserList () {
      this.loading = this.$loading()
      let data = {
        MallID: this.routeObj.mallId,
        LotteryType: 10,
        LotteryID: this.routeObj.id,
        PageIndex: 0,
        PageSize: 100,
      }

      this.$http({
        url: '/api/fun/Lottery/V1/Mission/MyAssistFriendList',
        data,
      })
        .then((res) => {
          this.loading.hideLoading()
          if (res.d) {
            this.helpList = res.d
          }
        })
        .catch(() => {
          this.loading.hideLoading()
        })
    },
    onReachBottom () {
      this.PageIndex++
      this.getList()
    },
    getQRCodeEnv () {
      this.$http({
        url: '/api/enterprisewx/account/getByMallId',
        data: {
          mallId: this.$route.query.mallId,
        },
      })
        .then((res) => {
          if (res.m == 1 && res.d && res.d.bizCode === 1 && res.d.data) {
            this.qrCodeEnv = res.d.data.qrCodeEnv || 1
          }
        })
        .catch(() => { })
    },
    gotoWecomPage (qrCodeId, qrCodeType) {
      const url = `${process.env.VUE_APP_HOST}v/general/wecom/code?qrCodeId=${qrCodeId}&qrCodeType=${qrCodeType}&mid=${this.$route.query.mallId}`
      if (isMiniProgram() == 1 && this.qrCodeEnv === 2) {
        wx.miniProgram.navigateTo({
          url: `/pages/index/index?url=${encodeURIComponent(url)}`,
        })
        return
      }
      this.clearAllCookie()
      window.location.href = url
    },
  },
}
</script>

<style lang="scss">
@import '@/assets/scss/task';
@import '@/assets/scss/index';
</style>
