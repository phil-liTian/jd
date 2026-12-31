<template>
  <div>
    <div class="mask" v-if="isShow"></div>
    <div class="pop-ticket-sample-modal" :class="{ in: isShow }">
      <div class="pop-modal-title">{{ title }}<span class="link" @click="handleCopy">复制图片地址</span></div>
      <div class="pop-modal-body">
        <img class="ticket-sample-img" :src="imgUrl" mode="widthFix" />
      </div>
      <div class="pop-modal-footer">
        <div class="bill-bottom-btns">
          <div class="bill-bottom-btn bill-bottom-btn--default" @click="handleClose">
            关闭
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import common from "@/utils/common"
export default {
  data() {
    return {
      isShow: false,
      title: "",
      imgUrl: "",
    }
  },
  methods: {
    init(options) {
      this.title = options.title || "查看票样"
      this.imgUrl = options.imgUrl || ""
      this.isShow = true
    },
    handleClose() {
      this.isShow = false
    },
    handleCopy() {
      common.clipboardData(this.imgUrl)
    },
  },
}
</script>

<style lang="scss" scoped>
.pop-ticket-sample-modal {
  position: fixed;
  left: 0;
  width: 100%;
  bottom: 0;
  background: #fff;
  border-radius: 10.5px 10.5px 0 0;
  z-index: 101;
  transform: translateY(100%);
  transition: all 0.3s ease-in-out;
  &.in {
    transform: translateY(0);
  }
  .pop-modal-title {
    padding: 16px 0;
    font-size: 16px;
    color: #444;
    letter-spacing: 0;
    font-weight: 500;
    display: flex;
    align-items: center;
    justify-content: center;
    .link {
      font-weight: normal;
      font-size: 12px;
      color: $theme-color;
    }
  }
  .pop-modal-body {
    padding: 5px 24px;
    min-height: 200px;
    max-height: 70vh;
    overflow-y: auto;
    -webkit-overflow-scrolling: touch;
    .ticket-sample-img {
      width: 100%;
      display: block;
    }
  }
}

@media (min-width: 886px) {
  .pop-ticket-sample-modal {
    max-width: 618px;
  }
}
</style>
