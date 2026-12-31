<template>
  <div class="alert" ref="alert">
    <div class="content">
      <div class="title" v-if="title">{{ title }}</div>
      <div class="title" v-if="subTitle">{{ subTitle }}</div>
      <div class="text-content" v-if="textContent">{{ textContent }}</div>
      <div><slot /></div>
      <div v-if="decText" class="dec-text">{{ decText }}</div>
      <div class="alert_btn-list">
        <div class="alert_btn cancel-alert_btn" @click="cancel">{{ cancelText }}</div>
        <div class="alert_btn" @click="success">
          {{ isDefault ? successText : successBtn }}
        </div>
      </div>
      <div class="close" v-if="isClose" @click="close">
        <img
          src="https://i1.mallcoo.cn/sp_mall/62q3h1f8-72ae-46c5-a07d-c5e864446d06.png"
          alt=""
        />
      </div>
    </div>
  </div>
</template>

<script>
function pre(event) {
  event.preventDefault()
}

export default {
  props: {
    msg: String,
    subTitle: String,
    isDefault: {
      type: Boolean,
      default: true,
    },
    successBtn: {
      type: String,
      default: '确认兑换',
    },
  },
  data() {
    return {
      title: '',
      textContent: '',
      cancelText: '再想想',
      successText: '确认兑换',
      isClose: false,
      decText: '',
    }
  },
  mounted() {
    document.documentElement.addEventListener('touchmove', pre, {
      passive: false,
    })
  },
  methods: {
    success() {
      if (this.resolve) {
        this.resolve('aaaa')
        this.$refs['alert'] &&
          this.$refs['alert'].remove &&
          this.$refs['alert'].remove()
      }
      this.$emit('success')
      this.end()
    },
    cancel() {
      if (this.reject) {
        this.reject(true)
        this.$refs['alert'] &&
          this.$refs['alert'].remove &&
          this.$refs['alert'].remove()
      }
      this.$emit('cancel')
      this.end()
    },
    close() {
      this.reject(false)
      this.$refs['alert'] &&
        this.$refs['alert'].remove &&
        this.$refs['alert'].remove()
      this.end()
    },
    end() {
      document.documentElement.removeEventListener('touchmove', pre, {
        passive: false,
      })
    },
  },
}
</script>

<!-- Add "scoped" attribute to limit CSS to this component only -->
<style scoped lang="scss">
.alert {
  position: fixed;
  left: 0;
  top: 0;
  background: rgba($color: #000000, $alpha: 0.5);
  width: 100%;
  height: 100%;
  z-index: 9;
  .dec-text {
    height: 0.4rem;
    font-family: PingFangSC-Regular;
    font-size: 0.28rem;
    color: #999999;
    letter-spacing: 0;
    text-align: center;
    font-weight: 400;
    margin-top: 0.35rem;
  }
  .content {
    padding: 0.48rem 0.32rem;
    background: #fff;
    position: absolute;
    left: 50%;
    top: 50%;
    transform: translate(-50%, -50%);
    border-radius: 0.16rem;
    min-width: 5.9rem;
    .text-content {
      font-family: PingFangSC-Regular;
      font-size: 0.32rem;
      color: #f5a323;
      text-align: center;
      line-height: 0.4rem;
      margin: 0.4rem 0 0 0;
    }
    .title {
      font-weight: 600;
      font-size: 0.3rem;
      color: #333333;
      letter-spacing: 0.0112rem;
      text-align: center;
      line-height: 0.44rem;
      // width: 4.18rem;
      margin: 0 auto;
    }
    .alert_btn-list {
      display: flex;
      justify-content: space-between;
      align-content: center;
      line-height: 0.32rem;
      .cancel-alert_btn {
        background: #f9f9f9;
        border: 0.02rem solid rgba(5, 5, 5, 0.1);
        border-radius: 0.4rem;
        color: #444444;
      }
    }
    .alert_btn {
      background-image: linear-gradient(90deg, #f5a623 0%, #ff722b 100%);
      border-radius: 0.4rem;
      padding: 0.24rem 0.62rem;
      margin: 0.64rem auto;
      margin-bottom: 0;
      text-align: center;
      //   width: 2.32rem;
      font-family: PingFangSC-Regular;
      font-size: 0.32rem;
      color: #ffffff;
      letter-spacing: 0;
      text-align: center;
    }
  }
}
.close {
  width: 0.5rem;
  height: 0.5rem;
  img {
    width: 80%;
  }
  position: absolute;
  right: 0.05rem;
  top: 0.1rem;
}
</style>
