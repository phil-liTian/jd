<template>
  <div class="product-edit">
    <el-card>
      <template #header>
        <span>新增商品</span>
      </template>

      <el-form label-width="150px">
        <!-- 商品品类级联选择器 -->
        <el-form-item label="商品品类" required>
          <el-cascader
            v-model="selectedCategoryPath"
            :options="categoryOptions"
            :props="cascaderProps"
            placeholder="请选择商品品类"
            :filterable="true"
            @change="handleCategoryChange"
            style="width: 600px;"
          />
          <div class="category-path">
            <span>您当前选择的是：</span>
            <span>{{ categoryPathText || '无' }}</span>
          </div>
        </el-form-item>

        <!-- 商品类别 -->
        <el-form-item label="商品类别">
          <el-select v-model="productType" placeholder="请选择商品类别" style="width: 300px;">
            <el-option :value="0" label="普通商品" />
            <el-option :value="1" label="储值卡" />
          </el-select>
        </el-form-item>
      </el-form>

      <div class="form-actions">
        <el-button type="primary" :icon="Plus" @click="handleAdd">
          同意并新增
        </el-button>
        <el-button @click="handleCancel">取消</el-button>
      </div>
    </el-card>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, reactive } from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import { Plus } from '@element-plus/icons-vue'
import store from '@/store'
import * as API from './api'

// 路由
const router = useRouter()

// 表单数据
const selectedCategoryPath = ref<number[]>([])
const productType = ref(0)
const categoryOptions = ref<any[]>([])
const isLast = ref(false)

// Cascader 配置
const cascaderProps = {
  value: 'id',
  label: 'name',
  children: 'children',
  lazy: true,
  lazyLoad: async (node: any, resolve: any) => {
    const { level } = node
    const parentId = level === 0 ? 0 : node.data.id
    
    try {
      const res: any = await API.ProductGetChildrenAPI({
        mallID: store.getters.mallId,
        parentID: parentId
      })
      
      if (res.Code === 1 && res.Data && res.Data.data && res.Data.data.length > 0) {
        const children = res.Data.data.map((item: any) => ({
          id: item.sid,
          name: item.name,
          isLeaf: !item.isParent
        }))
        resolve(children)
      } else {
        resolve([])
      }
    } catch (error: any) {
      ElMessage.error(error.message || '获取分类失败')
      resolve([])
    }
  }
}

// 类目路径文本
const categoryPathText = computed(() => {
  if (!selectedCategoryPath.value || selectedCategoryPath.value.length === 0) {
    return '无'
  }
  
  const names: string[] = []
  const findCategoryName = (options: any[], id: number): string | null => {
    for (const option of options) {
      if (option.id === id) {
        return option.name
      }
      if (option.children && option.children.length > 0) {
        const found = findCategoryName(option.children, id)
        if (found) return found
      }
    }
    return null
  }
  
  for (const id of selectedCategoryPath.value) {
    const name = findCategoryName(categoryOptions.value, id)
    if (name) names.push(name)
  }
  
  if (names.length > 0) {
    return names.join(' > ')
  }
  
  return '...'
})

// 处理分类变化
const handleCategoryChange = (value: number[]) => {
  if (value && value.length > 0) {
    // 获取最后一个选中的分类
    const lastCategoryId = value[value.length - 1]
    
    // 检查是否是叶子节点（最后一级分类）
    const findCategory = (options: any[], id: number): any | null => {
      for (const option of options) {
        if (option.id === id) {
          return option
        }
        if (option.children && option.children.length > 0) {
          const found = findCategory(option.children, id)
          if (found) return found
        }
      }
      return null
    }
    
    const selectedCategory = findCategory(categoryOptions.value, lastCategoryId)
    isLast.value = selectedCategory ? !selectedCategory.children || selectedCategory.children.length === 0 : false
  } else {
    isLast.value = false
  }
}

// 新增商品
const handleAdd = async () => {
  // 验证分类是否选择
  if (!selectedCategoryPath.value || selectedCategoryPath.value.length === 0) {
    ElMessage.warning('请选择分类')
    return
  }
  
  // 验证是否选择到最后一级
  if (!isLast.value) {
    ElMessage.warning('请选择下一级分类')
    return
  }
  
  // 获取选中的分类ID
  const categoryId = selectedCategoryPath.value[selectedCategoryPath.value.length - 1]
  
  // 跳转到 ShopProductEdit 页面
  router.push({
    name: 'ShopProductEdit',
    query: {
      typeid: categoryId,
      shopid: store.getters.groupId,
      t: productType.value
    }
  })
}

// 取消
const handleCancel = () => {
  router.go(-1)
}
</script>

<style scoped>
.product-edit {
  padding: 20px;
}

.category-path {
  margin-top: 10px;
  padding: 10px;
  background: #f5f7fa;
  border-radius: 4px;
  font-size: 14px;
  color: #606266;
}

.category-path span:first-child {
  font-weight: bold;
  margin-right: 10px;
}

.form-actions {
  margin-top: 30px;
  text-align: center;
}

.form-actions .el-button {
  margin: 0 10px;
}
</style>