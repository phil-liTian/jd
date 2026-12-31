<template>

  <!-- 顶部操作栏 -->
  <div class="mb20">
    <el-button type="primary" :icon="Setting" @click="handleWorkShopConfig">车间配置</el-button>
    <el-button type="primary" :icon="Plus" @click="handleAdd">新增产线</el-button>
    <el-button :icon="Refresh" @click="handleRefresh">刷新</el-button>
  </div>

  <!-- 数据表格 -->
  <el-table v-loading="loading" :data="tableData" border style="width: 100%">
    <el-table-column prop="Name" label="产线名称" align="center" />
    <el-table-column prop="WorkShopType" label="车间" align="center">
      <template #default="{ row }">
        {{ getWorkShopTypeName(row.WorkShopType) }}
      </template>
    </el-table-column>
    <el-table-column prop="No" label="本地打印中心编号" align="center" />
    <el-table-column prop="AreaNo" label="区域编号" align="center" />
    <el-table-column prop="Status" label="产线状态" align="center">
      <template #default="{ row }">
        <el-tag :type="row.Status === 1 ? 'success' : 'danger'">
          {{ row.Status === 1 ? '启用' : '禁用' }}
        </el-tag>
      </template>
    </el-table-column>
    <el-table-column prop="UpdateTime" label="最后操作时间" align="center" width="180">
      <template #default="{ row }">
        {{ dayjs(row.UpdateTime).format('YYYY-MM-DD HH:mm:ss') }}
      </template>
    </el-table-column>
    <el-table-column prop="Updator" label="操作人" align="center" width="120">
      <template #default="{ row }">
        {{ row.Updator || '初始' }}
      </template>
    </el-table-column>
    <el-table-column label="操作" align="center" width="280" fixed="right">
      <template #default="{ row }">
        <el-space wrap style="margin:12px 0;">
          <el-button v-if="checkPermission('JiuLineConfig')" plain size="small" :icon="Edit" @click="handleEdit(row)">
            编辑
          </el-button>
          <el-button icon="VideoPause" v-if="checkPermission('JiuLineConfig')" plain size="small"
            @click="handleChangeStatus(row)">
            {{ row.Status === 1 ? '禁用' : '启用' }}
          </el-button>
          <el-button icon="Setting" v-if="checkPermission('JiuLineConfig')" plain size="small"
            @click="handlePrinterConfig(row.ID)">
            打印机配置
          </el-button>
        </el-space>
      </template>
    </el-table-column>
  </el-table>

  <!-- 分页 -->
  <el-pagination v-model:current-page="pagination.pageIndex" v-model:page-size="pagination.pageSize"
    :total="pagination.total" :page-sizes="[10, 20, 50, 100]" layout="total, sizes, prev, pager, next, jumper"
    @size-change="handleSizeChange" @current-change="handleCurrentChange" class="mt20" />

  <!-- 产线配置对话框 -->
  <el-dialog v-model="lineConfigVisible" :title="lineConfigForm.id ? '编辑产线' : '新增产线'" width="600px">
    <el-form ref="lineConfigFormRef" :model="lineConfigForm" :rules="lineConfigRules" label-width="140px">
      <el-form-item label="选择车间" prop="workShopType">
        <el-select v-model="lineConfigForm.workShopType" placeholder="请选择车间" style="width: 100%" filterable>
          <el-option label="吉首" value="1001" />
          <el-option label="吉首2" value="1010" />
        </el-select>
      </el-form-item>
      <el-form-item label="产线名称" prop="name">
        <el-input v-model="lineConfigForm.name" placeholder="请输入产线名称" maxlength="50" show-word-limit />
      </el-form-item>
      <el-form-item label="本地打印中心编号" prop="no">
        <el-input v-model="lineConfigForm.no" placeholder="请输入本地打印中心编号" maxlength="50" />
      </el-form-item>
      <el-form-item label="区域编号" prop="areaNo">
        <el-input v-model="lineConfigForm.areaNo" placeholder="请输入区域编号" maxlength="50" />
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button @click="lineConfigVisible = false">取消</el-button>
      <el-button type="primary" @click="handleSaveLineConfig">确认</el-button>
    </template>
  </el-dialog>

  <!-- 车间配置对话框 -->
  <el-dialog v-model="workShopConfigVisible" title="车间配置" width="600px">
    <el-form ref="workShopConfigFormRef" :model="workShopConfigForm" label-width="140px">
      <el-form-item label="选择车间">
        <el-select v-model="workShopConfigForm.workShopType" placeholder="请选择车间" style="width: 100%" filterable
          @change="handleWorkShopTypeChange">
          <el-option label="吉首" value="1001" />
          <el-option label="吉首2" value="1010" />
        </el-select>
      </el-form-item>
      <el-form-item label="物流标识">
        <el-select v-model="workShopConfigForm.logisticyType" placeholder="请选择物流标识" style="width: 100%" filterable>
          <el-option label="顺丰吉首" value="1001" />
          <el-option label="顺丰长沙" value="1010" />
        </el-select>
      </el-form-item>
      <el-form-item label="是否打印活动码">
        <el-switch v-model="workShopConfigForm.printAct" />
      </el-form-item>
      <el-form-item label="活动链接">
        <el-input v-model="workShopConfigForm.actLink" placeholder="请输入三五好友活动链接" maxlength="200" />
      </el-form-item>
      <el-form-item label="寄方联系人">
        <el-input v-model="workShopConfigForm.sender" placeholder="请输入寄方联系人" maxlength="50" />
      </el-form-item>
      <el-form-item label="寄方电话">
        <el-input v-model="workShopConfigForm.senderMobile" placeholder="请输入寄方电话" maxlength="20" />
      </el-form-item>
      <el-form-item label="寄方详细地址">
        <el-input v-model="workShopConfigForm.sendAddress" placeholder="请输入寄方详细地址" maxlength="200" />
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button @click="workShopConfigVisible = false">取消</el-button>
      <el-button type="primary" @click="handleSaveWorkShopConfig">确认</el-button>
    </template>
  </el-dialog>

  <!-- 产线状态更改确认对话框 -->
  <el-dialog v-model="statusChangeVisible" title="产线状态更改" width="400px">
    <div class="text-center">
      <p>{{ statusChangeTitle }}</p>
    </div>
    <template #footer>
      <el-button @click="statusChangeVisible = false">取消</el-button>
      <el-button type="primary" @click="handleConfirmStatusChange">确认</el-button>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Setting, Refresh, Plus, Edit } from '@element-plus/icons-vue'
import store from '@/store'
import dayjs from 'dayjs'
import {
  LineConfigListViewAPI,
  LineConfigChangeStatusAPI,
  LineConfigSavePrintProgramAPI,
  LineConfigSaveWorkShopConfigAPI,
  LineConfigGetWorkShopConfigAPI
} from './api'
import type { LineConfigItem, LineConfigForm, WorkShopConfigForm, LineConfigListParams } from './etypes'

defineOptions({
  name: 'LineConfigIndex'
})

const loading = ref(false)
const tableData = ref<LineConfigItem[]>([])
const pagination = reactive({
  pageIndex: 1,
  pageSize: 10,
  total: 0
})

// 产线配置对话框
const lineConfigVisible = ref(false)
const lineConfigFormRef = ref()
const lineConfigForm = reactive<LineConfigForm>({
  id: '',
  name: '',
  no: '',
  areaNo: '',
  workShopType: '1001'
})
const lineConfigRules = {
  workShopType: [{ required: true, message: '请选择车间', trigger: 'change' }],
  name: [{ required: true, message: '请输入产线名称', trigger: 'blur' }],
  no: [{ required: true, message: '请输入本地打印中心编号', trigger: 'blur' }],
  areaNo: [{ required: true, message: '请输入区域编号', trigger: 'blur' }]
}

// 车间配置对话框
const workShopConfigVisible = ref(false)
const workShopConfigFormRef = ref()
const workShopConfigForm = reactive<WorkShopConfigForm>({
  logisticyType: '1001',
  printAct: false,
  actLink: '',
  workShopType: '1001',
  sender: '',
  senderMobile: '',
  sendAddress: ''
})

// 状态更改确认对话框
const statusChangeVisible = ref(false)
const statusChangeTitle = ref('')
const statusChangeData = reactive({
  lineId: 0,
  lineStatus: 0,
  changeStatus: 0
})

// 获取车间类型名称
const getWorkShopTypeName = (workShopType: number | string) => {
  const map: Record<string, string> = {
    '1001': '吉首',
    '1010': '吉首2'
  }
  return map[String(workShopType)] || workShopType
}

// 获取列表
const getList = async () => {
  loading.value = true
  try {
    const params: LineConfigListParams = {
      MallID: store.getters.mallId,
      PageIndex: pagination.pageIndex,
      PageSize: pagination.pageSize
    }
    const res: any = await LineConfigListViewAPI(params)
    if (res.Code === 1) {
      tableData.value = res.Data || []
      pagination.total = res.Total || 0
    } else {
      ElMessage.error(res.Message || '获取列表失败')
    }
  } catch (error: any) {
    ElMessage.error(error?.message || '获取列表失败')
  } finally {
    loading.value = false
  }
}

// 刷新
const handleRefresh = () => {
  pagination.pageIndex = 1
  getList()
}

// 新增产线
const handleAdd = () => {
  Object.assign(lineConfigForm, {
    id: '',
    name: '',
    no: '',
    areaNo: '',
    workShopType: '1001'
  })
  lineConfigVisible.value = true
}

// 编辑产线
const handleEdit = (row: LineConfigItem) => {
  Object.assign(lineConfigForm, {
    id: String(row.ID),
    name: row.Name,
    no: row.No,
    areaNo: row.AreaNo,
    workShopType: String(row.WorkShopType)
  })
  lineConfigVisible.value = true
}

// 保存产线配置
const handleSaveLineConfig = async () => {
  const valid = await lineConfigFormRef.value?.validate().catch(() => false)
  if (!valid) return

  try {
    const res: any = await LineConfigSavePrintProgramAPI({
      mallId: store.getters.mallId,
      id: lineConfigForm.id,
      name: lineConfigForm.name,
      no: lineConfigForm.no,
      areaNo: lineConfigForm.areaNo,
      workShopType: lineConfigForm.workShopType
    })
    if (res.Code === 1) {
      ElMessage.success('保存成功')
      lineConfigVisible.value = false
      getList()
    } else {
      ElMessage.error(res.Message || '保存失败')
    }
  } catch (error: any) {
    ElMessage.error(error?.message || '保存失败')
  }
}

// 车间配置
const handleWorkShopConfig = async () => {
  workShopConfigForm.workShopType = '1001'
  await getWorkShopConfig()
  workShopConfigVisible.value = true
}

// 获取车间配置
const getWorkShopConfig = async () => {
  try {
    const res: any = await LineConfigGetWorkShopConfigAPI({
      MallID: store.getters.mallId,
      WorkShopType: workShopConfigForm.workShopType
    })
    if (res.Code === 1 && res.Data) {
      Object.assign(workShopConfigForm, {
        logisticyType: res.Data.LogisticyType || '1001',
        printAct: res.Data.PrintAct || false,
        actLink: res.Data.ActLink || '',
        sender: res.Data.Sender || '',
        senderMobile: res.Data.SenderMobile || '',
        sendAddress: res.Data.SendAddress || ''
      })
    }
  } catch (error: any) {
    ElMessage.error(error?.message || '获取配置失败')
  }
}

// 车间类型改变
const handleWorkShopTypeChange = () => {
  getWorkShopConfig()
}

// 保存车间配置
const handleSaveWorkShopConfig = async () => {
  try {
    const res: any = await LineConfigSaveWorkShopConfigAPI({
      mallId: store.getters.mallId,
      logisticyType: workShopConfigForm.logisticyType,
      printAct: workShopConfigForm.printAct,
      actLink: workShopConfigForm.actLink,
      workShopType: workShopConfigForm.workShopType,
      sender: workShopConfigForm.sender,
      senderMobile: workShopConfigForm.senderMobile,
      sendAddress: workShopConfigForm.sendAddress
    })
    if (res.Code === 1) {
      ElMessage.success('保存成功')
      workShopConfigVisible.value = false
    } else {
      ElMessage.error(res.Message || '保存失败')
    }
  } catch (error: any) {
    ElMessage.error(error?.message || '保存失败')
  }
}

// 变更状态
const handleChangeStatus = (row: LineConfigItem) => {
  const newStatus = row.Status === 1 ? 0 : 1
  const statusText = newStatus === 1 ? '启用' : '禁用'
  statusChangeTitle.value = `确定将[${row.Name}]更改为${statusText}状态吗？`
  statusChangeData.lineId = row.ID
  statusChangeData.lineStatus = row.Status
  statusChangeData.changeStatus = newStatus
  statusChangeVisible.value = true
}

// 确认状态更改
const handleConfirmStatusChange = async () => {
  try {
    const res: any = await LineConfigChangeStatusAPI({
      MallID: store.getters.mallId,
      LineID: statusChangeData.lineId,
      LineStatus: statusChangeData.lineStatus,
      ChangeStatus: statusChangeData.changeStatus
    })
    if (res.Code === 1) {
      ElMessage.success('状态更改成功')
      statusChangeVisible.value = false
      getList()
    } else {
      ElMessage.error(res.Message || '状态更改失败')
    }
  } catch (error: any) {
    ElMessage.error(error?.message || '状态更改失败')
  }
}

// 打印机配置
const handlePrinterConfig = (lineId: number) => {
  const url = `/LineConfig/Printer?mallId=${store.getters.mallId}&printProgramID=${lineId}`
  window.open(url, '_blank')
}

// 分页改变
const handleSizeChange = (size: number) => {
  pagination.pageSize = size
  pagination.pageIndex = 1
  getList()
}

const handleCurrentChange = (page: number) => {
  pagination.pageIndex = page
  getList()
}

onMounted(() => {
  getList()
})
</script>

<style scoped>
.text-center {
  text-align: center;
  font-size: 16px;
  padding: 20px 0;
}

.mb20 {
  margin-bottom: 20px;
}

.mt20 {
  margin-top: 20px;
}
</style>
