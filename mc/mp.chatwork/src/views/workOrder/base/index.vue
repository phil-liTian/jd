<template>
  <jt-page title="工单基础配置">
    <el-form :model="form" label-width="190px">
      <el-form-item label="工单问题类型配置：">
        <div class="add_btn" v-if="checkPermission(qyPermisstion.WorkOrderConfigOperate)"><el-button type="primary" @click="addType">新增</el-button></div>
        <div style="width: 100%">
          <el-table :data="tableData" style="width: 100%">
            <el-table-column prop="customerComplaintType" label="客诉问题类型" />
            <el-table-column prop="description" label="描述/示例说明" />
            <el-table-column prop="status" label="状态" width="100">
              <template #default="scope">
                {{ getStatusText(scope.row.status) }}
              </template>
            </el-table-column>
            <el-table-column prop="assigneeAccounts" label="工单处理人账号" width="300">
              <template #default="scope">
                <el-tooltip :content="scope.row.assigneeAccounts?.map((account) => account.accountNo).join(', ')" placement="top" :show-after="500">
                  <div class="truncate">
                    {{ scope.row.assigneeAccounts?.map((account) => account.accountNo).join(', ') }}
                  </div>
                </el-tooltip>
              </template>
            </el-table-column>
            <el-table-column prop="name" label="工单抄送人账号" width="300">
              <template #default="scope">
                {{ scope.row.copyRecipientAccounts?.map((account) => account.accountNo).join(', ') }}
              </template>
            </el-table-column>
            <el-table-column prop="address" label="操作" width="200">
              <template #default="scope">
                <el-button type="text" @click="editType(scope.row)" v-if="checkPermission(qyPermisstion.WorkOrderConfigOperate)">配置</el-button>
                <el-button type="text" @click="changeStatus(scope.row.customerComplainConfigId, 2)" v-if="scope.row.status == 1 && checkPermission(qyPermisstion.WorkOrderConfigOperate)"
                  >禁用</el-button
                >
                <el-button type="text" @click="changeStatus(scope.row.customerComplainConfigId, 1)" v-if="scope.row.status == 2 && checkPermission(qyPermisstion.WorkOrderConfigOperate)"
                  >启用</el-button
                >
                <el-button type="text" @click="changeStatus(scope.row.customerComplainConfigId, 3)" v-if="checkPermission(qyPermisstion.WorkOrderConfigOperate)">删除</el-button>
              </template>
            </el-table-column>
          </el-table>
        </div>
      </el-form-item>
      <el-form-item label="工单支持反馈方式：">
        <div>
          <el-checkbox-group v-model="form.supportFeedbackChannels">
            <el-checkbox :label="1">电话</el-checkbox>
            <el-checkbox :label="2">邮件</el-checkbox>
            <el-checkbox :label="3">短信</el-checkbox>
            <!-- <el-checkbox :label="4">微信小程序消息</el-checkbox>
            <el-checkbox :label="5">微信公众号消息</el-checkbox> -->
            <el-checkbox :label="0">无需反馈</el-checkbox>
          </el-checkbox-group>
        </div>
        <el-text type="info" style="margin-left: 10px">注：若选择邮件、短信这几种方式，请确保消息中心工单处理回复通知事件对应模板所选发送渠道与此处保持一致。</el-text>
      </el-form-item>
      <!-- <el-form-item label="工单预计回复时长：">
        <div class="time">
          <div><el-input type="number" v-model="form.expectedResponseTime" placeholder="请输入时间"></el-input></div>
          <div style="margin-left: 10px">小时</div>
        </div>
      </el-form-item> -->
      <el-form-item>
        <el-button type="primary" @click="saveWorkOrderConfig" v-if="checkPermission(qyPermisstion.WorkOrderConfigOperate)">保存</el-button>
      </el-form-item>
    </el-form>
    <el-dialog v-model="dialogVisible" title="配置客诉问题" width="800px" destroy-on-close center>
      <div>
        <el-form :model="popForm" :rules="rules" ref="popFormRef" label-width="190px">
          <el-form-item label="客诉问题类型：" prop="customerComplaintType">
            <el-input v-model="popForm.customerComplaintType" placeholder="请输入客诉问题类型" maxlength="15" show-word-limit></el-input>
          </el-form-item>
          <el-form-item label="问题类型描述/示例：" prop="description">
            <el-input v-model="popForm.description" :rows="3" type="textarea" placeholder="请具体描述哪些问题属于该类型场景，并提供3个以上的实际问题示例。"></el-input>
            <div>请具体描述哪些问题属于该类型场景，并提供3个以上的实际问题示例。</div>
          </el-form-item>
          <el-form-item label="选择工单处理人：" prop="assigneeAccounts">
            <el-select
              v-model="selectedAssignees"
              multiple
              filterable
              remote
              reserve-keyword
              placeholder="请选择工单处理人"
              :remote-method="remoteMethodAssignee"
              :loading="loadingAssignee"
              @change="handleAssigneeChange"
            >
              <el-option v-for="item in filteredAssigneeOptions" :key="item.id" :label="item.displayName" :value="item.id"></el-option>
            </el-select>
          </el-form-item>
          <el-form-item label="选择工单抄送人：" prop="copyRecipientAccounts">
            <el-select
              v-model="selectedCopyRecipients"
              multiple
              filterable
              remote
              reserve-keyword
              placeholder="请选择工单抄送人"
              :remote-method="remoteMethodCopyRecipient"
              :loading="loadingCopyRecipient"
              @change="handleCopyRecipientChange"
            >
              <el-option v-for="item in filteredCopyRecipientOptions" :key="item.id" :label="item.displayName" :value="item.id"></el-option>
            </el-select>
          </el-form-item>
        </el-form>
      </div>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="dialogVisible = false">取 消</el-button>
          <el-button type="primary" @click="saveCustomerComplain">确 定</el-button>
        </span>
      </template>
    </el-dialog>
  </jt-page>
</template>

<script setup lang="ts">
import { ref, onMounted, watch, computed } from 'vue'
import { useRoute } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { getOrderConfigApi, saveWorkOrderConfigApi, updateCustomerComplainApi, saveCustomerComplainApi, getUserListByMidApi } from '../../../api/assistant'
import checkPermission from '@/utils/permission'

const $route = useRoute()
const popFormRef = ref()

interface FormData {
  supportFeedbackChannels: number[]
  expectedResponseTime: number | string
  workOrderConfigId?: number
  customerComplainConfigLists?: any[]
}

interface ApiResponse<T = any> {
  code: number
  data: T
  message: string
  d?: {
    bizCode: number
    [key: string]: any
  }
}

interface UserData {
  id: number
  displayName: string
  [key: string]: any
}

const form = ref<FormData>({
  expectedResponseTime: '',
  supportFeedbackChannels: [],
  workOrderConfigId: 0,
})

// 确保 form 总是有一个有效的 supportFeedbackChannels 数组
const ensureValidForm = (data: any): FormData => {
  return {
    supportFeedbackChannels: Array.isArray(data?.supportFeedbackChannels) ? data.supportFeedbackChannels : [],
    expectedResponseTime: data?.expectedResponseTime || '',
    workOrderConfigId: data?.workOrderConfigId || 0,
  }
}

const dialogVisible = ref(false)
const addType = () => {
  // 先重置表单，再打开对话框
  resetForm()
  dialogVisible.value = true
}
const tableData = ref<any[]>([])

const getOrderConfigData = async () => {
  try {
    const resData = (await getOrderConfigApi({ mallId: $route.query.mallId })) as ApiResponse<FormData>
    if (resData) {
      form.value = ensureValidForm(resData)
      tableData.value = resData.customerComplainConfigLists || []
      console.log(resData)
    } else {
      throw new Error('Invalid response data')
    }
  } catch (error) {
    console.error('获取工单配置数据失败:', error)
    ElMessage.error('获取工单配置数据失败，请刷新页面重试')
  }
}

// 保存工单基础配置
const saveWorkOrderConfig = async () => {
  try {
    const resData = (await saveWorkOrderConfigApi({
      mallId: $route.query.mallId,
      ...form.value,
    })) as ApiResponse
    if (resData.d && resData.d.bizCode === 1) {
      ElMessage.success('保存成功')
      getOrderConfigData()
    } else {
      throw new Error(resData.message || '保存失败')
    }
  } catch (error) {
    console.error('保存工单基础配置失败:', error)
    ElMessage.error('保存失败，请稍后重试')
  }
}

// 创建-更新配置问题类型
const tempPopForm = ref<any>({})
const popForm = ref<any>({
  customerComplaintType: '',
  assigneeAccounts: [],
  copyRecipientAccounts: [],
  description: '',
  workOrderConfigId: 0,
  customerComplainConfigId: 0,
})

const rules = {
  customerComplaintType: [{ required: true, message: '请输入客诉问题类型', trigger: 'blur' }],
  description: [{ required: true, message: '请输入问题类型描述/示例', trigger: 'blur' }],
  assigneeAccounts: [{ required: true, message: '请选择工单处理人', trigger: 'change' }],
}

// 用于存储选中的处理人和抄送人ID
const selectedAssignees = ref<number[]>([])
const selectedCopyRecipients = ref<number[]>([])

// 处理工单处理人选择变化
const handleAssigneeChange = (selectedIds: number[]) => {
  // 无论是否有选择，都需要更新assigneeAccounts
  if (selectedIds.length === 0) {
    popForm.value.assigneeAccounts = []
    return
  }

  popForm.value.assigneeAccounts = selectedIds.map((id) => {
    const user = userListData.value.find((item) => item.id === id)
    return {
      userId: id,
      accountNo: user?.accountNo || user?.displayName || '', // 优先使用accountNo
    }
  })
}

// 处理工单抄送人选择变化
const handleCopyRecipientChange = (selectedIds: number[]) => {
  // 无论是否有选择，都需要更新copyRecipientAccounts
  if (selectedIds.length === 0) {
    popForm.value.copyRecipientAccounts = []
    return
  }

  popForm.value.copyRecipientAccounts = selectedIds.map((id) => {
    const user = userListData.value.find((item) => item.id === id)
    return {
      userId: id,
      accountNo: user?.accountNo || user?.displayName || '', // 优先使用accountNo
    }
  })
}

const editType = async (row: any) => {
  // 确保用户数据已加载
  if (userListData.value.length === 0) {
    await getUserListByMid()
  }

  // 深拷贝行数据
  popForm.value = JSON.parse(JSON.stringify(row))
  tempPopForm.value = JSON.parse(JSON.stringify(row))

  // 重置选中值
  selectedAssignees.value = []
  selectedCopyRecipients.value = []

  // 处理工单处理人数据
  if (Array.isArray(row.assigneeAccounts) && row.assigneeAccounts.length > 0) {
    // 确保每个处理人都有正确的ID映射
    const assigneeIds = row.assigneeAccounts
      .map((item: any) => {
        const userId = item.userId || item.id
        // 验证ID是否存在于用户列表中
        if (userId && userListData.value.some((user) => user.id === userId)) {
          return userId
        }
        return null
      })
      .filter(Boolean) // 过滤掉null值

    selectedAssignees.value = assigneeIds

    // 确保popForm中的assigneeAccounts数据结构正确
    popForm.value.assigneeAccounts = assigneeIds.map((id) => {
      const user = userListData.value.find((item) => item.id === id)
      return {
        userId: id,
        accountNo: user?.accountNo || user?.displayName || '',
      }
    })
  }

  // 处理工单抄送人数据
  if (Array.isArray(row.copyRecipientAccounts) && row.copyRecipientAccounts.length > 0) {
    // 确保每个抄送人都有正确的ID映射
    const copyIds = row.copyRecipientAccounts
      .map((item: any) => {
        const userId = item.userId || item.id
        // 验证ID是否存在于用户列表中
        if (userId && userListData.value.some((user) => user.id === userId)) {
          return userId
        }
        return null
      })
      .filter(Boolean) // 过滤掉null值

    selectedCopyRecipients.value = copyIds

    // 确保popForm中的copyRecipientAccounts数据结构正确
    popForm.value.copyRecipientAccounts = copyIds.map((id) => {
      const user = userListData.value.find((item) => item.id === id)
      return {
        userId: id,
        accountNo: user?.accountNo || user?.displayName || '',
      }
    })
  }

  // 打开对话框
  dialogVisible.value = true

  // 确保下拉选项已加载
  filteredAssigneeOptions.value = [...userListData.value]
  filteredCopyRecipientOptions.value = [...userListData.value]
}

const changeStatus = (customerComplaintConfigId: any, type: 1 | 2 | 3) => {
  if (type == 3) {
    ElMessageBox.confirm('确认删除这条客诉问题类型？', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning',
    }).then(async () => {
      updatequestiontype(customerComplaintConfigId, type)
    })
  } else {
    updatequestiontype(customerComplaintConfigId, type)
  }
}
const updatequestiontype = async (customerComplaintConfigId: any, type: 1 | 2 | 3) => {
  try {
    const resData = (await updateCustomerComplainApi({
      customerComplaintConfigId,
      bizStatus: type,
    })) as ApiResponse
    if (resData) {
      ElMessage({
        message: '操作成功',
        type: 'success',
      })
      getOrderConfigData()
    }
  } catch (error) {
    console.error('更新状态失败:', error)
    ElMessage.error('操作失败，请稍后重试')
  }
}

const saveCustomerComplain = async () => {
  try {
    await (popFormRef.value as any).validate()
    const postdata = {
      mallId: $route.query.mallId,
      ...popForm.value,
      workOrderConfigId: form.value.workOrderConfigId,
      appCode: 3,
    }
    const resData = (await saveCustomerComplainApi(postdata)) as ApiResponse
    if (resData.d && resData.d.bizCode === 1) {
      ElMessage({
        message: '保存成功',
        type: 'success',
      })
      // 更新原始数据
      const index = tableData.value.findIndex((item: any) => item.customerComplainConfigId === popForm.value.customerComplainConfigId)
      if (index !== -1) {
        tableData.value[index] = JSON.parse(JSON.stringify(popForm.value))
      } else {
        tableData.value.push(JSON.parse(JSON.stringify(popForm.value)))
      }
      resetForm()
      dialogVisible.value = false
      getOrderConfigData()
    } else {
      ElMessage({
        message: resData.d?.msg,
        type: 'error',
      })
    }
  } catch (error: any) {
    ElMessage.error(error?.message || '保存失败，请稍后重试')
  }
}

const cancelEdit = () => {
  popForm.value = JSON.parse(JSON.stringify(tempPopForm.value))
  resetForm()
  dialogVisible.value = false
}

const resetForm = () => {
  popForm.value = {
    customerComplaintType: '',
    assigneeAccounts: [],
    copyRecipientAccounts: [],
    description: '',
    workOrderConfigId: 0,
    customerComplainConfigId: 0,
  }
  tempPopForm.value = JSON.parse(JSON.stringify(popForm.value))
  selectedAssignees.value = []
  selectedCopyRecipients.value = []
}

// 获取客服列表
const userListData = ref<any[]>([])
const filteredAssigneeOptions = ref<any[]>([])
const filteredCopyRecipientOptions = ref<any[]>([])
const loadingAssignee = ref(false)
const loadingCopyRecipient = ref(false)

const getUserListByMid = async () => {
  try {
    const resData = (await getUserListByMidApi({
      mallId: $route.query.mallId,
    })) as ApiResponse<any[]>
    if (resData) {
      // 确保每个用户对象都有accountNo字段
      userListData.value = resData.map((user) => {
        // 如果没有accountNo字段，使用displayName作为备选
        if (!user.accountNo) {
          user.accountNo = user.displayName
        }
        return user
      })
      filteredAssigneeOptions.value = [...userListData.value]
      filteredCopyRecipientOptions.value = [...userListData.value]
    } else {
      throw new Error('Invalid response data')
    }
  } catch (error) {
    console.error('获取客服列表失败:', error)
    ElMessage.error('获取客服列表失败，请刷新页面重试')
  }
}

const remoteMethodAssignee = (query: string) => {
  if (query !== '') {
    loadingAssignee.value = true
    setTimeout(() => {
      loadingAssignee.value = false
      filteredAssigneeOptions.value = userListData.value.filter((item) => {
        return item.displayName.toLowerCase().includes(query.toLowerCase())
      })
    }, 200)
  } else {
    filteredAssigneeOptions.value = userListData.value
  }
}

const remoteMethodCopyRecipient = (query: string) => {
  if (query !== '') {
    loadingCopyRecipient.value = true
    setTimeout(() => {
      loadingCopyRecipient.value = false
      filteredCopyRecipientOptions.value = userListData.value.filter((item) => {
        return item.displayName.toLowerCase().includes(query.toLowerCase())
      })
    }, 200)
  } else {
    filteredCopyRecipientOptions.value = userListData.value
  }
}

// 监听反馈方式选择，如果没有选择任何方式，则默认选择"无需反馈"
watch(
  () => form.value.supportFeedbackChannels,
  (newVal) => {
    // 确保newVal是数组
    if (!Array.isArray(newVal)) {
      form.value.supportFeedbackChannels = [0] // 0 表示"无需反馈"
      return
    }

    if (newVal.length === 0) {
      form.value.supportFeedbackChannels = [0] // 0 表示"无需反馈"
    } else if (newVal.includes(0) && newVal.length > 1) {
      // 如果选择了"无需反馈"又选择了其他方式，则移除"无需反馈"
      form.value.supportFeedbackChannels = newVal.filter((item) => item !== 0)
    }
  },
  { deep: true }
)

// 状态值转换函数
const getStatusText = (status: number) => {
  switch (status) {
    case 1:
      return '启用'
    case 2:
      return '禁用'
    case 3:
      return '删除'
    default:
      return '未知'
  }
}

onMounted(() => {
  getUserListByMid()
  getOrderConfigData()
})
</script>

<style lang="scss" scoped>
.time {
  display: flex;
}
.add_btn {
  width: 100%;
  margin-bottom: 20px;
}
.truncate {
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
}
</style>
