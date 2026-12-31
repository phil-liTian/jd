<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>专用金消费记录</h1>
        <span class="text-btn" @click="$router.go(-1)">
          <el-icon>
            <Back />
          </el-icon>
          <span>返回上一级</span>
        </span>
      </div>
      <div class="mg-tabcon-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="180px" >
            <h3 class="sub-title" style="margin-left: 20px">专用金信息</h3>
            <el-row :gutter="24">
              <el-col :span="12">
                <el-form-item label="专用金账号："> {{ detailInfo.accountNo }} </el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item label="专用金模板名称："> {{ detailInfo.templateName }} </el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item label="专用金余额（元）："> {{ detailInfo.overAmount }} </el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item label="钱包余额（元）："> {{ detailInfo.walletTotalOverAmount }} </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </div>
      </div>
      <div class="mg-result-box">
        <el-table :data="listTable.data" class="dialogTable" style="width: 100%">
          <el-table-column prop="userId" label="用户ID" width="180"> </el-table-column>
          <el-table-column prop="mobile" label="用户手机号" width="180"> </el-table-column>
          <el-table-column prop="walletFeeChangeDate" width="180" label="消费时间"> </el-table-column>
          <el-table-column prop="walletFee" label="消费金额（元）" width="180"> </el-table-column>
          <el-table-column prop="refundFee" label="退款金额（元）" width="180"> </el-table-column>
          <el-table-column prop="verifyChannelDes" label="核销渠道" width="180"> </el-table-column>
          <el-table-column prop="shopName" label="消费商铺" width="180"> </el-table-column>
          <el-table-column prop="mallName" label="消费项目" width="180"> </el-table-column>
          <el-table-column prop="desc" label="操作" width="180">
            <template v-slot="scope">
              <el-button link type="primary" @click="handlerLogs(scope.row)">查看日志</el-button>
            </template>
          </el-table-column>
        </el-table>
      </div>
      <div class="mg-pagination-box">
        <pagination v-model:page="listTable.pageIndex" v-model:limit="listTable.pageSize" :total="listTable.totalCount" @pagination="doPagination" />
      </div>
    </div>
  </div>
  <el-dialog v-model="logobj.show" center title="日志详情" width="800px">
    <el-text>{{ logobj.desc }}</el-text>
    <template #footer>
      <el-button @click="logobj.show = false">关闭</el-button>
    </template>
  </el-dialog>
</template>
<script lang="ts" setup>
import { Search } from '@element-plus/icons-vue'
import type { FormInstance, Action } from 'element-plus'
import { ElText } from 'element-plus'
const route = useRoute()
const use_Router = useRouter()
const mallId = ref(route.query.mallID || 0)
const searchFormRef = ref<FormInstance>()
const ruleFormRef = ref<FormInstance>()
const activeName = ref('shop')
const dialogObj = ref({
  show: false,
  type: 'add',
})
const logobj = ref({
  show: false,
  desc: '',
})
const visible = ref(false)
const visibletop = ref(false)

const dialogFormVisible = ref(false)
const fileList = ref([])
const putInForm = ref({ url: '', id: 0, mallId: 0 })
const isPuting = ref(false)
//列表
let listTable = ref<any>({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  totalPage: 0,
  listLoading: true,
})
//查询条件
let listHeaders = ref<any>({
  pageIndex: 1,
  pageSize: 10,
  mallId: mallId.value,
  id: 0,
})

let detailInfo = ref<any>({
  accountNo: '',
  templateName: '',
  overAmount: 0,
  walletTotalOverAmount: 0,
  mallId: mallId.value,
})

const id = ref(route.query.id)
onMounted(() => {
  getFundDetailData()
})

const getFundDetailData = async () => {
  const res: any = await getFundDetail({
    id: id.value,
    mallId: mallId.value,
  })
  if (res?.bizCode === 1) {
    detailInfo.value = res.data
    listHeaders.value.pageIndex = 1
    listHeaders.value.pageSize = 10
    listHeaders.value.id = detailInfo.value.id
    listHeaders.value.mallId = detailInfo.value.mallId
    mallId.value = detailInfo.value.mallId
    getConsumeListData()
  } else {
    ElMessage.error(res?.msg || '获取失败！')
  }
}

async function getConsumeListData() {
  const res: any = await getUserConsumeRecordListAPI(listHeaders.value)
  if (res?.bizCode === 1) {
    listTable.value = res.data
  } else {
    ElMessage.error(res?.msg || '获取失败！')
  }
  visible.value = true
}

const doPagination = (e: any) => {
  listHeaders.value.pageIndex = e.page
  listHeaders.value.pageSize = e.limit
  getConsumeListData()
}
const handlerLogs = (item: any) => {
  logobj.value = {
    show: true,
    desc: item.desc,
  }
}
</script>
<style lang="scss" scoped></style>
