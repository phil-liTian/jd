<!--
 * @Author: phil
 * @Date: 2025-12-18 20:14:20
 * @Description: 角色选择器组件 - 按照UI设计图实现的人员选择功能
-->
<template>
  <JDModal 
    v-model:show="visible" 
    class="role-selector-modal" 
    title="选择人员"
    :width="1000"
    :show-footer="false"
  >
    <!-- 人员选择器主体 -->
    <div class="role-selector">
      <!-- 左侧人员列表面板 -->
      <div class="role-selector__left-panel">
        <!-- 左侧标题 -->
        <div class="panel-header">
          <h3 class="panel-title">人员</h3>
        </div>
        
        <!-- 搜索框 -->
        <div class="search-section">
          <el-input
            v-model="searchKeyword"
            placeholder="输入昵称、账号搜索"
            clearable
            @input="handleSearch"
          >
            <template #suffix>
              <el-icon class="search-icon"><Search /></el-icon>
            </template>
          </el-input>
        </div>
        
        <!-- 全选选项 -->
        <div class="select-all-section">
          <el-checkbox 
            v-model="isSelectAll"
            :indeterminate="isIndeterminate"
            @change="handleSelectAll"
          >
            全选
          </el-checkbox>
        </div>
        
        <!-- 人员列表 -->
        <div class="user-list">
          <div 
            v-for="user in filteredUserList" 
            :key="user.id"
            class="user-item"
            :class="{ 'user-item--selected': selectedUserIds.includes(user.id) }"
            @click="handleUserToggle(user)"
          >
            <el-checkbox 
              :model-value="selectedUserIds.includes(user.id)"
              @change="handleUserToggle(user)"
              @click.stop
            />
            <el-avatar 
              :size="32" 
              :src="user.avatar"
              class="user-avatar"
            >
              {{ user.name.charAt(0) }}
            </el-avatar>
            <span class="user-name">{{ user.name }}</span>
          </div>
        </div>
      </div>
      
      <!-- 中间分割线 -->
      <div class="role-selector__divider">
        <el-button 
          type="primary" 
          :icon="ArrowRight" 
          circle 
          size="small"
          :disabled="selectedUserIds.length === 0"
          @click="handleMoveToSelected"
        />
      </div>
      
      <!-- 右侧已选人员面板 -->
      <div class="role-selector__right-panel">
        <!-- 右侧标题 -->
        <div class="panel-header">
          <h3 class="panel-title">已选：人员 {{ selectedUserIds.length }}</h3>
          <el-button 
            type="primary" 
            text 
            size="small"
            :disabled="selectedUserIds.length === 0"
            @click="handleClearAll"
          >
            清空
          </el-button>
        </div>
        
        <!-- 选择限制提示 -->
        <div class="limit-tip">
          最多只能选择 {{ maxSelectCount }} 项
        </div>
        
        <!-- 已选人员列表 -->
        <div class="selected-list">
          <div 
            v-for="userId in selectedUserIds" 
            :key="userId"
            class="selected-item"
          >
            <el-avatar 
              :size="32" 
              :src="getUserById(userId)?.avatar"
              class="user-avatar"
            >
              {{ getUserById(userId)?.name?.charAt(0) }}
            </el-avatar>
            <span class="user-name">{{ getUserById(userId)?.name }}</span>
            <el-button 
              type="danger" 
              text 
              :icon="Close" 
              size="small"
              @click="handleRemoveUser(userId)"
            />
          </div>
        </div>
      </div>
    </div>
    
    <!-- 底部操作按钮 -->
    <div class="role-selector__footer">
      <el-button @click="handleCancel">取消</el-button>
      <el-button type="primary" @click="handleConfirm">确定</el-button>
    </div>
  </JDModal>
</template>

<script setup>
import { ref, computed, onMounted, watch } from 'vue'
import { ElMessage } from 'element-plus'
import { Search, ArrowRight, Close } from '@element-plus/icons-vue'
import JDModal from 'remoteApp/JDModal'

// 定义组件名称
defineOptions({ name: 'RoleSelector' })

// 定义props
const props = defineProps({
  // 是否显示弹窗
  show: {
    type: Boolean,
    default: false
  },
  // 默认选中的用户ID列表
  defaultSelectedIds: {
    type: Array,
    default: () => []
  },
  // 最大选择数量
  maxSelectCount: {
    type: Number,
    default: 100
  },
  // 可选：角色ID，用于过滤人员
  roleId: {
    type: String,
    default: ''
  }
})

// 定义emits
const emit = defineEmits([
  'update:show',
  'confirm',
  'cancel'
])

// 响应式数据
const visible = computed({
  get: () => props.show,
  set: (val) => emit('update:show', val)
})

const searchKeyword = ref('')
const selectedUserIds = ref([])
const userList = ref([])
const loading = ref(false)

// 计算属性 - 过滤后的用户数据
const filteredUserList = computed(() => {
  if (!searchKeyword.value) {
    return userList.value
  }
  const keyword = searchKeyword.value.toLowerCase()
  return userList.value.filter(user => 
    user.name.toLowerCase().includes(keyword) ||
    user.department?.toLowerCase().includes(keyword)
  )
})

// 计算属性 - 全选状态
const isSelectAll = computed({
  get() {
    return filteredUserList.value.length > 0 && 
           filteredUserList.value.every(user => selectedUserIds.value.includes(user.id))
  },
  set(val) {
    if (val) {
      // 全选：将当前过滤列表中的所有用户添加到已选列表
      const newSelectedIds = [...selectedUserIds.value]
      filteredUserList.value.forEach(user => {
        if (!newSelectedIds.includes(user.id)) {
          if (newSelectedIds.length < props.maxSelectCount) {
            newSelectedIds.push(user.id)
          }
        }
      })
      selectedUserIds.value = newSelectedIds
    } else {
      // 取消全选：移除当前过滤列表中的所有用户
      selectedUserIds.value = selectedUserIds.value.filter(id => 
        !filteredUserList.value.some(user => user.id === id)
      )
    }
  }
})

// 计算属性 - 半选状态
const isIndeterminate = computed(() => {
  const selectedInFiltered = filteredUserList.value.filter(user => 
    selectedUserIds.value.includes(user.id)
  )
  return selectedInFiltered.length > 0 && selectedInFiltered.length < filteredUserList.value.length
})

// 监听弹窗显示状态
watch(() => props.show, (newVal) => {
  if (newVal) {
    console.log('newVal', newVal);
    
    // 初始化选中的用户ID
    selectedUserIds.value = [...props.defaultSelectedIds]
    // 加载用户数据
    loadUserList()
  }
})

// 生命周期钩子
onMounted(() => {
  // 初始化选中的用户ID
  selectedUserIds.value = [...props.defaultSelectedIds]
})

// 方法 - 加载用户列表
const loadUserList = async () => {
  loading.value = true
  try {
    // TODO: 调用API获取用户列表
    // 模拟数据
    const mockUsers = [
      { id: '1', name: '张三', department: '技术部', avatar: '' },
      { id: '2', name: '李四', department: '产品部', avatar: '' },
      { id: '3', name: '王五', department: '运营部', avatar: '' },
      { id: '4', name: '赵六', department: '市场部', avatar: '' },
      { id: '5', name: '钱七', department: '财务部', avatar: '' },
      { id: '6', name: '孙八', department: '人事部', avatar: '' },
      { id: '7', name: '周九', department: '技术部', avatar: '' },
      { id: '8', name: '吴十', department: '产品部', avatar: '' }
    ]
    userList.value = mockUsers
  } catch (error) {
    ElMessage.error('加载用户列表失败')
    console.error('加载用户列表失败:', error)
  } finally {
    loading.value = false
  }
}

// 方法 - 根据ID获取用户信息
const getUserById = (userId) => {
  return userList.value.find(user => user.id === userId)
}

// 方法 - 搜索处理
const handleSearch = () => {
  // 搜索逻辑在computed属性中自动处理
}

// 方法 - 全选处理
const handleSelectAll = (checked) => {
  isSelectAll.value = checked
}

// 方法 - 用户选择切换
const handleUserToggle = (user) => {
  const index = selectedUserIds.value.indexOf(user.id)
  if (index > -1) {
    // 取消选择
    selectedUserIds.value.splice(index, 1)
  } else {
    // 选择用户
    if (selectedUserIds.value.length >= props.maxSelectCount) {
      ElMessage.warning(`最多只能选择 ${props.maxSelectCount} 人`)
      return
    }
    selectedUserIds.value.push(user.id)
  }
}

// 方法 - 移动到已选（中间按钮）
const handleMoveToSelected = () => {
  // 这里可以添加一些动画效果
  ElMessage.success('已添加到选择列表')
}

// 方法 - 清空所有选择
const handleClearAll = () => {
  selectedUserIds.value = []
  ElMessage.success('已清空选择')
}

// 方法 - 移除单个用户
const handleRemoveUser = (userId) => {
  const index = selectedUserIds.value.indexOf(userId)
  if (index > -1) {
    selectedUserIds.value.splice(index, 1)
  }
}

// 方法 - 确认选择
const handleConfirm = () => {
  try {
    // 获取选中的用户完整信息
    const selectedUsers = userList.value.filter(user => 
      selectedUserIds.value.includes(user.id)
    )
    
    emit('confirm', {
      userIds: [...selectedUserIds.value],
      users: selectedUsers
    })
    
    // 关闭弹窗
    visible.value = false
    
    ElMessage.success(`成功选择 ${selectedUsers.length} 人`)
  } catch (error) {
    ElMessage.error('选择失败，请重试')
    console.error('选择失败:', error)
  }
}

// 方法 - 取消选择
const handleCancel = () => {
  // 重置为初始状态
  selectedUserIds.value = [...props.defaultSelectedIds]
  searchKeyword.value = ''
  
  emit('cancel')
  
  // 关闭弹窗
  visible.value = false
}
</script>

<style scoped lang="less">
.role-selector-modal {
  :deep(.el-dialog__body) {
    padding: 0;
  }
}

.role-selector {
  display: flex;
  height: 500px;
  background: #f8f9fa;
  
  &__left-panel,
  &__right-panel {
    flex: 1;
    background: #fff;
    border-radius: 8px;
    display: flex;
    flex-direction: column;
    margin: 20px 10px;
    box-shadow: 0 1px 3px rgba(0, 0, 0, 0.1);
  }
  
  &__left-panel {
    margin-left: 20px;
  }
  
  &__right-panel {
    margin-right: 20px;
  }
  
  &__divider {
    display: flex;
    align-items: center;
    justify-content: center;
    width: 60px;
    
    .el-button {
      margin: 0;
    }
  }
  
  &__footer {
    display: flex;
    justify-content: flex-end;
    gap: 12px;
    padding: 20px;
    border-top: 1px solid #ebeef5;
    background: #fff;
  }
}

.panel-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 16px 20px;
  border-bottom: 1px solid #ebeef5;
  
  .panel-title {
    margin: 0;
    font-size: 16px;
    font-weight: 500;
    color: #303133;
  }
}

.search-section {
  padding: 16px 20px;
  border-bottom: 1px solid #ebeef5;
  
  .search-icon {
    color: #c0c4cc;
  }
}

.select-all-section {
  padding: 12px 20px;
  border-bottom: 1px solid #ebeef5;
  
  :deep(.el-checkbox) {
    .el-checkbox__label {
      font-size: 14px;
      color: #606266;
    }
  }
}

.limit-tip {
  padding: 12px 20px;
  font-size: 12px;
  color: #909399;
  background: #f5f7fa;
  border-bottom: 1px solid #ebeef5;
}

.user-list,
.selected-list {
  flex: 1;
  overflow-y: auto;
  padding: 8px 0;
}

.user-item,
.selected-item {
  display: flex;
  align-items: center;
  padding: 8px 20px;
  cursor: pointer;
  transition: background-color 0.2s;
  
  &:hover {
    background: #f5f7fa;
  }
  
  .user-avatar {
    margin: 0 12px;
    flex-shrink: 0;
  }
  
  .user-name {
    flex: 1;
    font-size: 14px;
    color: #303133;
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
  }
}

.user-item {
  &--selected {
    background: #ecf5ff;
    
    .user-name {
      color: #409eff;
    }
  }
  
  :deep(.el-checkbox) {
    margin-right: 0;
  }
}

.selected-item {
  cursor: default;
  
  &:hover {
    background: #f5f7fa;
  }
  
  .el-button {
    margin-left: 8px;
    opacity: 0;
    transition: opacity 0.2s;
  }
  
  &:hover .el-button {
    opacity: 1;
  }
}

/* 滚动条样式 */
.user-list,
.selected-list {
  &::-webkit-scrollbar {
    width: 6px;
  }
  
  &::-webkit-scrollbar-track {
    background: #f1f1f1;
    border-radius: 3px;
  }
  
  &::-webkit-scrollbar-thumb {
    background: #c1c1c1;
    border-radius: 3px;
    
    &:hover {
      background: #a8a8a8;
    }
  }
}

/* 响应式适配 */
@media (max-width: 768px) {
  .role-selector {
    flex-direction: column;
    height: auto;
    
    &__left-panel,
    &__right-panel {
      margin: 10px;
      height: 300px;
    }
    
    &__divider {
      width: auto;
      height: 40px;
      
      .el-button {
        transform: rotate(90deg);
      }
    }
  }
}
</style>