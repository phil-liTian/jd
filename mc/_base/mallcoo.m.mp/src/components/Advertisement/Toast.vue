<template>
  <div v-if="toastData.show">
    <div v-if="toastData.mask" class="errortip-mask" @touchmove.stop.prevent></div>
    <div class="errortip" @touchmove.stop.prevent>{{ toastData.title }}</div>
  </div>
</template>

<script>
export default {
  name: 'Toast',
  data() {
    return {
      toastData: {
        title: '',
        show: false,
        mask: false,
        duration: 2000,
      },
    }
  },
  created() {
    this.bus.$on('toast', (data = {}) => {
      if (Object.keys(data).length) {
        data.show = true
      } else {
        data.show = false
      }
      this.toastData = { ...this.toastData, ...data }
      if (this.toastData.duration) {
        setTimeout(() => {
          this.toastData.show = false
          if (typeof data.success === 'function') {
            data.success()
          }
        }, this.toastData.duration)
      }
    })
  },
}
</script>

<style lang="scss">
@import '~@/assets/advertisement/css/variables';
.errortip {
  background: rgba(#000, 0.7);
  text-align: center;
  color: #fff;
  border-radius: 5px;
  padding: 10px;
  position: fixed;
  bottom: 100px;
  max-width: 200px;
  word-break: break-all;
  left: 50%;
  transform: translate(-50%, 0);
  z-index: 1100;
}
.errortip-mask {
  position: fixed;
  left: 0;
  top: 0;
  right: 0;
  bottom: 0;
  z-index: 1009;
}
</style>
