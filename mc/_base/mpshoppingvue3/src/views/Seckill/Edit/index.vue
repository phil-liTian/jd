<template>
  <el-card>
    <h3>{{ isEdit ? '编辑秒杀活动' : '新增秒杀活动' }}</h3>
    <el-divider />
    <el-form ref="formRef" :model="form" :rules="rules" label-width="140px">
      <!-- 活动设置 -->
      <div class="section-title">活动设置</div>

      <el-form-item label="活动类型" prop="activityType">
        <el-col :span="14">
          <el-select v-model="form.activityType" :disabled="isEdit" style="width: 400px" @change="handleActivityTypeChange">
            <el-option :value="2" label="普通秒杀"></el-option>
            <el-option :value="1" label="限时秒杀"></el-option>
          </el-select>
          <el-text type="danger">需升级小程序至2.5.43及以上版本</el-text>
        </el-col>
      </el-form-item>

      <!-- 活动时间（限时秒杀 activityType=1 用日期+时段；普通秒杀 activityType=2 用时间范围） -->
      <el-form-item v-if="form.activityType === 1" label="活动时间" required>
        <!-- 编辑时不限制历史日期（:disabledDate="() => false"），避免已过期活动显示灰色斜线 -->
        <el-date-picker v-model="form.activityDate" type="date" placeholder="选择日期" format="YYYY-MM-DD"
          value-format="YYYY-MM-DD" :disabled="isReadOnly" style="width: 200px"
          :disabled-date="() => false" />
        <el-select v-model="form.period" placeholder="请选择时段" :disabled="isReadOnly"
          style="width: 200px; margin-left: 10px">
          <el-option :value="-1" label="请选择"></el-option>
          <el-option :value="0"  label="00:00-02:00"></el-option>
          <el-option :value="2"  label="02:00-04:00"></el-option>
          <el-option :value="4"  label="04:00-06:00"></el-option>
          <el-option :value="6"  label="06:00-08:00"></el-option>
          <el-option :value="8"  label="08:00-10:00"></el-option>
          <el-option :value="10" label="10:00-12:00"></el-option>
          <el-option :value="12" label="12:00-14:00"></el-option>
          <el-option :value="14" label="14:00-16:00"></el-option>
          <el-option :value="16" label="16:00-18:00"></el-option>
          <el-option :value="18" label="18:00-20:00"></el-option>
          <el-option :value="20" label="20:00-22:00"></el-option>
          <el-option :value="22" label="22:00-24:00"></el-option>
        </el-select>
      </el-form-item>

      <el-form-item v-if="form.activityType === 2" label="活动时间" required style="width:540px">
        <!-- 编辑时不限制历史日期，避免过期活动显示异常 -->
        <el-date-picker v-model="dateRange" type="datetimerange" range-separator="至" start-placeholder="开始时间"
          end-placeholder="结束时间" format="YYYY-MM-DD HH:mm:ss" value-format="YYYY-MM-DD HH:mm:ss"
          :disabled="isReadOnly" @change="handleDateRangeChange"
          :disabled-date="() => false" />
      </el-form-item>

      <el-form-item label="活动名称" prop="name" required>
        <el-input v-model="form.name" placeholder="请输入活动名称，限20个字" :disabled="isReadOnly" maxlength="20"
          show-word-limit style="width: 400px" />
      </el-form-item>
      <el-form-item label="排序权重">
        <el-input-number v-model="form.rank" :min="0" :max="9999" :disabled="isReadOnly" style="width: 400px" />
      </el-form-item>

      <!-- 库存释放 / 按时段配置 只在普通秒杀(activityType=2)时显示 -->
      <template v-if="form.activityType === 2">
        <el-form-item label="库存释放">
          <el-col :span="24">
            <el-switch v-model="form.stockReleaseType" :disabled="isReadOnly" />
          </el-col>
          <el-col :span="18">
            <el-text type="info">活动有效期结束后自动释放剩余已锁定商品库存并下线活动</el-text>
          </el-col>
        </el-form-item>

        <el-form-item label="按时段配置">
          <el-col :span="24">
            <el-switch v-model="form.openedPT" :disabled="isReadOnly" @change="handleOpenedPTChange" />
          </el-col>
          <el-col :span="18">
            <el-text type="info">活动有效期内按以下时段循环开启秒杀活动</el-text>
          </el-col>
        </el-form-item>

        <!-- 周选择 -->
        <el-form-item v-if="form.openedPT" label="">
          <el-checkbox-group v-model="form.partTimeList">
            <el-checkbox :label="1">周一</el-checkbox>
            <el-checkbox :label="2">周二</el-checkbox>
            <el-checkbox :label="3">周三</el-checkbox>
            <el-checkbox :label="4">周四</el-checkbox>
            <el-checkbox :label="5">周五</el-checkbox>
            <el-checkbox :label="6">周六</el-checkbox>
            <el-checkbox :label="7">周日</el-checkbox>
          </el-checkbox-group>
        </el-form-item>

        <!-- 单日时段配置 -->
        <el-form-item v-if="form.openedPT" label="">
          <el-col :span="4">
            <el-switch v-model="form.openedDPT" :disabled="isReadOnly" />
          </el-col>
          <el-col :span="14">
            <el-text>配置单日时段</el-text>
          </el-col>
          <el-col :span="8">
            <el-button v-if="form.openedDPT && !isReadOnly" type="primary" size="small" @click="handleAddDPT">新增</el-button>
          </el-col>
        </el-form-item>

        <el-form-item v-if="form.openedPT && form.openedDPT && form.dptList.length > 0" label="">
          <div class="dpt-list">
            <div v-for="(item, index) in form.dptList" :key="index" class="dpt-item">
              <el-time-picker v-model="item.timeBegin" placeholder="开始时间" format="HH:mm" value-format="HH:mm"
                :disabled="isReadOnly" style="width: 150px" />
              <span style="margin: 0 10px">至</span>
              <el-time-picker v-model="item.timeEnd" placeholder="结束时间" format="HH:mm" value-format="HH:mm"
                :disabled="isReadOnly" style="width: 150px" />
              <el-button v-if="!isReadOnly" type="danger" size="small" style="margin-left: 10px"
                @click="handleDeleteDPT(index)">删除</el-button>
            </div>
          </div>
        </el-form-item>
      </template>

      <!-- 商品设置 -->
      <div class="section-title">商品设置</div>

      <el-form-item label="选择商品" required>
        <el-col :span="4">
          <el-button v-if="!isReadOnly" type="primary" :icon="Plus" @click="handleAddProduct">添加秒杀商品</el-button>
        </el-col>
        <el-col :span="20">
          <el-text type="info">最多选择5000个商品，一个商品SKU只能参加一个时间段里的一个活动。</el-text>
        </el-col>
      </el-form-item>

      <el-form-item label="">
        <el-table :data="form.itemModels" border style="width: 100%">
          <el-table-column prop="PhotoFullUrl" label="商品图片" width="120">
            <template #default="{ row }">
              <el-image v-if="row.PhotoFullUrl" :src="formatImgUrl(row.PhotoFullUrl)" style="width: 80px; height: 80px" fit="cover" />
            </template>
          </el-table-column>
          <el-table-column prop="ProductCode" label="商品编码" width="120" show-overflow-tooltip />
          <el-table-column prop="ShopName" label="商户名" width="150" show-overflow-tooltip>
            <template #default="{ row }">
              {{ row.ShopName }}
              <el-tag v-if="row.ShopStatus === -1" type="danger" size="small" style="margin-left: 5px">已禁用</el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="ProductName" label="商品名称" min-width="200" show-overflow-tooltip />
          <el-table-column prop="PropertyValueNames" label="规格名称" width="120" show-overflow-tooltip />
          <el-table-column prop="StoreCount" label="库存" width="80" show-overflow-tooltip />
          <el-table-column label="秒杀库存" width="180">
            <template #default="{ row }">
              <el-input-number v-if="!isReadOnly" v-model="row.SeckillStock" :min="0" :max="99999"
                @change="handleSeckillStockChange(row)" />
              <span v-else>{{ row.SeckillStock }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="MarketPrice" label="销售价(元)" width="100" show-overflow-tooltip />
          <el-table-column label="秒杀价(元)" min-width="500">
            <template #default="{ row }">
              <el-space wrap>
                <el-col>
                  <span style="margin-right: 5px">秒杀价</span>
                  <el-input-number v-model="row.SeckillPrice" :min="0.01" :max="row.MarketPrice - 0.01" :precision="2" :step="0.01"
                    :disabled="isReadOnly" style="width: 140px" @change="handleSeckillPriceChange(row)" />
                </el-col>
                <!-- 限时秒杀(activityType=1)时隐藏需支付和积分（对应原始 .price_span hide） -->
                <el-col v-if="form.activityType !== 1">
                  <span style="margin-right: 5px">需支付</span>
                  <el-input-number v-model="row.Price" :min="0" :max="row.SeckillPrice" :precision="2" :step="0.01" :disabled="isReadOnly"
                    style="width: 140px" @change="handlePriceChange(row)" />
                  <span style="margin: 0 10px">元 +</span>
                  <el-input-number v-model="row.Points" :min="0" :max="999999" :disabled="true" style="width: 140px" />
                  <span style="margin-left: 5px">积分</span>
                </el-col>
              </el-space>
            </template>
          </el-table-column>
          <el-table-column label="权重" width="200">
            <template #default="{ row }">
              <el-input-number v-if="!isReadOnly" v-model="row.Rank" :min="0" :max="9999"
                @change="handleRankChange(row)" />
              <span v-else>{{ row.Rank }}</span>
            </template>
          </el-table-column>
          <el-table-column v-if="!isReadOnly" label="操作" width="80" fixed="right">
            <template #default="{ row }">
              <el-button type="danger" plain size="small" @click="handleDeleteItem(row)">删除</el-button>
            </template>
          </el-table-column>
        </el-table>
      </el-form-item>

      <!-- 底部按钮 -->
      <el-form-item v-if="hasEditPermission && !isReadOnly" label-width="140px">
        <el-button type="primary" @click="handleSubmit">保存</el-button>
      </el-form-item>
    </el-form>
  </el-card>

  <!-- 选择商品对话框 -->
  <el-dialog v-model="productDialogVisible" title="选择商品" width="80%" :close-on-click-modal="false">
    <el-steps :active="productStep" finish-status="success" align-center>
      <el-step title="选择商品" />
      <el-step title="设置秒杀价" />
    </el-steps>

    <!-- 第一步：选择商品 -->
    <div v-if="productStep === 0" style="margin-top: 20px">
      <el-form :model="productSearchForm" inline>
        <el-form-item>
          <el-input v-model="productSearchForm.keyword" placeholder="商品编码、商品名称、sku编码" clearable style="width: 300px" />
        </el-form-item>
        <el-form-item>
          <el-select v-model="productSearchForm.shopID" placeholder="全部商户" filterable clearable style="width: 200px">
            <el-option :value="0">全部商户</el-option>
            <el-option v-for="shop in shops" :key="shop.ID" :value="shop.ID" :label="shop.Name"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" :icon="Search" @click="handleSearchProduct">搜索</el-button>
        </el-form-item>
      </el-form>

      <el-table ref="productTableRef" v-loading="productLoading" :data="productList" border
        @selection-change="handleProductSelectionChange" style="margin-top: 20px"
        :row-class-name="getProductRowClass">
        <el-table-column type="selection" width="85" :selectable="isProductSelectable">
          <template #default="{ row }">
            <!-- isJoin 或已在本活动中：显示提示，不可勾选 -->
            <span v-if="row.IsJoin" style="color: red; font-size: 12px">已参加</span>
            <span v-else-if="form.itemModels.some((item: any) => item.SpecID === row.SpecID)"
              style="color: #e6a23c; font-size: 12px">已选择</span>
          </template>
        </el-table-column>
        <el-table-column prop="PhotoFullUrl" label="商品图片" width="120">
          <template #default="{ row }">
            <el-image v-if="row.PhotoFullUrl" :src="formatImgUrl(row.PhotoFullUrl)" style="width: 80px; height: 80px" fit="cover" />
          </template>
        </el-table-column>
        <el-table-column prop="ProductCode" label="商品编码" width="120" show-overflow-tooltip />
        <el-table-column prop="ShopName" label="商户名" width="150" show-overflow-tooltip />
        <el-table-column prop="ProductName" label="商品名称" min-width="200" show-overflow-tooltip />
        <el-table-column prop="PropertyValueNames" label="规格名称" width="150" show-overflow-tooltip />
        <el-table-column prop="StoreCount" label="库存" width="80" show-overflow-tooltip />
        <el-table-column prop="SumPrice" label="销售价(元)" width="100" show-overflow-tooltip />
      </el-table>

      <el-pagination v-model:current-page="productPagination.pageIndex" v-model:page-size="productPagination.pageSize"
        :total="productPagination.totalCount" :page-sizes="[5]" layout="total, sizes, prev, pager, next"
        @size-change="handleProductSizeChange" @current-change="handleProductCurrentChange"
        style="margin-top: 20px; justify-content: flex-end" />
    </div>

    <!-- 第二步：设置秒杀价 -->
    <div v-if="productStep === 1" style="margin-top: 20px">
      <el-table :data="selectedProducts" border style="width: 100%">
        <el-table-column prop="PhotoFullUrl" label="商品图片" width="120">
          <template #default="{ row }">
            <el-image v-if="row.PhotoFullUrl" :src="formatImgUrl(row.PhotoFullUrl)" style="width: 80px; height: 80px" fit="cover" />
          </template>
        </el-table-column>
        <el-table-column prop="ProductCode" label="商品编码" width="120" show-overflow-tooltip />
        <el-table-column prop="ShopName" label="商户名" width="150" show-overflow-tooltip />
        <el-table-column prop="ProductName" label="商品名称" min-width="200" show-overflow-tooltip />
        <el-table-column prop="PropertyValueNames" label="规格名称" width="150" show-overflow-tooltip />
        <el-table-column prop="StoreCount" label="库存" width="80" show-overflow-tooltip />
        <el-table-column label="秒杀库存" width="150">
          <template #default="{ row }">
            <el-input-number v-model="row.SeckillStock" :min="0" :max="row.StoreCount" :precision="0"
              style="width: 120px" />
          </template>
        </el-table-column>
        <el-table-column prop="MarketPrice" label="销售价(元)" width="100" show-overflow-tooltip />
        <el-table-column label="秒杀价(元)" min-width="460">
          <template #default="{ row }">
            <el-space wrap>
              <el-col>
                <span style="margin-right: 5px">秒杀价</span>
                <!-- 初始值为空(undefined)，上限 < 销售价(MarketPrice)，原始校验 seckillPrice < marketPrice -->
                <el-input-number v-model="row.SeckillPrice" :min="0.01" :max="row.SumPrice-0.01" :precision="2" :step="0.01"
                  placeholder="请输入秒杀价" style="width: 180px"
                  @change="(val: number) => handleSelectedSeckillPriceChange(row, val)" />
              </el-col>
              <!-- 限时秒杀(activityType=1)时隐藏需支付和积分 -->
              <el-col v-if="form.activityType !== 1">
                <span style="margin-right: 5px">需支付</span>
                <el-input-number v-model="row.Price" :min="0" :max="row.SeckillPrice ?? 999999" :precision="2" :step="0.01"
                  placeholder="请输入" style="width: 180px"
                  @change="(val: number) => handleSelectedPriceChange(row, val)" />
                <span style="margin: 0 6px">元 +</span>
                <el-input-number v-model="row.Points" :min="0" :max="999999" :disabled="true" style="width: 130px" />
                <span style="margin-left: 5px">积分</span>
              </el-col>
            </el-space>
          </template>
        </el-table-column>
        <el-table-column label="权重" width="150">
          <template #default="{ row }">
            <el-input-number style="width:120px" v-model="row.Rank" :min="0" :max="9999" />
          </template>
        </el-table-column>
        <!-- 操作：删除（对应原始 Edit.delItemInModal） -->
        <el-table-column label="操作" width="80">
          <template #default="{ $index }">
            <el-button type="danger" plain size="small" @click="selectedProducts.splice($index, 1)">删除</el-button>
          </template>
        </el-table-column>
      </el-table>
    </div>

    <template #footer>
      <el-button v-if="productStep === 0" @click="productDialogVisible = false">取消</el-button>
      <el-button v-if="productStep === 0" type="primary" :disabled="tempSelectedProducts.length === 0"
        @click="productStep = 1">下一步</el-button>
      <el-button v-if="productStep === 1" @click="productStep = 0">上一步</el-button>
      <el-button v-if="productStep === 1" type="primary" @click="handleConfirmProduct">确定</el-button>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted, watch, computed } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Plus, Search } from '@element-plus/icons-vue'
import { getShopsAPI } from '@/views/MallProduct/List/api'
import dayjs from 'dayjs'
import { formatImgUrl } from '@/utils/img'
import store from '@/store'
import * as Api from './api'
import type { Seckill, SeckillItem, DPT, Shop, SearchForm, Pagination } from './etypes'
import checkPermission from '@/utils/permission'

defineOptions({ name: 'SeckillEdit' })

const router = useRouter()
const route = useRoute()

const hasEditPermission = computed(() => checkPermission('SeckillEdit'))
const isEdit = ref(!isNullOrEmpty(route.query.id))
const isReadOnly = ref(false)

// shopId > 0 表示商户秒杀，商场层只能查看不能编辑
const isShopSeckill = computed(() => Number(store.getters.shopId) > 0)
const formRef = ref()

const form = reactive<Seckill>({
  id: 0,
  mallID: store.getters.mallId,
  name: '',
  activityType: 2,
  beginTime: '',
  endTime: '',
  activityDate: '',
  period: -1,
  rank: 0,
  stockReleaseType: false,
  openedPT: false,
  partTimeList: [],
  openedDPT: false,
  dptList: [],
  itemModels: []
})

const dateRange = ref<[string, string] | null>(null)

onMounted(() => {
  // readOnly=true 明确传了只读，或者是商户秒杀(shopId>0)都不可编辑
  isReadOnly.value = route.query.readOnly === 'true' || isShopSeckill.value
  fetchDetail()
  fetchShops()
})

const rules = {
  name: [
    { required: true, message: '请输入活动名称', trigger: 'blur' },
    { max: 20, message: '活动名称限20个字', trigger: 'blur' }
  ]
}

const shops = ref<Shop[]>([])
const productDialogVisible = ref(false)
const productStep = ref(0)
const productLoading = ref(false)
const productList = ref<SeckillItem[]>([])
const selectedProducts = ref<SeckillItem[]>([])
const tempSelectedProducts = ref<SeckillItem[]>([])
const productTableRef = ref()

const productSearchForm = reactive<SearchForm>({ keyword: '', shopID: '' })
const productPagination = reactive<Pagination>({ pageIndex: 1, pageSize: 5, totalCount: 0 })

const fetchDetail = async () => {
  const id = Number(route.query.id)
  if (!id) return
  try {
    const res: any = await Api.SeckillGetDetailAPI({
      MallID: store.getters.mallId,
      ID: id,
      ShopID: Number(store.getters.shopId || 0)
    })
    if (res.Code === 1) {
      const data: any = res.Data?.seckill
      const items: any[] = res.Data?.seckillItems || []
      Object.assign(form, {
        id: data.ID,
        mallID: data.MallID,
        name: data.Name,
        activityType: data.ActivityType,
        activityDate: data.ActivityDate ? dayjs(data.ActivityDate).format('YYYY-MM-DD') : '',
        period: data.Period ?? -1,
        rank: data.Rank ?? 0,
        stockReleaseType: data.StockReleaseType === 1,
        openedPT: !!(data.PartTimeList && data.PartTimeList.length > 0),
        partTimeList: data.PartTimeList || [],
        openedDPT: !!(data.DPTList && data.DPTList.length > 0),
        dptList: (data.DPTList || []).map((d: any) => ({
          timeBegin: typeof d.TimeBegin === 'string' ? d.TimeBegin.substring(0, 5) : '',
          timeEnd:   typeof d.TimeEnd   === 'string' ? d.TimeEnd.substring(0, 5)   : ''
        })),
        // 回填 itemModels：确保 MarketPrice 有值（后端可能只返回 SumPrice），Rank 默认 0
        itemModels: items.map((item: any) => ({
          ...item,
          MarketPrice: Number(item.MarketPrice || item.SumPrice || 0),
          Rank: item.Rank ?? 0
        }))
      })
      if (data.BeginTime && data.EndTime) {
        const begin = dayjs(data.BeginTime).format('YYYY-MM-DD HH:mm:ss')
        const end   = dayjs(data.EndTime).format('YYYY-MM-DD HH:mm:ss')
        dateRange.value = [begin, end]
        form.beginTime = begin
        form.endTime   = end
      }
    } else {
      ElMessage.error(res.Message || '获取详情失败')
    }
  } catch {
    ElMessage.error('获取详情失败')
  }
}

const fetchShops = async () => {
  try {
    const res: any = await getShopsAPI(store.getters.mallId, true, false)
    if (res.Code === 1) shops.value = res.Data || []
  } catch (e) {
    console.error('获取商户列表失败', e)
  }
}

const handleSearchProduct = async () => {
  productLoading.value = true
  try {
    // 计算 STime / ETime：
    // 普通秒杀(activityType=2)：直接用 beginTime / endTime
    // 限时秒杀(activityType=1)：ActivityDate + Period 小时 为开始，+2小时为结束（与后端 SeckillBusiness 逻辑一致）
    let sTime: string | undefined
    let eTime: string | undefined
    if (form.activityType === 2) {
      sTime = form.beginTime || undefined
      eTime = form.endTime || undefined
    } else if (form.activityType === 1 && form.activityDate && form.period !== -1) {
      const begin = dayjs(form.activityDate).add(form.period!, 'hour')
      sTime = begin.format('YYYY-MM-DD HH:mm:ss')
      eTime = begin.add(2, 'hour').format('YYYY-MM-DD HH:mm:ss')
    }

    const res: any = await Api.SeckillGetSelectProductAPI({
      MallID: store.getters.mallId,
      ShopID: Number(productSearchForm.shopID) || 0,
      Keyword: productSearchForm.keyword || undefined,
      STime: sTime,
      ETime: eTime,
      PageIndex: productPagination.pageIndex,
      PageSize: 5,// productPagination.pageSize
    })
    if (res.Code === 1) {
      productList.value = res.Data?.Products || []
      productPagination.totalCount = res.Data?.Total || 0
    }
  } catch (e) {
    console.error('搜索商品失败', e)
  } finally {
    productLoading.value = false
  }
}

// isJoin 行或已在当前活动中的商品：不可勾选
const isProductSelectable = (row: any) => {
  if (row.IsJoin) return false
  // 已在本活动 itemModels 中的 SpecID 也不可再选
  return !form.itemModels.some((item: any) => item.SpecID === row.SpecID)
}

// isJoin 行或已选商品：附加行样式
const getProductRowClass = ({ row }: { row: any }) =>
  (row.IsJoin || form.itemModels.some((item: any) => item.SpecID === row.SpecID)) ? 'row-joined' : ''

const handleProductSelectionChange = (selection: SeckillItem[]) => {
  tempSelectedProducts.value = selection
}

const handleAddProduct = () => {
  if (!form.name || !form.name.trim()) {
    ElMessage.warning('请先填写活动名称')
    return
  }
  // 限时秒杀需要选日期+时段
  if (form.activityType === 1) {
    if (!form.activityDate || form.period === -1) {
      ElMessage.warning('请选择活动时间、时段后，再添加秒杀商品')
      return
    }
  }
  // 普通秒杀需要选时间范围
  if (form.activityType === 2) {
    if (!form.beginTime || !form.endTime) {
      ElMessage.warning('请选择活动开始时间与结束时间后，再添加秒杀商品')
      return
    }
  }
  productDialogVisible.value = true
  productStep.value = 0
  tempSelectedProducts.value = []
  productList.value = []
  productPagination.pageIndex = 1
  handleSearchProduct()
}

const handleConfirmProduct = () => {
  // 校验：已在当前活动中的 SpecID 不能重复添加
  const existingSpecIDs = new Set(form.itemModels.map((i: any) => i.SpecID))
  const duplicates = selectedProducts.value.filter((p: any) => existingSpecIDs.has(p.SpecID))
  if (duplicates.length > 0) {
    const names = duplicates.map((p: any) => `${p.ProductName}(${p.PropertyValueNames})`).join(', ')
    ElMessage.warning(`商品规格已在本秒杀活动中：${names}`)
    return
  }
  form.itemModels = [...(form.itemModels || []), ...selectedProducts.value]
  productDialogVisible.value = false
  ElMessage.success('添加成功')
}

const handleProductSizeChange = (val: number) => { productPagination.pageSize = val; handleSearchProduct() }
const handleProductCurrentChange = (val: number) => { productPagination.pageIndex = val; handleSearchProduct() }

const handleDateRangeChange = (value: [string, string]) => {
  if (value && value.length === 2) {
    form.beginTime = value[0]
    // 结束时间强制设为当天 23:59:59
    form.endTime = value[1]// dayjs(value[1]).format('YYYY-MM-DD') + ' 23:59:59'
    // 同步回 dateRange，让选择器显示正确值
    dateRange.value = [form.beginTime, form.endTime]
  } else {
    form.beginTime = ''
    form.endTime = ''
  }
}

const handleActivityTypeChange = () => {
  // 切换活动类型时重置对应时间字段
  form.openedPT = false
  form.partTimeList = []
  form.openedDPT = false
  form.dptList = []
}

const handleOpenedPTChange = (value: boolean) => {
  if (!value) {
    form.partTimeList = []
    form.openedDPT = false
    form.dptList = []
  }
}

const handleAddDPT = () => {
  if (!form.dptList) form.dptList = []
  if (form.dptList.length >= 5) {
    ElMessage.warning('最多只能添加5个时段')
    return
  }
  form.dptList.push({ timeBegin: '00:00', timeEnd: '23:59' })
}

const handleDeleteDPT = (index: number) => {
  form.dptList.splice(index, 1)
  if (form.dptList.length === 0) form.openedDPT = false
}

const handleDeleteItem = (row: SeckillItem) => {
  ElMessageBox.confirm('确定要删除该商品吗？', '提示', {
    confirmButtonText: '确定', cancelButtonText: '取消', type: 'warning'
  }).then(() => {
    const index = form.itemModels.findIndex((item: any) => item.SpecID === row.SpecID)
    if (index > -1) { form.itemModels.splice(index, 1); ElMessage.success('删除成功') }
  }).catch(() => {})
}

// 秒杀库存变化 — inline 直接更新（仅编辑模式下已存在的商品）
const handleSeckillStockChange = async (row: SeckillItem) => {
  if (!isEdit.value || !row.ID) return
  try {
    const res: any = await Api.SeckillUpdateSeckillStockAPI(row.SpecID, row.SeckillStock)
    if (res.Code !== 1) ElMessage.error(res.Message || '更新失败')
  } catch { ElMessage.error('更新失败') }
}

// 精确计算：对应原始 calculationUtil.accAdd/accSub/accMul/accDivied
const accAdd = (a: number, b: number) => {
  const r1 = (a.toString().split('.')[1] || '').length
  const r2 = (b.toString().split('.')[1] || '').length
  const m = Math.pow(10, Math.max(r1, r2))
  return (Math.round(a * m) + Math.round(b * m)) / m
}
const accSub = (a: number, b: number) => {
  const r1 = (a.toString().split('.')[1] || '').length
  const r2 = (b.toString().split('.')[1] || '').length
  const m = Math.pow(10, Math.max(r1, r2))
  const n = Math.max(r1, r2)
  return Number(((a * m - b * m) / m).toFixed(n))
}
const accMul = (a: number, b: number) => {
  const s1 = a.toString(), s2 = b.toString()
  const n1 = (s1.split('.')[1] || '').length
  const n2 = (s2.split('.')[1] || '').length
  return Number(s1.replace('.', '')) * Number(s2.replace('.', '')) / Math.pow(10, n1 + n2)
}
const accDiv = (a: number, b: number) => {
  const s1 = a.toString(), s2 = b.toString()
  const n1 = (s1.split('.')[1] || '').length
  const n2 = (s2.split('.')[1] || '').length
  return Number(s1.replace('.', '')) / Number(s2.replace('.', '')) * Math.pow(10, n2 - n1)
}

// 对应原始 calculationPriceAndPoints(seckillPrice, price)
const calcPriceAndPoints = (seckillPrice: number, inputPrice: number): { price: number; points: number } => {
  const productMoney = Number(store.getters.mallConfig?.ProductMoney || 0)
  const productBonus = Number(store.getters.mallConfig?.ProductBonus || 0)

  if (seckillPrice === inputPrice) return { price: inputPrice, points: 0 }

  // 秒杀价 < 1 时，全部用金额，不拆积分
  if (seckillPrice < 1) return { price: seckillPrice, points: 0 }

  // 取秒杀价的小数部分
  const seckillPriceStr = seckillPrice.toString()
  let seckillDecimal = 0
  if (seckillPriceStr.includes('.')) {
    seckillDecimal = parseFloat('0.' + seckillPriceStr.split('.')[1])
  }

  let finalPrice: number
  if (seckillDecimal > 0) {
    // 有小数：需支付 = floor(用户输入价) + 秒杀价小数部分
    finalPrice = accAdd(Math.floor(inputPrice), seckillDecimal)
  } else {
    // 无小数：需支付不能有小数
    finalPrice = Math.floor(inputPrice)
  }

  let points = 0
  if (productMoney > 0 && productBonus > 0) {
    const diff = accSub(seckillPrice, finalPrice)
    points = diff > 0 ? Math.ceil(accMul(accDiv(diff, productMoney), productBonus)) : 0
  }

  return { price: finalPrice, points }
}

// 秒杀价变化：price = seckillPrice，points = 0（对应原始 beginChangeSeckillPrice）
const handleSeckillPriceChange = (row: SeckillItem) => {
  row.Price = row.SeckillPrice
  row.Points = 0
}

// 需支付变化：走 calculationPriceAndPoints（对应原始 changeSeckillPriceAndPoints）
const handlePriceChange = (row: SeckillItem) => {
  const seckillPrice = row.SeckillPrice || 0
  const price = row.Price ?? 0
  if (price < 0 || price > seckillPrice) {
    row.Price = seckillPrice
    row.Points = 0
    return
  }
  const result = calcPriceAndPoints(seckillPrice, price)
  row.Price = result.price
  row.Points = result.points
}

// 第二步弹框：秒杀价变化（校验必须 < 销售价，对应原始 changeSeckillPriceInModal）
const handleSelectedSeckillPriceChange = (row: SeckillItem, val: number) => {
  if (!val || val <= 0) {
    row.SeckillPrice = undefined as any
    row.Price = undefined as any
    row.Points = 0
    return
  }
  const marketPrice = Number(row.MarketPrice || 0)
  if (marketPrice > 0 && val >= marketPrice) {
    ElMessage.warning('秒杀价必须大于0且小于销售价')
    row.SeckillPrice = undefined as any
    row.Price = undefined as any
    row.Points = 0
    return
  }
  row.SeckillPrice = val
  row.Price = val
  row.Points = 0
}

// 第二步弹框：需支付变化
const handleSelectedPriceChange = (row: SeckillItem, val: number) => {
  row.Price = val ?? undefined as any
  handlePriceChange(row)
}

// 权重变化 — inline 直接更新（仅编辑模式下已存在的商品用 row.SpecID）
const handleRankChange = async (row: SeckillItem) => {
  if (!isEdit.value || !row.ID) return
  try {
    const res: any = await Api.SeckillUpdateRankAPI(row.SpecID, row.Rank)
    if (res.Code !== 1) ElMessage.error(res.Message || '更新失败')
  } catch { ElMessage.error('更新失败') }
}

const handleSubmit = async () => {
  await formRef.value?.validate(async (valid: boolean) => {
    if (!valid) return
    if (!form.itemModels || form.itemModels.length === 0) {
      ElMessage.warning('请至少选择一个商品'); return
    }

    // 活动时间校验
    if (form.activityType === 2) {
      if (!form.beginTime || !form.endTime) {
        ElMessage.warning('请选择活动开始时间与结束时间'); return
      }
      if (new Date(form.endTime) <= new Date(form.beginTime)) {
        ElMessage.warning('活动结束时间必须大于开始时间'); return
      }
      if (form.openedPT && form.partTimeList.length === 0) {
        ElMessage.warning('【时段配置】请至少选择一天'); return
      }
    } else if (form.activityType === 1) {
      if (!form.activityDate || form.period === -1) {
        ElMessage.warning('请选择活动时间与时段'); return
      }
    }

    // 秒杀价校验
    for (const item of form.itemModels) {
      const tagMsg = `${item.ProductName} ${item.PropertyValueNames}`
      if (!item.SeckillPrice || item.SeckillPrice <= 0) {
        ElMessage.warning(`未设置秒杀价：${tagMsg}`); return
      }
      if (item.SeckillPrice >= item.MarketPrice) {
        ElMessage.warning(`秒杀价必须小于销售价：${tagMsg}`); return
      }
    }

    try {
      // 普通秒杀才收集 DPTList/PartTimeList
      const isNormal = form.activityType === 2
      const postData: any = {
        ID: form.id,
        MallID: form.mallID,
        Name: form.name,
        ActivityType: form.activityType,
        BeginTime: form.beginTime || '',
        EndTime: form.endTime || '',
        ActivityDate: form.activityDate || '',
        Period: form.period ?? -1,
        Rank: form.rank,
        StockReleaseType: isNormal && form.stockReleaseType ? 1 : 0,
        OpenedPT: isNormal ? (form.openedPT || false) : false,
        PartTimeList: (isNormal && form.openedPT) ? (form.partTimeList || []) : [],
        openedDPT: isNormal && form.openedPT && form.openedDPT,
        DPTList: (isNormal && form.openedPT && form.openedDPT) ? (form.dptList || []) : [],
        Items: (form.itemModels || []).map((item: SeckillItem) => ({
          ProductID: item.ProductID,
          ProductCode: item.ProductCode,
          ProductName: item.ProductName,
          SpecID: item.SpecID,
          PropertyValueIds: item.PropertyValueIds || '',
          PropertyValueNames: item.PropertyValueNames || '',
          PhotoUrl: item.PhotoUrl || '',
          PhotoFullUrl: item.PhotoFullUrl || '',
          SumPrice: item.SumPrice,
          MarketPrice: item.MarketPrice,
          StoreCount: item.StoreCount,
          SeckillStock: item.SeckillStock || 0,
          SeckillPrice: item.SeckillPrice,
          Price: item.Price,
          Points: item.Points || 0,
          Rank: item.Rank || 0,
          ShopName: item.ShopName || ''
        }))
      }
      const res: any = await Api.SeckillSaveAPI(postData)
      if (res.Code === 1) {
        ElMessage.success('保存成功')
        router.go(-1)
      } else {
        ElMessage.error(res.Message || '保存失败')
      }
    } catch {
      ElMessage.error('保存失败')
    }
  })
}

watch(productStep, (newVal) => {
  if (newVal === 1) {
    // 初始化时价格为空（原始 ProductSelectedListView.cshtml 中秒杀价/需支付无默认值）
    // 补 MarketPrice：第一步商品列表销售价字段为 SumPrice（对应原始 ProductListView 的 data-marketprice="@item.SumPrice"），
    // 第二步及主表格销售价列均绑定 MarketPrice，需在此映射，否则销售价不展示
    selectedProducts.value = JSON.parse(JSON.stringify(tempSelectedProducts.value)).map((item: any) => ({
      ...item,
      MarketPrice: Number(item.MarketPrice || item.SumPrice || 0),
      SeckillPrice: undefined,
      Price: undefined,
      Points: 0,
      SeckillStock: 0,
      Rank: 0
    }))
  }
})
</script>

<style scoped>
.section-title {
  font-size: 16px;
  font-weight: bold;
  margin: 20px 0 15px 0;
  padding-bottom: 10px;
  border-bottom: 1px solid #eee;
}
.dpt-list {
  display: flex;
  flex-direction: column;
  gap: 10px;
}
.dpt-item {
  display: flex;
  align-items: center;
  padding: 10px;
  border: 1px solid #ccc;
  border-radius: 4px;
}
</style>

<style>
.row-joined td {
  color: #999;
  background-color: #f5f5f5 !important;
}
</style>
