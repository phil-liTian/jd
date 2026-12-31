<template>
  <el-form inline>
    <el-form-item label="">
      <div style="width: 270px">
        <el-date-picker
          v-model="dateRange"
          type="daterange"
          range-separator="~"
          start-placeholder="开始日期"
          end-placeholder="结束日期"
          unlink-panels
          format="YYYY-MM-DD"
          value-format="YYYY-MM-DD"
          :clearable="false"
          :editable="false"
          style="width: 100%"
        />
      </div>
      <el-popover
        v-if="props.planDetail?.planGroup?.type === 1"
        placement="bottom-start"
        :width="300"
        content="单次营销的推送短信，鉴于短信服务商异步回调原因，短信发放通知可能延时，请稍后查看短信发放统计数据。"
      >
        <template #reference>
          <Icon style="display: inline-block;margin-left: 10px;" id="icon-info"></Icon>
        </template>
      </el-popover>
    </el-form-item>
    <el-form-item label="">
      <el-select v-model="type" placeholder="请选择" style="width: 100px">
        <el-option v-for="item in periodicArr" :key="item.value" :label="item.label" :value="item.value" />
      </el-select>
    </el-form-item>
    <el-form-item v-if="props.showSelectNode" label="">
      <el-select v-model="guid" placeholder="请选择节点" style="width: 180px">
        <el-option v-for="item in planDetail.guidList" :key="item.value" :label="item.label" :value="item.value" />
      </el-select>
    </el-form-item>
    <el-form-item label="">
      <el-button type="primary" round plain size="default" @click="filterChange">查询</el-button>
    </el-form-item>
  </el-form>
</template>
<script setup lang="ts">
import { setDefaultDate } from '../utils/defaultTime'
const periodicArr = ref([
  { label: '按小时', value: 'hour' },
  { label: '按天', value: 'day' },
  { label: '按星期', value: 'week' },
  { label: '按月', value: 'month' },
])

interface Props {
  planDetail: any
  showSelectNode?: boolean
}

const props = withDefaults(defineProps<Props>(), {
  planDetail: {},
  showSelectNode: true,
})

// 初始化
const defaultTime = setDefaultDate(props.planDetail.planGroup)
const dateRange = ref(defaultTime)
const type = ref('day')
const guid = ref(props.planDetail.guid || '-1')
const emit = defineEmits(['filterchange'])

const filterChange = () => {
  const item = {
    dateRange: dateRange.value,
    type: type.value,
    guid: guid.value,
  }
  emit('filterchange', item)
}

onMounted(() => {
  filterChange()
})
</script>

<style lang="scss" scoped>
.addBtn {
  margin-top: 10px;
}
</style>
