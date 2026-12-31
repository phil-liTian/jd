<template>

    <el-card>
      <template #header>
        <div class="card-header">
          <span>商品品类</span>
          <el-button
            v-if="checkPermission('ProductTypeEdit')"
            type="primary"
            :icon="Plus"
            @click="handleAdd"
          >
            新增商品品类
          </el-button>
        </div>
      </template>
      <el-tree
        ref="productTypeTreeRef"
        :data="treeData"
        :props="treeProps"
        node-key="id"
        default-expand-all
        :expand-on-click-node="false"
        @node-click="handleNodeClick"
      >
        <template #default="{ node, data }">
          <span class="custom-tree-node">
            <span>{{ node.label }}</span>
            <span class="node-actions">
              <el-button
                v-if="checkPermission('ProductTypeDelete')"
                link
                type="danger"
                :icon="Delete"
                size="small"
                @click.stop="handleDelete(data)"
              />
            </span>
          </span>
        </template>
      </el-tree>
    </el-card>

    <!-- 新增商品品类对话框 -->
    <el-dialog
      v-model="addDialogVisible"
      title="新增商品品类"
      width="600px"
      :close-on-click-modal="false"
    >
      <div class="tree-container">
        <el-tree
          ref="selectTreeRef"
          :data="selectTreeData"
          :props="treeProps"
          node-key="id"
          show-checkbox
          default-expand-all
          :expand-on-click-node="false"
        />
      </div>
      <template #footer>
        <el-button @click="addDialogVisible = false">关闭</el-button>
        <el-button
          v-if="checkPermission('ProductTypeEdit')"
          type="primary"
          @click="handleSave"
        >
          保存
        </el-button>
      </template>
    </el-dialog>

    <!-- 删除确认对话框 -->
    <el-dialog
      v-model="deleteDialogVisible"
      title="删除"
      width="400px"
      :close-on-click-modal="false"
    >
      <span>{{ deleteText }}, 确认要删除吗？</span>
      <template #footer>
        <el-button @click="deleteDialogVisible = false">关闭</el-button>
        <el-button
          v-if="checkPermission('ProductTypeDelete')"
          type="primary"
          @click="handleConfirmDelete"
        >
          删除
        </el-button>
      </template>
    </el-dialog>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { Plus, Delete } from '@element-plus/icons-vue'
import { ProductTypeMyProductTypeAPI, ProductTypeProductTypeBasicAPI, ProductTypeAddAPI, ProductTypeDeleteAPI } from './api'
import type { ProductTypeTreeNode } from './etypes'

defineOptions({
  name: 'ProductType'
})

// 全局类型声明
declare global {
  function checkPermission(permission: string): boolean
}

// 引入 store
import store from '@/store'

// 树形数据
const treeData = ref<ProductTypeTreeNode[]>([])
const selectTreeData = ref<ProductTypeTreeNode[]>([])

// 树形组件配置
const treeProps = {
  children: 'children',
  label: 'text'
}

// 树形组件引用
const productTypeTreeRef = ref()
const selectTreeRef = ref()

// 对话框状态
const addDialogVisible = ref(false)
const deleteDialogVisible = ref(false)

// 删除相关
const deleteId = ref<string | number>('')
const deleteText = ref('')

// 加载商品品类树
const loadProductTypeTree = async () => {
  try {
    const res: any = await ProductTypeMyProductTypeAPI({
      mallID: store.getters.mallId
    })
    if (res.Code === 1) {
      treeData.value = res.Data || []
    } else {
      ElMessage.error(res.Message || '获取商品品类失败')
    }
  } catch (error) {
    ElMessage.error('获取商品品类失败')
  }
}

// 加载商品品类基础数据（用于新增对话框）
const loadProductTypeBasic = async () => {
  try {
    const res: any = await ProductTypeProductTypeBasicAPI({})
    if (res.Code === 1) {
      selectTreeData.value = res.Data || []
    } else {
      ElMessage.error(res.Message || '获取商品品类基础数据失败')
    }
  } catch (error) {
    ElMessage.error('获取商品品类基础数据失败')
  }
}

// 新增商品品类
const handleAdd = () => {
  addDialogVisible.value = true
  loadProductTypeBasic()
}

// 保存新增
const handleSave = async () => {
  try {
    const checkedKeys = selectTreeRef.value?.getCheckedKeys() || []
    const ids = checkedKeys.join(',')
    
    if (!ids) {
      ElMessage.warning('请选择商品品类')
      return
    }

    const res: any = await ProductTypeAddAPI({
      ids,
      mallId: store.getters.mallId
    })

    if (res.Code === 1) {
      ElMessage.success('保存成功')
      addDialogVisible.value = false
      loadProductTypeTree()
    } else {
      ElMessage.error(res.Message || '保存失败')
    }
  } catch (error) {
    ElMessage.error('保存失败')
  }
}

// 删除商品品类
const handleDelete = (data: ProductTypeTreeNode) => {
  deleteId.value = data.id
  deleteText.value = data.text
  deleteDialogVisible.value = true
}

// 确认删除
const handleConfirmDelete = async () => {
  try {
    const res: any = await ProductTypeDeleteAPI({
      id: deleteId.value,
      mallId: store.getters.mallId
    })

    if (res.Code === 1) {
      ElMessage.success('删除成功')
      deleteDialogVisible.value = false
      loadProductTypeTree()
    } else {
      ElMessage.error(res.Message || '删除失败')
    }
  } catch (error) {
    ElMessage.error('删除失败')
  }
}

// 节点点击事件
const handleNodeClick = (data: ProductTypeTreeNode) => {
  // 如果节点有链接，则跳转
  if (data.a_attr?.href && data.a_attr.href !== '#' && data.a_attr.href !== 'javascript:;' && data.a_attr.href !== '') {
    window.location.href = data.a_attr.href
  }
}

// 初始化
onMounted(() => {
  loadProductTypeTree()
})
</script>

<style scoped>
.app-container {
  padding: 20px;
}

.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.custom-tree-node {
  flex: 1;
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding-right: 8px;
}

.node-actions {
  display: flex;
  gap: 8px;
}

.tree-container {
  max-height: 400px;
  overflow-y: auto;
}
</style>
