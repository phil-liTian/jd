<template>
  <div v-if="loading.show">
    <div v-if="loading.mask" class="loadnew-mask" @touchmove.stop.prevent></div>
    <div class="loadnew" @touchmove.stop.prevent>
      <div v-if="loading.title" class="loadon-text">{{ loading.title }}</div>
    </div>
  </div>
</template>

<script>
export default {
  name: "Loading",
  data() {
    return {
      loading: {
        show: false,
        title: "",
        mask: false
      }
    }
  },
  created() {
    this.bus.$on("loading", (data = {}) => {
      if (Object.keys(data).length) {
        data.show = true
      } else {
        data.show = false
      }
      this.loading = { ...this.loading, ...data }
    })
  }
}
</script>

<style lang="scss">
@import "~@/assets/advertisement/css/variables";
.loadnew {
  position: fixed;
  top: 50%;
  left: 50%;
  width: 110px;
  padding: 55px 15px 15px;
  transform: translate(-50%, -50%);
  border-radius: 8px;
  animation: fadeIn 0.5s ease-in-out;
  font-size: 14px;
  color: #999;
  background: rgba(#000, 0.7) url("https://i1.mallcoo.cn/sp_mall/65k4bc59-f437-4c28-bbb0-b75583a1ec55.gif") no-repeat center 15px / 40px auto;
  z-index: 1008;
  .loadon-text {
    margin-top: 10px;
    text-align: center;
    word-break: break-all;
  }
}
.loadnew-mask {
  position: fixed;
  top: 0;
  left: 0;
  width: 100%;
  height: 100%;
  z-index: 1007;
  background: rgba(#000, 0.5);
}
</style>
