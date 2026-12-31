<template>
  <div ref="observerElement">
    <div v-for="(item, index) in props.list" :key="index">
      <el-row v-if="item.extraConfig.showCell" :class="item.typeObj?.content" style="cursor: pointer" @click.stop="handleClickCell(item)">
        <el-tooltip :content="item.name" :disabled="!item.extraConfig.titleWidth || !item.extraConfig.showName">
          <div class="cell-active">
            <div v-if="item.extraConfig.showName" :class="item.typeObj?.dot === 'empty' ? 'empty-dot' : 'cell-dot'"></div>
            <div
              :class="['cell-tit', { 'cell-tit--ellipsis': !!item.extraConfig.titleWidth }]"
              :style="item.extraConfig.titleWidth ? item.extraConfig.titleWidth : ''"
            >
              {{ item.extraConfig.showName ? item.name : '' }}
            </div>
          </div>
        </el-tooltip>
      </el-row>
      <el-row v-else-if="showEmpty(props.data, item)" style="cursor: initial">
        <div class="cell-empty"></div>
      </el-row>
    </div>
  </div>
</template>

<script lang="ts" setup>
import { dayjs } from 'element-plus'

interface Props {
  list: any
  data: any
}
const emit = defineEmits(['trigger'])
const props = withDefaults(defineProps<Props>(), {
  list: [],
  data: [],
})

const handleClickCell = (item: any) => {
  emit('trigger', item)
}

const showEmpty = (data: any, item: any) => {
  const currentDayTimes = dayjs(data.day).valueOf()

  // 任务开始时间所在周的第一天
  const startDayOfWeek = dayjs(item.startDate).startOf('week').format('YYYY-MM-DD')
  const startDayOfWeekTimes = dayjs(startDayOfWeek).valueOf()

  // 任务结束时间所在周的最后一天
  const endDayOfWeek = dayjs(item.endDate).endOf('week').format('YYYY-MM-DD')
  const endDayOfWeekTimes = dayjs(endDayOfWeek).valueOf()

  // 前置区间
  const showPrev = currentDayTimes >= startDayOfWeekTimes && currentDayTimes < item.hstartTime

  // 后置区间
  const showNext = currentDayTimes > item.hendTime && currentDayTimes <= endDayOfWeekTimes

  // 在前置区间和后置区间内展示空块用于占位
  return showPrev || showNext
}
</script>

<style scoped lang="scss">
.cell-empty {
  background: #fff;
  height: 20px;
  width: 100%;
  margin-bottom: 8px;
}

.cell-active {
  background: #f6f6f6;
  height: 20px;
  display: flex;
  align-items: center;
  justify-content: flex-start;
  margin-bottom: 8px;
  width: 100%;
  .cell-dot {
    width: 5px;
    height: 5px;
    border-radius: 3px;
    background: #ccc;
    margin: 0 8px;
    flex-shrink: 0;
  }
  .empty-dot {
    width: 5px;
    height: 5px;
    border: 1px solid #ccc;
    background: transparent;
    border-radius: 50%;
    margin: 0 8px;
    flex-shrink: 0;
  }

  .cell-tit {
    font-size: 14px;
    color: #303133;
    white-space: nowrap;
    z-index: 1;
    width: 100%;
    &.cell-tit--ellipsis {
      white-space: nowrap;
      overflow: hidden;
      text-overflow: ellipsis;
      position: absolute;
      left: 21px;
    }
  }
}

.green {
  .cell-active {
    background: rgba(103, 194, 58, 0.1);
  }
  .cell-dot {
    background: #67c23a;
  }
}
.red {
  .cell-active {
    background: rgba(245, 108, 108, 0.1);
  }
  .cell-dot {
    background: #f56c6c;
  }
}
</style>
