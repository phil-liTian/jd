<template>
  <div class="category-selector">
    <el-form-item :label="label" :required="required">
      <template v-if="isTakeOut">
        <el-select
          v-model="selectedCategories"
          multiple
          filterable
          placeholder="请选择餐饮商品分类"
          style="width: 400px"
          :disabled="disabled"
          @change="handleChange"
        >
          <el-option
            v-for="item in takeOutCategoryList"
            :key="item.Id"
            :label="item.Name"
            :value="item.Id"
          />
        </el-select>
      </template>
      <template v-else>
        <el-button
          type="primary"
          link
          :icon="ArrowRight"
          @click="showCategoryDialog = true"
          :disabled="disabled"
        >
          已选择<el-text type="primary">{{ selectedCategories.length }}</el-text>个分类，点击修改
          <el-icon><ArrowRight /></el-icon>
        </el-button>
      </template>
    </el-form-item>
    
    <el-dialog
      v-model="showCategoryDialog"
      title="选择商品分类"
      width="600px"
      :close-on-click-modal="false"
    >
      <el-tree
        ref="treeRef"
        :data="categoryTree"
        show-checkbox
        node-key="ID"
        :props="{ label: 'Name', children: 'Children' }"
        :default-checked-keys="selectedCategories"
        @check="handleCheck"
      />
      <template #footer>
        <el-button @click="showCategoryDialog = false">取消</el-button>
        <el-button type="primary" @click="confirmSelection">确定</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script lang="ts" setup>
import { ref, watch, onMounted } from 'vue'
import { ArrowRight } from '@element-plus/icons-vue'
import { getCategoryListAPI, getCategorySelectAPI } from '../api'
import store from '@/store'

interface Category {
  ID: number
  Name: string
  ParentID: number
  Children?: Category[]
}

interface TakeOutCategory {
  Id: number
  Name: string
}

interface Props {
  modelValue: number[]
  label?: string
  required?: boolean
  isTakeOut?: boolean
  disabled?: boolean
}

const props = withDefaults(defineProps<Props>(), {
  label: '选择分类',
  required: false,
  isTakeOut: false,
  disabled: false
})

const emit = defineEmits(['update:modelValue'])

const showCategoryDialog = ref(false)
const takeOutCategoryList = ref<TakeOutCategory[]>([])
const categoryTree = ref<Category[]>([])
const selectedCategories = ref<number[]>([])
const treeRef = ref()

const loadTakeOutCategoryList = async () => {
  try {
    const result: any = await getCategorySelectAPI({
      MallID: store.getters.mallId,
      ShopID: store.getters.shopId,
    })
    if (result.Code === 1 && result.Data) {
      takeOutCategoryList.value = result.Data
    }
  } catch (error) {
    console.error('加载餐饮分类失败:', error)
  }
}

const loadCategoryList = async () => {
  try {
    const result: any = await getCategoryListAPI({
      MallID: store.getters.mallId,
      PageSize: 10000,
      Status: 1,
      IsOnlyCurrent: true
    })
    if (result.Code === 1 && result.Data) {
      const { CustomerCategorys, ChildCustomerCategorys } = result.Data
      const allCategories = [
        ...(CustomerCategorys || []),
        ...(ChildCustomerCategorys || [])
      ]
      categoryTree.value = buildTree(allCategories)
    }
  } catch (error) {
    console.error('加载分类列表失败:', error)
  }
}

const buildTree = (categories: Category[]): Category[] => {
  const map = new Map<number, Category>()
  const roots: Category[] = []
  categories.forEach(item => {
    map.set(item.ID, { ...item, Children: [] })
  })
  categories.forEach(item => {
    const node = map.get(item.ID)!
    if (item.ParentID === 0) {
      roots.push(node)
    } else {
      const parent = map.get(item.ParentID)
      if (parent) {
        parent.Children!.push(node)
      }
    }
  })
  return roots
}

const handleCheck = (data: Category, { checkedKeys }: { checkedKeys: number[] }) => {
  const leafKeys = checkedKeys.filter(key => {
    const node = findNode(categoryTree.value, key)
    return !node || !node.Children || node.Children.length === 0
  })
  selectedCategories.value = leafKeys
}

const findNode = (nodes: Category[], key: number): Category | null => {
  for (const node of nodes) {
    if (node.ID === key) return node
    if (node.Children && node.Children.length > 0) {
      const found = findNode(node.Children, key)
      if (found) return found
    }
  }
  return null
}

const confirmSelection = () => {
  emit('update:modelValue', [...selectedCategories.value])
  showCategoryDialog.value = false
}

const handleChange = () => {
  emit('update:modelValue', [...selectedCategories.value])
}

watch(() => props.modelValue, (newVal) => {
  if (newVal && Array.isArray(newVal)) {
    selectedCategories.value = [...newVal]
  }
}, { immediate: true })

watch(() => props.isTakeOut, (val) => {
  if (val) {
    loadTakeOutCategoryList()
  }
}, { immediate: true })

onMounted(() => {
  if (!props.isTakeOut) {
    loadCategoryList()
  }
})
</script>

<style scoped lang="scss">
.category-selector {
  :deep(.el-dialog__body) {
    max-height: 500px;
    overflow-y: auto;
  }
}
</style>