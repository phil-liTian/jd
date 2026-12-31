<template>
  <el-container>
    <el-main>
      <div style="margin-bottom: 20px" v-if="resultType === 2">
        <el-button link type="danger">提示：营销资源推送失败，若备注栏显示接口超时，则需要先确认用户是否实际已经收到，若实际未收到，再进行人工补发。</el-button>
      </div>
      <el-form :model="searchForm" size="large" style="overflow: hidden" label-width="auto">
        <el-row>
          <el-col :span="8">
            <el-form-item label="用户ID">
              <el-input v-model="searchForm.userID" placeholder="请输入用户ID" clearable style="width: 320px"></el-input>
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

          <el-col :span="8">
            <el-form-item label="OpenID">
              <el-input v-model="searchForm.openID" placeholder="请输入" clearable style="width: 320px"></el-input>
            </el-form-item>
          </el-col>

          <el-col :span="8">
            <el-form-item label="节点">
              <el-select v-model="searchForm.guid" placeholder="请选择节点" style="width: 320px">
                <el-option v-for="item in guidList" :key="item.value" :label="item.label" :value="item.value" />
              </el-select>
            </el-form-item>
          </el-col>
        </el-row>
        <el-form-item label=" " style="margin-bottom: 0">
          <el-button type="primary" round plain size="default" @click="handleSearch">查询</el-button>
        </el-form-item>
      </el-form>
      <div style="width: 100%">
        <el-row justify="space-between">
          <el-icon size="20" style="margin-left: auto; margin-bottom: 20px; cursor: pointer" @click="handleDownload"><Download /></el-icon>
        </el-row>
      </div>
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
import config from '@/utils/config'
import Pagination from '@/components/Pagination/index.vue'
import { Download } from '@element-plus/icons-vue'

const instance = getCurrentInstance()
const { $commonJS } = instance?.appContext.config.globalProperties

const route = useRoute()

const projectID = ref(Number(route.query.projectID) || 0)
const resourceType = ref((route.query.resourceType as string) || '')
const resultType = ref(Number(route.query.resultType) || 0)
const mallID = ref(route.query.mallID || 0)
const planID = ref(Number(route.query.planID) || 0)
const startDate = ref(route.query.startDate || '')
const endDate = ref(route.query.endDate || '')
const ruleId = ref(route.query.ruleId || '')
const type = ref(Number(route.query.type) || 0)
const guidList = ref<any>([{ label: '全部节点', value: '-1' }])
const title = ref(route.query.title || '')

// 查询条件
const searchForm = reactive({
  userID: '',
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

/**
 * 下载
 */
const handleDownload = async () => {
  if (tableData.totalCount === 0) {
    ElMessage.error('暂无数据')
    return
  }
  const params: any = {
    title: title.value,
    privacyExport: true,
    projectID: projectID.value,
    mallID: mallID.value,
    planID: planID.value,
    resourceType: resourceType.value,
    resultType: resultType.value,
    startDate: startDate.value,
    endDate: endDate.value,
    ruleId: ruleId.value,
    ...searchForm,
  }

  const res: any = await exportPushResultDetail(params)
  if (res?.bizCode === 1 && res.data) {
    const { mallID, groupID } = res.data
    ElMessageBox.confirm('任务生成成功, 是否前往下载中心?', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      roundButton: true,
      type: 'success',
    }).then(() => {
      window.open($commonJS.getDownLoadUrl(groupID > 0 ? groupID : 0, mallID > 0 ? mallID : 0), '_blank')
    })
  } else {
    ElMessage.error(res?.msg || '下载失败，请稍后重试！')
  }
}

const getPlanDetail = async () => {
  const para: any = {
    planID: planID.value,
    projectID: projectID.value,
    gutype: 7,
  }
  const res: any = await getMarketingPlanGroupgetPlanBriefInfoList(para)
  if (res.bizCode === 1 && res.data) {
    let result = res.data.guMap
    result = result.map((obj: any) => {
      let key = Object.keys(obj)[0]
      let value = `${obj[key]}`
      return { value: key, label: value }
    })
    result.unshift({ label: '全部节点', value: '-1' })
    guidList.value = result
  }
}

onMounted(() => {
  handleSearch()
  getPlanDetail()
})
</script>

<style lang="scss" scoped></style>
