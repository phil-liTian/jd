<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <div class="mg-con-box pm-con">
        <div class="mg-search-box">
          <el-form ref="searchDataRef" :model="searchData" label-width="130px" size="large" class="search-form">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="实施节点">
                  <el-select v-model="searchData.putStatus" style="width: 100%" clearable placeholder="请选择">
                    <el-option :value="11" label="待开通确认"></el-option>
                    <el-option :value="12" label="待上线确认"></el-option>
                    <el-option :value="13" label="待终验确认"></el-option>
                    <el-option :value="14" label="完成终验确认"></el-option>
                  </el-select>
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
          <el-button plain size="small" type="primary" v-if="checkPermission('PmsOrderConfirmOpen')" @click="openBatch">批量开通确认</el-button>
          <el-button plain size="small" type="primary" v-if="checkPermission('PmsOrderConfirmOnLine')" @click="onLineBatch">批量上线确认</el-button>
          <el-button plain size="small" type="primary" v-if="checkPermission('PmsOrderDelayOnLine')" @click="delayBatch">批量延期上线</el-button>
          <el-button plain size="small" type="primary" v-if="checkPermission('PmsOrderConfirmCheck')" @click="finalBatch">批量终验确认</el-button>
        </div>

        <div class="mg-result-box">
          <el-table v-if="!table.emptyShow" v-loading="table.listLoading" :data="table.pageData" @selection-change="handleSelectionChange">
            <el-table-column type="selection" width="55"> </el-table-column>
            <el-table-column prop="prodCode" width="200" label="主订单编号" />
            <el-table-column prop="prodName" width="180" label="产品" />
            <el-table-column width="160" label="产品类型">
              <template v-slot="scope">
                <span v-if="scope.row.prodLable === 1">项目层产品</span>
                <span v-else-if="scope.row.prodLable === 2">集团层产品</span>
                <span v-else-if="scope.row.prodLable === 3">BI项目组产品</span>
              </template>
            </el-table-column>
            <el-table-column prop="malls" width="160" label="项目" />
            <el-table-column prop="groups" width="160" label="集团" />
            <el-table-column prop="projects" width="160" label="BI项目组" />
            <el-table-column width="160" label="实施节点">
              <template v-slot="scope">
                <span v-if="scope.row.putStatus === 0">未进入实施节点</span>
                <span v-else-if="scope.row.putStatus === 11" type="warning">待开通确认</span>
                <span v-else-if="scope.row.putStatus === 12" type="warning">待上线确认</span>
                <span v-else-if="scope.row.putStatus === 13" type="warning">待终验确认</span>
                <span v-else-if="scope.row.putStatus === 14" type="success">完成终验确认</span>
                <span v-else-if="scope.row.putStatus === 99" type="success">无需实施</span>
              </template>
            </el-table-column>
            <el-table-column prop="openTime" width="160" label="开通确认时间" />
            <el-table-column prop="planOnlineTime" width="160" label="应上线确认时间" />
            <el-table-column prop="onlineTime" width="160" label="实际上线确认时间" />
            <el-table-column prop="planFinalTime" width="160" label="计划终验确认时间" />
            <el-table-column prop="finalTime" width="160" label="实际终验确认时间" />
            <el-table-column width="160" label="是否上线驳回">
              <template v-slot="scope">
                <span v-if="scope.row.rejectOnline === 0">否</span>
                <span v-else-if="scope.row.rejectOnline === 1">是</span>
              </template>
            </el-table-column>
            <el-table-column prop="rejectOnlineRemark" width="160" label="上线驳回原因"></el-table-column>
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
    <el-dialog title="开通确认" v-model="openModel" width="30%" @close="cancelOpenData">
      <el-form ref="openDateRef" :model="openData" :rules="openDataRules" label-width="170px" hide-required-asterisk>
        <el-form-item label="开通确认时间" prop="openTime">
          <el-date-picker
            v-model="openData.openTime"
            @change="onModelDatePick"
            style="width: 100%"
            type="datetime"
            placeholder="选择开通确认时间"
            value-format="YYYY-MM-DD HH:mm:ss"
          ></el-date-picker>
        </el-form-item>
        <el-form-item label="应上线确认时间" prop="onLineTime"> {{ openData.onLineTime }} </el-form-item>
        <el-form-item label="首签项目经理" prop="firstProjectManagerId">
          <el-select-v2 v-model="openData.firstProjectManagerId" :options="cmsUserList" clearable filterable placeholder="请选择" style="width: 80%" />
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="cancelOpenData">取消</el-button>
          <el-button type="primary" @click="saveOpenData(openDateRef)">确定</el-button>
        </span>
      </template>
    </el-dialog>
    <el-dialog title="上线确认" v-model="onLineModel" width="30%" @close="cancelOnLineData">
      <el-form ref="onLineDateRef" v-if="onLineModel" :model="onLineData" :rules="onLineDataRules" label-width="170px" hide-required-asterisk>
        <el-form-item label="实际上线确认时间" prop="onLineTime">
          <el-date-picker
            v-model="onLineData.onLineTime"
            style="width: 100%"
            type="datetime"
            placeholder="选择实际上线确认时间"
            value-format="YYYY-MM-DD HH:mm:ss"
          ></el-date-picker>
        </el-form-item>
        <el-form-item prop="fileList" label="上传确认单">
          <el-upload
            ref="onLineRef"
            class="upload-demo"
            action="#"
            multiple="false"
            :before-upload="hanldeBeforeFiles"
            :on-remove="($event) => onRemoveFiles($event, 1)"
            :http-request="($event) => handleSuccessFiles($event, 1)"
            :limit="1"
          >
            <el-button :icon="Upload" size="default">上传文件</el-button>
            <template #tip>
              <div class="uploadtips">仅支持上传{{ uploadContractFileLimit.types }}文件，且不可超过{{ uploadContractFileLimit.size }}MB</div>
            </template>
          </el-upload>
        </el-form-item>
        <el-form-item label="计划终验确认时间" prop="planFinalTime">
          <el-date-picker
            v-model="onLineData.planFinalTime"
            style="width: 100%"
            type="datetime"
            placeholder="选择计划终验确认时间"
            value-format="YYYY-MM-DD HH:mm:ss"
          ></el-date-picker>
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="cancelOnLineData">取消</el-button>
          <el-button type="primary" @click="saveOnLineData(onLineDateRef)">确定</el-button>
        </span>
      </template>
    </el-dialog>
    <el-dialog title="终验确认" v-model="finalModel" width="30%" @close="cancelFinalData">
      <el-form ref="finalDateRef" v-if="finalModel" :model="finalData" :rules="finalDataRules" label-width="170px" hide-required-asterisk>
        <el-form-item label="实际终验确认时间" prop="finalTime">
          <el-date-picker
            v-model="finalData.finalTime"
            style="width: 100%"
            type="datetime"
            placeholder="选择实际终验确认时间"
            value-format="YYYY-MM-DD HH:mm:ss"
          ></el-date-picker>
        </el-form-item>
        <el-form-item prop="fileList" label="上传终验确认单">
          <el-upload
            ref="finalRef"
            class="upload-demo"
            action="#"
            multiple="false"
            :before-upload="hanldeBeforeFiles"
            :on-remove="($event) => onRemoveFiles($event, 2)"
            :http-request="($event) => handleSuccessFiles($event, 2)"
            :limit="1"
          >
            <el-button :icon="Upload" size="default">上传文件</el-button>
            <template #tip>
              <div class="uploadtips">仅支持上传{{ uploadContractFileLimit.types }}文件，且不可超过{{ uploadContractFileLimit.size }}MB</div>
            </template>
          </el-upload>
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="cancelFinalData">取消</el-button>
          <el-button type="primary" @click="saveFianlData(finalDateRef)">确定</el-button>
        </span>
      </template>
    </el-dialog>
    <el-dialog title="延期上线" v-model="delayModel" width="30%" @close="cancelDelayData">
      <el-form ref="delayDateRef" :model="delayData" :rules="delayDataRules" label-width="170px" hide-required-asterisk>
        <el-form-item label="延期上线说明" prop="delayRemark">
          <el-input v-model="delayData.delayRemark" :rows="3" type="textarea" placeholder="请输入延期上线说明" />
        </el-form-item>
        <el-form-item label="调整应上线确认时间" prop="adPlanOnlineTime">
          <el-date-picker
            v-model="delayData.adPlanOnlineTime"
            style="width: 100%"
            type="datetime"
            placeholder="选择开通确认时间"
            value-format="YYYY-MM-DD HH:mm:ss"
          ></el-date-picker>
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="cancelDelayData">取消</el-button>
          <el-button type="primary" @click="saveDelayData(delayDateRef)">确定</el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script lang="ts" setup>
import Pagination from '@/components/Pagination/index.vue'
import EmptyArea from '@/components/MP/empty.vue'
import { getByOrder, orderConfirmCheck, orderConfirmOnLine, orderConfirmOpen, orderDelayOnLine } from '@/api/order/index'
import { getCmsUserList } from '@/api/service/index'
import { onMounted, ref, reactive } from 'vue'
import { Upload } from '@element-plus/icons-vue'
import { uploadFile } from '@/utils/index'
import { ElMessage } from 'element-plus'
import type { ElForm } from 'element-plus'
import { useRoute } from 'vue-router'

type FormInstance = InstanceType<typeof ElForm>
type FormRules = InstanceType<typeof ElForm>
const router = useRoute()
const onLineRef = ref()
const finalRef = ref()
let cmsUserList = reactive<Array<{ value: string; label: string }>>([])

let multipleSelection = reactive<Array<any>>([])
const uploadContractFileLimit = {
  types: 'docx/pdf/jpg/png/bmp/jpeg/zip/rar',
  size: 100,
}
let openModel = ref(false)
let onLineModel = ref(false)
let finalModel = ref(false)
let delayModel = ref(false)
let openData = reactive({
  orderItemIdList: [],
  openTime: '',
  onLineTime: '',
  firstProjectManagerId: '',
  isLoading: false,
})
let onLineData = reactive({
  orderItemIdList: [],
  onLineTime: '',
  planFinalTime: '',
  fileList: [],
  isLoading: false,
})
let finalData = reactive({
  orderItemIdList: [],
  finalTime: '',
  fileList: [],
  isLoading: false,
})
let delayData = reactive({
  orderItemIdList: [],
  delayRemark: '',
  finalTime: '',
  adPlanOnlineTime: '',
  isLoading: false,
})
const openDateRef = ref<FormInstance>()
const onLineDateRef = ref<FormInstance>()
const finalDateRef = ref<FormInstance>()
const delayDateRef = ref<FormInstance>()
const openDataRules = reactive<FormRules>({
  openTime: [{ required: true, message: '选择开通确认时间', trigger: 'blur' }],
  firstProjectManagerId: [{ required: true, message: '选择首签项目经理', trigger: 'blur' }],
})
const onLineDataRules = reactive<FormRules>({
  onLineTime: [{ required: true, message: '选择实际上线确认时间', trigger: 'blur' }],
  planFinalTime: [{ required: true, message: '选择计划终验确认时间', trigger: 'blur' }],
  fileList: [{ required: true, message: '上传确认单', trigger: 'blur' }],
})
const finalDataRules = reactive<FormRules>({
  finalTime: [{ required: true, message: '选择实际终验确认时间', trigger: 'blur' }],
  fileList: [{ required: true, message: '上传终验确认单', trigger: 'blur' }],
})
const delayDataRules = reactive<FormRules>({
  delayRemark: [{ required: true, message: '请输入延期上线说明', trigger: 'blur' }],
  adPlanOnlineTime: [{ required: true, message: '选择调整应上线确认时间', trigger: 'blur' }],
})

const onModelDatePick = (date: string) => {
  openData.onLineTime = date ? addMonth(date) : ''
}

const cancelOpenData = () => {
  openData.openTime = ''
  openData.onLineTime = ''
  openData.firstProjectManagerId = ''
  openData.isLoading = false
  openModel.value = false
}

const cancelOnLineData = () => {
  onLineData.fileList = []
  onLineData.onLineTime = ''
  onLineData.planFinalTime = ''
  onLineData.isLoading = false
  onLineModel.value = false
}

const cancelFinalData = () => {
  finalData.fileList = []
  finalData.finalTime = ''
  finalData.isLoading = false
  finalModel.value = false
}

const cancelDelayData = () => {
  delayData.adPlanOnlineTime = ''
  delayData.delayRemark = ''
  delayData.finalTime = ''
  delayData.isLoading = false
  delayModel.value = false
}

const addMonth = (date: string) => {
  let time = new Date(date.replace(/-/g, '/'))
  let y = time.getFullYear()
  let m = time.getMonth()
  let nextY = m + 3 > 11 ? y + 1 : y
  let nextM = m + 3 > 11 ? m - 9 : m + 3
  let daysInNextMonth = daysInMonth(nextY, nextM)
  let d = time.getDate()
  let nextD = d > daysInNextMonth ? daysInNextMonth : d
  let nextMStr = nextM < 9 ? `0${nextM + 1}` : nextM + 1
  let nextHour = time.getHours() < 10 ? `0${time.getHours()}` : time.getHours()
  let nextMin = time.getMinutes() < 10 ? `0${time.getMinutes()}` : time.getMinutes()
  let nextSec = time.getSeconds() < 10 ? `0${time.getSeconds()}` : time.getSeconds()
  return `${nextY}-${nextMStr}-${nextD} ${nextHour}:${nextMin}:${nextSec}`
}

const daysInMonth = (year: number, month: number) => {
  if (month == 1) {
    if (year % 4 == 0 && year % 100 != 0) return 29
    else return 28
  } else if ((month <= 6 && month % 2 == 0) || (month == 6 && month % 2 == 1)) return 31
  else return 30
}

let saveOpenData = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate((valid: boolean, fields: any) => {
    if (valid) {
      orderOpen()
    } else {
      console.log('error submit!', fields)
    }
  })
}

let saveOnLineData = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate((valid: boolean, fields: any) => {
    if (valid) {
      orderOnLine()
    } else {
      console.log('error submit!', fields)
    }
  })
}

let saveFianlData = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate((valid: boolean, fields: any) => {
    if (valid) {
      orderCheck()
    } else {
      console.log('error submit!', fields)
    }
  })
}

let saveDelayData = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate((valid: boolean, fields: any) => {
    if (valid) {
      orderDelay()
    } else {
      console.log('error submit!', fields)
    }
  })
}

// 获取经理下拉列表
const getCmsList = async () => {
  const res: any = await getCmsUserList({})
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    result.forEach((item) => {
      cmsUserList.push({
        value: item.id + '',
        label: `[${item.name}]${item.realName?.length <= 0 ? (item.nickName?.length <= 0 ? '' : item.nickName) : item.realName}`,
      })
    })
  }
}

// 开通确认
const orderOpen = async () => {
  if (openData.isLoading) {
    return
  }
  openData.isLoading = true
  const res: any = await orderConfirmOpen({
    openTime: openData.openTime,
    firstProjectManagerId: openData.firstProjectManagerId,
    orderItemIdList: openData.orderItemIdList,
    orderId: router.query.id,
  })
  if (res.d.bizCode === 1) {
    ElMessage('提交成功')
    getList()
    cancelOpenData()
  } else {
    ElMessage.error(res.d.msg)
  }
}

// 上线确认
const orderOnLine = async () => {
  if (onLineData.isLoading) {
    return
  }
  onLineData.isLoading = true
  const res: any = await orderConfirmOnLine({
    orderId: router.query.id,
    orderItemIdList: onLineData.orderItemIdList,
    fileList: onLineData.fileList,
    onlineTime: onLineData.onLineTime,
    planFinalTime: onLineData.planFinalTime,
  })
  if (res.d.bizCode === 1) {
    ElMessage('提交成功')
    getList()
    cancelOnLineData()
  } else {
    onLineData.isLoading = false
    ElMessage.error(res.d.msg)
  }
}

// 终验确认
const orderCheck = async () => {
  if (finalData.isLoading) {
    return
  }
  finalData.isLoading = true
  const res: any = await orderConfirmCheck({
    orderItemIdList: finalData.orderItemIdList,
    fileList: finalData.fileList,
    finalTime: finalData.finalTime,
    orderId: router.query.id,
  })
  if (res.d.bizCode === 1) {
    ElMessage('提交成功')
    getList()
    cancelFinalData()
  } else {
    finalData.isLoading = false
    ElMessage.error(res.d.msg)
  }
}

// 延期上线
const orderDelay = async () => {
  if (delayData.isLoading) {
    return
  }
  delayData.isLoading = true
  const res: any = await orderDelayOnLine({
    orderItemIdList: delayData.orderItemIdList,
    delayRemark: delayData.delayRemark,
    planOnlineTime: delayData.adPlanOnlineTime,
    orderId: router.query.id,
  })
  if (res.d.bizCode === 1) {
    ElMessage('提交成功')
    getList()
    cancelDelayData()
  } else {
    ElMessage.error(res.d.msg)
  }
}

const hanldeBeforeFiles = (file: { size: number; name: string }) => {
  const { size, name } = file
  if (size > uploadContractFileLimit.size * 1024 * 1024) {
    ElMessage.error(`上传文件的大小不能超过${uploadContractFileLimit.size}MB!`)
    return false
  }
  const names = name.split('.')
  const type = names[names.length - 1]
  if (!uploadContractFileLimit.types.split('/').includes(type)) {
    ElMessage.error(`请上传${uploadContractFileLimit.types}格式!`)
    return false
  }
}

const onRemoveFiles = (file, type: number) => {
  switch (type) {
    case 1:
      onLineData.fileList = []
      break
    case 2:
      finalData.fileList = []
      break
  }
}

const handleSuccessFiles = async (options: any, type: number) => {
  const res = await uploadFile(options)
  if (res.code === 1) {
    const { fileName, fullPath, fileType } = res
    let fileList = [
      {
        name: `${fileName}.${fileType}`,
        url: fullPath,
      },
    ]
    type === 1 ? (onLineData.fileList = fileList) : (finalData.fileList = fileList)
    return
  }
  type === 1 ? onLineRef.value.clearFiles() : finalRef.value.clearFiles()
  ElMessage.error('上传失败请重新上传')
}

const searchData = reactive({
  putStatus: '',
})

let table = reactive({
  pageIndex: 1,
  pageSize: 10,
  total: 0,
  pageData: [],
  listLoading: false,
  emptyShow: false,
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

const resetSearchData = () => {
  Object.assign(searchData, {
    orderNo: '',
  })
  searchFuc()
}

const handleSelectionChange = (val: any[]) => {
  multipleSelection = val
  openData.orderItemIdList = []
  delayData.orderItemIdList = []
  onLineData.orderItemIdList = []
  finalData.orderItemIdList = []
  val.forEach((ele) => {
    openData.orderItemIdList.push(ele.id)
    delayData.orderItemIdList.push(ele.id)
    onLineData.orderItemIdList.push(ele.id)
    finalData.orderItemIdList.push(ele.id)
  })
}

const openBatch = () => {
  if (openData.orderItemIdList.length == 0) {
    ElMessage.error('请选择至少一个订单')
    return
  }
  openModel.value = true
}

const finalBatch = () => {
  if (finalData.orderItemIdList.length == 0) {
    ElMessage.error('请选择至少一个订单')
    return
  }
  finalModel.value = true
}

const onLineBatch = () => {
  if (onLineData.orderItemIdList.length == 0) {
    ElMessage.error('请选择至少一个订单')
    return
  }
  onLineModel.value = true
}

const delayBatch = () => {
  if (delayData.orderItemIdList.length == 0) {
    ElMessage.error('请选择至少一个订单')
    return
  }
  delayModel.value = true
}

//查询主订单列表
const getList = async () => {
  table.emptyShow = false
  table.listLoading = true
  var req = {
    ...searchData,
    ...{ pageSize: table.pageSize, pageIndex: table.pageIndex, orderId: router.query.id, approveStatus: 2 },
  }
  var res: any = await getByOrder(req)
  table.listLoading = false
  if (res.m == 1 && res.d.bizCode == 1) {
    var orderList = res.d.data.data
    for (let index = 0; index < orderList.length; index++) {
      const element = orderList[index]
      element.malls = element.mallId && element.mallName ? `[${element.mallId}]${element.mallName}` : ''
      element.groups = element.groupId && element.groupName ? `[${element.groupId}]${element.groupName}` : ''
      element.projects = element.projectId && element.projectName ? `[${element.projectId}]${element.projectName}` : ''
    }
    table.pageData = orderList
    table.total = res.d.data.totalCount
  }
  table.emptyShow = !table.pageData.length
}
onMounted(() => {
  // 初始进入后加载数据
  getCmsList()
  getList()
})
</script>
<style lang="scss" scoped>
.dialoginner{
  padding:20px;
}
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
.uploadtips {
  font-size: 13px;
  color: #909399;
}
.pm-con {
  padding: 0 20px;
}
</style>
