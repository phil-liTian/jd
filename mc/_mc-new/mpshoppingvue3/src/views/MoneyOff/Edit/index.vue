<template>
  <el-card  >
    <el-form ref="formRef" :model="formData" label-width="150px">
      <!-- 满减类型 -->
      <el-form-item label="满减类型：" prop="MoneyOffType">
        <el-radio-group v-model="formData.MoneyOffType" :disabled="readOnly">
          <el-radio :value="1">满额立减</el-radio>
          <el-radio :value="2">满件立减</el-radio>
        </el-radio-group>
      </el-form-item>

      <!-- 活动名称 -->
      <el-form-item label="活动名称：" prop="Name">
        <el-input v-model="formData.Name" :disabled="readOnly" style="width: 400px" maxlength="20"
          placeholder="请输入活动名称，限20个字" clearable />
      </el-form-item>

      <!-- 活动有效期 -->
      <el-form-item label="活动有效期：" prop="dateRange" style="width: 550px">
        <el-date-picker v-model="formData.dateRange" :disabled="readOnly" type="datetimerange" range-separator="至"
          start-placeholder="开始时间" end-placeholder="结束时间" value-format="YYYY-MM-DD HH:mm:ss"
          format="YYYY-MM-DD HH:mm:ss" />
      </el-form-item>

      <!-- 活动预算 -->
      <el-form-item label="活动预算：">
        <el-switch v-model="formData.OpenBudget" :disabled="readOnly || formData.ID > 0" active-text="开启" inactive-text="关闭" />
      </el-form-item>

      <!-- 活动总预算 -->
      <template v-if="formData.OpenBudget">
        <el-form-item label="活动总预算（元）：" prop="TotalBudget">
          <el-input-number v-model="formData.TotalBudget" :disabled="readOnly" :precision="2" :min="0" :max="999999.99"
            style="width: 400px" placeholder="请输入活动总预算" controls-position="right" />
          <!-- <el-col style="margin-left: 20px"> -->
            <el-text type="info" style="margin-left: 8px">
              剩余可用预算（元）：{{ formData.RemainBudget }}
            </el-text>
          <!-- </el-col> -->
        </el-form-item>

        <el-form-item label="活动预算说明：" prop="BudgetDesc">
          <el-input v-model="formData.BudgetDesc" :disabled="readOnly" type="textarea" :rows="5" style="width: 400px"
            placeholder="请填写活动预算说明，譬如：满减活动预算有限，先到先得。预算使用完毕后，将不再参与优惠。" maxlength="500" />
        </el-form-item>
      </template>

      <!-- 优惠规则组 -->
      <template v-for="(item, itemIndex) in formData.MoneyOffDiscountList" :key="itemIndex">
        <el-divider />
        <div class="discount-group">
          <div class="group-header">
            <h4>优惠组 {{ itemIndex + 1 }}</h4>
            <el-button size="small" icon="Delete" v-if="itemIndex > 0 && !readOnly" type="danger" plain
              @click="deleteGroup(itemIndex)">
              删除该组优惠
            </el-button>
          </div>

          <!-- 参与方式 -->
          <el-form-item label="参与方式：" :prop="`MoneyOffDiscountList.${itemIndex}.JoinMode`">
            <el-select v-model="item.JoinMode" :disabled="readOnly" style="width: 200px"
              @change="selectMode(itemIndex)">
              <el-option :value="1" label="按商户" />
              <el-option :value="2" label="按商品" />
            </el-select>
          </el-form-item>

          <!-- 按商户 -->
          <template v-if="item.JoinMode === 1">
            <el-form-item label="参与商户：">
              <el-radio-group v-model="item.JoinType"
                :disabled="readOnly || (formData.MoneyOffDiscountList.length > 1 && itemIndex > 0)"
                @change="changeJoinShop(itemIndex)">
                <el-radio :value="1">全部</el-radio>
                <el-radio :value="2">按业态/商户选择</el-radio>
              </el-radio-group>
              <el-button v-if="item.JoinType === 2" type="primary" link @click="openShopSelect(itemIndex)"
                style="margin-left: 20px">
                已选择{{ item.Items?.length || 0 }}家商户，点击修改
                <el-icon>
                  <ArrowRight />
                </el-icon>
              </el-button>
            </el-form-item>

            <!-- 跨店满减 -->
            <el-form-item label="跨店满减：">
              <el-switch v-model="item.IsCrossShop" :disabled="readOnly" active-text="开启" inactive-text="关闭" />
              <el-col>
                <el-text type="info">
                  关闭后则按单店铺计算满减规则
                </el-text>
              </el-col>
            </el-form-item>

            <!-- 商户预算配置 -->
            <el-form-item v-if="formData.OpenBudget && item.JoinType === 2" label="">
              <el-button icon="Setting" type="primary" plain @click="openBudgetConfig(itemIndex)">
                配置单商户预算（当前商户预算：{{ calculateShopBudget(itemIndex) }}元）
              </el-button>
            </el-form-item>
          </template>

          <!-- 按商品 -->
          <template v-else>
            <el-form-item label="参与商品：">
              <el-space :size="10">
                <el-button plain size="small" type="primary" @click="openProductSelect(itemIndex)">
                  +选择商品
                </el-button>
                <el-text type="primary">已选{{ item.Items?.length || 0 }}款商品</el-text>
              </el-space>
            </el-form-item>

            <!-- 商品列表 -->
            <el-form-item v-if="item.Items && item.Items.length > 0" label="">
              <el-table :data="getPagedProducts(itemIndex)" style="width: 100%">
                <el-table-column label="商品图片" width="100">
                  <template #default="{ row }">
                    <el-image :src="formatImgUrl(row.PhotoFullUrl)" style="width: 50px; height: 50px;margin: 8px 0;" fit="cover" />
                  </template>
                </el-table-column>
                <el-table-column prop="ProductCode" label="商品编码" width="100" />
                <el-table-column prop="ShopName" label="商户名" width="200" />
                <el-table-column prop="ProductName" label="商品名称" width="250" />
                <el-table-column prop="PropertyValueNames" label="规格名称" width="100" />
                <el-table-column prop="StoreCount" label="库存" width="80" />
                <el-table-column prop="SumPrice" label="销售价(元)" width="100" />
                <el-table-column label="操作" width="80" fixed="right">
                  <template #default="{ row }">
                    <el-space wrap style="margin:12px 0;">
                      <el-button icon="Delete" type="danger" plain size="small"
                        @click="deleteProduct(itemIndex, row.PropertyValueIds)">
                        删除
                      </el-button>
                    </el-space>

                  </template>
                </el-table-column>
              </el-table>
              <el-pagination v-if="item.Items.length > 5" :current-page="getProductPage(itemIndex)" :page-size="5"
                :total="item.Items.length" layout="prev, pager, next" small style="margin-top: 10px"
                @current-change="(page: number) => changeProductPage(itemIndex, page)" />
            </el-form-item>
          </template>

          <!-- 优惠规则类型 -->
          <el-form-item label="优惠规则：">
            <el-radio-group v-model="item.DiscountRuleType" :disabled="readOnly"
              @change="changeDiscountRuleType(itemIndex)">
              <el-radio :value="1">阶梯满减</el-radio>
              <el-radio :value="2">循环满减</el-radio>
            </el-radio-group>
            <el-col v-if="item.DiscountRuleType === 1">
              <el-text type="info">
                提醒：每级优惠不叠加，如：满足二级优惠条件后则不再享有一级优惠。最多支持五级优惠。
              </el-text>
            </el-col>
          </el-form-item>

          <!-- 优惠规则列表 -->
          <template v-if="item.DiscountRuleList && item.DiscountRuleList.length > 0">
            <div v-for="(rule, ruleIndex) in item.DiscountRuleList" :key="ruleIndex" class="sub-item">
              <div class="sub-item-header">
                <span>{{ getChineseNumber(ruleIndex + 1) }}级优惠</span>
                <el-button icon="Delete" size="small" v-if="ruleIndex > 0 && item.DiscountRuleType === 1 && !readOnly" type="danger"
                  plain @click="deleteSubItem(itemIndex, ruleIndex)">
                  删除
                </el-button>
              </div>

              <!-- 优惠门槛 -->
              <el-form-item label="优惠门槛：">
                <el-text style="margin-right: 10px">
                  {{ item.DiscountRuleType === 2 ? '每' : '' }}满
                </el-text>
                <el-input-number v-model="rule.SatisfyAmount" :disabled="readOnly"
                  :precision="formData.MoneyOffType === 1 ? 2 : 0"
                  :max="formData.MoneyOffType === 1 ? 999999.99 : 999999" style="width: 200px"
                  :placeholder="formData.MoneyOffType === 1 ? '请输入金额' : '请输入件数'" controls-position="right" />
                <el-text style="margin-left: 10px">
                  {{ formData.MoneyOffType === 1 ? '元' : '件' }}
                </el-text>
              </el-form-item>

              <!-- 优惠内容 -->
              <el-form-item label="优惠内容：">
                <el-radio-group v-model="rule.DiscountType" :disabled="readOnly"
                  @change="showConcessionContent(itemIndex, ruleIndex)">
                  <el-radio :value="1">订单优惠</el-radio>
                  <el-radio v-if="item.DiscountRuleType === 1" :value="2">
                    订单打折
                  </el-radio>
                </el-radio-group>
              </el-form-item>

              <!-- 订单优惠金额 -->
              <el-form-item v-if="rule.DiscountType === 1" label="">
                <el-input-number v-model="rule.Discount" :disabled="readOnly" :precision="2"
                  :max="999999.99"
                  style="width: 200px" placeholder="请输入金额" controls-position="right" />
                <el-text style="margin-left: 10px">元</el-text>
              </el-form-item>

              <!-- 订单打折 -->
              <el-form-item v-if="rule.DiscountType === 2" label="">
                <el-input-number v-model="rule.Discount" :disabled="readOnly" :precision="1" :min="0.1" :max="9.9"
                  style="width: 200px" placeholder="请输入折扣" controls-position="right" />
                <el-text style="margin-left: 10px">折</el-text>
                <el-col>
                  <el-text type="info">
                    请输入正确的折扣，如5，8.5等，减免折扣请勿超过9.9折
                  </el-text>
                </el-col>
              </el-form-item>

              <!-- 单笔最高优惠 -->
              <template v-if="item.DiscountRuleType === 2">
                <el-form-item label="">
                  <el-text>单笔订单最高可优惠</el-text>
                </el-form-item>
                <el-form-item label="">
                  <el-input-number v-model="rule.LimitAmount" :disabled="readOnly" :precision="2"
                    :max="999999.99" :value-on-clear="undefined" style="width: 200px" placeholder="留空则不限" controls-position="right" />
                  <el-text style="margin-left: 10px">元</el-text>
                </el-form-item>
              </template>
            </div>
          </template>

          <!-- 添加多级优惠 -->
          <el-form-item v-if="item.DiscountRuleType === 1 && !readOnly" label="">
            <el-button icon="Plus" v-if="!item.DiscountRuleList || item.DiscountRuleList.length < 5" type="primary"
              plain @click="addSubItem(itemIndex)">
              添加{{ getChineseNumber((item.DiscountRuleList?.length || 0) + 1) }}级优惠
            </el-button>
          </el-form-item>
        </div>
      </template>

      <!-- 添加更多优惠 -->
      <el-divider />
      <el-form-item v-if="!readOnly && canAddMore" label="">
        <el-button icon="Plus" plain type="primary" @click="addItem">添加更多优惠</el-button>
      </el-form-item>

      <!-- 底部按钮 -->
      <el-form-item v-if="!readOnly" label-width="150px">
        <el-space :size="20">
          <el-button type="primary" :loading="saving" @click="handleSave">
            保存
          </el-button>
          <el-button @click="handleCancel">取消</el-button>
        </el-space>
      </el-form-item>
    </el-form>
  </el-card>

  <!-- 商户选择弹窗 -->
  <ShopSelect ref="shopSelectRef" :disabled="readOnly" :mall-id="formData.MallID"
    :selected-shops="selectedShopsForDialog" @select-shop="handleShopSelect" />

  <!-- 商品选择弹窗 -->
  <ProductSelectDialog v-model:show="productSelectVisible" :mall-id="formData.MallID" :joined-product-ids="joinedProductIds" :joined-shop-ids="joinedShopIds" @confirm="handleProductSelect" />

  <!-- 预算配置弹窗 -->
  <BudgetConfigDialog v-model:show="budgetConfigVisible" :disabled="readOnly"
    :total-budget="formData.TotalBudget"
    :group-total-budget="currentGroupTotalBudget"
    :group-remain-budget="currentGroupRemainBudget"
    :all-group-allocated="allGroupAllocated"
    :shop-ids="currentBudgetShopIds" :budget-list="currentBudgetList"
    @confirm="handleBudgetConfig" />
</template>

<script lang="ts" setup>
import { ref, reactive, computed, onMounted, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import { ArrowRight } from '@element-plus/icons-vue'
import dayjs from 'dayjs'
import ShopSelect from '@/components/ShopSelect/index.vue'
import ProductSelectDialog from './components/ProductSelect.vue'
import BudgetConfigDialog from './components/BudgetConfigDialog.vue'
import { getMoneyOffDetail, saveMoneyOff } from './api'
import type {
  MoneyOffGetListModel,
  MoneyOffDiscountItem,
  DiscountRule
} from './etypes'
import { formatImgUrl } from '@/utils/img'
import store from '@/store'

const route = useRoute()
const router = useRouter()

const formRef = ref()
const shopSelectRef = ref()

const readOnly = ref(false)
const saving = ref(false)
const currentShopIndex = ref(0)
const currentProductIndex = ref(0)
const productPagination = ref<Record<number, number>>({})

const originalTotalBudget = ref(0)

// 弹窗控制
const productSelectVisible = ref(false)
const budgetConfigVisible = ref(false)

// 预算配置弹窗参数
const currentBudgetShopIds = ref<number[]>([])
const currentBudgetList = ref<any[]>([])

// 表单数据
const formData = reactive<MoneyOffGetListModel>({
  ID: 0,
  MallID: store.getters.mallId,
  Name: '',
  MoneyOffType: 1,
  BeginTime: '',
  EndTime: '',
  OpenBudget: false,
  TotalBudget: undefined as any,
  RemainBudget: 0,
  ShopRemainBudget: 0,
  BudgetDesc: '',
  dateRange: [],
  MoneyOffDiscountList: [
    {
      UniqueCode: '',
      JoinMode: 1,
      JoinType: 1,
      IsCrossShop: true,
      Items: [],
      DiscountRuleType: 1,
      DiscountRuleList: [
         {
          SatisfyAmount: 0,
          DiscountType: 1,
          Discount: 0,
          LimitAmount: undefined
        }
      ],
      MoneyOffBudgetList: []
    }
  ]
})

// 商户选择弹窗所需的已选数据
const selectedShopsForDialog = computed(() => {
  const index = currentShopIndex.value
  const item = formData.MoneyOffDiscountList[index]
  if (!item || !item.Items || item.Items.length === 0) return []
  return [{
    mallId: formData.MallID,
    shopId: item.Items.map((i) => i.ShopId!).filter(Boolean)
  }]
})

// 计算属性：是否可以添加更多优惠
const canAddMore = computed(() => {
  const hasAllShop = formData.MoneyOffDiscountList.some(
    (item) => item.JoinMode === 1 && item.JoinType === 1
  )
  return !hasAllShop
})

// 获取分页后的商品数据
const getPagedProducts = (itemIndex: number) => {
  const item = formData.MoneyOffDiscountList[itemIndex]
  if (!item.Items) return []
  const page = productPagination.value[itemIndex] || 1
  const start = (page - 1) * 5
  return item.Items.slice(start, start + 5)
}

// 获取商品当前页
const getProductPage = (itemIndex: number) => {
  return productPagination.value[itemIndex] || 1
}

// 初始化数据
const initData = async () => {
  const id = Number(route.query.id || 0)
  const mallID = Number(route.query.mallID || store.getters.mallId)

  formData.MallID = mallID
  readOnly.value = route.query.readOnly === 'true' || route.query.readOnly === '1'

  if (id > 0) {
    const result = await getMoneyOffDetail({ MallID: mallID, ID: id }) as any
    if (result?.Code === 1 && result.Data) {
      const data = result.Data
      formData.ID = data.ID
      formData.Name = data.Name
      formData.MoneyOffType = data.MoneyOffType
      formData.BeginTime = data.BeginTime
      formData.EndTime = data.EndTime
      formData.OpenBudget = data.OpenBudget
      formData.TotalBudget = parseFloat((data.TotalBudget / 100).toFixed(2))
      formData.RemainBudget = parseFloat(((data.RemainBudget + data.ShopRemainBudget) / 100).toFixed(2))
      originalTotalBudget.value = formData.TotalBudget
      formData.ShopRemainBudget = data.ShopRemainBudget
      formData.BudgetDesc = data.BudgetDesc
      formData.MoneyOffDiscountList = (data.MoneyOffDiscountList || []).map((item: any) => ({
        ...item,
        DiscountRuleList: (item.DiscountRuleList || []).map((rule: any) => ({
          ...rule,
          // 数据库存小数（0.85），UI展示折扣值需要 ×10（8.5折），对应 Edit.cshtml 第415行 value=@(subItem.Discount * 10)
          Discount: rule.DiscountType === 2 ? rule.Discount * 10 : rule.Discount,
          // LimitAmount 为 0 或空时视为不填（不限），与原始逻辑一致（input 留空即不限）
          LimitAmount: rule.LimitAmount || undefined
        })),
        MoneyOffBudgetList: (item.MoneyOffBudgetList || []).map((b: any) => ({
          ...b,
          TotalBudget: b.TotalBudget / 100,
          RemainBudget: b.RemainBudget / 100
        }))
      }))

      // 设置日期范围
      formData.dateRange = [
        dayjs(data.BeginTime).format('YYYY-MM-DD HH:mm:ss'),
        dayjs(data.EndTime).format('YYYY-MM-DD HH:mm:ss')
      ]

      // 初始化分页
      formData.MoneyOffDiscountList.forEach((_item, index) => {
        productPagination.value[index] = 1
      })
    } else {
      ElMessage.error(result?.Message || '获取详情失败')
    }
  }
}

// 切换参与方式
const selectMode = (index: number) => {
  const item = formData.MoneyOffDiscountList[index]
  item.Items = []
  if (item.JoinMode === 1 && index > 0) {
    item.JoinType = 2
  }
}

// 切换参与商户类型
const changeJoinShop = (index: number) => {
  const item = formData.MoneyOffDiscountList[index]
  if (item.JoinType === 1) {
    item.Items = []
  }
}

// 切换优惠规则类型
const changeDiscountRuleType = (index: number) => {
  const item = formData.MoneyOffDiscountList[index]
  if (item.DiscountRuleType === 2) {
    // 循环满减：只保留一级优惠，且不支持打折（DiscountType=2），强制重置为减金额
    const first = { ...(item.DiscountRuleList![0] || {}), DiscountType: 1, Discount: 0, LimitAmount: undefined }
    item.DiscountRuleList = [first]
  }
}

// 显示优惠内容
const showConcessionContent = (itemIndex: number, ruleIndex: number) => {
  const rule = formData.MoneyOffDiscountList[itemIndex].DiscountRuleList![ruleIndex]
  rule.Discount = 0
  rule.LimitAmount = undefined
}

// 添加子项（多级优惠）
const addSubItem = (itemIndex: number) => {
  const item = formData.MoneyOffDiscountList[itemIndex]
  item.DiscountRuleList!.push({
    SatisfyAmount: null,
    DiscountType: 1,
    Discount: null,
    LimitAmount: null
  })
}

// 删除子项
const deleteSubItem = (itemIndex: number, ruleIndex: number) => {
  const item = formData.MoneyOffDiscountList[itemIndex]
  item.DiscountRuleList!.splice(ruleIndex, 1)
}

// 添加优惠组
const addItem = () => {
  formData.MoneyOffDiscountList.push({
    UniqueCode: '',
    JoinMode: 1,
    JoinType: 2,
    IsCrossShop: true,
    Items: [],
    DiscountRuleType: 1,
    DiscountRuleList: [
      {
        SatisfyAmount: 0,
        DiscountType: 1,
        Discount: 0,
        LimitAmount: 0
      }
    ],
    MoneyOffBudgetList: []
  })
}

// 删除优惠组
const deleteGroup = (index: number) => {
  formData.MoneyOffDiscountList.splice(index, 1)
}

// 打开商户选择
const openShopSelect = (index: number) => {
  currentShopIndex.value = index
  shopSelectRef.value?.handleOpen(false)
}

// 处理商户选择（对应原始 JS 第267-286行：校验商户是否与其他组重叠）
const handleShopSelect = (selectedShops: any[]) => {
  const currentIdx = currentShopIndex.value
  const selectedIds = selectedShops.map((s) => s.id)

  // 收集其他优惠组已选商户 ID
  const otherIds = formData.MoneyOffDiscountList
    .filter((_, i) => i !== currentIdx)
    .filter((d) => d.JoinMode === 1 && d.JoinType === 2)
    .flatMap((d) => (d.Items || []).map((item: any) => item.ShopId))

  const duplicates = selectedShops.filter((s) => otherIds.includes(s.id)).map((s) => s.name)
  if (duplicates.length > 0) {
    ElMessage.warning(`商户【${duplicates.join('，')}】重复`)
    return
  }

  const item = formData.MoneyOffDiscountList[currentIdx]
  item.Items = selectedShops.map((shop) => ({
    ShopId: shop.id,
    ShopName: shop.name
  }))
}

// 打开商品选择
const joinedProductIds = ref<string[]>([])
const joinedShopIds = ref<number[]>([])

const openProductSelect = (index: number) => {
  currentProductIndex.value = index

  // 与原始 select-sku.js openModal 逻辑一致：
  // - 当前档位自身已选的 PropertyValueIds 视为已参加（编辑时不能再重复选）
  // - 其他档位：按商户(JoinMode===1) 已选的 ShopId 归入 joinedShops；按商品(JoinMode===2) 已选的 PropertyValueIds 归入 joinedProducts
  const products: string[] = []
  const shops: number[] = []
  formData.MoneyOffDiscountList.forEach((item, i) => {
    if (!item.Items || item.Items.length === 0) return
    if (i === index) {
      // 当前档位自身已选商品也标记已参加（防止重复）
      item.Items.forEach((v: any) => {
        if (v.PropertyValueIds) products.push(v.PropertyValueIds)
      })
    } else {
      if (item.JoinMode === 1) {
        // 按商户参与：把已选商户 ShopId 加入 joinedShops
        item.Items.forEach((v: any) => {
          if (v.ShopId) shops.push(Number(v.ShopId))
   })
      } else {
        // 按商品参与：把已选商品 PropertyValueIds 加入 joinedProducts
        item.Items.forEach((v: any) => {
          if (v.PropertyValueIds) products.push(v.PropertyValueIds)
        })
      }
    }
  })
  joinedProductIds.value = products
  joinedShopIds.value = shops
  productSelectVisible.value = true
}

// 处理商品选择
const handleProductSelect = (selectedProducts: any[]) => {
  const item = formData.MoneyOffDiscountList[currentProductIndex.value]
  item.Items = selectedProducts.map((product) => ({
    ProductId: product.ProductID,
    ProductCode: product.ProductCode,
    ProductName: product.ProductName,
    PropertyValueIds: product.PropertyValueIds,
    PropertyValueNames: product.PropertyValueNames,
    ShopId: product.ShopId,
    ShopName: product.ShopName,
    PhotoFullUrl: product.PhotoFullUrl,
    StoreCount: product.StoreCount,
    SumPrice: product.SumPrice
  }))
  productSelectVisible.value = false
}

// 删除商品
const deleteProduct = (itemIndex: number, propertyValueIds: string) => {
  const item = formData.MoneyOffDiscountList[itemIndex]
  if (item.Items) {
    item.Items = item.Items.filter(
      (i) => i.PropertyValueIds !== propertyValueIds
    )
  }
}

// 商品分页
const changeProductPage = (itemIndex: number, page: number) => {
  productPagination.value[itemIndex] = page
}

// 计算商户预算
const calculateShopBudget = (index: number) => {
  const item = formData.MoneyOffDiscountList[index]
  if (!item.MoneyOffBudgetList || item.MoneyOffBudgetList.length === 0) {
    return 0
  }
  return item.MoneyOffBudgetList.reduce((sum, budget) => {
    return sum + budget.TotalBudget
  }, 0)
}

// 计算所有组已配置的 TotalBudget 总和
const allGroupAllocated = computed(() =>
  formData.MoneyOffDiscountList.reduce((sum, item) => {
    return sum + (item.MoneyOffBudgetList || []).reduce((s: number, b: any) => s + (Number(b.TotalBudget) || 0), 0)
  }, 0)
)

// 当前打开弹框的组的 groupTotalBudget / groupRemainBudget
const currentGroupTotalBudget = computed(() => {
  const item = formData.MoneyOffDiscountList[currentShopIndex.value]
  if (!item) return 0
  return (item.MoneyOffBudgetList || []).reduce((s: number, b: any) => s + (Number(b.TotalBudget) || 0), 0)
})
const currentGroupRemainBudget = computed(() => {
  const item = formData.MoneyOffDiscountList[currentShopIndex.value]
  if (!item) return 0
  return (item.MoneyOffBudgetList || []).reduce((s: number, b: any) => s + (Number(b.RemainBudget) || 0), 0)
})

// 打开预算配置
const openBudgetConfig = (index: number) => {
  currentShopIndex.value = index
  const item = formData.MoneyOffDiscountList[index]
  currentBudgetShopIds.value = item.Items?.map((i) => i.ShopId!).filter(Boolean) || []

  // 以 item.Items（已选商户）为基准，从 MoneyOffBudgetList 里匹配预算，补全 ShopName
  // 注意：item.Items 里是 ShopId（小写d），MoneyOffBudgetList 里是 ShopID（大写D），需统一用数值比较
  const existingMap = new Map((item.MoneyOffBudgetList || []).map((b: any) => [Number(b.ShopID), b]))
  currentBudgetList.value = (item.Items || []).map((shop: any) => {
    const shopId = Number(shop.ShopId)
    const existing = existingMap.get(shopId)
    const redata =  {
      ShopID: shopId,
      ShopName: shop.ShopName || '',
      TotalBudget: existing?.TotalBudget ?? null,
      RemainBudget: existing?.RemainBudget ?? null,
      ID: existing?.ID ?? 0,
    }
    return redata
  })
  budgetConfigVisible.value = true
}

// 处理预算配置
const handleBudgetConfig = (budgetList: any[]) => {
  const item = formData.MoneyOffDiscountList[currentShopIndex.value]
  item.MoneyOffBudgetList = budgetList
  budgetConfigVisible.value = false
}

// 获取中文数字
const getChineseNumber = (num: number): string => {
  const map: Record<number, string> = {
    1: '一',
    2: '二',
    3: '三',
    4: '四',
    5: '五',
    6: '六'
  }
  return map[num] || num.toString()
}

// 保存
const handleSave = async () => {
  if (saving.value) return

  try {
    await formRef.value?.validate()
  } catch {
    return
  }

  saving.value = true

  try {
    const saveData = {
      ID: formData.ID,
      MallID: formData.MallID,
      MoneyOffType: formData.MoneyOffType,
      Name: formData.Name,
      BeginTime: formData.dateRange?.[0] || '',
      EndTime: formData.dateRange?.[1] || '',
      OpenBudget: formData.OpenBudget,
      TotalBudget: formData.OpenBudget ? Math.round((formData.TotalBudget || 0) * 100) : 0,
      BudgetDesc: formData.BudgetDesc,
      Status: 1,
      IsOnline: false,
      MoneyOffDiscountList: formData.MoneyOffDiscountList.map((item) => ({
        UniqueCode: item.UniqueCode,
        JoinMode: item.JoinMode,
        JoinType: item.JoinMode === 2 ? 3 : item.JoinType,
        IsCrossShop: item.IsCrossShop,
        Items: item.Items,
        DiscountRuleType: item.DiscountRuleType,
        DiscountRuleList: item.DiscountRuleList!.map((rule) => ({
          SatisfyAmount: rule.SatisfyAmount,
          DiscountType: rule.DiscountType,
          Discount:
            rule.DiscountType === 2
              ? Math.round(rule.Discount * 10) / 100
              : rule.Discount,
          LimitAmount: rule.LimitAmount
        })),
        BudgetList: item.MoneyOffBudgetList?.filter((b) => b.TotalBudget > 0).map((budget) => ({
          ShopID: budget.ShopID,
          TotalBudget: Math.round((budget.TotalBudget || 0) * 100)
        })) || []
      }))
    }

    const result = await saveMoneyOff(saveData) as any
    if (result?.Code === 1) {
      ElMessage.success('保存成功')
      router.push({
        name: 'MoneyOff-Index',
        query: { mallID: String(formData.MallID) }
      })
    } else {
      ElMessage.error(result?.Message || '保存失败')
    }
  } catch {
    ElMessage.error('保存失败，请重试')
  } finally {
    saving.value = false
  }
}

// 取消
const handleCancel = () => {
  router.back()
}

onMounted(() => {
  initData()
})

watch(() => formData.TotalBudget, (newVal) => {
  if (formData.ID > 0 && originalTotalBudget.value > 0) {
    const usedBudget = parseFloat((originalTotalBudget.value - formData.RemainBudget).toFixed(2))
    formData.RemainBudget = parseFloat(Math.max(0, (newVal || 0) - usedBudget).toFixed(2))
  }
})
</script>

<style scoped lang="scss">
.discount-group {
  padding: 20px;
  border: 1px solid #e4e7ed;
  border-radius: 4px;
  margin-top: 10px;

  .group-header {
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin-bottom: 20px;

    h4 {
      margin: 0;
      font-size: 16px;
      font-weight: 600;
    }
  }

  .sub-item {
    background-color: #f5f7fa;
    padding: 15px;
    border-radius: 4px;
    margin-bottom: 15px;

    .sub-item-header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      padding-bottom: 10px;
      margin-bottom: 15px;
      border-bottom: 1px dashed #dcdfe6;

      span {
        font-weight: 600;
      }
    }
  }
}
</style>