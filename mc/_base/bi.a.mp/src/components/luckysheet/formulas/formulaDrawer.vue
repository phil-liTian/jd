<template>
  <div :key="componentKey" class="formula-main">
    <template v-if="formulaVisible">
      <h3>选择函数</h3>
      <div class="formula-list">
        <div class="formula-item" v-for="item in formulaList" :key="item.type" @click="check(item)">
          <span>{{ item.name }}</span>
          <p>{{ item.content }}</p>
        </div>
      </div>
    </template>
    <template v-if="selectedType && temps[selectedType] && editFormulaVisible">
      <h3>编辑公式</h3>
      <component :is="temps[selectedType]" :ref="(el: any) => setRef(el, selectedType)" :propFormulasInfo="itemInfo" @update="save"></component>
    </template>
  </div>
</template>

<script setup lang="ts">
import { ref, toRefs, reactive, onMounted, computed, inject, watch } from 'vue'
import { formulaList } from '@/jsondatas/cnChartData'
import LOOKUP from './LOOKUP.vue'
import SUBTOTAL from './SUBTOTAL.vue'
import GRANDTOTAL from './GRANDTOTAL.vue'
import CALCULATE from './CALCULATE.vue'

/**
 * 单元格公式函数
 *
 */

const temps: any = {
  LOOKUP: LOOKUP,
  SUBTOTAL: SUBTOTAL,
  GRANDTOTAL: GRANDTOTAL,
  CALCULATE: CALCULATE,
}
// 注入响应式的值
const selectCellInfo = inject('selectCellInfo')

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

/*------------------------------------ 选择函数 start --------------------------------------------*/
// 单元格空或不空 但是v空且不等于0时
let formulaVisible = ref(false)
const selectedType: any = ref('')
const check = (item) => {
  selectedType.value = item.type
  formulaVisible.value = false
  editFormulaVisible.value = true
  setTimeout(() => {
    const formulaVal = selectedType.value ? refs[selectedType.value] && refs[selectedType.value].exportInitParam() : ''
    emit('submit', formulaVal)
  }, 100)
}
/*------------------------------------ 选择函数 end --------------------------------------------*/

/*------------------------------------ 编辑函数 start --------------------------------------------*/
const editFormulaVisible = ref(false)
const componentKey = ref(0)
const itemInfo = ref()
const initInfo = () => {
  selectedType.value = ''
  itemInfo.value = ''
  const { cell } = selectCellInfo.value
  if (cell && cell.myv && cell.v && String(cell.v).includes('=')) {
    const myv = JSON.parse(cell.myv)
    selectedType.value = myv.formulaSettings.type
    itemInfo.value = myv.formulaSettings
  }
  formulaVisible.value =
    !cell || (!cell.v && cell.v !== 0) || (!((cell.v || cell.v === 0) && !String(cell.v).includes('=')) && !cell.myv.includes('formula')) ? true : false

  editFormulaVisible.value = cell && (cell.v || cell.v === 0) ? true : false
}
const save = async () => {
  const formulaVal = selectedType.value ? await refs[selectedType.value].exportParam() : ''
  if (!formulaVal) return
  emit('submit', formulaVal)
}
/*------------------------------------ 编辑函数 end --------------------------------------------*/

watch(
  () => selectCellInfo.value.position,
  (newLen, oldLen) => {
    initInfo()
    componentKey.value++
  },
  { deep: true },
)
onMounted(() => {})
</script>

<style lang="scss" scoped>
.formula-main {
  padding: 10px 10px 20px;
  h3 {
    border-bottom: 1px solid #ebeef5;
    padding-bottom: 5px;
    margin-bottom: 5px;
    font-size: 14px;
  }
}
.formula-list {
  width: 100%;
  display: flex;
  flex-direction: column;
  justify-content: center;
  .formula-item {
    width: 100%;
    padding: 4px 15px;
    margin-bottom: 5px;
    line-height: 24px;
    font-size: 14px;
    cursor: pointer;
    &:first-of-type {
      border: none;
    }
    &.selected,
    &:hover {
      background: #ebeef5;
    }
    p {
      line-height: 20px;
      opacity: 0.7;
      font-size: 14px;
    }
  }
}
</style>
<style lang="scss">
.formula-item {
  padding-top: 5px;
  .el-form {
    > .el-form-item {
      margin-bottom: 14px;
      .el-form-item__label {
        padding-right: 0;
        padding-top: 5px;
        margin-right: 8px;
        line-height: 20px;
        text-align: right;
        display: block;
        font-size: 14px;
        &::before {
          display: none;
        }
      }
      .el-form-item__content {
        .el-form-item {
          margin-bottom: 5px;
        }
        .el-select {
          margin-bottom: 5px;
          &:last-of-type {
            margin-bottom: 0;
          }
        }
        .el-input {
          margin-bottom: 5px;
        }
      }
    }
  }
  .conditions-item {
    width: calc(100% - 20px);
    position: relative;
    margin-bottom: 10px;
    &.last-conditions-item {
      margin-bottom: 0;
    }
    .del-icon {
      position: absolute;
      right: -20px;
      bottom: 10px;
      cursor: pointer;
      &:hover {
        @include high_color1($theme-light);
      }
    }
  }
  .addcondition-btn {
    margin-left: 70px;
  }
  .el-select {
    font-size: 14px;
    .el-select__wrapper {
      font-size: 14px;
      .el-select__selected-item {
        font-size: 14px;
      }
    }
  }
  .el-input {
    .el-input__wrapper {
      font-size: 14px;
    }
    ::placeholder {
      font-size: 14px;
    }
  }
  .notes {
    margin-top: 30px;
    padding-top: 10px;
    border-top: 1px solid #ebeef5;
    b {
      line-height: 24px;
      color: #606266;
      span {
        font-size: 16px;
        font-style: italic;
      }
    }
    p {
      color: #606266;
      font-size: 14px;
      line-height: 18px;
    }
  }
}
.select-dropdown-14px {
  ul {
    li {
      font-size: 14px;
    }
  }
  .el-select-dropdown__empty {
    font-size: 14px;
  }
}
</style>
