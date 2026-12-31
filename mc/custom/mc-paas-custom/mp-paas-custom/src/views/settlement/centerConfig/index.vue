<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar" >
        <span>{{ title }}</span>
        <el-button plain type="primary" @click="goToChangeRecord" style="float: right;">
          结算中心变更记录
        </el-button>
      </div>
      
      <!-- 全局配置 -->
      <div class="config-section">
        <div class="section-title">全局配置</div>
        <el-form :model="globalConfig" label-width="120px" size="large">
          <el-row>
            <el-col :span="12">
              <el-form-item label="结算周期：">
                <div class="input-with-unit">
                  <el-input-number
                    v-model="globalConfig.settlementCycle"
                    :min="0"
                    :max="24"
                    :step="1"
                    :precision="0"
                    controls-position="right"
                  />
                  <span class="unit">个月进行结算</span>
                </div>
              </el-form-item>
            </el-col>
            <el-col :span="12">
              <el-form-item label="公允值：">
                <div class="input-with-unit">
                  <span class="prefix">1积分=</span>
                  <el-input-number
                    v-model="globalConfig.fairValue"
                    :min="0.0001"
                    :step="0.0001"
                    :precision="4"
                    controls-position="right"
                  />
                  <span class="unit">RMB</span>
                </div>
              </el-form-item>
            </el-col>
          </el-row>
        </el-form>
      </div>
      
      <el-divider />
      
      <!-- 结算中心信息 -->
      <div class="config-section">
        <div class="section-title">结算中心信息</div>
        <el-form
          ref="configFormRef"
          :model="centerInfo"
          :rules="configRules"
          label-width="300px"
          size="large"
        >
          <el-row>
            <el-col :span="14">
              <el-form-item label="积分结算中心名称：" prop="centerName">
                <el-input
                  v-model="centerInfo.centerName"
                  placeholder="请输入积分结算中心名称"
                  maxlength="30"
                  show-word-limit
                />
              </el-form-item>
            </el-col>
          </el-row>
          <el-row>
            <el-col :span="14">
              <el-form-item label="公司名称：" prop="companyName">
                <el-input
                  v-model="centerInfo.companyName"
                  placeholder="请输入公司名称"
                  maxlength="30"
                  show-word-limit
                />
              </el-form-item>
            </el-col>
          </el-row>
          <el-row>
            <el-col :span="14">
              <el-form-item label="纳税人识别号：" prop="taxpayerId">
                <el-input
                  v-model="centerInfo.taxpayerId"
                  placeholder="请输入纳税人识别号"
                  maxlength="30"
                  show-word-limit
                />
              </el-form-item>
            </el-col>
          </el-row>
          <el-row>
            <el-col :span="14">
              <el-form-item label="税务登记地址：" prop="taxAddress">
                <el-input
                  v-model="centerInfo.taxAddress"
                  placeholder="请输入税务登记地址"
                  maxlength="30"
                  show-word-limit
                />
              </el-form-item>
            </el-col>
          </el-row>
          <el-row>
            <el-col :span="14">
              <el-form-item label="电话号码：" prop="phoneNumber">
                <el-input
                  v-model="centerInfo.phoneNumber"
                  placeholder="请输入电话号码"
                  maxlength="30"
                  show-word-limit
                />
              </el-form-item>
            </el-col>
          </el-row>
          <el-row>
            <el-col :span="14">
              <el-form-item label="开户银行：" prop="bankName">
                <el-input
                  v-model="centerInfo.bankName"
                  placeholder="请输入开户银行"
                  maxlength="30"
                  show-word-limit
                />
              </el-form-item>
            </el-col>
          </el-row>
          <el-row>
            <el-col :span="14">
              <el-form-item label="银行账号：" prop="bankAccount">
                <el-input
                  v-model="centerInfo.bankAccount"
                  placeholder="请输入银行账号"
                  maxlength="30"
                  show-word-limit
                />
              </el-form-item>
            </el-col>
          </el-row>
        </el-form>
      </div>
      
      <!-- 底部按钮 -->
      <div class="footer-buttons">
        <!-- <el-button @click="goBack">返回</el-button> -->
        <el-button type="primary" @click="saveConfig">保存</el-button>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import type { FormInstance, FormRules } from 'element-plus'
import { getSettlementCenterInfo, updateSettlementCenter } from '@/api/settlement'
import { ElMessage } from 'element-plus'

const router = useRouter()
const route = useRoute()
const title = ref(route.meta.title)

const configFormRef = ref<FormInstance>()

// 全局配置
const globalConfig = reactive({
  settlementCycle: 0, // 结算周期（月）
  fairValue: 0.0001// 积分公允值（1积分=?RMB）
})

// 结算中心信息
const centerInfo = reactive({
  centerName: '', // 积分结算中心名称
  companyName: '', // 公司名称
  taxpayerId: '', // 纳税人识别号
  taxAddress: '', // 税务登记地址
  phoneNumber: '', // 电话号码
  bankName: '', // 开户银行名称
  bankAccount: '' // 银行账号
})

// 表单验证规则
const configRules = reactive<FormRules>({
  centerName: [
    { required: true, message: '请输入积分结算中心名称', trigger: 'blur' },
    { max: 30, message: '积分结算中心名称不能超过30个字', trigger: 'blur' }
  ],
  companyName: [
    { required: true, message: '请输入公司名称', trigger: 'blur' },
    { max: 30, message: '公司名称不能超过30个字', trigger: 'blur' }
  ],
  taxpayerId: [
    { required: true, message: '请输入纳税人识别号', trigger: 'blur' },
    { max: 30, message: '纳税人识别号不能超过30个字', trigger: 'blur' }
  ],
  taxAddress: [
    { required: true, message: '请输入税务登记地址', trigger: 'blur' },
    { max: 30, message: '税务登记地址不能超过30个字', trigger: 'blur' }
  ],
  phoneNumber: [
    { required: true, message: '请输入电话号码', trigger: 'blur' },
    { max: 30, message: '电话号码不能超过30个字', trigger: 'blur' }
  ],
  bankName: [
    { required: true, message: '请输入开户银行', trigger: 'blur' },
    { max: 30, message: '开户银行不能超过30个字', trigger: 'blur' }
  ],
  bankAccount: [
    { required: true, message: '请输入银行账号', trigger: 'blur' },
    { max: 30, message: '银行账号不能超过30个字', trigger: 'blur' }
  ]
})

// 跳转到变更记录页面
const goToChangeRecord = () => {
  // 根据路由规则，路径应该是 settlement/centerChangeRecord
  router.push('/a/paas-custom/settlement/centerChangeRecord')
}

// 返回上一页
const goBack = () => {
  router.back()
}

// 保存配置
const saveConfig = async () => {
  if (!configFormRef.value) return
  await configFormRef.value.validate(async (valid) => {
    if (valid) {
      try {
        // 验证全局配置
        if (globalConfig.settlementCycle < 0 || globalConfig.settlementCycle > 24) {
          ElMessage.error('结算周期必须在0-24之间')
          return
        }
        if (globalConfig.fairValue <= 0) {
          ElMessage.error('公允值必须大于0')
          return
        }
        // 验证输入长度
        const fields = ['centerName', 'companyName', 'taxpayerId', 'taxAddress', 'phoneNumber', 'bankName', 'bankAccount']
        for (const field of fields) {
          if (centerInfo[field as keyof typeof centerInfo].length > 30) {
            ElMessage.error(`${getFieldName(field)}不能超过30个字`)
            return
          }
        }
        // 构建请求数据 - 根据接口文档
        const requestData = {
          groupId: 0, // 集团ID，根据实际情况调整
          centerName: centerInfo.centerName,
          companyName: centerInfo.companyName,
          taxpayerId: centerInfo.taxpayerId,
          taxAddress: centerInfo.taxAddress,
          phoneNumber: centerInfo.phoneNumber,
          bankName: centerInfo.bankName,
          bankAccount: centerInfo.bankAccount,
          settlementCycle: globalConfig.settlementCycle,
          fairValue: globalConfig.fairValue
        }
        const response: any = await updateSettlementCenter(requestData)
        // 根据接口文档，成功响应格式为 { m: 1, d: { bizCode: 1, data: number } }
        if (response?.m === 1 && response?.d?.bizCode === 1) {
          await loadConfigData()
          ElMessage.success('配置保存成功')
        } else {
          ElMessage.error(response?.d?.msg || '保存失败')
        }
      } catch (error) {
        console.error('保存配置失败:', error)
        ElMessage.error('保存失败，请重试')
      }
    }
  })
}

// 获取字段中文名
const getFieldName = (field: string): string => {
  const fieldNames: Record<string, string> = {
    centerName: '积分结算中心名称',
    companyName: '公司名称',
    taxpayerId: '纳税人识别号',
    taxAddress: '税务登记地址',
    phoneNumber: '电话号码',
    bankName: '开户银行',
    bankAccount: '银行账号'
  }
  return fieldNames[field] || field
}

// 加载配置数据
const loadConfigData = async () => {
  try {
    // 构建请求参数 - 根据接口文档，groupId是可选参数
    const requestData = {
      groupId: 0 // 默认值，可根据实际情况调整
    }
    // 调用获取结算中心信息接口
    const response: any = await getSettlementCenterInfo(requestData)
    // 检查响应结构
    if (response?.m === 1 && response?.d?.bizCode === 1 && response?.d?.data) {
      const data = response.d.data
      // 填充表单数据
      centerInfo.centerName = (data.centerName || '')
      centerInfo.companyName = (data.companyName || '')
      centerInfo.taxpayerId = (data.taxpayerId || '')
      centerInfo.taxAddress = (data.taxAddress || '')
      centerInfo.phoneNumber = (data.phoneNumber || '')
      centerInfo.bankName = (data.bankName || '')
      centerInfo.bankAccount = (data.bankAccount || '')
      // 填充全局配置，确保数值在有效范围内
      globalConfig.settlementCycle = Math.max(0, Math.min(24, data.settlementCycle || 0))
      globalConfig.fairValue = Math.max(0.0001, data.fairValue || 0.0001)
    } else {
      ElMessage.error(response?.d?.msg || '加载配置失败')
    }
  } catch (error) {
    console.error('加载配置数据失败:', error)
    ElMessage.error('加载配置失败，请重试')
  }
}

// 页面初始化
onMounted(async () => {
  await loadConfigData()
})
</script>

<style>
body {
  margin: 0;
}
</style>
<style scoped>
.mg-tit-bar {
  align-items: center;
}
.config-section {
  background: #fff;
  padding: 20px;
  margin-bottom: 16px;
  border-radius: 4px;
}

.section-title {
  font-size: 16px;
  font-weight: bold;
  margin-bottom: 20px;
  color: #333;
}

.input-with-unit {
  display: flex;
  align-items: center;
  gap: 8px;
}

.unit {
  color: #909399;
  font-size: 14px;
}

.prefix {
  color: #909399;
  font-size: 14px;
}

.footer-buttons {
  background: #fff;
  padding: 20px;
  border-radius: 4px;
  text-align: center;
  margin-top: 16px;
}

.footer-buttons .el-button {
  margin: 0 10px;
  margin-left: 160px;
}
</style>