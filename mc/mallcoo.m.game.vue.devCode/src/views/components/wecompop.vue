<template>
  <div>
    <div class="left_btn" v-if="details.IsOpenWeComSendChance && isWeChat && isShowBtn && loginStatus" @click="close"
      v-drag="'left'">
      获取免费机会
    </div>
    <div class="main" v-if="show">
      <div class="bg"></div>
      <div class="content">
        <div class="title">
          获取免费机会
          <img @click="close" src="https://i1.mallcoo.cn/sp_mall/797df96e-6dd6-4882-9d0e-a6ae99eaa2e0.png"
            class="close_img" alt="" />
        </div>
        <div class="main_ul">
          <div class="main_li" v-if="qwConfig.IsOpenAddWeComContacts">
            <div class="left">
              <div class="left_img">
                <img src="https://i1.mallcoo.cn/sp_mall/77g2q6e7-8e2d-4ffa-95f3-6783422751e7.png" alt="" />
              </div>
              <div class="left_text">
                <div class="text1">添加企微客户联系人</div>
                <div class="text2">
                  通过本活动添加企微客户联系人获得{{
                    qwConfig.WeComContactsSendChance
                  }}次游戏机会
                </div>
              </div>
            </div>
            <div class="right_btn" @click="addUser">点击添加</div>
          </div>
          <div class="main_li" v-if="qwConfig.IsOpenAddWeComCrowd">
            <div class="left">
              <div class="left_img">
                <img src="https://i1.mallcoo.cn/sp_mall/7bg5q427-ddc2-472f-8f8d-17b16fbf7dd8.png" alt="" />
              </div>
              <div class="left_text">
                <div class="text1">加入企微客户群</div>
                <div class="text2">
                  通过本活动首次入群可获得{{
                    qwConfig.WeComCrowdSendChance
                  }}次游戏机会
                </div>
              </div>
            </div>
            <div class="right_btn" @click="addGroup">点击入群</div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>
<script>
import { isMiniProgram } from '@/utils/index'
const wx = require('weixin-js-sdk')
import jsCookie from 'js-cookie'
export default {
  props: {
    lotteryType: Number,
    details: Object,
  },
  data () {
    return {
      show: false,
      qwConfig: {
        IsOpenAddWeComContacts: true,
        IsOpenAddWeComCrowd: false,
        WeComContactsQrCode: '410',
        WeComContactsSendChance: 2,
        WeComCrowdQrCode: null,
        WeComCrowdSendChance: 1,
      },
      isWeChat: false,
      isShowBtn: false,
      qrCodeEnv: 1, // 企微码打开环境 1：H5 , 2: 小程序
      loginStatus: false,
    }
  },
  mounted () {
    this.getConfig()
    this.isWeChat = isMiniProgram() != 3 ? true : false
    // this.checkJoin()
    this.loginInit()
    this.getQRCodeEnv()
  },
  methods: {
    loginInit () {
      this.routeObj = this.$route.query
      this.loginStatus = this.routeObj.isLogin == 1 || !this.routeObj.isLogin || (isMiniProgram() != 1 && jsCookie.get('_token'))
      if (this.loginStatus) {
        this.checkJoin()
      }
    },
    getConfig () {
      let lotteryType = this.lotteryType
      if (lotteryType == 10 || lotteryType == 11 || lotteryType == 20) return
      let data = {
        mallID: this.$route.query.mallId,
        lotteryID: this.$route.query.id,
        lotteryType: this.lotteryType,
      }
      this.$http({
        url: '/api/fun/Lottery/V1/WeComRule/GetWecomRule',
        data,
      })
        .then((res) => {
          console.log(res)
          if (res.d) {
            this.qwConfig = res.d
          }
        })
        .catch(() => { })
    },
    close () {
      console.log(this.show)
      this.show = !this.show
      if (this.show && !this.loginStatus) {
        this.gotoLogin()
        return
      }
      if (this.show) {
        this.getConfig()
      }
      // 拉取父页面的用户资产接口
      this.$parent && this.$parent.getUserAsset && this.$parent.getUserAsset()
    },
    clearAllCookie () {
      document.cookie = `_token=; expires=Thu, 01 Jan 1970 00:00:00 UTC; path=/;Domain=.${window.location.hostname}`
    },
    checkUser (sendType) {
      let data = {
        mallID: this.$route.query.mallId,
        lotteryID: this.$route.query.id,
        lotteryType: this.lotteryType,
        sendType,
      }
      this.$http({
        url: '/api/fun/Lottery/V1/WeComRule/IsSendExists',
        data,
      })
        .then(async (res) => {
          if (res.d === false) {
            if (sendType == 1) {
              let code = await this.getCodeId(this.qwConfig.WeComContactsQrCode)
              this.gotoWecomPage(code.data.qrCodeId, 1)
            } else {
              let code = await this.getCodeId(this.qwConfig.WeComCrowdQrCode)
              this.gotoWecomPage(code.data.qrCodeId, 2)
            }
          } else {
            this.$toast(res.e)
          }
        })
        .catch(() => { })
    },
    addUser () {
      this.checkUser(1)
    },
    addGroup () {
      this.checkUser(2)
    },
    popUser (data) {
      this.$confirm({
        title: data.Tips,
        textContent: '',
        successText: '点击添加',
        cancelText: '取消',
      })
        .then(async (res) => {
          let code = await this.getCodeId(data.TriggerQrCode)
          this.gotoWecomPage(code.data.qrCodeId, 1)
        })
        .catch(() => { })
    },
    popQun (data) {
      this.$confirm({
        title: data.Tips,
        textContent: '',
        successText: '点击入群',
        cancelText: '取消',
      })
        .then(async (res) => {
          let code = await this.getCodeId(data.TriggerQrCode)
          this.gotoWecomPage(code.data.qrCodeId, 2)
        })
        .catch(() => { })
    },
    popType3 (data) {
      this.$alert(data.Tips)
    },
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
    checkJoin () {
      let data = {
        mallID: this.$route.query.mallId,
        lotteryID: this.$route.query.id,
        lotteryType: this.lotteryType,
      }
      this.$http({
        url: '/api/fun/Lottery/V1/Common/GetWeComJoinLimit',
        data,
      })
        .then((res) => {
          if (res.m == 1 && !res.d.IsTriggerPrompt) {
            this.isShowBtn = true
          }
        })
        .catch(() => {
          reject()
        })
    },
    checkJoinLimit (iShow) {
      return new Promise((resolve, reject) => {
        if (!this.details.IsOpenJoinThreshold) {
          resolve()
          return
        }
        let data = {
          mallID: this.$route.query.mallId,
          lotteryID: this.$route.query.id,
          lotteryType: this.lotteryType,
        }
        this.$http({
          url: '/api/fun/Lottery/V1/Common/GetWeComJoinLimit',
          data,
        })
          .then((res) => {
            if (res.m == 1 && res.d.IsTriggerPrompt) {
              let d = res.d
              if (isMiniProgram() == 3) {
                this.$toast(d.Tips)
              } else if (d.TriggerType == 1) {
                this.popUser(d)
              } else if (d.TriggerType == 2) {
                this.popQun(d)
              } else {
                this.popType3(d)
              }
              reject()
            } else if (res.m == 1 && !res.d.IsTriggerPrompt) {
              resolve()
              this.isShowBtn = true
            } else {
              this.$toast(res.e)
              reject()
            }

            // resolve()
          })
          .catch(() => {
            reject()
          })
      })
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
<style lang="scss" scoped>
.left_btn {
  width: 0.5rem;
  font-size: 0.24rem;
  border-radius: 0 0.16rem 0.16rem 0;
  position: fixed;
  left: 0;
  top: 2.9rem;
  background: rgba($color: #000000, $alpha: 0.2);
  color: #fff;
  padding: 0.15rem 0.12rem;
  line-height: 1.15;
  z-index: 9;
}

.main {
  position: fixed;
  left: 0;
  top: 0;
  width: 100%;
  height: 100%;
  z-index: 34;

  .bg {
    position: absolute;
    left: 0;
    top: 0;
    background: rgba($color: #000000, $alpha: 0.4);
    width: 100%;
    height: 100%;
  }

  .content {
    position: absolute;
    left: 0;
    bottom: 0;
    background: #fff;
    padding: 0.26rem 0.22rem;
    width: 100%;
    height: 4.84rem;
    border-radius: 0.32rem 0.32rem 0.08rem 0.08rem;

    .title {
      font-size: 0.32rem;
      color: #444444;
      text-align: center;
      line-height: 0.32rem;
      font-weight: 600;
      margin-bottom: 0.4rem;
      margin-top: 0.2rem;
      position: relative;
      width: 100%;

      .close_img {
        width: 0.3rem;
        height: 0.3rem;
        position: absolute;
        right: 0.2rem;
        top: 50%;
        transform: translateY(-50%);
      }
    }

    .main_ul {
      .main_li {
        // width: 6.98rem;
        height: 1.64rem;
        background: rgba(218, 218, 218, 0.2);
        border-radius: 0.32rem;
        padding: 0.24rem;
        box-sizing: border-box;
        display: flex;
        justify-content: space-between;
        align-items: center;
        margin-top: 0.12rem;

        .left {
          display: flex;
          align-items: center;

          .left_img {
            width: 1rem;
            height: 1rem;

            img {
              width: 100%;
              height: 100%;
            }
          }

          .left_text {
            margin-left: 0.2rem;
            width: 3.52rem;

            .text1 {
              font-size: 0.28rem;
              color: #444444;
              letter-spacing: 0;
              font-weight: 500;
              margin-bottom: 0.05rem;
            }

            .text2 {
              font-size: 0.24rem;
              color: #999999;
              line-height: 0.36rem;
            }
          }
        }

        .right_btn {
          background-image: linear-gradient(135deg, #f5a623 0%, #ff722b 100%);
          border-radius: 0.4rem;
          width: 1.4rem;
          height: 0.64rem;
          font-size: 0.24rem;
          color: #ffffff;
          letter-spacing: 0;
          text-align: center;
          display: flex;
          justify-content: center;
          align-items: center;
          font-weight: 500;
        }
      }
    }
  }
}
</style>
