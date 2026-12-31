<template>
  <div class="app-container org-manage">
    <el-row :gutter="24">
      <!-- 左侧：组织架构树 -->
      <el-col :span="5">
        <div class="grid-content bg-purple mg-t-10" :style="{ height: leftHeight + 'px' }">
          <div class="mg-tit-bar">
            <h1>组织架构</h1>
          </div>
          <el-select
            v-model="searchValue"
            filterable
            clearable
            remote
            reserve-keyword
            placeholder="请输入组织名称"
            :remote-method="remoteSearch"
            :loading="searchLoading"
            @change="handleSearchPick"
            @clear="handleSearchClear"
          >
            <el-option
              v-for="item in searchOptions"
              :key="item.id"
              :label="item.name"
              :value="item.id"
            />
          </el-select>
          <div class="el-treecon">
            <el-tree
              ref="orgTree"
              class="left-tree"
              :props="treeProps"
              :load="loadNode"
              lazy
              highlight-current
              node-key="id"
              :expand-on-click-node="false"
              @node-click="handleNodeClick"
            >
              <span
                slot-scope="{ node, data }"
                class="org-tree-node"
                @mouseenter="hoverNodeId = data.id"
                @mouseleave="hoverNodeId = null"
              >
                <span class="org-tree-label" :title="node.label">
                  <i class="org-tree-icon" :class="iconByType(data.orgType)" />
                  <span class="org-tree-name">{{ node.label }}</span>
                  <span v-if="data.childCount" class="node-childcount">
                    {{ data.childCount > 99 ? '99+' : data.childCount }}
                  </span>
                </span>
                <span
                  class="org-tree-actions"
                  :class="{ 'is-show': hoverNodeId === data.id }"
                  @click.stop
                >
                  <el-dropdown
                    v-if="data.orgType !== 4"
                    trigger="click"
                    placement="bottom-start"
                    @command="(cmd) => handleAdd(cmd, data)"
                  >
                    <span class="org-action-btn" title="新增"><i class="el-icon-plus" /></span>
                    <el-dropdown-menu slot="dropdown">
                      <el-dropdown-item command="subgroup">
                        <i class="el-icon-folder" /> 新增分组
                      </el-dropdown-item>
                    </el-dropdown-menu>
                  </el-dropdown>
                  <span
                    v-if="data.orgType === 2"
                    class="org-action-btn danger"
                    title="删除"
                    @click="handleDelete(data)"
                  ><i class="el-icon-delete" /></span>
                </span>
              </span>
            </el-tree>
          </div>
        </div>
      </el-col>

      <!-- 右侧：节点信息 + 成员表 -->
      <el-col :span="19" class="org-right-col">
        <div ref="rightCon" class="mg-box right-box" :style="{ minHeight: leftHeight + 'px' }">
          <div class="mg-tit-bar">
            <h1 class="org-node-title">
              {{ activeNode.name || '组织架构' }}
              <span v-if="codeLabel && activeNode.code" class="org-code-chip">{{ codeLabel }} {{ activeNode.code }}</span>
            </h1>
            <div class="org-node-actions">
              <el-button
                v-if="activeNode.orgType === 3"
                type="primary"
                size="small"
                @click="goProjectManage"
              >管理项目</el-button>
              <el-button
                v-if="activeNode.orgType === 2"
                size="small"
                @click="openEditDrawer"
              >编辑</el-button>
              <el-button
                v-if="activeNode.orgType !== 1 && activeNode.id"
                size="small"
                @click="openMoveModal"
              >移动组织架构</el-button>
            </div>
          </div>
          <div class="mg-con-box">
            <!-- 节点路径面包屑 -->
            <el-breadcrumb v-if="nodePath.length > 1" separator="/" class="org-node-breadcrumb">
              <el-breadcrumb-item v-for="(p, i) in nodePath" :key="i">{{ p }}</el-breadcrumb-item>
            </el-breadcrumb>
            <!-- 节点描述 -->
            <div v-if="activeNode.desc" class="org-node-desc" :title="activeNode.desc">
              描述：{{ activeNode.desc }}
            </div>
            <!-- 成员工具栏 -->
            <div class="org-member-bar">
              <span class="org-member-title">成员<em>（{{ member.total }}）</em></span>
              <el-button
                type="primary"
                plain
                size="small"
                icon="el-icon-plus"
                @click="handleAddMember"
              >添加成员</el-button>
            </div>
            <!-- 成员表 -->
            <div class="mg-result-box hasloading">
              <LoadingArea v-show="member.loading" />
              <transition name="fade">
                <el-table
                  v-if="member.pageData && member.pageData.length"
                  :data="member.pageData"
                  stripe
                >
                  <el-table-column prop="account" label="账号" min-width="120" />
                  <el-table-column prop="name" label="姓名" min-width="80" />
                  <el-table-column prop="nickname" label="昵称" min-width="80" />
                  <el-table-column prop="org" label="所属组织" min-width="140" />
                  <el-table-column prop="role" label="角色" min-width="80" />
                  <el-table-column label="状态" min-width="90">
                    <template slot-scope="{ row }">
                      <el-tag :type="statusTagType(row.status)" size="small">{{ row.status }}</el-tag>
                    </template>
                  </el-table-column>
                  <el-table-column label="三方状态" min-width="90">
                    <template slot-scope="{ row }">
                      <span :class="['org-status-text', statusTagType(row.thirdStatus)]">{{ row.thirdStatus }}</span>
                    </template>
                  </el-table-column>
                  <el-table-column label="操作" width="100">
                    <template slot-scope="{ row }">
                      <el-button type="text" class="danger-text" @click="handleRemoveMember(row)">移除成员</el-button>
                    </template>
                  </el-table-column>
                </el-table>
              </transition>
              <EmptyArea v-show="!member.loading && !member.pageData.length" />
            </div>
            <div class="mg-pagination-box">
              <pagination
                v-show="member.total > 0"
                :total="member.total"
                :page.sync="member.pageIndex"
                :limit.sync="member.pageSize"
                @pagination="paginationFunc"
              />
            </div>
          </div>
        </div>
      </el-col>
    </el-row>

    <!-- 移动组织架构弹窗 -->
    <MoveOrgModal
      :visible.sync="moveModalVisible"
      :node-data="activeNode"
      @moved="handleMoved"
    />

    <!-- 编辑节点抽屉 -->
    <EditOrgDrawer
      :visible.sync="editDrawerVisible"
      :node-data="activeNode"
      @saved="handleSaved"
    />
  </div>
</template>

<script>
import { Message } from 'element-ui'
import Pagination from '@/components/Pagination'
import MoveOrgModal from './components/MoveOrgModal'
import EditOrgDrawer from './components/EditOrgDrawer'
import config from '@/utils/config'
import {
  getOrgTreeRoot,
  getOrgTreeChildren,
  insertProject,
  deleteProject,
  getByKeyword,
} from '@/api/organization/organization'

// TODO: 后端成员管理接口就绪后替换 mock 数据
const mockMembers = [
  { id: 1, account: 'zhangsan', name: '张三', nickname: '三哥', org: '香港测试项目1', role: '管理员', status: '正常', thirdStatus: '正常' },
  { id: 2, account: 'lisi', name: '李四', nickname: '四哥', org: '香港测试项目1', role: '运营', status: '待激活', thirdStatus: '离职' },
  { id: 3, account: 'wangwu', name: '王五', nickname: '老王', org: '香港测试项目1', role: '成员', status: '正常', thirdStatus: '已删除' },
]

export default {
  name: 'OrganizationList',
  components: { Pagination, MoveOrgModal, EditOrgDrawer },
  data() {
    return {
      treeProps: { label: 'name', isLeaf: 'leaf' },
      activeNode: {},
      hoverNodeId: null,
      // 搜索
      searchValue: '',
      searchOptions: [],
      searchLoading: false,
      // 弹窗/抽屉
      moveModalVisible: false,
      editDrawerVisible: false,
      // 成员表（mock）
      member: {
        pageIndex: 1,
        pageSize: 10,
        total: mockMembers.length,
        pageData: [],
        loading: false,
      },
      leftHeight: 0,
    }
  },
  computed: {
    codeLabel() {
      switch (this.activeNode.orgType) {
        case 1: return '集团编码'
        case 3: return '项目编码'
        case 4: return '商户编码'
        default: return ''
      }
    },
    // 当前节点在树中的完整路径（面包屑），仅一级时无附加信息不显示
    nodePath() {
      const tree = this.$refs.orgTree
      if (!tree || !this.activeNode.id || !this.activeNode.name) return []
      const treeNode = tree.getNode(this.activeNode.id)
      if (!treeNode) return []
      const parts = []
      let cur = treeNode
      while (cur && cur.level > 0) {
        parts.unshift(cur.data.name)
        cur = cur.parent
      }
      return parts
    },
  },
  mounted() {
    this.calcHeight()
    window.addEventListener('resize', this.calcHeight)
    this.loadMembers()
  },
  beforeDestroy() {
    window.removeEventListener('resize', this.calcHeight)
  },
  methods: {
    calcHeight() {
      this.leftHeight = Math.max(window.innerHeight - 120, 480)
    },
    // 右侧内容超出时同步撑高左侧树面板，保持两块面板底边对齐
    syncPanels() {
      const rightCon = this.$refs.rightCon
      if (rightCon && rightCon.offsetHeight > this.leftHeight) {
        this.leftHeight = rightCon.offsetHeight
      }
    },
    iconByType(type) {
      switch (type) {
        case 1: return 'el-icon-s-cooperation'
        case 2: return 'el-icon-folder'
        case 3: return 'el-icon-s-shop'
        case 4: return 'el-icon-s-goods'
        default: return 'el-icon-folder'
      }
    },
    statusTagType(status) {
      const map = { '正常': 'success', '待激活': 'warning', '已删除': 'danger', '离职': 'danger' }
      return map[status] || 'info'
    },
    // ==================== 树懒加载 ====================
    async loadNode(node, resolve) {
      try {
        if (node.level === 0) {
          const res = await getOrgTreeRoot()
          const list = (res.d && res.d.data) || res.d || []
          resolve(list)
          // 默认选中首个集团
          if (list.length && !this.activeNode.id) {
            this.$nextTick(() => {
              this.$refs.orgTree.setCurrentKey(list[0].id)
              this.activeNode = list[0]
              this.loadMembers()
            })
          }
        } else {
          // 后端按节点类型完成局部同步后返回子节点
          const res = await getOrgTreeChildren(node.data.id)
          resolve((res.d && res.d.data) || res.d || [])
        }
      } catch (e) {
        resolve([])
      }
    },
    handleNodeClick(data) {
      this.activeNode = data
      this.member.pageIndex = 1
      this.loadMembers()
    },

    // ==================== 新增分组 / 删除 ====================
    handleAdd(cmd, data) {
      if (cmd === 'subgroup') {
        this.addSubgroup(data)
      }
    },
    addSubgroup(parentNode) {
      this.$prompt('请输入分组名称', '新增分组', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        inputPattern: /.+/,
        inputErrorMessage: '名称不能为空',
      }).then(async ({ value }) => {
        // groupId 取集团节点 code（orgType=1 即自身，否则沿树向上取根）
        const groupId = this.getRootGroupId(parentNode)
        const requestForm = {
          groupId,
          type: 2,
          name: value,
          parentId: parentNode.id,
        }
        const res = await insertProject(requestForm)
        if (res.m === 1) {
          Message({ message: '新增成功', type: 'success', duration: 2000 })
          this.reloadNode(parentNode.id)
        }
      }).catch(() => {})
    },
    // 沿已加载树向上找到集团(orgType=1)节点，取其 code 作为 groupId
    getRootGroupId(node) {
      if (!node) return null
      if (node.orgType === 1) return node.code
      const tree = this.$refs.orgTree
      if (!tree) return node.code
      const treenode = tree.getNode(node.id)
      let cur = treenode && treenode.parent
      while (cur && cur.level > 0) {
        if (cur.data && cur.data.orgType === 1) return cur.data.code
        cur = cur.parent
      }
      return node.code
    },
    handleDelete(data) {
      this.$confirm('确定删除该分组吗?', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      }).then(async () => {
        const res = await deleteProject(data.id)
        if (res.m === 1) {
          Message({ message: '删除成功', type: 'success', duration: 2000 })
          this.reloadNode(data.parentId)
        }
      }).catch(() => {
        this.$message({ type: 'info', message: '已取消删除' })
      })
    },
    // 重新加载某个节点下的子节点
    reloadNode(nodeId) {
      const tree = this.$refs.orgTree
      if (!tree) return
      if (!nodeId) {
        // 刷新根
        tree.store.root.loaded = false
        tree.store.root.expand()
        return
      }
      const treenode = tree.getNode(nodeId)
      if (treenode) {
        treenode.loaded = false
        treenode.expand()
      }
    },

    // ==================== 搜索 ====================
    remoteSearch(query) {
      if (query === '') {
        this.searchOptions = []
        return
      }
      this.searchLoading = true
      getByKeyword({ keyword: query }).then((res) => {
        this.searchLoading = false
        const list = (res.d && res.d.data) || res.d || []
        this.searchOptions = list
      }).catch(() => {
        this.searchLoading = false
      })
    },
    handleSearchPick(id) {
      if (!id) return
      // 搜索结果 DTO 无 parentId 链，无法展开全路径，退化为展示其信息
      const item = this.searchOptions.find((x) => x.id === id)
      if (item) {
        this.activeNode = item
        this.member.pageIndex = 1
        this.loadMembers()
      }
    },
    handleSearchClear() {
      this.searchOptions = []
    },

    // ==================== 右侧操作按钮 ====================
    goProjectManage() {
      // 与 malllist.vue 的 manage() 保持一致：用 window.open 打开项目首页，带 mallID
      window.open(`${config.mpBase}/a/home/mall/index?mallID=${this.activeNode.code}`)
    },
    openEditDrawer() {
      this.editDrawerVisible = true
    },
    openMoveModal() {
      this.moveModalVisible = true
    },
    handleSaved(updated) {
      // 编辑成功：更新当前节点信息并刷新树节点
      Object.assign(this.activeNode, updated)
      const tree = this.$refs.orgTree
      if (tree && updated.id) {
        const treenode = tree.getNode(updated.id)
        if (treenode) {
          treenode.data.name = updated.name
          treenode.data.desc = updated.desc
          treenode.data.sortNum = updated.sortNum
        }
      }
    },
    handleMoved() {
      // 移动成功：刷新源父节点和目标节点
      const srcParentId = this.activeNode.parentId
      this.reloadNode(srcParentId)
      this.activeNode = {}
      this.member.pageData = []
    },

    // ==================== 成员表（mock） ====================
    loadMembers() {
      // TODO: 后端成员接口就绪后改为真实请求，当前用 mock 分页
      if (!this.activeNode.id) {
        this.member.pageData = []
        this.member.total = 0
        return
      }
      this.member.loading = true
      setTimeout(() => {
        const all = mockMembers
        const start = (this.member.pageIndex - 1) * this.member.pageSize
        const end = start + this.member.pageSize
        this.member.pageData = all.slice(start, end)
        this.member.total = all.length
        this.member.loading = false
        this.$nextTick(() => this.syncPanels())
      }, 200)
    },
    paginationFunc(e) {
      this.member.pageIndex = e.page
      this.member.pageSize = e.limit
      this.loadMembers()
    },
    handleAddMember() {
      this.$message({ type: 'info', message: '成员管理接口待后端提供' })
    },
    handleRemoveMember(row) {
      this.$confirm(`确定移除成员「${row.name}」吗?`, '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      }).then(() => {
        // TODO: 后端成员接口就绪后调用真实移除接口
        this.$message({ type: 'success', message: '移除成功（mock）' })
      }).catch(() => {})
    },
  },
}
</script>

<style lang="scss" scoped>
.org-manage {
  .el-row {
    margin: 0 !important;
  }
  .org-right-col {
    padding-left: 0 !important;
  }

  // ==================== 左侧树面板 ====================
  .grid-content {
    background: #fff;
    border: 1px solid #e4e7ed;
    border-radius: 4px;
    overflow: hidden;
    display: flex;
    flex-direction: column;
    .el-select {
      display: block;
      width: auto;
      margin: 10px;
    }
  }
  .el-treecon {
    flex: 1;
    overflow: auto;
    padding: 8px 10px 12px;
  }
  .left-tree {
    ::v-deep .el-tree-node__content {
      height: 34px;
      border-radius: 4px;
    }
    ::v-deep .el-tree-node.is-current > .el-tree-node__content {
      background-color: #ecf5ff;
      .org-tree-name {
        color: #409eff;
      }
    }
  }
  .org-tree-node {
    flex: 1;
    display: flex;
    align-items: center;
    padding-right: 4px;
    overflow: hidden;
  }
  .org-tree-label {
    display: flex;
    align-items: center;
    flex: 1;
    min-width: 0;
    overflow: hidden;
    white-space: nowrap;
    text-overflow: ellipsis;
    .org-tree-icon {
      margin-right: 6px;
      font-size: 15px;
      color: #c0c4cc;
      flex-shrink: 0;
    }
    .org-tree-name {
      overflow: hidden;
      text-overflow: ellipsis;
      color: #606266;
    }
  }
  .node-childcount {
    font-size: 11px;
    color: #909399;
    background: #f0f2f5;
    border-radius: 8px;
    min-width: 18px;
    height: 16px;
    line-height: 16px;
    display: inline-block;
    text-align: center;
    padding: 0 5px;
    margin-left: 6px;
    flex-shrink: 0;
  }
  // 操作按钮固定占位，hover 只切换透明度，避免文字宽度跳动
  .org-tree-actions {
    flex-shrink: 0;
    width: 48px;
    display: flex;
    align-items: center;
    justify-content: flex-end;
    opacity: 0;
    pointer-events: none;
    &.is-show {
      opacity: 1;
      pointer-events: auto;
    }
    .org-action-btn {
      display: inline-flex;
      align-items: center;
      justify-content: center;
      width: 20px;
      height: 20px;
      border-radius: 4px;
      font-size: 13px;
      color: #909399;
      cursor: pointer;
      & + .org-action-btn {
        margin-left: 4px;
      }
      &:hover {
        color: #409eff;
        background: #ecf5ff;
      }
      &.danger:hover {
        color: #f56c6c;
        background: #fef0f0;
      }
    }
  }

  // ==================== 右侧面板 ====================
  .right-box {
    overflow: hidden;
    border: 1px solid #e4e7ed;
    border-radius: 4px;
    display: flex;
    flex-direction: column;
  }
  .mg-con-box {
    flex: 1;
    display: flex;
    flex-direction: column;
  }
  .org-node-actions {
    align-self: center;
  }
  .org-node-title {
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
  }
  .org-code-chip {
    display: inline-block;
    font-size: 12px;
    font-weight: 400;
    color: #909399;
    background: #f0f2f5;
    border-radius: 3px;
    padding: 1px 8px;
    margin-left: 10px;
    vertical-align: 2px;
  }
  .org-node-breadcrumb {
    margin: 14px 20px 0;
    font-size: 13px;
    line-height: 20px;
    ::v-deep .el-breadcrumb__inner {
      font-weight: 400;
    }
    ::v-deep .el-breadcrumb__item:not(:last-child) .el-breadcrumb__inner {
      color: #909399;
    }
    ::v-deep .el-breadcrumb__item:last-child .el-breadcrumb__inner {
      color: #606266;
    }
    ::v-deep .el-breadcrumb__separator {
      color: #c0c4cc;
    }
  }
  .org-node-desc {
    font-size: 13px;
    color: #909399;
    line-height: 20px;
    margin: 14px 20px 0;
    white-space: nowrap;
    overflow: hidden;
    text-overflow: ellipsis;
  }
  .org-node-breadcrumb + .org-node-desc {
    margin-top: 8px;
  }
  .org-member-bar {
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin: 14px 20px 12px;
    .org-member-title {
      font-size: 14px;
      font-weight: 500;
      color: #303133;
      em {
        font-style: normal;
        font-weight: 400;
        color: #909399;
        margin-left: 2px;
      }
    }
  }
  // 成员表区域自动撑满，分页推到底部
  .mg-result-box.hasloading {
    flex: 1;
    overflow: auto;
  }
  .org-status-text {
    color: #909399;
    &.success {
      color: #67c23a;
    }
    &.warning {
      color: #e6a23c;
    }
    &.danger {
      color: #f56c6c;
    }
  }
  .danger-text {
    color: #f56c6c;
  }
}
</style>
