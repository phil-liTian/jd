<template>
  <el-card >
     <h3>优惠券配置</h3>
    <el-divider />
    <el-form :model="formData" label-width="140px" >
      <!-- 优惠券分类 -->
      <el-form-item label="优惠券分类">
        <el-select style="width:400px" v-model="formData.couponCategory" :disabled="isEdit" @change="handleCategoryChange">
          <el-option label="商场券" :value="1" />
          <el-option label="集团券" :value="2" />
        </el-select>
      </el-form-item>

      <!-- 券编号/选择 -->
      <el-form-item label="券编号">
        <div style="display: flex; align-items: center; gap: 10px">
          <el-input
            v-model="formData.couponCode"
            :placeholder="formData.couponCategory === 1 ? '请输入代金券或折扣券券编号' : '请填写需要跨商场使用的集团券模板'"
            :disabled="isEdit"
            style="width: 400px"
            @blur="handleCouponCodeBlur"
          />
          <el-button
            v-if="formData.couponCategory === 1 && !isEdit"
            type="primary"
            @click="showCouponSelectModal"
          >
            +选择优惠券
          </el-button>
        </div>
      </el-form-item>

      <!-- 券详情展示（商场券显示完整信息；集团券输入编号后也查询展示） -->
      <template v-if="couponInfo.typeName || couponInfo.expDateStr || couponInfo.stock !== '0'">
        <el-form-item v-if="formData.couponCategory === 1" label="券类型">
          <span>{{ couponInfo.typeName || '-' }}</span>
        </el-form-item>
        <el-form-item label="券有效期">
          <span>{{ couponInfo.expDateStr || '-' }}</span>
        </el-form-item>
        <el-form-item label="券可用库存">
          <span>{{ couponInfo.stock }} 张</span>
        </el-form-item>
        <el-form-item v-if="formData.couponCategory === 1" label="适用业态/商户">
          <div style="max-height: 150px; overflow: auto">
            {{ couponInfo.businessStr || '-' }}
          </div>
        </el-form-item>
      </template>

      <!-- 支持叠加优惠 -->
      <el-form-item label="支持叠加优惠">
        <el-tooltip v-if="isReadOnly" content="活动已上线，不可修改" placement="top">
          <el-switch
            v-model="formData.isFold"
            :disabled="isReadOnly"
            @change="handleFoldChange"
          />
        </el-tooltip>
        <el-switch
          v-else
          v-model="formData.isFold"
          :disabled="isReadOnly"
          @change="handleFoldChange"
        />
      </el-form-item>

      <!-- 使用限制 -->
      <el-form-item label="使用限制">
        <div style="display: flex; flex-wrap: wrap; align-items: center; gap: 10px">
          <span>单人使用上限:</span>
          <el-input-number
            v-model="formData.perUsedLimit"
            :min="1"
            :disabled="isReadOnly"
            style="width: 180px"
          />
          <span>张</span>
          <template v-if="formData.isFold">
            <span style="margin-left: 40px">单笔订单使用上限:</span>
            <el-input-number
              v-model="formData.orderUsedLimit"
              :min="1"
              :disabled="isReadOnly"
              style="width: 180px"
            />
            <span>张</span>
          </template>
        </div>
      </el-form-item>

      <!-- 支持与满减优惠叠加 -->
      <el-form-item v-if="mallConfig.CouponAndMoneyOff" label="支持与满减优惠叠加">
        <el-switch v-model="formData.couponAndMoneyOff" :disabled="isReadOnly" />
      </el-form-item>

      <!-- 适用商品 -->
      <el-form-item label="适用商品">
        <div style="display: flex; flex-direction: column; gap: 10px">
          <div style="display: flex; align-items: center">
            <el-switch v-model="formData.supportProduct" :disabled="isReadOnly" @change="handleSupportProductChange" />
            <el-text type="info" style="margin-left: 10px">
              以下商品仅限券本身所适用店铺下的所有商品，非店铺适用的商品不展示
            </el-text>
          </div>
          <template v-if="formData.supportProduct">
            <div style="display: flex; align-items: center; gap: 10px">
              <el-button v-if="!isReadOnly" type="default" @click="showSkuSelectModal">
                +选择商品
              </el-button>
              <span>已选 {{ selectedSkus.length }} 款商品</span>
            </div>
          </template>
        </div>
      </el-form-item>

      <!-- 已选商品列表 -->
      <template v-if="formData.supportProduct && selectedSkus.length > 0">
        <el-form-item label="已选商品">
            <el-table :data="currentSkus" border style="width: 1200px">
              <el-table-column label="商品图片" width="90" align="center">
                <template #default="{ row }">
                  <el-image
                    v-if="row.PhotoFullUrl"
                    :src="formatImgUrl(row.PhotoFullUrl)"
                    fit="cover"
                    style="width: 40px; height: 40px"
                  />
                  <span v-else-if="row.IsInvalid" style="color: red">已失效</span>
                </template>
              </el-table-column>
              <el-table-column prop="ProductCode" label="商品编码" width="120" align="center" />
              <el-table-column prop="ShopName" label="商户名" min-width="160" align="center" />
              <el-table-column prop="ProductName" label="商品名称" min-width="200" align="center" />
              <el-table-column prop="PropertyValueNames" label="规格名称" width="120" align="center" />
              <el-table-column prop="StoreCount" label="库存" width="80" align="center" />
              <el-table-column prop="SumPrice" label="销售价(元)" width="110" align="center" />
              <el-table-column v-if="!isReadOnly" label="操作" width="80" align="center" fixed="right">
                <template #default="{ row }">
                  <el-button
                    type="danger"
                    size="small"
                    plain
                    @click="handleDeleteSku(-1, row.PropertyValueIds)"
                  >
                    删除
                  </el-button>
                </template>
              </el-table-column>
            </el-table>
            <div v-if="selectedSkus.length > skuPage.pageSize" style="text-align: right; padding: 10px 0">
              <el-pagination
                v-model:current-page="skuPage.pageIndex"
                :page-size="skuPage.pageSize"
                :total="selectedSkus.length"
                :small="true"
                layout="total, prev, pager, next"
                @current-change="handleSkuPageChange"
              />
            </div>
        </el-form-item>
      </template>
    </el-form>

    <!-- 底部按钮：未上线时才显示保存（对应原始 info.DiscountCouponStatus != Online 才展示） -->
    <div v-if="!isReadOnly" class="form-footer">
      <el-button type="primary" @click="handleSave">保存</el-button>
    </div>

    <!-- 优惠券选择弹窗 -->
    <CouponIframe :multiple="false" coupontype="1,2" ref="couponIframeRef" @confirm="handleCouponIframeConfirm" />

    <!-- SKU选择弹窗 -->
    <SkuSelectModal
      v-model:show="skuSelectVisible"
      :mall-id="mallId"
      :joined-products="selectedSkus.map(s => s.PropertyValueIds)"
      :shop-id-list="couponShopIds"
      @confirm="handleSkuSelectConfirm"
    />
  </el-card>
</template>

<script lang="ts" setup>
import { ref, reactive, computed, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import store from '@/store'
import CouponIframe from '@/components/CouponIframe/index.vue'
import SkuSelectModal from './components/SkuSelectModal.vue'
import { getCouponDetail, getCouponInfo, checkCouponExist, saveCoupon } from './api'
import type {
  CouponInfo,
  PromotionCouponDto,
  SkuItem,
  JoinLimitItem,
  SelectedCoupon,
  MallConfig,
  CouponCategory
} from './etypes'
import { DiscountCouponStatus } from './etypes'
import { formatImgUrl } from '@/utils/img'

const router = useRouter()
const route = useRoute()

// 获取参数
const id = computed(() => Number(route.query.id) || 0)
const mallId = computed(() => store.getters.mallId)

// 是否为编辑模式
const isEdit = computed(() => id.value !== 0)

// 活动状态（从详情接口获取，Online=1 时才只读）
const couponStatus = ref<number>(0)

// 真正只读：编辑且已上线
const isReadOnly = computed(() =>
  isEdit.value && couponStatus.value === DiscountCouponStatus.Online
)

// 商场配置
const mallConfig = ref<MallConfig>({
  MallID: 0,
  CouponAndMoneyOff: false
})

// 表单数据
const formData = ref({
  couponCategory: 1 as CouponCategory,
  couponCode: '',
  isFold: false,
  perUsedLimit: 0,
  orderUsedLimit: 1,
  couponAndMoneyOff: false,
  supportProduct: false
})

// 优惠券信息
const couponInfo = ref<{
  typeName: string
  expDateStr: string
  stock: string
  businessStr: string
}>({
  typeName: '',
  expDateStr: '',
  stock: '0',
  businessStr: ''
})

// 选中的优惠券
const selectedCoupon = ref<SelectedCoupon>({
  couponId: 0,
  couponName: '',
  couponCode: '',
  couponType: 0
})

// 券商户ID列表
const couponShopIds = ref<number[]>([])

// 已选商品
const selectedSkus = ref<SkuItem[]>([])

// SKU分页
const skuPage = reactive({
  pageIndex: 1,
  pageSize: 5
})

// 当前显示的商品
const currentSkus = computed(() => {
  const start = (skuPage.pageIndex - 1) * skuPage.pageSize
  const end = start + skuPage.pageSize
  return selectedSkus.value.slice(start, end)
})

// 弹窗ref
const couponIframeRef = ref()
const skuSelectVisible = ref(false)

// 加载商场配置
const loadMallConfig = () => {
  mallConfig.value = store.getters.mallConfig
  formData.value.couponAndMoneyOff = mallConfig.value.CouponAndMoneyOff
}

// 分类变化
const handleCategoryChange = (val: CouponCategory) => {
  // 切换分类时重置券信息
  resetCouponInfo()
  // 如果已有券编号则重新查询（集团券和商场券都需要查）
  if (formData.value.couponCode) {
    handleCouponCodeBlur()
  }
}

// 券编号失焦
const handleCouponCodeBlur = async () => {
  const code = formData.value.couponCode.trim()
  if (!code) {
    resetCouponInfo()
    return
  }

  try {
    const res:any = await getCouponInfo({
      mallID: mallId.value,
      couponCode: code,
      couponCategory: formData.value.couponCategory
    })
    if (res?.Code === 1 && res?.Data) {
      formData.value.couponCode = res.Data.RuleNo
      couponInfo.value = {
        typeName: res.Data.TypeName,
        expDateStr: res.Data.YXQ,
        stock: `${res.Data.StoreOverCount}`,
        businessStr: res.Data.Verification === 2 ? '全部商户' : res.Data.ShopNameList
      }
      selectedCoupon.value = {
        couponId: res.Data.ID,
        couponName: res.Data.Name,
        couponCode: res.Data.RuleNo,
        couponType: res.Data.Type
      }
      couponShopIds.value = res.Data.Verification === 3 ? res.Data.ShopIDList : []
    } else {
      ElMessage.error(res?.Message || '获取优惠券信息失败')
      resetCouponInfo()
    }
  } catch (error) {
    ElMessage.error('获取优惠券信息失败')
    resetCouponInfo()
  }
}

// 重置优惠券信息
const resetCouponInfo = () => {
  formData.value.couponCode = ''
  couponInfo.value = { typeName: '', expDateStr: '', stock: '0', businessStr: '' }
  selectedCoupon.value = { couponId: 0, couponName: '', couponCode: '', couponType: 0 }
  couponShopIds.value = []
}

// 叠加优惠变化
const handleFoldChange = (val: boolean) => {
  if (!val) {
    formData.value.orderUsedLimit = 1
  }
}

// 适用商品变化
const handleSupportProductChange = (val: boolean) => {
  if (!val) {
    selectedSkus.value = []
  }
}

// 显示优惠券选择弹窗
const showCouponSelectModal = () => {
  couponIframeRef.value?.showData()
}

// CouponIframe确认回调
const handleCouponIframeConfirm = async (data: any) => {
  const coupon = data?.returnItem
  if (!coupon) {
    return
  }

  try {
    const res = await checkCouponExist({
      mallId: mallId.value,
      couponId: coupon.ID
    })
    if (res?.Code !== 1) {
      ElMessage.error('接口调用失败')
      return
    }
    if (res?.Data) {
      ElMessage.warning('券已存在，请重新选择')
      return
    }

    // 设置选中的优惠券信息
    formData.value.couponCode = coupon.RuleNo
    couponInfo.value = {
      typeName: coupon.TypeName,
      expDateStr: coupon.YXQ,
      stock: `${coupon.StoreOverCount} 张`,
      businessStr: coupon.Verification === 2 ? '全部商户' : coupon.ShopNameList
    }
    selectedCoupon.value = {
      couponId: coupon.ID,
      couponName: coupon.Name,
      couponCode: coupon.RuleNo,
      couponType: coupon.Type
    }
    couponShopIds.value = coupon.Verification === 3 ? coupon.ShopIDList : []
  } catch (error) {
    console.error('优惠券选择失败:', error)
  }
}

// 显示SKU选择弹窗
const showSkuSelectModal = () => {
  if (!formData.value.couponCode) {
    ElMessage.warning('请先选择券')
    return
  }
  skuSelectVisible.value = true
}

// SKU选择确认（对应原始 selectProductOk，追加并去重）
const handleSkuSelectConfirm = (skuList: any[]) => {
  skuList.forEach(sku => {
    const exists = selectedSkus.value.some(s => s.PropertyValueIds === sku.PropertyValueIds)
    if (!exists) {
      selectedSkus.value.push({
        PhotoFullUrl: sku.PhotoFullUrl,
        ProductCode: sku.ProductCode,
        ProductID: sku.ProductID,
        ProductName: sku.ProductName,
        PropertyValueIds: sku.PropertyValueIds,
        PropertyValueNames: sku.PropertyValueNames,
        ShopId: sku.ShopId,
        ShopName: sku.ShopName,
        StoreCount: sku.StoreCount,
        SumPrice: sku.SumPrice,
        IsInvalid: sku.IsInvalid || false
      })
    }
  })
  skuPage.pageIndex = 1
}

// 删除商品
const handleDeleteSku = (index: number, propertyValueIds: string) => {
  const idx = selectedSkus.value.findIndex(item => item.PropertyValueIds === propertyValueIds)
  if (idx !== -1) {
    selectedSkus.value.splice(idx, 1)
  }
}

// SKU分页变化
const handleSkuPageChange = (pageIndex: number) => {
  skuPage.pageIndex = pageIndex
}

// 保存
const handleSave = async () => {
  // 编辑模式下，若未重新选择优惠券，确保 couponCode 同步（不覆盖 couponId）
  if (isEdit.value && !selectedCoupon.value.couponId) {
    selectedCoupon.value = {
      ...selectedCoupon.value,
      couponCode: formData.value.couponCode,
    }
  }

  // 集团券验证
  if (formData.value.couponCategory === 2 && !formData.value.couponCode) {
    ElMessage.warning('请填写需要跨商场使用的集团券模板')
    return
  }

  // 商场券验证（编辑模式下已有券编号，不需要重新选择）
  if (!isEdit.value && formData.value.couponCategory === 1 && (!selectedCoupon.value.couponId || !formData.value.couponCode)) {
    ElMessage.warning('请选择优惠券')
    return
  }

  // 使用限制验证
  if (!formData.value.perUsedLimit) {
    ElMessage.warning('请填写单人使用上限')
    return
  }
  if (formData.value.isFold && !formData.value.orderUsedLimit) {
    ElMessage.warning('请填写单笔订单使用上限')
    return
  }
  if (formData.value.isFold && formData.value.perUsedLimit < formData.value.orderUsedLimit) {
    ElMessage.warning('单人使用上限需大于单笔订单使用上限')
    return
  }

  // 适用商品验证
  if (formData.value.supportProduct && selectedSkus.value.length === 0) {
    ElMessage.warning('请选择适用商品')
    return
  }

  // 构造保存参数
  const limitList: JoinLimitItem[] = [
    {
      JoinLimitType: 1,
      Quantity: formData.value.perUsedLimit
    },
    {
      JoinLimitType: 2,
      Quantity: formData.value.orderUsedLimit
    }
  ]

  const skuList = selectedSkus.value.map(item => ({
    ProductID: item.ProductID,
    PropertyValueIds: item.PropertyValueIds
  }))

  const params = {
    ID: id.value,
    MallID: mallId.value,
    CouponCategory: formData.value.couponCategory,
    CouponID: selectedCoupon.value.couponId,
    CouponName: selectedCoupon.value.couponName,
    CouponCode: selectedCoupon.value.couponCode,
    CouponType: selectedCoupon.value.couponType,
    IsFold: formData.value.isFold,
    CouponAndMoneyOff: formData.value.couponAndMoneyOff,
    SupportProduct: formData.value.supportProduct,
    SkuList: skuList,
    JoinLimitList: limitList
  }
    const res:any = await saveCoupon(params)
    if (res?.Code === 1) {
      ElMessage.success('保存成功')
      setTimeout(() => {
        router.push({
          name: 'PromotionCoupon-DiscountCouponList',
          query: {
            mallId: mallId.value
          }
        })
      }, 1000)
    } else {
      ElMessage.error(res?.Message || '保存失败')
    }
  
}

// 加载编辑数据
const loadEditData = async () => {
  if (!isEdit.value) return

  try {
    const res: any = await getCouponDetail({ mallId: mallId.value, id: id.value })
    if (res?.Code !== 1 || !res.Data) {
      ElMessage.error(res?.Message || '获取详情失败')
      return
    }
    const d = res.Data

    // 活动状态（决定是否只读）
    couponStatus.value = d.DiscountCouponStatus || 0

    // 基础表单字段
    formData.value.couponCategory = d.CouponCategory   // 1=Mall 2=Group
    formData.value.couponCode     = d.CouponCode || ''
    formData.value.isFold         = !!d.IsFold
    formData.value.couponAndMoneyOff = !!d.CouponAndMoneyOff
    formData.value.supportProduct = !!d.SupportProduct

    // 使用限制（JoinLimitType: 1=单人上限，2=单笔订单上限）
    const perUsed   = d.JoinLimitList?.find((j: any) => j.JoinLimitType === 1)
    const orderUsed = d.JoinLimitList?.find((j: any) => j.JoinLimitType === 2)
    formData.value.perUsedLimit   = perUsed?.Quantity   || 0
    formData.value.orderUsedLimit = orderUsed?.Quantity || 1

    // 已选优惠券信息
    selectedCoupon.value = {
      couponId:   d.CouponID   || 0,
      couponName: d.CouponName || '',
      couponCode: d.CouponCode || '',
      couponType: d.CouponType || 0
    }

    // 券展示信息（券有效期、适用业态/商户、可用库存）
    couponInfo.value = {
      typeName:    d.CouponType === 1 ? '代金券' : (d.CouponType === 2 ? '折扣券' : '-'),
      expDateStr:  d.ExpDateStr    || '-',
      stock:       d.Quantity != null ? `${d.Quantity}` : '0',
      businessStr: d.BussinessStr  || '-'
    }

    // 券适用商户 ID 列表
    couponShopIds.value = d.ShopIdList || []

    // 已选商品 SKU 列表
    if (d.SkuList?.length) {
      selectedSkus.value = d.SkuList.map((s: any) => ({
        PhotoFullUrl:        s.PhotoFullUrl        || '',
        ProductCode:         s.ProductCode         || '',
        ProductID:           s.ProductID           || 0,
        ProductName:         s.ProductName         || '',
        PropertyValueIds:    s.PropertyValueIds    || '',
        PropertyValueNames:  s.PropertyValueNames  || '',
        ShopId:              s.ShopId              || 0,
        ShopName:            s.ShopName            || '',
        StoreCount:          s.StoreCount          || 0,
        SumPrice:            s.SumPrice            || 0,
        IsInvalid:           !!s.IsInvalid
      }))
    }
  } catch {
    ElMessage.error('获取详情失败')
  }
}
onMounted(async () => {
  loadMallConfig()
  await loadEditData()
})
</script>

<style scoped lang="scss">
.form-footer {
  margin-top: 20px;
  text-align: center;
  padding: 20px 0;
  border-top: 1px solid #e5e5e5;
  background-color: #f5f5f5;
}

</style>