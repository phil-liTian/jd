<template>
  <el-card  >
    <h3>{{ isEdit ? '编辑' : '新增' }}分销活动</h3>
    <el-divider />
    <el-form ref="formRef" :model="formData" :rules="rules" label-width="170px">
      <el-form-item label="活动名称" prop="Name">
        <el-input v-model="formData.Name" placeholder="请输入活动名称，限20个字" maxlength="20" style="width: 400px"
          :disabled="readOnly" clearable />
      </el-form-item>

      <el-form-item label="活动时间" prop="STime" required>
        <el-date-picker v-model="dateRange" type="datetimerange" range-separator="至" start-placeholder="开始时间"
          end-placeholder="结束时间" format="YYYY-MM-DD HH:mm" value-format="YYYY-MM-DD HH:mm" style="max-width: 400px"
          :disabled="readOnly" @change="handleDateChange" />
        <el-col>
          <el-text type="info">有效期内用户下单并支付有效</el-text>
        </el-col>
      </el-form-item>

      <el-form-item label="分销活动类型" prop="DisActivityType">
        <el-select v-model="formData.DisActivityType" placeholder="请选择" style="width: 400px"
          :disabled="readOnly || (formData.ID > 0)" @change="handleDisActivityTypeChange">
          <el-option label="商家端分销" :value="1" />
          <el-option label="用户端分销" :value="2" />
        </el-select>
        <el-col>
          <el-text type="info">{{ disActivityTypeTip }}</el-text>
        </el-col>
      </el-form-item>

      <el-form-item label="分销奖励补贴总上限" prop="TotalCap">
        <el-input-number v-model="formData.TotalCap" :min="1" :max="99999999" :precision="0" style="width: 200px"
          :disabled="readOnly" controls-position="right" />
        <el-text style="margin-left: 10px">元，已分佣 {{ formData.TotalIncome / 100 }} 元</el-text>
      </el-form-item>

      <el-form-item label="单人分销奖励补贴上限" prop="UserCap">
        <el-input-number v-model="formData.UserCap" :min="0" :max="99999999" :precision="0" style="width: 200px"
          :disabled="readOnly" controls-position="right" />
        <el-text style="margin-left: 10px">元</el-text>
      </el-form-item>

      <el-form-item label="佣金计算方式" prop="CommissionType">
        <el-radio-group v-model="formData.CommissionType" :disabled="readOnly" @change="handleCommissionTypeChange">
          <el-radio :value="1">按比例</el-radio>
          <el-radio :value="2">按金额</el-radio>
        </el-radio-group>
      </el-form-item>
    </el-form>

    <el-divider />
    <h3>活动商品配置</h3>
    <el-form label-width="150px">
      <el-form-item label="选择商品:">
        <el-text type="info" style="display: block; margin-bottom: 10px">
          最多可选择500个商品，此类活动一个商品SKU相同时段内只能参与一个。
        </el-text>
        <el-col>
        <el-button v-if="!readOnly" plain type="primary" icon="Plus" @click="handleAddProduct">
          添加分销商品
        </el-button>
        </el-col>
      </el-form-item>

      <el-form-item label-width="0">
        <el-table :data="itemList" stripe style="width: 100%">
          <el-table-column prop="ProductCode" label="商品编码" width="150" />
          <el-table-column prop="ProductName" label="商品名称" width="200" />
          <el-table-column prop="ShopName" label="商户名" width="150">
            <template #default="scope">
              {{ scope.row.ShopName }}
              <el-text v-if="scope.row.ShopStatus === 3" type="danger">(已禁用)</el-text>
            </template>
          </el-table-column>
          <el-table-column prop="ChannelName" label="商品库" width="120" />
          <el-table-column prop="SumPrice" label="销售价(元)" width="120" />
          <el-table-column prop="PropertyValueNames" label="规格名称" width="150" />
          <el-table-column prop="StoreCount" label="库存" width="100" />
          <el-table-column label="佣金" width="200">
            <template #header>
              <div style="display: flex; align-items: center; justify-content: space-between">
                <span>{{ formData.CommissionType === 2 ? '佣金金额(元)' : '佣金比例(%)' }}</span>
                <el-button icon="Setting" v-if="formData.CommissionType === 1 && !readOnly" type="primary" plain
                  size="small" @click="handleOpenBatchRateDialog">
                  批量设置
                </el-button>
              </div>
            </template>
            <template #default="scope">
              <el-input-number v-if="formData.CommissionType === 1" v-model="scope.row.DItemRate" :min="undefined" :max="100"
                :precision="2" :disabled="readOnly" controls-position="right" style="width: 120px"
                @change="handleItemRateChange(scope.row)" />
              <el-input-number v-if="formData.CommissionType === 2" v-model="scope.row.DItemAmount" :min="undefined"
                :max="999999" :precision="2" :disabled="readOnly" controls-position="right" style="width: 120px"
                @change="handleItemAmountChange(scope.row)" />
            </template>
          </el-table-column>
          <el-table-column label="操作" width="100" v-if="!readOnly">
            <template #default="scope">
              <el-space wrap style="margin:12px 0;">
                <el-button icon="Delete" plain type="danger" size="small" @click="handleDeleteItem(scope.$index)">
                  删除
                </el-button>
              </el-space>
            </template>
          </el-table-column>
        </el-table>
      </el-form-item>
    </el-form>

    <el-divider />
    <el-form-item label-width="0">
      <el-button v-if="checkPermission('DistributionActivityEdit') && !readOnly" type="primary" @click="handleSave">
        保存
      </el-button>
    </el-form-item>
  </el-card>

  <!-- 商品选择弹窗 -->
  <el-dialog v-model="productSelectDialogVisible" title="选择商品" width="60%" :close-on-click-modal="false">
    <el-form label-width="100px">
      <el-row :gutter="20">
        <el-col :span="8">
          <el-form-item label="商品名称">
            <el-input v-model="productSearchParams.keyword" placeholder="商品编码、商品名称、sku编码" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="商户">
            <el-select v-model="productSearchParams.shopId" placeholder="请选择商户" filterable clearable
              style="width: 100%">
              <el-option label="全部商户" :value="0" />
              <el-option v-for="item in shopList" :key="item.ID" :label="item.Name" :value="item.ID" />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item>
            <el-button type="primary" icon="Search" @click="handleSearchProductReset">搜索</el-button>
          </el-form-item>
        </el-col>
      </el-row>
    </el-form>

    <el-table ref="productTableRef" :data="productList" stripe style="width: 100%"
      :row-class-name="getProductRowClass"
      @selection-change="handleProductSelectionChange">
      <el-table-column type="selection" width="55" :selectable="row => !row.IsJoined" />
      <el-table-column label="商品图片" width="120">
        <template #default="scope">
          <el-image :src="formatImgUrl(scope.row.PhotoFullUrl)" style="width: 80px; height: 80px" fit="cover" />
        </template>
      </el-table-column>
      <el-table-column prop="ProductCode" label="商品编码" width="150">
        <template #default="scope">
          {{ scope.row.ProductCode }}
          <el-tag v-if="scope.row.IsJoined" type="danger" size="small" style="margin-left: 4px">已选择</el-tag>
        </template>
      </el-table-column>
      <el-table-column prop="ProductName" label="商品名称" width="200" />
      <el-table-column prop="ShopName" label="商户名称" width="150" />
      <el-table-column prop="ChannelName" label="商品库" width="120" />
      <el-table-column prop="SumPrice" label="销售价(元)" width="120" />
      <el-table-column prop="PropertyValueNames" label="规格名称" width="150" />
      <el-table-column prop="StoreCount" label="库存" width="100" />
    </el-table>

    <el-pagination v-model:current-page="productSearchParams.pageIndex" v-model:page-size="productSearchParams.pageSize"
      :page-sizes="[5, 10, 20, 50]" :total="productTotal" layout="total, sizes, prev, pager, next, jumper"
      style="margin-top: 15px; justify-content: flex-end" @size-change="handleSearchProduct"
      @current-change="handleSearchProduct" />

    <template #footer>
      <el-button @click="productSelectDialogVisible = false">关闭</el-button>
      <el-button type="primary" @click="handleConfirmSelectProduct">确定</el-button>
    </template>
  </el-dialog>

  <!-- 批量设置佣金比例弹窗 -->
  <el-dialog v-model="showBatchRateDialog" title="批量修改佣金比例" width="35%" :close-on-click-modal="false">
    <el-form label-width="150px">
      <el-form-item label="比例统一调整为：">
        <el-input-number v-model="batchRateValue" :min="undefined" :max="100" :precision="2" step="0.01"
          controls-position="right" style="width: 200px" />
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button type="primary" @click="handleBatchSetRate">确定</el-button>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import {
  getDisDetailAPI,
  saveDisActivityAPI,
  getDisItemListAPI,
  getDisProductListAPI,
  getShopsAPI,
} from './api'
import { DisActivityType, CommissionType, DistributionActivity, DItemModel, Shop } from './etypes'
import store from '@/store'
import checkPermission from '@/utils/permission'
import { formatImgUrl } from '@/utils/img'
import dayjs from 'dayjs'

const route = useRoute()
const router = useRouter()
const formRef = ref<FormInstance>()
const productTableRef = ref()

const formData = ref<DistributionActivity>({
  ID: 0,
  MallID: store.getters.mallId,
  Name: '',
  STime: '',
  ETime: '',
  DisActivityType: 1,
  CommissionType: 2,
  TotalCap: null,
  UserCap: 0,
  TotalIncome: 0,
})

const dateRange = ref<[string, string] | null>(null)

const readOnly = ref(false)
const isEdit = ref(false)
const isPosting = ref(false)

const itemList = ref<DItemModel[]>([])
const productList = ref<DItemModel[]>([])
const selectedProducts = ref<DItemModel[]>([])
const shopList = ref<Shop[]>([])

const productSelectDialogVisible = ref(false)
const showBatchRateDialog = ref(false)
const batchRateValue = ref<number | undefined>(undefined)
const productTotal = ref(0)

const rules = {
  Name: [{ required: true, message: '请填写活动名称', trigger: 'blur' }],
  STime: [{ required: true, message: '请选择活动时间', trigger: 'change' }],
  DisActivityType: [{ required: true, message: '请选择分销活动类型', trigger: 'change' }],
  TotalCap: [{ required: true, message: '请填写分销奖励补贴总上限', trigger: 'blur' }],
  CommissionType: [{ required: true, message: '请选择佣金计算方式', trigger: 'change' }],
}

const productSearchParams = ref({
  mallId: store.getters.mallId,
  keyword: '',
  shopId: 0,
  pageIndex: 1,
  pageSize: 5,
  isInit: false,
  DisActivityType: DisActivityType.None,
  STime: '',
  ETime: '',
})

const disActivityTypeTip = computed(() => {
  if (formData.value.DisActivityType === DisActivityType.Client) {
    return '由商场用户之间参与商品分享'
  } else if (formData.value.DisActivityType === DisActivityType.MallOrShop) {
    return '仅限猫管家端由店员分享商品'
  }
  return ''
})

const handleDateChange = (dates: [string, string] | null) => {
  if (dates) {
    formData.value.STime = dates[0]
    formData.value.ETime = dates[1]
  } else {
    formData.value.STime = ''
    formData.value.ETime = ''
  }
}

const handleDisActivityTypeChange = () => {
  if (formData.value.ID > 0 && formData.value.DisActivityType !== DisActivityType.None) {
    getDisItemList()
  }
}

const handleCommissionTypeChange = () => {
  // 佣金计算方式切换时的处理逻辑
}

const handleItemRateChange = (row: DItemModel) => {
  // 更新商品行数据中的佣金比例
}

const handleItemAmountChange = (row: DItemModel) => {
  // 更新商品行数据中的佣金金额
}

const handleAddProduct = () => {
  if (!formData.value.STime || !formData.value.ETime || !formData.value.Name || formData.value.DisActivityType === DisActivityType.None) {
    ElMessage.warning('请选择活动时间、名称、有效期、分销活动类型后，再添加分销商品')
    return
  }
  productSearchParams.value.isInit = true
  handleSearchProduct()
  productSearchParams.value.keyword = ''
  productSelectDialogVisible.value = true
}

const handleSearchProduct = async () => {
  try {
    productSearchParams.value.DisActivityType = formData.value.DisActivityType
    productSearchParams.value.STime = formData.value.STime
    productSearchParams.value.ETime = formData.value.ETime
    const res: any = await getDisProductListAPI(productSearchParams.value)
    if (res?.Code === 1) {
      productList.value = res.Data?.DItemModelList || []
      productTotal.value = res.Data?.ProductCount || 0
    } else {
      ElMessage.error(res?.Message || '查询失败')
    }
  } catch (error) {
    ElMessage.error('查询失败')
  }
}

const handleSearchProductReset = () => {
  productSearchParams.value.pageIndex = 1
  handleSearchProduct()
}

const handleProductSelectionChange = (selection: DItemModel[]) => {
  selectedProducts.value = selection
}

const getProductRowClass = ({ row }: { row: DItemModel }) => {
  return row.IsJoined ? 'product-row-joined' : ''
}

const handleOpenBatchRateDialog = () => {
  // 默认值同步为列表中第一个有值的行的佣金比例，否则为空
  //const firstWithValue = itemList.value.find(item => item.DItemRate != null && item.DItemRate > 0)
  batchRateValue.value = null // firstWithValue ? firstWithValue.DItemRate : undefined
  showBatchRateDialog.value = true
}

const handleConfirmSelectProduct = () => {
  if (selectedProducts.value.length === 0) {
    ElMessage.warning('请至少勾选一个商品')
    return
  }

  const existingIds = itemList.value.map(item => item.PropertyValueIds)

  selectedProducts.value.forEach(product => {
    if (!existingIds.includes(product.PropertyValueIds)) {
      itemList.value.push({
        ...product,
        ID: 0,
        DItemRate: null,
        DItemAmount: null,
      })
    }
  })

  productSelectDialogVisible.value = false
}

const handleDeleteItem = (index: number) => {
  ElMessageBox.confirm('确定删除？', '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning',
  })
    .then(() => {
      itemList.value.splice(index, 1)
    })
    .catch(() => { })
}

const handleBatchSetRate = () => {
  itemList.value.forEach(item => {
    item.DItemRate = batchRateValue.value
  })
  showBatchRateDialog.value = false
}

const handleSave = async () => {
  if (isPosting.value) {
    ElMessage.warning('操作处理中，请稍等！')
    return
  }

  try {
    await formRef.value?.validate()
  } catch {
    return
  }

  // 验证商品
  if (itemList.value.length === 0) {
    ElMessage.error('请选择商品')
    return
  }

  if (itemList.value.length > 500) {
    ElMessage.error('最多选择500个商品SKU')
    return
  }

  // 检查重复SKU
  const skuMap = new Map<string, number>()
  itemList.value.forEach(item => {
    const count = skuMap.get(item.PropertyValueIds) || 0
    skuMap.set(item.PropertyValueIds, count + 1)
  })

  const duplicateSkus = Array.from(skuMap.entries()).filter(([_, count]) => count > 1)
  if (duplicateSkus.length > 0) {
    ElMessage.error(`重复的商品规格：${duplicateSkus[0][0]}`)
    return
  }

  // 验证佣金
  for (const item of itemList.value) {
    if (formData.value.CommissionType === CommissionType.ByAmount) {
      if (item.DItemAmount > item.SumPrice) {
        ElMessage.error('佣金不得大于销售价')
        return
      }
    } else if (formData.value.CommissionType === CommissionType.ByRate) {
      if (item.DItemRate <= 0 || item.DItemRate > 100) {
        ElMessage.error('佣金比例为大于等于1，小于等于100的正整数')
        return
      }
    }
  }

  // 验证活动时间
  if (dayjs(formData.value.ETime).isBefore(dayjs())) {
    ElMessage.error('结束时间必须大于当前时间')
    return
  }

  if (formData.value.TotalCap <= 0 || formData.value.TotalCap > 9999999900) {
    ElMessage.error('分销奖励补贴上限，上限值99999999，仅支持大于0的整数')
    return
  }

  try {
    isPosting.value = true
    const activityData = {
      ...formData.value,
      TotalCap: formData.value.TotalCap * 100, // 转为分
      UserCap: formData.value.UserCap * 100, // 转为分
    }

    const saveData = {
      Activity: activityData,
      Items: itemList.value,
    }

    const res: any = await saveDisActivityAPI(saveData)
    if (res?.Code === 1) {
      ElMessage.success('保存成功')
      router.push({
        name: 'DisActivity-Index',
        query: { mallID: store.getters.mallId, shopID: store.getters.shopId },
      })
    } else {
      ElMessage.error(res?.Message || '保存失败')
    }
  } catch (error) {
    ElMessage.error('保存失败')
  } finally {
    isPosting.value = false
  }
}

const getDisItemList = async () => {
  try {
    const res: any = await getDisItemListAPI({
      MallID: formData.value.MallID,
      ID: formData.value.ID,
      CommissionType: formData.value.CommissionType,
      ReadOnly: readOnly.value,
    })
    if (res?.Code === 1) {
      itemList.value = res.Data || []
    }
  } catch (error) {
    ElMessage.error('查询分销商品失败')
  }
}

const getShopList = async () => {
  try {
    const res: any = await getShopsAPI(formData.value.MallID, true, false)
    if (res?.Code === 1) {
      shopList.value = res.Data || []
    }
  } catch (error) {
    ElMessage.error('查询商户列表失败')
  }
}

onMounted(async () => {
  const id = route.query.id as string
  const queryReadOnly = route.query.readOnly as string

  if (queryReadOnly) {
    readOnly.value = queryReadOnly === 'true'
  }

  if (id) {
    isEdit.value = true
    try {
      const res: any = await getDisDetailAPI({
        MallID: formData.value.MallID,
        ID: Number(id),
      })
      if (res?.Code === 1 && res.Data) {
        const data = res.Data
        formData.value = {
          ID: data.ID || 0,
          MallID: data.MallID || store.getters.mallId,
          Name: data.Name || '',
          STime: data.STime || '',
          ETime: data.ETime || '',
          DisActivityType: data.DisActivityType || DisActivityType.None,
          CommissionType: data.CommissionType || CommissionType.None,
          TotalCap: data.TotalCap / 100 || 0, // 转为元
          UserCap: data.UserCap / 100 || 0, // 转为元
          TotalIncome: data.TotalIncome || 0,
        }

        if (formData.value.STime && formData.value.ETime) {
          dateRange.value = [formData.value.STime, formData.value.ETime]
        }

        await getDisItemList()
      }
    } catch (error) {
      ElMessage.error('查询分销活动详情失败')
    }
  }

  await getShopList()
})
</script>

<style scoped lang="scss">
:deep(.product-row-joined) {
  color: var(--el-color-danger);
  background-color: var(--el-color-danger-light-9) !important;

  td {
    background-color: var(--el-color-danger-light-9) !important;
  }
}
</style>