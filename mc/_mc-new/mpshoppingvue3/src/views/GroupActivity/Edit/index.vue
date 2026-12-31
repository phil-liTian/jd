<template>
  <el-card class="cardStyle">
    <template #header>
      <span>{{ form.ID ? '编辑拼团活动' : '新增拼团活动' }}</span>
    </template>

    <el-form ref="formRef" :model="form" :rules="rules" label-width="150px">
      <!-- 活动设置 -->
      <div class="section-title">活动设置</div>

      <el-form-item label="活动时间" required  style="width: 550px">
        <el-date-picker v-model="form.TimeRange" type="datetimerange" range-separator="至" start-placeholder="开始时间"
          end-placeholder="结束时间" format="YYYY-MM-DD HH:mm" value-format="YYYY-MM-DD HH:mm:ss" :disabled="readOnly"
          style="width: 400px" />
      </el-form-item>

      <el-form-item label="活动名称" prop="Name" required>
        <el-input v-model="form.Name" placeholder="请输入活动名称，限20个字" maxlength="20" show-word-limit style="width: 400px"
          :disabled="readOnly" />
      </el-form-item>

      <el-form-item label="排序权重" prop="Rank">
        <el-input-number v-model="form.Rank" :min="0" :max="999999" controls-position="right" :disabled="readOnly"
          style="width: 400px" />
      </el-form-item>

      <el-form-item label="拼团有效期" required>
        <el-input-number v-model="form.Day" :min="0" :max="7" :disabled="readOnly || form.ID > 0"
          style="width: 100px" />
        <span class="unit">日</span>
        <el-input-number v-model="form.Hour" :min="0" :max="24" :disabled="readOnly || form.ID > 0"
          style="width: 100px" />
        <span class="unit">时</span>
        <el-input-number v-model="form.Minute" :min="0" :max="60" :disabled="readOnly || form.ID > 0"
          style="width: 100px" />
        <span class="unit">分</span>
        <el-col :span="24">
          <el-text type="info">若设置1日，用户开团后需要在1日内成团，超时则拼团失败，请尽量缩短拼团有效期</el-text>
        </el-col>
      </el-form-item>

      <el-form-item label="拼团类型">
        <el-radio-group v-model="form.GAType" :disabled="readOnly || form.ID > 0" @change="handleGATypeChange">
          <el-radio :label="GAType.GeneralGroup">普通拼团</el-radio>
          <el-radio :label="GAType.LadderGroup">阶梯拼团</el-radio>
        </el-radio-group>
      </el-form-item>

      <!-- 普通拼团参团人数 -->
      <el-form-item v-if="form.GAType === GAType.GeneralGroup" label="参团人数">
        <el-input-number v-model="generalGroupSize" :min="2" :max="100" :disabled="readOnly || form.ID > 0"
          style="width: 400px" />
        <span class="unit">人</span>
        <el-col :span="24">
          <el-text type="info">请填写2-100的数字,建议成团人数在3人以内,以便快速成团</el-text>
        </el-col>
      </el-form-item>

      <!-- 阶梯拼团参团人数 -->
      <el-form-item v-if="form.GAType === GAType.LadderGroup" label="参团人数">
        <div v-for="(ladder, index) in form.GroupLadder" :key="index" style="margin-bottom: 10px">
          <label class="control-label" style="width: 90px; text-align: left">
            第{{ index + 1 }}阶梯人数
          </label>
          <el-input-number v-model="ladder.Size" :min="2" :max="100" :disabled="readOnly || form.ID > 0" />
          <span class="unit">人</span>
        </div>
        <el-button icon="Plus" v-if="form.GroupLadder.length < 3 && !readOnly && form.ID === 0" type="primary" plain
          @click="handleAddLadder">
          +添加拼团阶梯
        </el-button>
      </el-form-item>

      <el-form-item label="凑团">
        <el-switch v-model="form.IsPublic" :disabled="readOnly" />
        <el-col :span="24">
          <el-text type="info">开启凑团后，活动商品详情页展示未成团的开团列表，买家可以任意参团</el-text>
        </el-col>
      </el-form-item>

      <el-form-item label="到期自动成团">
        <el-switch v-model="form.IsAutoFull" :disabled="readOnly" @change="handleAutoFullChange" />
      </el-form-item>

      <el-form-item v-if="form.IsAutoFull" label="">
        <el-radio-group v-model="form.AutoGroupType" :disabled="readOnly">
          <el-radio :label="AutoGroupType.AllGroup">所有未拼成的团</el-radio>
          <el-radio :label="AutoGroupType.NumberlimitGroup">
            参团人数>=
            <el-input-number v-model="form.AutoNumber" :min="1" :max="99" :disabled="readOnly" style="width: 120px" />
            人
          </el-radio>
        </el-radio-group>
        <el-col :span="24">
          <el-text type="info">开启后，系统将会以"匿名买家"自动凑满成团，但仅对真实拼团买家发货，也不会占用实际库存（存在欺骗性，不建议开启）</el-text>
        </el-col>
      </el-form-item>

      <el-form-item label="团长优惠">
        <el-switch v-model="form.IsParentDisCount" :disabled="readOnly || form.ID > 0" />
        <el-col :span="24">
          <el-text type="info">团长享受优惠价，以刺激用户主动发起拼团</el-text>
        </el-col>
      </el-form-item>

      <el-form-item label="参与限制">
        <el-switch v-model="isLimitType" :disabled="readOnly" @change="handleLimitTypeChange" />
      </el-form-item>

      <template v-if="isLimitType">
        <el-form-item label="">
          <el-text type="primary" style="font-weight: bold">新会员专享</el-text>
        </el-form-item>

        <el-form-item label="">
          <div style="margin-bottom: 10px">
            参与用户身份限制<el-text type="info">（请勾选需要新会员专享限制的用户身份）</el-text>
          </div>
          <el-checkbox-group v-model="form.JoinTypeList" :disabled="readOnly">
            <el-checkbox :label="JoinType.Member">参团用户</el-checkbox>
            <el-checkbox :label="JoinType.Owner">开团用户</el-checkbox>
          </el-checkbox-group>
        </el-form-item>

        <el-form-item label="">
          <div style="margin-bottom: 10px">
            开卡时间限制<el-text type="info">（仅限以下条件开卡用户参与）</el-text>
          </div>
          <el-radio-group v-model="form.TimeLimitType" :disabled="readOnly">
            <el-radio :label="GroupTimeLimit.Day">
              按
              <el-input-number v-model="form.LimitDays" :min="1" :max="365" :disabled="readOnly" style="width: 100px" />
              天内开卡可参与
            </el-radio>
            <el-radio :label="GroupTimeLimit.Activity">
              活动有效期内开卡可参与
            </el-radio>
          </el-radio-group>
        </el-form-item>
      </template>

      <el-form-item label="库存释放">
        <el-switch v-model="isStockRelease" :disabled="readOnly" />
        <el-col :span="24">
          <el-text type="info">活动有效期结束后自动释放剩余已锁定商品库存并下线活动</el-text>
        </el-col>
      </el-form-item>

      <!-- 商品设置 -->
      <div class="section-title" style="margin-top: 30px">商品设置</div>

      <el-form-item label="选择商品" required>
        <el-col :span="24">
          <el-text type="info">最多选择500个商品，一个商品SKU相同时段只能参加一个拼团活动。</el-text>
        </el-col>
        <div style="margin-top: 10px">
          <el-button icon="Plus" v-if="!readOnly" type="primary" @click="handleShowProductModal">
            添加拼团商品
          </el-button>
        </div>
      </el-form-item>

      <el-form-item label="">
        <!-- <div v-loading="itemLoading" class="item-table-container"> -->
          <el-table v-loading="itemLoading" :data="form.GroupItems" border stripe style="width: 100%">
            <el-table-column label="商品图片" width="120" align="center">
              <template #default="{ row }">
                <el-image :src="formatImgUrl(row.PhotoFullUrl)" style="width: 80px; height: 80px" fit="cover" />
              </template>
            </el-table-column>
            <el-table-column prop="ProductCode" label="商品编码" min-width="120" />
            <el-table-column label="商户名" min-width="150">
              <template #default="{ row }">
                {{ row.ShopName }}
                <el-tag v-if="row.ShopStatus === 3" type="danger" size="small">(已禁用)</el-tag>
              </template>
            </el-table-column>
            <el-table-column prop="ProductName" label="商品名称" min-width="180" />
            <el-table-column prop="PropertyValueNames" label="规格名称" min-width="150" />
            <el-table-column prop="StoreCount" label="库存" width="100" align="center" />
            <el-table-column label="拼团库存" width="120" align="center">
              <template #header>
                <el-col>拼团库存<el-button type="primary" @click="handleResetStock" link>重置</el-button></el-col>
              </template>
              <template #default="{ row }">
                <el-link v-if="!readOnly" type="primary" @click="handleChangeStock(row)">
                  {{ row.GroupStock }}
                </el-link>
                <span v-else>{{ row.GroupStock }}</span>
              </template>
            </el-table-column>
            <el-table-column label="销售价(元)" width="120" align="center">
              <template #default="{ row }">
                {{ Number(row.MarketPrice || 0).toFixed(2) }}
              </template>
            </el-table-column>
            <el-table-column label="权重" width="150" align="center">
              <template #default="{ row }">
                <el-input-number v-if="!readOnly" v-model="row.Rank" :min="0" :max="999999" size="small"
                  controls-position="right" style="width: 100px" />
                <span v-else>{{ row.Rank }}</span>
              </template>
            </el-table-column>

            <!-- 普通拼团价 -->
            <template v-if="form.GAType === GAType.GeneralGroup">
              <el-table-column label="拼团价(元)" width="650" align="center">
                <template #default="{ row }">
                  <div class="price-input-group">
                    拼团价<el-input-number v-model="getGroupPriceItems(row)[0].GroupPrice" :min="0.01" :max="999999"
                      :precision="2" :disabled="readOnly" controls-position="right" style="width: 140px"
                      @change="handlePriceChange(row, 0)" />
                    <span>元 需支付</span>
                    <el-input-number v-model="getGroupPriceItems(row)[0].Price" :min="0" :max="999999" :precision="2"
                      :disabled="readOnly" controls-position="right" style="width: 140px"
                      @change="handlePriceChange(row, 0)" />
                    <span>元+</span>
                    <el-input-number v-model="getGroupPriceItems(row)[0].Points" :min="0" :max="999999" disabled
                      controls-position="right" style="width: 140px" />
                    <span>积分</span>
                  </div>
                </template>
              </el-table-column>

              <!-- 团长价 -->
              <el-table-column v-if="form.IsParentDisCount"  label="团长价(元)" width="650" align="center">
                <template #default="{ row }">
                  <div class="price-input-group">
                    团长价<el-input-number v-model="getLeaderPriceItems(row)[0].GroupPrice" :min="0.01" :max="999999" :precision="2"
                      :disabled="readOnly" controls-position="right" style="width: 140px"
                      @change="handleLeaderPriceChange(row)" />
                    <span>元 需支付</span>
                    <el-input-number v-model="getLeaderPriceItems(row)[0].Price" :min="0" :max="999999" :precision="2"
                      :disabled="readOnly" controls-position="right" style="width: 140px"
                      @change="handleLeaderPriceChange(row)" />
                    <span>元+</span>
                    <el-input-number v-model="getLeaderPriceItems(row)[0].Points" :min="0" :max="999999" disabled
                      controls-position="right" style="width: 140px" />
                    <span>积分</span>
                  </div>
                </template>
              </el-table-column>
            </template>

            <!-- 阶梯拼团价 -->
            <template v-else>
              <template v-for="index in form.GroupLadder.length" :key="`ladder-${index}`">
                <el-table-column :label="`第${index}阶梯拼团价(元)`" width="650" align="center">
                  <template #default="{ row }">
                    <div class="price-input-group">
                      拼团价<el-input-number v-model="getGroupPriceItems(row)[index - 1].GroupPrice" :min="0.01" :max="999999"
                        :precision="2" :disabled="readOnly" controls-position="right" style="width: 140px"
                        @change="handlePriceChange(row, index - 1)" />
                      <span>元 需支付</span>
                      <el-input-number v-model="getGroupPriceItems(row)[index - 1].Price" :min="0" :max="999999"
                        :precision="2" :disabled="readOnly" controls-position="right" style="width: 140px"
                        @change="handlePriceChange(row, index - 1)" />
                      <span>元+</span>
                      <el-input-number v-model="getGroupPriceItems(row)[index - 1].Points" :min="0" :max="999999" disabled
                        controls-position="right" style="width: 140px" />
                      <span>积分</span>
                    </div>
                  </template>
                </el-table-column>

                <!-- 阶梯团长价紧跟对应阶梯拼团价 -->
                <el-table-column v-if="form.IsParentDisCount"
                  :key="`ladder-leader-${index}`" :label="`第${index}阶梯团长价(元)`" min-width="650" align="center">
                  <template #default="{ row }">
                    <div class="price-input-group">
                      团长价<el-input-number v-model="getLeaderPriceItems(row)[index - 1].GroupPrice" :min="0.01"
                        :max="999999" :precision="2" :disabled="readOnly" controls-position="right" style="width: 140px"
                        @change="handleLadderLeaderPriceChange(row, index - 1)" />
                      <span>元 需支付</span>
                      <el-input-number v-model="getLeaderPriceItems(row)[index - 1].Price" :min="0"
                        :max="999999" :precision="2" :disabled="readOnly" controls-position="right" style="width: 140px"
                        @change="handleLadderLeaderPriceChange(row, index - 1)" />
                      <span>元+</span>
                      <el-input-number v-model="getLeaderPriceItems(row)[index - 1].Points" :min="0"
                        :max="999999" disabled controls-position="right" style="width: 140px" />
                      <span>积分</span>
                    </div>
                  </template>
                </el-table-column>
              </template>
            </template>

            <el-table-column v-if="!readOnly" label="操作" width="100" align="center">
              <template #default="{ row }">
                <el-space wrap style="margin:12px 0;">
                <el-button icon="Delete" type="danger" plain size="small" @click="handleDeleteItem(row)">
                  删除
                </el-button>
                </el-space>
               
              </template>
            </el-table-column>
          </el-table>
        <!-- </div> -->
      </el-form-item>

      <!-- 底部按钮 -->
      <el-form-item >
        <el-button v-if="checkPermission('GroupActivityEdit') && !readOnly" type="primary" @click="handleSave">
          保存
        </el-button>
        <!-- <el-button @click="handleBack">
          返回
        </el-button> -->
      </el-form-item>
    </el-form>
  </el-card>

  <!-- 商品选择弹框 -->
  <ProductSelectModal v-model:visible="productModalVisible"
    :start-time="form.TimeRange?.[0] || ''" :end-time="form.TimeRange?.[1] || ''" :ga-type="form.GAType"
    :group-count="form.GroupLadder.length" :is-parent-dis-count="form.IsParentDisCount" @confirm="handleProductSelect" />

  <!-- 修改库存弹框 -->
  <el-dialog v-model="stockDialogVisible" title="修改拼团库存" width="40%" :close-on-click-modal="false">
    <el-form-item label="拼团库存">
      <el-input-number v-model="stockForm.GroupStock" :min="0" :max="stockForm.StoreCount" controls-position="right" />
    </el-form-item>
    <template #footer>
      <el-button @click="stockDialogVisible = false">取消</el-button>
      <el-button type="primary" @click="handleSaveStock">确定</el-button>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted, computed, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { GroupActivityGetDetailAPI, GroupActivitySaveAPI, GetGroupProductAndSpecListAPI } from '../api'
import type { GroupDetailModel, GroupItemsDetailModel } from './etypes'
import { GAType, AutoGroupType, GroupLimitType, GroupTimeLimit, JoinType, GLItemType } from './etypes'
import ProductSelectModal from './components/ProductSelectModal.vue'
import { formatImgUrl } from '@/utils/img'
import store from '@/store'
import checkPermission from '@/utils/permission'
defineOptions({
  name: 'GroupActivityEdit'
})

const route = useRoute()
const router = useRouter()

const formRef = ref()
const itemLoading = ref(false)
const readOnly = ref(route.query.readonly === 'true')
const isEdit = computed(() => route.query.id && Number(route.query.id) > 0)
const productModalVisible = ref(false)
const stockDialogVisible = ref(false)
// 标记是否正在加载详情，加载期间不触发 watch 重新初始化价格
const isLoadingDetail = ref(false)

const generalGroupSize = ref(2)
const isLimitType = ref(false)
const isStockRelease = ref(false)

// 不再使用单独的对象存储团长价,直接使用 GroupLadderItems 数组

// 获取商品的拼团价项（按 GroupLadderItems 原始索引顺序，不排序）
const getGroupPriceItems = (item: any) => {
  return item.GroupLadderItems
    .filter((i: any) => i.GLItemType === GLItemType.GroupPrice)
}

// 获取商品的团长价项（按 GroupLadderItems 原始索引顺序，不排序）
const getLeaderPriceItems = (item: any) => {
  return item.GroupLadderItems
    .filter((i: any) => i.GLItemType === GLItemType.LeaderPrice)
}

const form = reactive<GroupDetailModel>({
  ID: Number(route.query.id) || 0,
  MallID: store.getters.mallId,
  Name: '',
  TimeRange: [],
  STime: '',
  ETime: '',
  Rank: 0,
  Day: 0,
  Hour: 0,
  Minute: 1,
  GAType: GAType.GeneralGroup,
  GroupLadder: [{ Size: 2 }],
  IsPublic: false,
  IsAutoFull: false,
  AutoGroupType: AutoGroupType.AllGroup,
  AutoNumber: 0,
  IsParentDisCount: false,
  LimitType: GroupLimitType.NoLimit,
  TimeLimitType: GroupTimeLimit.Day,
  LimitDays: 0,
  JoinTypeList: [],
  StockReleaseType: 0,
  GroupItems: []
})

const stockForm = reactive({
  ProductName: '',
  PropertyValueNames: '',
  SpecID: 0,
  GroupStock: 0,
  StoreCount: 0,
  currentRow: null as GroupItemsDetailModel | null
})

const mallConfig = ref<any>(null)

const rules = {
  Name: [
    { required: true, message: '请输入活动名称', trigger: 'blur' },
    { min: 2, max: 20, message: '活动名称请输入2-20个字', trigger: 'blur' }
  ]
}

const handleGATypeChange = () => {
  if (form.GAType === GAType.GeneralGroup) {
    form.GroupLadder = [{ Size: 2 }]
    generalGroupSize.value = 2
  } else {
    form.GroupLadder = [{ Size: 2 }, { Size: 3 }]
  }
  
  // 重新初始化所有商品的 GroupLadderItems
  form.GroupItems.forEach((item: any) => {
    item.GroupLadderItems = initGroupLadderItems(form.GAType, form.GroupLadder.length, form.IsParentDisCount, item.MarketPrice || 0)
  })
}

const handleAddLadder = () => {
  if (form.GroupLadder.length < 3) {
    form.GroupLadder.push({ Size: 0 })
    // 更新所有商品的 GroupLadderItems
    form.GroupItems.forEach((item: any) => {
      item.GroupLadderItems = initGroupLadderItems(form.GAType, form.GroupLadder.length, form.IsParentDisCount, item.MarketPrice || 0)
    })
  }
}

const handleAutoFullChange = () => {
  if (!form.IsAutoFull) {
    form.AutoGroupType = AutoGroupType.AllGroup
    form.AutoNumber = 0
  }
}

const handleLimitTypeChange = () => {
  form.LimitType = isLimitType.value ? GroupLimitType.NewMember : GroupLimitType.NoLimit
}

const handleShowProductModal = () => {
  // 验证必填信息（与原 js 逻辑保持一致）
  const period = form.Day * 1440 + form.Hour * 60 + form.Minute
  if (!form.TimeRange || form.TimeRange.length !== 2 || !form.Name || period === 0) {
    ElMessage.warning('请选择活动时间、名称、有效期后，再添加拼团商品')
    return
  }
  productModalVisible.value = true
}

const handleProductSelect = (selectedItems: any[]) => {
  // 验证sku是否已在本拼团活动中
  const duplicateItems: string[] = []
  const newItems: any[] = []
  selectedItems.forEach((item: any) => {
    const existItem = form.GroupItems.find((i: any) => i.PropertyValueIds === item.PropertyValueIds)
    if (existItem) {
      duplicateItems.push(`${item.ProductName}(${item.PropertyValueNames})`)
    } else {
      newItems.push(item)
    }
  })
  if (duplicateItems.length > 0) {
    ElMessage.warning(`商品规格已在本拼团活动中：${duplicateItems.join(', ')}`)
  }
  
  // 添加不重复的商品到列表,并确保 GroupLadderItems 结构正确
  newItems.forEach((item: any) => {
    // 确保每个商品的 GroupLadderItems 结构正确
    if (!item.GroupLadderItems || item.GroupLadderItems.length === 0) {
      item.GroupLadderItems = initGroupLadderItems(form.GAType, form.GroupLadder.length, form.IsParentDisCount, item.MarketPrice || 0)
    }
    // 确保基本字段存在
    item.GroupStock = item.GroupStock || 0
    item.Rank = item.Rank || 0
    form.GroupItems.push(item)
  })
}

const initGroupLadderItems = (gaType: number, ladderCount: number, isParentDisCount: boolean, marketPrice: number = 0): any[] => {
  const items: any[] = []
  // 默认拼团价 = 销售价 - 0.01（最小0.01），保留两位小数
  const defaultGroupPrice = marketPrice > 0.01
    ? parseFloat((marketPrice - 0.01).toFixed(2))
    : 0.01
  // 默认团长价 = 拼团价 - 0.01
  const defaultLeaderPrice = defaultGroupPrice > 0.01
    ? parseFloat((defaultGroupPrice - 0.01).toFixed(2))
    : 0.01

  if (gaType === GAType.GeneralGroup) {
    // 普通拼团：一个拼团价，可选一个团长价
    items.push({
      GroupPrice: defaultGroupPrice,
      Price: defaultGroupPrice,
      Points: 0,
      GLItemType: GLItemType.GroupPrice
    })
    if (isParentDisCount) {
      items.push({
        GroupPrice: defaultLeaderPrice,
        Price: defaultLeaderPrice,
        Points: 0,
        GLItemType: GLItemType.LeaderPrice
      })
    }
  } else {
    // 阶梯拼团：每个阶梯一个拼团价，可选团长价（价格依次递减）
    for (let i = 0; i < ladderCount; i++) {
      const ladderPrice = parseFloat((defaultGroupPrice - i * 0.01).toFixed(2))
      const validPrice = ladderPrice > 0.01 ? ladderPrice : 0.01
      items.push({
        GroupPrice: validPrice,
        Price: validPrice,
        Points: 0,
        GLItemType: GLItemType.GroupPrice
      })
    }
    if (isParentDisCount) {
      for (let i = 0; i < ladderCount; i++) {
        const ladderGroupPrice = items[i].GroupPrice
        const ladderLeaderPrice = ladderGroupPrice > 0.01
          ? parseFloat((ladderGroupPrice - 0.01).toFixed(2))
          : 0.01
        items.push({
          GroupPrice: ladderLeaderPrice,
          Price: ladderLeaderPrice,
          Points: 0,
          GLItemType: GLItemType.LeaderPrice
        })
      }
    }
  }

  return items
}

const handlePriceChange = (row: any, index: number) => {
  const groupPrices = getGroupPriceItems(row)
  const priceItem = groupPrices[index]
  if (!priceItem) return

  // 验证拼团价必须小于销售价
  if (priceItem.GroupPrice >= row.MarketPrice) {
    ElMessage.warning(`拼团价必须小于销售价（${(row.MarketPrice as number).toFixed(2)} 元）`)
    priceItem.GroupPrice = parseFloat((row.MarketPrice - 0.01).toFixed(2))
  }

  // 拼团价变更时,需支付默认等于拼团价
  priceItem.Price = priceItem.GroupPrice
  priceItem.Points = calculatePoints(priceItem.GroupPrice, priceItem.Price)
}

const handleLeaderPriceChange = (row: any) => {
  const leaderPrices = getLeaderPriceItems(row)
  const leaderItem = leaderPrices[0]
  if (!leaderItem) return

  // 团长价变更时,需支付默认等于团长价
  leaderItem.Price = leaderItem.GroupPrice
  leaderItem.Points = calculatePoints(leaderItem.GroupPrice, leaderItem.Price)

  // 验证团长价必须小于拼团价
  const groupPrices = getGroupPriceItems(row)
  if (groupPrices[0] && leaderItem.GroupPrice >= groupPrices[0].GroupPrice) {
    ElMessage.warning('团长价必须小于拼团价')
    leaderItem.GroupPrice = groupPrices[0].GroupPrice - 0.01
    leaderItem.Price = leaderItem.GroupPrice
    leaderItem.Points = calculatePoints(leaderItem.GroupPrice, leaderItem.Price)
  }
}

const handleLadderLeaderPriceChange = (row: any, ladderIndex: number) => {
  const leaderPrices = getLeaderPriceItems(row)
  const leaderItem = leaderPrices[ladderIndex]
  if (!leaderItem) return

  // 团长价变更时,需支付默认等于团长价
  leaderItem.Price = leaderItem.GroupPrice
  leaderItem.Points = calculatePoints(leaderItem.GroupPrice, leaderItem.Price)

  // 验证阶梯团长价必须小于对应阶梯的拼团价
  const groupPrices = getGroupPriceItems(row)
  if (groupPrices[ladderIndex] && leaderItem.GroupPrice >= groupPrices[ladderIndex].GroupPrice) {
    ElMessage.warning(`第${ladderIndex + 1}阶梯团长价必须小于拼团价`)
    leaderItem.GroupPrice = groupPrices[ladderIndex].GroupPrice - 0.01
    leaderItem.Price = leaderItem.GroupPrice
    leaderItem.Points = calculatePoints(leaderItem.GroupPrice, leaderItem.Price)
  }
}

const calculatePoints = (groupPrice: number, price: number): number => {
  if (!mallConfig.value || !mallConfig.value.ProductMoney || !mallConfig.value.ProductBonus) {
    return 0
  }

  const productMoney = mallConfig.value.ProductMoney
  const productBonus = mallConfig.value.ProductBonus

  if (groupPrice <= 0 || price > groupPrice) {
    return 0
  }

  // 计算积分：(总价 - 需支付) / 每xx元 * 换算的xx积分，结果向上取整
  const points = Math.ceil((groupPrice - price) / productMoney * productBonus)
  return points
}

const handleChangeStock = (row: GroupItemsDetailModel) => {
  stockForm.ProductName = row.ProductName
  stockForm.PropertyValueNames = row.PropertyValueNames
  stockForm.SpecID = row.SpecID
  stockForm.GroupStock = row.GroupStock
  stockForm.StoreCount = row.StoreCount
  stockForm.currentRow = row
  stockDialogVisible.value = true
}

const handleSaveStock = () => {
  if (stockForm.currentRow) {
    stockForm.currentRow.GroupStock = stockForm.GroupStock
  }
  stockDialogVisible.value = false
}

const handleDeleteItem = (row: GroupItemsDetailModel) => {
  const index = form.GroupItems.findIndex((item: any) => item.SpecID === row.SpecID)
  if (index > -1) {
    form.GroupItems.splice(index, 1)
  }
}

const handleResetStock = () => {
  form.GroupItems.forEach((item: any) => {
    item.GroupStock = 0
  })
  ElMessage.success('拼团库存已重置')
}

const handleSave = async () => {
  try {
    // 验证表单
    if (!form.TimeRange || form.TimeRange.length !== 2 || !form.Name) {
      ElMessage.warning('请选择活动时间、名称')
      return
    }

    // 计算有效期（分钟）
    const period = form.Day * 1440 + form.Hour * 60 + form.Minute
    if (period < 15 || period > 10080) {
      ElMessage.warning('拼团有效期需在15分钟至7天之间')
      return
    }

    if (form.TimeRange[0] >= form.TimeRange[1]) {
      ElMessage.warning('活动结束时间必须大于活动开始时间')
      return
    }

    // 验证拼团类型
    if (form.GAType === GAType.GeneralGroup) {
      if (generalGroupSize.value < 2 || generalGroupSize.value > 100) {
        ElMessage.warning('参团人数仅支持2-100人之间的正整数')
        return
      }
      form.GroupLadder = [{ Size: generalGroupSize.value }]
    } else {
      for (let i = 0; i < form.GroupLadder.length; i++) {
        const size = form.GroupLadder[i].Size
        if (size < 2 || size > 100) {
          ElMessage.warning(`第${i + 1}阶梯参团人数仅支持2-100人之间的正整数`)
          return
        }
        if (i > 0 && size <= form.GroupLadder[i - 1].Size) {
          ElMessage.warning(`第${i + 1}阶梯人数必须大于第${i}阶梯人数`)
          return
        }
      }
    }

    // 验证自动成团人数
    if (form.IsAutoFull && form.AutoGroupType === AutoGroupType.NumberlimitGroup) {
      const maxSize = form.GAType === GAType.GeneralGroup
        ? generalGroupSize.value
        : Math.max(...form.GroupLadder.map(l => l.Size))
      if (form.AutoNumber >= maxSize) {
        ElMessage.warning('自动成团人数应小于最大参团人数')
        return
      }
    }

    // 验证参与限制
    if (isLimitType.value) {
      if (form.JoinTypeList.length === 0) {
        ElMessage.warning('请选择参与用户身份限制')
        return
      }
      if (form.TimeLimitType === GroupTimeLimit.Day) {
        if (form.LimitDays < 1 || form.LimitDays > 365) {
          ElMessage.warning('新会员专享开卡时间限制仅支持365天之间的正整数')
          return
        }
      }
    }

    // 验证商品
    if (form.GroupItems.length === 0) {
      ElMessage.warning('请选择商品')
      return
    }

    // 构造提交数据，严格对照能正常保存的数据格式
    const postData: any = {
      ...form,                          // 保留 form 上所有已有字段（含编辑时回填的完整信息）
      STime:            form.TimeRange[0],
      ETime:            form.TimeRange[1],
      Period:           period,
      LimitType:        isLimitType.value ? GroupLimitType.NewMember : GroupLimitType.NoLimit,
      JoinTypeList:     isLimitType.value ? form.JoinTypeList : [],
      StockReleaseType: isStockRelease.value ? 1 : 0,
      GroupLadder:      form.GroupLadder,  // 保留 ID/MallID/GAID（编辑时存在）
      GroupItems:       form.GroupItems.map((item: any) => ({
        ...item,                           // 保留所有原始字段（含 ID/GItemID 等关联字段）
        ItemID:     item.ItemID || item.ProductID || 0,
        GroupStock: item.GroupStock || 0,
        Rank:       item.Rank || 0,
        GroupLadderItems: (item.GroupLadderItems || []).map((li: any) => ({
          ...li,                           // 保留 ID/GItemID/GLadderID/MallID/Status 等
          GroupPrice: li.GroupPrice || 0,
          Price:      li.Price      || 0,
          Points:     li.Points     || 0,
          GLItemType: li.GLItemType
        }))
      }))
    }

    const res: any = await GroupActivitySaveAPI(postData)
    if (res.Code === 1) {
      ElMessage.success('保存成功')
      router.push({ name: 'GroupActivity-Index', query: { mallID: form.MallID } })
    } else {
      ElMessage.error(res.Message || '保存失败')
    }
  } catch (error) {
    ElMessage.error('保存失败')
  }
}

// 不再需要 mergeLeaderPriceItems 函数,因为数据已经在 GroupLadderItems 中正确维护

const handleBack = () => {
  router.back()
}

const loadDetail = async () => {
  try {
    const mallId = store.getters.mallId
    const id = Number(route.query.id) || 0
    if (!id) return

    // 标记加载中，防止 watch 触发时重置价格数据
    isLoadingDetail.value = true

    const res: any = await GroupActivityGetDetailAPI({ MallID: mallId, ID: id })
    if (res.Code !== 1) {
      ElMessage.error(res.Message || '加载失败')
      return
    }
    const data = res.Data
    Object.assign(form, data)

    // Period（分钟）拆分为 Day/Hour/Minute
    const period = data.Period || 0
    form.Day    = Math.floor(period / 1440)
    form.Hour   = Math.floor((period % 1440) / 60)
    form.Minute = period % 60

    // 活动时间
    if (form.STime && form.ETime) {
      const fmt = (t: any) => typeof t === 'string' ? t : new Date(t).toLocaleString()
      form.TimeRange = [fmt(form.STime), fmt(form.ETime)]
    }

    // 表单开关状态
    isLimitType.value    = data.LimitType === GroupLimitType.NewMember
    isStockRelease.value = data.StockReleaseType === 1

    // 普通拼团参团人数回填
    if (form.GAType === GAType.GeneralGroup && form.GroupLadder?.length > 0) {
      generalGroupSize.value = Number(form.GroupLadder[0].Size)
    }

    // 补充 GroupItems 的商品展示字段
    if (form.GroupItems?.length) {
      const productIds = [...new Set(form.GroupItems.map((x: any) => x.ProductID).filter(Boolean))]
      try {
        const pRes: any = await GetGroupProductAndSpecListAPI({
          MallID: mallId,
          ProductIDs: productIds,
          PageIndex: 1,
          PageSize: 500
        })
        if (pRes?.Code === 1 && pRes.Data) {
          const pData = pRes.Data
          const products  = pData.Products  || []
          const specs     = pData.ProductSpecs || []
          const expenses  = pData.ProductSpecExpenses || []
          const photos    = pData.PhotoUrls  || []
          const shops     = pData.Shops      || []

          // 建立 PropertyValueIds → 展示字段 的映射
          const specMap = new Map<string, any>()
          for (const spec of specs) {
            const product = products.find((p: any) => p.ID === spec.ProductID)
            const expense = expenses.find((e: any) => e.ProductID === spec.ProductID && e.ProductSpecID === spec.ID)
            const photo   = photos.find((ph: any) => ph.RID === spec.ProductID)
            const shop    = shops.find((s: any) => s.ShopID === product?.ShopID)
            specMap.set(spec.PropertyValueIds, {
              ProductName:         product?.Name    || '',
              ProductCode:         product?.Code    || '',
              ShopName:            shop?.ShopName   || '',
              PhotoUrl:            photo?.Url       || '',
              PhotoFullUrl:        photo?.Url       || '',
              PropertyValueNames:  spec.PropertyValueNames || '',
              StoreCount:          spec.StoreCount  || 0,
              MarketPrice:         expense?.SumPrice || 0,
              SpecID:              spec.ID          || 0
            })
          }

          // 合并到 GroupItems
          form.GroupItems.forEach((item: any) => {
            const extra = specMap.get(item.PropertyValueIds)
            if (extra) Object.assign(item, extra)
            // GroupStore → GroupStock 兼容
            if (item.GroupStore !== undefined && !item.GroupStock) {
              item.GroupStock = item.GroupStore
            }
          })
        }
      } catch {
        console.error('补充商品展示字段失败')
      }
    }
  } catch (error) {
    ElMessage.error('加载失败')
  } finally {
    // 加载完成，恢复 watch 监听
    isLoadingDetail.value = false
  }
}



onMounted(async () => {
  mallConfig.value = store.getters.mallConfig

  const id = Number(route.query.id) || 0
  if (id) {
    await loadDetail()
  } else {
    form.GroupLadder = [{ Size: 2 }]
  }
})

// 监听团长优惠变化,重新初始化商品的 GroupLadderItems
watch(() => form.IsParentDisCount, (newVal) => {
  // 加载详情期间不触发重置，避免覆盖接口返回的真实价格数据
  if (isLoadingDetail.value) return
  if (form.GroupItems.length > 0) {
    form.GroupItems.forEach((item: any) => {
      item.GroupLadderItems = initGroupLadderItems(form.GAType, form.GroupLadder.length, newVal, item.MarketPrice || 0)
    })
  }
})
</script>

<style scoped lang="scss">
.section-title {
  font-size: 16px;
  font-weight: bold;
  padding: 10px 0;
  border-bottom: 1px solid #e5e5e5;
  margin-bottom: 20px;
}

.unit {
  margin-left: 10px;
  margin-right: 20px;
}

.price-input-group {
  display: flex;
  align-items: center;
  gap: 5px;
}

.item-table-container {
  min-height: 300px;
}

:deep(.el-input-number) {
  width: 100%;
}
</style>