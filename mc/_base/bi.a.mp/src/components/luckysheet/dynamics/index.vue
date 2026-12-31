<template>
  <el-dialog v-model="dialogVisible" title="动态属性" width="600" @open="open" @close="cancel">
    <div class="dialog-body" v-if="dialogVisible">
      <component :is="temps[selectedType]" :ref="(el: any) => setRef(el, selectedType)" :propItemInfo="itemInfo"></component>
      <div v-if="!temps[selectedType]">暂无配置项</div>
    </div>
    <template #footer>
      <div class="dialog-footer">
        <el-button class="cancel" @click="dialogVisible = false">取 消</el-button>
        <el-button type="primary" @click="save">确 定</el-button>
      </div>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted, computed, inject } from 'vue'
import COMMON from './COMMON.vue'
import HOOK from './HOOK.vue'
import LOOKUP from './LOOKUP.vue'
import GRANDTOTAL from './GRANDTOTAL.vue'
import SUBTOTAL from './SUBTOTAL.vue'
import CALCULATE from './CALCULATE.vue'

/**
 * 动态属性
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

const dialogVisible = ref(false)
const selectedType = ref('')
const itemInfo = ref()

// 组件 refs
const refs: any = reactive({
  LOOKUP: ref(null),
})
const setRef = (el: any, type: string) => {
  if (el) {
    refs[type] = el
  }
}

const open = async () => {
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
    // selectedType.value = myv.formulaSettings ? (['SUBTOTAL', 'CALCULATE'].includes(myv.formulaSettings.type) ? 'COMMON' : myv.formulaSettings.type) : ''
    itemInfo.value = myv.dynamicSettings
  } else if (cell && cell.v && !cell.myv) {
    selectedType.value = 'COMMON'
  }
}
const cancel = async () => {
  selectedType.value = ''
}

const save = async () => {
  dialogVisible.value = false
  const formulaVal = selectedType.value ? await refs[selectedType.value].exportParam() : ''
  if (!formulaVal) return
  emit('submit', formulaVal)
}

const custommenu1Func = () => {
  dialogVisible.value = true
}
onMounted(() => {
  ;(window as any).custommenu1Func = custommenu1Func
})
</script>

<style lang="scss" scoped>
.el-radio-group {
  display: block;
  .el-radio {
    display: block;
  }
  .radio-r {
    margin-bottom: 20px;
    margin-left: 20px;
    .el-input {
      width: 100px;
      margin-left: 10px;
    }
  }
}
</style>
