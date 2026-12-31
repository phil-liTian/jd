<!-- 商品选择弹窗组件，支持两步式选择和价格设置 -->
<template>
  <el-dialog v-model="showProxy" title="选择商品" width="90%" :close-on-click-modal="false" @open="handleOpen"
    @close="handleClose">
    <!-- 两步式进度条 -->
    <div class="progressive-tabs">
      <div :class="['tab-item', { active: currentStep === 1 }]">选择商品</div>
      <div :class="['tab-item', { active: currentStep === 2 }]">设置拼团价</div>
    </div>

    <!-- 第一步：选择商品 -->
    <div v-show="currentStep === 1" class="step-content">
      <el-form :inline="true" :model="searchForm" class="search-form">
        <el-form-item label="商户">
          <el-select v-model="searchForm.shopId" placeholder="全部" clearable filterable style="width: 200px">
            <el-option label="全部" :value="0" />
            <el-option v-for="shop in shopList" :key="shop.ShopID" :label="shop.ShopName" :value="shop.ShopID" />
          </el-select>
        </el-form-item>
        <el-form-item label="关键词">
          <el-input v-model="searchForm.keyword" placeholder="商品名称/编码" clearable style="width: 200px" />
        </el-form-item>
        <!-- <el-form-item label="活动时间">
          <el-date-picker
            v-model="searchForm.STime"
            type="datetime"
            placeholder="开始时间"
            format="YYYY-MM-DD HH:mm"
            value-format="YYYY-MM-DD HH:mm:ss"
            clearable
            style="width: 180px"
          />
          <el-date-picker
            v-model="searchForm.ETime"
            type="datetime"
            placeholder="结束时间"
            format="YYYY-MM-DD HH:mm"
            value-format="YYYY-MM-DD HH:mm:ss"
            clearable
            style="width: 180px"
          />
        </el-form-item> -->
        <el-form-item>
          <el-button type="primary" :icon="Search" @click="handleSearch">查询</el-button>
          <el-button :icon="RefreshLeft" @click="handleReset">重置</el-button>
        </el-form-item>
      </el-form>

      <el-table v-loading="loading" :data="productList" border stripe row-key="SpecID" style="width: 100%">
        <el-table-column width="100" align="center">
          <template #header>
            <el-checkbox :model-value="isCurrentPageAllSelected" :indeterminate="isCurrentPageIndeterminate"
              @change="handleToggleAllOnPage" />
          </template>
          <template #default="{ row }">
            <span v-if="row.IsJoin" style="color: #f56c6c; font-weight: bold;">已参加</span>
            <el-checkbox v-else :model-value="isRowSelected(row)"
              @change="(val: any) => handleRowToggle(row, val)" />
          </template>
        </el-table-column>
        <el-table-column label="商品图片" width="100" align="center">
          <template #default="{ row }">
            <el-image :src="formatImgUrl(row.PhotoUrl)" fit="cover" style="width: 60px; height: 60px" />
          </template>
        </el-table-column>
        <el-table-column prop="ProductName" label="商品名称" min-width="200" />
        <el-table-column prop="ProductCode" label="商品编码" width="150" />
        <el-table-column prop="PropertyValueNames" label="规格" min-width="150" />
        <el-table-column label="销售价" width="100" align="center">
          <template #default="{ row }">
            {{ row.MarketPrice?.toFixed(2) }}
          </template>
        </el-table-column>
        <el-table-column prop="StoreCount" label="库存" width="100" align="center" />

        <el-table-column label="权重" width="150" align="center">
          <template #default="{ row }">
            <el-input-number v-model="row.Rank" :min="0" :max="9999" controls-position="right" size="small" />
          </template>
        </el-table-column>
      </el-table>

      <el-pagination v-model:current-page="pagination.pageIndex" v-model:page-size="pagination.pageSize"
        :total="pagination.total" :page-sizes="[5, 10, 20, 50]" layout="total, sizes, prev, pager, next"
        @size-change="handleSizeChange" @current-change="handlePageChange" style="margin-top: 20px" />
    </div>

    <!-- 第二步：设置拼团价 -->
    <div v-show="currentStep === 2" class="step-content">
      <el-table :data="selectedProducts" border stripe style="width: 100%">
        <el-table-column label="商品信息" min-width="250">
          <template #default="{ row }">
            <div style="display: flex; align-items: center; gap: 10px">
              <el-image :src="formatImgUrl(row.PhotoUrl)" fit="cover" style="width: 60px; height: 60px" />
              <div>
                <div>{{ row.ProductName }}</div>
                <div style="color: #999; font-size: 12px">{{ row.PropertyValueNames }}</div>
              </div>
            </div>
          </template>
        </el-table-column>
        <el-table-column prop="ProductCode" label="商品编码" width="140" />
        <el-table-column prop="ShopName" label="商户名" min-width="130" />
        <el-table-column label="销售价(元)" width="100" align="center">
          <template #default="{ row }">
            {{ row.MarketPrice?.toFixed(2) }}
          </template>
        </el-table-column>
        <el-table-column prop="StoreCount" label="库存" width="80" align="center" />
        <el-table-column label="拼团库存" width="150" align="center">
          <template #default="{ row }">
            <el-input-number v-model="row.GroupStock" :min="0" :max="row.StoreCount" controls-position="right"
              size="small" />
          </template>
        </el-table-column>

        <!-- 普通拼团 -->
        <template v-if="gaType === GAType.GeneralGroup">
          <el-table-column label="拼团价(元)" width="650" align="center">
            <template #default="{ row }">
              <div class="price-input-group">
                拼团价
                <el-input-number
                  v-model="row.GroupLadderItems[0].GroupPrice"
                  :min="0.01"
                  :max="row.MarketPrice > 0.01 ? parseFloat((row.MarketPrice - 0.01).toFixed(2)) : 0.01"
                  :precision="2"
                  controls-position="right" size="small" style="width: 140px"
                  @change="handleGroupPriceChange(row, 0)" />
                <span>元 需支付</span>
                <el-input-number
                  v-model="row.GroupLadderItems[0].Price"
                  :min="0"
                  :max="row.GroupLadderItems[0].GroupPrice"
                  :precision="2"
                  controls-position="right" size="small" style="width: 140px"
                  @change="handlePayPriceChange(row, 0)" />
                <span>元+</span>
                <el-input-number v-model="row.GroupLadderItems[0].Points" :min="0" :max="999999" disabled
                  controls-position="right" size="small" style="width: 140px" />
                <span>积分</span>
              </div>
            </template>
          </el-table-column>
          <!-- 普通拼团团长价 -->
          <el-table-column v-if="isParentDisCount" label="团长价(元)" width="650" align="center">
            <template #default="{ row }">
              <div class="price-input-group">
                团长价
                <el-input-number
                  v-model="row.GroupLadderItems[1].GroupPrice"
                  :min="0.01"
                  :max="row.GroupLadderItems[0].GroupPrice > 0.01 ? parseFloat((row.GroupLadderItems[0].GroupPrice - 0.01).toFixed(2)) : 0.01"
                  :precision="2"
                  controls-position="right" size="small" style="width: 140px"
                  @change="handleLeaderPriceChange(row, 1, 0)" />
                <span>元 需支付</span>
                <el-input-number
                  v-model="row.GroupLadderItems[1].Price"
                  :min="0"
                  :max="row.GroupLadderItems[1].GroupPrice"
                  :precision="2"
                  controls-position="right" size="small" style="width: 140px"
                  @change="handlePayPriceChange(row, 1)" />
                <span>元+</span>
                <el-input-number v-model="row.GroupLadderItems[1].Points" :min="0" :max="999999" disabled
                  controls-position="right" size="small" style="width: 140px" />
                <span>积分</span>
              </div>
            </template>
          </el-table-column>
        </template>

        <!-- 阶梯拼团 -->
        <template v-else>
          <el-table-column v-for="index in groupCount" :key="`ladder-${index}`" :label="`第${index}阶梯拼团价(元)`" width="650"
            align="center">
            <template #default="{ row }">
              <div class="price-input-group">
                拼团价
                <el-input-number
                  v-model="row.GroupLadderItems[index - 1].GroupPrice"
                  :min="0.01"
                  :max="row.MarketPrice > 0.01 ? parseFloat((row.MarketPrice - 0.01).toFixed(2)) : 0.01"
                  :precision="2"
                  controls-position="right" size="small" style="width: 140px"
                  @change="handleGroupPriceChange(row, index - 1)" />
                <span>元 需支付</span>
                <el-input-number
                  v-model="row.GroupLadderItems[index - 1].Price"
                  :min="0"
                  :max="row.GroupLadderItems[index - 1].GroupPrice"
                  :precision="2"
                  controls-position="right" size="small" style="width: 140px"
                  @change="handlePayPriceChange(row, index - 1)" />
                <span>元+</span>
                <el-input-number v-model="row.GroupLadderItems[index - 1].Points" :min="0" :max="999999" disabled
                  controls-position="right" size="small" style="width: 140px" />
                <span>积分</span>
              </div>
            </template>
          </el-table-column>
          <!-- 阶梯团长价 -->
          <template v-if="isParentDisCount">
            <el-table-column v-for="index in groupCount" :key="`ladder-leader-${index}`" :label="`第${index}阶梯团长价(元)`"
              width="650" align="center">
              <template #default="{ row }">
                <div class="price-input-group">
                  团长价
                  <el-input-number
                    v-model="row.GroupLadderItems[groupCount + index - 1].GroupPrice"
                    :min="0.01"
                    :max="row.GroupLadderItems[index - 1].GroupPrice > 0.01 ? parseFloat((row.GroupLadderItems[index - 1].GroupPrice - 0.01).toFixed(2)) : 0.01"
                    :precision="2"
                    controls-position="right" size="small" style="width: 140px"
                    @change="handleLeaderPriceChange(row, groupCount + index - 1, index - 1)" />
                  <span>元 需支付</span>
                  <el-input-number
                    v-model="row.GroupLadderItems[groupCount + index - 1].Price"
                    :min="0"
                    :max="row.GroupLadderItems[groupCount + index - 1].GroupPrice"
                    :precision="2"
                    controls-position="right" size="small" style="width: 140px"
                    @change="handlePayPriceChange(row, groupCount + index - 1)" />
                  <span>元+</span>
                  <el-input-number v-model="row.GroupLadderItems[groupCount + index - 1].Points" :min="0" :max="999999"
                    disabled controls-position="right" size="small" style="width: 140px" />
                  <span>积分</span>
                </div>
              </template>
            </el-table-column>
          </template>
        </template>

        <el-table-column label="操作" width="100" align="center" fixed="right">
          <template #default="{ row }">
            <el-space wrap style="margin:12px 0;">
              <el-button type="danger" plain :icon="Delete" size="small"
                @click="handleRemoveProduct(row)">删除</el-button>
            </el-space>

          </template>
        </el-table-column>
      </el-table>
    </div>

    <template #footer>
      <div v-if="currentStep === 1">
        <el-button @click="handleClose">取消</el-button>
        <el-button type="primary" @click="handleNextStep">下一步</el-button>
      </div>
      <div v-else>
        <el-button @click="handlePrevStep">上一步</el-button>
        <el-button type="primary" @click="handleConfirm">确定</el-button>
      </div>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, reactive, computed } from 'vue'
import { ElMessage } from 'element-plus'
import { Search, RefreshLeft, Delete } from '@element-plus/icons-vue'
import { useVModel } from '@vueuse/core'
import { GetGroupProductAndSpecListAPI } from '../../api'
import { getShopListAPI } from '../api'
import { GAType, GLItemType } from '../etypes'
import type { GroupItemModel, GroupLadderItemModel } from '../etypes'
import store from '@/store'
import { formatImgUrl } from '@/utils/img'

interface Props {
  visible: boolean
  startTime: string
  endTime: string
  gaType: number
  groupCount: number
  isParentDisCount: boolean
}

interface Emits {
  (e: 'update:visible', value: boolean): void
  (e: 'confirm', products: GroupItemModel[]): void
}

const props = defineProps<Props>()
const emit = defineEmits<Emits>()

const showProxy = useVModel(props, 'visible', emit)

const currentStep = ref(1)
const loading = ref(false)
const productList = ref<any[]>([])
const selectedProducts = ref<GroupItemModel[]>([])
const shopList = ref<any[]>([])

const searchForm = reactive({
  shopId: 0,
  keyword: '',
  STime: '',
  ETime: ''
})

const pagination = reactive({
  pageIndex: 1,
  pageSize: 5,
  total: 0
})

const mallConfig = ref<any>(null)

const loadShopList = async () => {
  try {
    const mallId = store.getters.mallId
    const res: any = await getShopListAPI(mallId, true, true)
    if (res.Code === 1) {
      shopList.value = res.Data || []
    }
  } catch (error) {
    console.error('获取商户列表失败', error)
  }
}

/**
 * 将接口返回的 GroupProductAndSpecDomain 原始数据组装为商品列表
 * 对应后端 GroupActivityUtil.ConvertToGroupProductAndSpecModels 逻辑
 * 图片统一通过 formatImgUrl 处理后展示
 * 对 SpecID 做去重，避免接口重复返回时展示多行
 */
const convertToGroupItemModels = (data: any): any[] => {
  const result: any[] = []
  const seenSpecIds = new Set<number>()
  const products = data.Products || []
  const specs = data.ProductSpecs || []
  const specExpenses = data.ProductSpecExpenses || []
  const photos = data.PhotoUrls || []
  const shops = data.Shops || []

  // 对 products 按 ID 去重，防止接口返回重复商品导致规格行重复
  const uniqueProductMap = new Map<number, any>()
  for (const product of products) {
    if (!uniqueProductMap.has(product.ID)) {
      uniqueProductMap.set(product.ID, product)
    }
  }

  for (const product of uniqueProductMap.values()) {
    // 获取商户名称
    const shop = shops.find((s: any) => s.ShopID === product.ShopID)
    const shopName = shop?.ShopName || ''

    // 获取图片原始 URL，模板中通过 formatImgUrl 统一处理后再展示
    const photo = photos.find((p: any) => p.RID === product.ID)
    const photoUrl = photo?.Url || ''

    // 获取指定商品的所有规格
    const productSpecs = specs.filter((s: any) => s.ProductID === product.ID)
    for (const spec of productSpecs) {
      // 对 SpecID 去重，防止规格重复展示
      if (seenSpecIds.has(spec.ID)) continue
      seenSpecIds.add(spec.ID)

      const specExpense = specExpenses.find(
        (x: any) => x.ProductID === product.ID && x.ProductSpecID === spec.ID
      )
      if (!specExpense) continue

      result.push({
        ShopName: shopName,
        ProductID: product.ID,
        ProductCode: product.Code,
        ProductName: product.Name,
        PhotoUrl: photoUrl,
        PhotoFullUrl: photoUrl,
        StoreCount: spec.StoreCount,
        PropertyValueIds: spec.PropertyValueIds,
        PropertyValueNames: spec.PropertyValueNames,
        SpecID: spec.ID,
        MarketPrice: specExpense.SumPrice, // SumPrice 才是销售价
        IsJoin: spec.IsJoin,
        Rank: 0,
        GroupStock: 0,
        GroupLadderItems: []
      })
    }
  }
  return result
}

const loadProductList = async () => {
  loading.value = true
  try {
    const mallId = store.getters.mallId
    const params = {
      MallID: mallId,
      ShopID: searchForm.shopId,
      Keyword: searchForm.keyword,
      STime: searchForm.STime || props.startTime,
      ETime: searchForm.ETime || props.endTime,
      PageIndex: pagination.pageIndex,
      PageSize: pagination.pageSize,
      IsInit: false
    }
    const res: any = await GetGroupProductAndSpecListAPI(params)
    if (res.Code === 1) {
      productList.value = convertToGroupItemModels(res.Data)
      pagination.total = res.Data?.ProductCount || 0
    } else {
      ElMessage.error(res.Message || '获取商品列表失败')
    }
  } catch (error) {
    ElMessage.error('获取商品列表失败')
  } finally {
    loading.value = false
  }
}

const handleSearch = () => {
  pagination.pageIndex = 1
  loadProductList()
}

const handleReset = () => {
  searchForm.shopId = 0
  searchForm.keyword = ''
  searchForm.STime = ''
  searchForm.ETime = ''
  pagination.pageIndex = 1
  loadProductList()
}

/** 判断某行是否已选中（基于 selectedProducts 列表） */
const isRowSelected = (row: any) => {
  return selectedProducts.value.some(item => item.SpecID === row.SpecID)
}

/** 本页可选行（IsJoin=false） */
const currentSelectableRows = computed(() =>
  productList.value.filter(row => !row.IsJoin)
)

/** 本页是否全选（所有可选行均已选中） */
const isCurrentPageAllSelected = computed(() => {
  const selectable = currentSelectableRows.value
  if (selectable.length === 0) return false
  return selectable.every(row => isRowSelected(row))
})

/** 本页是否处于半选状态（部分可选行被选中） */
const isCurrentPageIndeterminate = computed(() => {
  const selectable = currentSelectableRows.value
  if (selectable.length === 0) return false
  const selectedCount = selectable.filter(row => isRowSelected(row)).length
  return selectedCount > 0 && selectedCount < selectable.length
})

/** 切换单行选中状态 */
const handleRowToggle = (row: any, val: any) => {
  const checked = typeof val === 'boolean' ? val : val === true
  const index = selectedProducts.value.findIndex(item => item.SpecID === row.SpecID)
  if (checked && index === -1) {
    selectedProducts.value.push(row)
  } else if (!checked && index > -1) {
    selectedProducts.value.splice(index, 1)
  }
}

/** 表头全选/取消全选：仅作用于当前页可选行 */
const handleToggleAllOnPage = (val: any) => {
  const checked = typeof val === 'boolean' ? val : val === true
  currentSelectableRows.value.forEach(row => {
    const index = selectedProducts.value.findIndex(item => item.SpecID === row.SpecID)
    if (checked && index === -1) {
      selectedProducts.value.push(row)
    } else if (!checked && index > -1) {
      selectedProducts.value.splice(index, 1)
    }
  })
}

/**
 * 初始化商品的 GroupLadderItems
 * 拼团价 / 需支付 / 团长价 / 团长需支付 全部初始为空（undefined），由用户手动填写
 * 每次进入第二步都强制重建，确保数组长度与当前拼团类型匹配
 */
const initGroupLadderItems = (item: GroupItemModel) => {
  const items: GroupLadderItemModel[] = []

  if (props.gaType === GAType.GeneralGroup) {
    // 普通拼团：1 个拼团价，可选 1 个团长价
    items.push({ GroupPrice: undefined as any, Price: undefined as any, Points: 0, GLItemType: GLItemType.GroupPrice })
    if (props.isParentDisCount) {
      items.push({ GroupPrice: undefined as any, Price: undefined as any, Points: 0, GLItemType: GLItemType.LeaderPrice })
    }
  } else {
    // 阶梯拼团：每阶梯 1 个拼团价
    for (let i = 0; i < props.groupCount; i++) {
      items.push({ GroupPrice: undefined as any, Price: undefined as any, Points: 0, GLItemType: GLItemType.GroupPrice })
    }
    if (props.isParentDisCount) {
      for (let i = 0; i < props.groupCount; i++) {
        items.push({ GroupPrice: undefined as any, Price: undefined as any, Points: 0, GLItemType: GLItemType.LeaderPrice })
      }
    }
  }

  item.GroupLadderItems = items
  item.GroupStock = item.GroupStock || 0
  item.Rank = item.Rank || 0
}

/** 计算积分：(拼团价 - 需支付) / 每 N 元 × M 积分，向上取整 */
const calculatePoints = (groupPrice: number, price: number): number => {
  if (!mallConfig.value) return 0
  const productMoney = mallConfig.value.ProductMoney
  const productBonus = mallConfig.value.ProductBonus
  if (!productMoney || productMoney <= 0 || !productBonus || productBonus <= 0) return 0
  if (groupPrice <= 0 || price < 0 || price > groupPrice) return 0
  return Math.ceil(((groupPrice - price) / productMoney) * productBonus)
}

/**
 * 拼团价（GroupPrice）变更
 * - 规则：拼团价 < 销售价
 * - 联动：需支付自动跟随拼团价，重算积分
 */
const handleGroupPriceChange = (row: GroupItemModel, index: number) => {
  const item = row.GroupLadderItems[index]
  if (!item) return
  const marketPrice = row.MarketPrice || 0
  const maxAllowed = marketPrice > 0.01 ? parseFloat((marketPrice - 0.01).toFixed(2)) : 0.01

  // 超出销售价上限时自动修正并提示
  if (item.GroupPrice >= marketPrice) {
    ElMessage.warning(`拼团价不能大于等于销售价（${marketPrice.toFixed(2)} 元），已自动修正`)
    item.GroupPrice = maxAllowed
  }

  // 需支付跟随拼团价（全额支付），重算积分
  item.Price = item.GroupPrice
  item.Points = calculatePoints(item.GroupPrice, item.Price)
}

/**
 * 团长价（LeaderPrice）变更
 * - 规则：团长价 < 对应阶梯拼团价
 * - 联动：需支付自动跟随团长价，重算积分
 * @param row       当前行
 * @param leaderIdx 团长价在 GroupLadderItems 中的绝对索引
 * @param groupIdx  对应拼团价在 GroupLadderItems 中的绝对索引
 */
const handleLeaderPriceChange = (row: GroupItemModel, leaderIdx: number, groupIdx: number) => {
  const leaderItem = row.GroupLadderItems[leaderIdx]
  const groupItem  = row.GroupLadderItems[groupIdx]
  if (!leaderItem || !groupItem) return

  const maxAllowed = groupItem.GroupPrice > 0.01
    ? parseFloat((groupItem.GroupPrice - 0.01).toFixed(2))
    : 0.01

  // 超出对应拼团价上限时自动修正并提示
  if (leaderItem.GroupPrice >= groupItem.GroupPrice) {
    ElMessage.warning(`团长价不能大于等于拼团价（${groupItem.GroupPrice.toFixed(2)} 元），已自动修正`)
    leaderItem.GroupPrice = maxAllowed
  }

  // 需支付跟随团长价（全额支付），重算积分
  leaderItem.Price = leaderItem.GroupPrice
  leaderItem.Points = calculatePoints(leaderItem.GroupPrice, leaderItem.Price)
}

/**
 * 需支付（Price）变更
 * - 规则：需支付 ≤ 对应拼团价/团长价，不能为负
 * - 联动：重算积分
 */
const handlePayPriceChange = (row: GroupItemModel, index: number) => {
  const item = row.GroupLadderItems[index]
  if (!item) return
  const cap = item.GroupPrice || 0

  if (item.Price > cap) {
    ElMessage.warning(`需支付金额不能大于${item.GLItemType === GLItemType.LeaderPrice ? '团长价' : '拼团价'}`)
    item.Price = cap
  }
  if (item.Price < 0) item.Price = 0

  item.Points = calculatePoints(item.GroupPrice, item.Price)
}

const handleNextStep = () => {
  if (selectedProducts.value.length === 0) {
    ElMessage.warning('请选择商品')
    return
  }
  // 每次进入第二步都强制重新初始化，避免空数组或结构不完整问题
  selectedProducts.value.forEach(item => initGroupLadderItems(item))
  currentStep.value = 2
}

const handlePrevStep = () => {
  currentStep.value = 1
}

/** 验证选中商品的价格设置 */
const validateProducts = (): boolean => {
  for (const item of selectedProducts.value) {
    const tagMsg = `${item.ProductName} ${item.PropertyValueNames}`

    // 获取拼团价项和团长价项
    const groupPrices = item.GroupLadderItems.filter(i => i.GLItemType === GLItemType.GroupPrice)
    const ladderPrices = item.GroupLadderItems.filter(i => i.GLItemType === GLItemType.LeaderPrice)

    // 验证拼团价
    for (let i = 0; i < groupPrices.length; i++) {
      const gp = groupPrices[i]
      if (!gp.GroupPrice || gp.GroupPrice <= 0) {
        ElMessage.error(`未设置拼团价：${tagMsg}`)
        return false
      }
      if (gp.GroupPrice >= item.MarketPrice) {
        ElMessage.error(`拼团价必须小于销售价：${tagMsg}`)
        return false
      }
      if (gp.Price > gp.GroupPrice) {
        ElMessage.error(`支付价必须小于等于拼团价：${tagMsg}`)
        return false
      }
      // 阶梯拼团时，后一阶梯拼团价必须小于前一阶梯
      if (i > 0 && gp.GroupPrice >= groupPrices[i - 1].GroupPrice) {
        ElMessage.error(`第${i + 1}阶梯拼团价必须小于第${i}阶梯拼团价：${tagMsg}`)
        return false
      }
    }

    // 验证团长价
    if (props.isParentDisCount) {
      for (let i = 0; i < ladderPrices.length; i++) {
        const lp = ladderPrices[i]
        if (!lp.GroupPrice || lp.GroupPrice <= 0) {
          ElMessage.error(`未设置团长价：${tagMsg}`)
          return false
        }
        // 团长价必须小于同阶梯拼团价
        if (lp.GroupPrice >= groupPrices[i].GroupPrice) {
          const prefix = ladderPrices.length > 1 ? `第${i + 1}阶梯` : ''
          ElMessage.error(`${prefix}团长价必须小于拼团价：${tagMsg}`)
          return false
        }
        if (lp.Price > lp.GroupPrice) {
          ElMessage.error(`团长支付价必须小于等于团长价：${tagMsg}`)
          return false
        }
        // 阶梯团长价递减验证
        if (i > 0 && lp.GroupPrice >= ladderPrices[i - 1].GroupPrice) {
          ElMessage.error(`第${i + 1}阶梯团长价必须小于第${i}阶梯团长价：${tagMsg}`)
          return false
        }
      }
    }

    // 验证权重
    if (item.Rank < 0 || item.Rank > 9999) {
      ElMessage.error(`权重必须大于等于0且小于等于9999：${tagMsg}`)
      return false
    }
  }
  return true
}

const handleConfirm = () => {
  if (!validateProducts()) return
  emit('confirm', selectedProducts.value)
  showProxy.value = false
}

const handleRemoveProduct = (row: GroupItemModel) => {
  const index = selectedProducts.value.findIndex(item => item.SpecID === row.SpecID)
  if (index > -1) {
    selectedProducts.value.splice(index, 1)
  }
}

const handleClose = () => {
  currentStep.value = 1
  searchForm.shopId = 0
  searchForm.keyword = ''
  searchForm.STime = ''
  searchForm.ETime = ''
  pagination.pageIndex = 1
  productList.value = []
  selectedProducts.value = []
  showProxy.value = false

}

const handleSizeChange = (val: number) => {
  pagination.pageSize = val
  pagination.pageIndex = 1
  loadProductList()
}

const handlePageChange = (val: number) => {
  pagination.pageIndex = val
  loadProductList()
}

const handleOpen = () => {
  mallConfig.value = store.getters.mallConfig
  searchForm.STime = props.startTime
  searchForm.ETime = props.endTime
  loadShopList()
  loadProductList()
}
</script>

<style scoped lang="scss">
.progressive-tabs {
  display: flex;
  border-bottom: 2px solid #e4e7ed;
  margin-bottom: 20px;

  .tab-item {
    padding: 12px 24px;
    cursor: pointer;
    font-size: 14px;
    color: #606266;
    position: relative;

    &.active {
      color: #409eff;
      font-weight: 500;

      &::after {
        content: '';
        position: absolute;
        bottom: -2px;
        left: 0;
        right: 0;
        height: 2px;
        background-color: #409eff;
      }
    }
  }
}

.step-content {
  min-height: 400px;
}

.search-form {
  margin-bottom: 20px;
}

.price-input-group {
  display: flex;
  align-items: center;
  gap: 5px;
}
</style>