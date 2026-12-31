<template>
  <el-card style="margin: 0 12px">
    <h3>结算单列表</h3>
    <el-divider />
    <!-- 搜索表单 -->
    <el-form ref="formRef" :model="formData" label-width="120px" class="mb-4">
      <el-row :gutter="20">
        <el-col :span="6">
          <el-form-item label="结算单名称" prop="settlementName">
            <el-input v-model="formData.settlementName" placeholder="请输入结算单名称" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="10">
          <el-form-item label="创建时间" prop="createTime">
            <el-date-picker v-model="formData.createTime" type="daterange" range-separator="至" start-placeholder="开始日期" end-placeholder="结束日期" format="YYYY-MM-DD" value-format="YYYY-MM-DD" style="width: 100%" clearable />
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item>
        <el-button round plain type="primary" icon="Search" @click="handleSearch">查询</el-button>
        <el-button round plain icon="RefreshLeft" type="primary" @click="handleReset">重置</el-button>
      </el-form-item>
      <el-divider></el-divider>
      <el-form-item label-width="0">
        <el-button plain type="primary" icon="Plus" @click="handleAdd">新增</el-button>
      </el-form-item>
    </el-form>

    <!-- 表格区域 -->
    <el-table v-loading="loading" :data="tableData" style="width: 100%" stripe>
      <el-table-column prop="settlementName" label="结算单名称" min-width="150" />
      <el-table-column prop="status" label="状态" width="100">
        <template #default="{ row }">
          <el-tag :type="getStatusType(row.status)">{{ getStatusText(row.status) }}</el-tag>
        </template>
      </el-table-column>
      <el-table-column prop="createTime" label="创建时间" width="180" />
      <el-table-column prop="updateTime" label="更新时间" width="180" />
      <el-table-column prop="creator" label="创建人" width="120" />
      <el-table-column label="操作" width="300" fixed="right">
        <template #default="{ row }">
          <!-- 查看 -->
          <el-button link icon="View" :type="row.status !== 0 ? 'primary' : 'info'"  @click="handleView(row)">查看</el-button>
          <!-- 编辑 -->
          <el-button link icon="Edit" :type="row.status === 0 ? 'primary' : 'info'" @click="handleEdit(row)">编辑</el-button>
          <!-- 推送 -->
          <el-button :type="row.status === 0 ? 'primary' : 'info'" link icon="Promotion" @click="handlePush(row)" v-if="row.status === 0">推送</el-button>
          <el-button link icon="RefreshLeft" :type="row.status !== 0 ? 'primary' : 'info'" @click="handleCancel(row)" v-if="row.status !== 0">撤销</el-button>
          <!-- 撤销 -->
        </template>
      </el-table-column>
    </el-table>

    <!-- 分页 -->
    <el-pagination
      v-model:current-page="pagination.page"
      v-model:page-size="pagination.pageSize"
      :page-sizes="[10, 20, 50, 100]"
      :total="pagination.total"
      layout="total, sizes, prev, pager, next, jumper"
      @size-change="handleSizeChange"
      @current-change="handleCurrentChange"
      style="margin-top: 20px; justify-content: flex-end"
    />

    <!-- 新增/编辑弹窗 -->
    <el-dialog v-model="formDialogVisible" :title="isEdit ? '编辑结算单' : '新增结算单'" width="700px" :close-on-click-modal="false">
      <el-form ref="dialogFormRef" :model="formModel" :rules="formRules" label-width="180px">
        <el-form-item label="结算单名称" prop="settlementName">
          <el-input v-model="formModel.settlementName" placeholder="请输入结算单名称" />
        </el-form-item>
        <el-form-item label="券核销时间范围" prop="couponTimeRange">
          <el-date-picker v-model="formModel.couponTimeRange" type="daterange" range-separator="至" start-placeholder="开始日期" end-placeholder="结束日期" format="YYYY-MM-DD" value-format="YYYY-MM-DD" style="width: 100%" />
        </el-form-item>
        <el-form-item label="结算单确认截止时间" prop="confirmDeadline">
          <el-date-picker v-model="formModel.confirmDeadline" type="date" placeholder="请选择确认截止时间" format="YYYY-MM-DD" value-format="YYYY-MM-DD" style="width: 100%" />
        </el-form-item>
        <el-form-item label="需要结算的券模板编号" prop="couponTemplateNos">
          <div class="coupon-template-container">
            <div v-for="(templateId, index) in formModel.couponTemplateNos" :key="index" class="coupon-template-item">
              <el-input v-model="formModel.couponTemplateNos[index]" placeholder="请输入券模板编号" style="flex: 1; margin-right: 8px" />
              <el-button type="danger" size="small" icon="Delete" @click="removeCouponTemplate(index)" :disabled="formModel.couponTemplateNos.length <= 1"> 删除 </el-button>
            </div>
            <el-button type="primary" size="small" icon="Plus" @click="addCouponTemplate" style="margin-top: 8px"> 添加券模板编号 </el-button>
          </div>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="formDialogVisible = false">取消</el-button>
        <el-button type="primary" @click="handleSubmit" :loading="submitLoading">确定</el-button>
      </template>
    </el-dialog>
  </el-card>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { useRouter, useRoute } from 'vue-router'
import { xdgDeleteSettlementApi, xdgSaveSettlementConfigApi, xdgGetSettlementListApi, xdgUpdateSettlementStatusApi } from '@/api/customs/xdg'
import { dayjs } from 'element-plus'
const route = useRoute()
// 定义API响应类型
interface ApiResponse<T = any> {
  bizCode: number
  data: T
  msg: string
  success: boolean
}

// 定义结算单数据类型
interface SettlementItem {
  id: string
  settlementName: string
  status: number
  createTime: string
  updateTime: string
  creator: string
  remark?: string
  queryEndTime?: string
  queryStartTime?: string
  confirmDeadline?: string
  couponTemplateNos?: string[]
}

// 表单引用
const formRef = ref()
const dialogFormRef = ref()

// 搜索表单数据
const formData = reactive({
  settlementName: '',
  status: undefined as number | undefined,
  createTime: [] as string[],
})

// 表格数据
const tableData = ref<SettlementItem[]>([])
const loading = ref(false)

// 分页数据
const pagination = reactive({
  page: 1,
  pageSize: 20,
  total: 0,
})

// 新增/编辑弹窗
const formDialogVisible = ref(false)
const isEdit = ref(false)
const submitLoading = ref(false)
const formModel = reactive({
  mallID: route.query.mallID,
  id: '',
  settlementName: '',
  couponTimeRange: [] as string[],
  confirmDeadline: '',
  couponTemplateNos: [''] as string[],
})

// 表单验证规则
const formRules = {
  settlementName: [{ required: true, message: '请输入结算单名称', trigger: 'blur' }],
  couponTimeRange: [{ required: true, message: '请选择券核销时间范围', trigger: 'change' }],
  confirmDeadline: [{ required: true, message: '请选择结算单确认截止时间', trigger: 'change' }],
  couponTemplateNos: [
    {
      required: true,
      validator: (rule: any, value: string[], callback: Function) => {
        if (!value || value.length === 0) {
          callback(new Error('请至少添加一个券模板编号'))
        } else if (value.some((id) => !id.trim())) {
          callback(new Error('券模板编号不能为空'))
        } else {
          callback()
        }
      },
      trigger: 'change',
    },
  ],
}

const router = useRouter()

// 状态映射
const getStatusText = (status: number) => {
  const statusMap: Record<number, string> = {
    0: '草稿',
    1: '已推送',
    2: '已截止',
    3: '已作废',
  }
  return statusMap[status] || '未知'
}

const getStatusType = (status: number) => {
  const typeMap: Record<number, 'success' | 'info' | 'warning' | 'danger'> = {
    0: 'info',
    1: 'success',
    2: 'warning',
    3: 'danger',
  }
  return typeMap[status] || 'info'
}

// 添加券模板编号
const addCouponTemplate = () => {
  formModel.couponTemplateNos.push('')
  // 清除券模板编号字段的校验
  dialogFormRef.value?.clearValidate('couponTemplateNos')
}

// 删除券模板编号
const removeCouponTemplate = (index: number) => {
  if (formModel.couponTemplateNos.length > 1) {
    formModel.couponTemplateNos.splice(index, 1)
    // 清除券模板编号字段的校验
    dialogFormRef.value?.clearValidate('couponTemplateNos')
  }
}

// 获取列表数据
const getListData = async () => {
  // try {
    loading.value = true
    const params = {
      mallID: route.query.mallID,
      pageIndex: pagination.page,
      pageSize: pagination.pageSize,
      settlementName: formData.settlementName || undefined,
      status: formData.status,
      startTime: formData.createTime[0] || undefined,
      endTime: formData.createTime[1] || undefined,
    }

    const response = (await xdgGetSettlementListApi(params)) as ApiResponse<{
      list: SettlementItem[]
      total: number
    }>

    if (response?.bizCode == 1 && response?.data) {
      tableData.value = response.data.data || []
      pagination.total = response.data.totalCount || 0
    } 
    // else {
    //   ElMessage.error(response?.msg || '获取数据失败')
    // }
  // } catch (error) {
  //   console.error('获取列表数据失败:', error)
  //   // ElMessage.error('获取数据失败')
  // } finally {
    loading.value = false
  // }
}

// 搜索
const handleSearch = () => {
  pagination.page = 1
  getListData()
}

// 重置
const handleReset = () => {
  formRef.value?.resetFields()
  Object.assign(formData, {
    settlementName: '',
    status: undefined,
    createTime: [],
  })
  pagination.page = 1
  getListData()
}

// 新增
const handleAdd = () => {
  isEdit.value = false
  Object.assign(formModel, {
    id: '',
    settlementName: '',
    couponTimeRange: [],
    confirmDeadline: '',
    couponTemplateNos: [''],
  })
  formDialogVisible.value = true
}

// 编辑
const handleEdit = (row: SettlementItem) => {
  if (row.status != 0) {
    return
  }
  isEdit.value = true
  Object.assign(formModel, {
    id: row.id,
    settlementName: row.settlementName,
    couponTimeRange: [dayjs(row.queryStartTime).format('YYYY-MM-DD'), dayjs(row.queryEndTime).format('YYYY-MM-DD')],
    confirmDeadline: dayjs(row.confirmDeadline).format('YYYY-MM-DD'),
    couponTemplateNos: row.couponTemplateNos,
  })
  formDialogVisible.value = true
  // router.push({
  //   name: 'customs-xdg-settlement-detail',
  //   query: { id: row.id, mallID: route.query.mallID },
  // })
}

// 查看详情
const handleView = (row: SettlementItem) => {
  // 跳转到详情页面
  if (row.status == 0) {
    return
  }
  router.push({
    name: 'customs-xdg-settlement-detail',
    query: { id: row.id, mallID: route.query.mallID },
  })
}

// 推送
const handlePush = async (row: SettlementItem) => {
  if (row.status != 0) {
    return
  }
  // try {
    await ElMessageBox.confirm('确定要推送该结算单吗？', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning',
    })

    const response = (await xdgUpdateSettlementStatusApi({ id: row.id, status: 1, mallID: route.query.mallID })) as ApiResponse
    if (response?.bizCode === 1) {
      ElMessage.success('推送成功')
      getListData()
    }
    //  else {
    //   ElMessage.error(response?.msg || '推送失败')
    // }
  // } catch (error) {
  //   if (error !== 'cancel') {
  //     console.error('推送失败:', error)
  //     ElMessage.error('推送失败')
  //   }
  // }
}

// 作废
const handleCancel = async (row: SettlementItem) => {
  if (row.status === 0) {
    return
  }
  // try {
    await ElMessageBox.confirm('确定要撤销该结算单吗？', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning',
    })

    const response = (await xdgUpdateSettlementStatusApi({ id: row.id, status: 3, mallID: route.query.mallID })) as ApiResponse
    if (response?.bizCode === 1) {
      ElMessage.success('撤销成功')
      getListData()
    }
    //  else {
    //   ElMessage.error(response?.msg || '撤销失败')
    // }
  // } catch (error) {
  //   if (error !== 'cancel') {
  //     console.error('撤销失败:', error)
  //     ElMessage.error('撤销失败')
  //   }
  // }
}

// 提交表单
const handleSubmit = async () => {
  // try {
    await dialogFormRef.value?.validate()

    // 过滤掉空的券模板编号
    const filteredCouponTemplateIds = formModel.couponTemplateNos.filter((id) => id.trim())

    submitLoading.value = true
    const response = (await xdgSaveSettlementConfigApi({
      id: isEdit.value ? formModel.id : 0,
      settlementName: formModel.settlementName,
      queryEndTime: formModel.couponTimeRange[1] + ' 23:59:59',
      queryStartTime: formModel.couponTimeRange[0] + ' 00:00:00',
      confirmDeadline: formModel.confirmDeadline + ' 23:59:59',
      couponTemplateNos: filteredCouponTemplateIds,
      mallID: route.query.mallID,
    })) as ApiResponse

    if (response?.bizCode === 1) {
      ElMessage.success(isEdit.value ? '编辑成功' : '新增成功')
      formDialogVisible.value = false
      getListData()
    } 
    // else {
    //   ElMessage.error(response?.msg || '操作失败')
    // }
  // } catch (error) {
  //   console.error('提交失败:', error)
  //   ElMessage.error('操作失败')
  // } finally {
    submitLoading.value = false
  // }
}

// 分页变化
const handleSizeChange = (size: number) => {
  pagination.pageSize = size
  pagination.page = 1
  getListData()
}

const handleCurrentChange = (page: number) => {
  pagination.page = page
  getListData()
}

// 初始化
onMounted(() => {
  getListData()
})
</script>

<style scoped>
.mb-4 {
  margin-bottom: 16px;
}

.coupon-template-container {
  width: 100%;
}

.coupon-template-item {
  display: flex;
  align-items: center;
  margin-bottom: 8px;
}

.coupon-template-item:last-of-type {
  margin-bottom: 0;
}
</style>
