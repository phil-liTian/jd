<template>
  <div class="main alert" ref="main" @click="close" @touchmove.prevent.stop>
    <div class="main-bg" ></div>
    <div class="main-content" v-if="show">
        <div class="top-img" :style="{'visibility': d ? '' : 'hidden'}"><img :src='`data:image/jpg;base64,${d}`' alt=""></div>
        <div class="font1">扫码前往</div>
        <div class="font2">奖品查看需使用微信扫一扫，前往小程序查看</div>
        <div class="main-btn" @click="close">暂不前往</div>
    </div>
  </div>
</template>

<script>
import route from '@/router/index'
export default {
  data() {
    return {
      text:'',
      d: '',
      show: false
    }
  },
  watch: {
    text() {
        this.generateAppletQrCode()
    }
  },
  created() {
      this.generateAppletQrCode()
  },
  methods: {
    init() {

    },
    //生成二维码
    generateAppletQrCode() {
        let data = {
            MallID: route.currentRoute.query.mallId,
            Url: encodeURIComponent(this.text),
            AppId: route.currentRoute.query.appid ? route.currentRoute.query.appid : 'wx4b967a22c172d061'
        }

        this.$http({
            url: '/api/fun/Lottery/V1/GlobalConfig/GenerateAppletQrCode',
            data
        }).then(res => {
            if(res.d) {
                this.d = res.d.AppletCode
            }else {
                this.$toast(res.e)
            }
            this.show = true
        }).catch((res) => {
            this.$toast(res.e)
        })
    },
    close() {
        this.$refs['main'].remove()
    },
  }
}
</script>

<!-- Add "scoped" attribute to limit CSS to this component only -->
<style scoped lang="scss">
.main{
    position: fixed;
    left: 0;
    top: 0;
    z-index: 20;
    width: 100vw;
    height: 100vh;
    .main-bg{
        position: fixed;
        left: 0;
        top: 0;
        z-index: 20;
        width: 100vw;
        height: 100vh;
        background: rgba(0,0,0, .5);
    }
    .main-content{
        position: absolute;
        left: 50%;
        top: 50%;
        width: 5.54rem;
        box-sizing: border-box;
        background: #fff;
        transform: translate(-50%, -50%);
        z-index: 21;
        background: #FFFFFF;
        display: flex;
        justify-content: space-between;
        align-items: center;
        flex-direction: column;
        // border: 6px solid #FFFFFF;
        border-radius: .4rem;
        padding: .38rem;
        padding-top: .92rem;
        .top-img{
            width: 2rem;
            height: 2rem;
            margin-bottom: .27rem;

        }
        .font1{
            font-family: PingFangSC-Regular;
            font-size: .36rem;
            color: #000000;
            letter-spacing: 0;
            text-align: center;
            font-weight: 400;
            margin-bottom: .08rem;
        }
        .font2{
            font-family: PingFangSC-Regular;
            font-size: .28rem;
            color: #999999;
            text-align: center;
            width: 3.75rem;
            line-height: .4rem;
            font-weight: 400;
            margin-bottom: .61rem;
        }
    }
}
.main-btn{
    width: 2.30rem;
    height: .83rem;
    background-image: linear-gradient(135deg, #F5A623 0%, #FF722B 100%);
    border-radius: 4.15rem;
    text-align: center;
    line-height: .83rem;
    color: #fff;
    font-family: PingFangSC-Medium;
    font-size: .36rem;
    color: #FFFFFF;
    letter-spacing: 0;
    text-align: center;
    font-weight: 500;
}

</style>
