<template>
  <div>
    <div class="mask" v-if="isShow"></div>
    <div class="pop-amounttype-modal" :class="{ in: isShow }">
      <div class="pop-modal-title">选择金额类型</div>
      <div class="pop-modal-body">
        <div class="amount-type-list">
          <div
            class="amount-type-item"
            :class="{ 'amount-type-item--active': item.value === selectedId }"
            v-for="(item, index) in pickerItems"
            :key="index"
            @click.stop="handleSelectItem(item)"
          >
            <div class="name">
              {{ item.label }}
            </div>
            <div
              class="iconfont"
              :class="{
                'icon-check-o': item.value === selectedId,
                'icon-uncheck': item.value !== selectedId,
              }"
            ></div>
          </div>
        </div>
      </div>
      <div class="pop-modal-footer">
        <div class="bill-bottom-btns">
          <div class="bill-bottom-btn bill-bottom-btn--default" @click="handleCancel">
            取消
          </div>
          <div class="bill-bottom-btn marl7" @click="handleConfirm">确定</div>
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
      optionsData: null,
      selectedId: "",
      pickerItems: [],
    }
  },
  methods: {
    init(options) {
      this.optionsData = options
      this.pickerItems = options.pickerItems
      if (options.data) {
        this.selectedId = options.data
      }
      this.isShow = true
    },
    handleCancel() {
      if (this.optionsData && this.optionsData.cancel) {
        this.optionsData.cancel()
      }
      this.isShow = false
    },
    async handleConfirm() {
      if (!this.selectedId) return
      if (this.optionsData && this.optionsData.confirm) {
        await this.optionsData.confirm({ data: this.selectedId })
        this.isShow = false
      }
    },
    handleSelectItem(item) {
      this.selectedId = item.value
    },
  },
}
</script>

<style lang="scss" scoped>
.pop-amounttype-modal {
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
    text-align: center;
    font-weight: 500;
  }
  .pop-modal-body {
    padding: 5px 24px;
    max-height: 70vh;
    overflow-y: auto;
    -webkit-overflow-scrolling: touch;
  }
}

.amount-type-list {
  .amount-type-item {
    box-shadow: 0px 0px 4px 0px rgba(0, 0, 0, 0.15);
    background: #fff;
    border-radius: 8px;
    height: 70px;
    padding: 0 16px;
    display: flex;
    align-items: center;
    justify-content: space-between;
    & + .amount-type-item {
      margin-top: 10px;
    }
    .name {
      font-size: 16px;
      color: #333;
      font-weight: 500;
    }
    .iconfont {
      font-size: 22px;
      color: #cad5e2;
    }
    &--active {
      .iconfont {
        color: $theme-color;
      }
    }
  }
}

@media (min-width: 886px) {
  .pop-amounttype-modal {
    max-width: 618px;
  }
}
</style>
