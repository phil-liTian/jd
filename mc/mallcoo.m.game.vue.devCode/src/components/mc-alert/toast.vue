<template>
  <transition name="fade">
    <div :class="['content', 'toast']" ref="alert" v-if="ready">
      <div class="text">{{ text }}</div>
      <!-- <div class="btn" @click="_click">知道了</div> -->
    </div>
  </transition>
</template>

<script>
export default {
  props: {
    msg: String,
  },
  computed: {
    a () {
      return store.state.jifenText
    },
  },
  data () {
    return {
      show: false,
      text: '请在兑奖有效期内至“我的兑奖”页面查填写兑奖信息',
      ready: false,
    }
  },
  created () { },
  mounted () {
    this.ready = true
    var timer = setTimeout(() => {
      clearTimeout(timer)
      this.$refs['alert'] &&
        this.$refs['alert'].remove &&
        this.$refs['alert'].remove()
    }, 1500)
  },
  methods: {
    _click () {
      //   this.show = false
      //   this.$refs['alert'].remove()
    },
  },
}
</script>

<!-- Add "scoped" attribute to limit CSS to this component only -->
<style scoped lang="scss">
// .fade-enter-active, .fade-leave-active {
//   transition: bottom 1.3s;
//   top: 30%;
// }
// .fade-enter, .fade-leave-to /* .fade-leave-active below version 2.1.8 */ {
//   top: -10%;
// }
.content {
  background: #fff;
  position: fixed;
  left: 50%;
  transform: translateX(-50%);
  top: 30%;
  border-radius: 0.16rem;
  max-width: 4.28rem;
  transition: all 0.4s;
  padding: 0.21rem 0.32rem;
  background: rgba($color: #000000, $alpha: 0.7);
  border-radius: 0.36rem;
  z-index: 4;

  .text {
    text-align: center;
    font-family: PingFangSC-Regular;
    font-size: 14px;
    color: #ffffff;
    text-align: center;
    line-height: 0.36rem;
    word-wrap: break-word;
  }

  .btn {
    background-image: linear-gradient(90deg, #f5a623 0%, #ff722b 100%);
    border-radius: 0.4rem;
    padding: 0.24rem 0.64rem;
    margin: 0.64rem auto;
    margin-bottom: 0;
    text-align: center;
    width: 2.32rem;
    font-family: PingFangSC-Regular;
    font-size: 0.32rem;
    color: #ffffff;
    letter-spacing: 0;
    text-align: center;
    line-height: 0.32rem;
  }
}

// .ready{
//   transform: translate(-50%, -50%);
// }</style>
