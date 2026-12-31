<template>
  <div class="pickup-selector">
    <el-form-item label="自提点：">
      <el-button
        type="primary"
        link
        @click="showDialog = true"
        :disabled="disabled"
      >
        已选择<el-text type="primary">{{ selectedPickUps.length }}</el-text>个自提点，点击修改
        <el-icon><ArrowRight /></el-icon>
      </el-button>
    </el-form-item>
    
    <!-- 自提点选择对话框 -->
    <el-dialog
      v-model="showDialog"
      title="选择自提点"
      width="50%"
      :close-on-click-modal="false"
    >
      <div v-if="pickupList.length === 0" class="empty-tips">
        <el-empty description="暂无可用自提点" />
      </div>
      <div v-else class="pickup-list">
        <el-checkbox-group v-model="tempSelectedList">
          <div v-for="(item, index) in pickupList" :key="item.ID" class="pickup-item">
            <el-checkbox :value="item.ID" :disabled="disabled">
              <div class="pickup-content">
                <div class="header">
                  <span class="address-label">地址 {{ index + 1 }}：</span>
                  <span class="address-text">{{ item.PText }}{{ item.CText }}{{ item.AText }}{{ item.Address }}</span>
                </div>
              </div>
            </el-checkbox>
          </div>
        </el-checkbox-group>
      </div>
      <template #footer>
        <el-button @click="showDialog = false">取消</el-button>
        <el-button type="primary" @click="confirmSelection">确定</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script lang="ts" setup>
import { ref, watch, onMounted } from 'vue'
import { ArrowRight } from '@element-plus/icons-vue'
import { getPickUpListAPI } from '../api'
import type { StorePickUpConfigResponse } from '../etypes'
import store from '@/store'

interface Props {
  modelValue: number[]
  disabled?: boolean
}

const props = withDefaults(defineProps<Props>(), {
  disabled: false
})

const emit = defineEmits(['update:modelValue'])

const showDialog = ref(false)
const pickupList = ref<StorePickUpConfigResponse[]>([])
const selectedPickUps = ref<number[]>([])
const tempSelectedList = ref<number[]>([])

// 加载自提点列表
const loadPickUpList = async () => {
  try {
    const mallID = store.getters.mallId
    const shopID = store.getters.shopId
    const result:any = await getPickUpListAPI({ 
      MallID: mallID,
      ShopID: shopID
    })
    
    if (result.Code === 1 && result.Data) {
      pickupList.value = result.Data
    }
  } catch (error) {
    console.error('加载自提点列表失败:', error)
  }
}

// 确认选择
const confirmSelection = () => {
  selectedPickUps.value = [...tempSelectedList.value]
  emit('update:modelValue', [...tempSelectedList.value])
  showDialog.value = false
}

// 监听modelValue变化
watch(() => props.modelValue, (newVal) => {
  if (newVal && Array.isArray(newVal)) {
    selectedPickUps.value = [...newVal]
  }
}, { immediate: true })

// 打开对话框时,初始化临时选中列表
watch(showDialog, (newVal) => {
  if (newVal) {
    tempSelectedList.value = [...selectedPickUps.value]
  }
})

onMounted(() => {
  loadPickUpList()
})
</script>

<style scoped lang="scss">
.pickup-selector {
  .pickup-list {
    max-height: 400px;
    overflow-y: auto;
    padding: 10px 0;
  }
  
  .pickup-item {
    margin-bottom: 15px;
    padding: 15px;
    border: 1px solid #e4e7ed;
    border-radius: 4px;
    transition: all 0.3s;
    
    &:hover {
      border-color: #409eff;
      box-shadow: 0 2px 12px 0 rgba(0, 0, 0, 0.1);
    }
  }
  
  .pickup-content {
    .header {
      display: flex;
      align-items: flex-start;
      line-height: 1.5;
      
      .address-label {
        color: #606266;
        font-weight: 500;
        white-space: nowrap;
      }
      
      .address-text {
        flex: 1;
        margin-left: 8px;
        color: #303133;
      }
    }
  }
}

.empty-tips {
  padding: 40px 0;
}
</style>