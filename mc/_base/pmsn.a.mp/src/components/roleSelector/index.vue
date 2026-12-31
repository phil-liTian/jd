<template>
  <el-dialog
    :visible.sync="dialogVisible"
    title="选择人员"
    :width="'1000px'"
    :close-on-click-modal="false"
    append-to-body
    custom-class="role-selector-dialog"
  >
    <div class="role-selector">
      <!-- 左面板 -->
      <div class="role-selector__left-panel">
        <div class="panel-header">
          <h3 class="panel-title">人员</h3>
        </div>
        <div class="search-section">
          <el-input
            v-model="searchKeyword"
            placeholder="输入昵称、账号搜索"
            clearable
            prefix-icon="el-icon-search"
            @input="handleSearch"
          />
        </div>
        <div class="select-all-section">
          <el-checkbox
            :value="isSelectAll"
            :indeterminate="isIndeterminate"
            @change="handleSelectAll"
          >全选</el-checkbox>
        </div>
        <div
          v-loading="loading"
          ref="userListRef"
          class="user-list"
          @scroll="handleScroll"
        >
          <div
            v-for="user in userList"
            :key="user.id"
            class="user-item"
            :class="{ 'user-item--selected': selectedUserIds.includes(user.id) }"
            @click="handleUserToggle(user)"
          >
            <el-checkbox
              :value="selectedUserIds.includes(user.id)"
              @change="handleUserToggle(user)"
              @click.native.stop
            />
            <el-avatar :size="32" :src="user.avatar" class="user-avatar">{{ (user.name || '?').charAt(0) }}</el-avatar>
            <span class="user-name">{{ user.name }}</span>
          </div>
          <EmptyArea v-if="!loading && userList.length === 0" />
          <div v-if="isLoadingMore" class="load-more-tip">加载中...</div>
          <div v-if="!hasMore && !loading && userList.length > 0" class="no-more-tip">没有更多数据了</div>
        </div>
      </div>
      <!-- 中间分割线 -->
      <div class="role-selector__divider">
        <el-button
          type="primary"
          icon="el-icon-d-arrow-right"
          circle
          size="mini"
          :disabled="selectedUserIds.length === 0"
        />
      </div>
      <!-- 右面板 -->
      <div class="role-selector__right-panel">
        <div class="panel-header">
          <h3 class="panel-title">已选：人员 {{ selectedUserIds.length }}</h3>
          <el-button
            type="text"
            size="small"
            :disabled="selectedUserIds.length === 0"
            @click="handleClearAll"
          >清空</el-button>
        </div>
        <div class="limit-tip">最多只能选择 {{ maxSelectCount }} 项</div>
        <div class="selected-list">
          <div
            v-for="userId in selectedUserIds"
            :key="userId"
            class="selected-item"
          >
            <el-avatar :size="32" :src="getUserById(userId) && getUserById(userId).avatar" class="user-avatar">
              {{ getUserById(userId) && (getUserById(userId).name || '?').charAt(0) }}
            </el-avatar>
            <span class="user-name">{{ getUserById(userId) && getUserById(userId).name }}</span>
            <el-button
              type="text"
              icon="el-icon-close"
              size="small"
              @click="handleRemoveUser(userId)"
            />
          </div>
        </div>
      </div>
    </div>
    <div slot="footer" class="role-selector__footer">
      <el-button @click="handleCancel">取消</el-button>
      <el-button type="primary" @click="handleConfirm">确定</el-button>
    </div>
  </el-dialog>
</template>

<script>
import { Message } from 'element-ui'
import { requestGetPageUser } from '@/api/organizationV2/account'

export default {
  name: 'RoleSelector',
  props: {
    show: { type: Boolean, default: false },
    defaultSelectedIds: { type: Array, default: () => [] },
    maxSelectCount: { type: Number, default: 100 },
    roleId: { type: String, default: '' },
  },
  data() {
    return {
      searchKeyword: '',
      userList: [],
      selectedUserIds: [],
      loading: false,
      isLoadingMore: false,
      hasMore: true,
      currentPage: 1,
      pageSize: 200,
      debounceTimer: null,
    }
  },
  computed: {
    dialogVisible: {
      get() { return this.show },
      set(val) { this.$emit('update:show', val) },
    },
    isSelectAll: {
      get() {
        return this.userList.length > 0 &&
          this.userList.every(u => this.selectedUserIds.includes(u.id))
      },
      set() { /* 在 handleSelectAll 中处理 */ },
    },
    isIndeterminate() {
      const selectedInFiltered = this.userList.filter(u => this.selectedUserIds.includes(u.id))
      return selectedInFiltered.length > 0 && selectedInFiltered.length < this.userList.length
    },
  },
  watch: {
    show(val) {
      if (val) {
        this.selectedUserIds = [...this.defaultSelectedIds]
        this.searchKeyword = ''
        this.loadUserList(false)
      }
    },
  },
  methods: {
    async loadUserList(isLoadMore) {
      if (isLoadMore) {
        this.isLoadingMore = true
      } else {
        this.loading = true
        this.currentPage = 1
        this.hasMore = true
      }
      try {
        const res = await requestGetPageUser({
          keyWord: this.searchKeyword,
          pageIndex: this.currentPage,
          pageSize: this.pageSize,
        })
        const data = (res && res.d && res.d.data?.data) || (res && res.d) || []
        const newUsers = (Array.isArray(data) ? data : []).map(u => ({
          id: u.id || u.userId,
          name: u.nickName || u.name || u.userName || '未知用户',
          avatar: u.avatar || u.avatarUrl || '',
          department: u.department || u.deptName || '',
        }))
        if (isLoadMore) {
          this.userList = [...this.userList, ...newUsers]
        } else {
          this.userList = newUsers
        }
        this.hasMore = newUsers.length === this.pageSize
      } catch (e) {
        this.hasMore = false
      } finally {
        this.loading = false
        this.isLoadingMore = false
      }
    },
    handleScroll(e) {
      const target = e.target
      const scrollBottom = target.scrollHeight - target.scrollTop - target.clientHeight
      if (scrollBottom < 50 && !this.loading && !this.isLoadingMore && this.hasMore) {
        this.currentPage++
        this.loadUserList(true)
      }
    },
    handleSearch() {
      if (this.debounceTimer) clearTimeout(this.debounceTimer)
      this.debounceTimer = setTimeout(() => {
        this.loadUserList(false)
      }, 300)
    },
    handleSelectAll(checked) {
      if (checked) {
        const newSelected = [...this.selectedUserIds]
        this.userList.forEach(u => {
          if (!newSelected.includes(u.id)) {
            if (newSelected.length >= this.maxSelectCount) return
            newSelected.push(u.id)
          }
        })
        if (newSelected.length >= this.maxSelectCount) {
          Message.warning(`最多只能选择 ${this.maxSelectCount} 人`)
        }
        this.selectedUserIds = newSelected
      } else {
        const ids = new Set(this.userList.map(u => u.id))
        this.selectedUserIds = this.selectedUserIds.filter(id => !ids.has(id))
      }
    },
    handleUserToggle(user) {
      const idx = this.selectedUserIds.indexOf(user.id)
      if (idx > -1) {
        this.selectedUserIds.splice(idx, 1)
      } else {
        if (this.selectedUserIds.length >= this.maxSelectCount) {
          Message.warning(`最多只能选择 ${this.maxSelectCount} 人`)
          return
        }
        this.selectedUserIds.push(user.id)
      }
    },
    getUserById(userId) {
      return this.userList.find(u => u.id === userId) || null
    },
    handleClearAll() {
      this.selectedUserIds = []
    },
    handleRemoveUser(userId) {
      const idx = this.selectedUserIds.indexOf(userId)
      if (idx > -1) this.selectedUserIds.splice(idx, 1)
    },
    handleConfirm() {
      const selectedUsers = this.userList.filter(u => this.selectedUserIds.includes(u.id))
      this.$emit('confirm', {
        userIds: [...this.selectedUserIds],
        users: selectedUsers,
      })
      this.dialogVisible = false
    },
    handleCancel() {
      this.selectedUserIds = [...this.defaultSelectedIds]
      this.searchKeyword = ''
      this.$emit('cancel')
      this.dialogVisible = false
    },
  },
}
</script>

<style scoped lang="scss">
.role-selector {
  display: flex;
  height: 500px;
  background: #f8f9fa;
  &__left-panel, &__right-panel {
    flex: 1;
    background: #fff;
    border-radius: 8px;
    display: flex;
    flex-direction: column;
    margin: 10px;
    box-shadow: 0 1px 3px rgba(0,0,0,0.1);
    overflow: hidden;
  }
  &__divider {
    display: flex;
    align-items: center;
    justify-content: center;
    width: 60px;
  }
  &__footer {
    display: flex;
    justify-content: flex-end;
    gap: 12px;
  }
}
.panel-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 12px 16px;
  border-bottom: 1px solid #ebeef5;
  .panel-title {
    margin: 0;
    font-size: 14px;
    font-weight: 500;
  }
}
.search-section {
  padding: 12px 16px;
  border-bottom: 1px solid #ebeef5;
}
.select-all-section {
  padding: 8px 16px;
  border-bottom: 1px solid #ebeef5;
}
.limit-tip {
  padding: 8px 16px;
  font-size: 12px;
  color: #909399;
  background: #f5f7fa;
  border-bottom: 1px solid #ebeef5;
}
.user-list, .selected-list {
  flex: 1;
  overflow-y: auto;
  padding: 4px 0;
}
.user-item, .selected-item {
  display: flex;
  align-items: center;
  padding: 8px 16px;
  cursor: pointer;
  &:hover { background: #f5f7fa; }
  .user-avatar { margin: 0 12px; flex-shrink: 0; }
  .user-name {
    flex: 1;
    font-size: 14px;
    color: #303133;
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
  }
}
.user-item--selected {
  background: #ecf5ff;
  .user-name { color: #409eff; }
}
.selected-item {
  cursor: default;
  &:hover .el-button { opacity: 1; }
  .el-button { opacity: 0; transition: opacity 0.2s; }
}
.no-more-tip, .load-more-tip {
  margin: 12px 0;
  text-align: center;
  color: #909399;
  font-size: 12px;
}
</style>
