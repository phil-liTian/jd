<template>
  <div class="mg_row_content">
    <template v-if="listType === 'affirm' || listType === 'maint'">
      <div class="mg_row_head">维保确认清单</div>
      <div class="mg_row_content">
        <el-form-item label="维保节点" label-width="100px">
          <el-select v-model="maintStatus" placeholder="请选择" clearable>
            <el-option v-for="(item, index) in maintsOptions" :label="item.label" :value="item.id" :key="index" />
          </el-select>
          <el-button type="primary" @click="searchHandle" style="margin-left: 20px">查 询</el-button>
          <el-button @click="resetHandle">重 置</el-button>
        </el-form-item>
      </div>
      <div class="mg_row_content">
        <el-button type="primary" @click="showWeek" v-if="checkPermission('PmsOrderMaintConfirm')">批量维保确认</el-button>
        <el-button type="primary" @click="showBack" v-if="listType !== 'maint' && checkPermission('PmsOrderMaintConfirm')">批量驳回</el-button>
      </div>
      <el-table :data="tableData" style="width: 100%" :row-class-name="tableRowClassName" max-height="600" header-row-class-name="header_row_class_name" @selection-change="handleSelectionChange">
        <el-table-column type="selection" width="55" />
        <el-table-column prop="prodCode" label="编号" min-width="80" />
        <el-table-column prop="prodName" label="产品" min-width="80" />
        <el-table-column prop="prodLable" label="产品类型" min-width="80">
          <template #default="{ row }">
            <span>{{ prodLableOptions[row.prodLable] }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="mallName" label="项目" min-width="140">
          <template #default="{ row }">
            <span>{{ row.mallName ? `[${row.mallId}]${row.mallName}` : '' }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="groupName" label="集团" min-width="140">
          <template #default="{ row }">
            <span>{{ row.groupName ? `[${row.groupId}]${row.groupName}` : '' }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="projectName" label="BI项目组" min-width="140">
          <template #default="{ row }">
            <span>{{ row.projectName ? `[${row.projectId}]${row.projectName}` : '' }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="onLineUserName" label="上线确认人" min-width="140" />
        <el-table-column prop="onlineTime" label="实际上线确认时间" min-width="160" />
        <el-table-column prop="planOnlineTime" label="应上线确认时间" min-width="160" />
        <el-table-column prop="useExpireTime" label="产品当前到期时间" min-width="160" />
        <el-table-column prop="orderPrice" label="本次拆分金额（元）" min-width="160" />
        <el-table-column prop="delayOnline" label="是否延期上线" min-width="140">
          <template #default="{ row }">
            <span>{{ delayOnlineOptions[row.delayOnline] }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="onLineFileList" label="上线确认单" min-width="140">
          <template #default="{ row }">
            <el-button type="text" link v-if="row.onLineFileList && row.onLineFileList.length" @click="downloadFiles(row.onLineFileList)">点击下载</el-button>
          </template>
        </el-table-column>
        <el-table-column prop="maintStatus" label="维保节点" min-width="140">
          <template #default="{ row }">
            <span>{{ maintOptions[row.maintStatus] }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="maintConfirmTime" label="维保确认时间" min-width="160" />
        <el-table-column prop="maintConfirmTime" label="维保确认周期" min-width="140" />
        <el-table-column prop="nextMaintTime" label="续保最晚应签约时间" min-width="160" />
      </el-table>
    </template>
    <template v-if="listType === 'approvechild' || listType === 'maintchild'">
      <div class="mg_row_head">上线确认信息</div>
      <div class="mr_list">
        <div class="mr_item">应上线确认时间：{{ itemMessage.planOnlineTime }}</div>
        <div class="mr_item">实际上线确认时间：{{ itemMessage.onlineTime }}</div>
        <div class="mr_item">上线确认人：{{ itemMessage.onLineUserName ? `[${itemMessage.onLineUserId}]${itemMessage.onLineUserName}` : '' }}</div>
        <div class="mr_item">是否延期上线：{{ { 0: '未延期', 1: '已延期' }[itemMessage.delayOnline] }}</div>
        <div class="mr_item">
          上线确认单：<el-button type="text" link v-if="itemMessage.onLineFileList && itemMessage.onLineFileList.length" @click="downloadFiles(itemMessage.onLineFileList)">点击下载</el-button>
        </div>
      </div>
      <div class="mg_row_head">维保确认</div>
      <el-form label-width="160px">
        <el-form-item label="产品当前到期时间" label-width="160px" size="large">
          <span>
            {{ itemMessage.useExpireTime }}
          </span>
        </el-form-item>
        <el-form-item label="本次拆分金额（元）" label-width="160px" size="large">
          <span>
            {{ itemMessage.orderPrice }}
          </span>
        </el-form-item>
        <el-form-item label="维保确认周期" label-width="160px" size="large" :rules="{ required: true, trigger: 'change', message: '请选择维保确认周期' }">
          <el-date-picker v-model="week.timeRange" type="datetimerange" start-placeholder="开始时间" end-placeholder="结束时间" value-format="YYYY-MM-DD HH:mm:ss" :default-time="defaultTimeRange" />
        </el-form-item>
        <el-form-item label="续保最晚应签约时间" label-width="160px" size="large" :rules="{ required: true, trigger: 'change', message: '请选择续保最晚应签约时间' }">
          <el-date-picker v-model="week.lastTime" type="datetime" placeholder="请选择续保最晚应签约时间" value-format="YYYY-MM-DD HH:mm:ss" />
        </el-form-item>
        <el-form-item label="">
          <el-button type="primary" @click="checkExpireTime" :loading="loadingSubmit" v-if="checkPermission('PmsOrderMaintConfirm')">提交</el-button>
          <el-button plain @click="dialogTableVisible = true" v-if="checkPermission('PmsOrderMaintConfirm')">驳回上线确认</el-button>
          <el-button plain @click="backToList">取消</el-button>
        </el-form-item>
      </el-form>
    </template>
  </div>
  <el-dialog v-model="dialogTableVisible" title="驳回">
    <el-form-item label="驳回原因" label-width="128px" size="large" :rules="{ required: true, trigger: 'change', message: '请输入驳回原因' }">
      <el-input v-model="ruleForm.rejectReason" placeholder="请输入驳回原因" type="textarea" clearable maxlength="150" show-word-limit></el-input>
    </el-form-item>
    <template #footer>
      <span class="dialog-footer">
        <el-button @click="dialogTableVisible = false">取消</el-button>
        <el-button type="primary" @click="approveHandle(3)" :loading="loadingSubmit" v-if="checkPermission('PmsOrderMaintConfirm')"> 提交 </el-button>
      </span>
    </template>
  </el-dialog>
  <el-dialog v-model="week.visible" title="维保确认">
    <el-form-item label="维保确认周期" label-width="160px" size="large" :rules="{ required: true, trigger: 'change', message: '请选择维保确认周期' }">
      <el-date-picker v-model="week.timeRange" type="datetimerange" start-placeholder="开始时间" end-placeholder="结束时间" value-format="YYYY-MM-DD HH:mm:ss" :default-time="defaultTimeRange" />
    </el-form-item>
    <el-form-item label="续保最晚应签约时间" label-width="160px" size="large" :rules="{ required: true, trigger: 'change', message: '请选择续保最晚应签约时间' }">
      <el-date-picker v-model="week.lastTime" type="datetime" placeholder="请选择续保最晚应签约时间" value-format="YYYY-MM-DD HH:mm:ss" />
    </el-form-item>
    <template #footer>
      <span class="dialog-footer">
        <el-button @click="week.visible = false">取消</el-button>
        <el-button type="primary" @click="checkExpireTime" :loading="loadingSubmit" v-if="checkPermission('PmsOrderMaintConfirm')"> 提交 </el-button>
      </span>
    </template>
  </el-dialog>
  <el-dialog v-model="expireVisible" title="提示" center>
    <span>
      当前{{listType === 'approvechild' || listType === 'maintchild' ? '':'存在部分'}}产品新订单开始时间晚于上一笔订单的结束时间，差额周期内产品将过期无法使用，请注意！
    </span>
    <template #footer>
      <span class="dialog-footer">
        <el-button @click="expireVisible = false">取消</el-button>
        <el-button type="primary" @click="submit" :loading="loadingSubmit"> 依旧提交 </el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { reactive, ref, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { useRouter, useRoute } from 'vue-router'
import { GetByOrder, MaintConfirm, OrderItemDetail } from '@/api/applys'
import { downloadFile } from '@/utils/download'

const downloadFiles = (files) => {
  if (files && files.length) {
    files.forEach((f) => {
      const { url, name } = f
      downloadFile(url, name)
    })
  }
}
const expireVisible = ref(false)
const route = useRoute()
const router = useRouter()
const props = defineProps(['formData', 'groupContractProducts', 'listType'])

let loadingSubmit = ref(false)

const prodLableOptions: any = {
  1: '项目产品',
  2: '集团产品',
  3: '数据产品',
}
const delayOnlineOptions: any = {
  0: '未延期',
  1: '已延期',
}
const maintOptions: any = {
  0: '未进入维保节点',
  11: '待维保确认',
  12: '完成维保确认',
  99: '无需维保',
}
const maintsOptions = [
  { id: 0, label: '未进入维保节点' },
  { id: 11, label: '待维保确认' },
  { id: 12, label: '完成维保确认' },
  { id: 99, label: '无需维保' },
]

let maintStatus = ref('')

const defaultTimeRange = ref([new Date(2022, 1, 1, 0, 0, 0), new Date(2023, 2, 1, 23, 59, 59)])

const tableData = reactive([])

const tableRowClassName = ({ rowIndex }) => {
  if (rowIndex % 2 === 1) {
    return 'grey_row'
  }
}

const searchHandle = async () => {
  const o: any = await GetByOrder({ orderId: props.formData.id, pageSize: 9999, pageIndex: 1, maintStatus: maintStatus.value })
  if (o.m === 1 && o.d) {
    const list = o.d?.data?.data || []
    tableData.length = 0
    list.forEach((f: any) => {
      tableData.push(f)
    })
  }
}

const resetHandle = () => {
  maintStatus.value = ''
  searchHandle()
}
const multipleSelection: any = ref([])
const handleSelectionChange = (val: any) => {
  multipleSelection.value = val
}

const showWeek = () => {
  if (!multipleSelection.value.length) {
    ElMessage.error('请选择确认项')
    return
  }
  week.records = multipleSelection.value.map((m) => m.id)
  week.visible = true
}
const showBack = () => {
  if (!multipleSelection.value.length) {
    ElMessage.error('请选择确认项')
    return
  }
  week.records = multipleSelection.value.map((m) => m.id)
  dialogTableVisible.value = true
}
const ruleForm: any = reactive({
  contractReminderTime: '',
  approveStatus: '',
  orderId: props.formData.id,
  orderItemRequestList: [],
  rejectReason: '',
  tempStorage: '',
})

const approveHandle = async (type: number) => {
  const _data = {
    approveStatus: type,
    rejectReason: ruleForm.rejectReason,
    orderItemIdList: week.records,
    orderId: props.formData.id,
    startTime: week.timeRange[0],
    endTime: week.timeRange[1],
    nextMaintTime: week.lastTime,
  }
  loadingSubmit.value = true
  const res: any = await MaintConfirm(_data)
  loadingSubmit.value = false
  if (res.m === 1 && res.d.bizCode === 1) {
    ElMessage.success(res.d.msg)
    dialogTableVisible.value = false
    backToList()
  } else {
    ElMessage.error(res.d.msg)
  }
  expireVisible.value = false
}

let dialogTableVisible = ref(false)

const week: any = reactive({
  visible: false,
  timeRange: [],
  index: '',
  id: '',
  records: [],
  lastTime: '',
})

const setWeek = async () => {
  const _data = {
    approveStatus: 2,
    startTime: week.timeRange[0],
    endTime: week.timeRange[1],
    orderItemIdList: week.records,
    orderId: props.formData.id,
    nextMaintTime: week.lastTime,
  }
  loadingSubmit.value = true
  const res: any = await MaintConfirm(_data)
  loadingSubmit.value = false
  if (res.m === 1 && res.d.bizCode === 1) {
    ElMessage.success(res.d.msg)
    week.visible = false
    backToList()
  } else {
    ElMessage.error(res.d.msg)
  }
  expireVisible.value = false
}

const checkExpireTime = () => {
  let startTime = new Date(week.timeRange[0])
  if (props.listType === 'approvechild' || props.listType === 'maintchild') {
    let exTime = new Date(itemMessage.useExpireTime)
    if (exTime.getTime() > 0 && exTime.getTime() + 5 * 60 * 1000 < startTime.getTime()) {
      expireVisible.value = true
      return
    }
    approveHandle(2)
    return
  }
  multipleSelection.value.forEach((ele) => {
    let expireTime = new Date(ele.useExpireTime)
    if (expireTime.getTime() > 0 && expireTime.getTime() + 5 * 60 * 1000 < startTime.getTime()) {
      expireVisible.value = true
      week.visible = false
    }
  })
  if (!expireVisible.value) {
    setWeek()
  }
}

const submit = () => {
  props.listType === 'approvechild' || props.listType === 'maintchild' ? approveHandle(2) : setWeek()
}

const backToList = () => {
  let path = props.listType == 'affirm' || props.listType == 'maint' ? '/a/pms2/order/manage' : '/a/pms2/product/manage'
  let orderType = props.listType == 'affirm' || props.listType == 'approvechild' ? 1 : 2
  router.push({
    path: path,
    query: {
      orderType: orderType,
    },
  })
}

const itemMessage = reactive({
  planOnlineTime: '',
  onlineTime: '',
  delayOnline: '',
  onLineFileList: [],
  onLineUserName: '',
  onLineUserId: '',
  useExpireTime: '',
  orderPrice: '',
})
const getItemDetail = async () => {
  if (!route.query.itemId) return
  week.records = [route.query.itemId]
  const res: any = await OrderItemDetail({ id: route.query.itemId })
  if (res.m === 1 && res.d.bizCode === 1) {
    Object.assign(itemMessage, res.d.data)
  }
}

onMounted(() => {
  props.groupContractProducts.data.forEach((f, i) => {
    tableData.push(f)
  })
  if (props.listType === 'approvechild' || props.listType === 'maintchild') {
    getItemDetail()
  }
  week.timeRange = [props.formData.contractStart, props.formData.contractEnd]
})
</script>
