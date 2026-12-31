<template>
  <el-container>
    <el-main>
      <el-form :model="searchForm" size="large" style="overflow: hidden" label-width="auto">
        <el-row>
          <el-col :span="8">
            <el-form-item label="用户ID">
              <el-input v-model="searchForm.userID" placeholder="请输入用户ID" clearable style="width: 320px" disabled></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="会员卡号">
              <el-input v-model="searchForm.memberCardNo" placeholder="请输入会员卡号" clearable style="width: 320px"></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="手机号">
              <el-input v-model="searchForm.mobile" placeholder="请输入手机号" clearable style="width: 320px"></el-input>
            </el-form-item>
          </el-col>
        </el-row>
        <el-form-item label=" " style="margin-bottom: 0">
          <el-button type="primary" round plain size="default" @click="handleSearch">查询</el-button>
        </el-form-item>
      </el-form>
      <el-table :data="tableData.data" v-loading="tableData.isLoading" ref="multipleTable" stripe border>
        <el-table-column label="用户ID" min-width="120">
          <template v-slot="scope">
            <div>{{ scope.row.userID || '-' }}</div>
          </template>
        </el-table-column>
        <el-table-column label="节点ID" prop="guid" />
        <el-table-column label="节点名称" prop="guname" />
        <el-table-column label="会员卡号" min-width="120">
          <template v-slot="scope">
            <div>{{ scope.row.memberCardID || '-' }}</div>
          </template>
        </el-table-column>
        <el-table-column label="手机号" min-width="120">
          <template v-slot="scope">
            <div>{{ scope.row.mobile || '-' }}</div>
          </template>
        </el-table-column>
        <el-table-column label="OpenID" min-width="120">
          <template v-slot="scope">
            <div>{{ scope.row.openID || '-' }}</div>
          </template>
        </el-table-column>
        <el-table-column prop="createTime" label="推送时间" min-width="180"></el-table-column>
        <el-table-column
          v-if="type === 1 && ['lotteryChance', 'reachedChance', 'groupBuyChance', 'gameChance']?.includes(resourceType)"
          prop="ext_times"
          label="每人/次"
          min-width="100"
        ></el-table-column>
        <el-table-column prop="errorMsg" label="备注" min-width="180"></el-table-column>
      </el-table>
      <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
    </el-main>
  </el-container>
</template>
<script setup lang="ts">
import Pagination from '@/components/Pagination/index.vue'

const route = useRoute()

const projectID = ref(Number(route.query.projectID) || 0)
const uid = ref(route.query.uid || '')
const resourceType = ref((route.query.resourceType as string) || '')
const resultType = ref(route.query.resultType !== undefined && route.query.resultType !== '' ? Number(route.query.resultType) : -1)
const mallID = ref(route.query.mallID || 0)
const planID = ref(Number(route.query.planID) || 0)
const startDate = ref(route.query.startDate || '')
const endDate = ref(route.query.endDate || '')
const ruleId = ref(route.query.ruleId || '')
const type = ref(Number(route.query.type) || 0)

// 查询条件
const searchForm = reactive({
  userID: uid.value || '',
  memberCardNo: '',
  mobile: '',
  openID: '',
  guid: '-1',
})

// 表格对象
const tableData = reactive({
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  data: [],
  isLoading: false,
})

const doPagination = (e: any) => {
  tableData.pageIndex = e.page
  tableData.pageSize = e.limit
  handleSearch()
}

/**
 * 查询列表数据
 */
const handleSearch = async () => {
  if (tableData.isLoading) return
  tableData.isLoading = true
  try {
    const params: any = {
      privacyGet: true,
      planID: planID.value,
      mallID: mallID.value,
      projectID: projectID.value,
      resourceType: resourceType.value,
      resultType: resultType.value,
      startDate: startDate.value,
      endDate: endDate.value,
      ruleId: ruleId.value,
      pageIndex: tableData.pageIndex,
      pageSize: tableData.pageSize,
      ...searchForm,
    }

    const res: any = await getStatisticsDetailList(params)
    if (res?.bizCode === 1) {
      tableData.data = res.data?.data || []
      tableData.totalCount = res.data.totalCount || 0
    } else {
      tableData.data = []
      tableData.totalCount = 0
    }
  } catch (e) {}
  tableData.isLoading = false
}

onMounted(() => {
  handleSearch()
})
</script>

<style lang="scss" scoped></style>
