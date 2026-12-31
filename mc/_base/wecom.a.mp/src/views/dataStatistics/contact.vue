<template>
  <div class="app-homecontainer">
    <div class="app-homeleft">
      <div class="app-box">
        <div class="app-box">
          <topBartit :page-data="{ tit: '数据概览', index: 3 }" @chooseDate="handleDateChange"></topBartit>
          <div class="app-box-con">
            <div class="app-rank-box">
              <rankList v-model="rankData1"></rankList>
              <rankList v-model="rankData2"></rankList>
              <rankList v-model="rankData3"></rankList>
            </div>
            <div class="app-rank-box app-rank-box1">
              <rankList v-model="rankData4"></rankList>
              <rankList v-model="rankData5"></rankList>
              <rankList v-model="rankData6"></rankList>
            </div>
          </div>
        </div>
      </div>

      <div class="app-box mar-top" style="display: none">
        <topBartit :page-data="{ tit: '数据明细', index: 3 }" @chooseDate="handleDateChange1"></topBartit>
        <div class="mg-result-box mar-top">
          <el-select v-model="dataType" style="width: 20%" clearable placeholder="请选择状态">
            <el-option :value="1" label="按客户联系人查看"></el-option>
            <el-option :value="2" label="按群主查看"></el-option>
          </el-select>
        </div>
        <div class="mg-result-box mar-top">
          <el-table v-if="dataType === 1" :data="tableData.data" ref="multipleTable" stripe>
            <el-table-column label="客户联系人名称" min-width="180" prop="id"></el-table-column>
            <el-table-column label="总客户数" width="180" prop="activityName"></el-table-column>
            <el-table-column label="新增客户数" width="180" prop="createTime"></el-table-column>
            <el-table-column label="流失客户数" width="180" prop="activityCycleText"> </el-table-column>
            <el-table-column label="净新增客户数" width="180" prop="activityTimesText"> </el-table-column>
            <el-table-column label="客户聊天数" width="180" prop="activityStatusText"> </el-table-column>
            <el-table-column label=" 发送消息数" width="180" prop="activityCycleText"> </el-table-column>
            <el-table-column label="已回复聊天占比" width="180" prop="activityTimesText"> </el-table-column>
            <el-table-column label="平均每次回复时长" width="180" prop="activityStatusText"> </el-table-column>
            <el-table-column label="删除/拉黑成员的客户数" width="180" prop="activityStatusText"> </el-table-column>
          </el-table>

          <el-table v-if="dataType === 2" :data="tableData2.data" ref="multipleTable" stripe>
            <el-table-column label="群主名称" min-width="180" prop="id"></el-table-column>
            <el-table-column label="客户群总数" width="180" prop="activityName"></el-table-column>
            <el-table-column label="群成员总数" width="180" prop="createTime"></el-table-column>
            <el-table-column label="群客户数" width="180" prop="activityCycleText"> </el-table-column>
            <el-table-column label="入群人数" width="100" prop="activityTimesText"> </el-table-column>
            <el-table-column label="退群人数" width="180" prop="activityStatusText"> </el-table-column>
            <el-table-column label="群净增人数" width="180" prop="activityCycleText"> </el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box" v-if="dataType === 1">
          <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
        </div>
        <div class="mg-pagination-box" v-if="dataType === 2">
          <pagination v-model:page="tableData2.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination2" />
        </div>
      </div>
    </div>
  </div>
</template>
<script lang="ts" setup>
import { ref, reactive } from 'vue'
import { dayjs } from 'element-plus'
import rankList from '@/components/Statistics/ranklist.vue'
import topBartit from '@/components/Statistics/topBartit.vue'

const yesterday = dayjs().subtract(1, 'day').format('YYYY-MM-DD') //获取昨天

const dataType = ref(1)

const rankData1 = reactive({
  type: 16,
  date: [yesterday, yesterday],
})

const rankData2 = reactive({
  type: 17,
  date: [yesterday, yesterday],
})

const rankData3 = reactive({
  type: 18,
  date: [yesterday, yesterday],
})

const rankData4 = reactive({
  type: 19,
  date: [yesterday, yesterday],
})

const rankData5 = reactive({
  type: 20,
  date: [yesterday, yesterday],
})

const rankData6 = reactive({
  type: 21,
  date: [yesterday, yesterday],
})

//1 根据客户查 2 根据群主

const tableData = reactive({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
})

const tableData2 = reactive({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
})

//翻页
const doPagination = (e: any) => {
  tableData.pageIndex = e.page
  tableData.pageSize = e.limit
  //   getData()
}

//翻页
const doPagination2 = (e: any) => {
  tableData2.pageIndex = e.page
  tableData2.pageSize = e.limit
  //   getData2()
}

// async function getData(acid: String, ftype: String) {
//   const res: any = await fixActiveStatusApi({
//     id: acid,
//     status: ftype === 'stop' ? 3 : 2,
//   })
//   if (res.bizCode === 1) {
//   }
// }

// async function getData2(acid: String, ftype: String) {
//   const res: any = await fixActiveStatusApi({
//     id: acid,
//     status: ftype === 'stop' ? 3 : 2,
//   })
//   if (res.bizCode === 1) {
//   }
// }

const handleDateChange = (value: any) => {
  rankData1.date = value
  rankData2.date = value
  rankData3.date = value
  rankData4.date = value
  rankData5.date = value
  rankData6.date = value
}

const handleDateChange1 = (value: any) => {}
</script>
<style lang="scss" scoped>
@import '@/styles/statistics.scss';

.app-rank-box {
  display: flex;
}
.app-box-con {
  padding: 15px !important;
}
.app-rank-box1 {
  padding-top: 0 !important;
}

.app-box-grid {
  display: grid;
  grid-template-columns: repeat(3, 320px);
  grid-template-rows: repeat(1, auto);
  gap: 10px 20px;

  .grid-item {
    padding: 20px;

    .grid-tit {
      font-size: 16px;
      margin-bottom: 20px;
      color: rgba(0, 0, 0, 0.85);
      font-weight: 500;
    }

    .grid-li {
      display: flex;
      align-items: center;
      margin-bottom: 20px;
      cursor: pointer;

      .item-img {
        width: 60px;
        height: 60px;
        margin-right: 12px;
      }

      .item-tit {
        font-size: 16px;
        color: rgba(0, 0, 0, 0.85);
      }

      .item-sub {
        font-size: 14px;
        color: #999;
        margin-top: 6px;
      }
    }
  }
}
</style>
