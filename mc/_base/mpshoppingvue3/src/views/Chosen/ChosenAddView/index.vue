<template>
  <div class="chosen-add-view-container">
    <el-card>
      <el-table
        v-loading="loading"
        :data="tableData"
        border
        stripe
        style="width: 100%"
      >
        <el-table-column
          label="NO."
          type="index"
          width="60"
          align="center"
        />
        
        <el-table-column
          label="图片"
          width="100"
          align="center"
        >
          <template #default="{ row }">
            <el-image
              :src="getImageUrl(row.Picture)"
              :preview-src-list="[getImageUrl(row.Picture)]"
              fit="cover"
              style="width: 50px; height: 50px"
            />
          </template>
        </el-table-column>
        
        <el-table-column
          label="分类编号"
          prop="ID"
          width="140"
          align="center"
        />
        
        <el-table-column
          label="分类名称"
          min-width="200"
        >
          <template #default="{ row }">
            <span>{{ row.Name }}</span>
            <br v-if="showProductSourceTag(row)" />
            <el-tag v-if="showProductSourceTag(row)" type="info" size="small">
              {{ getProductSourceTagText(row) }}
            </el-tag>
          </template>
        </el-table-column>
        
        <el-table-column
          label="所属一级分类"
          min-width="200"
        >
          <template #default="{ row }">
            {{ getCategoryName(row) }}
          </template>
        </el-table-column>
        
        <el-table-column
          label="操作"
          width="100"
          align="center"
          fixed="right"
        >
          <template #default="{ row }">
            <el-space wrap style="margin:12px 0;">
            <el-button
              type="primary"
              :icon="Check"
              @click="handleSelect(row)"
            >
              选择
            </el-button>
            </el-space>
            <el-space wrap style="margin:12px 0;">
            <el-button
              type="primary"
              :icon="Check"
              @click="handleSelect(row)"
            >
              选择
            </el-button>
            </el-space>
          </template>
        </el-table-column>
      </el-table>
      
      <el-empty v-if="!loading && tableData.length === 0" description="暂无数据" />
    </el-card>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, computed } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import { Check } from '@element-plus/icons-vue'
import * as API from './api'
import type { CategoryItem } from './etypes'
import store from '@/store'

const router = useRouter()
const route = useRoute()

const loading = ref(false)
const tableData = ref<CategoryItem[]>([])
const parentCategoryList = ref<CategoryItem[]>([])
const childCategoryList = ref<CategoryItem[]>([])

const defaultImageSrc = computed(() => {
  return store.getters.mallConfig?.DynamicImagePath + 'mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_50x50_3_0_0.jpg' || ''
})

const productSource = computed(() => {
  return route.query.isPCL === '1' ? 'PublicProduct' : 'SelfCreated'
})

const getImageUrl = (picture: string) => {
  if (!picture) {
    return defaultImageSrc.value
  }
  return picture
}

const showProductSourceTag = (row: CategoryItem) => {
  return productSource.value === 'SelfCreated' && row.LinkedID > 0
}

const getProductSourceTagText = (row: CategoryItem) => {
  if (row.GroupID > 0) {
    return '(集团公共商品库)'
  }
  return '(猫酷公共商品库)'
}

const getCategoryName = (row: CategoryItem) => {
  const parent = parentCategoryList.value.find(p => p.ID === row.ParentID)
  if (parent) {
    return parent.Name
  }
  return '-'
}

const getList = async () => {
  loading.value = true
  try {
    const params = {
      mallID: store.getters.mallId,
      groupID: store.getters.groupId
    }
    const res: any = await API.GetListAPI(params)
    if (res.Code === 1) {
      tableData.value = res.Data?.CustomerCategorys || []
      parentCategoryList.value = res.Data?.ParentCustomerCategorys || []
      childCategoryList.value = res.Data?.ChildCustomerCategorys || []
    } else {
      ElMessage.error(res.Message || '获取分类列表失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '获取分类列表失败')
  } finally {
    loading.value = false
  }
}

const handleSelect = (row: CategoryItem) => {
  const selectedData = {
    id: row.ID,
    picture: row.Picture,
    pictureUrl: getImageUrl(row.Picture),
    name: row.Name,
    parentCategoryName: getCategoryName(row),
    linkedID: row.LinkedID,
    description: row.Description
  }
  
  if (window.opener && !window.opener.closed) {
    window.opener.postMessage(
      {
        type: 'CATEGORY_SELECTED',
        data: selectedData
      },
      '*'
    )
    window.close()
  } else {
    ElMessage.error('无法返回选择结果，请重试')
  }
}

onMounted(() => {
  getList()
})
</script>

<style scoped>
.chosen-add-view-container {
  padding: 20px;
}
</style>