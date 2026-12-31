<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{ title }}</div>
      <div class="mg-search-box">
        <el-form ref="searchFormRef" :model="searchForm" label-width="120px" size="large">
          <el-row>
            <el-col :span="8">
              <el-form-item label="券名称：" prop="couponRuleId">
                <el-select
                  v-model="searchForm.couponRuleId"
                  filterable
                  remote
                  placeholder="请输入券名称"
                  :remote-method="remoteSearchCoupon"
                  :loading="loading"
                  clearable
                  @change="handleCouponNameChange"
                >
                  <el-option
                    v-for="item in couponOptions"
                    :key="item.value"
                    :label="item.label"
                    :value="item.value"
                  >
                   <span style="float: left">{{ item.label }}</span>
                    <span
                      style="
                        float: right;
                        color: var(--el-text-color-secondary);
                        font-size: 13px;
                      "
                    >
                      {{ item.ruleNo }}
                    </span>
                  </el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="券模板编号：" prop="couponTemplateCode">
                <el-select
                  v-model="searchForm.couponTemplateCode"
                  filterable
                  remote
                  placeholder="请输入券模板编号"
                  :remote-method="remoteSearchCouponTemplate"
                  :loading="loading"
                  clearable
                  @change="handleCouponTemplateChange"
                >
                  <el-option
                    v-for="item in couponOptions"
                    :key="item.id"
                    :label="item.ruleNo"
                    :value="item.ruleNo"
                  ><span style="float: left">{{ item.ruleNo }}</span>
                    <span
                      style="
                        float: right;
                        color: var(--el-text-color-secondary);
                        font-size: 13px;
                      "
                    >
                      {{ item.label }}
                    </span></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="券规则类型：" prop="ruleType">
                <el-select v-model="searchForm.ruleType" placeholder="全部" clearable size="large">
                  <el-option label="全部" value="" />
                  <el-option label="可叠加券" value="1" />
                  <el-option label="不可叠加券" value="2" />
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row>
            <el-col :span="8">
              <el-form-item label="生效时间：" prop="effectiveTime">
                <el-date-picker
                  v-model="searchForm.effectiveTimes"
                  :value-format="'YYYY-MM-DD HH:mm:ss'"
                  type="datetimerange"
                  range-separator="至"
                  start-placeholder="开始日期"
                  end-placeholder="结束日期"
                  :default-time="defaultTime"
                >
                </el-date-picker>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="创建时间：" prop="createTime">
                <el-date-picker
                  v-model="searchForm.createTimes"
                  :value-format="'YYYY-MM-DD HH:mm:ss'"
                  type="datetimerange"
                  range-separator="至"
                  start-placeholder="开始日期"
                  end-placeholder="结束日期"
                  :default-time="defaultTime"
                >
                </el-date-picker>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="规则状态：" prop="ruleStatus">
                <el-select v-model="searchForm.ruleStatus" placeholder="全部" clearable size="large">
                  <el-option label="全部" value="" />
                  <el-option label="待生效" value="0" />
                  <el-option label="生效中" value="1" />
                  <el-option label="已下架" value="2" />
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
          <el-form-item>
            <el-button size="default" plain type="primary" @click="handleSearch">
              <el-icon><Search /></el-icon>查询</el-button
            >
          </el-form-item>
        </el-form>
      </div>
      <div class="mg-operation-box">
        <el-button plain type="primary" @click="showConfigInfo">
          <el-icon><InfoFilled /></el-icon>配置说明
        </el-button>
        <el-button plain type="primary" @click="addRule" >
          <el-icon><Plus /></el-icon>新增规则
        </el-button>
        <el-button plain type="primary" @click="goToVerifyOrder"  v-if="checkPermission('couponVerificationOrderList')">
          <el-icon><View /></el-icon>券核销订单
        </el-button>
      </div>
      <div class="mg-result-box">
        <el-table :data="ruleDataList.data" ref="multipleTable" stripe>
          <el-table-column label="规则ID" prop="id" width="70"></el-table-column>
          <el-table-column label="券模板编号" prop="couponTemplateCode" width="180"></el-table-column>
          <el-table-column label="券标题" prop="couponTitle" width="200"></el-table-column>
          <el-table-column label="规则类型" width="110">
            <template #default="scope">
              <el-tag v-if="scope.row.ruleType == 1" type="success">可叠加券</el-tag>
              <el-tag v-else-if="scope.row.ruleType == 2" type="info">不可叠加券</el-tag>
            </template>
          </el-table-column>
          <el-table-column label="抵扣条件" width="80">
            <template #default="scope">
              {{ formatAmount(scope.row.deductionCondition) }}
            </template>
          </el-table-column>
          <el-table-column label="抵扣金额" width="80">
            <template #default="scope">
              {{ formatAmount(scope.row.deductionAmount) }}
            </template>
          </el-table-column>
          <el-table-column label="单笔最多可用张数" width="140">
            <template #default="scope">
              {{ scope.row.maxUsagePerOrder==0?'不限制':scope.row.maxUsagePerOrder }}
            </template>
          </el-table-column>
          <el-table-column label="生效时间" width="160">
            <template #default="scope">
              {{ scope.row.effectiveTimeStart }}<br />
              {{ scope.row.effectiveTimeEnd }}
            </template>
          </el-table-column>
          <el-table-column label="规则状态" width="90">
            <template #default="scope">
              <el-tag v-if="scope.row.ruleStatus == 0" type="info">待生效</el-tag>
              <el-tag v-else-if="scope.row.ruleStatus == 1" type="success">生效中</el-tag>
              <el-tag v-else type="info">已下架</el-tag>
            </template>
          </el-table-column>
          <el-table-column label="创建时间" width="160">
            <template #default="scope">
              {{ scope.row.createTime }}
            </template>
          </el-table-column>
          <el-table-column label="操作人/操作时间" width="160">
            <template #default="scope">
              {{ scope.row.updator }}<br />
              {{ scope.row.updateTime }}
            </template>
          </el-table-column>
          <el-table-column fixed="right" label="操作" min-width="100">
            <template #default="scope">
              <el-button link type="primary" size="small" @click="editRule(scope.row.id)">
                <el-icon><Edit /></el-icon>编辑
              </el-button>
            </template>
          </el-table-column>
        </el-table>
      </div>
      <div class="mg-pagination-box">
        <el-pagination v-model:current-page="ruleDataList.pageIndex" v-model:page-size="ruleDataList.pageSize"
            :page-sizes="[5,20, 30, 50, 100]"  :disabled="disabled" :background="background"
            layout="total, sizes, prev, pager, next, jumper" :total="ruleDataList.totalCount" @size-change="handleSizeChange"
            @current-change="handleCurrentChange" />
      </div>
    </div>
  </div>
  
  <!-- 新增规则弹框 -->
  <el-dialog
    v-model="addRuleDialogVisible"
    title="新增券核销规则"
    width="800px"
    :before-close="handleDialogClose"
  >
    <el-form ref="ruleFormRef" :model="ruleForm" label-width="140px" size="default">
      <el-form-item>
        <el-button type="primary" @click="showCouponPage()">选择券</el-button>
      </el-form-item>
      
      <div v-show="showCouponSelector">
        <el-form-item label="券模板编号：" prop="couponTemplateCode" required>
          <el-input v-model="ruleForm.couponTemplateCode" disabled placeholder="" />
        </el-form-item>
        <el-form-item label="券标题：" prop="couponTitle">
          <el-input v-model="ruleForm.couponTitle" disabled placeholder="" />
        </el-form-item>
        <el-form-item label="券抵扣条件：" prop="deductionCondition">
          <el-input v-model="ruleForm.deductionCondition" disabled placeholder="" />
        </el-form-item>
        <el-form-item label="券抵扣金额：" prop="deductionAmount">
          <el-input v-model="ruleForm.deductionAmount" disabled placeholder="" />
        </el-form-item>
        <el-form-item label="生效时间：" prop="effectiveTime">
          <el-date-picker
            v-model="ruleForm.effectiveTime"
            type="datetimerange"
            range-separator="至"
            start-placeholder="开始时间"
            end-placeholder="结束时间"
            :default-time="defaultTime"
            :value-format="'YYYY-MM-DD HH:mm:ss'"
          />
        </el-form-item>
        <el-form-item label="是否可叠加：" prop="ruleType">
          <el-radio-group v-model="ruleForm.ruleType">
            <el-radio :label="1">可叠加券</el-radio>
            <el-radio :label="2">不可叠加券</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item label="单笔最大可用张数：" prop="maxUsagePerOrder">
          <el-input-number
            v-model="ruleForm.maxUsagePerOrder"
            :min="0"
            :precision="0"
            :controls="true"
            placeholder="不填或者填写0表示不限制"
            style="width: 40%;"
          />
          <div style="color: #909399; font-size: 14px; line-height: 1.5;padding-left:8px; margin-top: 5px;">不填或者填写0表示不限制</div>
          
        </el-form-item>
        
      </div>
    </el-form>
    <template #footer>
      <span class="dialog-footer">
        <el-button @click="addRuleDialogVisible = false">取消</el-button>
        <el-button type="primary" @click="submitRuleForm">确认</el-button>
      </span>
    </template>
  </el-dialog>
  
  <!-- 券选择组件 -->
  <CouponIframe ref="couponIframeRef" :selectData="[]" @confirm="handleCouponConfirm" />
</template>
<script lang="ts" setup>
import { Search, View, Edit, Plus, Switch, InfoFilled } from '@element-plus/icons-vue'
import { couponRuleDataList } from '@/api/common'
import { couponVerificationRuleList, addCouponVerificationRule,getCouponVerificationRule } from '@/api/pos'
import { ref, onMounted, computed } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import store from '@/stores'
import { ElMessageBox, ElMessage } from 'element-plus'
import { debounce } from 'lodash-es'
import CouponIframe from '@/components/coupon-iframe/index.vue'

const loading = ref(false)
const couponOptions = ref([])


let goToVerifyOrder = () => {
  // 跳转到券核销规则管理页面
  router.push({
    name: 'coupon-verificationOrder',
    query: {
      mallId: mallId,
    },
  })
}

const route = useRoute()
const router = useRouter()
let mallId: number = store.getters.mallId
const title = ref(route.meta.title)

// 格式化金额
const formatAmount = (amount) => {
  if (!amount && amount !== 0) return '-'
  
  // 转换为数字
  const num = parseFloat(amount)
  if (isNaN(num)) return amount
  
  // 检查小数位数
  const decimalPlaces = (num.toString().split('.')[1] || '').length
  
  // 如果大于两位小数，四舍五入保留两位
  if (decimalPlaces > 2) {
    return num.toFixed(2)
  }
  
  // 否则原样返回
  return num.toString()
}

let defaultTime = [new Date(2000, 1, 1, 0, 0, 0), new Date(2000, 1, 1, 23, 59, 59)]

// 显示配置说明
const showConfigInfo = () => {
  ElMessageBox.alert(
    `<div style="text-align: left;">
      <h3>规则配置说明：</h3>
      <p>1.券规则配置仅支持基于商户核销的代金券进行规则配置；</p>
      <p>2.可叠加券指的是不同券模板规则的券可用于同一笔订单；</p>
      <p>3.单个券模板同一时间点仅支持生效于一个使用规则类型；</p>
      <p>4.未进行规则配置的券模板，在POS发起券查询及核销时默认受单笔单张不可叠加的限制核销；用户券在有效期但配置的规则不在有效期，默认按单笔单张不可叠加限制核销；</p>
      <p>5.可叠加券配置下所有券模板可同时抵扣于同一笔订单，无最大可叠加张数限制，仅在核销环节校验组合抵扣金额是否超过订单金额；</p>
      <p>6.单笔订单的最大累计可用券计算，根据券使用门槛叠加计算判断，实际是否以最大可组合金额抵用以POS端操作发起为准。</p>
    </div>`,
    '规则配置说明',
    {
      dangerouslyUseHTMLString: true,
      confirmButtonText: '确定',
      customClass: 'config-info-dialog'
    }
  )
}

let editRule = async (id) => {
  // 编辑规则的逻辑，可以根据需要实现
  console.log('编辑规则', id)
   const res: any = await getCouponVerificationRule({id:id})
if (res.m === 1 && res.d.bizCode == 1) {
      res.d.data.effectiveTime = [res.d.data.effectiveTimeStart,res.d.data.effectiveTimeEnd]
      ruleForm.value = res.d.data
      addRuleDialogVisible.value = true
      showCouponSelector.value=true
    } else {
      ElMessage({
      type: 'error',
      message: res.d.msg,
      })
    }
}

// 券选择相关
const showCouponSelector = ref(false)
const couponIframeRef = ref(null)

// 打开券选择页面
const showCouponPage = () => {
  couponIframeRef.value?.showData(mallId)
}

// 处理券选择确认事件
const handleCouponConfirm = (data) => {
  console.log('选中的券数据:', data)
  
  // 将选中的券信息填充到表单中
  ruleForm.value.couponTemplateId = data.id
  ruleForm.value.couponTemplateCode = data.ruleNo
  ruleForm.value.deductionCondition = data.deductible
  ruleForm.value.couponTitle = data.name
  ruleForm.value.deductionAmount = data.reduceMoney||0 // 券抵扣金额
  // 显示券选择区域
  showCouponSelector.value = true
}

// 新增规则弹框相关
const addRuleDialogVisible = ref(false)
const ruleFormRef = ref()
const ruleForm = ref({
  id:0,
  couponTemplateId:0,
  couponTemplateCode: '',
    couponTitle: '',
    deductionCondition: '',
    deductionAmount: '',
    ruleType: 1,
    maxUsagePerOrder: '',
    effectiveTime: []
})

// 打开新增规则弹框
const addRule = () => {
  // 重置表单
  ruleForm.value = {
    id:0,
    couponTemplateId:0,
    couponTemplateCode: '',
    couponTitle: '',
    deductionCondition: '',
    deductionAmount: '',
    ruleType: 1,
    maxUsagePerOrder: '',
    effectiveTime: []
  }
  showCouponSelector.value = false
  addRuleDialogVisible.value = true
}

// 关闭对话框
const handleDialogClose = () => {
  addRuleDialogVisible.value = false
}

// 提交表单
const submitRuleForm = async () => {
  // 这里可以添加表单验证逻辑
  if (!ruleForm.value.couponTemplateCode) {
    ElMessageBox.alert('请选择券', '提示', {
      confirmButtonText: '确定'
    })
    return
  }
  
  if (!ruleForm.value.effectiveTime || ruleForm.value.effectiveTime.length !== 2) {
    ElMessageBox.alert('请选择生效时间', '提示', {
      confirmButtonText: '确定'
    })
    return
  }
  
  // 处理表单数据
  const params = {
    MallID: mallId,
    id:ruleForm.value.id,
    couponTemplateID: ruleForm.value.couponTemplateId,
    couponTemplateCode: ruleForm.value.couponTemplateCode,
    couponTitle: ruleForm.value.couponTitle,
    deductionCondition: ruleForm.value.deductionCondition,
    deductionAmount: ruleForm.value.deductionAmount,
    ruleType: ruleForm.value.ruleType,
    maxUsagePerOrder: ruleForm.value.maxUsagePerOrder || 0,
    effectiveStartTime: ruleForm.value.effectiveTime[0],
    effectiveEndTime: ruleForm.value.effectiveTime[1]
  }
  
  console.log('提交新增规则表单', params)
  
  try {
    // 调用API保存数据
    const res: any = await addCouponVerificationRule(params)
    if (res.m === 1 && res.d.bizCode == 1) {
      ElMessage({
      type: 'success',
      message: "添加券规则成功",
    })
      // 关闭弹框
      addRuleDialogVisible.value = false
      
      // 刷新列表
      await loadDataList()
    } else {
      ElMessage({
      type: 'error',
      message: res.d.msg || '添加规则失败',
      })
    }
  } catch (error) {
    ElMessage({
      type: 'error',
      message: '添加规则出错，请稍后重试',
      })
  }
}

const searchForm = ref({
  couponRuleId: null,
  couponTemplateCode: null,
  ruleType: null,
  effectiveTimes: null,
  createTimes: null,
  ruleStatus: null,
})

const ruleDataList = ref({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
})

let loadDataList = async () => {
  // 处理日期范围
  let params: any = { ...searchForm.value }
  if (params.createTimes && params.createTimes.length === 2) {
    params.createStartTime = params.createTimes[0]
    params.createEndTime = params.createTimes[1]
    delete params.createTimes
  }
  
  if (params.effectiveTimes && params.effectiveTimes.length === 2) {
    params.effectiveStartTime = params.effectiveTimes[0]
    params.effectiveEndTime = params.effectiveTimes[1]
    delete params.effectiveTimes
  }

  const res: any = await couponVerificationRuleList({
    MallID: mallId,
    pageIndex: ruleDataList.value.pageIndex,
    pageSize: ruleDataList.value.pageSize,
    couponTitle: params.couponTitle,
    couponRuleId:params.couponRuleId,
    couponTemplateCode: params.couponTemplateCode,
    ruleType: params.ruleType,
    createStartTime: params.createStartTime,
    createEndTime: params.createEndTime,
    effectiveStartTime: params.effectiveStartTime,
    effectiveEndTime: params.effectiveEndTime,
    ruleStatus: params.ruleStatus,
  })
  if (res.m === 1 && res.d.bizCode == 1) {
    const result = res.d.data ? res.d.data : {}
    ruleDataList.value = Object.assign(ruleDataList.value, {
      data: result.data,
      totalCount: result.totalCount ? result.totalCount : 0,
    })
  } else {
    ruleDataList.value = Object.assign(ruleDataList.value, {
      data: [],
      totalCount: 0,
      loading: false,
    })
  }
  console.log(ruleDataList.value)
}

let handleSearch = async () => {
  ruleDataList.value.pageIndex = 1
  await loadDataList()
}

onMounted(async () => {
  await loadDataList()
})

// 分页
const background = ref(false)
const disabled = ref(false)

const handleSizeChange = async (val: number) => {
  console.log(`${val} items per page`)
  ruleDataList.value.pageSize = val
  ruleDataList.value.pageIndex = 1
  await loadDataList()
}
const handleCurrentChange = async (val: number) => {
  console.log(`current page: ${val}`)
  ruleDataList.value.pageIndex = val
  await loadDataList()
}

const remoteSearchCoupon = debounce(async (query) => {
  if (query !== '') {
    loading.value = true
    try {
      const res = await couponRuleDataList({ Name: query,Type:"1",Verification:3 })
      if (res.m === 1 && res.d.bizCode === 1) {
        couponOptions.value = res.d.data.map(item => ({
          id: item.id,
          value: item.id,
          ruleNo:item.ruleNo,
          label: item.name
        }))
        console.log(couponOptions.value)
      } else {
        ElMessage.error(res.d.msg || '获取券名称列表失败')
      }
    }finally {
      loading.value = false
    }
  } else {
    couponOptions.value = []
  }
}, 200)

const remoteSearchCouponTemplate = debounce(async (query) => {
  if (query !== '') {
    loading.value = true
    try {
      const res = await couponRuleDataList({ RuleNo: query,Type:"1",Verification:3 })
      if (res.m === 1 && res.d.bizCode === 1) {
        couponOptions.value = res.d.data.map(item => ({
          id: item.id,
          value: item.id,
          ruleNo:item.ruleNo,
          label: item.name
        }))
      }
    }finally {
      loading.value = false
    }
  } else {
    couponOptions.value = []
  }
}, 200)

const handleCouponNameChange = (value) => {
  const selectedCoupon = couponOptions.value.find(item => item.value === value)
  if (selectedCoupon) {
    searchForm.value.couponTemplateCode = selectedCoupon.ruleNo
  } else {
    searchForm.value.couponTemplateCode = null
  }
}

const handleCouponTemplateChange = (value) => {
  const selectedTemplate = couponOptions.value.find(item => item.ruleNo === value)
  if (selectedTemplate) {
    searchForm.value.couponRuleId = selectedTemplate.id
  } else {
    searchForm.value.couponRuleId = null
  }
}
</script>
<style lang="scss">
.mt10 {
  margin-top: 16px;
}

.config-info-dialog {
  max-width: 800px;
  
  p {
    margin: 10px 0;
    line-height: 1.5;
  }
}
</style>
