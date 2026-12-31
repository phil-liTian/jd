<template>
  <div class="details-main">
    <div>
      <div class="details-top">
        <div class="details-top-img">
          <img :src="img(detailsObj.PrizeImg)" alt="" />
        </div>
        <div
          class="details-top-bottom"
          v-if="!detailsObj.IsWin && (!IsEnd || detailsObj.IsNormal)"
        >
          <div class="left">距离截止日期剩</div>
          <div class="right">
            <div>{{ time.day }}天</div>
            <div class="time">{{ time.hour }}</div>
            <div>:</div>
            <div class="time">{{ time.minite }}</div>
            <div>:</div>
            <div class="time">{{ time.second }}</div>
          </div>
        </div>
      </div>
      <div class="bottom">
        <div class="line-one">
          <div class="font1">{{ detailsObj.PrizeName }}</div>
          <div class="font2">数量：{{ detailsObj.PrizeTotalCount }}</div>
        </div>
        <div class="line-two">
          <div class="left">
            <span class="f1" v-if="detailsObj.Bonus">{{
              detailsObj.Bonus
            }}</span>
            <span class="f2" v-if="detailsObj.Bonus">积分</span>
            <span class="f3" v-if="detailsObj.Price"
              >￥{{ detailsObj.Price }}</span
            >
          </div>
          <div class="right" v-if="detailsObj.IsWin">
            <div class="right-btn">已中奖</div>
          </div>
          <div
            class="right"
            v-if="!detailsObj.IsWin && (IsEnd || !detailsObj.IsNormal)"
          >
            <div class="right-btn un-win">未中奖</div>
          </div>
        </div>
      </div>
    </div>
    <!-- 下面的规则和 -->
    <div class="details-bottom">
      <div class="line1">
        <div class="title">参与人</div>
        <div class="rule-btn" @click="showRule">活动规则</div>
      </div>
      <div class="line2" v-if="detailsObj.AvatarList">
        <ul class="line2-ul">
          <li v-for="(item, index) in detailsObj.AvatarList" :key="index">
            <img :src="img(item)" alt="" />
          </li>
        </ul>
        <div class="line-d1">
          已有<span class="line-s1">{{ detailsObj.JoinCount }}</span
          >人参与
        </div>
      </div>
      <div class="title">开奖条件</div>
      <div class="line-d1">{{ detailsObj.ConditionDesc }}</div>
      <div
        class="title"
        v-if="detailsObj.UserWinModels && detailsObj.UserWinModels.length > 0"
      >
        中奖名单
      </div>
      <ul
        class="user-prize-list"
        v-if="detailsObj.UserWinModels && detailsObj.UserWinModels.length > 0"
      >
        <li v-for="(item, index) in detailsObj.UserWinModels" :key="index">
          <div class="user-img"><img :src="img(item.Avatar)" alt="" /></div>
          <div class="user-name">{{ parseStringToStar(item.NickName) }}</div>
          <div class="user-text">机会券码：{{ item.VCode }}</div>
        </li>
      </ul>
      <div class="title">奖品说明</div>
      <div class="dec" v-html="detailsObj.PrizeContent"></div>
    </div>
    <!-- 底部固底 -->
    <div class="fix-bottom fix-bottom2">
      <div class="btn" v-if="!detailsObj.IsWin" @click="getQuanList">
        我的机会券
      </div>
      <div
        class="btn btn1"
        v-point="'appstorerwcjhdxqclickhdjhq'"
        @click="showStatus"
        v-if="!detailsObj.IsWin"
      >
        获得机会券
      </div>
      <div
        class="prized-btn"
        v-if="detailsObj.IsWin"
        @click="
          gotoMinApp(`/lipstickmachine/winninglist/index?LotteryType=10`, 2)
        "
      >
        去领奖
      </div>
    </div>

    <!-- 获得机会券弹窗 -->
    <div class="pop-main" v-if="getStatus">
      <div class="pop-bg" @click="closePop"></div>
      <div class="pop-content" v-if="getStatus">
        <div class="pop-title">
          <div class="title-text">获得机会券</div>
          <div class="close" @click="closePop">
            <img
              src="https://i1.mallcoo.cn/sp_mall/6cral955-364c-441b-bc02-9c747ebe9dd1.png"
              alt=""
            />
          </div>
        </div>
        <div class="pop-main-content">
          <task-list @share="inviteStatusChange" :details="detailsObj" />
        </div>
      </div>
    </div>

    <!-- 我的机会券 -->
    <div class="pop-main" v-if="quanStatus">
      <div class="pop-bg" @click="closeQuanPop"></div>
      <div class="pop-content">
        <div class="pop-title">
          <div class="title-text">我的机会券</div>
          <div class="close" @click="closeQuanPop">
            <img
              src="https://i1.mallcoo.cn/sp_mall/6cral955-364c-441b-bc02-9c747ebe9dd1.png"
              alt=""
            />
          </div>
        </div>
        <div class="pop-main-content">
          <div class="pop-top-title">
            已获得<span class="pop-c1">{{ quanAll }}</span
            >张机会券
          </div>

          <div class="quan-ul">
            <div
              class="quan-li"
              style="display: block"
              v-for="(item, index) in quanList"
              :key="index"
            >
              <!-- 上 -->
              <div class="top">
                <div class="d1">{{ item.Name }}</div>
                <div class="d2">{{ item.GetTime }}</div>
              </div>
              <!-- 下 -->
              <div class="bottom" style="padding-bottom: 0">
                <div class="d1">机会券码：</div>
                <div class="d2">
                  <div class="d-list">
                    <div
                      class="d4"
                      v-for="(item2, index) in item.VCode"
                      :key="index"
                    >
                      {{ item2 }}
                    </div>
                  </div>
                  <div class="d3">x{{ item.Count }}</div>
                </div>
              </div>
            </div>
          </div>
        </div>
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
              gotoMinApp(`/lipstickmachine/winninglist/index?LotteryType=10`, 2)
            "
          >
            确 定
          </div>
        </div>
      </div>
    </div>
    <!-- 中奖 -->
    <div class="pop-main" v-if="popWin">
      <div class="pop-bg"></div>
      <div class="pop-content2">
        <div class="pop-title">
          <div class="title-text flex1"></div>
          <div class="close" @click="popWin = false">
            <img
              src="https://i1.mallcoo.cn/sp_mall/6cral955-364c-441b-bc02-9c747ebe9dd1.png"
              alt=""
            />
          </div>
        </div>
        <div class="pop-main-content">
          <div class="pop-img" style="width: 1.76rem">
            <img
              src="https://i1.mallcoo.cn/sp_mall/69vbp5e4-11d0-4791-8fd4-c70aa53a959d.png"
              alt=""
            />
          </div>
          <div class="pop-text">恭喜您中奖啦！</div>
          <div
            class="btn"
            style="margin-top： .3rem; background:#FF004D;"
            @click="
              gotoMinApp(`/lipstickmachine/winninglist/index?LotteryType=10`, 2)
            "
          >
            去领奖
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
          <li @click="imgtocanvas" v-if="$store.state.app != 'alipay'">
            生成海报
          </li>
          <li @click="inviteStatus = false">取 消</li>
        </ul>
      </div>
    </div>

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
            <div class="d2">我参与了抽奖，快来助我一臂之力吧~</div>
          </div>
        </div>
        <div class="banner-main">
          <div class="c-banner"><img class="img1" :src="a" alt="" /></div>
          <div class="prize-name">{{ imgDetailsObj.PrizeName }}</div>
        </div>

        <div class="bottom-text">
          <div class="left">
            <div>助力好友获得机会券<br />参与更多活动</div>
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
    <wecompop :lotteryType="10" :details="detailsObj" ref="wecom" />
  </div>
</template>

<script>
import taskList from './components/tasklist'
import mcRule from '@/components/mc-rule/index.vue'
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
      detailsObj: {},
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
      exchangeStatus: true,
      exchangeCount: 0,
      popUnWin: false,
      popWin: false,
      IsEnd: false,
      inviteStatus: false,
      imgDetailsObj: {}, //图片对象
      a: '',
      b: '',
      d: '',
    }
  },
  computed: {},
  components: {
    taskList,
    mcRule,
    wecompop,
  },

  created() {
    this.routeObj = this.$route.query
    this.getList()
    this.getImgDetails()
  },
  mounted() {
    // scroll.apply(this)
    // document.title = '活动列表'
  },

  methods: {
    getBase64Image(img, width, height) {
      var canvas = document.createElement('canvas')
      canvas.width = width ? width : img.width
      canvas.height = height ? height : img.height
      var ctx = canvas.getContext('2d')
      ctx.drawImage(img, 0, 0, canvas.width, canvas.height)
      var dataURL = canvas.toDataURL()
      return dataURL
    },
    showStatus() {
      this.$refs['wecom']
        .checkJoinLimit()
        .then((res) => {
          this.getStatus = true
        })
        .catch((error) => {})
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
      this.getCanvasBase64(url).then((base64) => {
        this[name] = base64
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
      this.inviteStatus = true
    },
    getImgDetails() {
      if (Array.isArray(this.routeObj.appid)) {
        this.routeObj.appid = this.routeObj.appid[0]
      }
      let data = {
        MallID: this.routeObj.mallId,
        LotteryType: 10,
        LotteryID: this.routeObj.id,
        AppId: this.routeObj.appid ? this.routeObj.appid : 'wx4b967a22c172d061',
      }

      this.$http({
        url: '/api/fun/Lottery/V1/Mission/GeneratePoster',
        data,
      })
        .then((res) => {
          if (res.d) {
            this.imgDetailsObj = res.d
            this.init(this.img(this.imgDetailsObj.PrizePhoto), 'a')
            this.init(this.img(this.imgDetailsObj.Avatar), 'b')
          } else {
            this.$toast(res.e)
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
    },
    getList() {
      this.loading = this.$loading()
      let data = {
        MallID: this.routeObj.mallId,
        LotteryType: 10,
        LotteryID: this.routeObj.id,
        UserID: this.getUid(),
      }

      this.$http({
        url: '/api/fun/Lottery/V1/Mission/GetMissionDetail',
        data,
      })
        .then((res) => {
          this.loading.hideLoading()
          if (res.d) {
            try {
              this.detailsObj = res.d
              document.title = this.detailsObj.Name
              this.updateEndTime(this.detailsObj)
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
    //处理进入的状态
    handleData() {
      let obj = this.detailsObj
      if (!obj.IsHasShareMission) {
        this.shareData = this.detailsObj
        this.shareData.gameName = 'taskdetails'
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
    updateEndTime(obj) {
      var date = new Date().getTime()
      let end_time = new Date(obj.EndTime.replace(/\-/g, '/')).getTime()

      if (end_time < date || (!obj.IsWin && !obj.IsNormal)) {
        this.IsEnd = true
        if (obj.IsNormal) {
          this.getList()
        }
        return
      }

      var time = date / 1000
      end_time = end_time / 1000 //计算时间差并换算
      var lag = end_time - time
      var second =
        Math.floor(lag % 60) < 10
          ? '0' + Math.floor(lag % 60)
          : Math.floor(lag % 60)
      var minite =
        Math.floor((lag / 60) % 60) < 10
          ? '0' + Math.floor((lag / 60) % 60)
          : Math.floor((lag / 60) % 60)
      var hour =
        Math.floor((lag / 3600) % 24) < 10
          ? '0' + Math.floor((lag / 3600) % 24)
          : Math.floor((lag / 3600) % 24)
      var day = Math.floor(lag / 3600 / 24) //页面显示

      this.time = { day, hour, minite, second } //定时器

      this.timer = setTimeout(this.updateEndTime, 1000, obj)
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
      this.getStatus = false
      this.popUnWin = false
      this.popWin = false
    },
  },
}
</script>

<style lang="scss">
@import '@/assets/scss/task';
@import '@/assets/scss/index';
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
  padding-bottom: calc(1.15rem + env(safe-area-inset-bottom));
  padding-bottom: calc(1.15rem + constant(safe-area-inset-bottom));
}
.rule-main {
  max-height: 30vh;
  overflow: auto;
}
</style>
