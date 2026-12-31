<template>
  <div>
    <!-- 圈店备注 -->
    <div class="mask" v-if="isShow"></div>
    <div class="pop-remark-modal" :class="{ in: isShow }">
      <div class="pop-modal-title">圈店备注</div>
      <div class="pop-modal-body">
        <textarea
          v-model.trim="remark"
          type="text"
          class="remark-textarea"
          placeholder="备注内容（最多录入150字）"
          placeholder-class="input-placeholder"
          maxlength="150"
          cursor-spacing="150"
          fixed
        ></textarea>
      </div>
      <div class="pop-modal-footer">
        <div class="bill-bottom-btns">
          <div class="bill-bottom-btn bill-bottom-btn--default" @click="handleCancel">取消</div>
          <div class="bill-bottom-btn marl7" @click="handleConfirm">保存</div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
export default {
  data() {
    return {
      isShow: false,
      remark: "",
      optionsData: null,
    }
  },
  methods: {
    init(options) {
      this.optionsData = options
      this.remark = options.remark
      this.isShow = true
    },
    handleCancel() {
      if (this.optionsData.cancel) {
        this.optionsData.cancel()
      }
      this.isShow = false
    },
    async handleConfirm() {
      if (this.remark === "") {
        this.$toast("输入圈店备注不能为空")
        return
      }
      if (this.optionsData.confirm) {
        await this.optionsData.confirm({ remark: this.remark })
        this.isShow = false
      }
    },
  },
}
</script>

<style lang="scss" scoped>
.pop-remark-modal {
  position: fixed;
  left: 50%;
  width: 100%;
  bottom: 0;
  background: #fff;
  border-radius: 10px 10px 0 0;
  z-index: 101;
  transform: translateX(-50%) translateY(100%);
  transition: all 0.3s ease-in-out;
  &.in {
    transform: translateX(-50%) translateY(0);
  }
  .pop-modal-title {
    padding: 16px 0;
    font-size: 16px;
    color: #444;
    letter-spacing: 0;
    text-align: center;
    font-weight: 500;
  }
  .pop-modal-body {
    margin: 5px 24px;
    .remark-textarea {
      border-radius: 8px;
      background: #f4f4f4;
      width: 100%;
      height: 235px;
      padding: 10px;
      font-size: 14px;
      color: #444;
      border-color: #ddd;
      border-radius: 3px;
    }
  }
}

@media (min-width: 886px) {
  .pop-remark-modal {
    max-width: 618px;
  }
}

.bill-type-list {
  .bill-type-item {
    background: #f7f7f7;
    border-radius: 8px;
    height: 50px;
    padding: 0 16px;
    display: flex;
    align-items: center;
    justify-content: space-between;
    & + .bill-type-item {
      margin-top: 10px;
    }
    .name {
      font-size: 16px;
      color: #333333;
    }
    .iconfont {
      font-size: 16px;
      background: #fff;
      border-radius: 100%;
      overflow: hidden;
    }
    &--active {
      .iconfont {
        background: none;
        color: $theme-color;
      }
    }
  }
}
</style>