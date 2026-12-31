<template>
  <div style="padding: 10px">
    <el-container style="background: #fff; padding-top: 12px">
      <el-main>
        <el-form label-width="120" ref="formHeadersRef" :model="formHeaders">
          <el-row>
            <el-col :span="6">
              <el-form-item label="项目名称:" prop="mallName">
                <el-input v-model="formHeaders.mallName" placeholder="请输入项目名称"></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="mallId:" prop="mallId">
                <el-input v-model="formHeaders.mallId" placeholder="请输入mallId"></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="支付宝项目ID:" prop="aliMallId">
                <el-input v-model="formHeaders.aliMallId" placeholder="请输入支付宝项目ID"></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="关联状态:" prop="correlationState">
                <el-select v-model="formHeaders.correlationState" placeholder="请选择">
                  <el-option  :value="item.value" v-for="item in guanlianObj" :key="item.value" :label="item.label" ></el-option>
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
          <el-form-item>
            <el-space :size="24">
              <el-button plain round @click="formBtnHandler('search')" icon="Search" type="primary">搜索</el-button>
              <el-button plain round @click="formBtnHandler('reset')" icon="RefreshLeft" type="primary">重置</el-button>
            </el-space>
          </el-form-item>
          <el-form-item label-width="0">
            <h1 style="margin-right: 12px">项目列表</h1>
            <el-button @click="headerBtnHandler('async')" type="primary">同步集团项目信息</el-button>

            <!-- <el-button @click="headerBtnHandler('refresh')" type="primary">刷新</el-button> -->
          </el-form-item>
          <el-form-item label-width="0">
            <el-table center :data="tableData.data" stripe highlight-current-row>
              <el-table-column label="项目编号" property="mallId" />
              <el-table-column label="项目名称" property="mallName" />
              <el-table-column label="支付宝项目ID" property="aliMallId" />
              <el-table-column label="城市" property="city" />
              <el-table-column label="地址" property="address" />
              <el-table-column label="项目类型" property="mallType" />
              <el-table-column label="关联状态" property="correlationState">
                <template #default="scope">
                  {{guanlianObj.find(item=>item.value === scope.row.correlationState)?.label }}
                </template>
              </el-table-column>
              <el-table-column label="操作" width="130" fixed="right">
                <template #default="scope">
                  <el-button link @click="openDialog(scope.row)" size="small" type="primary">
                    {{ scope.row.correlationState !== 1 ? '关联' : '编辑' }}
                  </el-button>
                </template>
              </el-table-column>
            </el-table>
          </el-form-item>
          <el-form-item label-width="0">
            <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize"
              :total="tableData.totalCount" @pagination="doPagination" />
          </el-form-item>
        </el-form>
      </el-main>
    </el-container>
    <el-dialog v-model="dialogVisible" title="关联支付宝项目ID" center width="40%" :before-close="handleClose">
      <el-form :model="form" label-width="150px">
        <el-form-item label="需关联的支付宝项目id">
          <el-input v-model.number="form.aliMallId" placeholder="请输入需关联的支付宝项目id" ></el-input>
        </el-form-item>
        <el-form-item label="待关联项目名称">
          <el-input v-model="form.mallName" placeholder="请输入关联项目名称"  :disabled="form.type==='关联'"></el-input>
        </el-form-item>
        <el-form-item label="待关联项目id">
          <el-input v-model="form.mallId" placeholder="请输入待关联项目id" :disabled="form.type==='关联'"></el-input>
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="dialogVisible = false">取消</el-button>
          <el-button type="primary" @click="submitForm">
            立即关联
          </el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script lang="ts" setup>
const route =  useRoute()
const router = useRouter()
const groupId = ref(route.query.mgroupID || 0)
const formHeadersRef = ref<FormInstance>()
const formHeaders = ref({
  mallName: '',
  mallId: '',
  aliMallId: '',
  correlationState: '',
  pageIndex: 1,
  pageSize: 10,
  prePageIndex: 1,
  lastId: 0,
  groupId:groupId.value ,
})
const guanlianObj = ref(
 [ {value:0,label:'未关联'},
  {value:1,label:'已关联'},
  {value:2,label:'关联失败'},
]
)
const tableData = ref<any>({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  totalPage: 0,
  listLoading: true,
})

const doPagination = (e: any) => {
  formHeaders.value.pageIndex = e.page
  formHeaders.value.pageSize = e.limit
  getList()
}

const getList = async () => {
  const res: any = await alipayGetFundMallListAPI(formHeaders.value)
  if (res?.bizCode === 1 && res?.data?.data?.length) {
    tableData.value = res.data
  } 
}

const formBtnHandler = (type: string) => {
  if (type === 'search') {
    handleSearch()
  } else if (type === 'reset') {
    if (!formHeadersRef.value) return
    formHeadersRef.value.resetFields()
    handleSearch()
  }
}

const handleSearch = () => {
  formHeaders.value.pageIndex = 1
  formHeaders.value.prePageIndex = 1
  formHeaders.value.lastId = 0
  getList()
}

const headerBtnHandler = async(type: string) => {
  if (type === 'refresh') {
    getList()
  }else if(type === 'async'){
   const res:any = await alipayFundMallSyncFundMallAPI({mallId:0,groupId:groupId.value})
   if(res.bizCode === 1){
    ElMessage.success('同步成功')
    getList()
  }
}
}

const dialogVisible = ref(false)
const form = ref({
  mallId: '',
  mallName: '',
  aliMallId: '',
  id:'',
  groupId:groupId.value ,
  type:'',
})

const openDialog = (row: any) => {
  form.value.mallId = row.mallId
  form.value.mallName = row.mallName
  form.value.aliMallId = row.aliMallId || ''
  form.value.id = row.id
  form.value.type =row.correlationState !== 1?'关联' : '编辑'
  dialogVisible.value = true
}

const handleClose = (done: () => void) => {
  ElMessageBox.confirm('确认关闭？')
    .then(() => {
      done()
    })
    .catch(() => {
      // catch error
    })
}

const submitForm = async () => {
  const res: any = await alipaycorrelateAPI({
    mallId: form.value.mallId,
    aliMallId: form.value.aliMallId,
    id:form.value.id,
    groupId:groupId.value ,
  })
  if (res.bizCode === 1) {
    ElMessage.success('关联成功')
    dialogVisible.value = false
    getList()
  } else {
    ElMessage.error(res.msg || '关联失败，请重试！')
  }
}

onMounted(() => {
  getList()
})
</script>

<style lang="scss" scoped>
// 可以在这里添加任何需要的样式</style>
