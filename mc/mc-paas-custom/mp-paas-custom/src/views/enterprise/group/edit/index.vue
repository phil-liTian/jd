<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{ isEdit ? '编辑企业' : '新增企业' }}</div>
      <el-form
        ref="formRef"
        :model="form"
        :rules="rules"
        label-width="140px"
        size="large"
        style="max-width: 720px"
      >
        <el-form-item label="企业名称" prop="enterpriseName">
          <el-input v-model="form.enterpriseName" maxlength="100" show-word-limit placeholder="请输入企业名称" />
        </el-form-item>
        <el-form-item label="统一社会信用代码" prop="creditCode">
          <el-input v-model="form.creditCode" maxlength="18" show-word-limit placeholder="18位统一社会信用代码" />
        </el-form-item>
        <el-form-item label="行业类型" prop="industryType">
          <el-select v-model="form.industryType" filterable clearable placeholder="请选择行业类型">
            <el-option v-for="item in industryOptions" :key="item.code" :label="item.name" :value="item.code" />
          </el-select>
        </el-form-item>
        <el-form-item label="联系人姓名" prop="contactName">
          <el-input v-model="form.contactName" maxlength="50" show-word-limit placeholder="请输入联系人姓名" />
        </el-form-item>
        <el-form-item label="联系电话" prop="contactPhone">
          <el-input v-model="form.contactPhone" placeholder="请输入手机号" />
        </el-form-item>
        <el-form-item label="签约状态" prop="signStatus">
          <el-select v-model="form.signStatus" placeholder="请选择">
            <el-option label="合作中" :value="1" />
            <el-option label="待签约" :value="2" />
            <el-option label="已终止" :value="3" />
          </el-select>
        </el-form-item>
        <el-form-item label="合同有效期" prop="contractRange">
          <el-date-picker
            v-model="form.contractRange"
            type="daterange"
            value-format="YYYY-MM-DD HH:mm:ss"
            range-separator="至"
            start-placeholder="开始日期"
            end-placeholder="结束日期"
            :default-time="defaultTime"
          />
        </el-form-item>
        <el-form-item label="企业等级" prop="enterpriseLevel">
          <el-select v-model="form.enterpriseLevel" placeholder="请选择">
  <el-option label="注册企业会员" :value="1" />
            <el-option label="高级企业会员" :value="2" />
          </el-select>
        </el-form-item>
        <el-form-item v-if="isLevelChanged" label="备注" prop="levelChangeRemark">
          <el-input
            v-model="form.levelChangeRemark"
            type="textarea"
            :rows="3"
            maxlength="200"
            show-word-limit
            placeholder="修改了企业等级，请填写变更备注（将展示在等级变更记录中）"
          />
        </el-form-item>
        <el-form-item v-if="isGroup" label="关联项目" prop="relatedMallIds">
          <el-select v-model="form.relatedMallIds" multiple filterable placeholder="请选择关联项目（可不填）">
            <el-option v-for="m in mallOptions" :key="m.id" :label="m.name" :value="m.id" />
          </el-select>
        </el-form-item>
        <el-form-item v-else label="关联项目">
          <span class="readonly-tip">{{ form.relatedMallNames && form.relatedMallNames.length ? form.relatedMallNames.join('，') : '（仅集团层可配置）' }}</span>
        </el-form-item>

        <el-form-item>
          <el-button type="primary" @click="handleSubmit">提交</el-button>
          <el-button @click="handleBack">返回</el-button>
        </el-form-item>
      </el-form>
    </div>
  </div>
</template>

<script lang="ts" setup>
import { ElMessage } from 'element-plus'
import type { FormInstance, FormRules } from 'element-plus'
import { enterpriseDetail, enterpriseSave, enterpriseMallOptions } from '@/api/enterprise'
import { useIndustryType } from '@/utils/useIndustryType'

const route = useRoute()
const router = useRouter()

const isEdit = computed(() => !!route.query.id)
const isGroup = computed(() => !!route.query.mgroupID)
const mallId = computed(() => Number(route.query.mallID || 0))
const groupId = computed(() => Number(route.query.mgroupID || 0))

const formRef = ref<FormInstance>()
const defaultTime = [new Date(2000, 1, 1, 0, 0, 0), new Date(2000, 1, 1, 23, 59, 59)]

const form = reactive<any>({
  id: 0,
  groupId: groupId.value,
  mallId: mallId.value,
  enterpriseName: '',
  creditCode: '',
  industryType: '',
  contactName: '',
  contactPhone: '',
  signStatus: null,
  contractRange: [],
  contractStartTime: '',
  contractEndTime: '',
  enterpriseLevel: null,
  relatedMallIds: [],
  relatedMallNames: [],
  levelChangeRemark: '',
})

// 编辑时记录进入页面时的原始企业等级，用于判断是否发生变更
const originalLevel = ref<number | null>(null)
// 仅在编辑模式下，且当前等级与原始等级不同时展示备注栏
const isLevelChanged = computed(
  () => isEdit.value && originalLevel.value !== null && form.enterpriseLevel !== originalLevel.value,
)

const mallOptions = ref<{ id: number; name: string }[]>([])

// 行业类型选项，通过基础数据接口获取
const { industryOptions, loadIndustryOptions } = useIndustryType()

const validateCreditCode = (_rule: any, value: string, cb: any) => {
  if (!value) return cb(new Error('统一社会信用代码不能为空'))
  if (!/^[0-9A-HJ-NPQRTUWXY]{18}$/.test(value)) return cb(new Error('请输入18位有效的统一社会信用代码'))
  cb()
}
const validatePhone = (_rule: any, value: string, cb: any) => {
  if (!value) return cb()
  if (!/^1[3-9]\d{9}$/.test(value)) return cb(new Error('请输入正确的手机号'))
  cb()
}
const validateLevelRemark = (_rule: any, value: string, cb: any) => {
  if (isLevelChanged.value && !value) return cb(new Error('修改企业等级后请填写变更备注'))
  cb()
}

const rules: FormRules = {
  enterpriseName: [{ required: true, message: '企业名称不能为空', trigger: 'blur' }],
  creditCode: [{ required: true, validator: validateCreditCode, trigger: 'blur' }],
  signStatus: [{ required: true, message: '请选择签约状态', trigger: 'change' }],
  enterpriseLevel: [{ required: true, message: '请选择企业等级', trigger: 'change' }],
  contactPhone: [{ validator: validatePhone, trigger: 'blur' }],
  levelChangeRemark: [{ validator: validateLevelRemark, trigger: 'blur' }],
}

const loadDetail = async () => {
  const { d } = await enterpriseDetail({ id: Number(route.query.id), mallId: mallId.value, groupId: groupId.value })
  const data = d?.data || {}
  Object.assign(form, {
    id: data.id,
    groupId: data.groupId,
    mallId: mallId.value,
    enterpriseName: data.enterpriseName,
    creditCode: data.creditCode,
    industryType: data.industryType,
    contactName: data.contactName,
    contactPhone: data.contactPhone,
    signStatus: data.signStatus,
    contractRange: data.contractStartTime && data.contractEndTime ? [data.contractStartTime, data.contractEndTime] : [],
    contractStartTime: data.contractStartTime,
    contractEndTime: data.contractEndTime,
    enterpriseLevel: data.enterpriseLevel,
    relatedMallIds: data.relatedMallIds || [],
    relatedMallNames: data.relatedMallNames || [],
  })
  // 记录进入编辑页时的原始等级，作为后续判断“是否修改了企业等级”的基准
  originalLevel.value = data.enterpriseLevel ?? null
}

const loadMallOptions = async () => {
  if (!isGroup.value) return
  const { d } = await enterpriseMallOptions({ mallId: mallId.value, groupId: groupId.value })
  // 后端返回结构为 { bizCode, msg, data: [...] }，真正的选项数组在 d.data
  mallOptions.value = d?.data || []
}

const handleSubmit = async () => {
  await formRef.value?.validate()
  if (form.contractRange && form.contractRange.length === 2) {
    form.contractStartTime = form.contractRange[0]
    form.contractEndTime = form.contractRange[1]
  } else {
    form.contractStartTime = null
    form.contractEndTime = null
  }
  // 未修改企业等级时不提交备注，避免生成无意义的等级变更记录
  if (!isLevelChanged.value) {
    form.levelChangeRemark = ''
  }
  const res: any = await enterpriseSave(form)
  console.log('[enterpriseSave] res =', res)
  // 响应拦截器对业务错误（如名称/信用代码重复）只弹出提示、不 reject，需根据返回体判断是否成功；失败时停留在当前页供用户修正
  // 接口层成功(m===1)后还需判断业务码 d.bizCode：仅 bizCode===1 视为业务成功，否则提示 d.msg 并停留在当前页
  const biz = res?.d
  if (res && (res.m === 1 || res.success) && biz && biz.bizCode === 1) {
    ElMessage.success(isEdit.value ? '编辑成功' : '新增成功')
    router.back()
  } else {
    ElMessage.error(biz?.msg || '保存失败')
  }
}

const handleBack = () => router.back()

onMounted(async () => {
  await loadIndustryOptions()
  await loadMallOptions()
  if (isEdit.value) await loadDetail()
})
</script>

<style scoped lang="scss">
.mg-box { padding: 16px; }
.mg-tit-bar { font-size: 18px; font-weight: 600; margin-bottom: 20px; }
.readonly-tip { color: #909399; }
</style>
