<template>
  <div class="search-control">
    <div :class="['search-inner', { 'search-inner-disabled': inputs == '' }]">
      <div class="search-box">
        <input class="input" type="text" v-model.trim="inputs" :placeholder="props.pliaceholder" @input="handleInput" @blur="handleBlur" @focus="handleFocus" />
        <div :class="['search-clearbtn', { 'search-clearbtn--hide': !showClearBtn }]" @click="handleClearInput">
          <span class="icon icon-clear"></span>
        </div>
      </div>
      <div class="search-btn" @click="handleSearch">搜索</div>
    </div>
  </div>
</template>
<script setup lang="ts">
import { showToast } from '@nutui/nutui'

const props = defineProps({
  inputVlaue: {
    type: String,
    default: '',
  },
  pliaceholder: {
    type: String,
    default: '请输入',
  },
})
const inputs = ref(props.inputVlaue)
const emits = defineEmits(['makesure'])
const showClearBtn = ref(false)
function handleSearch() {
  if (inputs.value !== '') {
    emits('makesure', inputs.value)
  } else {
    showToast.fail('请输入搜索内容')
  }
}
function handleInput(e: any) {
  if (e.target.value === '') {
    showClearBtn.value = false
    emits('makesure', inputs.value)
  } else {
    showClearBtn.value = true
  }
}
function handleBlur() {
  if (inputs.value === '') {
    showClearBtn.value = false
  }
}
function handleFocus() {
  if (inputs.value !== '') {
    showClearBtn.value = true
  }
}
function handleClearInput() {
  inputs.value = ''
  showClearBtn.value = false
  emits('makesure', inputs.value)
}
</script>
<style lang="scss" scoped>
.search-control {
  .search-inner {
    display: flex;
    align-items: center;
    border-radius: 24px;
    padding: 6px;
    background: #fff;
    border: 1px solid $theme-color;

    .search-box {
      flex: 1;
      display: flex;
      align-items: center;

      .input {
        flex: 1;
        font-size: 13px;
        padding: 6px;
      }

      .search-clearbtn {
        padding: 2px 6px 2px 4px;

        &--hide {
          visibility: hidden;
        }

        .icon {
          font-size: 18px;
          color: rgba(#000, 0.2);
        }
      }
    }

    .search-btn {
      border-radius: 18px;
      width: 56px;
      height: 28px;
      line-height: 28px;
      text-align: center;
      font-size: 12px;
      color: #fff;
      background: #38adff;
    }

    &-disabled {
      .search-btn {
        background: #d8d8d8;
      }
    }
  }
}
</style>
