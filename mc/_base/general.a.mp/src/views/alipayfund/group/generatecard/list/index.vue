<template>
  <el-card style="margin: 0 12px">
    <h3>制卡单列表</h3>
    <el-divider />
    <el-form ref="formRef" :model="formData" label-width="130px">
      <el-row :gutter="20">
        <el-col :span="8">
          <el-form-item label="制卡单编号" prop="generateNo">
            <el-input v-model="formData.generateNo" placeholder="请输入制卡单编号" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="制卡单描述" prop="description">
            <el-input v-model="formData.description" placeholder="请输入制卡单描述" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="12">
          <el-form-item label="卡面值区间" prop="faceValue">
            <el-input-number controls-position="right" v-model="formData.minFaceValue" placeholder="最小值" :min="0" :precision="2" style="width: 210px" />
            <span style="margin: 0 5px">-</span>
            <el-input-number controls-position="right" v-model="formData.maxFaceValue" placeholder="最大值" :min="0" :precision="2" style="width: 210px" />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="资金池账户名称" prop="accountName">
            <el-input v-model="formData.accountName" placeholder="请输入资金池账户名称" clearable />
          </el-form-item>
        </el-col>

        <el-col :span="8">
          <el-form-item label="资金池账户ID" prop="rechargeId">
            <el-input v-model="formData.rechargeId" placeholder="请输入资金池账户ID" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="12">
          <el-form-item label="用户绑卡截止时间" prop="moneyActivateEndTime">
            <el-date-picker
              v-model="dateRange"
              type="daterange"
              range-separator="至"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              value-format="YYYY-MM-DD HH:mm:ss"
              format="YYYY-MM-DD HH:mm:ss"
              :default-time="[new Date(0, 0, 0, 0, 0, 0), new Date(0, 0, 0, 23, 59, 59)]"
              style="width: 100%"
            />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="制卡状态" prop="cardGenerateStatus">
            <el-select v-model="formData.cardGenerateStatus" placeholder="请选择制卡状态" clearable>
              <el-option v-for="item in cardStatusOptions" :key="item.value" :label="item.label" :value="item.value" />
            </el-select>
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item>
        <el-button round plain type="primary" icon="Search" @click="handleSearch">查询</el-button>
        <el-button round plain icon="RefreshLeft" type="primary" @click="handleReset">重置</el-button>
      </el-form-item>
      <el-divider></el-divider>
      <el-form-item label-width="0">
        <el-button type="primary" icon="Plus" @click="handleCreate">创建制卡单</el-button>
        <el-button type="primary" icon="Refresh" @click="handleRefresh">刷新</el-button>
        <el-button type="primary" icon="Download" @click="handleExport">导出</el-button>
      </el-form-item>
    </el-form>
    <el-table v-loading="tableData.listLoading" :data="tableData.data" stripe style="width: 100%">
      <el-table-column prop="generateNo" label="制卡单编号" width="180" />
      <el-table-column prop="description" label="制卡单描述" width="180" />
      <el-table-column prop="faceValue" label="卡面值" width="100">
        <template #default="scope">
          {{ scope.row.faceValue ? `¥${scope.row.faceValue}` : '-' }}
        </template>
      </el-table-column>
      <el-table-column prop="count" label="制卡数量" width="100" />
      <el-table-column prop="totalAmount" label="投放总额" width="120">
        <template #default="scope">
          {{ scope.row.totalAmount ? `¥${scope.row.totalAmount}` : '-' }}
        </template>
      </el-table-column>
      <el-table-column prop="accountName" label="资金池账户名称" width="180" />
      <el-table-column prop="rechargeId" label="资金池账户ID" width="180" />
      <el-table-column prop="moneyActivateEndTime" label="用户绑卡截止时间" width="180" />
      <el-table-column prop="updateTime" label="更新时间" width="180" />
      <el-table-column prop="operator" label="操作人" width="120" />
      <el-table-column prop="cardGenerateStatusStr" label="制卡状态" width="120" />
      <el-table-column label="操作" fixed="right" width="280">
        <template #default="scope">
          <el-button type="primary" link @click="handlerCardStatusBtn(scope.row)">{{ cardStatusHandler[scope.row.cardGenerateStatus] }}</el-button>
          <el-button type="primary" link @click="handleDistribution(scope.row)" v-if="scope.row.putinForTarget">投放名单</el-button>
          <el-button type="primary" link @click="handlerCardStatusBtn(scope.row, 'submit')" v-if="scope.row.cardGenerateStatus === 0">提交制卡</el-button>
          <el-button type="primary" link @click="handlerCardStatusBtn(scope.row, 'submit')" v-if="[3, 5].includes(scope.row.cardGenerateStatus)">重新提交制卡</el-button>
        </template>
      </el-table-column>
    </el-table>
    <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
  </el-card>
  <el-dialog title="投放" v-model="dialogFormShow" width="30%">
    <el-row>
      <el-col :span="6">
        <el-upload
          key="userupload"
          action="#"
          :limit="1"
          :file-list="fileList"
          :http-request="
            (res) => {
              uploadFileHandle(res)
            }
          "
          ref="uploadEl"
        >
          <el-button size="small" type="primary" icon="Upload">点击上传</el-button>
        </el-upload>
      </el-col>
      <el-col :span="6">
        <a href="/a/general/template/投放名单模板.xlsx" download="投放名单模板.xlsx">
          <el-button size="small" type="success" icon="Download"> 模板下载 </el-button>
        </a>
      </el-col>
      <el-col :span="6">
        <el-button size="small" type="info" icon="Notebook" @click="toPutIn">投放记录</el-button>
      </el-col>
    </el-row>
    <template #footer>
      <div class="dialog-footer">
        <el-button @click="dialogFormShow = false">取消</el-button>
        <el-button type="primary" @click="putInClick" :loading="isPuting">保 存</el-button>
      </div>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
const route = useRoute()
const router = useRouter()
const formRef = ref<any>()
const dateRange = ref<any>(null)
const groupId = ref(route.query.mgroupID || 0)
const mallId = ref(route.query.mallID || 0)
const templateNo = ref(route.query.templateNo || 0)
const formData = ref({
  generateNo: '',
  description: '',
  minFaceValue: undefined,
  maxFaceValue: undefined,
  accountName: '',
  rechargeId: '',
  moneyActivateEndTimeStart: '',
  moneyActivateEndTimeEnd: '',
  cardGenerateStatus: '',
  pageIndex: 1,
  pageSize: 10,
  groupId: groupId.value,
  templateNo: templateNo.value,
})

const dialogFormShow = ref(false)
const putInForm = ref({ url: '', id: 0, groupId: groupId.value })
const isPuting = ref(false)
const fileList = ref([])
const cardStatusHandler = ref<any>({
  0: '编辑', // '待提交', // '待制卡',
  1: '去处理', // '已提交', // '已受理',
  2: '去处理', // '已提交', // '处理中',
  3: '编辑', // '制卡异常', // '待重试', //处理失败，有异常
  4: '去处理', // '已生成', //'已完成',
  5: '编辑', // '已取消', // '已取消',
})
// 制卡状态选项
const cardStatusOptions = ref([
  { value: 0, label: '待制卡' },
  { value: 1, label: '已受理' },
  { value: 2, label: '处理中' },
  { value: 3, label: '待重试' },
  { value: 4, label: '制卡已生成' },
  { value: 5, label: '制卡已取消' },
])
const uploadFileHandle = useDebounce(async (obj: any) => {
  let res = await uploadFile(obj)
  putInForm.value.url = res.fullPath
})
//制卡单状态处理
const handlerCardStatusBtn = useDebounce(async (item: any, type?: string) => {
  if ([0, 3, 5].includes(item.cardGenerateStatus)) {
    if (type === 'submit') {
      //点击确认
      ElMessageBox({
        title: '提示',
        message: [3, 5].includes(item.cardGenerateStatus) ? '确认提交制卡单' : '确认重新提交制卡',
      }).then(async (Action: any) => {
        const res: any = await submitCardGenerateAPI({ mallId: mallId.value, id: item.id, groupId: groupId.value })
        if (res?.bizCode === 1) {
          ElMessage.success('操作成功')
          getList()
        }
      })
    } else {
      router.push({
        name: 'alipayfund-group-generatecard-create',
        query: {
          gid: item.id,
          mallID: route.query.mallID,
          mgroupID: groupId.value,
          pgtype: 'edit',
          tpid: templateNo.value,
        },
      })
    }
  } else {
    //去处理 打开支付宝页面
    window.open('https://fundapplication.alipay.com/employment/welcome', 'blank')
  }
})
let tableData = ref<any>({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  totalPage: 0,
  listLoading: true,
})

// 监听日期范围变化
watch(
  () => dateRange.value,
  (val) => {
    if (val && val.length === 2) {
      formData.value.moneyActivateEndTimeStart = val[0]
      formData.value.moneyActivateEndTimeEnd = val[1]
    } else {
      formData.value.moneyActivateEndTimeStart = ''
      formData.value.moneyActivateEndTimeEnd = ''
    }
  },
  { deep: true }
)

// 初始化
onMounted(() => {
  getList()
})

// 查询
const handleSearch = () => {
  tableData.value.pageIndex = 1
  getList()
}

// 重置
const handleReset = () => {
  formRef.value.resetFields()
  dateRange.value = []
  formData.value = {
    generateNo: '',
    description: '',
    minFaceValue: undefined,
    maxFaceValue: undefined,
    accountName: '',
    rechargeId: '',
    moneyActivateEndTimeStart: '',
    moneyActivateEndTimeEnd: '',
    cardGenerateStatus: '',
    pageIndex: 1,
    pageSize: 10,
    groupId: groupId.value,
    templateNo: templateNo.value,
  }
  getList()
}

// 刷新
const handleRefresh = () => {
  getList()
}

// 创建制卡单
const handleCreate = () => {
  router.push({
    name: 'alipayfund-group-generatecard-create',
    query: {
      mallID: route.query.mallID,
      mgroupID: groupId.value,
      pgtype: 'add',
      tpid: templateNo.value,
    },
  })
}

// 投放名单
const handleDistribution = (row: any) => {
  dialogFormShow.value = true
  putInForm.value.id = row.id
}

// 导出
const handleExport = async () => {
  const res: any = await exportGenerateCardListAPI({
    ...formData.value,
    pageIndex: tableData.value.pageIndex,
    pageSize: tableData.value.pageSize,
  })
  let tipsObj = { type: 'success', text: '' }
  if (res?.bizCode === 1) {
    tipsObj.text = '任务生成成功, 是否前往下载中心?'
  } else if (res?.bizCode === 2000) {
    tipsObj = { type: 'error', text: res?.msg || '任务生成成功, 是否前往下载中心?' }
  } else {
    ElMessage.error(res?.msg || '导出失败，请重试！')
    return
  }
  ElMessageBox({
    title: '提示',
    message: tipsObj.text,
    type: tipsObj.type === 'error' ? 'error' : 'success',
    showCancelButton: true,
    center: true,
  }).then(() => {
    // 跳转到下载中心
    var url = `${config.local}/a/home/export/list?mgroupID=${groupId.value}`
    window.open(url)
    console.log('跳转到下载中心')
  })
}

// 分页处理
const doPagination = (e: any) => {
  formData.value.pageIndex = e.page
  formData.value.pageSize = e.limit
  getList()
}

// 获取列表数据
const getList = async () => {
  tableData.value.listLoading = true
  const params = {
    ...formData.value,
    mallId: route.query.mallID,
    groupId: groupId.value,
  }

  const res: any = await getGenerateCardListAPI(params)

  if (res.bizCode === 1) {
    tableData.value = res.data
  }
}
async function putInClick() {
  if (!putInForm.value.url) {
    ElMessage.error('请上传文件')
  }
  if (isPuting.value) {
    ElMessage.error('请勿重复点击')
    return
  }
  isPuting.value = true
  const res: any = await putintargetuserputInAPI(putInForm.value)
  if (res?.bizCode == 1) {
    ElMessage.success('投放成功')
    dialogFormShow.value = false
  }
  isPuting.value = false
}
function toPutIn() {
  if (isNullOrEmpty(route.query.mallID)) {
    router.push({
      name: 'alipayfund-group-putinrecord',
      query: {
        mallID: 0,
        mgroupID: groupId.value,
      },
    })
  } else {
    router.push({
      name: 'alipayfund-putinrecord',
      query: {
        mallID: route.query.mallID,
        mgroupID: groupId.value,
      },
    })
  }
}
</script>

<style lang="scss" scoped></style>
