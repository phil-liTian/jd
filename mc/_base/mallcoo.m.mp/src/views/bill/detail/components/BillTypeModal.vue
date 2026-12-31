<template>
  <div>
    <div class="mask" v-if="isShow"></div>
    <div class="pop-billtype-modal" :class="{ in: isShow }">
      <div class="pop-modal-title">配置可识别的票据类型</div>
      <div class="pop-modal-body">
        <div class="bill-type-list">
          <div
            class="bill-type-item"
            :class="{ 'bill-type-item--active': item.selected }"
            v-for="(item, index) in pickerItems"
            :key="index"
            @click.stop="toggleClickItem(index)"
          >
            <div class="name">
              {{ item.label }}
            </div>
            <div
              class="iconfont"
              :class="{
                'icon-check-o': item.selected,
                'icon-uncheck': !item.selected,
              }"
            ></div>
          </div>
        </div>
      </div>
      <div class="pop-modal-footer">
        <div class="bill-bottom-btns">
          <div class="bill-bottom-btn bill-bottom-btn--default" @click="handleCancel">取消</div>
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
      selectType: [],
      pickerItems: [],
    }
  },
  mounted() {},
  methods: {
    init(options) {
      this.optionsData = options
      const pickerItemsConfig = [...options.pickerItems]
      pickerItemsConfig.forEach(item => {
        if (options.data.includes(item.value)) {
          item.selected = true
        } else {
          item.selected = false
        }
      })
      this.pickerItems = pickerItemsConfig
      this.isShow = true
    },
    handleCancel() {
      if (this.optionsData.cancel) {
        this.optionsData.cancel()
      }
      this.isShow = false
    },
    async handleConfirm() {
      const filterData = this.pickerItems.filter(item => item.selected).map(item => item.value)
      if (!filterData.length) {
        this.$toast("请配置可识别票据类型")
        return
      }
      if (this.optionsData.confirm) {
        await this.optionsData.confirm({ data: filterData })
        this.isShow = false
      }
    },
    toggleClickItem(index) {
      this.pickerItems[index].selected = !this.pickerItems[index].selected
      this.pickerItems = [...this.pickerItems]
    },
  },
}
</script>

<style lang="scss" scoped>
.pop-billtype-modal {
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
    padding: 5px 24px;
    min-height: 60vh;
    max-height: 70vh;
    overflow-y: auto;
    -webkit-overflow-scrolling: touch;
  }
}

@media (min-width: 886px) {
  .pop-billtype-modal {
    max-width: 618px;
  }
}

.bill-type-list {
  .bill-type-item {
    box-shadow: 0px 0px 4px 0px rgba(0, 0, 0, 0.15);
    background: #fff;
    border-radius: 8px;
    height: 70px;
    padding: 0 16px;
    display: flex;
    align-items: center;
    justify-content: space-between;
    & + .bill-type-item {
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
</style>
