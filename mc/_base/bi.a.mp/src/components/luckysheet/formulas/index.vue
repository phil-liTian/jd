<template>
  <!-- 选择函数 | 编辑函数 -->
  <el-dialog v-model="formulaVisible" title="选择函数" width="700" :show-close="false" @close="closeType">
    <div class="dialog-body">
      <div class="dialogitem">
        <label>选择类型：</label>
        <el-select v-model="formulaType" placeholder="请选择">
          <el-option label="常用函数" :value="1" />
        </el-select>
      </div>
      <div class="dialogitem">
        <label>选择函数：</label>
        <div class="dialogitem-r formula-list">
          <div class="formula-item" :class="{ selected: selectedType == item.type }" v-for="item in formulaList" :key="item.type" @click="check(item)">
            <span>{{ item.name }}</span>
            <p>{{ item.content }}</p>
          </div>
        </div>
      </div>
    </div>
    <template #footer>
      <div class="dialog-footer">
        <el-button class="cancel" @click="closeType">取 消</el-button>
        <el-button type="primary" @click="saveType">确 定</el-button>
      </div>
    </template>
  </el-dialog>

  <el-dialog v-model="editFormulaVisible" :title="selectedType" width="700" :show-close="false" @close="cancel">
    <div class="dialog-body">
      <component :is="temps[selectedType]" :ref="(el: any) => setRef(el, selectedType)" :propFormulasInfo="formulasInfo"></component>
      <div v-if="!temps[selectedType]">暂无配置项</div>
    </div>
    <template #footer>
      <div class="dialog-footer">
        <el-button class="cancel" @click="cancel">取 消</el-button>
        <el-button type="primary" @click="save">确 定</el-button>
      </div>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted, computed, nextTick } from 'vue'
import { formulaList } from '@/jsondatas/cnChartData'
import LOOKUP from './LOOKUP.vue'
import SUBTOTAL from './SUBTOTAL.vue'
import GRANDTOTAL from './GRANDTOTAL.vue'
import CALCULATE from './CALCULATE.vue'

// LOOKUP ： 查找, SUBTOTAL ： 小计, GRANDTOTAL ： 总计, CALCULATE ： 计算,
const temps: any = {
  LOOKUP: LOOKUP,
  SUBTOTAL: SUBTOTAL,
  GRANDTOTAL: GRANDTOTAL,
  CALCULATE: CALCULATE,
}

const props = defineProps<{
  propsFormulaVisible?: any
  propCellInfo?: any
}>()
const emit = defineEmits(['submit', 'close'])

const init = async () => {
  const { cell } = props.propCellInfo
  if (cell && cell.myv && cell.v && String(cell.v).includes('=')) {
    const myv = JSON.parse(cell.myv)
    selectedType.value = myv.formulaSettings.type
    formulasInfo.value = myv.formulaSettings
  }
}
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
const cell = props.propCellInfo.cell
// 单元格空或不空 但是v空且不等于0时
let formulaVisible =
  !cell || (!cell.v && cell.v !== 0) || (!((cell.v || cell.v === 0) && !String(cell.v).includes('=')) && !cell.myv.includes('formula'))
    ? computed(() => props.propsFormulaVisible)
    : ref(false)
const formulaType = ref(1)
const selectedType: any = ref('')
const check = (item) => {
  selectedType.value = item.type
}
const closeType = async () => {
  if (!editFormulaVisible.value) {
    emit('close', true)
  }
}
const saveType = async () => {
  emit('close')
  editFormulaVisible.value = true
}
/*------------------------------------ 选择函数 end --------------------------------------------*/

/*------------------------------------ 编辑函数 start --------------------------------------------*/
const editFormulaVisible = cell && (cell.v || cell.v === 0) ? computed(() => props.propsFormulaVisible) : ref(false)
const formulasInfo = ref()
const cancel = async () => {
  emit('submit')
  emit('close')
}
const save = async () => {
  const formulaVal = await refs[selectedType.value].exportParam()
  if (!formulaVal) return
  emit('submit', formulaVal)
  emit('close')
}
/*------------------------------------ 编辑函数 end --------------------------------------------*/

onMounted(() => {
  init()
})
</script>

<style lang="scss" scoped>
.formula-list {
  width: 70%;
  border: 1px solid #dcdfe6;
  display: flex;
  flex-direction: column;
  justify-content: center;
  .formula-item {
    border-top: 1px solid #dcdfe6;
    padding: 4px 15px;
    line-height: 24px;
    cursor: pointer;
    &:first-of-type {
      border: none;
    }
    &.selected {
      @include high_color1($highcolor-cheng);
    }
    p {
      opacity: 0.8;
    }
  }
}
</style>
