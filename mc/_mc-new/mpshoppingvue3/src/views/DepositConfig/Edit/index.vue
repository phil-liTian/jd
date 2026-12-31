<template>
  <el-card class="cardStyle">
    <template #header>
      <span>{{ isEdit ? '编辑' : '新增' }}寄存配置</span>
    </template>

    <el-form ref="formRef" :model="form" :rules="formRules" label-width="150px">
      <el-form-item label="选择品牌店铺" prop="ShopID">
        <el-select
          v-model="form.ShopID"
          placeholder="请选择"
          filterable
          :disabled="isEdit"
          style="width: 400px"
        >
          <el-option
            v-for="shop in shopList"
            :key="shop.ID"
            :label="shop.Name"
            :value="shop.ID"
          />
        </el-select>
      </el-form-item>

      <el-form-item label="寄存最长时效" prop="EffectTime">
        <el-input-number
          v-model="form.EffectTime"
          :min="1"
          :max="99"
          :precision="0"
          style="width: 100px"
        />
        <span style="margin-left: 10px">年</span>
      </el-form-item>

      <el-form-item label="寄存超时处理">
        <span>超时</span>
        <el-input-number
          v-model="form.BillTime"
          :min="0"
          :precision="0"
          style="width: 100px; margin: 0 10px"
        />
        <el-select v-model="form.BillType" style="width: 100px; margin-right: 10px">
          <el-option label="天" :value="1" />
          <el-option label="周" :value="2" />
          <el-option label="月" :value="3" />
          <el-option label="年" :value="4" />
        </el-select>
        <span>开始收取超时服务费，超时</span>
        <el-input-number
          v-model="form.RecycleTime"
          :min="0"
          :precision="0"
          style="width: 100px; margin: 0 10px"
        />
        <el-select v-model="form.RecycleType" style="width: 100px; margin-right: 10px">
          <el-option label="天" :value="1" />
          <el-option label="周" :value="2" />
          <el-option label="月" :value="3" />
          <el-option label="年" :value="4" />
        </el-select>
        <span>后自动回收；</span>
      </el-form-item>

      <el-form-item label="寄存续费">
        <span>寄存到期前</span>
        <el-input-number
          v-model="form.RenewTime"
          :min="0"
          :precision="0"
          style="width: 100px; margin: 0 10px"
        />
        <el-select v-model="form.RenewType" style="width: 100px; margin-right: 10px">
          <el-option label="天" :value="1" />
          <el-option label="周" :value="2" />
          <el-option label="月" :value="3" />
          <el-option label="年" :value="4" />
        </el-select>
        <span>支持用户续费</span>
      </el-form-item>

      <el-form-item label="寄存规则说明" prop="Desc">
        <mc-editor
          v-model="form.Desc"
          :height="300"
          placeholder="请输入寄存规则说明"
        />
      </el-form-item>
    </el-form>

    <el-divider />

    <div class="deposit-items-header">
      <el-button type="primary" :icon="Plus" @click="handleAddItem">
        +新增寄存方式
      </el-button>
    </div>

    <el-table
      :data="itemList"
      border
      stripe
      style="width: 100%; margin-top: 10px"
    >
      <el-table-column label="寄存方式" min-width="120" show-overflow-tooltip>
        <template #default="{ row }">
          <el-tooltip :content="row.Name" placement="top" :disabled="row.Name?.length <= 10">
            <span>{{ row.Name }}</span>
          </el-tooltip>
        </template>
      </el-table-column>
      <el-table-column label="酒窖说明" min-width="150" show-overflow-tooltip>
        <template #default="{ row }">
          <el-tooltip :content="row.Desc" placement="top" :disabled="row.Desc?.length <= 15">
            <span>{{ row.Desc }}</span>
          </el-tooltip>
        </template>
      </el-table-column>
      <el-table-column label="储藏价" width="120" align="center">
        <template #default="{ row }">
          {{ row.UnitFee }}/年/瓶
        </template>
      </el-table-column>
      <el-table-column label="免费时长" width="120" align="center">
        <template #default="{ row }">
          {{ row.FreeDuration ? `${row.FreeDuration}个月` : '--' }}
        </template>
      </el-table-column>
      <el-table-column label="权重" width="120" align="center">
        <template #default="{ row }">
          <el-input-number
            v-model="row.Sort"
            :min="0"
            :precision="0"
            size="small"
            style="width: 100px"
            @change="handleSortChange"
          />
        </template>
      </el-table-column>
      <el-table-column label="示意图" width="100" align="center">
        <template #default="{ row }">
          <el-image
            v-if="row.Photo"
            :src="formatImgUrl(row.Photo)"
            :preview-src-list="[formatImgUrl(row.Photo)]"
            fit="cover"
            style="width: 60px; height: 60px; border-radius: 4px"
          />
        </template>
      </el-table-column>
      <el-table-column label="操作" width="220" align="center" fixed="right">
        <template #default="{ row, $index }">
          <el-space wrap style="margin:12px 0;">
          <el-button
            plain
            size="small"
            :icon="Edit"
            @click="handleEditItem(row, $index)"
          >
            编辑
          </el-button>
          <el-button
            plain
            size="small"
            type="danger"
            :icon="Delete"
            @click="handleDeleteItem($index)"
          >
            删除
          </el-button>
          <el-button
            plain
            size="small"
            @click="handleSetRecommend(row, $index)"
          >
            {{ row.Type === 2 ? '取消厂长推荐' : '设为厂长推荐' }}
          </el-button>
          </el-space>
          <el-space wrap style="margin:12px 0;">
          <el-button
            plain
            size="small"
            :icon="Edit"
            @click="handleEditItem(row, $index)"
          >
            编辑
          </el-button>
          <el-button
            plain
            size="small"
            type="danger"
            :icon="Delete"
            @click="handleDeleteItem($index)"
          >
            删除
          </el-button>
          <el-button
            plain
            size="small"
            @click="handleSetRecommend(row, $index)"
          >
            {{ row.Type === 2 ? '取消厂长推荐' : '设为厂长推荐' }}
          </el-button>
          </el-space>
        </template>
      </el-table-column>
    </el-table>

    <div class="form-footer">
      <el-button type="primary" @click="handleSave" :loading="saving">
        保存
      </el-button>
      <el-button @click="handleCancel">取消</el-button>
    </div>

    <DepositItemDialog
      v-model="dialogVisible"
      :item="currentItem"
      @confirm="handleItemConfirm"
    />
  </el-card>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted, computed } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Plus, Edit, Delete } from '@element-plus/icons-vue'
import {
  DepositConfigGetOneAPI,
  DepositConfigSaveAPI,
  DepositConfigRecommendAPI,
  DepositConfigCancelRecommendAPI,
  MallProductGetShopsAPI
} from './api'
import type { DepositConfigDto, DepositItem, Shop } from './etypes'
import { formatImgUrl } from '@/utils/img'
import checkPermission from '@/utils/permission'
import store from '@/store'

defineOptions({
  name: 'DepositConfigEdit'
})

const router = useRouter()
const route = useRoute()

const formRef = ref()
const saving = ref(false)
const shopList = ref<Shop[]>([])
const itemList = ref<DepositItem[]>([])
const dialogVisible = ref(false)
const currentItem = ref<DepositItem>()
const currentEditIndex = ref(-1)

const form = reactive<DepositConfigDto>({
  ID: 0,
  ShopID: 0,
  MallID: store.getters.mallId,
  EffectTime: 1,
  BillTime: 0,
  BillType: 1,
  RecycleTime: 0,
  RecycleType: 1,
  RenewTime: 0,
  RenewType: 1,
  Desc: ''
})

const formRules = {
  ShopID: [
    { required: true, message: '请选择品牌店铺', trigger: 'change' }
  ],
  EffectTime: [
    { required: true, message: '请输入寄存最长时效', trigger: 'blur' }
  ],
  Desc: [
    { required: true, message: '请输入寄存规则说明', trigger: 'blur' }
  ]
}

const isEdit = computed(() => !!route.query.id)

const getShopList = async () => {
  try {
    const mallId = store.getters.mallId
    const res: any = await MallProductGetShopsAPI(mallId, true, false)
    if (res.Code === 1) {
      shopList.value = res.Data || []
    } else {
      ElMessage.error(res.Message || '获取商户列表失败')
    }
  } catch (error) {
    ElMessage.error('获取商户列表失败')
  }
}

const getDetail = async () => {
  if (!route.query.id) return
  
  try {
    const res: any = await DepositConfigGetOneAPI({
      ID: Number(route.query.id),
      MallID: store.getters.mallId
    })
    if (res.Code === 1) {
      const data = res.Data
      Object.assign(form, {
        ID: data.ID,
        ShopID: data.ShopID,
        MallID: data.MallID,
        EffectTime: data.EffectTime,
        BillTime: data.BillTime,
        BillType: data.BillType,
        RecycleTime: data.RecycleTime,
        RecycleType: data.RecycleType,
        RenewTime: data.RenewTime,
        RenewType: data.RenewType,
        Desc: data.Desc || ''
      })
      if (data.Items && data.Items.length > 0) {
        itemList.value = data.Items
      }
    } else {
      ElMessage.error(res.Message || '获取配置详情失败')
    }
  } catch (error) {
    ElMessage.error('获取配置详情失败')
  }
}

const handleAddItem = () => {
  currentItem.value = undefined
  dialogVisible.value = true
}

const handleEditItem = (row: DepositItem, index: number) => {
  currentItem.value = { ...row }
  currentEditIndex.value = index
  dialogVisible.value = true
}

const handleDeleteItem = (index: number) => {
  ElMessageBox.confirm('确认删除该寄存方式吗？', '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning'
  }).then(() => {
    itemList.value.splice(index, 1)
    ElMessage.success('删除成功')
  }).catch(() => {})
}

const handleSortChange = () => {
  // 排序变化后不需要额外处理，保存时会提交
}

const handleItemConfirm = (item: DepositItem) => {
  if (currentEditIndex.value >= 0) {
    // 编辑模式
    itemList.value[currentEditIndex.value] = item
  } else {
    // 新增模式
    itemList.value.push(item)
  }
  currentEditIndex.value = -1
}

const handleSetRecommend = async (row: DepositItem, index: number) => {
  const isRecommend = row.Type === 2
  const tips = isRecommend ? '是否确认取消设置为厂长推荐' : '是否确认设置为厂长推荐'
  
  if (!row.UniqueID) {
    // 未保存的项，直接修改本地数据
    row.Type = isRecommend ? 1 : 2
    return
  }

  try {
    await ElMessageBox.confirm(tips, '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning'
    })

    const api = isRecommend ? DepositConfigCancelRecommendAPI : DepositConfigRecommendAPI
    const res: any = await api({
      mallId: form.MallID,
      shopId: form.ShopID,
      depositConfigId: form.ID,
      uniqueID: row.UniqueID
    })

    if (res.Code === 1) {
      ElMessage.success('操作成功')
      row.Type = isRecommend ? 1 : 2
    } else {
      ElMessage.error(res.Message || '操作失败')
    }
  } catch (error) {
    if (error !== 'cancel') {
      ElMessage.error('操作失败')
    }
  }
}

const handleSave = async () => {
  try {
    await formRef.value.validate()
    
    saving.value = true
    const submitData = {
      ...form,
      Items: itemList.value
    }

    const res: any = await DepositConfigSaveAPI(submitData)
    if (res.Code === 1) {
      ElMessage.success('保存成功')
      setTimeout(() => {
        router.push({
          name: 'DepositConfig-Index',
          query: { mallID: form.MallID }
        })
      }, 1500)
    } else {
      ElMessage.error(res.Message || '保存失败')
    }
  } catch (error) {
    console.error('保存失败:', error)
  } finally {
    saving.value = false
  }
}

const handleCancel = () => {
  router.back()
}

onMounted(() => {
  if (checkPermission('JiuCustom')) {
    getShopList()
    getDetail()
  } else {
    ElMessage.error('没有权限')
    router.back()
  }
})
</script>

<style scoped>
.cardStyle {
  margin: 0 12px;
}

.deposit-items-header {
  margin-bottom: 10px;
}

.form-footer {
  margin-top: 20px;
  padding-top: 20px;
  border-top: 1px solid #e5e5e5;
  text-align: center;
}
</style>