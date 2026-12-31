<template>
  <div class="bill-loading" :class="{ in: isShow }" @touchmove.stop.prevent>
    <div class="bill-loading-inner">
      <div class="loading-icon">
        <div class="dot"></div>
        <div class="dot"></div>
      </div>
      <div v-if="progress1 !== 100" class="loading-bar-desc">
        正在上传...
      </div>
      <div v-if="progress1 === 100" class="loading-bar-desc">
        正在识别...
      </div>
      <div class="loading-bar">
        <div class="loading-bar-line">
          <div class="loading-bar-line--inner" :style="'width:' + progress1 + '%'"></div>
          <div class="loading-bar-text">上传</div>
        </div>
        <div class="loading-bar-line">
          <div class="loading-bar-line--inner" :style="'width:' + progress2 + '%'"></div>
          <div class="loading-bar-text">识别</div>
        </div>
      </div>
    </div>
  </div>
</template>
<script>
let lastFrameTime = 0

export default {
  data() {
    return {
      isShow: false,
      progress1: 0,
      progress2: 0,
      isCompleted1: false,
      isCompleted2: false,
      id: null,
    }
  },
  methods: {
    start({ step, target = 80, duration = 3000 }) {
      if (step === 1) {
        this.progress1 = 0
        this.progress2 = 0
      }
      this.isShow = true
      this.animateProgress({ step, target, duration })
        .then(() => {
          this.abortAnimationFrame(this.id)
        })
        .catch(error => {
          console.error('Progress error', error)
        })
    },
    end({ step, close = false }) {
      this.abortAnimationFrame(this.id)
      if (step === 1) {
        this.isCompleted1 = true
        this.progress1 = 100
        if (close) {
          window.setTimeout(() => {
            this.isShow = false
          }, 100)
        }
      } else if (step === 2) {
        this.isCompleted2 = true
        this.progress2 = 100
        window.setTimeout(() => {
          this.isShow = false
        }, 100)
      }
    },
    abortAnimationFrame(id) {
      if (id) {
        window.clearTimeout(id)
        id = null
      }
    },
    doAnimationFrame(callback) {
      const currTime = new Date().getTime()
      const timeToCall = Math.max(0, 16 - (currTime - lastFrameTime))
      let id = window.setTimeout(() => {
        callback(currTime + timeToCall)
      }, timeToCall)
      lastFrameTime = currTime + timeToCall
      return id
    },
    animateProgress({ step, target, duration }) {
      return new Promise(resolve => {
        const end = target
        const startTime = Date.now()

        const doAnimation = () => {
          const elapsed = Date.now() - startTime
          let progress = Math.min(elapsed / duration, 1)
          let progressWait = target / 100

          if (step === 1) {
            if (progress >= progressWait) {
              if (!this.isCompleted1) {
                progress = progressWait
              }
            }
            let start = this.progress1
            this.progress1 = Math.round(start + (end - start) * progress)
          } else if (step === 2) {
            if (progress >= progressWait) {
              if (!this.isCompleted2) {
                progress = progressWait
              }
            }
            let start = this.progress2
            this.progress2 = Math.round(start + (end - start) * progress)
          }

          if (progress === 1 || progress === progressWait) {
            resolve()
          } else if ((step === 1 && this.isCompleted1) || (step == 2 && this.isCompleted2)) {
            resolve()
          } else {
            this.id = this.doAnimationFrame(doAnimation)
          }
        }

        if (step === 1) {
          this.id = this.doAnimationFrame(doAnimation)
        } else if (step === 2) {
          this.id = this.doAnimationFrame(doAnimation)
        }
      })
    },
  },
}
</script>
<style lang="scss">
.bill-loading {
  position: fixed;
  top: 50%;
  left: 50%;
  width: 100%;
  height: 100%;
  transform: translate(-50%, -50%);
  z-index: 1000;
  display: none;
  align-items: center;
  justify-content: center;
  background: rgba(#000, 0.5);
  &.in {
    display: flex;
  }
}
.bill-loading-inner {
  .loading-icon {
    display: flex;
    align-items: center;
    justify-content: center;
    width: 112px;
    height: 18px;
    .dot {
      display: inline-block;
      width: 18px;
      height: 18px;
      background-color: #fff;
      border-radius: 50%;
      animation: loaderAnimation 1s infinite ease-in-out alternate;
    }

    .dot:nth-child(2) {
      margin-left: 6px;
      animation-delay: 0.5s;
    }
  }
  .loading-bar-desc {
    margin-top: 10px;
    font-size: 12px;
    color: #fff;
    text-align: center;
  }
  .loading-bar {
    margin-top: 8px;
    width: 112px;
    height: 6px;
    border-radius: 3px;
    background: #fff;
    .loading-bar-line {
      position: relative;
      display: inline-block;
      vertical-align: top;
      height: 100%;
      height: 6px;
      box-sizing: border-box;
      .loading-bar-text {
        margin-top: 5px;
        width: 100%;
        position: relative;
        font-size: 10px;
        color: #fff;
        padding: 5px 0;
        text-align: center;
        box-sizing: border-box;
        white-space: nowrap;
        &::before {
          content: '';
          position: absolute;
          left: 0;
          top: 0;
          transform: translateY(-50%);
          width: 100%;
          height: 6px;
          border-width: 0 1px 0 1px;
          border-color: #fff;
          border-style: solid;
          box-sizing: border-box;
        }
        & + .loading-bar-text {
          &::before {
            border-left: 0;
          }
        }
        &::after {
          content: '';
          position: absolute;
          left: 0;
          top: 0;
          width: 100%;
          height: 1px;
          background: #fff;
          box-sizing: border-box;
        }
      }
      &:nth-child(1) {
        width: 92px;
      }
      &:nth-child(2) {
        width: 20px;
      }
      .loading-bar-line--inner {
        height: 6px;
      }
      &:nth-child(1) {
        .loading-bar-line--inner {
          background: #439eff;
          border-radius: 3px 0 0 3px;
        }
      }
      &:nth-child(2) {
        .loading-bar-line--inner {
          background: #67c23a;
          border-radius: 0 3px 3px 0;
        }
      }
    }
  }
}

@keyframes loaderAnimation {
  0% {
    transform: scale(0.63);
    background: #fff;
  }
  50% {
    transform: scale(1);
    background: #439eff;
  }
  100% {
    transform: scale(0.63);
    background: #fff;
  }
}
</style>
