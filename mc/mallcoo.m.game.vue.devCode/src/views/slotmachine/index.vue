<template>
  <div class="wheel-main">
    <div class="wheel-content" :style="{
      backgroundImage: `url(${img(uiObj.BackGroundImg)})`,
      backgroundColor: `${uiObj.BackGroundColor}`,
    }" v-show="loadImgStatus">
      <!-- <div>{{$store.state.jifenText}}</div> -->
      <!-- 转盘 -->
      <!-- <div @click="changeStore">{{$store.state.jifenText}}{{$store.state.modulesA.test}}</div> -->
      <div class="wheel" :style="{ paddingTop: uiObj.PrizeAreaImgMarginTop * 0.02 + 'rem' }">
        <div class="shake-main" :style="{ width: `${uiObj.PrizeAreaImgWidth * 0.01}rem` }">
          <img class="machine-main" :src="img(
            uiObj.PrizeAreaImg ? uiObj.PrizeAreaImg : '',
            750,
            810,
            0,
            0,
            'png'
          )
            " alt="" />
          <ul class="prize-list-ul" v-if="prizeShowList.length > 0" :style="{
            top: uiObj.StartButtonImgMarginTop * 0.02 + 'rem',
            padding: uiObj.StartButtonImgPad * 0.02 + 'rem',
            width: `${uiObj.PrizeAreaImgWidth * 0.01}rem`
          }">
            <li>
              <img :src="img(
                uiObj.StartButtonImg ? uiObj.StartButtonImg : '',
                750,
                750,
                0,
                0,
                'png'
              )
                " alt="" />
              <div :class="{ 'prize-main': true, animate1: anStatus }" :style="{
                transform: `translateX(-50%) translateY(${top1}) translateZ(0)`,
              }">
                <div v-for="(item, index) in prizeShowList" :key="index">
                  <img :src="img(item.Photo, 375, 375, 0, 0, 'png')" alt="" />
                </div>
              </div>
            </li>
            <li>
              <img :src="img(
                uiObj.StartButtonImg ? uiObj.StartButtonImg : '',
                750,
                750,
                0,
                0,
                'png'
              )
                " alt="" />
              <div :class="{ 'prize-main': true, animate2: anStatus }" :style="{
                transform: `translateX(-50%) translateY(${top2}) translateZ(0)`,
              }">
                <div v-for="(item, index) in prizeShowList" :key="index">
                  <img :src="img(item.Photo, 375, 375, 0, 0, 'png')" alt="" />
                </div>
              </div>
            </li>
            <li>
              <img :src="img(
                uiObj.StartButtonImg ? uiObj.StartButtonImg : '',
                750,
                750,
                0,
                0,
                'png'
              )
                " alt="" />
              <div :class="{ 'prize-main': true, animate3: anStatus }" :style="{
                transform: `translateX(-50%) translateY(${top3}) translateZ(0)`,
              }" @transitionend="transitionEnd">
                <div v-for="(item, index) in prizeShowList" :key="index">
                  <img :src="img(item.Photo, 375, 375, 0, 0, 'png')" alt="" />
                </div>
              </div>
            </li>
          </ul>
          <div class="play-btn" @click="playBtnClick" :style="{
            top: uiObj.PlayButtonImgTop * 0.02 + 'rem',
            width: uiObj.PlayButtonImgWidth * 0.02 + 'rem',
            height: uiObj.PlayButtonImgHeight * 0.02 + 'rem',
          }">
            <img :src="img(uiObj.PlayButtonImg, 750, 750, 0, 0, 'png')" alt="" />
          </div>
        </div>
        <!-- 轮播中奖记录 -->
        <div class="prize-list-main" v-if="isLogin && detailsObj.IsLoop">
          <ul class="prize-list-ul" :style="prizeStyle">
            <li class="prize-list-li" v-for="(item, index) in winUserList" :key="index">
              <div class="prize-list-d">
                <div class="prize-list-li-img">
                  <img src="https://i1.mallcoo.cn/sp_mall/6bmdr2db-43de-4633-8db2-370c4412ca52.png" alt="" />
                </div>
                <div class="prize-list-li-text">
                  恭喜 {{ parseStringToStar(item.UserName) }} 获得
                  {{ item.PrizeName }}
                </div>
              </div>
            </li>
            <li class="prize-list-li" v-for="(item, index) in winUserList" :key="(index + 1) * 100">
              <div class="prize-list-d">
                <div class="prize-list-li-img">
                  <img src="https://i1.mallcoo.cn/sp_mall/6bmdr2db-43de-4633-8db2-370c4412ca52.png" alt="" />
                </div>
                <div class="prize-list-li-text">
                  恭喜 {{ parseStringToStar(item.UserName) }} 获得
                  {{ item.PrizeName }}
                </div>
              </div>
            </li>
          </ul>
        </div>
      </div>
      <!-- <div class="wheel-tips" :style="{marginTop: uiObj.StartButtonImg ? '' : '30px'}">
                <div class="tips-top" v-if="isLogin">
                    <div class="doit"></div>
                    <div class="text" :style="{fontSize: uiObj.ChanceFontStyle.StandardFontSize * 0.02 + 'rem', color: uiObj.ChanceFontStyle.StandardFontColor}">今日还有 <span :style="{fontSize: uiObj.ChanceFontStyle.NumberFontSize * 0.02 + 'rem', color: uiObj.ChanceFontStyle.NumberFontColor}">{{userAsset.LotteryChance}}</span> 次抽奖机会</div>
                </div>
                <div class="tips-bottom" v-if="detailsObj.IsShowJoinCount" :style="{fontSize: uiObj.JoinFontStyle.StandardFontSize * 0.02 + 'rem', color: uiObj.JoinFontStyle.StandardFontColor}">已有<span :style="{fontSize: uiObj.JoinFontStyle.NumberFontSize * 0.02 + 'rem', color: uiObj.JoinFontStyle.NumberFontColor}">{{detailsObj.JoinCount}}</span>人参与</div>
          </div> -->
      <div class="wheel-tips" :style="{ marginTop: uiObj.StartButtonImg ? '' : '30px' }">
        <div class="tips-top" v-if="isLogin && detailsObj.IsEffective">
          <div class="text" :style="{
            fontSize: uiObj.ChanceFontStyle.StandardFontSize * 0.02 + 'rem',
            color: uiObj.ChanceFontStyle.StandardFontColor,
          }">
            <div class="doit"></div>
            今日还有
            <span :style="{
              fontSize: uiObj.ChanceFontStyle.NumberFontSize * 0.02 + 'rem',
              color: uiObj.ChanceFontStyle.NumberFontColor,
            }">{{ userAsset.LotteryChance }}</span>
            次抽奖机会
          </div>
          <div class="tips-bottom" v-if="detailsObj.IsShowJoinCount" :style="{
            fontSize: uiObj.ChanceFontStyle.StandardFontSize * 0.02 + 'rem',
            color: uiObj.ChanceFontStyle.StandardFontColor,
          }">
            已有<span :style="{
              fontSize: uiObj.ChanceFontStyle.NumberFontSize * 0.02 + 'rem',
              color: uiObj.ChanceFontStyle.NumberFontColor,
            }">{{ detailsObj.JoinCount }}</span>人参与
          </div>
        </div>
      </div>

      <!-- 奖品内容 -->
      <div class="wheel-detail-main">
        <div class="detail-btn-list">
          <div class="btn" @click="changeStatus(1)">
            活动奖品
            <div class="line" v-if="detailSelect == 1"></div>
          </div>
          <div class="btn" @click="changeStatus(2)">
            规则说明
            <div class="line" v-if="detailSelect == 2"></div>
          </div>
        </div>
        <div class="detail-bottom">
          <!-- 奖品列表 -->
          <div class="detail-prize-main" v-show="detailSelect == 1">
            <div class="detail-prize" v-for="(item, index) in prizeList" :key="index">
              <div class="left">
                <img :src="img(item.Photo, 200, 200, 3, 1, 'png')" alt="" />
              </div>
              <div class="right">
                <div class="line-one">
                  <div class="line-one-name">{{ item.Name }}</div>
                  <div v-if="item.Price">￥{{ item.Price }}</div>
                </div>
                <div class="line-two">
                  {{ item.PrizeDesc ? item.PrizeDesc : '' }}
                </div>
              </div>
            </div>
          </div>
          <!-- 规则说明 -->
          <div v-show="detailSelect == 2">
            <div v-html="detailsObj.Content"></div>
          </div>
        </div>
      </div>
    </div>
    <!-- 中奖记录 -->
    <div class="wheel-prize-btn" v-if="isLogin && loadImgStatus" @click="goToPrize"
      :style="{ top: uiObj.WinButtonMarginTop * 0.02 + 'rem' }">
      <img :src="img(uiObj.WinButtonImg, 100, 100, 3, 1, 'png')" alt="" />
    </div>
    <mc-pop msg="我的中奖" title="恭喜你获得" :visible.sync="popStatus2" @_click="goToPrize" @close="_click">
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
    <mc-pop msg="继续游戏" title="很遗憾与奖励擦肩而过" :visible.sync="popStatus1" @_click="_click" @close="_click">
      <div>
        <div class="sui-num mt40">别灰心～</div>
      </div>
    </mc-pop>
    <mc-pop msg="确认兑换" :title="`本次兑换需要${this.userAsset.Bonus * exchangeCount}${this.$store.state.jifenText
      }`
      " :visible.sync="popStatus3" @_click="exchangeChance" @close="_click">
      <div class="exchange-num">
        <div class="exchange-main">
          <div @click="changeCount(1)">-</div>
          <div>{{ exchangeCount }}</div>
          <div @click="changeCount(2)" v-point="'appstoregunhdxqclickduoexchangezj'">
            +
          </div>
        </div>
      </div>
      <div class="exchange-text">
        您当前拥有{{ this.userInfo.Bonus }}{{ this.$store.state.jifenText }}
      </div>
    </mc-pop>
    <!-- <div id="show" style="width:100%; height: 200px; background: red;">show</div> -->

    <!-- 骨架图 -->
    <div class="gu-main">
      <div class="gu-banner"></div>
      <div class="gu-lun"></div>
    </div>

    <!-- 分享指示图 -->
    <div class="share-main" v-if="shareStatus">
      <div class="share-bg"></div>
      <div class="share-content" @click="hideShareStatus">
        <div class="share-img">
          <img src="https://i1.mallcoo.cn/sp_mall/68p0xad8-b663-409b-bbf3-2b94025efa65.png" alt="" />
        </div>
        <div class="share-text">
          点击右上角“⋯” , 分享给好友<br />让您的好友一起来玩吧~~
        </div>
      </div>
    </div>
    <wecompop :lotteryType="9" :details="detailsObj" ref="wecom" />
  </div>
</template>

<script>
// @ is an alias to /src
import mcPop from '@/components/mc-pop/index.vue'
import wecompop from '../components/wecompop.vue'
import jsCookie from 'js-cookie'
import { isMiniProgram } from '@/utils/index.js'
const wx = require('weixin-js-sdk')
let max = 5000 //晃动最大值，阈值
let x,
  y,
  z,
  lastX,
  lastY,
  lastZ = 0 //初始化x,y,z轴的加速度
let lastTime, currentTime
lastTime = new Date().getTime()

export default {
  name: 'slotmachine',
  data () {
    return {
      detailSelect: 1,
      loadImgStatus: false,
      mainStyle: 'transform: rotate(0deg)',
      arr: [],
      status: false,
      uiObj: {
        JoinFontStyle: {
          NumberFontColor: '#ffffff',
          NumberFontSize: 10,
          StandardFontColor: '#ffffff',
          StandardFontSize: 10,
        },
        ChanceFontStyle: {
          NumberFontColor: '#FFFFFF',
          NumberFontSize: 12,
          StandardFontColor: '#FFFFFF',
          StandardFontSize: 12,
        },
      }, //ui对象
      prizeList: [], //奖品列表
      detailsObj: {},
      userInfo: {}, //个人信息
      userAsset: {
        Bonus: 0,
      }, //用户资产
      popStatus2: false,
      playObj: {}, //中奖对象
      popStatus1: false,
      popStatus3: false,
      lineStyle: '', //切割线的样式
      shareStatus: false,
      rnNum: 0,
      prizeStyle: '',
      winUserList: [],
      exchangeCount: 1,
      isLogin: false,
      jifen: '',
      playLoading: false,
      i: 0,
      top1: 0,
      top2: 0,
      top3: 0,
      anStatus: false,
      prizeShowList: [],
    }
  },
  computed: {},
  watch: {},
  components: {
    mcPop,
    wecompop,
  },
  created () {
    this.routeObj = this.$route.query
    var that = this
    this.loading = this.$loading()
    that.init()
    that.getWinUser()
  },
  mounted () {
    this.isShareMethods()
  },
  destroyed () {
    clearInterval(this.timer)
  },
  methods: {
    //改变
    changeCount (status) {
      if (status == 1 && this.exchangeCount > 1) {
        this.exchangeCount--
      } else if (status == 2) {
        this.exchangeCount++
      }
    },
    //获取中奖用户
    getWinUser () {
      let data = {
        MallID: this.routeObj.mallId,
        LotteryType: 9,
        PageIndex: 1,
        LotteryID: this.routeObj.id,
        PageSize: 10,
      }

      this.$http({
        url: '/api/fun/Lottery/V1/Record/GetWinUser',
        data,
      }).then((res) => {
        if (res.m == 1) {
          this.winUserList = JSON.parse(JSON.stringify(res.d.DataList))
          this.prizeListAn(res.d.DataList)
        }
      })
    },
    prizeListAn (arr) {
      if (arr.length < 3) return

      clearInterval(this.timer)

      let num = 0
      let that = this

      this.timer = setInterval(function () {
        num++
        if (num < arr.length + 1) {
          that.prizeStyle = `transform: translateY(-${num *
            0.61}rem);transition: 1s all ease;`
        } else {
          num = 0
          that.prizeStyle = `transform: translateY(0rem);transition: 0s all ease;`
        }
      }, 2000)
    },
    hideShareStatus () {
      this.shareStatus = false
    },
    //判断是否是分享
    isShareMethods () {
      if (this.routeObj.isShare == 'share' && this.routeObj.uid) {
        let data = {
          MallID: this.routeObj.mallId,
          LotteryID: this.routeObj.id,
          LotteryType: 9,
          ShareUserID: this.routeObj.uid,
          UserID: this.getUid(),
        }
        //   console.log(data)
        this.$http({
          url: '/api/fun/Lottery/V1/Common/CheckShareLottery',
          data,
        }).then((res) => {
          if (res.m != 1) {
            //   this.$alert(res.e)
          }
        })
      }
    },
    goToPrize () {
      this.gotoMinApp('/lipstickmachine/winninglist/index?LotteryType=9', 2)
      // this.gotoMinApp(`http://mallcoo.cn/a/lipstickmachine/${this.routeObj.mallId}/winninglist/index?LotteryType=9`, 1)
    },
    _click () {
      this.$mcv.trackEvent({ name: 'appstoregunhdxqclickjxyx', $self: this })
      this.popStatus1 = false
      this.popStatus2 = false
      this.popStatus3 = false
      this.exchangeCount = 1
      this.playObj = {}
    },
    async init () {
      this.getUIConfig()
      await this.getDetails()
      if (
        this.routeObj.isLogin == 1 ||
        !this.routeObj.isLogin ||
        (isMiniProgram() != 1 && jsCookie.get('_token'))
      ) {
        this.isLogin = true
        this.getUserInfo()
        if (this.detailsObj.IsEffective) {
          this.getUserAsset()
        }
      } else {
        this.isLogin = false
      }
    },
    //点击开始按钮
    playBtnClick (type) {
      if (!this.detailsObj.IsEffective) {
        this.$toast(this.detailsObj.Tips)
        return
      }
      if (this.playLoading) return

      this.playLoading = true
      let obj = this.userAsset
      //去跳登录
      if (!this.isLogin) {
        this.gotoLogin()
        return
      }
      this.$refs['wecom']
        .checkJoinLimit()
        .then((res) => {
          if (obj.LotteryChance == undefined) {
            this.getUserAsset()
            return
          }
          if (obj.LotteryChance > 0 || !this.isLogin) {
            //直接开始
            this.playGame()
          } else {
            if (obj.IsEnableExchangeBonus && obj.IsEnableExchangeShare) {
              //弹出弹窗
              this.$confirm({
                title: `机会用完啦，还想继续抽奖怎么办？通过分享或${this.$store.state.jifenText}兑换来获取更多抽奖机会吧！`,
                textContent: '',
                successText: `${this.$store.state.jifenText}`,
                cancelText: '分享好友',
              })
                .then(() => {
                  if (obj.IsNoCardTips) {
                    this.$confirm({
                      title: this.detailsObj.NotMemberTips,
                      textContent: '',
                      successText: `开通会员卡`,
                      cancelText: '再想想',
                    })
                      .then(() => {
                        this.gotoOpenCard()
                      })
                      .catch(() => {
                        // this.reClick()
                      })
                  } else if (obj.IsEnableExchangeMulti) {
                    this.popStatus3 = true
                  } else {
                    this.$confirm({
                      title: `参与本次抽奖需要消耗`,
                      textContent: `${obj.Bonus}${this.$store.state.jifenText}`,
                      successText: `确认兑换`,
                      cancelText: '取消',
                    })
                      .then(() => {
                        this.exchangeChance()
                        this.$mcv.trackEvent({
                          name: 'appstoregunhdxqclickjhbzjfdh',
                          $self: this,
                        })
                      })
                      .catch(() => {
                        // this.reClick()
                      })
                  }
                })
                .catch((err) => {
                  if (err) {
                    // 调用分享接口
                    this.shareLottery()
                    this.$mcv.trackEvent({
                      name: 'appstoregunhdxqclickjhbzfxhy',
                      $self: this,
                    })
                    // this.reClick()
                  } else {
                    // this.reClick()
                    this.$mcv.trackEvent({
                      name: 'appstoregunhdxqclickjhbzgb',
                      $self: this,
                    })
                  }
                })
            } else if (obj.IsEnableExchangeBonus) {
              if (obj.IsNoCardTips) {
                this.$confirm({
                  title: this.detailsObj.NotMemberTips,
                  textContent: '',
                  successText: `开通会员卡`,
                  cancelText: '再想想',
                })
              } else if (obj.IsEnableExchangeMulti) {
                this.popStatus3 = true
              } else {
                this.$confirm({
                  title: `参与本次抽奖需要消耗`,
                  textContent: `${obj.Bonus}${this.$store.state.jifenText}`,
                  successText: `确认兑换`,
                  cancelText: '取消',
                })
                  .then(() => {
                    this.exchangeChance()
                    this.$mcv.trackEvent({
                      name: 'appstoregunhdxqclickjhbzjfdh',
                      $self: this,
                    })
                  })
                  .catch(() => {
                    // this.reClick()
                  })
              }
            } else if (obj.IsEnableExchangeShare) {
              //弹出弹窗
              this.$alert(
                `机会用完啦，还想继续抽奖怎么办？通过分享来获取更多抽奖机会吧！`,
                '分享兑换'
              ).then(() => {
                this.shareLottery()
                // this.reClick()
              })
            } else {
              //弹出弹窗
              this.$toast(this.detailsObj.NoChanceTips)
              // this.reClick()
            }
            this.playLoading = false
          }
        })
        .catch(() => {
          this.playLoading = false
        })
    },
    reClick () {
      this.anStatus = false
      this.top1 = 0
      this.top2 = 0
      this.top3 = 0
    },
    //去开卡
    gotoOpenCard () {
      //"mallcoo.cn\\/a\\/user\\/\\d*\\/obc",
      let url =
        process.env.VUE_APP_HOST +
        'a/user/' +
        localStorage.getItem('mallId') +
        '/obc'
      // wx.miniProgram.navigateTo({
      //     url: '/pages/index/index?q=' + url
      // })
      this.gotoMinApp(url)
    },
    //触发分享
    shareLottery () {
      let loading = this.$loading()
      let data = {
        LotteryID: this.routeObj.id,
        LotteryType: 9,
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
            this.shareStatus = true
          } else {
            this.$toast(res.e)
          }
          //   this.reClick()
        })
        .catch(() => {
          loading.hideLoading()
          //   this.reClick()
        })
    },
    exchangeChance () {
      this.popStatus3 = false
      let data = {
        MallID: this.routeObj.mallId,
        LotteryID: this.routeObj.id,
        LotteryType: 9,
        Count: this.exchangeCount,
      }

      if (this.exchangeCount > 1) {
        this.$mcv.trackEvent({
          name: 'appstoregunhdxqclickduoexchangeqr',
          $self: this,
        })
      } else {
        this.$mcv.trackEvent({
          name: 'appstoregunhdxqclickoneexchangeqr',
          $self: this,
        })
      }

      this.$http({
        url: '/api/fun/Lottery/V1/Common/ExchangeChance',
        data,
      }).then((res) => {
        if (res.m == 1) {
          this.getUserAsset()
          this.getUserInfo()
          this.$toast(res.e)
        } else {
          this.$toast(res.e)
        }
        this.exchangeCount = 1
      })
    },
    playGame () {
      let data = {
        MallID: this.routeObj.mallId,
        LotteryID: this.routeObj.id,
        LotteryType: 9,
      }

      this.$mcv.trackEvent({ name: 'appstoregunhdxqcj', $self: this })

      this.$http({
        url: '/api/fun//Lottery/V1/Common/Play',
        data,
      })
        .then((res) => {
          if (res.m == 1) {
            this.rotateAn(res.d)
            this.getUserAsset()
          } else {
            this.$toast(res.e)
            this.playLoading = false
          }
        })
        .catch(() => {
          this.playLoading = false
        })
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
        if (
          this.userInfo &&
          this.userInfo.Avatar &&
          this.userInfo.Avatar.indexOf('http') < 0
        ) {
          this.userInfo.Avatar = this.img(this.userInfo.Avatar)
        }
        this.userInfo.Bonus = this.toThousands(this.userInfo.Bonus)
      })
    },
    getDetails () {
      return new Promise((resolve, reject) => {
        let data = {
          LotteryID: this.routeObj.id,
          MallID: this.routeObj.mallId,
          LotteryType: 9,
        }
        this.$http({
          url: '/api/fun/Lottery/V1/Scroll/GetScrollBasicInformation',
          data,
        }).then((res) => {
          console.log(res)
          if (res.m == 1 && res.d) {
            this.detailsObj = res.d
            document.title = this.detailsObj.Name
            this.shareData = res.d
            this.share()
            resolve()
          }
        })
      })
    },
    getUserAsset () {
      let data = {
        MallId: this.routeObj.mallId,
        LotteryID: this.routeObj.id,
        LotteryType: 9,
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
    getUIConfig () {
      let data = {
        MallID: this.routeObj.mallId,
        LotteryID: this.routeObj.id,
        LotteryType: 9,
      }

      this.$http({
        url: '/api/fun/Lottery/V1/Common/GetUIConfig',
        data,
      })
        .then((res) => {
          if (res.d) {
            this.uiObj = res.d
            this.readyImg(this.uiObj)
            this.loadImgStatus = true
            this.prizeList = res.d.AwardInformationModels
            this.handlePrizeList()
            //  this.loading.hideLoading()
          }
        })
        .catch(() => {
          this.loading.hideLoading()
        })
    },
    //处理滚滚乐的数据
    handlePrizeList () {
      let len = this.prizeList.length > 20 ? this.prizeList.length : 20,
        arr = [],
        thanksImg = this.uiObj.PrizeInformationModels.find((item) => {
          return item.ID == 0
        }).Photo2

      for (let i = 0; i < len; i++) {
        if (this.prizeList.length == 1) {
          //奖品只有一个
          i % 2 == 0
            ? arr.push(this.prizeList[0])
            : arr.push({
              ID: -1,
              Photo: thanksImg,
            })
        } else {
          //奖品有多个
          arr.push(this.prizeList[i % this.prizeList.length])
        }
      }

      arr.push({
        ID: -1,
        Photo: thanksImg,
      })

      this.prizeShowList = arr
    },
    readyImg (obj) {
      Promise.all([
        this.loadImg(obj.BackGroundImg),
        this.loadImg(obj.WinButtonImg),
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
    handleOriginData (arr) {
      //普通奖品
      this.handlePrizeData(
        arr.filter((item) => {
          return item.PrizeCategory == 1
        }),
        arr.find((item) => {
          return item.PrizeCategory == 2
        })
          ? arr.find((item) => {
            return item.PrizeCategory == 2
          })
          : {},
        arr.find((item) => {
          return item.PrizeCategory == 0
        })
      )
    },
    //处理奖品生成转盘奖品
    handlePrizeData (prizeList, prize1Obj, prize2Obj) {
      let isPrize1 = Object.keys(prize1Obj).length ? true : false,
        allArray = [],
        len = 0

      //确定用什么表盘
      if (prizeList.length > 0 && prizeList.length < 4) {
        len = 6
      } else if (prizeList.length > 3 && prizeList.length < 7) {
        len = 8
      } else {
        len = 10
      }

      //处理切割线的样式
      this.lineStyle = `transform: rotate(${360 / (len * 2)}deg);
                            transform-origin: center bottom;
                            -webkit-transform: rotate(${360 / (len * 2)}deg);
                            -webkit-transform-origin: center bottom;
                            background: ${this.uiObj.CuttingLineImg
          ? this.uiObj.CuttingLineImg
          : '#dcdfe6'
        };
                            height: ${this.uiObj.CuttingLineLength
          ? this.uiObj.CuttingLineLength * 0.02 + 'rem'
          : 120 * 0.02 + 'rem'
        }
                            `

      let prizeArrObj = { is: true, index: 0 },
        prize1Switch = true,
        prize2Switch = true,
        prize1Num = 0

      for (let i = 0; i < len; i++) {
        if (prizeArrObj.is) {
          if (prizeArrObj.index > prizeList.length - 1) {
            //超过数组长度从头开始选
            prizeArrObj.index = 0
          }

          allArray.push(prizeList[prizeArrObj.index])

          //重置筛选变量
          prizeArrObj.is = false
          prizeArrObj.index++
        } else {
          prizeArrObj.is = true

          //判断是否在添加数量之内
          if (prize1Num >= len - prizeList.length) {
            if (prizeArrObj.index > prizeList.length - 1) {
              //超过数组长度从头开始选
              prizeArrObj.index = 0
            }
            allArray.push(prizeList[prizeArrObj.index])
            prizeArrObj.index++
          } else {
            if (prize1Switch && isPrize1) {
              //安慰奖
              allArray.push(prize1Obj)
              prize1Switch = !prize2Switch
            } else if (prize2Switch) {
              //谢谢参与
              allArray.push(prize2Obj)
              prize1Switch = true
              prize2Switch = isPrize1 ? false : true
            }
          }

          prize1Num++
        }
      }

      //绘制表盘
      this.handleData(JSON.parse(JSON.stringify(allArray)))
    },
    //计算转盘的角度
    handleData (arr) {
      //计算奖品旋转角度
      let addDeg = arr.length < 8 ? 30 : arr.length < 10 ? 22.5 : 18
      var everyDeg = 360 / arr.length
      this.arr = arr.map((item, index) => {
        item.name = `${index}等奖`
        item.style = `transform: rotate(${index * everyDeg + addDeg}deg);
                            transform-origin: center bottom;
                            -webkit-transform: rotate(${index * everyDeg +
          addDeg}deg);
                            -webkit-transform-origin: center bottom;`

        return item
      })
    },
    rotateAn (data) {
      this.playObj = data
      if (data.IsWin) {
        let index = [...this.prizeShowList].reverse().findIndex((item) => {
          return item.ID == data.PrizeID
        })
        if (this.prizeList.length == 1) {
          index = 2
        }
        this.anStatus = true
        this.$nextTick(() => {
          this.top3 = this.top2 = this.top1 =
            '-' + (this.prizeShowList.length - (1 + index)) * 100 + '%'
        })
      } else {
        this.anStatus = true
        this.$nextTick(() => {
          this.top3 = this.top2 = this.top1 =
            '-' + (this.prizeShowList.length - 1) * 100 + '%'
        })
      }
    },
    transitionEnd () {
      if (this.playObj.PrizeID == 0) {
        this.popStatus1 = true
      } else if (this.playObj.PrizeID && this.playObj.PrizeName) {
        this.popStatus2 = true
      }
      this.playLoading = false
      this.reClick()
    },
    changeStatus (status) {
      this.detailSelect = status
    },
  },
}
</script>

<style lang="scss" scoped>
@import '@/assets/scss/index';

.wheel-main {
  background: #fff;
  min-height: 100vh;

  .wheel-content {
    background: url(https://i1.mallcoo.cn/sp_mall/64p5h298-4ab3-458c-9e30-21a3ae0ee942.png) no-repeat;
    background-size: 100% auto;

    .wheel {
      overflow: hidden;
      position: relative;

      .title {
        width: 6.19rem;
        margin: 0 auto;
        margin-top: 1rem;

        img {
          width: 100%;
        }
      }

      .sub-title {
        width: 3.52rem;
        margin: 0 auto;

        img {
          width: 100%;
        }
      }
    }
  }

  .wheel-prize-btn {
    width: 0.48rem;
    text-align: center;
    position: fixed;
    right: 0;
    top: 2.4rem;

    img {
      width: 100%;
    }
  }

  .wheel-tips {
    display: flex;
    flex-direction: column;
    align-items: center;
    margin-top: 0.31rem;

    .tips-top {
      padding: 0.15rem 0.2rem;
      background: rgba($color: #000000, $alpha: 0.13);
      border-radius: 0.32rem;
      font-family: PingFangSC-Semibold;
      font-size: 0.24rem;
      color: #fff1e4;
      letter-spacing: 0;
      text-align: center;
      display: flex;
      justify-content: center;
      align-items: center;
      margin-bottom: 0.13rem;

      .doit {
        width: 0.08rem;
        height: 0.08rem;
        border-radius: 50%;
        background: #67c239;
        margin-right: 0.07rem;
      }

      .text {
        color: #fff1e4;
      }
    }

    .tips-bottom {
      font-family: PingFangSC-Semibold;
      font-size: 0.2rem;
      color: #fff1e4;
      letter-spacing: 0;
    }
  }

  .wheel-detail-main {
    margin-top: 0.3rem;
    background: #ffffff;
    box-shadow: 0 0 0.3rem 0 rgba(0, 0, 0, 0.1);
    border-radius: 0.32rem 0.32rem 0 0;
    min-height: 5rem;
    padding: 0.26rem;

    .detail-btn-list {
      display: flex;
      justify-content: space-between;
      padding: 0.03rem 1.28rem;
      position: relative;

      .line {
        width: 0.6rem;
        height: 0.06rem;
        background: #303133;
        border-radius: 0.16rem;
        position: absolute;
        left: 50%;
        bottom: -0.1rem;
        transform: translateX(-50%);
      }

      .btn {
        font-family: PangMenZhengDao;
        font-size: 0.4rem;
        color: #303133;
        letter-spacing: 0;
        text-align: center;
        position: relative;
      }
    }

    .detail-bottom {
      background: rgba(218, 218, 218, 0.2);
      border-radius: 0.32rem;
      padding: 0.4rem;
      margin-top: 0.27rem;
      min-height: 4rem;

      .detail-prize {
        display: flex;
        align-items: center;
        margin-bottom: 0.32rem;

        &:last-child {
          margin-bottom: 0;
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
    }
  }
}

.alert .content .btn-list .btn {
  padding: 0.2rem 0.42rem !important;
}

.sui-p {
  width: 2.61rem;
  margin: 0.34rem auto;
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
    @include text-hidden;
  }
}

.sui-text {
  text-align: center;
  font-family: PingFangSC-Semibold;
  font-size: 0.28rem;
  letter-spacing: 0.88px;
  text-align: center;
}

.sui-num {
  font-family: PingFangSC-Regular;
  font-size: 0.28rem;
  color: #444444;
  text-align: center;
  line-height: 0.28rem;
  margin-bottom: 0.8rem;
}

.share-main {
  width: 100%;
  height: 100%;
  position: fixed;
  left: 0;
  top: 0;

  .share-bg {
    position: absolute;
    left: 0;
    top: 0;
    background: rgba($color: #000000, $alpha: 0.5);
    width: 100%;
    height: 100%;
  }

  .share-content {
    width: 100%;
    height: 100%;
    position: relative;
    display: flex;
    justify-content: center;

    .share-img {
      position: absolute;
      width: 2.2rem;
      height: 3.3rem;

      img {
        width: 100%;
      }

      right: 1.29rem;
      top: 0.28rem;
    }

    .share-text {
      font-family: PingFangSC-Regular;
      font-size: 0.32rem;
      color: #ffffff;
      text-align: center;
      padding-top: 4.5rem;
    }
  }
}

// 轮播中奖记录
.prize-list-main {
  position: absolute;
  left: 0.4rem;
  top: 0.7rem;
  height: 1.71rem;
  overflow: hidden;

  .prize-list-ul {
    transition: 1s all ease;
    width: 70%;

    .prize-list-li {
      margin-bottom: 0.12rem;
      background: rgba(0, 0, 0, 0.4);
      border-radius: 0.265rem;
      padding: 0.11rem 0.21rem;
      display: inline-block;

      .prize-list-d {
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
        display: -webkit-box;
        -webkit-box-orient: vertical;
        -webkit-line-clamp: 1;
        overflow: hidden;
      }
    }
  }
}

.line-one-name {
  width: 70%;
  display: -webkit-box;
  -webkit-box-orient: vertical;
  -webkit-line-clamp: 1;
  overflow: hidden;
}

.exchange-num {
  display: flex;
  justify-content: center;

  .exchange-main {
    display: flex;
    justify-content: space-between;
    margin-top: 0.4rem;
    border: 1px solid #ccc;
    width: 2rem;
    border-radius: 4px;

    div {
      width: 0.6rem;
      height: 0.6rem;
      line-height: 0.6rem;
      font-size: 0.3rem;
      text-align: center;
    }
  }
}

.exchange-text {
  text-align: center;
  padding-top: 0.4rem;
  font-size: 0.3rem;
}

.shake-main {
  width: 7.5rem;
  position: relative;
  margin: 0 auto;

  .machine-main {
    width: 100%;
  }

  .prize-list-ul {
    // border: 1px solid red;
    position: absolute;
    left: 50%;
    transform: translateX(-50%);
    display: flex;
    width: 7.5rem;

    li {
      padding: 1.5px;
      position: relative;
      overflow: hidden;

      .animate1 {
        transition: transform 5s ease;
      }

      .animate2 {
        transition: transform 5s ease 0.5s;
      }

      .animate3 {
        transition: transform 5s ease 1s;
      }

      .prize-main {
        position: absolute;
        left: 50%;
        top: 0;
        width: 100%;
        height: 100%;
        transform: translateX(-50%);

        div {
          display: flex;
          height: 100%;
          align-items: center;
          justify-content: center;
        }

        img {
          width: 60%;
        }
      }
    }
  }

  .play-btn {
    position: absolute;
    left: 50%;
    transform: translateX(-50%);
  }
}

.tada {
  animation: tada 2s ease 0s 2 forwards;
  transform-origin: 50% 100%;
}
</style>
