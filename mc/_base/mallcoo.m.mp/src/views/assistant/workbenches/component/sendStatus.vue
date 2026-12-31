<template>
  <div>
    <div class="send_status" v-show="status == 'sending'">
      <div class="common-loading">
        <img class="chat-loading-common" src="../asset/loading.gif" />
      </div>
    </div>
    <div class="send_status" v-show="status === 'failed'">
      <img src="../asset/fail.png" class="chat-loading-common" />
    </div>
  </div>
</template>
<script>
export default {
  props: {
    status: {
      type: String,
      default: "success",
    },
  },
}
</script>
<style lang="scss" scoped>
.send_status {
  position: absolute;
  left: -25px;
  top: 50%;
  transform: translateY(-50%);
  width: 20px;
  height: 20px;
  img {
    width: 100%;
  }
}
</style>
