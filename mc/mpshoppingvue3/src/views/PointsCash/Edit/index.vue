<template>
  <el-card  >
    <h3>{{ viewType === 1 ? '新增活动设置' : viewType === 2 ? '编辑活动设置' : '查看活动设置' }}</h3>
    <el-divider />
    <el-form ref="formRef" :model="formData" label-width="150px">
      <el-form-item label="活动名称：" required>
        <el-input
          v-model="formData.name"
          placeholder="请输入活动名称，限20个字"
          maxlength="20"
          style="width: 400px"
          :disabled="viewType === 3"
        />
      </el-form-item>
      <el-form-item label="活动有效期：" required>
        <el-date-picker
          v-model="formData.startTime"
          type="datetime"
          placeholder="开始时间"
          format="YYYY-MM-DD HH:mm:00"
          value-format="YYYY-MM-DD HH:mm:00"
          style="width: 200px"
          :disabled="viewType === 3"
        />
        <span style="margin: 0 10px">~</span>
        <el-date-picker
          v-model="formData.endTime"
          type="datetime"
          placeholder="结束时间"
          format="YYYY-MM-DD HH:mm:59"
          value-format="YYYY-MM-DD HH:mm:59"
          style="width: 200px"
          :disabled="viewType === 3"
        />
      </el-form-item>
      <el-form-item label="参与方式：">
        <!-- <el-radio v-model="formData.joinType" :value="1" :disabled="true"> -->
          按业态/商户
        <!-- </el-radio> -->
      </el-form-item>
      <el-form-item label="参与业态/商户：" required>
        <div style="display: flex; align-items: center; gap: 20px">
          <el-radio v-model="formData.joinType" :value="1" :disabled="viewType === 3">
            全部
          </el-radio>
          <div style="display: flex; align-items: center; gap: 10px">
            <el-radio v-model="formData.joinType" :value="2" :disabled="viewType === 3">
              按业态/商户选择
            </el-radio>
            <el-button
              v-if="viewType !== 3"
              type="primary"
              text
              @click="handleChooseShop"
            >
              已选择{{ formData.shopIDList.length }}家商户，点击修改
            </el-button>
            <el-button
              v-else
              type="primary"
              text
              @click="handleChooseShop"
            >
              已选择{{ formData.shopIDList.length }}家商户
            </el-button>
          </div>
        </div>
      </el-form-item>
      <el-form-item label="活动预算：">
        <el-switch v-model="formData.openBudget" :disabled="viewType !== 1" />
      </el-form-item>
      <template v-if="formData.openBudget">
        <el-form-item label="活动总预算（元）：" required>
          <div style="display: flex; align-items: center; gap: 10px">
            <el-input-number
              v-model="formData.totalBudget"
              :min="0"
              :precision="2"
              :disabled="viewType !== 1"
              @change="handleBudgetChange"
              :controls="false"
              style="width: 200px"
            />
            <span>剩余可用预算（元）：</span>
            <span>{{ formData.remainBudget }}</span>
            <el-button
              v-if="viewType === 2 && checkPermission('PointsCashEdit')"
              type="primary"
              text
              @click="showAdjustBudget"
            >
              调整预算
            </el-button>
          </div>
        </el-form-item>
        <el-form-item label="活动预算说明：">
          <el-input
            v-model="formData.budgetDesc"
            type="textarea"
            :rows="5"
            maxlength="30"
            placeholder="请填写活动预算说明，譬如：活动预算有限，先到先得。预算使用完毕后，将不再参与优惠。"
            style="width: 400px"
            :disabled="viewType === 3"
          />
        </el-form-item>
      </template>
      <el-form-item label="优惠规则：">
        <div style="display: flex; align-items: center; gap: 10px">
          <span>订单优惠占比:</span>
          <el-input-number
            v-model="formData.discountRate"
            :min="0"
            :max="100"
            :disabled="viewType === 3"
            style="width: 150px"
          />
          <span>%</span>
        </div>
        <el-col style="margin-left: 100px; margin-top: 10px">
          <el-text type="info">按商户订单实付金额的占比来计算积分抵现优惠，不填则按照100%计算</el-text>
        </el-col>
      </el-form-item>
      <el-form-item >
        <div style="display: flex; align-items: center; gap: 10px; margin-left: 0">
          <span>单笔最高优惠:</span>
          <el-input-number
            v-model="formData.singleOrderMax"
            :min="0"
            :precision="2"
            :disabled="viewType === 3"
            style="width: 150px"
          />
          <span>元，</span>
          <span>单日最高优惠:</span>
          <el-input-number
            v-model="formData.singleDayMax"
            :min="0"
            :precision="2"
            :disabled="viewType === 3"
            style="width: 150px"
          />
          <span>元，</span>
          <span>活动期间最高优惠:</span>
          <el-input-number
            v-model="formData.activityMax"
            :min="0"
            :precision="2"
            :disabled="viewType === 3"
            style="width: 150px"
          />
          <span>元</span>
        </div>
        <el-col style="margin-left: 390px; margin-top: 10px">
          <el-text type="info">不填则按订单优惠占比计算</el-text>
        </el-col>
      </el-form-item>
      <el-form-item >
        <div style="display: flex; align-items: center; gap: 10px; margin-left: 0">
          <span>优惠每日限次:</span>
          <el-input-number
            v-model="formData.dailyLimit"
            :min="0"
            :disabled="viewType === 3"
            style="width: 150px"
          />
          <span>笔，</span>
          <span>活动期间限次:</span>
          <el-input-number
            v-model="formData.activityLimit"
            :min="0"
            :disabled="viewType === 3"
            style="width: 150px"
          />
          <span>笔</span>
        </div>
        <el-col style="margin-left: 100px;margin-top: 10px">
          <el-text type="info">不填则不限制</el-text>
        </el-col>
      </el-form-item>
      <el-form-item >
        <div style="display: flex; align-items: center; gap: 10px; margin-left: 0">
          <span>订单实付金额满:</span>
          <el-input-number
            v-model="formData.orderThreshold"
            :min="0"
            :precision="2"
            :disabled="viewType === 3"
            style="width: 150px"
          />
          <span>元可参与活动</span>
        </div>
        <el-col style="margin-left: 100px;margin-top: 10px">
          <el-text type="info">不填则无消费门槛</el-text>
        </el-col>
      </el-form-item>
      <!-- <el-form-item label="积分兑换比例:">
        <div style="display: flex; flex-direction: column; gap: 10px">
          <div style="display: flex; align-items: center; gap: 10px">
            <span style="min-width: 60px">默认比例:</span>
            <el-input-number
              v-model="formData.ratePoints"
              :min="0"
              :disabled="viewType === 3"
              style="width: 120px"
              placeholder="积分"
            />
            <span>积分兑换</span>
            <el-input-number
              v-model="formData.rateMoney"
              :min="0"
              :precision="2"
              :disabled="viewType === 3"
              style="width: 120px"
              placeholder="金额"
            />
            <span>元</span>
          </div>
          <el-text type="info">不填则不参与积分抵现</el-text>
          <template v-if="cardLevelList.length > 0">
            <div
              v-for="(level, index) in cardLevelList"
              :key="level.cardLevelId"
              style="display: flex; align-items: center; gap: 10px"
            >
              <span style="min-width: 60px">{{ level.name }}:</span>
              <el-input-number
                v-model="formData.cardLevelConfig[index].ratePoints"
                :min="0"
                :disabled="viewType === 3"
                style="width: 120px"
                placeholder="积分"
              />
              <span>积分兑换</span>
              <el-input-number
                v-model="formData.cardLevelConfig[index].rateMoney"
                :min="0"
                :precision="2"
                :disabled="viewType === 3"
                style="width: 120px"
                placeholder="金额"
              />
              <span>元</span>
            </div>
          </template>
        </div>
      </el-form-item> -->
      <el-form-item label="优惠叠加配置:">
        <el-checkbox-group v-model="formData.foldConfigList" :disabled="viewType === 3">
          <el-checkbox :value="101">满减与积分抵现</el-checkbox>
          <el-checkbox :value="102">券与积分抵现</el-checkbox>
          <el-checkbox :value="103">勋章与积分抵现</el-checkbox>
          <el-checkbox :value="104">秒杀与积分抵现</el-checkbox>
          <el-checkbox :value="105">拼团与积分抵现</el-checkbox>
          <el-checkbox :value="106">会员权益与积分抵现</el-checkbox>
        </el-checkbox-group>
      </el-form-item>
      <el-divider />
      <el-form-item  v-if="viewType !== 3">
        <el-button type="primary" @click="handleSave">保存</el-button>
      </el-form-item>
    </el-form>
  </el-card>

  <!-- 选择商户弹窗 -->
  <SelBusinessShopSelect ref="shopSelectRef" @confirm="handleShopConfirm" />

  <!-- 调整预算弹窗 -->
  <el-dialog v-model="adjustBudgetDialogVisible" title="修改预算" width="500px">
    <el-form :model="adjustBudgetForm" label-width="150px">
      <el-form-item label="当前剩余预算/总预算">
        <span>{{ formData.remainBudget }}/{{ formData.totalBudget }}</span>
      </el-form-item>
      <el-form-item label="调整类型">
        <el-radio v-model="adjustBudgetForm.adjustType" :label="1">增加预算</el-radio>
        <el-radio v-model="adjustBudgetForm.adjustType" :label="-1">减少预算</el-radio>
      </el-form-item>
      <el-form-item label="调整金额">
        <el-input-number
          v-model="adjustBudgetForm.adjustBudget"
          :min="0"
          :precision="2"
          style="width: 200px"
        />
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button @click="adjustBudgetDialogVisible = false">取消</el-button>
      <el-button type="primary" @click="handleAdjustBudget">确定</el-button>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, reactive, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { useRoute } from 'vue-router'
import store from '@/store'
import checkPermission from '@/utils/permission'
import type { FormInstance } from 'element-plus'
import { getInfo, saveActivity, adjustBudget, getMallCardLevel } from './api'
import type { ActivityForm, AdjustBudgetForm, ActivityInfoResponse, CardLevelListItem } from './etypes'
import SelBusinessShopSelect from '@/components/SelBusinessShopSelect/index.vue'

interface Props {
  type?: number
}

const props = withDefaults(defineProps<Props>(), {
  type: 2
})

const route = useRoute()
const router = useRouter()
const formRef = ref<FormInstance>()
const shopSelectRef = ref()
const adjustBudgetDialogVisible = ref(false)

// viewType: 1=新增, 2=编辑, 3=查看
const viewType = ref<number>(1)

// 卡等级列表（从接口加载）
const cardLevelList = ref<CardLevelListItem[]>([])

const formData = reactive<ActivityForm>({
  id: 0,
  mallId: store.getters.mallId,
  name: '',
  startTime: '',
  endTime: '',
  joinType: 1,
  shopIDList: [],
  openBudget: false,
  totalBudget: '',
  remainBudget: '0',
  budgetDesc: '',
  rateMoney: '',
  ratePoints: '',
  discountRate: null,
  singleOrderMax: null,
  singleDayMax: null,
  activityMax: null,
  dailyLimit: null,
  activityLimit: null,
  orderThreshold: null,
  foldConfigList: [],
  cardLevelConfig: [],
})

const adjustBudgetForm = reactive<AdjustBudgetForm>({
  id: 0,
  adjustType: 1,
  adjustBudget: 0,
  mallId: store.getters.mallId,
})

// 预算变化处理
const handleBudgetChange = (value: any) => {
  if (viewType.value === 1) {
    formData.remainBudget = value
  }
}

// 选择商户
const handleChooseShop = () => {
  shopSelectRef.value?.open(store.getters.mallId, formData.shopIDList)
}

// 商户选择确认
const handleShopConfirm = (shops: any[]) => {
  formData.shopIDList = shops.map((item: any) => item.ID)
}

// 显示调整预算弹窗
const showAdjustBudget = () => {
  adjustBudgetForm.adjustBudget = 0
  adjustBudgetForm.adjustType = 1
  adjustBudgetDialogVisible.value = true
}

// 调整预算
const handleAdjustBudget = async () => {
  if (adjustBudgetForm.adjustType === -1) {
    if (parseFloat(formData.remainBudget) < adjustBudgetForm.adjustBudget) {
      ElMessage.warning('预算减少不能高于剩余预算')
      return
    }
  }

  try {
    const res: any = await adjustBudget(adjustBudgetForm)
    if (res?.Code === 1) {
      ElMessage.success('调整成功')
      adjustBudgetDialogVisible.value = false
      await getActivityInfo()
    } else {
      ElMessage.error(res?.Message || '调整失败')
    }
  } catch (error) {
    ElMessage.error('调整失败')
  }
}

// 保存
const handleSave = async () => {
  try {
    const res: any = await saveActivity(formData)
    if (res?.Code === 1) {
      ElMessage.success('保存成功')
      // 刷新页面
      router.push({
        name: 'PointsCash-Index',
        query: { mallId: store.getters.mallId },
      })
      // window.location.reload()
    } else {
      ElMessage.error(res?.Message || '保存失败')
    }
  } catch (error) {
    ElMessage.error('保存失败')
  }
}

// 获取活动详情
const getActivityInfo = async () => {
  try {
    const res: any = await getInfo({
      mallId: store.getters.mallId,
      id: formData.id,
    })
    if (res?.Code === 1 && res.Data) {
      const data: ActivityInfoResponse = res.Data
      formData.name = data.Name
      formData.budgetDesc = data.BudgetDesc
      formData.activityLimit = data.ActivityLimit || null
      formData.activityMax = data.ActivityMax || null
      formData.dailyLimit = data.DailyLimit || null
      formData.discountRate = data.DiscountRate || null
      formData.endTime = data.EndTime
      formData.foldConfigList = data.FoldConfigList || []
      formData.joinType = data.JoinType
      formData.openBudget = data.OpenBudget
      formData.orderThreshold = data.OrderThreshold || null
      formData.rateMoney = data.RateMoney ? String(data.RateMoney) : ''
      formData.ratePoints = data.RatePoints ? String(data.RatePoints) : ''
      formData.remainBudget = String(data.RemainBudget / 100)
      formData.shopIDList = data.ShopIDList || []
      formData.singleDayMax = data.SingleDayMax || null
      formData.singleOrderMax = data.SingleOrderMax || null
      formData.startTime = data.StartTime
      formData.totalBudget = String(data.TotalBudget / 100)

      // 将接口返回的 cardLevelConfig 合并回 cardLevelList 对应项
      const savedConfig: any[] = data.CardLevelConfig || []
      formData.cardLevelConfig = cardLevelList.value.map((level) => {
        const saved = savedConfig.find((c: any) => c.cardLevelId === level.cardLevelId)
        return {
          cardLevelId: level.cardLevelId,
          ratePoints: saved?.ratePoints ?? '',
          rateMoney: saved?.rateMoney ?? '',
        }
      })
    }
  } catch (error) {
    ElMessage.error('获取详情失败')
  }
}

// 加载卡等级列表并初始化 cardLevelConfig
const loadCardLevelList = async () => {
  try {
    const res: any = await getMallCardLevel(store.getters.mallId)
    if (res?.Code === 1 && Array.isArray(res.Data)) {
      cardLevelList.value = res.Data as CardLevelListItem[]
      // 初始化 cardLevelConfig（新增时全部为空，编辑时由 getActivityInfo 合并覆盖）
      formData.cardLevelConfig = cardLevelList.value.map((level) => ({
        cardLevelId: level.cardLevelId,
        ratePoints: '',
        rateMoney: '',
      }))
    }
  } catch (error) {
    // 卡等级加载失败不影响主流程
  }
}

onMounted(async () => {
  const id = route.query.id as string
  const type = route.query.type as string

  formData.id = id ? Number(id) : 0
  adjustBudgetForm.id = id ? Number(id) : 0
  // 如果有传入的 type 属性，使用传入的 type，否则使用路由参数
  viewType.value = props.type !== undefined ? props.type : (type ? Number(type) : 2)

  // 先加载卡等级列表
  await loadCardLevelList()

  if (viewType.value !== 1 && id) {
    getActivityInfo()
  }
})
</script>

<style scoped lang="scss"></style>