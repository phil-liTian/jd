<route lang="json">
{
  "name": "customerDetail",
  "meta": {
    "auth": true,
    "title": "客户360详情"
  }
}
</route>

<template>
  <div class="page-main customer-detail-page">
    <!-- 顶部骨架屏 -->
    <template v-if="loading">
      <el-skeleton :rows="3" animated class="skeleton-card" />
    </template>

    <template v-else>
      <!-- 页面头部 -->
        <div class="page-header">
            <div class="header-content">
                <h2>客户360详情</h2>
            </div>
            <div class="header-actions">
                <el-button @click="router.push({ name: 'customerList', query: { progId: progId } })">返回</el-button>
            </div>
        </div>
      <!-- 第一行：用户 Logo、名称、状态、客户ID + 操作按钮 -->
      <div class="customer-header">
        <div class="header-left">
          <el-avatar class="customer-avatar" :size="64">
            <el-icon :size="32"><UserFilled /></el-icon>
          </el-avatar>
          <div class="customer-basic">
            <div class="customer-name-row">
              <span class="customer-name">{{ customerInfo?.profile?.customerName || '—' }}</span>
              <el-tag
                :type="customerInfo?.customerStatus === 'NORMAL' ? 'success' : 'danger'"
                size="small"
                class="status-tag"
              >
                {{ customerInfo?.customerStatusName || customerInfo?.customerStatus || '—' }}
              </el-tag>
            </div>
            <div class="customer-id">客户ID：{{ customerInfo?.tid || '—' }}</div>
          </div>
        </div>
        <div class="header-right">
          <el-button
            v-if="((customerInfo?.customerStatus === 'NORMAL' && canFreeze && checkPermission('API_customer_freeze')) || (customerInfo?.customerStatus !== 'NORMAL' && canUnfreeze && checkPermission('API_customer_unfreeze'))) && !isCancelled"
            :type="customerInfo?.customerStatus === 'NORMAL' ? 'warning' : 'success'"
            plain
            @click="handleFreeze"
          >
            {{ customerInfo?.customerStatus === 'NORMAL' ? '冻结' : '解冻' }}
          </el-button>
          <el-button v-if="canUpprofile && checkPermission('API_customer_profile_change_ops') && !isCancelled" plain @click="handleChangeMobile">
            变更手机号
          </el-button>
          <el-button v-if="canUpprofile && checkPermission('API_customer_profile_change_ops') && !isCancelled" type="primary" @click="handleEditInfo">
            修改客户资料
          </el-button>
        </div>
      </div>

      <!-- 第二行：客户编号、手机号（加密）、创建时间、更新时间 -->
      <div class="customer-meta">
        <div class="meta-item">
          <span class="meta-label">客户编号</span>
          <span class="meta-value">{{ customerInfo?.customerNo || '—' }}</span>
        </div>
        <el-divider direction="vertical" />
        <div class="meta-item">
          <span class="meta-label">手机号</span>
          <span class="meta-value">{{ customerInfo?.mobile || '—' }}</span>
        </div>
        <el-divider direction="vertical" />
        <div class="meta-item">
          <span class="meta-label">创建时间</span>
          <span class="meta-value">{{ customerInfo?.createTime || '—' }}</span>
        </div>
        <el-divider direction="vertical" />
        <div class="meta-item">
          <span class="meta-label">更新时间</span>
          <span class="meta-value">{{ customerInfo?.updateTime || '—' }}</span>
        </div>
        <div class="meta-actions">
          <span v-if="canLogout && checkPermission('API_customer_delete_ops') && !isCancelled" class="cancel-btn" @click="handleCancel">注销账户</span>
        </div>
      </div>

      <!-- 一级 Tab -->
      <el-tabs v-model="activeTab" class="main-tabs">
        <el-tab-pane label="客户详情" name="detail">
          <CustomerDetailTab :customer-info="customerInfo" :prog-id="progId" />
        </el-tab-pane>
        <el-tab-pane
          v-if="checkPermission('API_value_account_list') || checkPermission('API_value_transaction_query')"
          label="值账户信息"
          name="valueAccount"
        >
          <ValueAccountTab :customer-id="customerId" :cust-prog-id="progId" :active="activeTab === 'valueAccount'" />
        </el-tab-pane>
        <el-tab-pane
          v-if="checkPermission('API_tier_account_list') || checkPermission('API_tier_change_query')"
          label="层级账户信息"
          name="tierAccount"
        >
          <TierAccountTab :customer-id="customerId" :cust-prog-id="progId" :active="activeTab === 'tierAccount'" />
        </el-tab-pane>
      </el-tabs>
    </template>

    <!-- 注销账户弹框 -->
    <el-dialog v-model="cancelVisible" title="注销账户" width="420px" :close-on-click-modal="false">
      <el-form label-width="90px">
        <el-form-item label="注销原因">
          <el-input
            v-model="cancelForm.changeReason"
            type="textarea"
            :rows="3"
            placeholder="请输入注销原因（选填）"
            clearable
          />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="cancelVisible = false">取消</el-button>
        <el-button type="danger" :loading="submitLoading" @click="submitCancel">确认注销</el-button>
      </template>
    </el-dialog>

    <!-- 变更手机号弹框 -->
    <el-dialog v-model="changeMobileVisible" title="变更手机号" width="420px" :close-on-click-modal="false">
      <el-form ref="changeMobileFormRef" :model="changeMobileForm" :rules="changeMobileRules" label-width="110px">
        <el-form-item label="当前手机号">
          <span class="old-mobile">{{ customerInfo?.mobile || '—' }}</span>
        </el-form-item>
        <el-form-item label="修改后手机号" prop="newMobile">
          <el-input v-model="changeMobileForm.newMobile" placeholder="请输入新手机号" clearable />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="changeMobileVisible = false">取消</el-button>
        <el-button type="primary" :loading="submitLoading" @click="submitChangeMobile">确认</el-button>
      </template>
    </el-dialog>

    <!-- 冻结 / 解冻弹框 -->
    <el-dialog v-model="freezeVisible" :title="freezeAction + '客户'" width="420px" :close-on-click-modal="false">
      <el-form ref="freezeFormRef" :model="freezeForm" label-width="90px">
        <el-form-item :label="freezeAction + '原因'">
          <el-input
            v-model="freezeForm.changeReason"
            type="textarea"
            :rows="3"
            :placeholder="'请输入' + freezeAction + '原因（选填）'"
            clearable
          />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="freezeVisible = false">取消</el-button>
        <el-button
          :type="freezeAction === '冻结' ? 'warning' : 'success'"
          :loading="submitLoading"
          @click="submitFreeze"
        >确认{{ freezeAction }}</el-button>
      </template>
    </el-dialog>

    <!-- 修改客户资料弹框 -->
    <el-dialog v-model="editInfoVisible" title="修改客户资料" width="680px" :close-on-click-modal="false">
      <el-form ref="editInfoFormRef" :model="editInfoForm" :rules="editInfoRules" label-width="110px">
        <el-row :gutter="16">
          <el-col :span="12">
            <el-form-item label="客户名称" prop="customerName">
              <el-input v-model="editInfoForm.customerName" placeholder="请输入客户名称" clearable />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="性别" prop="gender">
              <el-select v-model="editInfoForm.gender" placeholder="请选择" style="width: 100%">
                <el-option label="男" value="MALE" />
                <el-option label="女" value="FEMALE" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="出生日期" prop="birthDate">
              <el-date-picker
                v-model="editInfoForm.birthDate"
                type="date"
                placeholder="请选择出生日期"
                value-format="YYYY-MM-DD"
                style="width: 100%"
              />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="邮箱地址" prop="email">
              <el-input v-model="editInfoForm.email" placeholder="请输入邮箱" clearable />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="邮编" prop="postalCode">
              <el-input v-model="editInfoForm.postalCode" placeholder="请输入邮编" clearable />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="国籍" prop="nationality">
              <el-select v-model="editInfoForm.nationality" placeholder="请选择" style="width: 100%" clearable>
                <el-option label="中国" value="CN" />
                <el-option label="美国" value="US" />
                <el-option label="英国" value="GB" />
                <el-option label="日本" value="JP" />
                <el-option label="其他" value="OTHER" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="学历" prop="education">
              <el-select v-model="editInfoForm.education" placeholder="请选择" style="width: 100%" clearable>
                <el-option label="初中及以下" value="JUNIOR" />
                <el-option label="高中/中专" value="HIGH_SCHOOL" />
                <el-option label="大专" value="COLLEGE" />
                <el-option label="本科" value="BACHELOR" />
                <el-option label="硕士" value="MASTER" />
                <el-option label="博士及以上" value="DOCTOR" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="职业" prop="occupation">
              <el-input v-model="editInfoForm.occupation" placeholder="请输入职业" clearable />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="居住地类型" prop="residenceType">
              <el-select v-model="editInfoForm.residenceType" placeholder="请选择" style="width: 100%" clearable>
                <el-option label="城市" value="URBAN" />
                <el-option label="农村" value="RURAL" />
                <el-option label="城镇" value="TOWN" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="地址" prop="address">
              <el-input v-model="editInfoForm.address" placeholder="请输入地址" clearable />
            </el-form-item>
          </el-col>
          <el-col :span="24">
            <el-form-item label="变更原因" prop="changeReason">
              <el-input v-model="editInfoForm.changeReason" placeholder="请输入变更原因" type="textarea" clearable />
            </el-form-item>
          </el-col>
          <el-col :span="24">
            <el-divider />
          </el-col>
          <el-col :span="24">
            <el-form-item label="修改备注" prop="remark">
              <el-input v-model="editInfoForm.remark" placeholder="请输入备注" type="textarea" clearable />
            </el-form-item>
          </el-col>
        </el-row>
      </el-form>
      <template #footer>
        <el-button @click="editInfoVisible = false">取消</el-button>
        <el-button type="primary" :loading="submitLoading" @click="submitEditInfo">确认</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import type { FormInstance } from 'element-plus'
import { UserFilled } from '@element-plus/icons-vue'
import CustomerDetailTab from './components/CustomerDetailTab.vue'
import ValueAccountTab from './components/ValueAccountTab.vue'
import TierAccountTab from './components/TierAccountTab.vue'
import type { CustomerDetail360 } from './types'
import { getCustomerDetail360,updateCustomerProfile,changeCustomerPhone,freezeCustomer,unfreezeCustomer,deleteCustomer,getCustProgramConfigQuery} from '@/api/customer'
import checkPermission from '@/utils/permission'

const route = useRoute()
const router = useRouter()
const customerId = computed(() => Number(route.query.customerId) || 0)
// progId 可根据业务从路由或全局状态获取，暂用 query.progId，无则默认 0
const progId = computed(() => Number(route.query.progId) || 0)

const loading = ref(false)
const customerInfo = ref<CustomerDetail360>()

// Tab
const activeTab = ref('detail')

const actionConfig = ref<Set<string>>(new Set())

const canFreeze = computed(() => actionConfig.value.has('freeze'))
const canUnfreeze = computed(() => actionConfig.value.has('unfreeze'))
const canUpprofile = computed(() => actionConfig.value.has('profile_upd'))
const canLogout = computed(() => actionConfig.value.has('logout'))

/** 客户是否已注销 */
const isCancelled = computed(() => customerInfo.value?.customerStatus === 'CANCELLED')

/** 加载客户详情 */
async function loadCustomerInfo() {
  // URL 直连必须带客户标识与客户方案参数（见 docs/URL_DEEPLINK_CONTRACT.md），缺失时不发查询，避免无前置参数请求
  if (!progId.value || !customerId.value) {
    ElMessage.warning('缺少客户标识或客户方案参数，请从客户列表进入')
    return
  }
  loading.value = true
  try {
    const res = await getCustomerDetail360({ progId: progId.value, customerId: customerId.value })
    if (res?.bizCode === 1) {
      customerInfo.value = res.data
    }
  } finally {
    loading.value = false
  }
}

/** 注销账户 */
const cancelVisible = ref(false)
const cancelForm = reactive({ changeReason: '' })

function handleCancel() {
  cancelForm.changeReason = ''
  cancelVisible.value = true
}

async function submitCancel() {
  try {
    await ElMessageBox.confirm(
      '确定要注销此客户吗？注销后不能恢复，相关数据会删除或作匿名化处理。',
      '客户注销',
      { confirmButtonText: '确定', cancelButtonText: '取消', type: 'warning', confirmButtonClass: 'el-button--danger' }
    )
  } catch {
    return
  }
  submitLoading.value = true
  try {
    const res = await deleteCustomer({
      custProgId: progId.value,
      customerId: customerId.value,
      changeReason: cancelForm.changeReason || undefined
    })
    if (res?.bizCode === 1) {
      ElMessage.success('账户已注销')
      cancelVisible.value = false
      loadCustomerInfo()
    }
  } finally {
    submitLoading.value = false
  }
}

/** 冻结 / 解冻 */
const freezeVisible = ref(false)
const freezeFormRef = ref<FormInstance>()
const freezeAction = ref<'冻结' | '解冻'>('冻结')
const freezeForm = reactive({ changeReason: '' })

function handleFreeze() {
  freezeAction.value = customerInfo.value?.customerStatus === 'NORMAL' ? '冻结' : '解冻'
  freezeForm.changeReason = ''
  freezeVisible.value = true
}

async function submitFreeze() {
  try {
    await ElMessageBox.confirm(
      `确定要${freezeAction.value}此客户吗？`,
      `客户${freezeAction.value}`,
      { confirmButtonText: '确定', cancelButtonText: '取消', type: 'warning' }
    )
  } catch {
    return
  }
  submitLoading.value = true
  try {
    const isFreezing = freezeAction.value === '冻结'
    const api = isFreezing ? freezeCustomer : unfreezeCustomer
    const res = await api({
      progId: progId.value,
      customerId: customerId.value,
      changeReason: freezeForm.changeReason || undefined
    })
    if (res?.bizCode === 1) {
      ElMessage.success(`${freezeAction.value}成功`)
      freezeVisible.value = false
      loadCustomerInfo()
    }
  } finally {
    submitLoading.value = false
  }
}

/** 变更手机号 */
const changeMobileVisible = ref(false)
const changeMobileFormRef = ref<FormInstance>()
const changeMobileForm = reactive({ newMobile: '' })
const changeMobileRules = {
  newMobile: [
    { required: true, message: '请输入新手机号', trigger: 'blur' },
    { pattern: /^1[3-9]\d{9}$/, message: '手机号格式不正确', trigger: 'blur' }
  ]
}
// 不允许执行资料变更的客户状态
const DISALLOWED_CHANGE_STATUSES = ['FROZEN', 'CANCELLED', 'UNACTIVATED']

function checkStatusAllowChange(): boolean {
  const status = customerInfo.value?.customerStatus
  if (status && DISALLOWED_CHANGE_STATUSES.includes(status)) {
    const statusNameMap: Record<string, string> = {
      FROZEN: '已冻结',
      CANCELLED: '已注销',
      UNACTIVATED: '未激活'
    }
    ElMessage.warning(`客户状态不允许执行资料变更（${statusNameMap[status] || status}）`)
    return false
  }
  return true
}

function handleChangeMobile() {
  if (!checkStatusAllowChange()) return
  changeMobileForm.newMobile = ''
  changeMobileVisible.value = true
}

/** 修改客户资料 */
const editInfoVisible = ref(false)
const editInfoFormRef = ref<FormInstance>()
const editInfoForm = reactive({
  customerName: '',
  gender: '',
  birthDate: '',
  email: '',
  postalCode: '',
  nationality: '',
  education: '',
  occupation: '',
  residenceType: '',
  levelName: '',
  address: '',
  remark: '',
  changeReason: ''
})
const editInfoRules = {
  email: [{ type: 'email', message: '邮箱格式不正确', trigger: 'blur' }]
}
function handleEditInfo() {
  if (!checkStatusAllowChange()) return
  const p = customerInfo.value?.profile
  editInfoForm.customerName = p?.customerName || ''
  editInfoForm.gender = p?.gender || ''
  editInfoForm.birthDate = p?.birthDate || ''
  editInfoForm.email = p?.email || ''
  editInfoForm.postalCode = p?.postalCode || ''
  editInfoForm.nationality = p?.nationality || ''
  editInfoForm.education = p?.education || ''
  editInfoForm.occupation = p?.occupation || ''
  editInfoForm.residenceType = p?.residenceType || ''
  editInfoForm.levelName = customerInfo.value?.levelName || ''
  editInfoForm.address = p?.address || ''
  editInfoForm.remark = ''
  editInfoForm.changeReason = ''
  editInfoVisible.value = true
}

const submitLoading = ref(false)

async function submitChangeMobile() {
  await changeMobileFormRef.value?.validate()
  submitLoading.value = true
  try {
    const res = await changeCustomerPhone({
      custProgId: progId.value,
      customerId: customerId.value,
      newMobile: changeMobileForm.newMobile
    })
    if (res?.bizCode === 1) {
      ElMessage.success('手机号变更成功')
      changeMobileVisible.value = false
      loadCustomerInfo()
    }
  } finally {
    submitLoading.value = false
  }
}

async function submitEditInfo() {
  await editInfoFormRef.value?.validate()
  submitLoading.value = true
  try {
    const { changeReason, remark, levelName, ...profile } = editInfoForm
    const res = await updateCustomerProfile({
      progId: progId.value,
      customerId: customerId.value,
      profile,
      changeSource: 'BACKEND',
      remark,
      changeReason: changeReason || undefined
    })
    if (res?.bizCode === 1) {
      ElMessage.success('修改成功')
      editInfoVisible.value = false
      loadCustomerInfo()
    }
  } finally {
    submitLoading.value = false
  }
}

// 加载客户方案配置查询
const loadProgramConfigOptions = async () => {
  if (!progId.value) return
  try {
    const res: any = await getCustProgramConfigQuery({ custProgId: progId.value })
    if (res && res.bizCode === 1 && Array.isArray(res.data?.actionList)) {
      actionConfig.value = new Set<string>(res.data.actionList.filter((a: any) => a.enabled).map((a: any) => a.actionCode))
    } else {
      actionConfig.value = new Set()
    }
  } catch (error) {
    console.error('获取客户方案配置失败:', error)
    actionConfig.value = new Set()
  }
}

onMounted(() => {
  loadProgramConfigOptions()
  loadCustomerInfo()
})
</script>

<style scoped lang="scss">
.page-header{
  display: flex;
  justify-content: space-between;
}
.customer-detail-page {

  .skeleton-card {
    background: #fff;
    padding: 24px;
    border-radius: 8px;
    margin-bottom: 12px;
  }

  .customer-header {
    display: flex;
    align-items: center;
    justify-content: space-between;
    background: #fff;
    padding: 20px 24px;
    border-radius: 8px;
    margin-bottom: 12px;
    box-shadow: 0 1px 4px rgba(0, 0, 0, 0.06);

    .header-left {
      display: flex;
      align-items: center;
      gap: 16px;

      .customer-avatar {
        flex-shrink: 0;
        background-color: var(--el-color-primary-light-7);
        color: var(--el-color-primary);
        font-size: 22px;
        font-weight: 600;
      }

      .customer-basic {
        .customer-name-row {
          display: flex;
          align-items: center;
          gap: 10px;
          margin-bottom: 6px;

          .customer-name {
            font-size: 18px;
            font-weight: 600;
            color: #1a1a2e;
          }

          .status-tag {
            font-size: 12px;
          }
        }

        .customer-id {
          font-size: 13px;
          color: #909399;
        }
      }
    }

    .header-right {
      display: flex;
      gap: 10px;
      flex-shrink: 0;
    }
  }

  .customer-meta {
    display: flex;
    align-items: center;
    flex-wrap: wrap;
    background: #fff;
    padding: 14px 24px;
    border-radius: 8px;
    margin-bottom: 16px;
    box-shadow: 0 1px 4px rgba(0, 0, 0, 0.06);
    gap: 4px;

    .meta-item {
      display: flex;
      align-items: center;
      gap: 6px;
      padding: 0 12px;

      .meta-label {
        font-size: 13px;
        color: #909399;
        white-space: nowrap;
      }

      .meta-value {
        font-size: 13px;
        color: #303133;
        font-weight: 500;
      }
    }

    .meta-actions {
      margin-left: auto;
      padding-left: 12px;

      .cancel-btn {
        font-size: 12px;
        color: #666;
        cursor: pointer;
        user-select: none;
        transition: color 0.2s;
        text-decoration: underline;
      }
    }
  }

  .main-tabs {
    background: #fff;
    padding: 0 24px 20px;
    border-radius: 8px;
    box-shadow: 0 1px 4px rgba(0, 0, 0, 0.06);
  }

  .old-mobile {
    font-size: 14px;
    color: #606266;
  }
}
</style>