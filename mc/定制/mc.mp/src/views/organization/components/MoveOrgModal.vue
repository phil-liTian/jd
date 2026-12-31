<template>
  <el-dialog
    title="移动组织架构"
    :visible.sync="dialogVisible"
    width="480px"
    :close-on-click-modal="false"
    append-to-body
    @closed="handleClosed"
  >
    <div class="move-tip">将「<b>{{ nodeData && nodeData.name }}</b>」移动到：</div>
    <div class="move-tree-wrap">
      <el-tree
        ref="moveTree"
        :props="treeProps"
        :load="loadNode"
        lazy
        highlight-current
        node-key="id"
        :expand-on-click-node="false"
        :render-content="renderTreeNode"
        @node-click="handleNodeClick"
      />
    </div>
    <div v-if="selectedNode" class="move-target">目标：{{ selectedNode.name }}</div>
    <span slot="footer" class="dialog-footer">
      <el-button @click="dialogVisible = false">取 消</el-button>
      <el-button type="primary" :loading="submitting" @click="confirmMove">确 定</el-button>
    </span>
  </el-dialog>
</template>

<script>
import { Message } from 'element-ui'
import { getOrgTreeRoot, getOrgTreeChildren, moveOrgNode } from '@/api/organization/organization'

// 节点类型：1集团 2分组 3项目 4商户
// 允许的目标父节点类型：分组(2)→集团(1)；项目(3)→集团(1)/分组(2)；商户(4)→项目(3)
function canMoveTo(srcType, targetType) {
  if (!srcType || !targetType) return false
  if (srcType === 2) return targetType === 1
  if (srcType === 3) return targetType === 1 || targetType === 2
  if (srcType === 4) return targetType === 3
  return false
}

export default {
  name: 'MoveOrgModal',
  props: {
    visible: { type: Boolean, default: false },
    nodeData: { type: Object, default: () => ({}) },
  },
  data() {
    return {
      treeProps: { label: 'name', isLeaf: 'leaf' },
      selectedNode: null,
      submitting: false,
    }
  },
  computed: {
    dialogVisible: {
      get() { return this.visible },
      set(val) { this.$emit('update:visible', val) },
    },
  },
  watch: {
    visible(val) {
      if (val) {
        this.selectedNode = null
        this.$nextTick(() => {
          // 刷新树
          if (this.$refs.moveTree) {
            this.$refs.moveTree.store.root.loaded = false
            this.$refs.moveTree.store.root.expand()
          }
        })
      }
    },
  },
  methods: {
    async loadNode(node, resolve) {
      try {
        if (node.level === 0) {
          const res = await getOrgTreeRoot()
          resolve((res.d && res.d.data) || res.d || [])
        } else {
          const res = await getOrgTreeChildren(node.data.id)
          resolve((res.d && res.d.data) || res.d || [])
        }
      } catch (e) {
        resolve([])
      }
    },
    // 不可作为目标的节点置灰
    renderTreeNode(h, { node, data }) {
      const srcType = this.nodeData && this.nodeData.orgType
      const allowed = canMoveTo(srcType, data.orgType)
      // 不能移动到自己或自己的原父节点之外的非法目标
      const isSelf = this.nodeData && data.id === this.nodeData.id
      const cls = (allowed && !isSelf) ? 'move-node-label' : 'move-node-label disabled'
      return h('span', { class: cls }, [
        data.orgType === 4 ? null : h('svg-icon', {
          attrs: { 'icon-class': this.iconByType(data.orgType) },
          style: { marginRight: '6px', fontSize: '14px', color: '#909399' },
        }),
        node.label,
      ])
    },
    iconByType(type) {
      switch (type) {
        case 1: return 'tree'
        case 2: return 'nested'
        case 3: return 'project'
        case 4: return 'shopping'
        default: return 'nested'
      }
    },
    handleNodeClick(data) {
      const srcType = this.nodeData && this.nodeData.orgType
      const isSelf = this.nodeData && data.id === this.nodeData.id
      if (isSelf || !canMoveTo(srcType, data.orgType)) {
        this.$message.warning('该节点不能作为移动目标')
        return
      }
      this.selectedNode = data
    },
    async confirmMove() {
      if (!this.selectedNode) {
        Message({ message: '请选择目标节点', type: 'warning', duration: 2000 })
        return
      }
      this.submitting = true
      try {
        const res = await moveOrgNode({
          id: this.nodeData.id,
          targetId: this.selectedNode.id,
        })
        if (res.m === 1) {
          Message({ message: '移动成功', type: 'success', duration: 2000 })
          this.$emit('moved')
          this.dialogVisible = false
        }
      } catch (e) {
        // 拦截器已提示
      } finally {
        this.submitting = false
      }
    },
    handleClosed() {
      this.selectedNode = null
    },
  },
}
</script>

<style lang="scss" scoped>
.move-tip {
  margin-bottom: 12px;
  font-size: 14px;
  color: #606266;
}
.move-tree-wrap {
  height: 320px;
  overflow: auto;
  border: 1px solid #ebeef5;
  border-radius: 4px;
  padding: 8px;
}
.move-target {
  margin-top: 10px;
  font-size: 13px;
  color: #409eff;
}
.move-tree-wrap {
  ::v-deep .move-node-label {
    display: flex;
    align-items: center;
    flex: 1;
  }
  ::v-deep .move-node-label.disabled {
    color: #c0c4cc;
    cursor: not-allowed;
  }
}
</style>
