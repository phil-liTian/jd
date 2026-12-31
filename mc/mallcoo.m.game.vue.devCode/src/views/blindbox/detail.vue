<template>
  <div>
    <!-- 页面 -->
    <div
      class="page"
      :style="{ backgroundImage: `url(${img(pageUIData.BackGroundImg)})` }"
      v-show="loadImgStatus"
    >
      <!-- 奖品列表 -->
      <div
        class="prize-list-main"
        :style="{
          marginTop: `${pageUIData.HeadStyleMarginTop * 0.02}rem`,
          backgroundImage: `url(${img(
            pageUIData.HeadStyleImg,
            694,
            230,
            3,
            1,
            'png'
          )})`,
        }"
      >
        <div class="prize-list">
          <ul>
            <li v-for="item in pageUIData.PrizeStyleList" :key="item.ID">
              <img :src="img(item.Photo)" alt="" />
            </li>
          </ul>
        </div>
      </div>
      <!-- 轮播中奖记录 -->
      <div class="prize-list-main2">
        <ul class="prize-list-ul" v-if="boxBaseInfo.IsEnableWinCarousel">
          <li
            class="prize-list-li"
            v-for="(item, index) in prizeList"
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
            <div class="prize-list-d">
              <div class="prize-list-li-img">
                <img
                  src="https://i1.mallcoo.cn/sp_mall/6bmdr2db-43de-4633-8db2-370c4412ca52.png"
                  alt=""
                />
              </div>
              <div class="prize-list-li-text">
                恭喜 {{ parseStringToStar(item.UserName) }} 获得
                {{ item.PrizeName }}
              </div>
            </div>
          </li>
        </ul>
      </div>

      <!-- 奖品礼盒 -->
      <div
        class="gift-content"
        :style="{ bottom: `${pageUIData.PrizeAreaImgMarginTop * 0.02}rem` }"
      >
        <div class="gift-main">
          <div class="gift-bg">
            <img
              src="https://i1.mallcoo.cn/sp_mall/6ar9mc54-2c8c-4ad9-88d6-585a85331627.png"
              alt=""
            />
          </div>
          <div
            @animationend="animatedEnd"
            :class="{ 'gift-box': true, 'gift-box-an': isPlayAn }"
          >
            <img
              :src="img(pageUIData.PrizeAreaImg, 488, 497, 3, 1, 'png')"
              alt=""
            />
          </div>
        </div>
      </div>

      <!-- 按钮集合 -->
      <div class="btn-list">
        <div class="btn-label" @click="swPop">
          <div class="label-text1">查看商品详情></div>
          <div class="label-text2">
            <span class="label-s"
              >{{ boxBaseInfo.Bonus }}{{ $store.state.jifenText }}/盒</span
            >
            <span v-if="boxBaseInfo.Price"
              >市场价<span style="text-decoration: line-through;"
                >￥{{ boxBaseInfo.Price }}</span
              ></span
            >
          </div>
        </div>
        <div
          class="btn-list1"
          v-if="!timeStatus"
          @click="exchangePlay"
          v-point="'appstoremhhdxqclickch'"
        >
          <!-- <div><img src="https://i1.mallcoo.cn/sp_mall/61rdmd74-ade4-4315-89b7-0dc21ba423db.png" alt=""></div> -->
          <div>
            <img
              :src="img(pageUIData.StartButtonImg, 300, 82, 3, 1, 'png')"
              alt=""
            />
          </div>
          <div
            class="free"
            v-if="
              $route.query.isLogin &&
                $route.query.isLogin == 1 &&
                userAsset.LotteryChance > 0 &&
                isFirst
            "
          >
            免费{{ userAsset.LotteryChance }}次
          </div>
        </div>
        <div class="btn-time-label" v-if="timeStatus">
          <img
            src="https://i1.mallcoo.cn/sp_mall/6fremb29-df0b-4f38-a1fc-f4c2f3550877.png"
            alt=""
          />{{ time }}后开始
        </div>
      </div>
    </div>
    <!-- 商品详情弹窗 -->
    <div class="detail-pop" v-show="showDetail">
      <div class="detail-bg" @click="swPop"></div>
      <div
        class="detail-content"
        :style="{ bottom: showDetail ? '0%' : '-100%' }"
      >
        <div class="detail-title">
          <div>商品详情</div>
          <div class="close" @click="swPop">
            <img
              src="https://i1.mallcoo.cn/sp_mall/6cral955-364c-441b-bc02-9c747ebe9dd1.png"
              alt=""
            />
          </div>
        </div>
        <div class="detail-main">
          <div class="f-text" v-html="boxBaseInfo.PrizeContent"></div>
        </div>
      </div>
    </div>
    <!-- 我的兑奖按钮 -->
    <div
      class="dui"
      v-show="loadImgStatus"
      @click="gotoDui"
      v-if="$route.query.isLogin && $route.query.isLogin == 1"
      :style="{ top: `${pageUIData.WinButtonMarginTop * 0.02}rem` }"
    >
      <img :src="img(pageUIData.WinButtonImg, 48, 136, 3, 1, 'png')" alt="" />
    </div>
    <!-- 规则按钮 -->
    <div
      class="rule"
      v-show="loadImgStatus"
      @click="showRule"
      :style="{ top: `${pageUIData.RuleMarginTop * 0.02}rem` }"
    >
      <img :src="img(pageUIData.RuleImg, 48, 60, 3, 1, 'png')" alt="" />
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
    <!-- 我的中奖 -->
    <mc-pop
      msg=""
      title="恭喜你获得"
      :visible.sync="popStatus"
      @_click="gotoDui"
      @close="popStatus = false"
    >
      <div>
        <div class="sui-p">
          <div class="img">
            <img :src="img(prizeObj.Photo, 200, 200, 3, 1, 'png')" alt="" />
            <div
              :class="{
                'prize-label': true,
                'prize-label-active': prizeObj.PrizeCategory == 1,
              }"
            >
              {{ prizeObj.PrizeCategory == 1 ? '普通款' : '隐藏款' }}
            </div>
          </div>
          <div class="sui-title">{{ prizeObj.PrizeName }}</div>
        </div>
        <div class="sui-text">请到“我的兑换”领取</div>
        <div class="pop-btn">
          <div class="btn" @click="gotoDui">我的兑换</div>
          <div
            class="btn active"
            @click="onceMore"
            v-point="'appstoremhhdxqclickzlyg'"
          >
            再来一个
          </div>
        </div>
      </div>
    </mc-pop>
    <wecompop :lotteryType="6" :details="boxBaseInfo" ref="wecom" />
  </div>
</template>

<script>
import mcRule from '@/components/mc-rule/index.vue'
import mcPop from '@/components/mc-pop/index.vue'
import wecompop from '../components/wecompop.vue'
import jsCookie from 'js-cookie'
const wx = require('weixin-js-sdk')

export default {
  data() {
    return {
      showDetail: false,
      boxBaseInfo: {}, //游戏基础信息
      ruleStatus: false,
      pageUIData: {}, //界面信息
      popStatus: false,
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
      isLogin: false,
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
      this.getWinUser()
      await this.getDetail()
      //判断是否登录
      if (
        (this.routeObj.isLogin && this.routeObj.isLogin == 1) ||
        jsCookie.get('_token')
      ) {
        this.isLogin = true
        this.getUserInfo()
        if (this.boxBaseInfo.IsEffective) {
          this.getUserAsset()
        }
      }
    },
    onceMore() {
      this.popStatus = false
      this.exchangePlay()
      this.$mcv.trackEvent({
        name: 'appstoremhhdxqclickzlyg',
        $self: this,
        str_rid: this.$route.query.id,
      })
    },
    // 兑换机会
    exchangePlay() {
      if (!this.boxBaseInfo.IsEffective) {
        this.$toast(this.boxBaseInfo.Tips)
        return
      }
      this.$refs['wecom'].checkJoinLimit().then((res) => {
        if (this.loadingStatus || this.isPlayAn) return
        this.loadingStatus = true
        let obj = this.userAsset

        if (!this.isLogin) {
          //未登录
          this.gotoLogin()
          return
        }
        if (obj.LotteryChance == undefined) {
          this.getUserAsset()
          return
        }
        if (!obj.IsNoCardTips && obj.LotteryChance != 0) {
          this.play()
        } else if (obj.IsNoCardTips) {
          this.$confirm({
            title: `您还不是本商场会员，请尽快成为线上会员，参与更多活动`,
            textContent: '',
            successText: `开通会员卡`,
            cancelText: '再想想',
          })
            .then(() => {
              this.gotoOpenCard()
            })
            .catch((err) => {
              this.loadingStatus = false
            })
        } else {
          if (this.boxBaseInfo.Bonus == 0) {
            this.loadingStatus = false
            this.exchangeChance()
            return
          }
          this.$confirm({
            title: `参与本次抽盒需要消耗`,
            textContent: `${this.boxBaseInfo.Bonus}${this.$store.state.jifenText}`,
            successText: `确认兑换`,
            cancelText: '再想想',
            decText: this.boxBaseInfo.IsOpenCustomizeTips
              ? this.boxBaseInfo.CustomizeTips
              : '',
          })
            .then(() => {
              this.loadingStatus = false
              this.exchangeChance()
            })
            .catch((err) => {
              this.loadingStatus = false
            })
        }
      })
    },
    //去开卡
    gotoOpenCard() {
      let url =
        process.env.VUE_APP_HOST +
        'a/user/' +
        localStorage.getItem('mallId') +
        '/obc?redirectUrl=' +
        encodeURIComponent(window.location.href + '&isShare=share')
      this.gotoMinApp(url)
    },
    exchangeChance() {
      if (!this.boxBaseInfo.IsEffective) {
        this.$toast(this.boxBaseInfo.Tips)
        return
      }
      if (this.loadingStatus || this.isPlayAn) return
      this.loadingStatus = true
      this.isFirst = false
      this.routeObj = this.$route.query
      this.$mcv.trackEvent({ name: 'appstoremhhdxqclickqrdh', $self: this })
      let data = {
        MallID: this.routeObj.mallId,
        LotteryID: this.routeObj.id,
        LotteryType: 6,
        Count: 1,
        IsLockStock: 1,
      }

      this.$http({
        url: '/api/fun/Lottery/V1/Common/ExchangeChance',
        data,
      })
        .then((res) => {
          if (res.m == 1) {
            this.getUserInfo()
            this.play()
          } else {
            this.loadingStatus = false
            this.$toast(res.e)
            this.loadingStatus = false
          }
        })
        .catch((err) => {
          this.loadingStatus = false
        })
    },
    //开始游戏
    play() {
      let obj = this.$route.query
      let data = {
        MallID: obj.mallId,
        LotteryID: obj.id,
        IsLockStock: 1,
      }

      this.$http({
        url: '/api/fun/Lottery/V1/XBox/Play',
        data,
      })
        .then((res) => {
          this.loadingStatus = false
          if (res.m == 1) {
            this.isPlayAn = true
            this.prizeObj = res.d
          } else {
            this.$toast(res.e)
          }
          this.getUserAsset()
        })
        .catch((err) => {
          this.loadingStatus = false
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
        LotteryType: 6,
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
      this.gotoMinApp('/lipstickmachine/winninglist/index?LotteryType=6', 2)
    },
    showRule() {
      this.ruleStatus = !this.ruleStatus
    },
    //获取中奖纪录
    getWinUser() {
      let data = {
        MallID: this.routeObj.mallId,
        LotteryType: 6,
        PageIndex: 1,
        LotteryID: this.routeObj.id,
        PageSize: 10,
      }

      this.$http({
        url: '/api/fun/Lottery/V1/Record/GetWinUser',
        data,
      }).then((res) => {
        if (res.m == 1) {
          this.prizeList = JSON.parse(JSON.stringify(res.d.DataList))
          // this.prizeListAn(res.d.DataList)
        }
      })
    },
    getUiConfig() {
      this.loading = this.$loading()
      let obj = this.routeObj
      let data = {
        MallID: obj.mallId,
        LotteryID: obj.id,
        LotteryType: 6,
      }

      this.$http({
        url: '/api/fun/Lottery/V1/XBox/GetXBoxUIConfig',
        data,
      }).then((res) => {
        if (res && res.d) {
          this.pageUIData = res.d
          this.readyImg(this.pageUIData)
        }
      })
    },
    //准备图片
    readyImg(obj) {
      Promise.all([
        this.loadImg(obj.BackGroundImg),
        this.loadImg(obj.HeadStyleImg),
        this.loadImg(obj.PrizeAreaImg),
        this.loadImg(obj.StartButtonImg),
      ])
        .then((res) => {
          this.loadImgStatus = true
          this.loading.hideLoading()
        })
        .catch((res) => {
          this.$toast('资源加载错误')
          this.loadImgStatus = true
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
      return new Promise((resolve, reject) => {
        let obj = this.routeObj
        let data = {
          MallId: obj.mallId,
          LotteryID: obj.id,
          LotteryType: 6,
        }

        this.$http({
          url: '/api/fun/Lottery/V1/XBox/GetXBoxBasicInformation',
          data,
        }).then((res) => {
          if (res && res.d) {
            this.boxBaseInfo = res.d
            this.updateEndTime(this.boxBaseInfo)
            document.title = res.d.Name
            this.shareData = res.d
            this.shareData.gameName = 'blindboxdetial'
            this.share()
          }
          resolve()
        })
      })
    },
    swPop() {
      this.showDetail = !this.showDetail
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
  background-size: 100% 100%;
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
  .prize-list-ul {
    transition: 1s all ease;
    height: 100%;
    position: relative;
    z-index: 3;
    .prize-list-li {
      animation: prizeAn 3s linear infinite;
      position: absolute;
      right: 0;
      transform: translateX(100%);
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
</style>
