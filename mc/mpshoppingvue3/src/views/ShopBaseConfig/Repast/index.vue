<template>
  <el-card   v-loading="loading">
  <h3>餐饮配置</h3>
    <el-divider />
    <el-form
      ref="formRef"
      :model="form"
      :rules="rules"
      label-width="180px"
    >
      <!-- 展示餐饮商品列表 -->
      <el-form-item label="展示餐饮商品列表:">
        <el-switch v-model="form.showTakeOutProduct" />
      </el-form-item>
      <el-col :span="22" :offset="3">
        <el-text type="info">开启后电商商户首页将展示餐饮商品列表</el-text>
      </el-col>

      <!-- 餐饮商品列表C端地址 -->
      <el-form-item label="餐饮商品列表C端地址:">
        <el-input
          v-model="takeOutUrl"
          placeholder="请输入餐饮商品列表C端地址"
          style="width: 400px; margin-right: 10px;"
          readonly
        />
        <el-button type="primary" plain :icon="CopyDocument" @click="handleCopy">复制</el-button>
      </el-form-item>

      <!-- 起送费 -->
      <el-form-item label="起送费（限餐饮类商品）:" style="display: none;">
        <el-input-number
          v-model="form.startAmount"
          :min="0"
          :max="99999"
          :step="1"
          :precision="2"
          controls-position="right"
          style="width: 150px"
        />
        <span style="margin-left: 10px;">元</span>
      </el-form-item>

      <!-- 配送方式 -->
      <el-form-item label="配送方式:">
        <el-checkbox-group v-model="deliveryTypes">
          <el-checkbox :value="1" label="堂食" @change="handleDeliveryTypeChange(1)"></el-checkbox>
          <el-checkbox :value="2" label="及时送" style="display: none;"></el-checkbox>
          <el-checkbox :value="3"  @change="handleDeliveryTypeChange(3)"> 
            到店自提
            <el-button
              plain
              type="primary"
              icon="Setting"
              style="margin-left: 16px; font-size: 12px; font-weight: 600;"
              @click="handleDeliverTemplate"
            >
              提货时段配置
            </el-button>
          </el-checkbox>
        </el-checkbox-group>
      </el-form-item>

      <!-- 堂食地址 -->
      <el-form-item
        label="堂食地址:"
        v-if="deliveryTypes.includes(1)"
      >
        <el-select
          v-model="dineInConfigID"
          filterable
          placeholder="请选择"
          style="width: 400px; margin-right: 10px;"
        >
          <el-option label="请选择" :value="0" />
          <el-option
            v-for="item in pickUpList"
            :key="item.ID"
            :label="`${item.PText}${item.CText}${item.AText}${item.Address}`"
            :value="item.ID"
          />
        </el-select>
        <el-button plain type="primary" :icon="Refresh" @click="refreshPickUpList">刷新</el-button>
        <el-button plain type="primary" :icon="Setting" @click="handleDeliverTemplate">去配置</el-button>
      </el-form-item>

      <!-- 及时送有效期 -->
      <el-form-item
        label="及时送有效期:"
        v-if="deliveryTypes.includes(2)"
      >
        <div style="display: flex; align-items: center;">
          <span style="margin-right: 10px;">超过预约时段</span>
          <el-input-number
            v-model="jsSendTime"
            :min="1"
            controls-position="right"
            style="width: 100px; margin-right: 10px;"
          />
          <el-select
            v-model="jsSendTimeType"
            style="width: 100px; margin-right: 10px;"
          >
            <el-option :value="1" label="小时"></el-option>
            <el-option :value="2"  label="天"></el-option>
          </el-select>
          <span style="margin-right: 10px;">以内提货，逾期将</span>
          <el-select
            v-model="jsSendOverDueType"
            style="width: 150px;"
          >
            <el-option :value="1" label="自动退款"></el-option>
            <el-option :value="2" label="完成交易"></el-option>
          </el-select>
        </div>
        <div style="margin-top: 10px;">
          <el-button text type="primary" @click="handlePickUpModal">点此选择自提点</el-button>
        </div>
        <el-select
          v-model="jsSendPickUpConfigID"
          filterable
          placeholder="暂无可用"
          style="width: 400px; margin-top: 10px;"
        >
          <el-option
            v-for="item in jsSendPickUpList"
            :key="item.ID"
            :label="`${item.PText}${item.CText}${item.AText}${item.Address}`"
            :value="item.ID"
          />
        </el-select>
        <el-button plain type="primary" :icon="Refresh" @click="refreshPickUpList">刷新</el-button>
        <el-button plain type="primary" :icon="Setting" @click="handleDeliverTemplate">去配置</el-button>
        <el-col :span="22" :offset="3">
          <el-text type="info">支持配置多个自提点，用户下单时可主动选择自提点提货</el-text>
        </el-col>
      </el-form-item>

      <!-- 到店自提有效期 -->
      <el-form-item
        label="到店自提有效期:"
        v-if="deliveryTypes.includes(3)"
      >
        <el-col >
          <span style="margin-right: 10px;">超过预约时段</span>
          <el-input-number
            v-model="toShopTime"
            :min="1"
            controls-position="right"
            style="width: 100px; margin-right: 10px;"
          />
          <el-select
            v-model="toShopTimeType"
            style="width: 100px; margin-right: 10px;"
          >
            <el-option :value="1" key="1" label="小时"></el-option>
            <el-option :value="2" key="1" label="天"></el-option>
          </el-select>
          <span style="margin-right: 10px;">以内提货，逾期将</span>
          <el-select
            v-model="toShopOverDueType"
            style="width: 150px;"
          >
            <el-option :value="1" key="1" label="自动退款"></el-option>
            <el-option :value="2" key="2" label="完成交易"></el-option>
          </el-select>
        </el-col>
        <div style="margin-top: 20px;">
          <span>自提点&nbsp;&nbsp;</span>
          <el-select
            v-model="toShopConfigID"
            filterable
            placeholder="请选择"
            style="width: 400px; margin-right: 10px;"
          >
            <el-option label="请选择" :value="0" />
            <el-option
              v-for="item in pickUpList"
              :key="item.ID"
              :label="`${item.PText}${item.CText}${item.AText}${item.Address}`"
              :value="item.ID"
            />
          </el-select>
          <el-button type="primary" plain :icon="Refresh" @click="refreshPickUpList">刷新</el-button>
          <el-button type="primary" plain :icon="Setting" @click="handleDeliverTemplate">去配置</el-button>
        </div>
      </el-form-item>

      <!-- 底部按钮 -->
      <el-form-item>
        <el-button type="primary" :icon="Plus" @click="handleSave">保存</el-button>
        <el-button type="primary" :icon="RefreshLeft" @click="handleReset">重置</el-button>
      </el-form-item>
    </el-form>
  </el-card>

  <!-- 自提点选择弹框 -->
  <el-dialog
    v-model="pickUpDialogVisible"
    title="选择自提点（支持多选）"
    width="40%"
  >
    <div style="max-height: 500px; overflow-y: auto;">
      <el-checkbox-group v-model="tempPickUpIDs">
        <div
          v-for="(item, index) in pickUpList"
          :key="item.ID"
          style="margin-bottom: 15px; padding: 10px; background-color: #f5f5f5;"
        >
          <el-checkbox :label="item.ID">
            地址 {{ index + 1 }}：{{ item.PText }}{{ item.CText }}{{ item.AText }}{{ item.Address }}
          </el-checkbox>
        </div>
      </el-checkbox-group>
      <div v-if="pickUpList.length === 0" style="text-align: center; padding: 20px;">
        暂无可用
      </div>
    </div>
    <template #footer>
      <el-button type="primary" @click="confirmPickUpSelection">确定</el-button>
      <el-button @click="pickUpDialogVisible = false">取消</el-button>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { Plus, RefreshLeft, CopyDocument, Refresh, Setting } from '@element-plus/icons-vue'
import store from '@/store'
import type { RepastConfig, ShopPickUpConfig, StorePickUpConfig } from './etypes'
import {
  ShopBaseConfigGetRepastDetailAPI,
  ShopBaseConfigSaveRepastAPI,
  ShopBaseConfigGetPickUpListAPI
} from './api'

defineOptions({
  name: 'ShopBaseConfigRepast'
})
const router = useRouter()
const loading = ref(false)
const formRef = ref()
const pickUpDialogVisible = ref(false)
const pickUpList = ref<StorePickUpConfig[]>([])
const takeOutUrl = ref('')

const mallId = computed(() => store.getters.mallId)
const shopId = computed(() => store.getters.shopId || 0)

// 配送方式
const deliveryTypes = ref<number[]>([])

// 堂食配置
const dineInConfigID = ref<number>(0)

// 及时送配置
const jsSendTime = ref<number>(1)
const jsSendTimeType = ref<number>(1)
const jsSendOverDueType = ref<number>(1)
const jsSendPickUpConfigID = ref<number>(0)
const jsSendPickUpList = ref<StorePickUpConfig[]>([])

// 到店自提配置
const toShopTime = ref<number>(1)
const toShopTimeType = ref<number>(1)
const toShopOverDueType = ref<number>(1)
const toShopConfigID = ref<number>(0)

// 临时选择的自提点ID
const tempPickUpIDs = ref<number[]>([])

const form = reactive<RepastConfig>({
  shopID: shopId.value,
  showTakeOutProduct: false,
  shopPickUpConfigs: []
})

const rules = {}

// 计算C端地址
const computeTakeOutUrl = () => {
  const baseUrl = window.location.origin
  takeOutUrl.value = `${baseUrl}/a/custom/${mallId.value}/foodorder/index?id=${shopId.value}`
}

// 获取配置详情
const getDetail = async () => {
  loading.value = true
  try {
    const res: any = await ShopBaseConfigGetRepastDetailAPI({shopId:shopId.value,mallID:mallId.value})
    if (res.Code === 1 && res.Data) {
      form.showTakeOutProduct = res.Data.ShowTakeOutProduct || false
      
      // 处理配送方式
      const configs = res.Data.ShopPickUpConfigs || []
      form.shopPickUpConfigs = configs
      
      configs.forEach((config: ShopPickUpConfig) => {
        if (config.TimeType === 8) {
          // 堂食
          deliveryTypes.value.push(1)
          if (config.PickUpConfigIDList && config.PickUpConfigIDList.length > 0) {
            dineInConfigID.value = config.PickUpConfigIDList[0]
          }
        } else if (config.TimeType === 4 || config.TimeType === 5) {
          // 及时送
          deliveryTypes.value.push(2)
          jsSendTime.value = config.Time || 1
          jsSendTimeType.value = config.TimeType === 5 ? 2 : 1
          jsSendOverDueType.value = config.OverDueType || 1
          if (config.PickUpConfigIDList) {
            tempPickUpIDs.value = [...config.PickUpConfigIDList]
          }
        } else if (config.TimeType === 6 || config.TimeType === 7) {
          // 到店自提
          deliveryTypes.value.push(3)
          toShopTime.value = config.Time || 1
          toShopTimeType.value = config.TimeType === 7 ? 2 : 1
          toShopOverDueType.value = config.OverDueType || 1
          if (config.PickUpConfigIDList && config.PickUpConfigIDList.length > 0) {
            toShopConfigID.value = config.PickUpConfigIDList[0]
          }
        }
      })
      
      // 获取自提点列表
      await getPickUpList()
    }
  } catch (error) {
    ElMessage.error('获取配置失败')
  } finally {
    loading.value = false
  }
}

// 获取自提点列表
const getPickUpList = async () => {
  try {
    const res: any = await ShopBaseConfigGetPickUpListAPI({shopId:shopId.value,mallId:mallId.value})
    if (res.Code === 1) {
      pickUpList.value = res.Data || []
      
      // 根据及时送选择的ID筛选出对应的自提点
      jsSendPickUpList.value = pickUpList.value.filter((item: StorePickUpConfig) =>
        tempPickUpIDs.value.includes(item.ID)
      )
    }
  } catch (error) {
    ElMessage.error('获取自提点列表失败')
  }
}

// 刷新自提点列表
const refreshPickUpList = async () => {
  await getPickUpList()
  ElMessage.success('自提点刷新成功')
}

// 配送方式变化处理
const handleDeliveryTypeChange = (type: number) => {
  if (type === 2 && !deliveryTypes.value.includes(2)) {
    // 取消及时送，清空相关数据
    tempPickUpIDs.value = []
    jsSendPickUpList.value = []
  }
}

// 显示自提点选择弹框
const handlePickUpModal = () => {
  tempPickUpIDs.value = jsSendPickUpList.value.map((item: StorePickUpConfig) => item.ID)
  pickUpDialogVisible.value = true
}

// 确认自提点选择
const confirmPickUpSelection = () => {
  if (tempPickUpIDs.value.length === 0) {
    ElMessage.warning('请选择自提点')
    return
  }
  // 根据及时送选择的ID筛选出对应的自提点
  jsSendPickUpList.value = pickUpList.value.filter((item: StorePickUpConfig) =>
    tempPickUpIDs.value.includes(item.ID)
  )
  if (jsSendPickUpList.value.length > 0) {
    jsSendPickUpConfigID.value = jsSendPickUpList.value[0].ID
  } else {
    jsSendPickUpConfigID.value = 0
  }
  pickUpDialogVisible.value = false
}

// 跳转到提货时段配置
const handleDeliverTemplate = () => {
  const url = `/DeliverTemplate/Index?shopID=${shopId.value}`
  // window.open(url, '_blank')
  router.push({
    name:'DeliverTemplate-Index',
    query:{shopID:shopId.value,mallId:mallId.value}
  })
}

// 复制链接
const handleCopy = async () => {
  try {
    await navigator.clipboard.writeText(takeOutUrl.value)
    ElMessage.success('复制成功')
  } catch (error) {
    ElMessage.error('复制失败')
  }
}

// 保存配置
const handleSave = async () => {
  if (!formRef.value) return

  await formRef.value.validate(async (valid: boolean) => {
    if (valid) {
      // 构建shopPickUpConfigs
      const shopPickUpConfigs: ShopPickUpConfig[] = []
      
      if (deliveryTypes.value.includes(1)) {
        if (!dineInConfigID.value) {
          ElMessage.warning('请选择堂食地址')
          return
        }
        shopPickUpConfigs.push({
          TimeType: 8,
          PickUpConfigIDList: [dineInConfigID.value]
        })
      }
      
      if (deliveryTypes.value.includes(2)) {
        if (!jsSendTime.value) {
          ElMessage.warning('请填写超过预约时段小时/天配置')
          return
        }
        if (jsSendPickUpList.value.length === 0) {
          ElMessage.warning('及时配送，请选择自提点')
          return
        }
        shopPickUpConfigs.push({
          TimeType: jsSendTimeType.value === 2 ? 5 : 4,
          PickUpConfigIDList: jsSendPickUpList.value.map((item: StorePickUpConfig) => item.ID),
          Time: jsSendTime.value,
          OverDueType: jsSendOverDueType.value
        })
      }
      
      if (deliveryTypes.value.includes(3)) {
        if (!toShopConfigID.value) {
          ElMessage.warning('请选择到店提货地址')
          return
        }
        if (!toShopTime.value) {
          ElMessage.warning('请填写超过预约时段小时/天配置')
          return
        }
        shopPickUpConfigs.push({
          TimeType: toShopTimeType.value === 2 ? 7 : 6,
          PickUpConfigIDList: [toShopConfigID.value],
          Time: toShopTime.value,
          OverDueType: toShopOverDueType.value
        })
      }
      
      if (shopPickUpConfigs.length === 0) {
        ElMessage.warning('请选择配送方式')
        return
      }

      loading.value = true
      try {
        const submitData = {
          shopID: shopId.value,
          mallId:mallId.value,
          showTakeOutProduct: form.showTakeOutProduct,
          shopPickUpConfigs
        }
        
        const res: any = await ShopBaseConfigSaveRepastAPI(submitData)
        if (res.Code === 1) {
          ElMessage.success('保存成功')
          await getDetail()
        } else {
          ElMessage.error(res.Message || '保存失败')
        }
      } catch (error) {
        ElMessage.error('保存失败')
      } finally {
        loading.value = false
      }
    }
  })
}

// 重置表单
const handleReset = () => {
  getDetail()
}

onMounted(() => {
  computeTakeOutUrl()
  getDetail()
})
</script>

<style scoped lang="scss">
.cardStyle {
  margin: 0 12px;
}
</style>