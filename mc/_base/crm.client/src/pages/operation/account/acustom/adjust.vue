<route lang="json">
{
  "name": "accountCustomAdjust",
  "meta": {
    "auth": true,
    "title": "手动调整"
  }
}
</route>

<template>
  <div class="page-main">
    <!-- 页面头部 -->
    <div class="page-header">
      <h2>手动调整</h2>
      <div class="tier-info">
        <span class="tier-name" v-if="accountName">{{ accountName }}</span>
        <span class="tier-id" v-if="accountSettingId">ID: {{ accountSettingId }}</span>
      </div>
      <el-button @click="goBack()" class="back-btn">返回</el-button>
    </div>
    <el-form ref="formRef" :model="form" :rules="formRules" label-width="110px">
      <!-- 第一块：客户信息 -->
      <div class="section-card">
        <div class="section-title">客户信息</div>
        <el-row :gutter="24">
          <el-col :span="7">
            <el-form-item label="账户ID">
              <el-input v-model="form.accountTid" placeholder="请输入账户ID" style="width: 100%" />
            </el-form-item>
          </el-col>
          <el-col :span="7">
            <el-form-item label="OwnerID">
              <el-input v-model="form.accountOwnerId" placeholder="请输入OwnerID" style="width: 100%" />
            </el-form-item>
          </el-col>
          <el-col :span="7">
            <el-form-item label="OwnerTid">
              <el-input v-model="form.accountOwnerTid" placeholder="请输入OwnerTid" clearable />
            </el-form-item>
          </el-col>
          <el-col :span="3" class="match-btn-col">
            <el-button type="primary" :loading="matchLoading" @click="handleMatchAccount">匹配账户</el-button>
          </el-col>
        </el-row>

        <div v-if="matchedAccount" class="matched-info">
          <div class="matched-info-title">
            <el-icon color="#67c23a"><CircleCheckFilled /></el-icon>
            已匹配到账户
          </div>
          <el-row :gutter="16" class="matched-info-grid">
            <el-col :span="6">
              <div class="info-item">
                <span class="info-label">账户ID</span>
                <span class="info-value">{{ matchedAccount.id }}</span>
              </div>
            </el-col>
            <el-col :span="6">
              <div class="info-item">
                <span class="info-label">账户状态</span>
                <el-tag :type="ACCOUNT_STATUS_MAP[matchedAccount.accountStatus]?.type || 'info'" size="small" style="align-self: flex-start">
                  {{ ACCOUNT_STATUS_MAP[matchedAccount.accountStatus]?.label }}
                </el-tag>
              </div>
            </el-col>
            <el-col :span="6">
              <div class="info-item">
                <span class="info-label">OwnerID</span>
                <span class="info-value">{{ matchedAccount.accountOwnerId }}</span>
              </div>
            </el-col>
            <el-col :span="6">
              <div class="info-item">
                <span class="info-label">OwnerTid</span>
                <span class="info-value">{{ matchedAccount.accountOwnerTid }}</span>
              </div>
            </el-col>
            <el-col :span="6">
              <div class="info-item">
                <span class="info-label">总账户值</span>
                <span class="info-value">{{ matchedAccount.totalBalance }}</span>
              </div>
            </el-col>
            <el-col :span="6">
              <div class="info-item">
                <span class="info-label">当前可用</span>
                <span class="info-value">{{ matchedAccount.availableBalance }}</span>
              </div>
            </el-col>
            <el-col :span="6">
              <div class="info-item">
                <span class="info-label">当前冻结</span>
                <span class="info-value">{{ matchedAccount.frozenBalance }}</span>
              </div>
            </el-col>
            <el-col :span="6">
              <div class="info-item">
                <span class="info-label">待生效</span>
                <span class="info-value">{{ matchedAccount.pendingBalance }}</span>
              </div>
            </el-col>
          </el-row>
        </div>
      </div>

      <!-- 第二块：调整积分信息 -->
      <div class="section-card">
        <div class="section-title">调整积分信息</div>
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="操作类型" prop="adjustType">
              <el-select v-model="form.adjustType" placeholder="请选择操作类型" style="width: 100%">
                <el-option v-if="actionConfig.has('plus')" label="发放" value="plus" />
                <el-option v-if="actionConfig.has('reduce')" label="扣减" value="reduce" />
                <el-option v-if="actionConfig.has('freeze')" label="冻结" value="freeze" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="调整值" prop="adjustValue">
              <el-input-number v-model="form.adjustValue" :min="1" :precision="0" style="width: 100%" placeholder="请输入调整值" />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="变更业务类型">
              <el-select v-model="form.bizType" placeholder="请选择变更业务类型" clearable style="width: 100%">
                <el-option label="人工调整" value="MANUAL_ADJUST" />
                <el-option label="活动补录" value="ACTIVITY" />
                <el-option label="系统修正" value="SYSTEM" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="发放时间" prop="valueChangeTime">
              <el-date-picker
                v-model="form.valueChangeTime"
                type="datetime"
                placeholder="请选择发放时间"
                value-format="YYYY-MM-DD HH:mm:ss"
                style="width: 100%"
              />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="所属项目" prop="projectId">
              <el-select
                v-model="form.projectId"
                placeholder="请选择所属项目"
                :loading="projectListLoading"
                clearable
                style="width: 100%"
              >
                <el-option
                  v-for="item in projectList"
                  :key="item.value"
                  :label="item.label"
                  :value="item.value"
                />
              </el-select>
            </el-form-item>
          </el-col>
        </el-row>
      </div>

      <!-- 第三块：其它 -->
      <div class="section-card">
        <div class="section-title">其它</div>
        <el-row>
          <el-col :span="16">
            <el-form-item label="备注">
              <el-input v-model="form.remark" type="textarea" :rows="4" placeholder="请输入备注" />
            </el-form-item>
          </el-col>
        </el-row>
      </div>
    </el-form>

    <!-- 底部操作 -->
    <div class="footer-actions">
      <el-button type="primary" :loading="submitLoading" @click="handleSubmit">提交调整</el-button>
      <el-button @click="goBack()">取消</el-button>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import type { FormInstance } from 'element-plus'
import { ArrowLeft, CircleCheckFilled } from '@element-plus/icons-vue'
import { postValueAccountMatch, postValueAccountManualAdjust, postVaSettingConfigQuery, postBusinessScopeProjectList } from '@/api/operation/account'

const ACCOUNT_STATUS_MAP: Record<string, { label: string; type: 'success' | 'danger' | 'warning' | 'info' }> = {
  ENABLED: { label: '正常', type: 'success' },
  FROZEN: { label: '已冻结', type: 'warning' },
  UNACTIVATED: { label: '未激活', type: 'info' },
  CANCELLED: { label: '已注销', type: 'danger' },
}

const router = useRouter()
const route = useRoute()
const formRef = ref<FormInstance>()
const matchLoading = ref(false)
const submitLoading = ref(false)

const actionConfig = ref<Set<string>>(new Set())

// 头部展示字段（来自 postVaSettingConfigQuery -> accountSettingList[0]）
const accountName = ref<string>('')
const accountSettingId = ref<number | string | null>(null)

const progId = Number(route.query.progId) || null
const vaSettingId = Number(route.query.vaSettingId) || null

const form = reactive({
  accountTid: null as number | null,
  accountOwnerId: null as number | null,
  accountOwnerTid: '' as string,
  adjustType: '',
  adjustValue: null as number | null,
  bizType: '',
  valueChangeTime: '',
  projectId: null as number | null,
  remark: ''
})

const formRules = {
  adjustType: [{ required: true, message: '请选择操作类型', trigger: 'change' }],
  adjustValue: [{ required: true, message: '请输入调整积分值', trigger: 'blur' }],
  valueChangeTime: [{ required: true, message: '请选择积分时间', trigger: 'change' }],
  projectId: [{ required: true, message: '请选择所属项目', trigger: 'change' }]
}

// 匹配到的账户信息
const matchedAccount = ref<any>(null)

  // 项目下拉列表
const projectList = ref<{ label: string; value: number }[]>([])
const projectListLoading = ref(false)

const fetchProjectList = async () => {
  projectListLoading.value = true
  try {
    const res = await postBusinessScopeProjectList({
      mode: 'VALUE_ACCOUNT',
      configId: vaSettingId
    })
    const list = res?.data?.projectList ?? []
    projectList.value = list.map((item: any) => ({
      label: item.projectName ?? item.name ?? item.label ?? item,
      value: Number(item.projectId ?? item.id ?? item.value)
    }))
  } catch (e) {
    console.error('获取项目列表失败', e)
  } finally {
    projectListLoading.value = false
  }
}

const handleMatchAccount = async () => {
  matchLoading.value = true
  try {
    const params: any = {
      progId,
      vaSettingId,
      accountTid: form.accountTid,
      accountOwnerId: form.accountOwnerId,
      accountOwnerTid: form.accountOwnerTid
    }
    const res = await postValueAccountMatch(params)
    if (res?.data) {
      matchedAccount.value = res.data
      ElMessage.success('匹配成功')
    } else {
      matchedAccount.value = null
      ElMessage.error('未查询到匹配的账户，请确认输入信息后重试')
    }
  } catch (e) {
    matchedAccount.value = null
    throw e
  } finally {
    matchLoading.value = false
  }
}

const goBack = () => {
  router.push({
    name: 'accountCustomList',
    query: {
      accountId: vaSettingId
    }
  })
}

const handleSubmit = async () => {
  if (!matchedAccount.value) {
    ElMessage.warning('请先匹配账户')
    return
  }
  if (!formRef.value) return
  await formRef.value.validate(async (valid) => {
    if (!valid) return
    submitLoading.value = true
    try {
      await postValueAccountManualAdjust({
        progId,
        vaSettingId,
        vaAccountDbId: matchedAccount.value.id,
        adjustType: form.adjustType,
        adjustValue: form.adjustValue,
        valueChangeTime: form.valueChangeTime,
        projectId: form.projectId,
        bizType: form.bizType || null,
        remark: form.remark || null
      })
      ElMessage.success('积分调整成功')
      goBack()
    } finally {
      submitLoading.value = false
    }
  })
}

// 加载数值账户运营配置查询
const loadProgramConfigOptions = async () => {
  if (!vaSettingId) return
  try {
    const res: any = await postVaSettingConfigQuery({ accountSettingId: vaSettingId })
    if (res && res.bizCode === 1 && Array.isArray(res.data?.actionList)) {
      actionConfig.value = new Set<string>(res.data.actionList.filter((a: any) => a.enabled).map((a: any) => a.actionCode))
    } else {
      actionConfig.value = new Set()
    }
    // 头部两个字段赋值
    const setting = res?.data?.accountSettingList?.[0]
    if (setting) {
      accountName.value = setting.accountName ?? ''
      accountSettingId.value = setting.accountSettingId ?? null
    } else {
      accountName.value = ''
      accountSettingId.value = null
    }
  } catch (error) {
    console.error('获取数值账户运营配置失败:', error)
    actionConfig.value = new Set()
    accountName.value = ''
    accountSettingId.value = null
  }
}

onMounted(() => {
  loadProgramConfigOptions()
  fetchProjectList()
})
</script>

<style scoped>
.page-main {
  min-height: 100%;
  padding-bottom: 24px;
}

.page-header {
  display: flex;
  align-items: center;
  gap: 4px;
  margin-bottom: 20px;
}

.page-header h2 {
  margin: 0;
}

.back-btn {
  margin-left: auto;
}

.tier-info {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 6px 16px;
  background: #f5f7fa;
  border-radius: 5px;
}

.tier-name {
  font-size: 16px;
  font-weight: 600;
  color: #303133;
}

.tier-id {
  font-size: 14px;
  color: #606266;
}

.section-card {
  background: #fff;
  border-radius: 10px;
  padding: 20px 24px;
  margin-bottom: 16px;
  box-shadow: 0 4px 16px rgba(31, 35, 41, 0.06);
}

.section-title {
  font-size: 15px;
  font-weight: 600;
  color: #303133;
  margin-bottom: 20px;
  padding-left: 10px;
  border-left: 3px solid #409eff;
}

.match-btn-col {
  display: flex;
  align-items: flex-start;
  padding-top: 2px;
}

.matched-info {
  margin-top: 4px;
  background: #f7f9fc;
  border: 1px solid #e4e7ed;
  border-radius: 8px;
  padding: 16px 20px;
}

.matched-info-title {
  display: flex;
  align-items: center;
  gap: 6px;
  font-size: 14px;
  font-weight: 600;
  color: #67c23a;
  margin-bottom: 16px;
}

.matched-info-grid {
  row-gap: 12px;
}

.info-item {
  display: flex;
  flex-direction: column;
  gap: 4px;
}

.info-label {
  font-size: 12px;
  color: #909399;
}

.info-value {
  font-size: 14px;
  color: #303133;
  font-weight: 500;
}

.footer-actions {
  display: flex;
  justify-content: flex-start;
  gap: 16px;
  padding: 20px 100px;
}
</style>