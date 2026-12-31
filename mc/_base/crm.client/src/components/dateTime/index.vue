<template>
  <el-dialog
    v-model="dialogVisible"
    class="date-custom-dialog"
    :title="title"
    :width="width"
    :append-to-body="true"
    :close-on-click-modal="false"
    :close-on-press-escape="true"
    @close="handleClose"
    @closed="handleClosed"
    :style="{ width: width }"
  >
    <div class="datetime-main">
      <div class="show-date">
        <label>已选择时间：{{ showDateTime }}</label>
      </div>
      <el-tabs v-model="activeDateType" @tab-click="dateTypeClick">
        <el-tab-pane v-for="item in showDateTimeList" :label="isRange ? item.label + '区间' : item.label" :name="item.value" />
      </el-tabs>
      <div class="tab-main">
        <absolute ref="absoluteRef" v-if="activeDateType == 1" :propItem="showDateTime" :opt="{ dateTimeType, isRange, isPassTimeSelect, effectiveType }" @change-datetime="changeDatetime" />
        <relative ref="relativeRef" v-if="activeDateType == 2" :propItem="propItem" :opt="{ dateTimeType, isRange, isPassTimeSelect, effectiveType }" @change-datetime="changeDatetime" />
      </div>
    </div>

    <template #footer>
      <el-button @click="cancel" :size="size">
        {{ cancelText }}
      </el-button>
      <el-button type="primary" @click="confirm" :size="size">
        {{ confirmText }}
      </el-button>
    </template>
  </el-dialog>
  <div class="datetime-btn" @click="isDisabled ? '' : (dialogVisible = true)">
    <span :class="{ isplaceholder: !showDateTime }">{{ showDateTime || placeholder }}</span>
    <el-icon>
      <calendar />
    </el-icon>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import absolute from './absolute/index.vue'
import relative from './relative/index.vue'
import datetimeJs from './datetimeJs'

//
/**
 * config:{
 *      timeType: 'both', //默认： both (固定，相对) / absolute (固定) / relative (相对)
 *      dateTimeType: 'datetime', 默认：// date (日期) / datetime (日期时间) / time (时间)
 *      isPassTimeSelect: true , 默认：// true (可选过去时间) / false (不可选过去时间)
 *      isRange: false , 默认：// false (时间点) / true (时间区间)
 *      effectiveType: '' , 默认：// start (生效时间) / end (失效时间)
 *    }
 */

let props = withDefaults(
  defineProps<{
    visible?: boolean
    propItem?: any
    config?: {
      timeType?: string
      dateTimeType?: string
      isPassTimeSelect?: boolean
      placeholder?: string
      title?: string
      width?: string
      size?: string
      confirmText?: string
      cancelText?: string
      isRange?: boolean
      isDisabled?: boolean
      effectiveType?: string
    }
  }>(),
  {
    visible: false
  }
)
const {
  timeType = 'both',
  dateTimeType = 'datetime',
  isPassTimeSelect = true,
  placeholder = '',
  title = '时间选择',
  width = '700px',
  size = 'default',
  confirmText = '确定',
  cancelText = '取消',
  isRange = false,
  isDisabled = false,
  effectiveType = ''
} = props.config

const dateTimeList = [
  {
    label: '固定时间',
    value: 1,
    type: ['both', 'absolute']
  },
  {
    label: '相对时间',
    value: 2,
    type: ['both', 'relative']
  }
]
const showDateTimeList = dateTimeList.filter((x) => x.type.includes(timeType))

const init = () => {
  if (props.propItem) {
    if (typeof props.propItem == 'string') {
      activeDateType.value = 1
      showDateTime.value = props.propItem
    } else if (!props.propItem.defines && props.propItem.values) {
      activeDateType.value = 1
      showDateTime.value = props.propItem.values[0]
    } else if (props.propItem.defines) {
      activeDateType.value = 2
      showDateTime.value = datetimeJs.getShowTime({ activeDateType: activeDateType.value, item: props.propItem.defines })
    }
  }
}

// 本地响应式变量
const dialogVisible = ref(props.visible)
const emit = defineEmits('change-time')

const showDateTime = ref('')
const activeDateType = ref(showDateTimeList[0]?.value)
const dateTypeClick = () => {}

const changeDatetime = (item) => {
  showDateTime.value = datetimeJs.getShowTime({ activeDateType: activeDateType.value, item })
}

const handleClose = () => {}
const handleClosed = () => {}
const cancel = () => {
  dialogVisible.value = false
}

// 时间组件确定
const absoluteRef = ref(null)
const relativeRef = ref(null)
const confirm = () => {
  let dateTime = activeDateType.value == 1 ? absoluteRef.value.exportParam() : relativeRef.value.exportParam()
  if (activeDateType.value == 1) {
    showDateTime.value = dateTime
  } else {
    const showArr = dateTime.map((x) => {
      return datetimeJs.getShowTime({ activeDateType: activeDateType.value, item: x })
    })
    showDateTime.value = showArr.join(' ~ ')
  }
  emit('change-time', dateTime)
  dialogVisible.value = false
}

onMounted(() => {
  init()
})

// 监听propItem变化，确保数据更新时能重新初始化
watch(
  () => props.propItem,
  (newVal) => {
    init()
  },
  { immediate: true }
)
</script>

<style lang="scss">
.el-dialog.date-custom-dialog {
  padding: 0;
  .el-dialog__header {
    // background: #152246;
    padding: 0 15px;
    .el-dialog__title {
      // color: #fff;
      line-height: 40px;
    }
  }
  .datetime-main {
    .show-date {
      padding: 0 15px;
      line-height: 40px;
      border-bottom: 1px solid #e4e7ed;
    }
    .el-tabs {
      .el-tabs__nav-scroll {
        padding: 0 15px;
      }
      .el-tabs__nav-wrap:after {
        height: 1px;
      }
    }
    .tab-main {
      padding: 0 15px;
    }
  }
  .el-dialog__footer {
    border-top: 1px solid #e4e7ed;
    padding: 15px 15px 15px;
    margin-top: 20px;
  }
}
.datetime-btn {
  width: 100%;
  min-width: 230px;
  height: 32px;
  display: inline-block;
  border: 1px solid #ebeef5;
  background-color: #fff;
  border-radius: 5px;
  display: inline-flex;
  align-items: center;
  padding: 5px 10px;
  cursor: pointer;
  span {
    flex: 1;
    &.isplaceholder {
      color: #a8abb2;
    }
  }
  .el-icon {
    color: #999;
  }
}
</style>
