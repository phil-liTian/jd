<template>
  <div class="detail_bg">
    <!-- <div class="header">
      <i class="iconfont iconguanbi" @click="$router.back(-1)"></i>
      <p class="title">{{title}}</p>
      <img class="more" alt='pic' src="../../../assets/more.png"></img>
    </div> -->
    <div class="xheditorReset padding" v-html="detail.Description"></div>
    <div class="bottom">
      <div class="button"><a href="tel:4000480848">联系我们</a></div>
      <!-- <div :class="isExperienceQRCode?'button cur':'display-none'"><a @click="paly">立即体验</a></div> -->
      <div class="button cur" v-if="detail.ExperienceType == 1"><a @click="paly()">体验游戏</a></div>
      <div class="button cur" v-if="detail.ExperienceType == 2 && isWx"><a>体验游戏</a>
        <!-- <div class="par-c1" v-if="item.ExperienceType == 2"> -->
        <wx-open-launch-weapp
          id="launch-btn"
          :username="detail.AppletsAccountID ? detail.AppletsAccountID : 'gh_ddf9f08dfa47'"
          :path="detail.AppletsUrl ? detail.AppletsUrl : 'pages/index/index?q=https://m-t.mallcoo.cn/home/10008'"
          @launch="handleLaunchFn"
          @error="handleErrorFn"
        >
          <script type="text/wxtag-template">
            <div style="width:134px;height:42px"></div>
          </script>
        </wx-open-launch-weapp>
      </div>
    </div>
    <!-- <div class="mask-full" :class="{'display-none':!showCode}"></div>
    <div class="code-dialog" :class="{'display-none':!showCode}">
      <div class="dialog">
        <span class="title">微信内长按识别二维码 体验游戏</span>
        <vue-qr class="code" :text="codeUrl" :size="184"></vue-qr>
      </div>
      <img class="close" alt='pic' @click="closeCode" src="https://i1.mallcoo.cn/sp_mall/6fmfq697-1d68-4ebe-a063-8d40a39a97db.png">
    </div> -->
  </div>
</template>

<script>
import { GetPluginDetial } from '@/api/appstore'
import wx from 'weixin-js-sdk'
import axios from 'axios'
export default {
  name: '1',
  components: {},
  data() {
    return {
      title: '',
      detail: {},
      isWx: false,
    }
  },
  mounted() {
    let id = this.$route.query.id
    let sn = this.$route.query.sn
    var ua = navigator.userAgent.toLowerCase()
    this.isWx = ua.match(/MicroMessenger/i) == 'micromessenger'
    //初始化微信开发标签
    this.initWx()
    this.getPluginDetial(id, sn)
  },

  methods: {
    //获取详情
    async getPluginDetial(id, sn) {
      let res = await GetPluginDetial({ ID: id, SerialNo: sn })
      if (res.m == 1) {
        this.title = res.d.Name
        document.title = res.d.Name
        this.detail = res.d
      }
    },
    handleLaunchFn(e) {
      console.log(e)
    },
    handleErrorFn(e) {
      console.log('fail', e.detail)
    },
    paly() {
      window.location.href = this.detail.CUrl
    },
    initWx() {
      var _url = window.location.href

      if (_url.indexOf('#') != -1) {
        _url = _url.substring(0, _url.indexOf('#'))
      }
      let data = {
        MallID: 10000,
        SigUrl: encodeURIComponent(_url),
      }

      let request = axios.create({
        // withCredentials: false
      })
      request({
        method: 'post',
        data: `MallID=${data.MallID}&SigUrl=${data.SigUrl}`,
        url: `${process.env.VUE_APP_WEIXIN_DOMAIN}api/home/MP/GetWxConfigForMGJ`,
      }).then(res => {
        const {
          data: { d },
        } = res
        const $wxConfig = d
        wx.config({
          debug: false, // 开启调试模式,调用的所有api的返回值会在客户端alert出来，若要查看传入的参数，可以在pc端打开，参数信息会通过log打出，仅在pc端时才会打印。
          appId: $wxConfig.appid, // 必填，公众号的唯一标识
          timestamp: $wxConfig.timestamp, // 必填，生成签名的时间戳
          nonceStr: $wxConfig.noncestr, // 必填，生成签名的随机串
          signature: $wxConfig.signature, // 必填，签名，见附录1
          jsApiList: ['onMenuShareTimeline', 'onMenuShareAppMessage'], // 必填，需要使用的JS接口列表，所有JS接口列表见附录2
          openTagList: ['wx-open-launch-weapp'], // 可选，需要使用的开放标签列表，例如['wx-open-launch-app']
        })
      })
    },
    // closeCode() {
    //   this.showCode = false
    //   document.body.style.removeProperty('overflow')
    // },
  },
}
</script>

<!-- Add "scoped" attribute to limit CSS to this component only -->
<style lang="scss" scoped>
@import '@/styles/index.scss';
.detail_bg {
  background: white;
  width: 100%;
  .padding {
    padding: 10px 15px 80px 15px;
  }
  .bottom {
    position: fixed;
    bottom: 0px;
    width: 100%;
    background: white;
    display: flex;
    justify-content: center;
    align-items: center;
    padding-bottom: 10px;
    padding-top: 10px;
    z-index: 1;
    .button {
      background: #f9f9f9;
      border-radius: 40px;
      padding: 12px 35px 12px 35px;
      font-size: 16px;
      color: #444;
      position: relative;
      &:nth-child(1) {
        border: 1px solid rgba(5, 5, 5, 0.1);
        margin-right: 15px;
      }
      &.cur {
        background: linear-gradient(to right, #f5a623, #ff722b);
        color: white;
      }
    }
  }
}
#launch-btn {
  width: 134px;
  position: absolute;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
}
</style>