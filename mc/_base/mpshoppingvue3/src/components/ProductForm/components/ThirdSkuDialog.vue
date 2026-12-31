<template>
  <el-dialog v-model="showProxy" title="关联第三方SKU" width="1000px" :close-on-click-modal="false">
    <div class="sku-list">
      <div v-for="(item, index) in skuList" :key="index" class="sku-item">
        <el-form :inline="true" class="sku-form">
          <el-form-item label="SKU编码：">
            <el-input v-model="item.skuCode" placeholder="请输入SKU编码" style="width: 200px" :disabled="disabled">
              <template #append>
                <el-button :icon="Search" :disabled="disabled" @click="handleSearch(index)" />
              </template>
            </el-input>
          </el-form-item>
          <el-form-item label="名称：">
            <el-input v-model="item.skuName" placeholder="SKU名称" style="width: 160px" :disabled="disabled" />
          </el-form-item>
          <el-form-item label="价格：">
            <el-input-number v-model="item.skuPrice" :min="0" :precision="2" :max="9999999" controls-position="right"
              style="width: 140px" :disabled="disabled" />
          </el-form-item>
          <el-form-item label-width="0">
            <el-button v-if="!disabled" type="danger" plain size="small" :icon="Delete"
              @click="handleRemove(index)">删除</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>
    <div v-if="!disabled" class="btn-add-area">
      <el-button type="primary" link @click="handleAdd">+ 添加SKU</el-button>
    </div>

    <template #footer>
      <el-button @click="showProxy = false">取消</el-button>
      <el-button v-if="!disabled" type="primary" @click="handleConfirm">确定</el-button>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, watch } from 'vue'
import { useVModel } from '@vueuse/core'
import { Delete, Search } from '@element-plus/icons-vue'
import { ElMessage } from 'element-plus'
import { getRIMSProductInfoAPI } from '@/views/MallProduct/NewShow/api'

export interface ThirdSkuItem {
  skuName: string
  skuCode: string
  skuPrice: number
}

interface Props {
  show: boolean
  modelValue?: ThirdSkuItem[]
  mallId?: number
  disabled?: boolean
}

const props = withDefaults(defineProps<Props>(), {
  modelValue: () => [],
  mallId: 0,
  disabled: false
})

const emit = defineEmits(['update:show', 'update:modelValue'])

const showProxy = useVModel(props, 'show', emit)
const skuList = ref<ThirdSkuItem[]>([])

// 同步外部数据到内部
watch(
  () => props.show,
  (val) => {
    if (val) {
      skuList.value = props.modelValue?.length
        ? JSON.parse(JSON.stringify(props.modelValue))
        : [{ skuName: '', skuCode: '', skuPrice: 0 }]
    }
  }
)

// 添加SKU（最多10个）
const handleAdd = () => {
  if (skuList.value.length >= 10) {
    ElMessage.warning('最多可关联10个SKU')
    return
  }
  skuList.value.push({ skuName: '', skuCode: '', skuPrice: 0 })
}

// 删除SKU
const handleRemove = (index: number) => {
  skuList.value.splice(index, 1)
}

// 点击搜索按钮，根据SKU编码查询昂捷商品信息
const handleSearch = async (index: number) => {
  const code = skuList.value[index]?.skuCode?.trim()
  if (!code || !props.mallId) return
  try {
    const res: any = await getRIMSProductInfoAPI({ mallId: props.mallId, code })
    if (res.Code !== 1) {
      ElMessage.warning(res.Message || '未找到对应商品')
      skuList.value[index].skuName = ''
      skuList.value[index].skuPrice = 0
      return
    }
    skuList.value[index].skuName = res.Data?.c_name || ''
    skuList.value[index].skuPrice = Number(res.Data?.c_price) || 0
  } catch {
    ElMessage.warning('查询商品信息失败')
  }
}

// 确认
const handleConfirm = () => {
  const validList = skuList.value.filter(item => item.skuName || item.skuCode)
  // 校验填写完整性
  for (const item of validList) {
    if (!item.skuName || !item.skuCode) {
      ElMessage.warning('信息填写不完整，请检查')
      return
    }
  }
  emit('update:modelValue', validList)
  showProxy.value = false
}
</script>

<style scoped lang="scss">
.sku-list {
  max-height: 400px;
  overflow-y: auto;
}

.sku-item {
  margin-bottom: 8px;
  padding: 8px 12px;
  border: 1px solid #ebeef5;
  border-radius: 4px;
  background: #fafafa;
}

.sku-form {
  display: flex;
  align-items: center;
  flex-wrap: wrap;
  gap: 4px;
}

.btn-add-area {
  margin-top: 12px;
}
</style>