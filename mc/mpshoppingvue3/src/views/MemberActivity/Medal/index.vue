<template>
  <el-card>
    <!-- 活动设置 -->
    <h3>活动设置</h3>
    <el-divider />

    <el-form label-width="150px" ref="formRef" :model="formData">
      <!-- 优惠类型 -->
      <el-form-item label="优惠类型：" required>
        <el-radio-group v-model="formData.activityType" :disabled="formData.id > 0">
          <el-radio :value="2" v-if="hasMemberPromotionAuth">会员卡级优惠</el-radio>
          <el-radio :value="1">勋章优惠</el-radio>
        </el-radio-group>
      </el-form-item>

      <!-- 活动名称 -->
      <el-form-item label="活动名称：" required>
        <el-input v-model="formData.name" maxlength="20" placeholder="请输入活动名称，限20个字" style="width: 400px" clearable />
      </el-form-item>

      <!-- 活动有效期 -->
      <el-form-item label="活动有效期：" required>
        <el-date-picker v-model="dateRange" type="datetimerange" range-separator="至" start-placeholder="开始时间"
          end-placeholder="结束时间" value-format="YYYY-MM-DD HH:mm:ss" format="YYYY-MM-DD HH:mm:ss"
          :default-time="defaultTime" style="max-width: 400px" />
      </el-form-item>

      <!-- 活动预算 - 仅会员卡级优惠显示 -->
      <template v-if="formData.activityType === 2">
        <el-form-item label="活动预算：">
          <el-switch v-model="formData.openBudget" :disabled="formData.id > 0" />
        </el-form-item>

        <template v-if="formData.openBudget">
          <el-form-item label="活动总预算（元）：" required>
            <div style="display: flex; align-items: center;">
              <el-input-number v-model="formData.totalBudget" :min="0" :precision="2" style="width: 200px"
                controls-position="right" placeholder="活动总预算" @blur="budgetChange" />
              <span style="margin-left: 20px;">剩余可用预算（元）：{{ formData.remainBudget }}</span>
            </div>
          </el-form-item>

          <el-form-item label="活动预算说明：" required>
            <el-input v-model="formData.budgetDesc" type="textarea" rows="5"
              placeholder="请填写活动预算说明，譬如：活动预算有限，先到先得。预算使用完毕后，将不再参与优惠。" style="width: 400px" />
          </el-form-item>
        </template>
      </template>

      <!-- 参与方式 -->
      <el-form-item label="参与方式：" required>
        <el-radio-group v-model="formData.joinType">
          <el-radio :value="1">按商品</el-radio>
          <el-radio :value="2">按业态/商户选择</el-radio>
        </el-radio-group>
        <template v-if="formData.joinType === 2">
          <span v-if="formData.joinItems.length > 0" style="margin-left: 10px; color: #409eff; cursor: pointer;"
            @click="handleSellerChoose">
            已选择 {{ formData.joinItems.length }} 家商户，点击修改
          </span>
          <el-button v-else plain icon="Plus" type="primary" style="margin-left: 10px;"
            @click="handleSellerChoose">选择商户</el-button>
        </template>
      </el-form-item>

      <!-- 选择商品 - 按商品时显示 -->
      <template v-if="formData.joinType === 1">
        <el-form-item label-width="150px">
          <div style="display: flex; align-items: center;">
            <el-button plain icon="Plus" type="primary" @click="handleSelectProduct">选择商品</el-button>
            <span style="margin-left: 20px;">已选{{ formData.joinItems.length }}款商品</span>
          </div>
        </el-form-item>

        <!-- 已选商品列表 -->
        <el-form-item label-width="150px" v-if="formData.joinItems.length > 0">
          <el-table :data="pageItems" border style="width: 100%" max-height="300px">
            <el-table-column label="商品图片" width="100" align="center">
              <template #default="{ row }">
                <el-image :src="formatImgUrl(row.img)" style="width: 30px; height: 30px;" fit="cover" />
              </template>
            </el-table-column>
            <el-table-column prop="code" label="商品编码" width="85" align="center" />
            <el-table-column prop="shopName" label="商户名" width="210" align="center" />
            <el-table-column prop="productName" label="商品名称" width="260" align="center" show-overflow-tooltip />
            <el-table-column prop="skuName" label="规格名称" width="95" align="center" />
            <el-table-column prop="store" label="库存" width="80" align="center" />
            <el-table-column prop="sumPrice" label="销售价(元)" width="100" align="center" />
            <el-table-column label="操作" width="80" align="center">
              <template #default="{ $index }">
                <el-space wrap style="margin:12px 0;">
                  <el-button icon="Delete" type="danger" plain size="small"
                    @click="handleDeleteItem($index)">删除</el-button>
                </el-space>
              </template>
            </el-table-column>
          </el-table>
          <el-pagination v-model:current-page="pagination.pageIndex" v-model:page-size="pagination.pageSize"
            :page-sizes="[5, 10, 20]" :total="formData.joinItems.length"
            layout="total, sizes, prev, pager, next, jumper" style="margin-top: 10px;" />
        </el-form-item>
      </template>
    </el-form>

    <!-- 规则设置 -->
    <h3 style="margin-top: 30px;">规则设置</h3>
    <el-divider />

    <!-- 勋章优惠规则 -->
    <template v-if="formData.activityType === 1">
      <el-form label-width="150px">
        <el-form-item label="活动规则：" required>
          <el-checkbox-group v-model="ruleTypeArray">
            <el-checkbox :value="1">
              勋章权益
              <el-text type="info" style="margin-left: 10px;">(仅限满足以下勋章条件的用户购买)</el-text>
            </el-checkbox>
            <el-checkbox :value="2">
              勋章优惠
              <el-text type="info" style="margin-left: 10px;">(仅限满足以下勋章条件的用户享受优惠)</el-text>
            </el-checkbox>
          </el-checkbox-group>
        </el-form-item>

        <el-form-item label="勋章选择：" required>
          <el-button icon="Plus" type="primary" @click="handleSelectMedal">添加勋章</el-button>
          <el-text type="info" style="margin-left: 20px;">支持单选或组合选择勋章，符合以下条件均可购买</el-text>
        </el-form-item>

        <!-- 勋章规则列表 -->
        <el-form-item v-for="(item, index) in medalRules" :key="index" label-width="150px"
          v-if="ruleTypeArray.length > 0">
          <el-card>
            <div style="margin-bottom: 10px;">
              <span>条件{{ index + 1 }}：</span>
              <template v-for="(cond, i) in item.conditionList" :key="i">
                {{ cond.name }}
                <span v-if="i !== item.conditionList.length - 1">+</span>
              </template>
              <el-button icon="Delete" size="small" type="danger" plain v-if="isEdit"
                @click="handleDeleteMedalRule(index)">删除</el-button>
            </div>

            <!-- 优惠设置：仅当活动规则含「勋章优惠」时显示 -->
            <template v-if="ruleTypeArray.includes(2)">
              <div style="display: flex; align-items: center; flex-wrap: wrap;">
                <span
                  v-if="item.promotionType === 1 && parseFloat(item.conditionPrice) > 0 && parseFloat(item.money) < parseFloat(item.promotionLimit)">每</span>
                满
                <el-input-number v-model="item.conditionPrice" :min='0' :precision="2"
                  style="width: 100px; margin: 0 5px;" controls-position="right" />
                元
                <el-radio-group v-model="item.promotionType" style="margin-left: 6px;">
                  <el-radio :value="1">优惠
                    <el-input-number v-model="item.money" :precision="2" :min="0" style="width: 100px; margin: 0 5px;"
                      controls-position="right" @blur="handleChangeLimit(index)" />
                    <el-text>元</el-text>
                  </el-radio>
                  <el-radio :value="2">打
                    <el-input-number v-model="item.discount" :precision="1" :min="0" :max="9.9"
                      style="width: 100px; margin: 0 5px;" controls-position="right" />
                    <span>折</span>
                    <span>，单笔订单优惠上限</span>
                    <el-input-number v-model="item.promotionLimit" :precision="2" :min="0"
                      :disabled="item.conditionPrice === 0 && item.promotionType === 1"
                      style="width: 100px; margin: 0 5px;" controls-position="right" @blur="handleChangeLimit(index)" />
                    <span>元</span>
                  </el-radio>
                </el-radio-group>
              </div>
            </template>
          </el-card>
        </el-form-item>

        <el-form-item label-width="150px">
          <el-text type="info">友情提醒：组合勋章是用户需要同时具备方可参与活动优惠。可设置优惠上限，不填则无上限。</el-text>
        </el-form-item>
      </el-form>
    </template>

    <!-- 会员权益优惠规则 -->
    <template v-if="formData.activityType === 2">
      <el-form label-width="150px">
        <el-form-item label="优惠规则：" required>
          <el-radio-group v-model="formData.ruleType">
            <el-radio :value="4">阶梯满减</el-radio>
            <el-radio :value="5">循环满减</el-radio>
          </el-radio-group>
          <div style="margin-left: 10px;">
            <el-text type="info">提醒：每级优惠不叠加，如满足二级优惠条件后则不再享有一级优惠，最多支持五级优惠</el-text>
          </div>
        </el-form-item>

        <el-form-item label="选择卡级：" required>
          <el-button icon="Plus" plain type="primary" @click="handleSelectCardLevel">添加</el-button>
          <el-text type="info" style="margin-left: 20px;">支持配置单个卡级的优惠规则，也支持选择多个卡级批量配置优惠规则</el-text>
        </el-form-item>

        <!-- 卡级规则列表 -->
        <el-form-item v-for="(item, index) in cardLevelRules" :key="index" label-width="150px">
          <el-card>
            <div style="margin-bottom: 10px;">
              <span>条件{{ index + 1 }}：</span>
              <template v-for="(cond, i) in item.conditionList" :key="i">
                {{ cond.name }}
                <span v-if="cond.isPro">({{ cond.title }})</span>
                <span v-if="i !== item.conditionList.length - 1">/</span>
              </template>
              <el-button icon="Delete" size="small" type="danger" plain v-if="isEdit"
                @click="handleDeleteCardLevelRule(index)">删除</el-button>
            </div>

            <!-- 优惠规则 -->
            <template v-for="(rule, ruleIndex) in item.ruleList" :key="ruleIndex">
              <div style="display: flex; align-items: center; flex-wrap: wrap; margin-bottom: 10px;">
                <span v-if="formData.ruleType === 4">
                  {{ ruleIndex === 0 ? '一' : ruleIndex === 1 ? '二' : ruleIndex === 2 ? '三' : ruleIndex === 3 ? '四' : '五'
                  }}级优惠：
                </span>
                <span v-if="formData.ruleType === 5">每</span>
                满
                <el-input-number v-model="rule.conditionPrice" :min=0 :precision="2"
                  style="width: 120px; margin: 0 5px;" controls-position="right" />
                元
                <el-radio-group v-model="rule.promotionType" style="margin-left: 6px;">
                  <el-radio :value="1">优惠
                    <el-input-number v-model="rule.money" :precision="2" :min=0 style="width: 100px; margin: 0 5px;"
                      controls-position="right" @blur="handleChangeCardLimit(index)" />
                    <el-text>元</el-text>
                  </el-radio>
                  <el-radio v-if="formData.ruleType !== 5" :value="2">打
                    <el-input-number v-if="formData.ruleType !== 5" :min=0 v-model="rule.discount" :precision="1"
                      :max="9.9" style="width: 80px; margin: 0 5px;" controls-position="right" />
                    <span v-if="formData.ruleType !== 5">折</span>
                    <template v-if="rule.promotionType === 2 || formData.ruleType === 5">
                      <span>，单笔订单优惠上限</span>
                      <el-input-number v-model="rule.promotionLimit" :precision="2" :min=0
                        style="width: 100px; margin: 0 5px;" controls-position="right"
                        @blur="handleChangeCardLimit(index)" />
                      <span>元</span>
                    </template>
                  </el-radio>
                </el-radio-group>
                <el-button icon="Delete" type="danger" size="small" plain v-if="isEdit && ruleIndex > 0"
                  @click="handleDeleteSubRule(index, ruleIndex)">删除</el-button>
              </div>
            </template>
            <el-button icon="Plus" type="primary" v-if="isEdit && item.ruleList.length < 5 && formData.ruleType !== 5"
              @click="handleAddSubRule(index)">继续添加</el-button>
          </el-card>
        </el-form-item>

        <!-- 优惠叠加配置 -->
        <el-form-item label="优惠叠加配置：">
          <el-checkbox-group v-model="formData.foldConfigList">
            <el-checkbox :value="201">满减与会员权益优惠</el-checkbox>
            <el-checkbox :value="202">券与会员权益优惠</el-checkbox>
            <el-checkbox :value="203">勋章与会员权益优惠</el-checkbox>
            <el-checkbox :value="204">秒杀与会员权益优惠</el-checkbox>
            <el-checkbox :value="205">拼团与会员权益优惠</el-checkbox>
            <el-checkbox :value="206">积分抵现与会员权益优惠</el-checkbox>
          </el-checkbox-group>
        </el-form-item>
      </el-form>
    </template>

    <!-- 底部按钮 -->
    <div
      style="background-color: #f5f5f5; border-top: 1px solid #e5e5e5; padding: 20px 10px; margin: 0 -20px -20px -20px;">
      <div style="text-align: center;">
        <el-button type="primary" v-if="isEdit" @click="handleSave">保存</el-button>
        <el-button @click="handleBack">返回</el-button>
      </div>
    </div>
  </el-card>

  <!-- 选择勋章弹框 -->
  <el-dialog v-model="medalDialogVisible" title="请选择参与活动的勋章（支持组合选择）" width="50%">
    <el-checkbox-group v-model="selectedMedals">
      <el-checkbox v-for="item in medalList" :key="item.Id" :value="item.Id">
        {{ item.Name }}
      </el-checkbox>
    </el-checkbox-group>
    <template #footer>
      <el-button @click="medalDialogVisible = false">取消</el-button>
      <el-button type="primary" @click="handleConfirmMedal">确定</el-button>
    </template>
  </el-dialog>

  <!-- 选择商户弹框 -->
  <ShopSelectDialog ref="shopSelectDialogRef" @confirm="handleShopConfirm" />

  <!-- 选择商品弹框 -->
  <ProductSelectDialog ref="productSelectDialogRef" @confirm="handleProductConfirm" />

  <!-- 选择卡级弹框 -->
  <el-dialog v-model="cardLevelDialogVisible" title="请选择参与优惠的卡级（支持多选）" width="50%">
    <el-checkbox-group v-model="selectedCardLevels">
      <el-checkbox v-for="item in cardLevelList" :key="item.ID" :value="item.ID">
        {{ item.Title }}
      </el-checkbox>
    </el-checkbox-group>
    <el-checkbox-group v-model="selectedVipCardLevels">
      <el-checkbox v-for="item in vipCardList" :key="item.ID" :value="item.ID">
        {{ item.CardLevelName }} ({{ vipCard.Name }})
      </el-checkbox>
    </el-checkbox-group>
    <template #footer>
      <el-button @click="cardLevelDialogVisible = false">取消</el-button>
      <el-button type="primary" @click="handleConfirmCardLevel">确定</el-button>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, reactive, computed, watch, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import dayjs from 'dayjs'
import {
  getMallMedals,
  saveMedalActivity,
  getMedalActivity,
  saveMemberActivity,
  getMemberActivity,
  getSamePeriod,
  getCardLevel,
  getShopItems
} from './api'
import {
  ActivityType,
  JoinType,
  RuleType,
  PromotionType,
  FoldConfig
} from './etypes'
import { formatImgUrl } from '@/utils/img'
import checkPermission from '@/utils/permission'
import ShopSelectDialog from '@/components/SelBusinessShopSelect/index.vue'
import ProductSelectDialog from './components/ProductSelectDialog.vue'
import store from '@/store'

const router = useRouter()
const route = useRoute()

// 权限
const hasMemberPromotionAuth = checkPermission('MemberPromotion')

// 表单数据
const formData = reactive({
  id: route.query.id || 0,
  activityType: ActivityType.MemberCard,
  name: '',
  beginTime: '',
  endTime: '',
  joinType: JoinType.Product,
  ruleType: RuleType.StepDiscount,
  joinItems: [] as any[],
  rules: [] as any[],
  openBudget: false,
  foldConfigList: [] as number[],
  totalBudget: 0,
  remainBudget: 0,
  budgetDesc: ''
})

// 原始预算
const originalTotalBudget = ref(0)
const originalRemainBudget = ref(0)

// 日期范围
const dateRange = ref<[string, string]>(['', ''])
const defaultTime: [Date, Date] = [
  new Date(2000, 1, 1, 0, 0, 0),
  new Date(2000, 2, 1, 23, 59, 59)
]

// 规则类型数组
const ruleTypeArray = computed({
  get: () => {
    if (typeof formData.ruleType === 'number') {
      if (formData.ruleType === RuleType.MedalBoth) {
        return [RuleType.MedalRight, RuleType.MedalDiscount]
      }
      return [formData.ruleType]
    }
    return formData.ruleType
  },
  set: (val: number[]) => {
    if (val.length === 2) {
      formData.ruleType = RuleType.MedalBoth
    } else if (val.length === 1) {
      formData.ruleType = val[0]
    } else {
      formData.ruleType = RuleType.MedalRight
    }
  }
})

// 勋章规则
const medalRules = ref<any[]>([])

// 卡级规则
const cardLevelRules = ref<any[]>([])

// 商场勋章列表
const medalList = ref<any[]>([])
const selectedMedals = ref<number[]>([])
const medalDialogVisible = ref(false)

// 卡级列表
const cardLevelList = ref<any[]>([])
const vipCardList = ref<any[]>([])
const vipCard = ref<any>({ Name: '', CardLevelList: [] })
const selectedCardLevels = ref<number[]>([])
const selectedVipCardLevels = ref<number[]>([])
const cardLevelDialogVisible = ref(false)

// 商户选择弹窗
const shopSelectDialogRef = ref<InstanceType<typeof ShopSelectDialog> | null>(null)

// 商品选择弹窗
const productSelectDialogRef = ref<InstanceType<typeof ProductSelectDialog> | null>(null)

// 分页
const pagination = reactive({
  pageIndex: 1,
  pageSize: 5
})

const pageItems = computed(() => {
  const start = (pagination.pageIndex - 1) * pagination.pageSize
  const end = start + pagination.pageSize
  return formData.joinItems.slice(start, end)
})

// 是否可编辑
const isEdit = ref(true)
const mallId = ref(0)

// 监听活动类型变化
watch(() => formData.activityType, (newVal) => {
  if (isEdit.value) {
    return
  }
  if (newVal === ActivityType.Medal) {
    ruleTypeArray.value = [RuleType.MedalRight]
  } else {
    formData.ruleType = RuleType.StepDiscount
  }
  medalRules.value = []
  cardLevelRules.value = []
  formData.joinItems = []
})

// 监听活动规则变化（对齐 medal.js watch "form.ruleType"）：
// 仅当只剩「勋章权益(1)」一个时，清空所有勋章规则的优惠设置
watch(ruleTypeArray, (val) => {
  if (val.length === 1 && val[0] === RuleType.MedalRight) {
    for (const item of medalRules.value) {
      item.promotion = '0'
      item.promotionLimit = undefined
      item.conditionPrice = undefined
      item.money = undefined
      item.discount = undefined
      item.promotionType = PromotionType.Money
    }
  }
}, { deep: true })

// 监听勋章规则变化（对齐 medal.js watch "medals" deep）：
// 优惠类型为「打折」时清空 money，为「优惠」时清空 discount
watch(medalRules, () => {
  for (const item of medalRules.value) {
    if (String(item.promotionType) === String(PromotionType.Discount)) {
      item.money = undefined
    } else {
      item.discount = undefined
    }
  }
}, { deep: true })

// 监听参与类型变化
watch(() => formData.joinType, () => {
  formData.joinItems = []
})

// 监听日期范围
watch(dateRange, (val) => {
  if (val && val[0] && val[1]) {
    formData.beginTime = val[0]
    formData.endTime = val[1]
  }
})

// 初始化
onMounted(async () => {
  mallId.value = store.getters.mallId || 0
  formData.id = Number(route.query.id) || 0

  // 从路由参数获取活动类型
  if (route.query.activityType) {
    formData.activityType = Number(route.query.activityType)
  }

  // 判断是否为编辑模式
  if (route.path.includes('View') || route.query.readonly === 'true') {
    isEdit.value = false
  }

  // 获取商场勋章
  await loadMallMedals()

  if (formData.id > 0) {
    await loadActivityDetail()
  } else {
    if (!route.query.activityType) {
      formData.activityType = ActivityType.MemberCard
    }
    // 新建勋章优惠活动时，活动规则默认选「勋章权益」（对齐 medal.js 默认 ruleType:["1"]）
    if (formData.activityType === ActivityType.Medal) {
      ruleTypeArray.value = [RuleType.MedalRight]
    }
  }

  // 如果没有会员权益权限，默认选择勋章优惠
  if (!hasMemberPromotionAuth) {
    formData.activityType = ActivityType.Medal
  }
})

// 加载商场勋章
const loadMallMedals = async () => {
  const res = await getMallMedals(mallId.value) as any
  if (res?.Code === 1) {
    medalList.value = res.Data || []
  }
}

// 加载活动详情
const loadActivityDetail = async () => {
  try {
    const res = await getMedalActivity(Number(formData.id), mallId.value) as any
    // : await getMemberActivity(formData.id, mallId.value) as any

    if (res?.Code === 1 && res.Data) {
      const data = res.Data
      formData.name = data.Name
      formData.activityType = data.ActivityType
      formData.joinType = data.JoinType
      formData.foldConfigList = data.FoldConfigList || []
      formData.remainBudget = data.RemainBudget / 100
      originalRemainBudget.value = data.RemainBudget / 100
      formData.totalBudget = data.TotalBudget / 100
      originalTotalBudget.value = data.TotalBudget / 100
      formData.openBudget = data.OpenBudget
      formData.budgetDesc = data.BudgetDesc

      // 设置日期范围
      dateRange.value = [data.BeginTime, data.EndTime]

      // 设置规则类型
      if (data.RuleType === RuleType.MedalBoth) {
        ruleTypeArray.value = [RuleType.MedalRight, RuleType.MedalDiscount]
      } else {
        formData.ruleType = data.RuleType
      }

      // 设置参与项
      if (data.JoinType === JoinType.Shop) {
        // 按商户：ItemDtos 只有 ShopId，需要调接口拿 ShopName
        const shopRes = await getShopItems(mallId.value) as any
        const allShops: any[] = shopRes?.data || shopRes?.d?.data || []
        const shopMap = new Map(allShops.map((s: any) => [s.ID, s.Name]))
        formData.joinItems = data.ItemDtos?.map((item: any) => ({
          shopId: item.ShopId,
          shopName: shopMap.get(item.ShopId) || ''
        })) || []
      } else {
        // 按商品
        formData.joinItems = data.ItemDtos?.map((item: any) => ({
          img: item.Url,
          code: item.ProductCode,
          productId: item.ProductId,
          productName: item.ProductName,
          skuName: item.SkuName,
          skuId: item.SkuId,
          shopId: item.ShopId,
          shopName: item.ShopName,
          store: item.Store,
          sumPrice: item.SumPrice
        })) || []
      }

      // 设置规则
      if (formData.activityType === ActivityType.Medal) {
        medalRules.value = data.RuleDtos?.map((item: any) => ({
          ruleId: item.RuleId,
          conditionList: item.ConditionList?.map((cond: any) => ({
            id: cond.Id,
            name: cond.Name,
            isPro: cond.IsPro,
          })) || [],
          conditionPrice: item.ConditionPrice,
          promotionType: item.PromotionType,
          money: item.PromotionType === PromotionType.Money ? item.Promotion : undefined,
          discount: item.PromotionType === PromotionType.Discount ? item.Promotion : undefined,
          promotionLimit: item.PromotionLimit,
          promotion: item.Promotion
        })) || []
      } else {
        cardLevelRules.value = data.RuleDtos?.map((item: any) => ({
          ruleId: item.RuleId,
          conditionList: item.ConditionList?.map((cond: any) => ({
            id: cond.Id,
            name: cond.Name,
            isPro: cond.IsPro,
            title: cond.Title
          })) || [],
          ruleList: item.RuleList?.map((rule: any) => ({
            conditionPrice: rule.ConditionPrice,
            promotionType: rule.PromotionType,
            money: rule.PromotionType === PromotionType.Money ? rule.Promotion : undefined,
            discount: rule.PromotionType === PromotionType.Discount ? rule.Promotion : undefined,
            promotionLimit: rule.PromotionLimit,
            promotion: rule.Promotion
          })) || []
        })) || []
      }
    } else {
      ElMessage.error(res?.Message || '获取详情数据失败')
    }
  } catch (error) {
    ElMessage.error('获取详情数据失败')
  }
}

// 预算变化
const budgetChange = () => {
  if (formData.id === 0) {
    formData.remainBudget = formData.totalBudget
    return
  }
  const budget = (formData.totalBudget * 1000 - originalTotalBudget.value * 1000 + originalRemainBudget.value * 1000) / 1000
  if (budget < 0) {
    ElMessage.error('活动预算不能低于剩余预算(活动剩余预算为' + originalRemainBudget.value + '元)')
    formData.totalBudget = originalTotalBudget.value
    return
  }
  formData.remainBudget = budget
}

// 选择商品
const handleSelectProduct = async () => {
  if (!dateRange.value[0] || !dateRange.value[1]) {
    ElMessage.warning('请选择活动时间')
    return
  }

  // 先获取同期其他活动已占用的商品/商户
  try {
    const res = await getSamePeriod({
      activityId: Number(formData.id),
      beginTime: formData.beginTime,
      endTime: formData.endTime,
      activityType: formData.activityType,
      mallId: mallId.value
    }, mallId.value) as any

    const joinedProducts: string[] = []
    const joinedShops: number[] = []

    if (res?.Code === 1 && res.Data) {
      // 与 medal.js getSamePeriod 一致：
      // selected_shopIdForProduct = ShopIDList（整商户被同期活动占用）→ 商品弹窗 joinedShops
      if (res.Data.ShopIDList) {
        joinedShops.push(...res.Data.ShopIDList)
      }
      // selected_skuIds = ProductList.SkuID（仅占用具体 SKU）→ 商品弹窗 joinedProducts；
      // 注意 ProductList.ShopID 只进 selected_shopIds 供商户弹窗使用，不进商品弹窗 joinedShops
      if (res.Data.ProductList) {
        for (const item of res.Data.ProductList) {
          joinedProducts.push(item.SkuID)
        }
      }
    }

    // 与 medal.js initSelProduct（joinType==1）一致：当前已选商品的 skuId 也加入排除列表
    for (const item of formData.joinItems) {
      if (item.skuId) {
        joinedProducts.push(item.skuId)
      }
    }

    productSelectDialogRef.value?.open(mallId.value, joinedProducts, joinedShops)
  } catch {
    ElMessage.error('获取同期数据失败')
  }
}

// 商品选择确认回调
const handleProductConfirm = (list: any[]) => {
  for (const item of list) {
    formData.joinItems.push({
      img: item.PhotoFullUrl,
      code: item.ProductCode,
      productId: item.ProductID,
      productName: item.ProductName,
      skuName: item.PropertyValueNames,
      skuId: item.PropertyValueIds,
      shopId: item.ShopId,
      shopName: item.ShopName,
      store: item.StoreCount,
      sumPrice: item.SumPrice
    })
  }
}

// 删除参与项
const handleDeleteItem = (index: number) => {
  const realIndex = (pagination.pageIndex - 1) * pagination.pageSize + index
  formData.joinItems.splice(realIndex, 1)
}

// 选择商户
const handleSellerChoose = async () => {
  if (!dateRange.value[0] || !dateRange.value[1]) {
    ElMessage.warning('请选择活动时间')
    return
  }

  const preSelectedIds = formData.joinItems.map((item: any) => item.shopId).filter(Boolean) as number[]
  shopSelectDialogRef.value?.open(mallId.value, preSelectedIds)
}

// 商户选择确认回调
const handleShopConfirm = (shops: any[]) => {
  formData.joinItems = shops.map((shop: any) => ({
    shopId: shop.ID,
    shopName: shop.Name
  }))
}

// 选择勋章
const handleSelectMedal = () => {
  selectedMedals.value = []
  medalDialogVisible.value = true
}

// 确认选择勋章
const handleConfirmMedal = () => {
  if (selectedMedals.value.length === 0) {
    ElMessage.warning('请选择勋章')
    return
  }

  // 判重
  const exists = medalRules.value.some(item => {
    if (item.conditionList.length !== selectedMedals.value.length) return false
    return selectedMedals.value.every(id => item.conditionList.some((cond: any) => cond.id === id))
  })

  if (exists) {
    ElMessage.warning('选择的勋章已存在，请重新选择')
    return
  }

  const list = selectedMedals.value.map(id => {
    const medal = medalList.value.find((m: any) => m.Id === id)
    return { id, name: medal?.Name || '', isPro: medal?.IsPro || false }
  })

  medalRules.value.push({
    conditionList: list,
    conditionPrice: undefined,
    promotionType: PromotionType.Money,
    money: undefined,
    discount: undefined,
    promotionLimit: undefined,
    promotion: '0'
  })

  medalDialogVisible.value = false
}

// 删除勋章规则
const handleDeleteMedalRule = (index: number) => {
  medalRules.value.splice(index, 1)
}

// 处理优惠上限变化
const handleChangeLimit = (index: number) => {
  const rule = medalRules.value[index]
  if (!rule.promotionLimit) {
    rule.promotionLimit = 0
  }
  if (rule.promotionType === PromotionType.Money) {
    if (parseFloat(rule.money) > parseFloat(rule.promotionLimit)) {
      rule.promotionLimit = rule.money
    }
    if (!rule.conditionPrice || parseFloat(rule.conditionPrice) === 0) {
      rule.promotionLimit = rule.money
    }
  }
}

// 选择卡级
const handleSelectCardLevel = async () => {
  selectedCardLevels.value = []
  selectedVipCardLevels.value = []

  const res:any = await getCardLevel(mallId.value)
  if (res?.Code === 1 && res.Data) {
    cardLevelList.value = res.Data.MallCardLevelList || []
    vipCard.value = res.Data.MemberCardConfig || { Name: '', CardLevelList: [] }
    vipCardList.value = res.Data.MemberCardConfig?.CardLevelList || []
  }

  cardLevelDialogVisible.value = true
}

// 确认选择卡级
const handleConfirmCardLevel = () => {
  if (selectedCardLevels.value.length === 0 && selectedVipCardLevels.value.length === 0) {
    ElMessage.warning('请选择卡级')
    return
  }

  // 判重
  const exists = cardLevelRules.value.some(item => {
    return selectedCardLevels.value.some(id => item.conditionList.some((cond: any) => cond.id === id && !cond.isPro)) ||
      selectedVipCardLevels.value.some(id => item.conditionList.some((cond: any) => cond.id === id && cond.isPro))
  })

  if (exists) {
    ElMessage.warning('选择的卡级已存在，请重新选择')
    return
  }

  const list = [
    ...selectedCardLevels.value.map(id => {
      const card = cardLevelList.value.find((c: any) => c.ID === id)
      return { id, name: card?.Title || '', isPro: false, title: '' }
    }),
    ...selectedVipCardLevels.value.map(id => {
      const card = vipCardList.value.find((c: any) => c.ID === id)
      return { id, name: card?.CardLevelName || '', isPro: true, title: vipCard.value.Name }
    })
  ]

  cardLevelRules.value.push({
    conditionList: list,
    ruleList: [{
      conditionPrice: undefined,
      promotionType: PromotionType.Money,
      money: undefined,
      discount: undefined,
      promotionLimit: undefined,
      promotion: '0'
    }]
  })

  cardLevelDialogVisible.value = false
}

// 删除卡级规则
const handleDeleteCardLevelRule = (index: number) => {
  cardLevelRules.value.splice(index, 1)
}

// 添加子规则
const handleAddSubRule = (index: number) => {
  if (cardLevelRules.value[index].ruleList.length >= 5) {
    return
  }
  cardLevelRules.value[index].ruleList.push({
    conditionPrice: undefined,
    promotionType: PromotionType.Money,
    money: undefined,
    discount: undefined,
    promotionLimit: undefined,
    promotion: '0'
  })
}

// 删除子规则
const handleDeleteSubRule = (index: number, ruleIndex: number) => {
  if (ruleIndex === 0) return
  cardLevelRules.value[index].ruleList.splice(ruleIndex, 1)
}

// 处理卡级优惠上限变化
const handleChangeCardLimit = (index: number) => {
  // 处理优惠上限逻辑
}

// 保存
const handleSave = async () => {
  // 验证
  if (!formData.name) {
    ElMessage.warning('请输入活动名称')
    return
  }
  if (!formData.beginTime || !formData.endTime) {
    ElMessage.warning('请输入活动时间')
    return
  }
  if (formData.joinItems.length === 0) {
    ElMessage.warning('请选择参与商品/参与商户')
    return
  }

  // 准备保存数据
  const saveData = { ...formData }

  if (formData.activityType === ActivityType.Medal) {
    if (ruleTypeArray.value.length === 0) {
      ElMessage.warning('请选择活动规则')
      return
    }

    // 处理勋章规则
    medalRules.value.forEach((item: any) => {
      if (item.promotionType === PromotionType.Money) {
        item.promotion = item.money
      } else {
        item.promotion = item.discount
      }
    })
    saveData.rules = medalRules.value

    if (ruleTypeArray.value.length > 1) {
      saveData.ruleType = RuleType.MedalBoth
    } else {
      saveData.ruleType = ruleTypeArray.value[0]
    }

    const res: any = await saveMedalActivity(saveData, mallId.value)
    if (res?.Code === 1) {
      ElMessage.success('保存成功')
      setTimeout(() => {
        router.push({ name: 'MemberActivity-Index', query: { mallId: mallId.value } })
      }, 500)
    } else {
      ElMessage.error('保存失败：' + (res?.Message || ''))
    }
  } else {
    // 处理卡级规则
    cardLevelRules.value.forEach((item: any) => {
      item.ruleList.forEach((rule: any) => {
        if (rule.promotionType === PromotionType.Money) {
          rule.promotion = rule.money
        } else {
          rule.promotion = rule.discount
        }
      })
    })
    saveData.rules = cardLevelRules.value

    const res: any = await saveMemberActivity(saveData, mallId.value)
    if (res?.Code === 1) {
      ElMessage.success('保存成功')
      setTimeout(() => {
        router.push({ name: 'MemberActivity-Index', query: { mallId: mallId.value } })
      }, 500)
    } else {
      ElMessage.error('保存失败：' + (res?.Message || ''))
    }
  }
}

// 返回
const handleBack = () => {
  router.push({ name: 'MemberActivity-Index', query: { mallId: mallId.value } })
}
</script>

<style scoped lang="scss">
h3 {
  margin-bottom: 10px;
}

.el-divider {
  margin: 10px 0;
}

.el-card {
  margin-bottom: 10px;
}
</style>