<template>
  <div class="egg-all">
    <div class="head">
      <!-- 游戏规则按钮 -->
      <div class="btn-rule" @click="showRule">游戏规则</div>
      <div class="btn-prize-record" @click="goToPrize">我的中奖</div>
    </div>
    <!-- 扭蛋机部分 -->
    <div class="egg-main">
      <!-- 灯 -->
      <div class="head-deng">
        <div
          :class="[
            'dot',
            index % 2 == 0 ? '' : 'dot-active',
            gameConfig.dengStatus
              ? index % 2 == 0
                ? 'dengAn1'
                : 'dengAn2'
              : '',
          ]"
          v-for="(item, index) in [1, 2, 3, 4, 5, 6, 7]"
          :key="item"
        ></div>
      </div>
      <div class="ball-ul">
        <div class="pop-box"></div>
        <ul class="ball-ul-content thomasBg">
          <li
            class="ball-li egg"
            v-for="(item, index) in ballArr"
            :key="item"
            :class="['pos' + item, gameConfig.dengStatus ? 'on' : '']"
            :style="{ backgroundPositionY: (index % 4) * 0.88 + 'rem' }"
            @animationend="animationend_play"
          >
            <div class="ball-img"></div>
          </li>
        </ul>
      </div>
      <!-- 出蛋 -->
      <div class="gift-box">
        <div
          :class="['gift-ball', gameConfig.giftStatus ? 'gift-box-an' : '']"
          @transitionend="animationend_end"
        >
          <div
            class="gift-img"
            :style="{
              backgroundPositionY: (gameConfig.giftIndex % 4) * 0.88 + 'rem',
            }"
          ></div>
        </div>
      </div>
      <!-- 开始按钮 -->
      <div class="play-btn" @click="play(false, $event)">
        <div class="play-num" v-if="asset.LotteryChance > 0">
          今日免费次数：{{ asset.LotteryChance }}次
        </div>
        <div class="play-text">
          <img
            src="https://i1.mallcoo.cn/sp_mall/64nfrcee-f841-47b6-96e7-cf3af912d307.png"
            alt=""
          />
        </div>
        <div
          :class="['play-btn-img', gameConfig.startStatus ? 'active' : '']"
          @transitionend="animationend_start"
        >
          <img
            @load="loadImg"
            src="https://i1.mallcoo.cn/sp_mall/69ner22c-fa8f-4a64-bff2-15a23a8923d4.png"
            alt=""
          />
        </div>
      </div>
    </div>
    <!-- 奖品tab -->
    <div class="prize-tab" @touchmove.stop>
      <div class="head-tab-btn">
        <div
          :class="['tab-btn', tabStatus ? 'active1' : '']"
          @click="changeTab(1)"
        >
          <img
            src="https://i1.mallcoo.cn/sp_mall/6fn3s34b-0b57-427d-9dd0-d0c7c8f61086.png"
            alt=""
          />
        </div>
        <div
          :class="['tab-btn', !tabStatus ? 'active2' : '']"
          @click="changeTab(2)"
        >
          <img
            src="https://i1.mallcoo.cn/sp_mall/6en6sd57-7dcb-427d-96d1-c9ac895bd91c.png"
            alt=""
          />
        </div>
      </div>
      <!-- 奖品记录详情 -->
      <div v-show="!tabStatus" class="tab-main" id="tab-main1">
        <ul class="prize-ul">
          <li class="prize-li" v-for="item in prizeList" :key="item.ID">
            <div class="top-img">
              <img :src="item.Photo" alt="" />
              <div v-if="item.PrizeCount < 0" class="img-over">已领完</div>
            </div>
            <div class="prize-li-bottom">
              <div class="title-f1">{{ item.Name }}</div>
              <div class="title-f2">{{ item.Price }}元</div>
            </div>
          </li>
        </ul>
        <div class="no-data" v-if="prizeList.length == 0">暂无数据</div>
      </div>

      <!-- 扭蛋中奖记录 -->
      <div v-show="tabStatus" class="tab-main">
        <ul class="prize-record-ul">
          <li
            class="prize-record-li"
            v-for="item in winList"
            :key="item.CreateTime"
          >
            <div class="left"><img :src="item.UserPhoto" alt="" /></div>
            <div class="right">
              <div class="right-title">
                {{ item.UserName }} 扭中了 {{ item.PrizeName }}
              </div>
              <div class="right-time">{{ item.CreateTime }}</div>
            </div>
          </li>
        </ul>
        <div class="no-data" v-if="winList.length == 0">暂无数据</div>
      </div>
    </div>
    <div class="bottom">
      <span>每次抽奖消耗{{ jifen }}：{{ details.Bonus }}</span>
      <span class="bottom-f1">您剩余{{ jifen }}：{{ userInfo.Bonus }}</span>
    </div>
    <mc-rule
      msg="知道了"
      title="活动规则"
      :visible.sync="ruleStatus"
      @_click="showRule"
    >
      <div class="rule-content" v-html="details.Content"></div>
    </mc-rule>
    <mc-pop
      :msg="playObj.PrizeID ? '我的中奖' : ''"
      :title="playObj.PrizeID ? '恭喜你获得' : ''"
      :visible.sync="popStatus2"
      @_click="goToPrize"
      @close="_click"
    >
      <div v-if="playObj.PrizeID">
        <div class="sui-p">
          <div class="img"><img :src="playObj.Photo" alt="" /></div>
          <div class="sui-title">{{ playObj.PrizeName }}</div>
        </div>
        <div class="sui-text">请到“我的中奖”领取</div>
      </div>
    </mc-pop>
    <mc-pop
      msg="继续扭蛋"
      title="很遗憾与奖励擦肩而过"
      :visible.sync="popStatus1"
      @_click="_click"
      @close="_click"
    >
      <div>
        <div class="sui-num mt40">别灰心～</div>
      </div>
    </mc-pop>
    <mc-confirm
      v-if="isInfo"
      :isDefault="false"
      successBtn="确认扭蛋"
      :subTitle="`是否消耗 ${details.Bonus} ${jifen}兑换扭蛋？`"
      @success="play(true)"
      @cancel="cancelPlay"
    >
      <div class="content-checkbox" @click="changeChecked">
        <div class="checked" v-if="isChecked">
          <img
            src="https://i1.mallcoo.cn/sp_mall/6am0bcf0-3721-41c8-8796-9b079b7f2c25.png"
            alt=""
          />
        </div>
        <div
          class="checked-none"
          v-point="'appstorezjdhdxqclickbzts'"
          v-else
        ></div>
        <div>不再提示</div>
      </div>
    </mc-confirm>
    <wecompop :lotteryType="4" :details="details" ref="wecom" />
  </div>
</template>

<script>
// @ is an alias to /src
import mcPop from '@/components/mc-pop/index.vue'
import mcRule from '@/components/mc-rule/index.vue'
import mcConfirm from '@/components/mc-alert/confirm.vue'
import wecompop from '../components/wecompop.vue'
import jsCookie from 'js-cookie'
import { isMiniProgram } from '@/utils/index.js'
const wx = require('weixin-js-sdk')

export default {
  name: 'egg',
  data() {
    return {
      tabStatus: false,
      gameConfig: {
        dengStatus: false,
        giftStatus: false,
        startStatus: false,
        giftIndex: 0,
      },
      userInfo: {},
      ballArr: [1, 2, 3, 4, 5, 6, 7, 8, 9, 10],
      ruleStatus: false,
      prizeList: [], //奖品记录
      winList: [], //用户的中奖记录
      details: {}, //活动详情
      asset: {}, //用户资产
      popStatus1: false,
      popStatus2: false,
      playObj: {},
      isChecked: false,
      isInfo: false,
      isLogin: false,
    }
  },
  computed: {},
  watch: {},
  components: {
    mcPop,
    mcRule,
    wecompop,
    // mcToast,
    mcConfirm,
  },
  created() {
    this.routeObj = this.$route.query
    this.init()
  },
  mounted() {
    let loading = this.$loading()
    document.title = '扭蛋机'
    var img = document.createElement('img')
    img.src =
      'https://i1.mallcoo.cn/sp_mall/6dn5r0d4-8eac-41db-bd32-8e50cba4b3d7.png'
    img.onload = function() {
      loading.hideLoading()
    }
    this.init()
    this.dom = document.documentElement
  },
  destroyed() {},
  methods: {
    async init() {
      this.getPrizeList()
      this.getWinList()
      await this.getDetails()
      if (
        this.routeObj.isLogin == 1 ||
        !this.routeObj.isLogin ||
        (isMiniProgram() != 1 && jsCookie.get('_token'))
      ) {
        this.isLogin = true
        this.getUserInfo()
        if (this.details.IsEffective) {
          this.getUserAsset()
        }
      } else {
        this.isLogin = false
      }
    },
    touchMoveEvent(e) {
      // console.log(e, 'move')
      if (this.dom.scrollTop > 1) e.preventDefault()
    },
    touchStartEvent(e) {
      // console.log(e, 'start')
    },
    touchEndEvent() {
      alert(
        this.dom.scrollTop +
          ',' +
          this.dom.clientHeight +
          ',' +
          document.body.offsetHeight
      )
    },
    changeChecked() {
      this.isChecked = !this.isChecked
      if (this.isChecked) {
        localStorage.setItem('egg-time', new Date())
      } else {
        localStorage.removeItem('egg-time')
      }
    },
    _click() {
      this.popStatus1 = false
      this.popStatus2 = false
      this.playObj = {}
    },
    goToPrize() {
      // wx.miniProgram.navigateTo({
      //     url: '/views/lipstickmachine/winninglist/index?LotteryType=4'
      // })
      this.gotoMinApp('/lipstickmachine/winninglist/index?LotteryType=4', 2)
    },
    //查询用户资产
    getUserAsset() {
      let data = {
        MallID: this.routeObj.mallId,
        LotteryID: this.routeObj.id,
        LotteryType: 4,
      }

      this.$http({
        url: '/api/fun/Lottery/V1/User/GetUserAsset',
        data,
      })
        .then((res) => {
          if (res.d) {
            this.asset = res.d
          }
        })
        .catch()
    },
    getDetails() {
      return new Promise((resolve, reject) => {
        let data = {
          MallID: this.routeObj.mallId,
          TwistID: this.routeObj.id,
        }

        this.$http({
          url: '/api/fun/Lottery/V1/Twist/GetDetail',
          data,
        })
          .then((res) => {
            if (res.d) {
              this.details = res.d
              document.title = this.details.Name
              this.shareData = res.d
              this.share()
            }
            resolve()
          })
          .catch()
      })
    },
    //获取中奖信息
    getWinList() {
      var that = this
      let data = {
        PageSize: 20,
        PageIndex: 1,
        LotteryType: 4,
        LotteryID: this.routeObj.id,
      }

      this.$http({
        url: '/api/fun/Lottery/V1/Record/GetWinUser',
        data,
      })
        .then((res) => {
          if (res.d.DataList.length > 0) {
            this.winList = res.d.DataList
            this.winList = this.winList.map((item) => {
              item.UserName = that.parseStringToStar(item.UserName)
              item.UserPhoto =
                item.UserPhoto.indexOf('http') > 0
                  ? item.UserPhoto
                  : this.img(item.UserPhoto)
              return item
            })
          }
        })
        .catch()
    },
    getPrizeList() {
      let data = {
        MallId: this.routeObj.mallId,
        LotteryID: this.routeObj.id,
        LotteryType: 4,
      }

      this.$http({
        url: '/api/fun/Lottery/V1/Prize/GetPrizeMulti',
        data,
      })
        .then((res) => {
          this.prizeList = this.handlePrizeData(res.d)
        })
        .catch()
    },
    handlePrizeData(data) {
      data.map((item) => {
        item.Photo = this.img(item.Photo)
      })
      return data
    },
    //取消游戏
    cancelPlay() {
      localStorage.removeItem('egg-time')
      this.isChecked = false
      this.isInfo = !this.isInfo
    },
    //开始游戏
    play(status) {
      if (!this.details.IsEffective) {
        this.$toast(this.details.Tips)
        return
      }
      if (this.loading || this.gameAnStart) return
      this.$refs['wecom'].checkJoinLimit().then((res) => {
        if (!status && this.asset.LotteryChance == 0) {
          var timeTag = localStorage.getItem('egg-time')
          if (timeTag) {
            var lastDate = new Date(localStorage.getItem('egg-time')).getTime()
            var nowDate = new Date().getTime()
            if (nowDate - lastDate > 86400000) {
              this.isInfo = !this.isInfo
              return
            }
          } else {
            this.isInfo = !this.isInfo
            return
          }
        }

        this.loading = true
        this.isInfo = false
        let loading = this.$loading('请求中')

        //埋点加入代码
        if (status) {
          //确认扭蛋
          this.$mcv.trackEvent({
            name: 'appstorendjhdxqclickqrnd',
            $self: this,
          })
        } else {
          //开始扭蛋
          this.$mcv.trackEvent({
            name: 'appstorendjhdxqclickksnd',
            $self: this,
          })
        }

        let data = {
          MallID: this.routeObj.mallId,
          TwistID: this.routeObj.id,
        }

        this.$http({
          url: '/api/fun/Lottery/V1/Twist/Play',
          data,
        })
          .then((res) => {
            loading.hideLoading()
            this.loading = false
            if (res.d) {
              this.playObj = res.d
              this.gameAnStart = true
              this.showAn()
              this.getUserAsset()
              this.getUserInfo()
            } else {
              this.$alert(res.e)
            }
          })
          .catch()
      })
    },
    loadImg() {
      console.log('图片加载完成')
    },
    getUserInfo() {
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
    //切换tab
    changeTab(index) {
      if (index == 1) {
        this.tabStatus = false
      } else {
        this.tabStatus = true
      }
    },
    //展示规则
    showRule() {
      this.ruleStatus = !this.ruleStatus
    },
    animationend_play() {
      if (!this.gameConfig.dengStatus) return
      this.gameConfig.dengStatus = !this.gameConfig.dengStatus
      this.gameConfig.giftStatus = true
    },
    animationend_start() {
      this.gameConfig.dengStatus = !this.gameConfig.dengStatus
    },
    animationend_end() {
      if (!this.gameConfig.giftStatus) return

      this.gameConfig = {
        dengStatus: false,
        giftStatus: false,
        startStatus: false,
        giftIndex: 0,
      }
      this.showPop()
    },
    showPop() {
      this.gameAnStart = false
      if (this.playObj.IsWin) {
        this.playObj.Photo = this.img(this.playObj.Photo)
        this.popStatus2 = true
      } else {
        this.popStatus1 = true
      }
    },
    //游戏动画开始
    showAn() {
      if (this.gameConfig.startStatus) return

      this.gameConfig.startStatus = !this.gameConfig.startStatus
      this.gameConfig.giftIndex = parseInt(Math.random() * 4)
    },
  },
}
</script>

<style lang="scss" scoped>
@import '@/assets/scss/an.scss';
img {
  // background: red;
}
.egg-all {
  padding-bottom: 1rem;
  background: #1c0182
    url(https://i1.mallcoo.cn/sp_mall/6dn5r0d4-8eac-41db-bd32-8e50cba4b3d7.png)
    no-repeat;
  background-size: 100% auto;
  .head {
    position: relative;
    width: 100%;
    // min-height: 100vh;
    padding-top: 0.42rem;
    .btn-rule {
      opacity: 0.9;
      // transform: scaleX(-1);
      background-image: linear-gradient(
        138deg,
        #b600f7 1%,
        #642af7 30%,
        #972bff 100%
      );
      box-shadow: 0 0.04rem 0.24rem 0 rgba(50, 13, 225, 0.92);
      border-radius: 0 0.16rem 0.16rem 0;
      width: 1.05rem;
      height: 0.44rem;
      line-height: 0.44rem;
      font-family: PingFangSC-Medium;
      font-size: 0.2rem;
      color: #fdedc4;
      letter-spacing: 0.0182rem;
      text-align: center;
      position: absolute;
      left: 0;
      top: 0.63rem;
    }
    .btn-prize-record {
      opacity: 0.9;
      background-image: linear-gradient(
        138deg,
        #f70085 1%,
        #f72ac8 32%,
        #b02bff 100%
      );
      box-shadow: 0 0.04rem 0.24rem 0 rgba(50, 13, 225, 0.92);
      border-radius: 0.16rem 0 0 0.16rem;
      width: 1.03rem;
      height: 0.44rem;
      line-height: 0.44rem;
      font-family: PingFangSC-Medium;
      font-size: 0.2rem;
      color: #feecca;
      letter-spacing: 0.0182rem;
      text-align: center;
      position: absolute;
      right: 0;
      top: 0.63rem;
    }
  }
  .prize-tab {
    background: #6c48dd;
    border-radius: 0.32rem;
    width: 6.2rem;
    margin: 0 auto;
    overflow: hidden;
    .tab-main {
      // max-height: 11.49rem;
      // overflow: auto;
    }
    .head-tab-btn {
      display: flex;
      justify-content: space-between;
      align-items: center;
      margin-bottom: 0.35rem;
      .tab-btn {
        width: 50%;
        text-align: center;
        height: 0.92rem;
        line-height: 0.92rem;
        font-family: PangMenZhengDao;
        font-size: 0.4rem;
        color: #ffffff;
        letter-spacing: 0;
        background: #6c48dd;
        img {
          width: 1.49rem;
          height: 0.3rem;
        }
        &.active1 {
          background: #4b0bbb;
          border-radius: 0 0 0.32rem 0;
        }
        &.active2 {
          background: #4b0bbb;
          border-radius: 0 0 0 0.32rem;
        }
      }
    }
    .prize-ul {
      padding: 0 0.37rem;
      display: flex;
      justify-content: space-between;
      flex-wrap: wrap;
      .prize-li {
        width: 2.59rem;
        border-radius: 0.28rem;
        overflow: hidden;
        margin-bottom: 0.32rem;
        .top-img {
          width: 2.59rem;
          height: 2.59rem;
          position: relative;
          border-radius: 0.28rem 0.28rem 0 0;
          overflow: hidden;
          .img-over {
            width: 1.16rem;
            height: 0.48rem;
            font-family: PingFangSC-Regular;
            font-size: 0.24rem;
            color: #ffffff;
            letter-spacing: 0;
            text-align: center;
            line-height: 0.24rem;
            padding: 0.12rem 0.21rem;
            opacity: 0.5;
            background: rgba(0, 0, 0, 0.5);
            border-radius: 0.24rem;
            position: absolute;
            left: 50%;
            top: 50%;
            transform: translate(-50%, -50%);
          }
          img {
            width: 100%;
            height: 100%;
            background: #ccc;
          }
        }
        .prize-li-bottom {
          padding: 0.08rem 0.16rem 0.12rem;
          background: #4b0bbb;
          color: #fff;
          .title-f1 {
            font-family: PingFangSC-Regular;
            font-size: 0.24rem;
            color: #ffffff;
            letter-spacing: 0;
            line-height: 0.36rem;
            overflow: hidden;
            text-overflow: ellipsis;
            white-space: nowrap;
          }
          .title-f2 {
            opacity: 0.8;
            font-family: PingFangSC-Regular;
            font-size: 0.22rem;
            color: #ffffff;
            letter-spacing: 0;
            line-height: 0.36rem;
            text-decoration: line-through;
          }
        }
      }
    }
    .prize-record-ul {
      padding: 0 0.24rem;
      .prize-record-li {
        padding: 0.23rem 0;
        border-bottom: 0.01rem solid #7756df;
        // opacity: 0.08;
        display: flex;
        align-items: center;
        &:last-child {
          border: none;
        }
        .left {
          width: 0.8rem;
          height: 0.8rem;
          border-radius: 50%;
          overflow: hidden;
          margin-right: 0.24rem;
          flex: 0 0 auto;
          img {
            width: 100%;
          }
        }
        .right {
          overflow: hidden;
          text-overflow: ellipsis;
          white-space: nowrap;
          .right-title {
            font-family: PingFangSC-Medium;
            font-size: 0.28rem;
            color: #ffffff;
            letter-spacing: 0;
            line-height: 0.42rem;
            overflow: hidden;
            text-overflow: ellipsis;
            white-space: nowrap;
          }
          .right-time {
            opacity: 0.4;
            font-family: PingFangSC-Regular;
            font-size: 0.22rem;
            color: #ffffff;
            letter-spacing: 0;
            line-height: 0.22rem;
            margin-top: 0.08rem;
          }
        }
      }
    }
  }
  .bottom {
    width: 100%;
    height: 0.8rem;
    line-height: 0.8rem;
    padding: 0 0.4rem;
    color: #fff;
    background-image: linear-gradient(134deg, #3023ae 0%, #c86dd7 100%);
    border: 0.02rem solid rgba(255, 99, 99, 0.5);
    font-family: PingFangHK-Regular;
    font-size: 0.28rem;
    color: #ffffff;
    letter-spacing: -0.0048rem;
    position: fixed;
    left: 0;
    bottom: 0;
    .bottom-f1 {
      margin-left: 0.3rem;
    }
  }
  .egg-main {
    margin-top: 3rem;
    overflow: auto;
    min-height: 8.6rem;
    position: relative;
    .head-deng {
      width: 3.45rem;
      height: 0.49rem;
      background: #6dc7ff;
      border: 0.08rem solid rgba(51, 31, 192, 0.49);
      border-radius: 0.38rem;
      border-radius: 0.265rem;
      display: flex;
      align-items: center;
      margin: 0rem auto;
      margin-top: 0.5rem;
      .dot {
        width: 0.21rem;
        height: 0.21rem;
        border-radius: 50%;
        background: #2f8dff;
        margin-left: 0.23rem;
        &.dot-active {
          background: #edf323;
        }
        &.dengAn1 {
          animation: deng1 0.75s linear 6;
        }
        &.dengAn2 {
          animation: deng2 0.75s linear 6;
        }
      }
    }
    .gift-box {
      width: 2.29rem;
      height: 1.2rem;
      display: flex;
      align-items: center;
      justify-content: center;
      position: absolute;
      right: 1.4rem;
      top: 5.8rem;
      opacity: 1;
      overflow: hidden;
      .gift-ball {
        width: 0.88rem;
        height: 0.88rem;
        border-radius: 50%;
        overflow: hidden;
        position: absolute;
        left: 50%;
        top: -0.88rem;
        transform: translateX(-50%);
        opacity: 0;
        transition: top 1.8s ease-in-out;
        .gift-img {
          width: 0.88rem;
          height: 0.88rem;
          background: url(https://i1.mallcoo.cn/sp_mall/69ncrc8d-1840-4e9f-a1ac-ced6ec2e0c44.png);
          background-size: 100%;
          background-position-y: 0rem;
        }
      }
      .gift-box-an {
        top: 0;
        // transform: translate(-50%, -50%);
        opacity: 1;
      }
    }
    .play-btn {
      width: 2rem;
      height: 2rem;
      position: absolute;
      left: 0.8rem;
      top: 5.2rem;
      .play-num {
        font-family: PingFangSC-Medium;
        font-size: 0.2rem;
        color: #4300c5;
        letter-spacing: 0;
        text-align: center;
        width: 1.91rem;
        height: 0.6rem;
        line-height: 0.55rem;
        background: url(https://i1.mallcoo.cn/sp_mall/6bn9ra6a-39f5-4a85-ab93-dcbed156a2ae.png)
          no-repeat;
        background-size: 100%;
        position: absolute;
        left: 50%;
        top: -0.8rem;
        transform: translateX(-50%);
      }
      .play-text {
        width: 0.88rem;
        height: 0.74rem;
        position: absolute;
        left: -0.4rem;
        bottom: 0.2rem;
        animation: play-text 2s infinite;
        img {
          width: 100%;
          height: 100%;
        }
      }
      .play-btn-img {
        width: 2rem;
        height: 2rem;
        transform-origin: center;
        &.active {
          transform: rotate(95deg);
          transition: transform 0.8s ease;
        }
        img {
          width: 100%;
          height: 100%;
        }
      }
    }
  }
}

// 动画
@keyframes deng1 {
  0% {
    background: #2f8dff;
  }
  50% {
    background: #edf323;
  }
  100% {
    background: #2f8dff;
  }
}
@keyframes play-text {
  0% {
    transform: scale(0.8);
  }
  50% {
    transform: scale(1.2);
  }
  100% {
    transform: scale(0.8);
  }
}
@keyframes deng2 {
  0% {
    background: #edf323;
  }
  50% {
    background: #2f8dff;
  }
  100% {
    background: #edf323;
  }
}

.ball-ul {
  width: 5.1rem;
  height: 3.34rem;
  margin: 0rem auto;
  // border: 1px solid #fff;
  position: relative;
  margin-top: 0.26rem;
  .pop-box {
    position: absolute;
    left: 0;
    top: 0;
    width: 100%;
    height: 100%;
    background: url(https://i1.mallcoo.cn/sp_mall/63n2r9ff-3011-4614-a190-c3d6f64b380a.png);
    background-size: 100% 100%;
  }
  .ball-ul-content {
    width: 4rem;
    position: relative;
    height: 2.7rem;
    position: absolute;
    left: 50%;
    bottom: 0rem;
    transform: translateX(-50%);
  }
  .ball-li {
    position: absolute;
    width: 0.88rem !important;
    height: 0.88rem !important;
    border-radius: 50%;
    background: green;
    overflow: hidden;
    background: url(https://i1.mallcoo.cn/sp_mall/69ncrc8d-1840-4e9f-a1ac-ced6ec2e0c44.png);
    background-size: 100% auto;
    background-position-y: 0rem;
    // .ball-img{
    //     width: .88rem!important;
    //     height: .88rem!important;
    //     background: url(https://i1.mallcoo.cn/sp_mall/69ncrc8d-1840-4e9f-a1ac-ced6ec2e0c44.png);
    //     background-size: 100% auto;
    //     background-position-y: 0rem;
    //     background-position-x: 0rem;
    //     // background: red;
    // }
  }
}
.no-data {
  text-align: center;
  color: #fff;
  font-size: 0.25rem;
  padding-top: 1rem;
}
.sui-num {
  font-family: PingFangSC-Regular;
  font-size: 0.28rem;
  color: #444444;
  text-align: center;
  line-height: 0.28rem;
  margin-bottom: 0.8rem;
}
.sui-p {
  width: 2.61rem;
  margin: 0.34rem auto;
  // background: #6C48DD;
  border-radius: 0.288rem;
  overflow: hidden;
  border: 1px solid #6c48dd;
  .img {
    width: 2.61rem;
    height: 2.61rem;
    img {
      width: 100%;
      height: 100%;
    }
  }
  .sui-title {
    font-family: PingFangSC-Regular;
    font-size: 0.24rem;
    color: #ffffff;
    letter-spacing: 0;
    text-align: center;
    line-height: 0.36rem;
    padding: 0.13rem 0;
    text-align: center;
    background: #6c48dd;
  }
}
.sui-text {
  text-align: center;
  font-family: PingFangSC-Semibold;
  font-size: 0.28rem;
  letter-spacing: 0.88px;
  text-align: center;
}
.content-checkbox {
  display: flex;
  justify-content: center;
  align-items: center;
  font-family: PingFangSC-Regular;
  font-size: 0.28rem;
  color: #999999;
  letter-spacing: 0;
  line-height: 0.28rem;
  margin: 0.64rem auto 0 auto;
  .checked {
    width: 0.28rem;
    height: 0.28rem;
    margin-right: 0.08rem;
    img {
      width: 100%;
      height: 100%;
    }
  }
  .checked-none {
    width: 0.28rem;
    height: 0.28rem;
    background: #ffffff;
    border: 0.02rem solid #cccccc;
    border-radius: 50%;
    margin-right: 0.08rem;
  }
}
.rule-content {
  max-height: 5rem;
  overflow: auto;
}
</style>
