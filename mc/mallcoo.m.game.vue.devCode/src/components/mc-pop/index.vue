<template>
  <transition name="fade">
    <div class="alert" ref="alert" v-if="visible" @touchmove.stop.prevent>
      <div class="content">
        <div class="text">{{ title }}</div>
        <div><slot></slot></div>
        <div class="btn" v-if="msg" @click="_click">{{ msg }}</div>
        <div class="close" @click="close">
          <img
            src="https://i1.mallcoo.cn/sp_mall/67m8u93f-cf42-4a19-be0a-53b087c23391.png"
            alt=""
          />
        </div>
        <div class="logo-img" v-if="showImg">
          <img
            src="https://i1.mallcoo.cn/sp_mall/64wcraa7-bb98-471d-a391-949d239ad445.png"
            alt=""
          />
        </div>
        <!-- <div class="radio-img" v-if="showImg"></div> -->
      </div>
    </div>
  </transition>
</template>

<script>
function pre(event) {
  event.preventDefault()
  event.stopPropagation()
}
export default {
  props: {
    msg: String,
    title: String,
    visible: Boolean,
    showImg: {
      type: Boolean,
      default: false
    }
  },
  watch: {
    visible(val) {
      if (val) {
        let bg = document.createElement('div')
        bg.className = 'pop-all-bg'
        document.body.appendChild(bg)
        // document.documentElement.addEventListener('touchmove', pre, {passive: false});
      } else {
        document.querySelector('.pop-all-bg').remove()
        // document.documentElement.removeEventListener('touchmove', pre, {passive: false})
      }
    }
  },
  data() {
    return {
      text: '明天再来'
    }
  },
  methods: {
    _click() {
      this.$emit('_click')
    },
    close() {
      this.$emit('update:visible', false)
      this.$emit('close')
    }
  }
}
</script>

<!-- Add "scoped" attribute to limit CSS to this component only -->
<style scoped lang="scss">
.logo-img {
  position: absolute;
  right: -0.72rem;
  top: -1.3rem;
  width: 3rem;
  img {
    width: 100%;
  }
}
.radio-img {
  width: 0.5rem;
  height: 1rem;
  background-image: linear-gradient(201deg, #8ee765 0%, #46e07f 97%);
  border-radius: 0.5rem 0 0 0.5rem;
  position: absolute;
  top: 20%;
  left: -0.5rem;
  z-index: 97;
}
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
    padding: 0.56rem 0.32rem 0.48rem 0.32rem;
    background: #fff;
    position: absolute;
    left: 50%;
    top: 50%;
    transform: translate(-50%, -80%);
    border-radius: 0.16rem;
    min-width: 5.9rem;
    z-index: 99;
    .text {
      letter-spacing: 0.0112rem;
      text-align: center;
      width: 4.18rem;
      margin: 0 auto;
      font-family: PingFangSC-Regular;
      font-size: 0.36rem;
      color: #000000;
      text-align: center;
      line-height: 0.36rem;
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
    }
    .close {
      width: 0.8rem;
      height: 0.8rem;
      position: absolute;
      left: 50%;
      transform: translateX(-50%);
      bottom: -1.68rem;
      img {
        width: 100%;
      }
    }
  }
}
</style>
