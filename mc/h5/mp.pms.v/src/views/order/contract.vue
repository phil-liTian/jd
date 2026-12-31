<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <div class="mg-con-box pm-con">
        <div class="mg-search-box">
          <el-form ref="searchDataRef" :model="searchData" label-width="150px" size="large" class="search-form">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="合同名称">
                  <el-select-v2 v-model="searchData.contractId" :options="contractNameList" clearable filterable placeholder="请选择" style="width: 80%" />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="合同编号">
                  <el-select-v2 v-model="searchData.contractId" :options="contractNoList" clearable filterable placeholder="请选择" style="width: 80%" />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="甲方合同主体">
                  <el-select-v2 v-model="searchData.partyFirstId" :options="partyFirstList" clearable filterable placeholder="请选择" style="width: 80%" />
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="乙方合同主体">
                  <el-select-v2 v-model="searchData.partySecondId" :options="partySecondList" clearable filterable placeholder="请选择" style="width: 80%" />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="首次录入人">
                  <el-input v-model="searchData.creater" style="width: 80%" placeholder="请输入录入人账号或姓名" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="首次录入时间">
                  <el-date-picker
                    v-model="createTime"
                    @change="onDatePick($event, 0)"
                    type="daterange"
                    range-separator="至"
                    style="width: 80%"
                    value-format="YYYY-MM-DD"
                  ></el-date-picker>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="合同开始时间">
                  <el-date-picker
                    v-model="startTime"
                    @change="onDatePick($event, 2)"
                    type="daterange"
                    range-separator="至"
                    style="width: 80%"
                    value-format="YYYY-MM-DD"
                  ></el-date-picker>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="合同结束时间">
                  <el-date-picker
                    v-model="endTime"
                    @change="onDatePick($event, 3)"
                    type="daterange"
                    range-separator="至"
                    style="width: 80%"
                    value-format="YYYY-MM-DD"
                  ></el-date-picker>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="实际签约时间">
                  <el-date-picker
                    v-model="signTime"
                    @change="onDatePick($event, 1)"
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
              <el-button size="small" round @click="resetSearchData">重置</el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
          <el-button plain size="small" type="primary" v-if="table.pageData.length && checkPermission('CheckContractExport')" @click="listExport"
            >导出数据</el-button
          >
        </div>

        <div class="mg-result-box">
          <el-table v-if="!table.emptyShow" v-loading="table.listLoading" :data="table.pageData">
            <el-table-column prop="id" width="100" label="序号" />
            <el-table-column prop="contractNo" width="180" label="合同编号" />
            <el-table-column prop="contractName" width="180" label="合同名称" />
            <el-table-column prop="contractDecimal" width="180" label="合同金额" />
            <el-table-column width="160" label="甲方合同主体">
              <template v-slot="scope">
                <el-tooltip placement="top">
                  <template #content>{{ scope.row.partyFirsts }}</template>
                  <span class="table-colum-longtxt">{{ scope.row.partyFirsts }}</span>
                </el-tooltip>
              </template>
            </el-table-column>
            <el-table-column prop="partySecondName" width="160" label="乙方合同主体" />
            <el-table-column prop="signTime" width="160" label="实际签约时间" />
            <el-table-column prop="startTime" width="160" label="合同开始时间" />
            <el-table-column prop="endTime" width="160" label="合同结束时间" />
            <el-table-column prop="creater" width="160" label="首次录入人" />
            <el-table-column prop="createTime" width="160" label="首次录入时间" />
            <el-table-column prop="initialOrderCount" width="160" label="关联首签主订单数量(单)" />
            <el-table-column prop="maintOrderCount" width="160" label="关联维保主订单数量(单)" />
            <el-table-column label="操作" width="320" fixed="right">
              <template v-slot="scope">
                <template v-for="(item, index) in scope.row.operate" :key="item.type">
                  <el-button v-if="index < 2" type="text" size="small" @click="operate(item.name, scope)">{{ item.name }}</el-button>
                </template>
                <el-popover placement="bottom-end" :width="150" trigger="hover" v-if="scope.row.operate.length > 2">
                  <div class="popover-bts">
                    <template v-for="(item, index) in scope.row.operate" :key="item.type">
                      <el-button v-if="index >= 2" type="text" size="small" @click="operate(item.name, scope)">{{ item.name }}</el-button>
                    </template>
                  </div>
                  <template #reference>
                    <el-button type="text" size="small"
                      >更多<el-icon class="el-icon--right"> <ArrowDown /> </el-icon
                    ></el-button>
                  </template>
                </el-popover>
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
    </div>
    <el-dialog v-model="editDialogVisible" title="合同编辑" width="30%">
      <el-form :model="contractForm" ref="ruleFormRef" :rules="rules" class="order-form">
        <el-form-item label="合同名称" prop="contractName" label-width="150px">
          <el-input v-model="contractForm.contractName" placeholder="请输入合同名称" clearable maxlength="250" show-word-limit></el-input>
        </el-form-item>
        <el-form-item label="合同金额" prop="contractDecimal" label-width="150px">
          <el-input-number
            v-model="contractForm.contractDecimal"
            :precision="2"
            placeholder="请输入合同金额"
            :controls="false"
            :max="99999999.99"
            style="width: 100%"
          />
        </el-form-item>
        <el-form-item label="甲方合同主体" prop="partyFirstList" label-width="150px">
          <el-select
            v-model="partyFirstModel"
            @change="changePartyFirst"
            value-key="id"
            placeholder="请选择"
            multiple
            filterable
            allow-create
            style="width: 100%"
          >
            <el-option v-for="item in partyFirstListEdit" :key="item.id" :label="item.name" :value="item" />
          </el-select>
        </el-form-item>
        <el-form-item label="乙方合同主体" prop="partySecondId" label-width="150px">
          <el-select v-model="contractForm.partySecondId" @change="changePartySecond" placeholder="请选择" style="width: 100%">
            <el-option v-for="item in partySecondList" :key="item.value" :label="item.label" :value="item.value" />
          </el-select>
        </el-form-item>
        <el-form-item label="合同周期" prop="startTime" label-width="150px">
          <el-date-picker
            v-model="contractWeek"
            @change="changeContractWeek"
            type="daterange"
            range-separator="-"
            start-placeholder="开始时间"
            end-placeholder="结束时间"
            value-format="YYYY-MM-DD HH:mm:ss"
            :default-time="defaultTimeRange"
            style="width: 100%"
          />
        </el-form-item>
        <el-form-item label="实际签约时间" prop="signTime" label-width="150px">
          <el-date-picker v-model="contractForm.signTime" type="datetime" placeholder="请选择时间" value-format="YYYY-MM-DD HH:mm:ss" style="width: 100%" />
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="editDialogVisible = false">取消</el-button>
          <el-button type="primary" @click="submit(ruleFormRef)" :loading="loadingSubmit"> 确定 </el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script lang="ts" setup>
import Pagination from '@/components/Pagination/index.vue'
import EmptyArea from '@/components/MP/empty.vue'
import { ElMessage } from 'element-plus'
import { getContractPagerList, getContractDownList, getContractDetail, contractSave } from '@/api/order/index'
import { getBriList, getBasicData } from '@/api/service/index'
import { onMounted, ref, reactive, onActivated } from 'vue'
import { obj2Param } from './components/util/orderUtil'
import { downloadFile } from '@/utils/download'
import checkPermission from '@/utils/permission'

let createTime = ref('')
let endTime = ref('')
let signTime = ref('')
let startTime = ref('')
let partyFirstList = reactive([])
let partyFirstListEdit = reactive([])
let partySecondList = reactive([])
let contractNameList = reactive([])
let contractNoList = reactive([])
let editDialogVisible = ref(false)
let loadingSubmit = ref(false)
const defaultTimeRange = ref([new Date(2000, 1, 1, 0, 0, 0), new Date(2000, 2, 1, 23, 59, 59)])
const contractForm = reactive({
  contractDecimal: '',
  contractName: '',
  contractStart: '',
  endTime: '',
  partyFirstList: [],
  partySecondId: '',
  partySecondName: '',
  signTime: '',
  startTime: '',
})
const partyFirstModel = ref([])
const contractWeek = ref([])
const ruleFormRef = ref()
const searchData = reactive({
  contractId: '',
  partyFirstId: '',
  partySecondId: '',
  createTime1: '',
  createTime2: '',
  creater: '',
  endTime1: '',
  endTime2: '',
  signTime1: '',
  signTime2: '',
  startTime1: '',
  startTime2: '',
})

let table = reactive({
  pageIndex: 1,
  pageSize: 10,
  total: 0,
  pageData: [],
  listLoading: false,
  emptyShow: false,
})

const rules = reactive({
  contractName: [{ required: true, trigger: 'blur', message: '请输入合同名称' }],
  contractDecimal: [{ required: true, trigger: 'blur', message: '请输入合同金额' }],
  partyFirstList: [{ required: true, trigger: 'change', message: '请选择甲方合同主体' }],
  partySecondId: [{ required: true, trigger: 'change', message: '请选择乙方合同主体' }],
  startTime: [{ required: true, trigger: 'change', message: '请选择合同周期' }],
  signTime: [{ required: true, trigger: 'change', message: '请选择实际签约时间' }],
})

const changeContractWeek = (val) => {
  contractForm.startTime = val?.length ? val[0] : ''
  contractForm.endTime = val?.length ? val[1] : ''
}
const changePartyFirst = (val) => {
  partyFirstModel.value.forEach((ele, index) => {
    if (!isJSON(ele) && isSpace(ele)) {
      partyFirstModel.value.splice(index, 1)
    }
  })
}
const changePartySecond = (val) => {
  partySecondList.forEach((ele) => {
    if (val == ele.value) {
      contractForm.partySecondName = ele.label
    }
  })
}
const isJSON = (value) => {
  return typeof value === 'object'
}
const isSpace = (value) => {
  return /\s/.test(value)
}
const submit = (ruleFormRef: any) => {
  if (!ruleFormRef) return
  ruleFormRef.validate((valid) => {
    if (valid) {
      save()
    } else {
      console.log('error submit!')
    }
  })
}
const save = async () => {
  loadingSubmit.value = true
  contractForm.partyFirstList = []
  let isHasNewPartyFirst = false //是否有新建甲方合同主体
  partyFirstModel.value.forEach((element) => {
    if (!isJSON(element)) {
      let data = {
        id: 0,
        name: element,
      }
      contractForm.partyFirstList.push(data)
      isHasNewPartyFirst = true
    } else {
      contractForm.partyFirstList.push(element)
    }
  })
  var res: any = await contractSave(contractForm)
  loadingSubmit.value = false
  if (res.m === 1 && res.d.bizCode === 1) {
    ElMessage.success(res.d.msg)
    editDialogVisible.value = false
    getList()
    if (isHasNewPartyFirst) {
      //刷新甲方合同数据
      getPartyFirstList()
    }
  } else {
    ElMessage.error(res.d.msg)
  }
}
const onDatePick = (data: string[], type: number) => {
  switch (type) {
    case 0:
      searchData.createTime1 = data ? data[0] + ' 00:00:00' : ''
      searchData.createTime2 = data ? data[1] + ' 23:59:59' : ''
      break
    case 1:
      searchData.signTime1 = data ? data[0] + ' 00:00:00' : ''
      searchData.signTime2 = data ? data[1] + ' 23:59:59' : ''
      break
    case 2:
      searchData.startTime1 = data ? data[0] + ' 00:00:00' : ''
      searchData.startTime2 = data ? data[1] + ' 23:59:59' : ''
      break
    case 3:
      searchData.endTime1 = data ? data[0] + ' 00:00:00' : ''
      searchData.endTime2 = data ? data[1] + ' 23:59:59' : ''
      break
  }
}

const paginationFuncOrder = (e: { page: number; limit: number }) => {
  table.pageIndex = e.page
  table.pageSize = e.limit
  getList()
}

const searchFuc = () => {
  table.pageIndex = 1
  getList()
}

const resetSearchData = () => {
  Object.assign(searchData, {
    contractId: '',
    partyFirstId: '',
    partySecondId: '',
    createTime1: '',
    createTime2: '',
    creater: '',
    endTime1: '',
    endTime2: '',
    signTime1: '',
    signTime2: '',
    startTime1: '',
    startTime2: '',
  })
  createTime.value = ''
  signTime.value = ''
  startTime.value = ''
  endTime.value = ''
  searchFuc()
}

// 导出
const listExport = async () => {
  var req = {
    ...searchData,
    ...{ pageSize: table.pageSize, pageIndex: table.pageIndex },
  }
  location.href = `${process.env.VUE_APP_PMSAPI_PROXY}/order/contract/export${obj2Param(req)}`
}

const getListString = (list: any[]) => {
  if (!list || list.length == 0) {
    return ''
  }
  let str = ''
  list.forEach((ele, index) => {
    str += list.length === index + 1 ? ele.name : ele.name + ','
  })
  return str
}
//查询主订单列表
const getList = async () => {
  table.emptyShow = false
  table.listLoading = true
  var req = {
    ...searchData,
    ...{ pageSize: table.pageSize, pageIndex: table.pageIndex },
  }
  var res: any = await getContractPagerList(req)
  table.listLoading = false
  if (res.m === 1 && res.d.bizCode === 1) {
    var orderList = res.d.data.data
    orderList.forEach((element) => {
      element.partyFirsts = getListString(element.partyFirstList)
      element.operate = []
      element.operate.push({
        type: 1,
        name: '查看关联首签主订单',
      })
      element.operate.push({
        type: 2,
        name: '查看关联维保主订单',
      })
      if (element.fileList && element.fileList.length > 0) {
        element.operate.push({
          type: 3,
          name: '下载合同附件',
        })
      }
      if (checkPermission('CheckUpdateContract')) {
        element.operate.push({
          type: 4,
          name: '编辑',
        })
      }
    })
    table.pageData = orderList
    table.total = res.d.data.totalCount
  }
  table.emptyShow = !table.pageData.length
}
const operate = (name: string, scope: { row: { id: number; contractNo: string; fileList: any } }) => {
  switch (name) {
    case '查看关联首签主订单':
      window.open(`${process.env.VUE_APP_LOCAL}a/pms2/order/manage?contractNo=${scope.row.contractNo}&orderType=1`)
      break
    case '查看关联维保主订单':
      window.open(`${process.env.VUE_APP_LOCAL}a/pms2/order/manage?contractNo=${scope.row.contractNo}&orderType=2`)
      break
    case '编辑':
      editDialogVisible.value = true
      getDetail(scope.row.id)
      break
    case '下载合同附件':
      downloadFiles(scope.row.fileList)
      break
  }
}
const downloadFiles = (files) => {
  if (files && files.length) {
    files.forEach((f) => {
      const { url, name } = f
      downloadFile(url, name)
    })
  }
}
// 获取甲方合同数据
const getPartyFirstList = async () => {
  const res: any = await getBriList({})
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    result.map((item: any) => {
      partyFirstList.push({
        value: item.id,
        label: item.name,
      })
      partyFirstListEdit.push(item)
    })
  }
}

// 获取乙方合同数据
const getPartySecondList = async () => {
  const res: any = await getBasicData({ code: '29' })
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    result.map((item: any) => {
      partySecondList.push({
        value: Number(item.code),
        label: item.name,
      })
    })
  }
}
// 获取合同下拉数据
const getContractList = async () => {
  const res: any = await getContractDownList({})
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    result.map((item: any) => {
      contractNameList.push({
        value: item.id,
        label: item.contractName,
      })
      contractNoList.push({
        value: item.id,
        label: item.contractNo,
      })
    })
  }
}
// 获取合同详情
const getDetail = async (id: number) => {
  partyFirstModel.value = []
  const res: any = await getContractDetail({ id })
  if (res.m === 1 && res.d.bizCode === 1) {
    Object.assign(contractForm, res.d.data)
    contractForm.partyFirstList.forEach((element) => {
      partyFirstModel.value.push(element)
    })
    contractWeek.value.push(res.d.data.startTime)
    contractWeek.value.push(res.d.data.endTime)
  } else {
    ElMessage.error(res.d.msg)
  }
}

onMounted(() => {
  // 初始进入后加载数据
  getPartyFirstList()
  getPartySecondList()
  getContractList()
})
onActivated(() => {
  getList()
})
</script>
<style lang="scss">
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
.pm-con {
  padding: 0 20px;
}
.order-form {
  .el-form-item {
    .el-select,
    .el-cascader,
    .el-select-v2,
    .el-input-number,
    .el-date-editor,
    .el-input {
      width: 100%;
    }

    .el-input-number .el-input__inner {
      text-align: left;
    }
  }
}
</style>
