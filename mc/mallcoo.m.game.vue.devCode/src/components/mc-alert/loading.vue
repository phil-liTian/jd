<template>
  <div class="alert" ref="alert" v-if="show">
    <div class="loadingALL">
      <!-- <svg version="1.1" id="L1" xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink" x="0px" y="0px" viewBox="0 0 100 100" enable-background="new 0 0 100 100" xml:space="preserve">
                <circle fill="none" stroke="#fff" stroke-width="6" stroke-miterlimit="15" stroke-dasharray="14.2472,14.2472" cx="50" cy="50" r="47">
                    <animateTransform attributeName="transform" attributeType="XML" type="rotate" dur="5s" from="0 50 50" to="360 50 50" repeatCount="indefinite"></animateTransform>
                </circle>
                <circle fill="none" stroke="#fff" stroke-width="1" stroke-miterlimit="10" stroke-dasharray="10,10" cx="50" cy="50" r="39">
                    <animateTransform attributeName="transform" attributeType="XML" type="rotate" dur="5s" from="0 50 50" to="-360 50 50" repeatCount="indefinite"></animateTransform>
                </circle>
                <g fill="#fff">
                    <rect x="30" y="35" width="5" height="30">
                        <animateTransform attributeName="transform" dur="1s" type="translate" values="0 5 ; 0 -5; 0 5" repeatCount="indefinite" begin="0.1"></animateTransform>
                    </rect>
                    <rect x="40" y="35" width="5" height="30">
                        <animateTransform attributeName="transform" dur="1s" type="translate" values="0 5 ; 0 -5; 0 5" repeatCount="indefinite" begin="0.2"></animateTransform>
                    </rect>
                    <rect x="50" y="35" width="5" height="30">
                        <animateTransform attributeName="transform" dur="1s" type="translate" values="0 5 ; 0 -5; 0 5" repeatCount="indefinite" begin="0.3"></animateTransform>
                    </rect>
                    <rect x="60" y="35" width="5" height="30">
                        <animateTransform attributeName="transform" dur="1s" type="translate" values="0 5 ; 0 -5; 0 5" repeatCount="indefinite" begin="0.4"></animateTransform>
                    </rect>
                    <rect x="70" y="35" width="5" height="30">
                        <animateTransform attributeName="transform" dur="1s" type="translate" values="0 5 ; 0 -5; 0 5" repeatCount="indefinite" begin="0.5"></animateTransform>
                    </rect>
                </g>
            </svg>   -->
      <svg viewBox="25 25 50 50" class="circular">
        <circle cx="50" cy="50" r="15" fill="none" class="path"></circle>
      </svg>
      <div class="text">{{ text }}</div>
    </div>
  </div>
</template>

<script>
export default {
  props: {
    msg: String,
  },
  data() {
    return {
      show: false,
      text: '加载中',
      ready: false,
    }
  },
  methods: {
    showLoading(obj) {
      this.loading = obj
      this.show = true
    },
    hideLoading() {
      this.show = false

      if (this.resolve) {
        this.resolve('aaaa')
      }

      this.$refs['alert'] &&
        this.$refs['alert'].remove &&
        this.$refs['alert'].remove()
      this.closeLoading()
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
  .loadingALL {
    width: 1.2rem;
    height: 1.2rem;
    padding: 0.2rem;
    box-sizing: content-box;
    position: absolute;
    background: rgba($color: #000000, $alpha: 0.5);
    left: 50%;
    top: 40%;
    display: flex;
    align-items: center;
    justify-content: center;
    transform: translate(-50%, -50%);
    border-radius: 0.15rem;
    flex-direction: column;
    color: #fff;
    font-size: 0.28rem;
    .text {
      margin-top: 0.1rem;
    }
  }
}
.circular {
  height: 42px;
  width: 42px;
  animation: loading-rotate 2s linear infinite;
}
.path {
  animation: loading-dash 1.5s ease-in-out infinite;
  stroke-dasharray: 90, 150;
  stroke-dashoffset: 0;
  stroke-width: 4;
  stroke: #fff;
  stroke-linecap: round;
}
.btn {
  width: 300px;
  height: 40px;
  border: 1px solid red;
}
@keyframes loading-dash {
  0% {
    stroke-dasharray: 1, 200;
    stroke-dashoffset: 0;
  }
  50% {
    stroke-dasharray: 90, 150;
    stroke-dashoffset: -40px;
  }
  100% {
    stroke-dasharray: 90, 150;
    stroke-dashoffset: -120px;
  }
}
@keyframes loading-rotate {
  100% {
    transform: rotate(1turn);
  }
}
</style>
