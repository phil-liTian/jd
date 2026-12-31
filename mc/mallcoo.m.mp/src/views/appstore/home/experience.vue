<template>
  <div>
      <div class="par" v-if="isWx">
          <div class="img"><img src="https://i1.mallcoo.cn/sp_mall/63td88a1-75be-4192-8da9-5eecf12f9acf.png" alt=""></div>
            <wx-open-launch-weapp
            style="width:200px"
            id="launch-btn"
            :username='appId'
            :path="url"
            >
                <script type="text/wxtag-template">
                    <style>
                    .btn{
                        width: 200px;
                        height: 44px;
                        text-align: center;
                        line-height: 44px;
                        color: #fff;
                        background: #FF8500;
                        border-radius: 5px;
                        margin: 0 auto;
                        margin-top: 57px;
                    }
                    </style>
                    <div class="btn">点击体验</div>
                </script>
            </wx-open-launch-weapp>
      </div>
    <div class="no-wx" v-if="!isWx">
        <div class="d1"><img src="https://i1.mallcoo.cn/sp_mall/60tb8be0-c0a2-4ede-909a-0d6c0a629012.png" alt=""></div>
        <div class="d2">请使用微信扫码打开体验</div>
    </div>
  </div>
</template>
<script>
import axios from 'axios'
import { GetPluginDetial} from '@/api/appstore'
import wx from 'weixin-js-sdk'
export default {
  data() {
    return {
        appId: 'gh_ddf9f08dfa47',
        url: 'pages/index/index?q=https://m-t.mallcoo.cn/home/10008',
        isWx: true
    }
  },
  created() {
    this.init()
  },
  mounted() {
    let id = this.$route.query.id;
    let sn = this.$route.query.sn;
    this.getPluginDetial(id, sn)
    this.initWx()
  },
  methods: {
      initWx() {
		var _url = window.location.href;

		if (_url.indexOf("#") != -1) {
			_url = _url.substring(0, _url.indexOf("#"));
        }
        let data = {
            MallID: 10000,
            SigUrl:  encodeURIComponent(_url)
        }

        let request = axios.create({
            // withCredentials: false
        })

        request({
            method: 'post',
            data: `MallID=${data.MallID}&SigUrl=${data.SigUrl}`,
            url: `${process.env.VUE_APP_WEIXIN_DOMAIN}api/home/MP/GetWxConfigForMGJ`
        }).then(res => {
            const { data: { d }} = res
            const $wxConfig = d

            wx.config({
                debug: false, // 开启调试模式,调用的所有api的返回值会在客户端alert出来，若要查看传入的参数，可以在pc端打开，参数信息会通过log打出，仅在pc端时才会打印。
                appId: $wxConfig.appid, // 必填，公众号的唯一标识
                timestamp: $wxConfig.timestamp, // 必填，生成签名的时间戳
                nonceStr: $wxConfig.noncestr,   // 必填，生成签名的随机串
                signature: $wxConfig.signature, // 必填，签名，见附录1
                jsApiList: ['onMenuShareTimeline', 'onMenuShareAppMessage'], // 必填，需要使用的JS接口列表，所有JS接口列表见附录2
                openTagList: ['wx-open-launch-weapp'] // 可选，需要使用的开放标签列表，例如['wx-open-launch-app']
            });
        })
      },
      init() {
        var ua = navigator.userAgent.toLowerCase();
        if(ua.match(/MicroMessenger/i)=="micromessenger") {
            console.log('在微信里面')
        }else{
            console.log('不在微信里面')
            this.isWx = false
        }
      },
      //获取数据
      async getPluginDetial(id, sn) {
            let res = await GetPluginDetial({ID: id, SerialNo: sn})
            if(res.m == 1){      
                this.url = res.d.AppletsUrl;
                this.appId = res.d.AppletsAccountID;
            } 
       }, 
  }
}
</script>

<style lang="scss" scoped>
.img{
    width: 53px;
    padding-top: 96px;
    margin: 0 auto;
    img{
        width: 100%;
    }
}
.par{
    display: flex;
    flex-direction: column;
    align-items: center;
    justify-content: center;
}
.no-wx{
    display: flex;
    justify-content: center;
    flex-direction: column;
    align-items: center;
    .d1{
        padding-top: 100px;
        width: 70px;
        img{
            width: 100%;
        }
        padding-bottom: 35px;
    }
    .d2{
        text-align: center;
        font-family: PingFangSC-Regular;
        font-size: 16px;
        color: #333333;
        text-align: center;
        font-weight: 800;
        line-height: 16px;
    }
}
#launch-btn{
    width: 200px;
}
</style>
