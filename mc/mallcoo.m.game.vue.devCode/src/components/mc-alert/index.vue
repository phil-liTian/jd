<template>
  <transition name="fade">
    <div class="alert" ref="alert" v-if="show" @touchmove.stop="tc">
      <div :class="['content']">
        <div class="text">{{ text }}</div>
        <div class="btn" v-if="!disable" @click="_click">{{ btnText }}</div>
      </div>
    </div>
  </transition>
</template>

<script>
export default {
  props: {
    msg: String,
  },
  data() {
    return {
      show: false,
      text: '明天再来',
      ready: false,
      disable: false,
    }
  },
  mounted() {},
  watch: {
    show(val) {
      if (val) {
        let bg = document.createElement('div')
        bg.className = 'pop-all-bg'
        document.body.appendChild(bg)
        // document.documentElement.addEventListener('touchmove', pre, false);
      } else {
        document.querySelector('.pop-all-bg').remove()
        // document.documentElement.removeEventListener('touchmove', pre, false)
      }
    },
  },
  methods: {
    _click() {
      this.show = false

      if (this.resolve) {
        this.resolve('aaaa')
      }

      this.$refs['alert'] &&
        this.$refs['alert'].remove &&
        this.$refs['alert'].remove()
    },
    tc() {
      console.log(1)
    },
  },
}
</script>

<!-- Add "scoped" attribute to limit CSS to this component only -->
<style scoped lang="scss">
.fade-enter-active,
.fade-leave-active {
  transition: transform 0.3s;
}
.fade-enter, .fade-leave-to /* .fade-leave-active below version 2.1.8 */ {
  transform: scale(0);
}
.alert {
  position: fixed;
  left: 0;
  top: 0;
  // background: rgba($color: #000000, $alpha: .5);
  width: 100%;
  height: 100%;
  z-index: 9;
  .content {
    padding: 0.48rem;
    background: #fff;
    position: absolute;
    left: 50%;
    top: 50%;
    transform: translate(-50%, -50%);
    border-radius: 0.16rem;
    min-width: 5.9rem;
    transition: all 0.4s;
    display: flex;
    flex-direction: column;
    .text {
      font-weight: 600;
      font-size: 0.3rem;
      color: #333333;
      letter-spacing: 0.0112rem;
      text-align: center;
      line-height: 0.44rem;
      width: 4.18rem;
      margin: 0 auto;
    }
    .btn {
      background-image: linear-gradient(90deg, #f5a623 0%, #ff722b 100%);
      border-radius: 0.4rem;
      padding: 0.24rem 0.64rem;
      margin: 0.64rem auto;
      margin-bottom: 0;
      text-align: center;
      // width: 2.32rem;
      font-family: PingFangSC-Regular;
      font-size: 0.32rem;
      color: #ffffff;
      letter-spacing: 0;
      text-align: center;
      line-height: 0.32rem;
      display: inline-block;
    }
  }
  // .ready{
  //   transform: translate(-50%, -50%);
  // }
}
</style>
