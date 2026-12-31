<template>
  <div class="app-homecontainer">
    <div class="app-homeleft">
      <div class="app-box">
        <topBartit :page-data="{ tit: '客户数据概览', index: 3 }" @choose-date="handleDateChange"></topBartit>
        <div class="app-box-con app-sumary-con">
          <Sumary>
            <sumary-item v-model="sumaryItemData1"></sumary-item>
            <sumary-item v-model="sumaryItemData2"></sumary-item>
            <sumary-item v-model="sumaryItemData3"></sumary-item>
          </Sumary>
          <Sumary>
            <sumary-item v-model="sumaryItemData4"></sumary-item>
            <sumary-item v-model="sumaryItemData5"></sumary-item>
            <sumary-item v-model="sumaryItemData6"></sumary-item>
          </Sumary>
        </div>
      </div>

      <div class="app-box mar-top">
        <Anysic :tabs="anySicTabs"></Anysic>
      </div>

      <div class="app-box mar-top" style="display: none;">
        <topBartit :page-data="{ tit: '数据明细', index: 3 }" @chooseDate="handleDateChange2"></topBartit>
        <div class="mg-result-box mar-top">
          <el-table :data="tableData.data" ref="multipleTable" stripe>
            <el-table-column label="群名称" min-width="180" prop="id"></el-table-column>
            <el-table-column label="员工名称（群主）" width="180" prop="activityName"></el-table-column>
            <el-table-column label="群成员总数" width="180" prop="createTime"></el-table-column>
            <el-table-column label="群客户数" width="180" prop="activityCycleText"> </el-table-column>
            <el-table-column label="入群人数" width="100" prop="activityTimesText"> </el-table-column>
            <el-table-column label="退群人数" width="180" prop="activityStatusText"> </el-table-column>
            <el-table-column label="群净增人数" width="180" prop="activityCycleText"> </el-table-column>
            <el-table-column label="群消息总数" width="100" prop="activityTimesText"> </el-table-column>
            <el-table-column label="有发过消息的群成员数" min-width="180" prop="activityStatusText"> </el-table-column>
          </el-table>
        </div>
      </div>
      <div class="mg-pagination-box">
        <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
      </div>
    </div>
  </div>
</template>
<script lang="ts" setup>
import { ref, reactive } from 'vue'
import Pagination from '@/components/Pagination/index.vue'
import topBartit from '@/components/Statistics/topBartit.vue'
import Anysic from '@/components/Statistics/Anysic.vue'
import Sumary from '@/components/Statistics/Sumary.vue'
import SumaryItem from '@/components/Statistics/SumaryItem.vue'

const anySicTabs = reactive([
  { type: 10, name: '客户群数' },
  { type: 11, name: '群成员数' },
  { type: 12, name: '群客户数' },
  { type: 13, name: '客户退群数' },
  { type: 14, name: '客户入群数' },
  { type: 15, name: '群净增人数' },
])

const sumaryItemData1 = reactive({ type: 10, date: [] })
const sumaryItemData2 = reactive({ type: 11, date: [] })
const sumaryItemData3 = reactive({ type: 12, date: [] })
const sumaryItemData4 = reactive({ type: 121, date: [] })
const sumaryItemData5 = reactive({ type: 13, date: [] })
const sumaryItemData6 = reactive({ type: 14, date: [] })

function handleDateChange(value: any) {
  sumaryItemData1.date = value
  sumaryItemData2.date = value
  sumaryItemData3.date = value
  sumaryItemData4.date = value
  sumaryItemData5.date = value
  sumaryItemData6.date = value
}

function handleDateChange2(value: any) {}

const tableData = reactive({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
})

const doPagination = (e: any) => {
  tableData.pageIndex = e.page
  tableData.pageSize = e.limit
}
</script>
<style lang="scss" scoped>
@import '@/styles/statistics.scss';
</style>
