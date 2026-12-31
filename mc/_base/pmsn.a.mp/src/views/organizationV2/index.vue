<template>
  <div class="organization-v2-container">
    <!-- 左侧组织结构树 -->
    <div class="organization-tree">
      <h2 class="tree-title">组织架构</h2>
      <div class="search-box">
        <el-input
          v-model="searchValue"
          size="large"
          placeholder="请输入组织名称"
          prefix-icon="el-icon-search"
          clearable
        />
        <el-button
          v-if="!organizationData.length"
          size="large"
          icon="el-icon-plus"
          @click="handleAddRootGroup"
        />
      </div>
      <div class="tree-content">
        <el-tree
          ref="treeRef"
          :data="organizationData"
          lazy
          :load="load"
          node-key="id"
          :props="defaultProps"
          :expand-on-click-node="false"
          highlight-current
          @node-click="handleNodeClick"
        >
          <span slot-scope="{ node, data }" class="tree-node">
            <span class="node-content">
              <span :class="['node-name', `level-${data.level || 1}`]">{{ node.label }}</span>
            </span>
            <span v-if="checkPermission('OrganizationEdit')" class="node-actions">
              <el-dropdown
                v-if="data.level < 3"
                trigger="click"
                placement="bottom-start"
                @command="cmd => handleAddCommand(cmd, node, data)"
              >
                <span class="comm-icon" @click.stop>
                  <i class="el-icon-plus" />
                </span>
                <el-dropdown-menu slot="dropdown">
                  <el-dropdown-item command="project">项目</el-dropdown-item>
                  <el-dropdown-item command="group">分组</el-dropdown-item>
                </el-dropdown-menu>
              </el-dropdown>
              <el-dropdown
                trigger="click"
                placement="bottom-start"
                @command="cmd => handleOpCommand(cmd, data, node)"
              >
                <span class="comm-icon" @click.stop>
                  <i class="el-icon-more" />
                </span>
                <el-dropdown-menu slot="dropdown">
                  <el-dropdown-item command="delete">删除</el-dropdown-item>
                </el-dropdown-menu>
              </el-dropdown>
            </span>
          </span>
        </el-tree>
        <div class="tree-footer">
          <span>{{ organizationCount.groupCount }}个集团, {{ organizationCount.projectCount }}个项目</span>
        </div>
      </div>
    </div>

    <!-- 右侧详情与成员 -->
    <div v-if="currentOrganization" :key="currentOrganization.id" class="organization-detail">
      <div class="detail-header">
        <h2 class="org-name">{{ currentOrganization.name }}</h2>
        <el-button v-if="checkPermission('OrganizationEdit')" plain @click="handleEditOrganization">编辑</el-button>
      </div>
      <div class="org-info">
        <p><span class="info-label">{{ orgCodeLabel }}：</span>{{ currentOrganization.orgCode || currentOrganization.identifier || '-' }}</p>
        <p><span class="info-label">描述：</span>{{ currentOrganization.desc || '-' }}</p>
      </div>
      <div class="member-section">
        <div class="member-toolbar">
          <el-button v-if="checkPermission('OrganizationEdit')" type="primary" plain @click="showRoleSelect = true">添加成员</el-button>
        </div>
        <LoadingArea v-show="memberTable.listLoading" />
        <el-table v-if="memberTable.pageData.length" :data="memberTable.pageData" stripe border>
          <el-table-column
            v-for="col in memberTableColumns.filter(c => c.prop !== 'action')"
            :key="col.prop"
            :prop="col.prop"
            :label="col.label"
            :width="col.width"
            :min-width="col.minWidth"
            :align="col.align || 'left'"
            :formatter="col.formatter ? (row, col2, val) => col.formatter(row) : undefined"
          />
          <el-table-column label="操作" width="120" align="center" fixed="right">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" style="color: #ff4d4f" @click="handleRemoveMember(row)">移除成员</el-button>
            </template>
          </el-table-column>
        </el-table>
        <EmptyArea v-show="!memberTable.listLoading && !memberTable.pageData.length" />
        <div class="pagination-box">
          <Pagination
            v-show="memberTable.total > 0"
            :total="memberTable.total"
            :page.sync="memberTable.pageIndex"
            :limit.sync="memberTable.pageSize"
            @pagination="getBindUsers"
          />
        </div>
      </div>
    </div>
    <div v-else class="organization-detail empty-detail">
      <EmptyArea />
    </div>

    <organization-form
      :visible.sync="showForm"
      :is-edit="isEditMode"
      :type="formType"
      :initial-data="currentOrganization || {}"
      :parent-id="currentOrganizationId"
      @submit="loadData"
    />
    <role-selector
      :show.sync="showRoleSelect"
      @confirm="handleConfirmBindUsers"
    />
  </div>
</template>

<script>
import { Message, MessageBox } from 'element-ui'
import {
  OrganizationType,
  requestGetOrganizationList,
  requestGetOrganizationListByParentId,
  requestPostOrganizationGetCount,
  requestPostOrganizationDelete,
  requestPostOrganizationGetBindUsers,
  requestPostOrganizationBindUsers,
  requestPostOrganizationRemoveUserFromOrganization,
} from '@/api/organizationV2/organization'
import { memberTableColumns } from './data.config'
import OrganizationForm from './components/organization-form.vue'
import RoleSelector from '@/components/roleSelector/index.vue'
import Pagination from '@/components/Pagination/index.vue'

export default {
  name: 'OrganizationV2Index',
  components: { OrganizationForm, RoleSelector, Pagination },
  data() {
    return {
      searchValue: '',
      organizationData: [],
      defaultProps: { children: 'children', label: 'label', isLeaf: 'isLeaf' },
      currentOrganization: null,
      currentOrganizationId: 0,
      currentNode: null,
      organizationCount: { groupCount: 0, projectCount: 0 },
      showForm: false,
      isEditMode: false,
      formType: OrganizationType.GROUP,
      showRoleSelect: false,
      memberTableColumns,
      memberTable: {
        pageIndex: 1,
        pageSize: 20,
        total: 0,
        pageData: [],
        listLoading: false,
      },
      debounceTimer: null,
    }
  },
  computed: {
    orgCodeLabel() {
      const t = this.currentOrganization && this.currentOrganization.type
      switch (t) {
        case OrganizationType.GROUP: return '集团编码'
        case OrganizationType.PROJECT_GROUP: return '项目组编码'
        case OrganizationType.PROJECT: return '项目编码'
        case OrganizationType.MERCHANT: return '商户编码'
        default: return '组织编码'
      }
    },
  },
  watch: {
    searchValue(val) {
      if (this.debounceTimer) clearTimeout(this.debounceTimer)
      this.debounceTimer = setTimeout(() => {
        this.loadOrganizationData(val)
      }, 500)
    },
  },
  created() {
    this.loadOrganizationData()
    this.loadOrganizationCount()
  },
  methods: {
    getOrganizationLevel(type) {
      switch (type) {
        case OrganizationType.GROUP: return 1
        case OrganizationType.PROJECT_GROUP: return 2
        case OrganizationType.PROJECT: return 3
        case OrganizationType.MERCHANT: return 4
        default: return 1
      }
    },
    transformOrganizationData(list) {
      const map = new Map()
      const result = []
      ;(list || []).forEach(o => {
        map.set(o.id, {
          id: o.id,
          label: o.name,
          level: this.getOrganizationLevel(o.type),
          isLeaf: !o.hasChild,
          ...o,
        })
      })
      ;(list || []).forEach(o => {
        const node = map.get(o.id)
        if (o.parentId && map.has(o.parentId)) {
          const parent = map.get(o.parentId)
          if (!parent.children) parent.children = []
          parent.children.push(node)
        } else {
          result.push(node)
        }
      })
      return result
    },
    async loadOrganizationData(keyword = '') {
      try {
        const res = await requestGetOrganizationList(keyword)
        this.organizationData = this.transformOrganizationData(res.d.data || [])
      } catch (e) {
        // 拦截器已弹错
      }
    },
    async loadOrganizationCount() {
      try {
        const res = await requestPostOrganizationGetCount()
        this.organizationCount = {
          groupCount: (res.d && res.d.organizationCount) || 0,
          projectCount: (res.d && res.d.projectCount) || 0,
        }
      } catch (e) {
        this.organizationCount = { groupCount: 0, projectCount: 0 }
      }
    },
    async load(node, resolve) {
      if (!node.data || !node.data.id) {
        resolve([])
        return
      }
      try {
        const res = await requestGetOrganizationListByParentId(node.data.id)
        const children = (res.d?.data || []).map(item => ({
          id: item.id,
          label: item.name,
          level: this.getOrganizationLevel(item.type),
          isLeaf: !item.hasChild,
          ...item,
        }))
        resolve(children)
      } catch (e) {
        resolve([])
      }
    },
    handleNodeClick(data, node) {
      this.currentOrganization = data
      this.currentOrganizationId = data.id
      this.memberTable.pageIndex = 1
      this.getBindUsers()
      if (data.hasChild && !node.expanded) {
        node.expand()
      }
    },
    handleAddRootGroup() {
      this.isEditMode = false
      this.currentNode = null
      this.currentOrganization = null
      this.formType = OrganizationType.GROUP
      this.showForm = true
    },
    handleAddCommand(cmd, node, data) {
      this.isEditMode = false
      this.currentNode = node
      this.formType = cmd === 'project' ? OrganizationType.PROJECT : OrganizationType.PROJECT_GROUP
      this.showForm = true
    },
    handleOpCommand(cmd, data, node) {
      if (cmd === 'delete') this.handleDelete(data.id, node)
    },
    handleEditOrganization() {
      this.isEditMode = true
      this.formType = this.currentOrganization.type
      this.showForm = true
    },
    async handleDelete(id, node) {
      try {
        await MessageBox.confirm('确定删除该组织节点吗？', '删除确认', {
          confirmButtonText: '确定',
          cancelButtonText: '取消',
          type: 'warning',
        })
      } catch (e) {
        return
      }
      try {
        await requestPostOrganizationDelete(id)
        Message.success('删除成功')
        this.currentNode = node
        this.loadData()
      } catch (e) {
        // 拦截器已弹错
      }
    },
    async loadData() {
      const node = this.currentNode
      const parentNode = node && node.parent
      if (parentNode && parentNode.level > 0) {
        parentNode.loaded = false
        this.load(parentNode, newChildren => {
          this.$refs.treeRef.updateKeyChildren(parentNode.data.id, newChildren)
        })
      } else {
        await this.loadOrganizationData(this.searchValue)
      }
      this.loadOrganizationCount()
    },
    async getBindUsers() {
      if (!this.currentOrganizationId) return
      this.memberTable.listLoading = true
      try {
        const res = await requestPostOrganizationGetBindUsers({
          id: this.currentOrganizationId,
          pageIndex: this.memberTable.pageIndex,
          pageSize: this.memberTable.pageSize,
        })
        const d = res.d || {}
        this.memberTable.pageData = d.data || d.list || []
        this.memberTable.total = d.total || d.totalCount || 0
      } catch (e) {
        this.memberTable.pageData = []
        this.memberTable.total = 0
      } finally {
        this.memberTable.listLoading = false
      }
    },
    async handleConfirmBindUsers({ userIds }) {
      if (!userIds || !userIds.length) {
        Message.warning('请选择要绑定的用户')
        return
      }
      try {
        await requestPostOrganizationBindUsers({
          organizationId: this.currentOrganization.id,
          userIds,
        })
        Message.success('绑定成功')
        this.showRoleSelect = false
        this.memberTable.pageIndex = 1
        this.getBindUsers()
      } catch (e) {
        // 拦截器已弹错
      }
    },
    async handleRemoveMember(row) {
      try {
        await MessageBox.confirm(`确定要移除成员 "${row.nickName}" 吗？`, '移除确认', {
          confirmButtonText: '确定',
          cancelButtonText: '取消',
          type: 'warning',
        })
      } catch (e) {
        return
      }
      try {
        await requestPostOrganizationRemoveUserFromOrganization({
          organizationId: this.currentOrganizationId,
          userId: row.userId,
        })
        Message.success('成员移除成功')
        this.getBindUsers()
      } catch (e) {
        // 拦截器已弹错
      }
    },
  },
}
</script>

<style lang="scss" scoped>
.organization-v2-container {
  display: flex;
  height: 100vh;
  width: 100%;
  overflow: hidden;
  background-color: #fff;
  margin-left: 12px;
  margin-top: 12px;
  margin-bottom: 12px;
}
.organization-tree {
  width: 292px;
  border-right: 10px solid #f7f8f9;
  padding: 10px;
  display: flex;
  flex-direction: column;
  .tree-title {
    font-size: 16px;
    font-weight: 500;
    margin-bottom: 16px;
    color: #1f2d3d;
  }
  .search-box {
    display: flex;
    gap: 8px;
    margin-bottom: 20px;
    .el-input { flex: 1; }
  }
  .tree-content {
    position: relative;
    flex: 1;
    overflow-y: auto;
    .el-tree-node__content { height: 40px; }
    .tree-node {
      display: flex;
      align-items: center;
      justify-content: space-between;
      padding: 8px 0;
      cursor: pointer;
      width: 100%;
      padding-right: 12px;
      .node-name {
        display: inline-flex;
        align-items: center;
        height: 40px;
        line-height: 40px;
        padding-left: 4px;
        &.level-1::before {
          content: '';
          display: inline-block;
          width: 16px;
          height: 16px;
          background: url('https://i1.mallcoo.cn/sp_mall/8c62rb83-67a2-490a-87a0-f759a096a673.png') no-repeat center;
          background-size: contain;
          margin-right: 8px;
        }
        &.level-2::before {
          content: '';
          display: inline-block;
          width: 16px;
          height: 16px;
          background: url('https://i1.mallcoo.cn/sp_mall/8f62r769-ab59-40be-8612-b06e6cfb917c.png') no-repeat center;
          background-size: contain;
          margin-right: 8px;
          filter: hue-rotate(180deg);
        }
        &.level-3::before {
          content: '';
          display: inline-block;
          width: 16px;
          height: 16px;
          background: url('https://i1.mallcoo.cn/sp_mall/8e60r669-39c4-41b0-a2e3-c58a5579f021.png') no-repeat center;
          background-size: contain;
          margin-right: 8px;
          filter: hue-rotate(90deg);
        }
      }
      .node-actions {
        display: flex;
        opacity: 0;
        transition: opacity 0.2s;
        .comm-icon {
          display: flex;
          align-items: center;
          justify-content: center;
          width: 24px;
          height: 24px;
          background-color: #e8eaed;
          border-radius: 4px;
          margin-left: 4px;
          color: #606266;
          &:hover { background-color: #d3d6d9; }
        }
      }
      &:hover .node-actions { opacity: 1; }
    }
    .tree-footer {
      position: absolute;
      bottom: 0;
      left: 50%;
      transform: translateX(-50%);
      margin-top: 16px;
      font-size: 12px;
      color: #8392a5;
    }
  }
}
.organization-detail {
  flex: 1;
  padding: 24px;
  overflow-y: auto;
  &.empty-detail {
    display: flex;
    align-items: center;
    justify-content: center;
  }
  .detail-header {
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin-bottom: 20px;
    .org-name { font-size: 20px; font-weight: 500; color: #1f2d3d; }
  }
  .org-info {
    display: flex;
    background: #f7f8fa;
    padding: 16px;
    border-radius: 4px;
    margin-bottom: 24px;
    flex-wrap: wrap;
    p {
      margin: 8px 0;
      line-height: 1.5;
      width: 50%;
      .info-label { color: #8392a5; display: inline-block; }
    }
  }
  .member-toolbar {
    margin-bottom: 12px;
  }
  .pagination-box {
    margin-top: 12px;
    text-align: right;
  }
}
</style>
