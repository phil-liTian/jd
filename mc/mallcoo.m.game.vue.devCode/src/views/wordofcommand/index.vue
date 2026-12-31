<template>
  <div :class="{ loadingAn: !allLoading }" @touchmove.stop.prevent>
    <!-- 页面 -->
    <div
      class="page"
      v-show="allLoading"
      :style="{
        backgroundImage: `url(${img(uiObj.BackGroundImg)})`,
        backgroundColor: uiObj.BackGroundColor,
      }"
    >
      <!-- 轮播中奖记录 -->
      <div class="prize-list-main2">
        <ul class="prize-list-ul" v-if="boxBaseInfo.IsLoop">
          <li
            class="prize-list-li"
            v-for="(item, index) in prizeRecordList"
            :key="index"
            :style="{
              top: `${(index % 3) * 0.8}rem`,
              animationDelay: `${index * 3}s`,
              animationDuration: `${
                ((index + 1) % 21) * 0.9 < 3
                  ? ((index + 1) % 7) * 3
                  : ((index + 1) % 21) * 0.9
              }s`,
            }"
          >
            <div
              :class="{
                'prize-list-d': true,
                'prize-bg': item.PrizeName ? true : false,
              }"
            >
              <div class="prize-list-li-img">
                <img class="prize-photo" :src="img(item.UserPhoto)" alt="" />
              </div>
              <div class="prize-list-li-text prize-color" v-if="item.PrizeName">
                恭喜 {{ parseStringToStar(item.UserName) }} 获得
                {{ item.PrizeName }}
              </div>
              <div class="prize-list-li-text" v-if="!item.PrizeName">
                {{ parseStringToStar(item.UserName) }}参加了活动
              </div>
            </div>
          </li>
        </ul>
      </div>

      <!-- 按钮集合 -->
      <div class="position-list">
        <!-- 活动介绍 -->
        <div
          class="activity-btn"
          :style="{
            top: uiObj.RuleMarginTop * 0.02 + 'rem',
            left: uiObj.RuleMarginRight * 0.02 + 'rem',
          }"
          @click="ruleStatus = true"
        >
          <img :src="img(uiObj.RuleImg, 120, 120, 0, 0, 'png')" alt="" />
        </div>
        <!-- 奖品介绍 -->
        <div
          class="prize-btn"
          :style="{
            top: uiObj.PrizeMarginTop * 0.02 + 'rem',
            left: uiObj.PrizeMarginRight * 0.02 + 'rem',
          }"
          @click="prizeObjStatus = true"
        >
          <img :src="img(uiObj.PrizeImg, 120, 120, 0, 0, 'png')" alt="" />
        </div>
        <!-- 我的中奖 -->
        <div
          class="prizelist-btn"
          @click="gotoDui"
          :style="{
            top: uiObj.WinButtonMarginTop * 0.02 + 'rem',
            right: uiObj.WinButtonMarginRight * 0.02 + 'rem',
          }"
        >
          <img :src="img(uiObj.WinButtonImg, 120, 120, 0, 0, 'png')" alt="" />
        </div>
      </div>

      <!-- 下面的部分 -->
      <div
        class="bottom-main"
        :style="{ marginTop: uiObj.InputMarginTop * 0.02 + 'rem' }"
      >
        <div class="bottom-ipt">
          <input
            v-model="Password"
            :style="{
              backgroundImage: `url(${img(
                uiObj.InputImg,
                480,
                96,
                0,
                0,
                'png'
              )})`,
            }"
            placeholder="请输入口令"
            type="text"
          />
        </div>
        <div
          @click="play"
          v-point="'appstoreklcjhdxqclickcj'"
          :style="{ marginTop: uiObj.StartButtonImgWidth * 0.02 + 'rem' }"
        >
          <img :src="img(uiObj.StartButtonImg, 480, 96, 0, 0, 'png')" alt="" />
        </div>
      </div>
    </div>

    <!-- 规则 -->
    <mc-rule
      msg="知道了"
      title="活动规则"
      :visible.sync="ruleStatus"
      @_click="showRule"
    >
      <div class="rule-main" v-html="boxBaseInfo.Content"></div>
    </mc-rule>
    <!-- 奖品介绍 -->
    <mc-pop
      msg=""
      title="奖品介绍"
      :showImg="true"
      :visible.sync="prizeObjStatus"
      @_click="gotoDui"
      @close="prizeObjStatus = false"
    >
      <div class="detail-prize-main" @touchmove.stop>
        <div
          class="detail-prize"
          v-for="(item, index) in prizeList"
          :key="index"
        >
          <div class="left">
            <img :src="img(item.Photo, 200, 200, 3, 1, 'png')" alt="" />
          </div>
          <div class="right">
            <div class="line-one">
              <div class="line-one-name">{{ item.Name }}</div>
              <div v-if="item.Price" class="line-one-fontcolor">
                ￥{{ item.Price }}
              </div>
            </div>
            <div class="line-two">
              {{ item.PrizeDesc ? item.PrizeDesc : '' }}
            </div>
          </div>
        </div>
      </div>
    </mc-pop>
    <!-- 我的中奖 -->
    <mc-pop
      msg="我的中奖"
      title="恭喜你获得"
      :visible.sync="popStatus2"
      @_click="gotoDui"
      @close="_click"
    >
      <div>
        <div class="sui-p">
          <div class="img">
            <img :src="img(playObj.Photo, 200, 200, 3, 1, 'png')" alt="" />
          </div>
          <div class="sui-title">{{ playObj.PrizeName }}</div>
        </div>
        <div class="sui-text">请到“我的中奖”领取</div>
      </div>
    </mc-pop>
    <mc-pop
      msg="继续游戏"
      title="很遗憾与奖励擦肩而过"
      :visible.sync="popStatus1"
      @_click="_click"
      @close="_click"
    >
      <div>
        <div class="sui-num mt40">别灰心～</div>
      </div>
    </mc-pop>
    <wecompop :lotteryType="11" :details="boxBaseInfo" ref="wecom" />
  </div>
</template>

<script>
import mcRule from '@/components/mc-rule/index.vue'
import mcPop from '@/components/mc-pop/index.vue'
const wx = require('weixin-js-sdk')
import wecompop from '../components/wecompop.vue'
export default {
  data() {
    return {
      showDetail: false,
      imgArr: [
        '/sp_mall/66/wc/c1/cf-9ef4-45d8-9ac9-91e6bd69f739.png', //活动介绍
        '/sp_mall/63/wd/c8/0f-8e61-4a7a-b921-8b831d6a7ba0.png', //奖品介绍
        '/sp_mall/65/w4/c8/f0-35c6-4ca6-bb13-485de380d88b.png', //我的中奖
        '/sp_mall/62/w0/c5/49-ac54-43cd-a8f2-baffc447c2df.png', //立即抽奖
        '/sp_mall/6e/wa/cf/05-a1f1-4436-807c-cdb15d38b275.png', //输入框背景
      ],
      boxBaseInfo: {}, //游戏基础信息
      ruleStatus: false,
      pageUIData: {}, //界面信息
      popStatus: false,
      prizeObjStatus: false, //奖品介绍弹窗状态
      prizeObj: {}, //奖品对象
      isPlayAn: false,
      userInfo: {},
      userAsset: {},
      prizeList: [], //奖品列表
      anLiNum: 0,
      timeStatus: false,
      time: '',
      loadImgStatus: false,
      isFirst: true,
      uiObj: {},
      Password: '',
      prizeRecordList: [],
      popStatus1: false,
      popStatus2: false,
      playObj: {}, //奖品对象
      allLoading: false, //资源全部加载完成
    }
  },
  components: { mcRule, mcPop, wecompop },
  created() {
    this.init()
  },
  mounted() {},
  methods: {
    async init() {
      this.routeObj = this.$route.query
      this.getUiConfig()
      this.getDetail()
      this.getWinUser()
      //判断是否登录
      if (this.routeObj.isLogin && this.routeObj.isLogin == 1) {
        // this.getUserInfo()
        // this.getUserAsset()
      }
      // console.log(my, 'code')
      // ap.getAuthCode ({
      //     appId :  '2021001193696519' ,
      //     scopes : [ 'auth_base' ],
      // },  function ( res ){
      //     ap . alert ( JSON . stringify ( res ));
      // });
    },
    onceMore() {
      this.popStatus = false
      this.exchangePlay()
    },
    // 兑换机会
    exchangePlay() {},
    //去开卡
    gotoOpenCard() {
      //"mallcoo.cn\\/a\\/user\\/\\d*\\/obc",
      let url =
        process.env.VUE_APP_HOST +
        'a/user/' +
        localStorage.getItem('mallId') +
        '/obc?redirectUrl=' +
        encodeURIComponent(window.location.href + '&isShare=share')
      // wx.miniProgram.navigateTo({
      //     url: '/pages/index/index?q=' + url
      // })
      this.gotoMinApp(url)
    },
    exchangeChance() {},
    //开始游戏
    play() {
      this.loading = true
      if (this.Password == '' && this.loading) {
        this.$toast('请输入口令')
        return
      }
      this.$refs['wecom'].checkJoinLimit().then((res) => {
        let obj = this.$route.query
        let data = {
          MallID: obj.mallId,
          LotteryID: obj.id,
          LotteryType: 11,
          Password: this.Password,
        }

        this.$http({
          url: '/api/fun/Lottery/V1/Command/Play',
          data,
        }).then((res) => {
          if (res.m == 1) {
            this.playObj = res.d
            if (this.playObj.PrizeID == 0) {
              this.popStatus1 = true
            } else {
              this.popStatus2 = true
            }
            this.Password = ''
          } else {
            this.$toast(res.e)
          }
          this.loading = false
        })
      })
    },
    //弹幕结束
    prizeListAnEnd() {},
    //动画结束
    animatedEnd() {
      this.popStatus = true
      this.isPlayAn = false
    },
    getUserAsset() {
      let data = {
        MallId: this.routeObj.mallId,
        LotteryID: this.routeObj.id,
        LotteryType: 11,
      }

      this.$http({
        url: '/api/fun/Lottery/V1/User/GetUserAsset',
        data,
      }).then((res) => {
        if (res.m == 1 && res.d) {
          this.userAsset = res.d
        }
      })
    },
    //获取用户的积分
    getUserInfo() {
      let data = {
        MallId: this.$route.query.mallId,
      }

      this.$http({
        url: '/api/user/user/GetUserAndMallCard',
        data,
      }).then((res) => {
        this.userInfo = res.d
        this.userInfo.Bonus = this.toThousands(this.userInfo.Bonus)
      })
    },
    gotoDui() {
      this.gotoMinApp('/lipstickmachine/winninglist/index?LotteryType=11', 2)
    },
    showRule() {
      this.ruleStatus = !this.ruleStatus
    },
    //获取中奖纪录
    getWinUser() {
      let data = {
        MallID: this.routeObj.mallId,
        LotteryType: 11,
        PageIndex: 1,
        LotteryID: this.routeObj.id,
        PageSize: 10,
      }

      this.$http({
        url: '/api/fun/Lottery/V1/Command/GetCarouselRecord',
        data,
      }).then((res) => {
        if (res.m == 1) {
          this.prizeRecordList = JSON.parse(JSON.stringify(res.d))
          // this.prizeList = [{
          //     UserName: '11',
          //     PrizeName: '1'
          // }]
          // this.prizeListAn(res.d.DataList)
        }
      })
    },
    getUiConfig() {
      this.loading = this.$loading()
      let data = {
        MallID: this.routeObj.mallId,
        LotteryID: this.routeObj.id,
        LotteryType: 11,
      }

      this.$http({
        url: '/api/fun/Lottery/V1/Command/GetUIConfig',
        data,
      })
        .then((res) => {
          if (res.d) {
            this.uiObj = res.d
            this.readyImg(this.uiObj)
            // this.loadImgStatus = true
            this.prizeList = res.d.AwardInformationModels
            //  this.loading.hideLoading()
          }
        })
        .catch(() => {
          this.loading.hideLoading()
        })
    },
    //准备图片
    readyImg(obj) {
      Promise.all([
        this.loadImg(obj.BackGroundImg),
        this.loadImg(obj.RuleImg),
        this.loadImg(obj.PrizeImg),
        this.loadImg(obj.WinButtonImg),
        this.loadImg(obj.InputImg),
        this.loadImg(obj.StartButtonImg),
      ])
        .then((res) => {
          this.allLoading = true
          this.loading.hideLoading()
        })
        .catch((res) => {
          this.$toast('资源加载错误')
          this.allLoading = true
          this.loading.hideLoading()
        })
    },
    // 加载图片
    loadImg(url) {
      return new Promise((res, rej) => {
        let img = new Image()
        img.src = this.img(url)
        img.onload = function() {
          res()
        }
        img.onerror = function() {
          rej()
        }
      })
    },
    getDetail() {
      let obj = this.routeObj
      let data = {
        MallId: obj.mallId,
        LotteryID: obj.id,
        LotteryType: 11,
      }

      this.$http({
        url: '/api/fun/Lottery/V1/Command/GetCommandInformation',
        data,
      }).then((res) => {
        if (res && res.d) {
          this.boxBaseInfo = res.d
          // this.updateEndTime(this.boxBaseInfo)
          document.title = res.d.Name
          this.shareData = res.d
          this.shareData.gameName = 'blindboxdetial'
          this.share()
        }
      })
    },
    swPop() {
      this.showDetail = !this.showDetail
    },
    //关闭弹窗
    _click() {
      this.popStatus1 = false
      this.popStatus2 = false
    },
    touchstartEvent(e) {
      // e.preventDefault();
      // e.stopPropagation();
    },
    updateEndTime(obj) {
      if (!obj.ActionTime) {
        this.timeStatus = false
        return
      }

      var date = new Date().getTime()
      let end_time = new Date(obj.ActionTime.replace(/\-/g, '/')).getTime()

      if (end_time < date) {
        this.timeStatus = false
        return
      }

      this.timeStatus = true
      var time = date / 1000
      end_time = end_time / 1000 //计算时间差并换算
      var lag = end_time - time
      var second = Math.floor(lag % 60)
      var minite = Math.floor((lag / 60) % 60)
      var hour = Math.floor((lag / 3600) % 24)
      var day = Math.floor(lag / 3600 / 24) //页面显示

      this.time = day + '天' + hour + '时' + minite + '分' + second + '秒' //定时器

      this.timer = setTimeout(this.updateEndTime, 1000, obj)
    },
  },
}
</script>

<style lang="scss" scoped>
.page {
  width: 100%;
  height: 100vh;
  overflow: hidden;
  background: url('https://i1.mallcoo.cn/sp_mall/66r2m5fb-a8dc-4ba8-b476-5553efd4586a.png');
  background-size: 100% auto;
  background-repeat: no-repeat;
  .prize-list-main {
    background: url('https://i1.mallcoo.cn/sp_mall/61rem865-9bc5-47ab-b101-ae271edf1f5e.png');
    background-size: 100% 100%;
    width: 6.94rem;
    height: 2.3rem;
    margin-top: 0.49rem;
    position: relative;
    .prize-list {
      position: absolute;
      right: 0.38rem;
      bottom: 0.08rem;
      width: 5rem;
      height: 1.68rem;
      overflow: auto;
      ul {
        height: 100%;
        display: flex;
        align-items: center;
        li {
          width: 1.2rem;
          height: 1.2rem;
          flex: 0 0 1.2rem;
          margin-right: 0.24rem;
          img {
            width: 100%;
          }
        }
      }
    }
  }
  .gift-box {
    width: 4.88rem;
    height: 4.96rem;
    margin: 0 auto;
    margin-top: 2.42rem;
    position: relative;
    z-index: 2;
    img {
      width: 100%;
    }
  }
  .gift-box-an {
    animation: shake 1s cubic-bezier(0.3, 0.06, 0.2, 0.9) 2;
  }
  .btn-list1 {
    display: flex;
    position: relative;
    div {
      width: 3rem;
      img {
        width: 100%;
      }
      &:nth-child(2) {
        margin-left: 0.42rem;
      }
    }
    .free {
      width: auto;
      position: absolute;
      right: 2px;
      top: -0.2rem;
      background-image: linear-gradient(135deg, #ff4097 0%, #ff0932 100%);
      border-radius: 0.12rem 0.12rem 0.12rem 0;
      border-radius: 0.12rem 0.12rem 0.12rem 0px;
      padding: 0.05rem 0.1rem;
      color: #fff;
      font-family: PingFangSC-Semibold;
      font-size: 0.2rem;
      color: #ffffff;
      letter-spacing: 0;
      text-align: center;
    }
  }
  .btn-time-label {
    width: 5.08rem;
    height: 0.9rem;
    display: flex;
    align-items: center;
    justify-content: center;
    font-family: PingFangSC-Medium;
    font-size: 0.28rem;
    color: #ffffff;
    letter-spacing: 1.24px;
    text-align: center;
    img {
      width: 0.28rem;
      margin-right: 0.1rem;
    }
    background: rgba(0, 0, 0, 0.49);
    border-radius: 0.45rem;
  }
  .btn-list {
    position: absolute;
    left: 50%;
    bottom: 0.44rem;
    transform: translateX(-50%);
    display: flex;
    align-items: center;
    flex-direction: column;
    .btn-label {
      margin-bottom: 0.36rem;
      width: 2.93rem;
      height: 0.88rem;
      opacity: 0.3;
      background: #000000;
      border-radius: 32px;
      color: #fff;
      display: flex;
      justify-content: center;
      align-items: center;
      flex-direction: column;
      .label-text1 {
        font-family: PingFangSC-Regular;
        font-size: 0.24rem;
        color: #ffffff;
        letter-spacing: 4px;
        line-height: 0.36rem;
      }
      .label-text2 {
        font-family: PingFangSC-Regular;
        font-size: 0.2rem;
        color: #ffffff;
        // letter-spacing: 0.089rem;
        text-align: center;
        .label-s {
          margin-right: 0.1rem;
        }
      }
    }
  }
}
.detail-pop {
  width: 100%;
  height: 100%;
  position: fixed;
  left: 0;
  top: 0;
  z-index: 8;
  .detail-bg {
    background: rgba(0, 0, 0, 0.6);
    width: 100%;
    height: 100%;
    position: absolute;
    left: 0;
    top: 0;
  }
  .detail-content {
    transition: bottom 0.4s ease;
    background: #fff;
    border-radius: 0.32rem 0.32rem 0 0;
    min-height: 300px;
    max-height: 80vh;
    position: absolute;
    left: 0;
    bottom: -100%;
    width: 100%;
    .detail-title {
      font-family: PangMenZhengDao;
      font-size: 0.4rem;
      color: #303133;
      letter-spacing: 0;
      text-align: center;
      padding-top: 0.28rem;
      padding-bottom: 0.2rem;
      position: relative;
    }
    .detail-main {
      padding: 0.28rem;
      max-height: 500px;
      overflow: auto;
    }
    .close {
      width: 30px;
      height: 0.52rem;
      text-align: center;
      line-height: 0.52rem;
      font-size: 0.4rem;
      position: absolute;
      right: 10px;
      bottom: 0;
      img {
        width: 100%;
      }
    }
  }
}
.dui {
  width: 0.48rem;
  height: 1.36rem;
  img {
    width: 100%;
  }
  position: fixed;
  right: 0;
  top: 2.3rem;
  z-index: 5;
}
.rule {
  width: 0.48rem;
  height: 1.2rem;
  img {
    width: 100%;
  }
  position: fixed;
  top: 1rem;
  right: 0;
}
.gift-main {
  position: relative;
  overflow: hidden;
}
.gift-content {
  position: absolute;
  left: 50%;
  width: 100%;
  transform: translateX(-50%);
  bottom: 20%;
}
.gift-bg {
  position: absolute;
  left: 0;
  top: 0.3rem;
  width: 7.5rem;
  animation: bg 7.5s infinite linear;
  img {
    width: 100%;
  }
}
.prize-list-main2 {
  height: 1.71rem;
  // overflow: hidden;
  margin-top: 0.29rem;
  // position: absolute;
  // top: .29rem;
  // left: 0;
  .prize-list-ul {
    transition: 1s all ease;
    height: 100%;
    position: relative;
    z-index: 3;
    .prize-list-li {
      animation: prizeAn 3s linear infinite;
      position: absolute;
      right: 0;
      transform: translateX(100%) translateZ(0);
      backface-visibility: hidden;
      perspective: 1000;
      margin-bottom: 0.12rem;
      .prize-list-d {
        background: rgba(0, 0, 0, 0.4);
        border-radius: 0.265rem;
        padding: 0.11rem 0.21rem;
        display: flex;
        align-items: center;
      }
      .prize-list-li-img {
        width: 0.27rem;
        height: 0.27rem;
        margin-right: 0.11rem;
        img {
          width: 100%;
        }
      }
      .prize-list-li-text {
        font-family: PingFangSC-Medium;
        font-size: 0.2rem;
        color: #ffffff;
        letter-spacing: 0;
        line-height: 0.24rem;
        width: 100%;
        // display: -webkit-box;
        // -webkit-box-orient: vertical;
        // -webkit-line-clamp: 1;
        overflow: hidden;
      }
    }
  }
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
    position: relative;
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
.prize-label {
  background-image: linear-gradient(135deg, #6236ff 0%, #8b6bff 100%);
  border-radius: 0 0 0.14rem 0;
  border-radius: 0px 0px 0.14rem 0px;
  width: 0.8rem;
  height: 0.36rem;
  text-align: center;
  line-height: 0.36rem;
  color: #fff;
  font-family: PingFangSC-Medium;
  font-size: 0.2rem;
  letter-spacing: 0;
  position: absolute;
  left: 0;
  top: 0;
}
.prize-label-active {
  background-image: linear-gradient(
    135deg,
    #ff3bee 0%,
    #6be1ff 99%,
    #ff0000 100%
  );
}
.f-text {
  max-height: 80vh;
  min-height: 300px;
  p {
    img {
      width: 100%;
    }
  }
}
.pop-btn {
  display: flex;
  .btn {
    background-image: linear-gradient(149deg, #ffb2b2 0%, #fdbfcb 100%);
    border-radius: 0.4rem;
    padding: 0.24rem 0.5rem;
    margin: 0.64rem auto;
    margin-bottom: 0;
    text-align: center;
    font-family: PingFangSC-Regular;
    font-size: 0.28rem;
    color: #ffffff;
    letter-spacing: 0;
    text-align: center;
    line-height: 0.32rem;
  }
  .active {
    background-image: linear-gradient(90deg, #f5a623 0%, #ff722b 100%);
  }
}
.rule-main {
  max-height: 54vh;
  overflow: auto;
}

@keyframes bg {
  0% {
    transform: rotate(0deg);
  }

  100% {
    transform: rotate(360deg);
  }
}

@keyframes shake {
  10%,
  90% {
    -webkit-transform: translate3d(-1px, -1px, 0) rotate(5deg);
    transform: translate3d(-1px, -1px, 0) rotate(5deg);
  }

  20%,
  80% {
    -webkit-transform: translate3d(2px, -4px, 0) rotate(-2deg);
    transform: translate3d(2px, -4px, 0) rotate(-2deg);
  }

  30%,
  50%,
  70% {
    -webkit-transform: translate3d(-4px, -1px, 0) rotate(3deg);
    transform: translate3d(-4px, -1px, 0) rotate(3deg);
  }

  40%,
  60% {
    -webkit-transform: translate3d(4px, 2px, 0) rotate(-4deg);
    transform: translate3d(4px, 2px, 0) rotate(-4deg);
  }
}
@keyframes prizeAn {
  0% {
    transform: translateX(100%) translateZ(0);
    opacity: 1;
  }

  100% {
    transform: translateX(-7.5rem) translateZ(0);
    opacity: 0.5;
  }
}
.activity-btn {
  position: absolute;
  width: 1.2rem;
  height: 1.2rem;
  top: 4.32rem;
  left: 0.32rem;
  img {
    width: 100%;
    height: 100%;
  }
}
.prize-btn {
  position: absolute;
  width: 1.2rem;
  height: 1.2rem;
  top: 2.96rem;
  left: 0.32rem;
  img {
    width: 100%;
    height: 100%;
  }
}
.prizelist-btn {
  position: absolute;
  width: 1.2rem;
  height: 1.2rem;
  top: 2.96rem;
  right: 0.32rem;
  img {
    width: 100%;
    height: 100%;
  }
}
.bottom-main {
  margin: 6.5rem auto 0 auto;
  width: 4.8rem;
}
.bottom-ipt {
  width: 100%;
  height: 0.96rem;
  margin-bottom: 0.33rem;
  user-select: text !important;
  input {
    border: none;
    width: 100%;
    height: 100%;
    user-select: none;
    padding: 0 0.46rem;
    color: #ccc;
    font-size: 0.25rem;
    background-size: 100% 100%;
    background-color: transparent;
    user-select: text !important;
    outline: none;
    &:focus-visible {
      outline: none;
    }
    font-weight: 600;
  }
  ::-webkit-input-placeholder {
    /*Webkit browsers*/
    color: #ccc;
    font-size: 0.25rem;
  }
  :-moz-placeholder {
    /*Mozilla Firefox 4 to 8*/
    color: #ccc;
    font-size: 0.25rem;
  }
  ::moz-placeholder {
    /*Mozilla Firefox 19+*/
    color: #ccc;
    font-size: 0.25rem;
  }
  :-ms-input-placeholder {
    /*Internet Explorer 10+*/
    color: #ccc;
    font-size: 0.25rem;
  }
}
.detail-prize-main {
  margin-top: 0.46rem;
  max-height: 6rem;
  overflow: auto;
}
.detail-prize {
  display: flex;
  align-items: center;
  padding-bottom: 0.32rem;
  padding-top: 0.32rem;
  border-bottom: 0.01rem solid #ebebeb;
  overflow: auto;
  &:first-child {
    padding-top: 0;
  }
  &:last-child {
    margin-bottom: 0;
    padding-bottom: 0;
    border-bottom: none;
  }
  .left {
    width: 1.26rem;
    height: 1.26rem;
    margin-right: 0.24rem;
    img {
      width: 100%;
      border-radius: 0.1rem;
    }
  }
  .right {
    flex: 1;
    .line-one {
      font-family: PingFangSC-Medium;
      font-size: 0.28rem;
      color: #606266;
      letter-spacing: 0;
      line-height: 0.36rem;
      margin-bottom: 0.06rem;
      display: flex;
      justify-content: space-between;
      .line-one-fontcolor {
        color: #e6a23c;
      }
    }
    .line-two {
      font-family: PingFangSC-Medium;
      font-size: 0.24rem;
      color: #606266;
      letter-spacing: 0;
      line-height: 0.36rem;
    }
  }
}
.prize-bg {
  background-image: linear-gradient(
    -42deg,
    rgba(254, 236, 215, 0.8) 0%,
    #feecd7 100%
  ) !important;
  background-color: #fff !important;
}
.prize-color {
  color: rgb(225 108 48) !important;
}
.prize-photo {
  border-radius: 50%;
  overflow: hidden;
}
.loadingAn {
  // background: #f0f0f7;
  // animation: load 1.2s ease-in-out infinite;
  // height: 100vh;
}
@keyframes load {
  // 50% {
  //     opacity: 0.6;
  // }
}
</style>
