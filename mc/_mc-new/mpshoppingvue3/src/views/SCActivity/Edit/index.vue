<template>
  <el-card >
    <!-- 提示信息 -->
    <el-alert
      title="补差比例说明：若配置70%，则优惠金额由商场补贴70%，由商户自行承担30%"
      type="info"
      :closable="true"
      show-icon
      style="margin-bottom: 20px"
    />

    <h3>补差设置</h3>
    <el-divider />

    <el-form ref="formRef" :model="form" :rules="rules" label-width="150px">
      <!-- 补差优惠项 -->
      <el-form-item label="补差优惠项" prop="RefType" required>
        <el-row :gutter="20">
          <el-col :span="8">
            <el-select
              v-model="form.RefType"
              placeholder="请选择"
              style="width: 300px"
              :disabled="isReadOnly"
              @change="handleRefTypeChange"
            >
              <el-option label="请选择" :value="0" />
              <el-option label="优惠券" :value="1" />
              <el-option label="满减满折" :value="3" />
              <el-option label="秒杀" :value="2" />
              <el-option label="拼团" :value="4" />
              <el-option label="勋章" :value="5" />
              <el-option label="积分抵现" :value="6" />
              <el-option label="会员权益" :value="7" />
            </el-select>
          </el-col>
          <el-col :span="8">
            <el-select
              v-model="form.RefID"
              placeholder="请选择"
              style="width: 400px;margin-left: 50px;"
              :disabled="isReadOnly || form.RefType === 0"
              filterable
              @change="handleRefIDChange"
            >
              <el-option label="请选择" :value="0" />
              <el-option
                v-for="item in refList"
                :key="item.RefID"
                :label="item.RefName"
                :value="item.RefID"
              />
            </el-select>
          </el-col>
        </el-row>
      </el-form-item>

      <!-- 补差活动有效期 -->
      <el-form-item label="补差活动有效期" required>
        <el-date-picker
          v-model="form.ActivityStartTime"
          type="datetime"
          placeholder="补差活动开始时间"
          value-format="YYYY-MM-DD HH:mm:ss"
          format="YYYY-MM-DD HH:mm:ss"
          :disabled="isReadOnly"
          style="width: 250px"
          clearable
        />
        <span style="margin: 0 10px">至</span>
        <el-date-picker
          v-model="form.ActivityEndTime"
          type="datetime"
          placeholder="补差活动结束时间"
          value-format="YYYY-MM-DD HH:mm:ss"
          format="YYYY-MM-DD HH:mm:ss"
          :disabled="isReadOnly"
          style="width: 250px"
          clearable
        />
      </el-form-item>

      <!-- 商场补差比例 -->
      <el-form-item label="商场补差比例" required>
        <el-radio-group v-model="form.SCRateType" :disabled="isReadOnly" @change="handleRateTypeChange">
          <div style="display: flex; flex-direction: column; gap: 10px">
            <el-radio :value="1">
              统一按
              <el-input-number
                v-model="form.SCMallRate"
                :min="0"
                :max="100"
                :precision="2"
                :disabled="isReadOnly"
                style="width: 120px; margin: 0 8px"
              />
              %补差
            </el-radio>
            <!-- 优惠券、积分抵现：分商户配置 -->
            <el-radio v-show="showShopRadio" :value="2">分商户配置</el-radio>
            <!-- 秒杀、拼团分规格配置 -->
            <el-radio v-show="showSkuRadio" :value="3">分规格配置</el-radio>
            <!-- 满减、勋章、会员权益：分商户/规格配置 -->
            <el-radio v-show="showShopAndSkuRadio" :value="4">分商户/规格配置</el-radio>
          </div>
        </el-radio-group>
      </el-form-item>
    </el-form>

    <!-- 比例配置区域 -->
    <template v-if="showRateConfig">
      <el-divider />
      <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 10px">
        <h3 style="margin: 0"><span style="color: red">*</span> 比例配置</h3>
        <el-button v-if="!isReadOnly" type="primary" plain size="small" @click="batchUpdateVisible = true">
          批量修改比例
        </el-button>
      </div>

      <!-- 满减/勋章/会员权益 双Tab切换：商户配置 / 规格配置 -->
      <template v-if="form.SCRateType === 4">
        <el-tabs v-model="shopOrSkuTab">
          <el-tab-pane label="商户配置" name="shop" />
          <el-tab-pane label="规格配置" name="sku" />
        </el-tabs>
      </template>

      <!-- 商户比例配置表格 -->
      <el-table
        v-if="showShopTable"
        v-loading="rateLoading"
        :data="shopRateList"
        border
        style="width: 100%"
      >
        <el-table-column prop="ID" label="商户ID" width="120" />
        <el-table-column prop="Name" label="商户名称" min-width="200" />
        <el-table-column label="补差比例(%)" width="200">
          <template #default="{ row }">
            <el-input-number
              v-model="row.Rate"
              :min="0"
              :max="100"
              :precision="2"
              :disabled="isReadOnly"
              style="width: 150px"
            />
          </template>
        </el-table-column>
      </el-table>

      <!-- SKU比例配置表格（秒杀/拼团/满减规格Tab） -->
      <el-table
        v-if="showSkuTable"
        v-loading="rateLoading"
        :data="skuRateList"
        border
        style="width: 100%"
      >
        <el-table-column type="index" label="序号" width="60" />
        <el-table-column prop="ShopID" label="商户ID" width="100" />
        <el-table-column prop="ShopName" label="商户名称" min-width="120" />
        <el-table-column prop="ProductName" label="商品名称" min-width="120" />
        <el-table-column prop="PropertyValueNames" label="规格" min-width="120" />
        <el-table-column prop="SumPrice" label="销售价" width="100" />
        <el-table-column v-if="form.RefType === 2" prop="SeckillPrice" label="秒杀价" width="100" />
        <el-table-column v-if="form.RefType === 4" prop="GroupPriceDesc" label="拼团价" width="100" />
        <el-table-column label="补差比例(%)" width="180">
          <template #default="{ row }">
            <el-input-number
              v-model="row.Rate"
              :min="0"
              :max="100"
              :precision="2"
              :disabled="isReadOnly"
              style="width: 150px"
            />
          </template>
        </el-table-column>
      </el-table>

      <el-empty v-if="!rateLoading && shopRateList.length === 0 && skuRateList.length === 0" description="暂无数据" />
    </template>

    <!-- 底部操作按钮 -->
    <el-divider />
    <el-form-item label-width="150px">
      <el-button
        v-if="checkPermission('SCActivityEdit') && !isReadOnly"
        type="primary"
        :loading="saving"
        @click="handleSave"
      >
        保存
      </el-button>
    </el-form-item>
  </el-card>

  <!-- 批量修改弹框 -->
  <UpdateAllRateDialog
    v-model:visible="batchUpdateVisible"
    @confirm="handleBatchUpdateRate"
  />
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted, watch } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import dayjs from 'dayjs'
import store from '@/store'
import {
  SCActivityGetDetailAPI,
  SCActivitySaveAPI,
  SCActivityGetRefListAPI,
  SCActivityGetRefShopListAPI,
} from './api'
import type {
  SCRefListModel,
  SCRefShopModel,
  SCRefSkuModel,
  SCActivityEditForm,
} from './etypes'
import { RefType, SCRateType } from './etypes'
import UpdateAllRateDialog from './components/UpdateAllRateDialog.vue'
import checkPermission from '@/utils/permission'

defineOptions({ name: 'SCActivityEdit' })

const router = useRouter()
const route = useRoute()

const formRef = ref()
const isReadOnly = ref(false)
const saving = ref(false)
const rateLoading = ref(false)
const batchUpdateVisible = ref(false)
const shopOrSkuTab = ref('shop')

// 表单数据
const form = reactive<SCActivityEditForm>({
  ID: 0,
  MallID: store.getters.mallId,
  RefType: 0,
  RefID: 0,
  ActivityStartTime: '',
  ActivityEndTime: '',
  SCRateType: 1,
  SCMallRate: 100,
  SCShopRateList: [],
  SCSkuRateList: [],
})

// 引用列表
const refList = ref<SCRefListModel[]>([])

// 比例配置列表
const shopRateList = ref<SCRefShopModel[]>([])
const skuRateList = ref<SCRefSkuModel[]>([])

// 表单校验规则
const rules = {
  RefType: [{ required: true, message: '请选择补差优惠项', trigger: 'change' }],
}

// 计算属性：根据RefType显示不同的Radio选项
const showShopRadio = computed(() => {
  // 优惠券(1)、积分抵现(6): 显示分商户配置
  return ![2, 3, 4, 5, 7].includes(form.RefType)
})

const showSkuRadio = computed(() => {
  // 秒杀(2)、拼团(4): 显示分规格配置
  return [2, 4].includes(form.RefType)
})

const showShopAndSkuRadio = computed(() => {
  // 满减(3)、勋章(5)、会员权益(7): 显示分商户/规格配置
  return [3, 5, 7].includes(form.RefType)
})

// 是否显示比例配置区域
const showRateConfig = computed(() => {
  return form.SCRateType !== 1 && form.RefID > 0
})

// 是否显示商户比例表格
const showShopTable = computed(() => {
  if (form.SCRateType === 2) return true
  if (form.SCRateType === 4 && shopOrSkuTab.value === 'shop') return true
  return false
})

// 是否显示SKU比例表格
const showSkuTable = computed(() => {
  if (form.SCRateType === 3) return true
  if (form.SCRateType === 4 && shopOrSkuTab.value === 'sku') return true
  return false
})

// 补差优惠项变化
const handleRefTypeChange = async () => {
  form.RefID = 0
  form.SCRateType = 1 // 默认按商场补差
  shopRateList.value = []
  skuRateList.value = []

  if (form.RefType === 0) {
    refList.value = []
    return
  }

  try {
    const res = await SCActivityGetRefListAPI({
      MallID: form.MallID,
      RefType: form.RefType,
    })
    if (res?.Code === 1) {
      refList.value = res.Data || []
    } else {
      ElMessage.error(res?.Message || '获取补差优惠项失败')
    }
  } catch {
    ElMessage.error('获取补差优惠项失败，请重试!')
  }
}

// 切换活动
const handleRefIDChange = () => {
  loadRateItems()
}

// 切换补差比例类型
const handleRateTypeChange = () => {
  loadRateItems()
}

// 加载比例配置列表
const loadRateItems = async () => {
  // 按商场统一配置，或未选择活动时不展示
  if (form.SCRateType === 1 || form.RefID <= 0) {
    shopRateList.value = []
    skuRateList.value = []
    return
  }

  rateLoading.value = true
  try {
    const defaultRate =
      [1, 3, 6].includes(form.RefType) ? -1 : 100

    const res = await SCActivityGetRefShopListAPI({
      ID: form.ID,
      MallID: form.MallID,
      RefType: form.RefType,
      RefID: form.RefID,
      DefaultRate: defaultRate,
      SCRateType: form.SCRateType,
    })
    if (res?.Code === 1) {
      const data = res.Data
      shopRateList.value = data?.SCRefShopList || []
      skuRateList.value = data?.SCRefSkuList || []
    } else {
      shopRateList.value = []
      skuRateList.value = []
    }
  } catch {
    shopRateList.value = []
    skuRateList.value = []
  } finally {
    rateLoading.value = false
  }
}

// 批量修改比例
const handleBatchUpdateRate = (rate: number) => {
  shopRateList.value.forEach((item) => {
    item.Rate = rate
  })
  skuRateList.value.forEach((item) => {
    item.Rate = rate
  })
}

// 保存
const handleSave = async () => {
  if (saving.value) return

  // 基本校验
  if (form.RefID <= 0) {
    ElMessage.error('请选择补差优惠项')
    return
  }
  if (!form.ActivityStartTime || !form.ActivityEndTime) {
    ElMessage.error('请选择补差活动有效期')
    return
  }
  if (dayjs(form.ActivityEndTime).isBefore(dayjs(form.ActivityStartTime))) {
    ElMessage.error('活动时间有误')
    return
  }
  if (form.SCRateType === 1 && (form.SCMallRate < 0 || form.SCMallRate > 100)) {
    ElMessage.error('统一配置的补差比例应该在0-100之间')
    return
  }

  // 收集商户/SKU比例数据
  const regNumDot = /^0{1}([.]\d{1,2})?$|^[1-9]\d*([.]{1}[0-9]{1,2})?$/
  const postData = { ...form }
  postData.SCShopRateList = []
  postData.SCSkuRateList = []

  if (form.SCRateType === 2) {
    for (const item of shopRateList.value) {
      if (!regNumDot.test(String(item.Rate))) {
        ElMessage.error('只能输入两位小数的正实数!')
        return
      }
      postData.SCShopRateList.push({ ID: item.ID, Name: item.Name, Rate: item.Rate })
    }
  } else if (form.SCRateType === 4) {
    for (const item of shopRateList.value) {
      if (item.Rate === undefined || item.Rate === null) continue
      if (!regNumDot.test(String(item.Rate))) {
        ElMessage.error('只能输入两位小数的正实数!')
        return
      }
      postData.SCShopRateList.push({ ID: item.ID, Name: item.Name, Rate: item.Rate })
    }
    for (const item of skuRateList.value) {
      if (item.Rate === undefined || item.Rate === null) continue
      if (!regNumDot.test(String(item.Rate))) {
        ElMessage.error('只能输入两位小数的正实数!')
        return
      }
      postData.SCSkuRateList.push({ ShopID: item.ShopID, PropertyValueIds: item.PropertyValueIds, Rate: item.Rate })
    }
  } else if (form.SCRateType === 3) {
    for (const item of skuRateList.value) {
      if (!regNumDot.test(String(item.Rate))) {
        ElMessage.error('只能输入两位小数的正实数!')
        return
      }
      postData.SCSkuRateList.push({ ShopID: item.ShopID, PropertyValueIds: item.PropertyValueIds, Rate: item.Rate })
    }
  }

  saving.value = true
  try {
    const res = await SCActivitySaveAPI(postData)
    if (res?.Code === 1) {
      ElMessage.success('保存成功！')
      router.push({ name: 'SCActivity-Index', query: { mallID: form.MallID } })
    } else {
      ElMessage.error('保存失败！' + (res?.Message || ''))
    }
  } catch {
    ElMessage.error('操作失败，请重试！')
  } finally {
    saving.value = false
  }
}

// 加载详情
const loadDetail = async (id: number) => {
  try {
    const res = await SCActivityGetDetailAPI({ MallID: form.MallID, ID: id })
    if (res?.Code === 1) {
      const data = res.Data
      form.ID = data.ID
      form.MallID = data.MallID
      form.RefType = data.RefType
      form.RefID = data.RefID
      form.ActivityStartTime = data.ActivityStartTime ? dayjs(data.ActivityStartTime).format('YYYY-MM-DD HH:mm:ss') : ''
      form.ActivityEndTime = data.ActivityEndTime ? dayjs(data.ActivityEndTime).format('YYYY-MM-DD HH:mm:ss') : ''
      form.SCRateType = data.SCRateType || 1
      form.SCMallRate = data.SCMallRate ?? 100

      // 加载引用列表
      if (data.RefType > 0) {
        const refRes = await SCActivityGetRefListAPI({ MallID: form.MallID, RefType: data.RefType })
        if (refRes?.Code === 1) {
          refList.value = refRes.Data || []
        }
      }

      // 加载比例配置
      loadRateItems()
    } else {
      ElMessage.error(res?.Message || '获取详情失败')
    }
  } catch {
    ElMessage.error('获取详情失败')
  }
}

onMounted(() => {
  const id = Number(route.query.id) || 0
  const readOnly = route.query.readOnly === 'true'
  form.MallID = Number(route.query.mallID) || store.getters.mallId
  isReadOnly.value = readOnly

  if (id > 0) {
    loadDetail(id)
  }
})
</script>