<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{ $route.meta.title }}</div>
      <div class="mg-search-box">
        <el-form label-width="130px" size="large">
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="活动类型：" prop="type">
                <el-select v-model="activityHeader.activityType" class="wd-320" style="max-width: 100%" clearable placeholder="请选择活动类型">
                  <el-option v-for="(item, index) in typeList" :key="item.id" :value="item.id" :label="item.name"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="活动时间：" prop="name">
                <el-date-picker v-model="activityHeader.time" type="month" placeholder="活动时间" />
              </el-form-item>
            </el-col>
          </el-row>
        </el-form>
      </div>
      <div class="mg-result-box">
        <el-calendar v-model="activityHeader.time" ref="calendar">
          <template #header="{ date }"><p></p></template>
          <template #date-cell="{ data }">
            <p :class="data.isSelected ? 'act_selected' : ''">{{ data.day.split('-').slice(2).join('-') }}</p>
            <template v-for="(item, index) in activeList[data.day]" :key="index">
              <div v-if="item.date === data.day" class="act_item">
                <div class="act_item_dot" :style="'background:' + item.color"></div>
                <div class="act-item-tit">{{ item.startTime }}-{{ item.endTime }} {{ item.activityName }}</div>
              </div>
            </template>
          </template>
        </el-calendar>
      </div>
    </div>
  </div>
</template>
<script lang="ts" setup>
import { onMounted, ref, watch } from 'vue'
import { ElMessage, dayjs } from 'element-plus'
import { useRouter, useRoute } from 'vue-router'
import { getActiveCalendarApi } from '@/api/wecom/operationsManagement'
const route = useRoute()
const mallID = ref(route.query.mallID || 0)
const typeList = ref<any>([
  { name: '全部', id: 0 },
  { name: '群活动', id: 2 },
  { name: '客户活动', id: 1 },
])
const calendar = ref()
let activeList = ref<any>({})
const activityHeader = ref<any>({
  activityType: '',
  time: new Date(),
})
watch(activityHeader.value, (newvalue) => {
  getCurrentWeekFirstDay(newvalue.time)
})
//获取对应类型以及对应月份的活动
async function getActivityList(startDate: string, endDate: string) {
  const res: any = await getActiveCalendarApi({
    mallId: mallID.value,
    endDate,
    startDate,
    activityType: activityHeader.value.activityType,
  })
  debugger
  if (res?.bizCode === 1 && res?.data) {
    let result = res.data
    activeList.value = result
  }
}
onMounted(() => {
  getCurrentWeekFirstDay(new Date())
})
/**
 * 获取当前时间本周的第一天和最后一天
 * 返回格式: YYYY-mm-dd
 */
function getCurrentWeekFirstDay(date: Date) {
  //获取当前月份的最后一天
  const nowdate = new Date(date)
  const year = nowdate.getFullYear()
  const month = nowdate.getMonth() + 1
  const lastDay = new Date(nowdate.getFullYear(), nowdate.getMonth() + 1, 0).getDate()
  //获取本月第一天所在周的第一天
  date = new Date(`${year}-${month}-01`)
  const days = date.getDay()
  const weekFirstDay = new Date(date - days * 86400000)
  //获取本月最后一天所在周的最后一天
  const lastDate = new Date(`${year}-${month}-${lastDay}`)
  const weeklast = new Date(lastDate - lastDate.getDay() * 86400000)
  const weekLastDay = new Date((weeklast / 1000 + 6 * 86400) * 1000)
  // getActivityList(weekFirstDay, weekLastDay)
  getActivityList(dayjs(weekFirstDay).format('YYYY-MM-DD 00:00:00'), dayjs(weekLastDay).format('YYYY-MM-DD 23:59:59'))
  // getActivityList()
}
</script>
<style lang="scss">
.act_item {
  font-size: 12px;
  color: #303133;
  width: 100%;
  margin-bottom: 4px;
  display: flex;
  .act_item_dot {
    width: 6px;
    height: 6px;
    border-radius: 3px;
    margin: 5px 6px 0 0;
  }
  .act-item-tit {
    width: 100%;
  }
}
.act_selected {
  width: 24px;
  height: 24px;
  border-radius: 12px;
  color: #fff;
  line-height: 24px;
  text-align: center;
  background: #409eff;
}
.el-calendar-table {
  .el-calendar-day {
    height: 180px;
    overflow: scroll;
    &::-webkit-scrollbar {
      display: none;
    }
  }

  thead {
    th {
      background: #f5f7fa;
    }
  }
}
</style>
