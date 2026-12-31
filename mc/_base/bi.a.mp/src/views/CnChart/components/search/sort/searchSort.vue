<template>
  <!--  排序  -->
  <div class="searchItem search-sort" :key="sortkey">
    <div class="search-title">
      <h3>排序</h3>
      <i v-if="paging && paging.orders && paging.orders.length" class="highcolor1 curpointer iconfont iconshezhi" @click="handleSet" />
    </div>
    <div v-if="paging && paging.orders && paging.orders.length" class="searchItem-data" @click="handleSet">
      <div class="data-list">
        <div v-for="(order, index) in paging.orders" :key="index" class="list-item">
          <template v-if="order.usage === 'Measure' && copymeasuresList && copymeasuresList.length">
            <i
              class="item-icon highcolor1 iconfont"
              :class="sortTypeIconDicts[copymeasuresList[order.index].dataType + '_' + order.direction] || 'icon-number-' + order.direction"
            />
            <span
              class="item-name wordellipsis"
              :style="{
                'max-width': `calc(100% - ${
                  copymeasuresList[order.index].operateObj.aggname && copymeasuresList[order.index].operateObj.aggname.includes('(')
                    ? (copymeasuresList[order.index].operateObj.aggname.length - 2) * 12 + 34
                    : copymeasuresList[order.index].operateObj.aggname.length * 12 + 16
                }px`,
              }"
              >{{ copymeasuresList[order.index].name }}</span
            >
            <span v-if="copymeasuresList[order.index].operateObj.aggname" class="item-sub">{{ copymeasuresList[order.index].operateObj.aggname }}</span>
          </template>
          <template v-if="order.usage === 'Group' && copygroupsList && copygroupsList.length">
            <i
              class="item-icon highcolor1 iconfont"
              :class="sortTypeIconDicts[copygroupsList[order.index].dataType + '_' + order.direction] || 'icon-number-' + order.direction"
            />
            <span class="item-name wordellipsis">{{ copygroupsList[order.index].name }}</span>
            <span class="item-sub" v-if="copygroupsList[order.index].operateObj.aggname">{{ copygroupsList[order.index].operateObj.aggname }}</span>
          </template>
        </div>
      </div>
      <div v-if="paging.mode" class="data-top mg-t-20">
        <span class="top-label">{{ topDicts.find((item) => item.value === paging.mode).label }}</span>
        <span v-if="paging.mode === 'TOP'" class="wordellipsis">{{ paging.top }}</span>
        <span v-if="paging.mode === 'TOP_RANGE'" class="wordellipsis">{{ paging.value[0] }} ~ {{ paging.value[1] }}</span>
        <span v-if="paging.mode === 'PERCENT'" class="wordellipsis">{{ paging.value[0] }}%</span>
        <span v-if="paging.mode === 'PERCENT_RANGE'" class="wordellipsis">{{ paging.value[0] }}% ~ {{ paging.value[1] }}%</span>
      </div>
    </div>
    <div v-else class="searchItem-nodata" @click="handleSet">
      <i class="iconfont iconshezhi1"></i>
      <span>设置排序</span>
    </div>
  </div>
  <!-- 排序弹窗 -->
  <sortDialog
    v-if="showSort"
    ref="sortDialogRef"
    :measuresList="measuresList"
    :groupsList="groupsList"
    :proppaging="paging"
    @ok="handleOk"
    @cancel="showSort = false"
  />
</template>

<script setup lang="ts">
import { ref, reactive, onMounted, computed, watch } from 'vue'
import _ from 'lodash'
import sortDialog from './sortDialog.vue'
import datajs from '@/jsondatas/staticdata.js'
const sortTypeIconDicts = datajs.sortTypeIconDicts
const topDicts = datajs.topDicts

const props = defineProps<{
  measuresList?: any // 已选指标列表
  groupsList?: any // 已选分组列表
  proppaging?: any // 排序规则
}>()
const emit = defineEmits(['ordersChange'])
let copymeasuresList = _.cloneDeep(props.measuresList)
let copygroupsList = _.cloneDeep(props.groupsList)

const sortDialogRef = ref(null)

const showSort = ref(false)
const sortkey = ref(0)
let paging = ref({
  mode: null,
  top: undefined,
  value: [],
  orders: [],
})

const initpaging = () => {
  paging.value = _.cloneDeep(props.proppaging)
}
// 设置排序
const handleSet = () => {
  showSort.value = true
}
// 排序弹窗选择完回调
const handleOk = (data) => {
  paging.value = data
  showSort.value = false
  sortkey.value++
}
const measureGroupChange = () => {
  // paging 的index 要根据 指标 分组动态改动
  const measureCodes = copymeasuresList.map((x) => x.code)
  const groupsCodes = copygroupsList.map((x) => x.code)
  paging.value.orders = paging.value.orders.filter((x) => {
    if (x.usage == 'Measure') {
      return measureCodes.includes(x.code)
    }
    if (x.usage == 'Group') {
      return groupsCodes.includes(x.code)
    }
  })
  paging.value.orders.forEach((x) => {
    if (x.usage == 'Measure') {
      const findidx = copymeasuresList.findIndex((m) => m.code == x.code)
      if (findidx !== x.index) {
        x.index = findidx
      }
    }
    if (x.usage == 'Group') {
      const findidx = copygroupsList.findIndex((m) => m.code == x.code)
      if (findidx !== x.index) {
        x.index = findidx
      }
    }
  })
  emit('ordersChange', paging.value.orders)
}

// 导出参数
const exportParam = () => {
  return paging.value.orders.length ? _.cloneDeep(paging.value) : null
}

const propproppaging = ref(props.proppaging || [])
watch(
  () => propproppaging.value && propproppaging.value.length,
  (newVal, oldVal) => {
    paging.value = newVal
  },
)
// 指标 分组改动时
watch(
  () => props.measuresList,
  (val) => {
    copymeasuresList = _.cloneDeep(props.measuresList)
    measureGroupChange()
  },
)
watch(
  () => props.groupsList,
  (val) => {
    copygroupsList = _.cloneDeep(props.groupsList)
    measureGroupChange()
  },
)

onMounted(() => {
  if (props.proppaging) {
    initpaging()
  }
})
defineExpose({ exportParam })
</script>

<style lang="scss" scoped>
.searchItem-data {
  padding: 10px 0 10px 0;
  .data-list {
    .list-item {
      display: flex;
      align-items: center;
      font-size: 14px;
      margin-bottom: 12px;
      &:last-child {
        margin-bottom: 0;
      }
      .item-icon {
        flex: none;
        margin-right: 6px;
        font-size: 12px;
      }
      .item-name {
        flex: none;
      }
      .item-sub {
        flex: 1;
        margin-left: 2px;
        color: #aaaaaa;
        white-space: nowrap;
      }
    }
  }
  .data-top {
    display: flex;
    align-items: center;
    color: #666;
    margin-left: 20px;
    .top-label {
      flex: none;
      margin-right: 5px;
    }
  }
}
.mg-t-20 {
  margin-top: 20px;
}
</style>
