<template>
  <div class="titbar">
    <div class="tit">{{ props.pageData.tit }}</div>
    <el-row class="date">
      <el-button link v-for="(item, index) in buttons" :key="item.tit" :type="curbtn === index ? 'primary' : ''" @click="handleDateBtn(index)" text>{{
        item.tit
      }}</el-button>
      <el-date-picker
        style="margin-left: 12px"
        v-model="anysictime"
        type="daterange"
        format="YYYY-MM-DD"
        value-format="YYYY-MM-DD"
        range-separator="―"
        start-placeholder="开始日期"
        end-placeholder="结束日期"
        @change="handleChange"
      >
      </el-date-picker>
    </el-row>
  </div>
</template>
<script lang="ts" setup>
import { dayjs } from 'element-plus'
import { ref, watch } from 'vue'

interface Props {
  pageData: {
    tit: string
    index: number
  }
}

const props = withDefaults(defineProps<Props>(), {
  pageData: () => {
    return { tit: '', index: -1 }
  },
})

const emit = defineEmits<{
  (e: 'chooseDate', value: object): void
}>()

const buttons = ref([
  { tit: '昨日', time: [dayjs().subtract(1, 'day').startOf('day').format('YYYY-MM-DD'), dayjs().subtract(1, 'day').endOf('day').format('YYYY-MM-DD')] },
  { tit: '本周', time: [dayjs().startOf('week').format('YYYY-MM-DD'), dayjs().endOf('week').format('YYYY-MM-DD')] },
  { tit: '本月', time: [dayjs().startOf('month').format('YYYY-MM-DD'), dayjs().endOf('month').format('YYYY-MM-DD')] },
  { tit: '本年', time: [dayjs().startOf('year').format('YYYY-MM-DD'), dayjs().endOf('year').format('YYYY-MM-DD')] },
])
const curbtn = ref(-1)

const anysictime = ref([dayjs().subtract(1, 'month').format('YYYY-MM-DD'), dayjs().format('YYYY-MM-DD')])

function handleDateBtn(index: number) {
  console.log('index:', index)
  curbtn.value = index
  anysictime.value = buttons.value[index].time
  emit('chooseDate', anysictime.value)
}


// 监听初次选中索引
watch(
  () => props.pageData,
  (value) => {
    if (value.index && value.index !== -1) {
      handleDateBtn(value.index)
    }
  },
  {
    immediate: true,
    deep: true,
  }
)

function handleChange(e: any) {
  emit('chooseDate', e)
}
</script>
<style lang="scss" scoped>
.titbar {
  flex: 1;
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 20px 15px;
  border-bottom: 1px solid #e4e7ed;

  .tit {
    font-size: 18px;
    color: #303133;
    font-weight: 500;
  }

  .date-box {
    display: flex;
  }
}
</style>
