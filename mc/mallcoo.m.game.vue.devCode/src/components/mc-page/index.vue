<template>
  <div>
    <div class="main" id="main-id" v-drag @click="gotoHome" v-if="shareStatus">
        <div class="img"><img src="https://i1.mallcoo.cn/sp_mall/63n9xa65-4b8e-4c3b-835d-e3e137940201.png" alt=""></div>
    </div>
    <div class="back-top" @click="backTop" v-if="isBackTop">
      <div><img src="https://i1.mallcoo.cn/sp_mall/6at2x983-1093-4e80-ad8e-39af03cd8244.png" alt=""></div>
    </div>
  </div>
</template>

<script>
const wx = require('weixin-js-sdk');

export default {
  props: {
    msg: String,
    title: String,
    visible: Boolean
  },
  data() {
    return {
      isShare: false,
      isBackTop: false
    }
  },
  computed: {
      shareStatus() {
          return this.$store.state.isShare
      }
  },
  mounted() {
    var that = this
    window.onscroll = function(e){
        var e = e;
        var scrolltop = document.documentElement.scrollTop || document.body.scrollTop;
        if(scrolltop > 200){
            that.isBackTop = true
        }else{
            that.isBackTop = false
        }
    }
  },
  methods: {
    backTop() {
      document.body.scrollTop = document.documentElement.scrollTop = 0
    },
    gotoHome() {
        let url = process.env.VUE_APP_HOST + 'a/home/' + localStorage.getItem('mallId')
        // wx.miniProgram.navigateTo({
        //   url: '/pages/index/index?q=' + url
        // })
        this.gotoMinApp(url)
    }
  }
}
</script>

<!-- Add "scoped" attribute to limit CSS to this component only -->
<style scoped lang="scss">

.back-top{
  width: 1.06rem;
  img{
    width: 100%;
  }
  position: fixed;
  right: 10px;
  bottom: 10px;
  z-index: 33;
}
.main{
    background: rgba(0, 0, 0, .5);
    width: 40px;
    height: 40px;
    border-radius: 50%;
    display: flex;
    justify-content: center;
    align-items: center;
    position: fixed;
    right: 10px;
    top: 80%;
    z-index: 1099;
    .img {
       width: 18px;
       height: 18px;
       img{
           width: 100%;
           height: 100%;
       } 
    }
}
</style>
