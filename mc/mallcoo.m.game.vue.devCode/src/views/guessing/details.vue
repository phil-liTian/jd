<template>
  <div
    class="details-main2"
    v-show="allLoading"
    :style="{
      backgroundImage: `url(${img(detailsObj.BackGroundImg)}`,
      backgroundColor: detailsObj.BackGroundColor,
      paddingBottom:
        detailsObj.Status == 1
          ? 'calc(0.2rem + env(safe-area-inset-bottom))'
          : 'calc(1rem + env(safe-area-inset-bottom))',
    }"
  >
    <!-- 轮播中奖记录 -->
    <div class="prize-list-main2" v-if="detailsObj.IsLoop">
      <ul class="prize-list-ul">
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
    <div
      class="ui-title an-m1"
      :style="{
        paddingTop: detailsObj.TitleImgMarginTop * 0.02 + 'rem',
        width: detailsObj.TitleImgWidth * 0.02 + 'rem',
      }"
    >
      <img
        :src="
          `${img(
            detailsObj.TitleImg,
            detailsObj.TitleImgWidth,
            detailsObj.TitleImgHeight,
            0,
            0,
            'png'
          )}`
        "
        alt=""
      />
    </div>
    <!-- 竞猜活动说明 -->
    <div
      class="text-area"
      :style="{ marginTop: detailsObj.TopicMarginTop * 0.02 + 'rem' }"
    >
      <div
        :style="{
          backgroundImage: `url(${img(
            detailsObj.TitleBgPhoto,
            651,
            349,
            0,
            0,
            'png'
          )}`,
        }"
      >
        <div
          class="text-area-f"
          :style="{
            fontSize:
              detailsObj.TitleExplainStyle.StandardFontSize * 0.02 + 'rem',
            color: detailsObj.TitleExplainStyle.StandardFontColor,
          }"
        >
          {{ detailsObj.TitleExplain }}
        </div>
      </div>
    </div>
    <!-- 竞猜列表 -->
    <div
      class="guessing-list"
      :style="{
        paddingBottom:
          detailsObj.Status != 1
            ? 'calc(1rem + env(safe-area-inset-bottom))'
            : 'calc(env(safe-area-inset-bottom))',
      }"
    >
      <ul class="guessing-ul">
        <li
          class="guessing-li"
          v-for="(item, index) in detailsObj.OptionItems"
          :key="index"
          :style="{
            backgroundImage: `url(${img(
              detailsObj.ChosePhoto,
              651,
              200,
              0,
              0,
              'png'
            )}`,
          }"
        >
          <div class="left">
            <div class="left-img">
              <img :src="img(item.Photo)" alt="" />
              <div
                class="left-label"
                v-if="
                  detailsObj.IsShowCorrectOption &&
                    item.OptionIndex == detailsObj.CorrectOptionIndex
                "
              >
                正确选项
              </div>
            </div>
            <div class="left-text">
              <div
                class="left-text-f1"
                :style="{
                  fontSize: item.NameStyle.StandardFontSize * 0.02 + 'rem',
                  color: item.NameStyle.StandardFontColor,
                }"
              >
                {{ item.Name }}
              </div>
              <div
                class="left-text-f2"
                :style="{
                  fontSize:
                    item.VirtualVotesStyle.StandardFontSize * 0.02 + 'rem',
                  color: item.VirtualVotesStyle.StandardFontColor,
                }"
              >
                已有<span
                  class="left-text-f3"
                  :style="{
                    fontSize:
                      item.VirtualVotesStyle.NumberFontSize * 0.02 + 'rem',
                    color: item.VirtualVotesStyle.NumberFontColor,
                  }"
                >
                  {{ item.VirtualVotes }} </span
                >人支持
              </div>
            </div>
          </div>
          <div
            class="right"
            :style="{
              opacity:
                detailsObj.Status != 1 || (isChecked && !item.IsChecked)
                  ? 0.4
                  : 1,
            }"
          >
            <img
              v-if="item.IsChecked"
              :src="`${img(detailsObj.IsSupportPhoto, 138, 66, 0, 0, 'png')}`"
              alt=""
            />
            <img
              :class="{ 'an-m': detailsObj.Status == 1 && !isChecked }"
              @click="changeChecked(item.OptionIndex)"
              v-else
              :src="`${img(detailsObj.SupportPhoto, 138, 66, 0, 0, 'png')}`"
              alt=""
            />
          </div>
        </li>
      </ul>
    </div>

    <!-- 分享按钮 -->
    <div
      class="share-btn"
      v-if="detailsObj.Status == 1"
      @click="inviteStatusChange"
      :style="{ marginTop: detailsObj.InputMarginTop * 0.02 + 'rem' }"
    >
      <img :src="`${img(detailsObj.InputImg, 236, 64, 0, 0, 'png')}`" alt="" />
    </div>
    <div class="guess-bottom" v-if="detailsObj.Status != 1">
      <div
        class="guess-bottom-btn"
        v-if="detailsObj.Status == 2"
        @click="popStatus2 = true"
      >
        已中奖，查看奖品
      </div>
      <div class="guess-bottom-btn disable" v-if="detailsObj.Status == 3">
        很遗憾，未中奖
      </div>
      <div class="guess-bottom-btn disable" v-if="detailsObj.Status == 4">
        {{ detailsObj.ShelfOffReason }}
      </div>
      <div class="guess-bottom-btn disable" v-if="detailsObj.Status == 5">
        活动已结束
      </div>
    </div>

    <!-- 分享指示图 -->
    <div class="share-main" v-if="shareStatus">
      <div class="share-bg"></div>
      <div class="share-content" @click="hideShareStatus">
        <div class="share-img">
          <img
            src="https://i1.mallcoo.cn/sp_mall/68p0xad8-b663-409b-bbf3-2b94025efa65.png"
            alt=""
          />
        </div>
        <div class="share-text">点击右上角“⋯” , 分享给好友<br /></div>
      </div>
    </div>
    <div class="btn-list-fixed">
      <div
        class="btn-list-p btn-list-p1"
        :style="{
          top: detailsObj.PrizeIntroduceImgMarginTop * 0.02 + 'rem',
          right: detailsObj.PrizeIntroduceImgMarginRight * 0.02 + 'rem',
        }"
        @click="prizeObjStatus = true"
      >
        <img
          :src="`${img(detailsObj.PrizeIntroduceImg, 48, 136, 0, 0, 'png')}`"
          alt=""
        />
      </div>
      <div
        class="btn-list-p btn-list-p2"
        :style="{
          top: detailsObj.IntroduceImgMarginTop * 0.02 + 'rem',
          right: detailsObj.IntroduceImgMarginRight * 0.02 + 'rem',
        }"
        @click="ruleStatus = true"
      >
        <img
          :src="`${img(detailsObj.IntroduceImg, 48, 136, 0, 0, 'png')}`"
          alt=""
        />
      </div>
    </div>

    <!-- 未中奖 -->
    <div class="pop-main" v-if="false">
      <div class="pop-bg"></div>
      <div class="pop-content2">
        <div class="pop-title">
          <div class="title-text flex1"></div>
          <div class="close" @click="popUnWin = false">
            <img
              src="https://i1.mallcoo.cn/sp_mall/6cral955-364c-441b-bc02-9c747ebe9dd1.png"
              alt=""
            />
          </div>
        </div>
        <div class="pop-main-content">
          <div class="pop-img">
            <img
              src="https://i1.mallcoo.cn/sp_mall/69v8p611-90e9-43bd-889d-60f0861aef47.png"
              alt=""
            />
          </div>
          <div class="pop-text">{{ detailsObj.NotWinTips }}</div>
          <div
            class="btn"
            style="margin-top： .3rem"
            @click="
              gotoMinApp(`/lipstickmachine/winninglist/index?LotteryType=20`, 2)
            "
          >
            确 定
          </div>
        </div>
      </div>
    </div>

    <!-- 全局规则 -->
    <mc-rule
      msg="知道了"
      title="活动规则"
      :visible.sync="ruleStatus"
      @_click="showRule"
    >
      <div class="rule-main" v-html="detailsObj.Content"></div>
    </mc-rule>

    <!-- 邀请好友 -->
    <div class="invite-peng" v-if="inviteStatus">
      <div class="bg" @click="inviteStatus = false"></div>
      <div class="content">
        <ul class="invite-ul">
          <li @click="changeShareStatus">发送给朋友</li>
          <li @click="getImgDetails" v-if="$store.state.app != 'alipay'">
            生成海报
          </li>
          <li @click="inviteStatus = false">取 消</li>
        </ul>
      </div>
    </div>

    <!-- 中奖信息 -->
    <mc-pop
      msg="我的中奖"
      :showImg="true"
      title="恭喜你获得"
      :visible.sync="popStatus2"
      @_click="
        gotoMinApp(`/lipstickmachine/winninglist/index?LotteryType=20`, 2)
      "
      @close="popStatus2 = false"
    >
      <div>
        <div class="sui-p">
          <div class="img">
            <img
              :src="img(detailsObj.PrizePhoto, 200, 200, 3, 1, 'png')"
              alt=""
            />
          </div>
          <div class="sui-title">{{ detailsObj.PrizeName }}</div>
        </div>
        <div class="sui-text">请到“我的中奖”领取</div>
      </div>
    </mc-pop>

    <!-- 海报样式 -->
    <div class="img-main" id="img">
      <div class="canvas">
        <div class="c-avater">
          <div class="left">
            <img class="img1" @error="imgerror" :src="b" alt="" />
          </div>
          <div class="right">
            <div class="d1">
              {{ parseStringToStar(imgDetailsObj.NickName) }}
            </div>
            <div class="d2">
              {{
                imgDetailsObj.PosterTitle
                  ? imgDetailsObj.PosterTitle
                  : '我参与了抽奖，快来助我一臂之力吧~'
              }}
            </div>
          </div>
        </div>
        <div class="banner-main">
          <div class="c-banner"><img class="img1" :src="a" alt="" /></div>
          <div class="prize-name">{{ imgDetailsObj.PrizeName }}</div>
        </div>

        <div class="bottom-text">
          <div class="left">
            <div>参与活动，赢取好礼~</div>
            <div class="text2">长按识别右侧二维码</div>
          </div>
          <div class="right">
            <img
              v-if="imgDetailsObj.AppletCode"
              class="img1"
              :src="'data:image/jpg;base64,' + imgDetailsObj.AppletCode"
              alt=""
            />
          </div>
        </div>
      </div>
    </div>

    <!-- 海报容器 -->
    <div class="pop-main" v-if="haibaostatus">
      <div class="pop-bg" @click="haibaostatus = false"></div>
      <div class="pop-content2" style="width: 6.86rem; top: 40%; padding: 0">
        <div id="canvas-img"><img class="img-auto" :src="d" alt="" /></div>
        <div class="close2">
          <div>长按保存图片 分享至朋友圈</div>
          <div class="iconfont iconfont2" @click="haibaostatus = false">
            &#xe61f;
          </div>
        </div>
      </div>
    </div>

    <!-- 奖品介绍 -->
    <mc-pop
      msg=""
      title="奖品介绍"
      :showImg="true"
      :visible.sync="prizeObjStatus"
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

    <!-- 积分兑换弹窗 -->
    <div class="pop-main" v-if="exchangeStatus">
      <div class="pop-bg" @click="closePop"></div>
      <div class="pop-content2">
        <div class="pop-title">
          <div class="title-text flex1 font-weight-bold">积分兑换</div>
        </div>
        <div class="pop-main-content">
          <div class="title">
            本次提交需要 <span class="color1">{{ detailsObj.Bonus }}</span> 积分
          </div>
          <div class="pop-btn-list">
            <div class="btn" @click="closePop">取消</div>
            <div class="btn" @click="joinTask">确定参与</div>
          </div>
        </div>
      </div>
    </div>
    <wecompop :lotteryType="20" :details="detailsObj" ref="wecom" />
  </div>
</template>

<script>
import mcRule from '@/components/mc-rule/index.vue'
import mcPop from '@/components/mc-pop/index.vue'
const wx = require('weixin-js-sdk')
import html2canvas from 'html2canvas'
import jsCookie from 'js-cookie'
import wecompop from '../components/wecompop.vue'
export default {
  data() {
    return {
      haibaostatus: false,
      PageIndex: 0,
      getStatus: false,
      quanStatus: false,
      quanList: [],
      quanAll: 0,
      detailsObj: {
        TitleExplainStyle: {},
        OptionItems: [],
      },
      ruleStatus: false,
      time: {
        day: 0,
        hour: 0,
        minite: 0,
        second: 0,
      },
      timeStatus: false,
      shareStatus: false,
      userInfo: {},
      exchangeStatus: false,
      exchangeCount: 0,
      popUnWin: false,
      popWin: false,
      IsEnd: false,
      inviteStatus: false,
      imgDetailsObj: {}, //图片对象
      a: '',
      b: '',
      d: '',
      prizeObjStatus: false,
      prizeList: [],
      prizeRecordList: [],
      popStatus2: false,
      isChecked: false,
      allLoading: false,
    }
  },
  computed: {},
  components: {
    mcRule,
    mcPop,
    wecompop,
  },

  created() {
    this.routeObj = this.$route.query
    this.getList()
    this.getPrizeList()
    // this.getImgDetails()
    this.getAnData()
  },
  mounted() {
    // scroll.apply(this)
    // document.title = '活动列表'
  },

  methods: {
    getAnData() {
      let data = {
        MallID: this.routeObj.mallId,
        LotteryType: 20,
        LotteryID: this.routeObj.id,
        PageSize: 20,
        PageIndex: 1,
      }

      this.$http({
        url: '/api/fun/Lottery/V1/Guess/GetCarouselRecord',
        data,
      })
        .then((res) => {
          if (res.m == 1) {
            this.prizeRecordList = res.d
          } else {
            this.$toast(res.e)
          }
        })
        .catch((res) => {
          this.loadingJoin = false
        })
    },
    joinTask() {
      if (this.loadingJoin) return
      this.loadingJoin = true
      let data = {
        MallID: this.routeObj.mallId,
        LotteryType: 20,
        LotteryID: this.routeObj.id,
        OptionIndex: this.index,
        IsFree: this.detailsObj.IsFree,
      }

      this.$http({
        url: '/api/fun/Lottery/V1/Guess/Support',
        data,
      })
        .then((res) => {
          this.loadingJoin = false
          if (res.m == 1) {
            this.detailsObj.OptionItems = this.detailsObj.OptionItems.map(
              (item) => {
                if (item.OptionIndex == this.index) {
                  item.IsChecked = true
                  this.isChecked = true
                  item.VirtualVotes++
                }
                return item
              }
            )
            this.$toast('参与成功')
          } else {
            this.$toast(res.e)
          }
          this.index = -1
          this.closePop()
        })
        .catch((res) => {
          this.loadingJoin = false
        })
    },
    //点击按钮支持
    changeChecked(index) {
      if (this.detailsObj.Status != 1) return
      this.$refs['wecom'].checkJoinLimit().then((res) => {
        let isChecked = this.detailsObj.OptionItems.some((item) => {
          return item.IsChecked
        })

        if (isChecked) {
          this.$toast('已参与')
        } else {
          this.index = index
          this.detailsObj.IsFree
            ? this.joinTask()
            : (this.exchangeStatus = true)
        }
      })
    },
    getBase64Image(img, width, height) {
      var canvas = document.createElement('canvas')
      canvas.width = width ? width : img.width
      canvas.height = height ? height : img.height
      var ctx = canvas.getContext('2d')
      ctx.drawImage(img, 0, 0, canvas.width, canvas.height)
      var dataURL = canvas.toDataURL()
      return dataURL
    },
    getCanvasBase64(img) {
      let image = new Image()
      image.setAttribute('crossOrigin', 'anonymous')
      image.src = img + '?v=' + Math.random()

      return new Promise((res, rej) => {
        if (img) {
          image.onload = () => {
            res(this.getBase64Image(image)) //将base64传给done上传处理
          }
        } else {
          this.$toast('图片加载错误')
          rej()
        }
      })
    },
    //下载图片
    init(url, name) {
      return new Promise((res, rej) => {
        this.getCanvasBase64(url).then((base64) => {
          this[name] = base64
          res()
        })
      })
    },
    imgtocanvas() {
      document.body.scrollTop = document.documentElement.scrollTop = 0
      html2canvas(document.getElementById('img'), {
        useCORS: true,
        scale: 2,
      }).then((c) => {
        let img = new Image()
        img.src = c.toDataURL('image/jpeg', 2)
        this.d = c.toDataURL('image/jpeg', 2)
        // document.getElementById('canvas-img').appendChild(img)
        this.haibaostatus = true
      })
    },
    imgerror(e) {
      // e.target.src = this.img(this.imgDetailsObj.Avatar)
      // debugger
    },
    inviteStatusChange() {
      this.$refs['wecom'].checkJoinLimit().then((res) => {
        this.inviteStatus = true
      })
    },
    getImgDetails() {
      if (Array.isArray(this.routeObj.appid)) {
        this.routeObj.appid = this.routeObj.appid[0]
      }
      this.loading = this.$loading()
      let data = {
        MallID: this.routeObj.mallId,
        LotteryType: 20,
        LotteryID: this.routeObj.id,
        AppID: this.routeObj.appid ? this.routeObj.appid : 'wx4b967a22c172d061',
        PageIndex: 1,
        PageSize: 10,
      }

      this.$http({
        url: '/api/fun/Lottery/V1/Guess/GeneratePoster',
        data,
      })
        .then((res) => {
          if (res.d) {
            this.imgDetailsObj = res.d
            Promise.all([
              this.init(this.img(this.imgDetailsObj.PrizePhoto), 'a'),
              this.init(this.img(this.imgDetailsObj.Avatar), 'b'),
            ]).then(() => {
              this.loading.hideLoading()
              this.imgtocanvas()
            })
          } else {
            // this.$toast(res.e)
          }
        })
        .catch((res) => {})
    },
    showRule() {
      this.ruleStatus = !this.ruleStatus
    },
    hideShareStatus() {
      this.shareStatus = false
    },
    changeShareStatus() {
      this.shareData = this.detailsObj
      this.shareData.helpGameName = 'taskhelp'
      this.shareData.gameName = 'taskdetails'
      this.shareData.id = this.routeObj.id
      this.share()
      this.shareStatus = true
      this.inviteStatus = false
      this.$mcv.trackEvent({
        name: 'appstorejccjhdxqclickfxhy',
        st_rid: this.$route.query.id,
        $self: this,
      })
    },
    getList() {
      this.loading = this.$loading()
      let data = {
        MallID: this.routeObj.mallId,
        LotteryType: 20,
        LotteryID: this.routeObj.id,
        UserID: this.getUid(),
      }

      this.$http({
        url: '/api/fun/Lottery/V1/Guess/GetDetail',
        data,
      })
        .then((res) => {
          this.loading.hideLoading()
          if (res.d) {
            try {
              this.detailsObj = res.d
              document.title = this.detailsObj.Name
              this.isChecked = this.detailsObj.OptionItems.some((item) => {
                return item.IsChecked
              })
              this.readyImg(this.detailsObj)
              this.handleData()
            } catch (err) {
              alert(err)
            }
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
        // this.loadImg(obj.TitleBgPhoto),
        this.loadImg(obj.TitleImg),
      ])
        .then((res) => {
          this.allLoading = true
          this.loading.hideLoading()
        })
        .catch((res) => {
          // this.$toast('资源加载错误')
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
    getPrizeList() {
      let data = {
        MallID: this.routeObj.mallId,
        LotteryType: 20,
        LotteryID: this.routeObj.id,
        UserID: this.getUid(),
      }

      this.$http({
        url: '/api/fun/Lottery/V1/Guess/GetPrizeList',
        data,
      })
        .then((res) => {
          if (res.d) {
            this.prizeList = res.d
          }
        })
        .catch(() => {
          this.loading.hideLoading()
        })
    },
    //处理进入的状态
    handleData() {
      let obj = this.detailsObj
      if (!obj.IsHasShareMission) {
        this.shareData = this.detailsObj
        this.shareData.gameName = 'guessingdetails'
        this.shareData.id = this.routeObj.id
        this.share()
      }

      //判断是否开奖
      if (obj.IsWin && !obj.IsNormal) {
        // this.popWin = true
      } else if (!obj.IsWin && !obj.IsNormal) {
        // this.popUnWin = true
        this.IsWin = true
      }
    },

    closeQuanPop() {
      this.quanStatus = false
    },
    getQuanList() {
      this.quanStatus = true
      this.loading = this.$loading()
      let data = {
        MallID: this.routeObj.mallId,
        LotteryType: 10,
        LotteryID: this.routeObj.id,
        PageIndex: 1,
        PageSize: 100,
      }

      this.$http({
        url: '/api/fun/Lottery/V1/Mission/MyChanceChouponList',
        data,
      })
        .then((res) => {
          this.loading.hideLoading()
          if (res.d) {
            this.quanList = res.d.ItemList
            this.quanAll = res.d.TotalCount
          }
        })
        .catch(() => {
          this.loading.hideLoading()
        })
    },
    onReachBottom() {
      this.PageIndex++
      this.getList()
    },
    //关闭弹窗
    closePop() {
      this.exchangeStatus = false
      this.index = -1
    },
  },
}
</script>

<style lang="scss" scoped>
@import '@/assets/scss/task';
@import '@/assets/scss/index';
@import '@/assets/scss/guessing';
.details-main {
  width: 100% !important;
  position: relative;
}
.details-main2 {
  box-sizing: border-box;
  padding-bottom: calc(env(safe-area-inset-bottom));
  padding-bottom: calc(constant(safe-area-inset-bottom));
}
body {
  // overflow-x: hidden;
  padding-bottom: 0 !important;
}
.c-banner {
  img {
    width: 100%;
    height: 100% !important;
  }
}
.pop-btn-list {
  display: flex;
  justify-content: space-between;
  .btn {
    &:first-child {
      background: #f9f9f9;
      border: 1px solid rgba(5, 5, 5, 0.1);
      color: #333333;
      font-weight: 500;
    }
    width: 2.2rem;
  }
}
.font-weight-bold {
  font-weight: bold !important;
}
.color1 {
  color: #e6a23c !important;
}
.pop-main .pop-content2 {
  min-height: 0;
}
.share-main {
  width: 100%;
  height: 100%;
  position: fixed;
  left: 0;
  top: 0;
  z-index: 11;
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
body {
  padding-bottom: 1.15rem;
}
.rule-main {
  max-height: 30vh;
  overflow: auto;
}
.left-img {
  position: relative;
}
.left-label {
  width: 0.85rem;
  height: 0.32rem;
  background: #67c23a;
  border-radius: 1313130px;
  font-family: PingFangSC-Medium;
  font-size: 0.18rem;
  color: #ffffff;
  letter-spacing: 0;
  text-align: center;
  font-weight: 500;
  line-height: 0.32rem;
  position: absolute;
  left: 0;
  top: 0;
}
.guess-bottom {
  width: 7.5rem;
  background: #ffffff;
  display: flex;
  align-items: center;
  justify-content: center;
  position: fixed;
  bottom: 0;
  left: 0;
  padding: 0.2rem;
  padding-bottom: calc(0.2rem + env(safe-area-inset-bottom));
  padding-bottom: calc(0.2rem + constant(safe-area-inset-bottom));
  .guess-bottom-btn {
    width: 6.86rem;
    height: 0.8rem;
    background-image: linear-gradient(135deg, #f5a623 0%, #ff722b 100%);
    border-radius: 0.44rem;
    text-align: center;
    line-height: 0.8rem;
    font-size: 0.32rem;
    color: #ffffff;
    letter-spacing: 0;
    text-align: center;
    font-weight: 400;
  }
  .disable {
    background: #cccccc;
    color: #ffffff;
  }
}
.prize-list-main2 {
  height: 2.21rem;
  margin-top: 0.29rem;
  position: absolute;
  left: 0;
  top: 0;
  width: 100%;
  overflow-x: hidden;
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
        overflow: hidden;
      }
    }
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
.an-m {
  animation: prizeAn1 1.2s linear infinite;
}
.an-m1 {
  animation: prizeAn2 1.2s linear infinite;
}
@keyframes prizeAn1 {
  0% {
    transform: scale(1) translateZ(0);
  }
  50% {
    transform: scale(0.85) translateZ(0);
  }
  100% {
    transform: scale(1) translateZ(0);
  }
}
@keyframes prizeAn2 {
  0% {
    transform: scale(1) translateZ(0);
  }
  50% {
    transform: scale(0.95) translateZ(0);
  }
  100% {
    transform: scale(1) translateZ(0);
  }
}
.sui-p {
  width: 2.61rem;
  margin: 0.34rem auto;
  border-radius: 0.288rem;
  overflow: hidden;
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
    background: #f5a623;
  }
}
.sui-text {
  text-align: center;
  font-family: PingFangSC-Semibold;
  font-size: 0.28rem;
  letter-spacing: 0.88px;
  text-align: center;
}
</style>
