<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <div class="mg-search-box">
        <el-form ref="searchDataRef" :model="searchData" label-width="130px" size="large" class="search-form">
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="用户昵称">
                <el-input v-model="searchData.nickName" style="width: 80%" placeholder="请输入用户昵称" clearable></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="手机号">
                <el-input v-model="searchData.mobile" style="width: 80%" placeholder="请输入手机号" clearable></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="会员卡号">
                <el-input v-model="searchData.cardNo" style="width: 80%" placeholder="请输入会员卡号" clearable></el-input>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="领取时间">
                <el-date-picker
                  v-model="receiveTime"
                  @change="onDatePick"
                  type="daterange"
                  range-separator="至"
                  style="width: 80%"
                  value-format="YYYY-MM-DD"
                ></el-date-picker>
              </el-form-item>
            </el-col>
          </el-row>

          <el-form-item>
            <el-button size="small" icon="search" round @click="searchFuc">查询</el-button>
          </el-form-item>
        </el-form>
      </div>
      <div class="mg-operation-box">
        <el-button plain size="small" style="margin-left: 20px" type="primary" v-if="checkPermission('RewardListExport')" @click="listExport"
          >导出订单</el-button
        >
      </div>

      <div class="mg-result-box" style="padding: 0 20px">
        <el-table v-if="!table.emptyShow" v-loading="table.listLoading" :data="table.pageData">
          <el-table-column prop="nickName" width="200" label="用户昵称" />
          <el-table-column prop="mobile" width="200" label="手机号" />
          <el-table-column prop="cardNo" width="210" label="会员卡号" />
          <el-table-column prop="receiveTime" width="220" label="领取时间" />
          <el-table-column width="200" label="领券状态">
            <template v-slot="scope">
              <el-text v-if="scope.row.isReceiveCouponSuccess == -1">失败</el-text>
              <el-text v-else-if="scope.row.isReceiveCouponSuccess == 1">成功</el-text>
            </template>
          </el-table-column>
          <el-table-column width="200" label="积分领取状态">
            <template v-slot="scope">
              <el-text v-if="scope.row.isReceiveBonusSuccess == -1">失败</el-text>
              <el-text v-else-if="scope.row.isReceiveBonusSuccess == 1">成功</el-text>
            </template>
          </el-table-column>
          <el-table-column width="200" label="抽奖机会领取状态">
            <template v-slot="scope">
              <el-text v-if="scope.row.isReceiveChanceSuccess == -1" type="warning">失败</el-text>
              <el-text v-else-if="scope.row.isReceiveChanceSuccess == 1" type="warning">成功</el-text>
            </template>
          </el-table-column>

          <el-table-column label="操作" width="200" fixed="right">
            <template v-slot="scope">
              <el-button type="text" size="small" @click="getReceiveListData(scope.row.id)">查看详情</el-button>
            </template>
          </el-table-column>
        </el-table>
        <EmptyArea v-if="table.emptyShow" />
      </div>
      <div class="mg-pagination-box">
        <Pagination
          v-if="table.total > 0"
          :total="table.total"
          :autoScroll="false"
          :page.sync="table.pageIndex"
          :limit.sync="table.pageSize"
          @pagination="paginationFuncOrder"
        />
      </div>
    </div>
    <el-dialog title="领取详情" v-model="dialogReceiveVisible" width="45%" @close="dialogReceiveVisible = false">
      <el-table :data="receiveTable.pageData">
        <el-table-column prop="name" label="奖项" width="200" />
        <el-table-column prop="receiveCount" label="数量" width="120" />
        <el-table-column width="120" label="领取情况">
          <template v-slot="scope">
            <el-text v-if="scope.row.isSuccess">成功</el-text>
            <el-text v-else>失败</el-text>
          </template>
        </el-table-column>
        <el-table-column prop="remark" label="领取详情" width="250" />
        <el-table-column label="操作" width="200" fixed="right">
          <template v-slot="scope">
            <el-button
              type="text"
              v-if="scope.row.isCanRetry && checkPermission('SendReward')"
              size="small"
              @click="rewardRetry(scope.row.surveyID, scope.row.uid)"
              >重试</el-button
            >
          </template>
        </el-table-column>
      </el-table>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="dialogReceiveVisible = false">取消</el-button>
          <el-button type="primary" @click="dialogReceiveVisible = false">确定</el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script lang="ts" setup>
import Pagination from '@/components/Pagination/index.vue'
import EmptyArea from '@/components/MP/empty.vue'
import { onMounted, ref, reactive } from 'vue'
import { getReceiveList, getReceivePrizeDetail, getRewardRetry } from '@/api/survey'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import store from '@/store'
const use_Router = useRouter()
const router = useRoute()

let dialogReceiveVisible = ref(false)
let receiveTime = ref('')
const searchData = reactive({
  nickName: '',
  mobile: '',
  cardNo: '',
  startTime: '',
  endTime: '',
})

let table = reactive({
  pageIndex: 1,
  pageSize: 10,
  total: 0,
  pageData: [],
  listLoading: false,
  emptyShow: false,
})

let receiveTable = reactive({
  pageIndex: 1,
  pageSize: 10,
  total: 0,
  awardId: 0,
  pageData: [],
})

const paginationFuncOrder = (e: any) => {
  table.pageIndex = e.page
  table.pageSize = e.limit
  getList()
}

const searchFuc = () => {
  table.pageIndex = 1
  getList()
}

//领取详情
const getReceiveListData = async (id: number) => {
  const res: any = await getReceivePrizeDetail({
    awardId: id,
  })
  if (res.d.bizCode === 1) {
    dialogReceiveVisible.value = true
    receiveTable.pageData = res.d.data
    receiveTable.awardId = id
  }
}

//领奖重试
const rewardRetry = async (sid: number, uid: number) => {
  const res: any = await getRewardRetry({
    surveyID: sid,
    uid: uid,
  })
  if (res.d.bizCode === 1) {
    ElMessage.success('领奖成功！')
    getReceiveListData(receiveTable.awardId)
  } else {
    ElMessage.error(res.d.msg)
  }
}

const onDatePick = (data: string[]) => {
  searchData.startTime = data ? `${data[0]} 00:00:00` : ''
  searchData.endTime = data ? `${data[1]} 23:59:59` : ''
}

// 导出
const listExport = () => {
  var req = {
    ...searchData,
    ...{ mallID: store.getters.mallId, surveyId: router.query.id, pageSize: table.pageSize, pageIndex: table.pageIndex, prePageIndex: table.pageIndex },
  }
  location.href = `${process.env.VUE_APP_LOCAL}api/wenjuan/Survey/getReceiveListExport${obj2Param(req)}`
}
// 把参数拼接成url
const obj2Param = (obj) => {
  var url = ''
  for (var key in obj) {
    if (obj[key] != null) {
      url += '&' + key + '=' + obj[key]
    }
  }
  if (url != '') {
    url.slice(0, 1)
    url = '?' + url
  }
  return url
}

//查询主订单列表
const getList = async () => {
  table.emptyShow = false
  table.listLoading = true
  var req = {
    ...searchData,
    ...{ mallID: store.getters.mallId, surveyId: router.query.id, pageSize: table.pageSize, pageIndex: table.pageIndex, prePageIndex: table.pageIndex },
  }
  var res: any = await getReceiveList(req)
  table.listLoading = false
  if (res.m == 1 && res.d.bizCode == 1) {
    var orderList = res.d.data.data
    table.pageData = orderList
    table.total = res.d.data.totalCount
  }
  table.emptyShow = !table.pageData.length
}

onMounted(() => {
  // 初始进入后加载数据
  getList()
})
</script>
<style lang="scss" scoped>
.popover-bts {
  display: flex;
  flex-direction: column;
  align-items: flex-end;
}
.table-colum-longtxt {
  display: inline-block;
  white-space: nowrap;
  width: 100%;
  overflow: hidden;
  text-overflow: ellipsis;
}
</style>
