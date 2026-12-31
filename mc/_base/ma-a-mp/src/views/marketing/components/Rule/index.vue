<template>
  <el-form :disabled="props.disabled" style="width: 100%;">
    <andor-box
      v-if="conditions?.length && props.ruleevent.sumTypeData?.length"
      :value="operator"
      :show-root="conditions.length > 1"
      :disabled="props.disabled"
      margin="14"
      @change="andSwitch"
    >
      <template #content>
        <div class="rule-container">
          <div class="rowitem" :ref="setItemRef(rowidx)" v-show="conditions.length > 0" v-for="(row, rowidx) in conditions" :key="rowidx">
            <div class="rowitem-inner">
              <el-form-item>
                <el-select class="auto-width" v-model="row.sumType" placeholder="请选择" @change="handleChangeSumType($event, row)">
                  <el-option v-for="item in props.ruleevent.sumTypeData" :key="item.code" :label="item.name" :value="item.code" />
                </el-select>
              </el-form-item>
              <el-form-item v-if="['Consume', 'ConsumeBonus'].includes(props.ruleevent.code)">
                <el-select class="auto-width" v-model="row.smType" placeholder="请选择">
                  <el-option v-for="item in getSmData(row)" :key="item.code" :label="item.name" :value="item.code" />
                </el-select>
              </el-form-item>
              <el-form-item>
                <el-select class="auto-width" v-model="row.rangeType" placeholder="请选择" @change="handleChangeRangeType($event, row)">
                  <el-option v-for="item in getRangeData(row)" :key="item.code" :label="item.name" :value="item.code" />
                </el-select>
              </el-form-item>
              <!-- 过去 -->
              <el-form-item v-if="['past_days'].includes(row.rangeType)">
                <el-input style="width: 70px" v-model.number="row.rangeFixed" v-input.int placeholder="" />
                <span class="custom-el-input-text">天累计</span>
              </el-form-item>
              <el-form-item>
                <el-select class="auto-width" v-model="row.op" placeholder="请选择" @change="handleChangeOp($event, row)">
                  <el-option v-for="item in getOpData(row)" :key="item.code" :label="item.name" :value="item.code" />
                </el-select>
              </el-form-item>
              <el-form-item>
                <template v-if="['PointModify'].includes(props.event) && ['value'].includes(row.sumType)">
                  <!-- 积分变更-变更积分值-支持输入负数 -->
                  <el-input style="width: 70px" v-model="row.values[0]" v-input.int_float="2" placeholder="" />
                </template>
                <template v-else>
                  <el-input style="width: 70px" v-model="row.values[0]" v-input.float="2" placeholder="" />
                </template>
                <template v-if="['range', 'terange'].includes(row.op)">
                  &nbsp;~&nbsp;
                  <el-input v-model="row.values[1]" v-input.float="2" placeholder="" style="width: 70px" />
                </template>
                <span class="rowitem-unit text-color-regular" v-if="getUnit(row.sumType)" style="margin-left: 10px">{{ getUnit(row.sumType) }}</span>
              </el-form-item>
              <!-- 操作按钮 -->
              <div class="rowitem-btns">
                <el-popover v-if="getHint(conditions[rowidx].op)" :width="300">
                  <template #reference>
                    <span class="rowitem-btn">?</span>
                  </template>
                  <div style="word-wrap: break-word; word-break: break-all; white-space: pre-wrap" v-html="formatText(getHint(conditions[rowidx].op))"></div>
                </el-popover>
                <span class="rowitem-btn-line" v-if="getHint(conditions[rowidx].op)"></span>
                <el-icon class="rowitem-btn" @click="delFilter(rowidx)"><Close></Close></el-icon>
              </div>
            </div>
          </div>
        </div>
      </template>
    </andor-box>
    <el-button v-if="props.ruleevent.sumTypeData?.length" type="primary" link @click="addFilters">+ 添加规则</el-button>
  </el-form>
</template>

<script setup lang="ts">
import { storeToRefs } from 'pinia'
import useGlobalStore from '@/stores/global'
import { emitter } from '@/utils/eventBus'
import andorBox from '../AndOrBox/index.vue'

interface Props {
  ruleevent: any
  conditions: any
  operator: any
  guid?: any
  disabled?: boolean
  event?: any
}

const props = withDefaults(defineProps<Props>(), {
  ruleevent: {},
  conditions: [],
  operator: 0,
  guid: '',
  disabled: false,
  event: '',
})

const emit = defineEmits<{
  (e: 'update:conditions', data: any): void
  (e: 'update:operator', data: any): void
}>()

const operator = computed({
  get() {
    return props.operator
  },
  set(value) {
    emit('update:operator', value)
  },
})

const conditions = computed({
  get() {
    return props.conditions
  },
  set(value) {
    emit('update:conditions', value)
  },
})

const getHint = (op) => {
  return props.ruleevent.opData.find((item) => item.code == op)?.hint || ''
}

const refList = ref([])

const globalStore = useGlobalStore()
const { isGroupProject } = storeToRefs(globalStore)

//赋值ref
const setItemRef = (index) => {
  return (el) => {
    if (el) {
      refList.value[index] = el
    }
  }
}

watch(
  () => conditions.value,
  () => {
    // 触发修改
    emitter.emit('change', {
      event: 'updateOnceMaxPut',
      data: { guid: props.guid },
    })
  },
  {
    immediate: true,
    deep: true,
  }
)

const getUnit = (code) => {
  return props.ruleevent.sumTypeData?.find((item2) => item2.code === code)?.unit || ''
}

const getRangeData = (row) => {
  const { sumType } = row
  const result = props.ruleevent?.rangeData?.filter((item) => {
    if (item.showIn?.length) {
      return item.showIn.includes(sumType)
    } else {
      return true
    }
  })
  return result || []
}

// 过滤sm
const getSmData = (row) => {
  const { sumType } = row
  const result = props.ruleevent?.smData?.filter((item) => {
    if (isGroupProject.value && sumType === 'malls') {
      return !['market', 'shop'].includes(item.code)
    } else if (isGroupProject.value && ['shops', 'commercialtypes'].includes(sumType)) {
      return !['shop'].includes(item.code)
    } else {
      return true
    }
  })
  return result || []
}

// 过滤op
const getOpData = (row) => {
  const { sumType, rangeType } = row
  const result = props.ruleevent?.opData?.filter((item) => {
    if (item.showIn?.length && item.rangeIn?.length) {
      return item.showIn.includes(sumType) && item.rangeIn?.includes(rangeType)
    } else if (item.showIn?.length) {
      return item.showIn.includes(sumType)
    } else if (item.rangeIn?.length) {
      return item.rangeIn?.includes(rangeType)
    } else {
      return true
    }
  })
  return result || []
}

const updateValues = (op, row) => {
  // 积分变更-变更积分值切换特殊处理
  if (['PointModify'].includes(props.event) && !['value'].includes(row.sumType)) {
    if (+row.values[0] < 0) {
      row.values = [0]
      return
    }
  }
  if (!['range', 'terange'].includes(op) && row.values.length > 1) {
    row.values = [row.values[0]]
  } else if (['range', 'terange'].includes(op) && row.values.length === 1) {
    row.values = [row.values[0], 0]
  }
}

const updateRowData = (row) => {
  const smData = getSmData(row)
  const rangeData = getRangeData(row)
  row.smType = smData?.length ? smData[0].code : ''
  row.rangeType = rangeData?.length ? rangeData[0].code : ''

  const opData = getOpData(row)
  row.op = opData?.length ? opData[0].code : ''
  row.rangeFixed = 0
  updateValues(row.op, row)
}

const handleChangeSumType = (e, row) => {
  updateRowData(row)
}

const handleChangeRangeType = (e, row) => {
  const opData = getOpData(row)
  row.op = opData?.length ? opData[0].code : ''
  row.rangeFixed = 0
  updateValues(row.op, row)
}

const handleChangeOp = (e, row) => {
  updateValues(e, row)
}

// 新增
const addFilters = () => {
  if (props.disabled) return
  const row = {
    sumType: props.ruleevent.sumTypeData && props.ruleevent.sumTypeData[0]?.code,
    smType: '',
    rangeType: '',
    op: '',
    values: [0],
    rangeFixed: 0,
  }
  updateRowData(row)
  conditions.value.push(row)
}

// 删除
const delFilter = (idx: number) => {
  if (props.disabled) return
  conditions.value.splice(idx, 1)
}

// 切换
const andSwitch = (command: string | number | object) => {
  if (props.disabled) return
  operator.value = command
}

const formatText = (text) => {
  if (text === '') return ''

  // 使用空格或制表符分隔文本
  const paragraphs = text.split(/[\t\s]+/)

  // 去除每个元素的前后空白，并包装在 <p> 标签中
  const formattedParagraphs = paragraphs.map((paragraph) => {
    return `<p>${paragraph.trim()}</p>`
  })

  // 将所有段落连接起来
  const formattedText = formattedParagraphs.join('')

  return formattedText
}

defineExpose({
  addFilters,
})
</script>

<style lang="scss" scoped>
:deep(.rule-container) {
  .auto-width {
    min-width: 88px;
    width: auto !important;
    input {
      position: absolute;
    }
    .el-select__selection {
      gap: 0;
    }
    .el-select__selected-item {
      position: relative;
      top: initial;
      transform: none;
      line-height: 1;
    }
  }
  .rowitem {
    position: relative;
    &:not(:last-child) {
      padding-bottom: 5px;
    }
    .rowitem-inner {
      display: flex;
      flex-wrap: wrap;
      padding: 14px 14px 0;
      border-radius: 6px;
      &:hover {
        background: #f8f8f8;
        .rowitem-btns {
          opacity: 1;
          visibility: visible;
          z-index: 1;
        }
      }
    }
    .rowitem-btns {
      display: flex;
      align-items: center;
      height: 20px;
      position: absolute;
      top: -10px;
      right: -10px;
      z-index: -2;
      border: 1px solid #d9d9d9;
      border-radius: 10px;
      background: #fff;
      color: #999;
      font-size: 14px;
      white-space: nowrap;
      opacity: 0;
      visibility: hidden;
      .rowitem-btn-line {
        height: 10px;
        width: 1px;
        background: #eee;
      }
      .rowitem-btn {
        min-width: 18px;
        line-height: 1;
        text-align: center;
        font-size: 12px;
        margin: 0;
        cursor: pointer;
      }
    }
    .el-form-item {
      &:not(:last-child) {
        margin-right: 10px;
      }
      margin-bottom: 15px;
    }
    > .el-icon {
      display: inline-block;
      height: 32px;
      line-height: 32px;
      font-size: 16px;
      margin-left: 2px;
      cursor: pointer;
      display: flex;
      align-items: center;
      color: var(--el-color-primary);
    }
  }
  .rowitem-unit {
    line-height: 32px;
    font-size: 14px;
  }
}
</style>
