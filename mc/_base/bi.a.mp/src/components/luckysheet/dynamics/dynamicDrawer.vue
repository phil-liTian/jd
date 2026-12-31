<template>
  <div class="dynamic-main">
    <h3>动态属性</h3>
    <component :key="componentKey" :is="temps[selectedType]" :ref="(el: any) => setRef(el, selectedType)" :propItemInfo="itemInfo" @update="save"></component>
    <div v-if="!temps[selectedType]" style="font-size: 14px; text-align: center; padding-top: 10px; color: #a8abb2">暂无配置项</div>
  </div>
</template>

<script setup lang="ts">
import { ref, toRefs, reactive, onMounted, computed, inject, watch } from 'vue'
import COMMON from './COMMON.vue'
import HOOK from './HOOK.vue'
import LOOKUP from './LOOKUP.vue'
import GRANDTOTAL from './GRANDTOTAL.vue'
import SUBTOTAL from './SUBTOTAL.vue'
import CALCULATE from './CALCULATE.vue'

/**
 * 单元格动态属性
 *
 */

const temps: any = {
  COMMON: COMMON,
  HOOK: HOOK,
  LOOKUP: LOOKUP,
  GRANDTOTAL: GRANDTOTAL,
  SUBTOTAL: SUBTOTAL,
  CALCULATE: CALCULATE,
}
// 注入响应式的值
const selectCellInfo = inject('selectCellInfo')

const props = defineProps<{}>()
const emit = defineEmits(['submit'])

// 组件 refs
const refs: any = reactive({
  LOOKUP: ref(null),
})
const setRef = (el: any, type: string) => {
  if (el) {
    refs[type] = el
  }
}

const componentKey = ref(0)
const selectedType = ref('')
const itemInfo = ref()
const initInfo = () => {
  const { cell } = selectCellInfo.value
  if (cell && cell.myv) {
    const myv = JSON.parse(cell.myv)
    if (myv.formulaSettings) {
      if (myv.formulaSettings.type == 'HOOK') {
        if (myv.formulaSettings.parameter && myv.formulaSettings.parameter.alias) {
          selectedType.value = myv.formulaSettings.type
        } else {
          selectedType.value = 'COMMON'
        }
      } else {
        selectedType.value = myv.formulaSettings.type
      }
    } else {
      selectedType.value = ''
    }
    itemInfo.value = myv.dynamicSettings
  } else if (cell && cell.v && !cell.myv) {
    selectedType.value = 'COMMON'
  } else {
    selectedType.value = ''
  }
}

const save = async () => {
  const formulaVal = selectedType.value ? await refs[selectedType.value].exportParam() : ''
  if (!formulaVal) return
  emit('submit', formulaVal)
}
watch(
  () => selectCellInfo.value.position,
  (newLen, oldLen) => {
    initInfo()
    componentKey.value++
  },
  { deep: true },
)
onMounted(() => {
  initInfo()
})
</script>

<style lang="scss" scoped>
.dynamic-main {
  padding: 10px 10px 20px;
  h3 {
    border-bottom: 1px solid #ebeef5;
    padding-bottom: 5px;
    margin-bottom: 5px;
    font-size: 14px;
  }
}
</style>
<style lang="scss">
.dynamic-item {
  display: flex;
  padding-top: 5px;
  > label {
    display: inline-block;
    width: 65px !important;
    text-align: right;
    padding-top: 1px;
    font-size: 14px;
    margin-right: 8px;
    padding-top: 6px;
    line-height: 20px;
  }
  .el-radio-group {
    display: block;
    .el-radio {
      display: flex;
      height: 32px;
      line-height: 32px;
      font-size: 14px;
      .el-radio__label {
        font-size: 14px;
      }
    }
    .radio-r {
      margin-left: 20px;
      .el-input {
        width: 100px;
        margin-left: 10px;
        font-size: 14px;
      }
    }
  }
  .el-checkbox {
    height: 32px;
    display: flex;
    align-items: center;
    .el-checkbox__label {
      font-size: 14px;
      line-height: 32px;
    }
  }
  .checkbox-r {
    display: flex;
    justify-content: space-between;
    align-items: center;
    font-size: 14px;
    .el-input {
      width: 70px;
      margin-left: 10px;
      margin-bottom: 0;
      font-size: 14px;
    }
  }
  .el-switch {
    margin-right: 10px;
    height: 32px;
  }
  .el-input {
    flex: 1;
    .el-input__wrapper {
      font-size: 14px;
    }
    ::placeholder {
      font-size: 14px;
    }
  }
  i.iconwenhao4 {
    color: #adb5bd;
    height: 30px;
    line-height: 30px;
  }
}
</style>
