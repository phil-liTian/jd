<template>
  <div class="left-tree">
    <el-tree
      ref="treeList"
      :data="treeData"
      :props="defaultProps"
      node-key="id"
      :expand-on-click-node="false"
      auto-expand-parent
      :default-expanded-keys="expandedKeys"
      @node-drag-start="handleDragStart"
      @node-drag-enter="handleDragEnter"
      @node-drag-leave="handleDragLeave"
      @node-drag-over="handleDragOver"
      @node-drag-end="handleDragEnd"
      @node-drop="handleDrop"
      draggable
      :allow-drop="allowDrop"
      :allow-drag="allowDrag"
      @node-click="nodeClick"
    >
      <div
        :class="{ 'active-node': labelInfo.labelCategoryID == data.labelCategoryID && labelInfo.labelCategoryName == data.labelCategoryName }"
        slot-scope="{ node, data }"
      >
        <span>
          {{ data.labelCategoryName }} <b style="color: #aaa;font-weight: normal;">({{ data.sum || 0 }})</b>
        </span>
        <i
          v-if="data.code == 'Custom' && $commonJs._point('BI_F0061')"
          class="tag-set iconfont iconsandian-down-copy"
          @click.stop="e => checkset(e, node, data)"
        ></i>
        <div
          class="setbox"
          v-if="activeNode && activeNode.labelCategoryID == data.labelCategoryID && data.visible"
          :style="{ top: setClientY, left: setClientX }"
        >
          <ul v-if="activeNode.labelCategoryID == data.labelCategoryID" class="tag-set-btns">
            <li v-if="node.level > 1" @click="edit(data)">编辑</li>
            <li v-if="node.level < 5 && !data.count" @click="add(data)">添加子节点</li>
            <li v-if="node.level > 1 && data.count == 0" @click="del(data)">删除</li>
          </ul>
        </div>
      </div>
    </el-tree>

    <!-- 添加子节点 -->
    <el-dialog
      class="dialogUnit thmemBottomMenu"
      title="添加子节点"
      :visible.sync="addVisible"
      width="600px"
      :close-on-click-modal="false"
      :append-to-body="true"
    >
      <div class="dialog-body">
        <div class="dialogitem dis_flex" style="margin-bottom: 15px;">
          <label>父节点：</label>
          <div class="dialogitem-r ">
            <el-button size="small" plain disabled style="width: 100%;text-align: left;">{{ activeNode.labelCategoryName }}</el-button>
          </div>
        </div>
        <div class="dialogitem dis_flex">
          <label>子节点名称：</label>
          <div class="dialogitem-r ">
            <el-input v-model="addName" size="small" placeholder="10个字以内"></el-input>
          </div>
        </div>
      </div>
      <div class="dialog-footer">
        <el-button class="cancel" size="small" @click="addVisible = false">取 消</el-button>
        <el-button type="primary" size="small" @click="addsubmit">确 定</el-button>
      </div>
    </el-dialog>
    <!-- 编辑 -->
    <el-dialog class="dialogUnit thmemBottomMenu" title="编辑" :visible.sync="editVisible" width="600px" :close-on-click-modal="false" :append-to-body="true">
      <div class="dialog-body">
        <div class="dialogitem dis_flex">
          <label>节点名称：</label>
          <div class="dialogitem-r ">
            <el-input v-model="activeNode.labelCategoryName" size="small" placeholder="10个字以内"></el-input>
          </div>
        </div>
      </div>
      <div class="dialog-footer">
        <el-button class="cancel" size="small" @click="editVisible = false">取 消</el-button>
        <el-button type="primary" size="small" @click="editsubmit">确 定</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import { deleteLabel, putTagCategory, deleteTagCategory, getDefaultCategorySummaries } from '@/api/bi'
import { getLabelCategory, postLabelCategory, getLabelCategoryRectifyOrder } from '@/api/tagtree'

export default {
  name: 'listlefttree',
  props: ['labelInfo'],
  data() {
    return {
      treeData: [],
      defaultProps: {
        children: 'children',
        label: 'labelCategoryName',
      },
      expandedKeys: [],
      activeNode: '',
      addVisible: false,
      addName: '',
      editVisible: false,
      setClientY: '',
      setClientX: '',

      defaultId: {
        Default: -101,
        ThirdParty: -102,
        Custom: -103,
      },
    }
  },
  async created() {},
  methods: {
    async init() {
      if (!this.$route.query.actorCode) return
      let res = await getLabelCategory({ actor: this.$route.query.actorCode })
      this.treeData = this.addParentId(res.data || [])
      this.$store.commit('setLabelLeftTree', this.treeData)
      this.Event.$emit('label-tree-change')

      const labelCode = this.$route.query.labelCode
      const labelCategoryID = this.$route.query.labelCategoryID
      if (labelCode && labelCategoryID) {
        const filterList = this.treeData.filter(x => x.code == labelCode)
        const findItem = this.findCategoryById(filterList, labelCategoryID)
        if (findItem.labelCategoryID == 0) {
          this.expandedKeys = [this.defaultId[labelCode]]
        } else {
          this.expandedKeys = [findItem.labelCategoryID]
        }
        this.$emit('nodeClick', findItem)
      } else {
        this.expandedKeys = [-101]
        this.$emit('nodeClick', this.treeData[0])
      }
    },
    addParentId(list = [], code, parentNode) {
      return list.map(node => {
        node.parentNames = parentNode
          ? parentNode.parentNames
            ? [...parentNode.parentNames, node.labelCategoryName]
            : [parentNode.labelCategoryName, node.labelCategoryName]
          : [node.labelCategoryName]
        const children = this.addParentId(node.children, node.code || code, node)
        this.$set(node, 'visible', false)
        const newcode = node.code || code
        let id = node.labelCategoryID
        if (id == 0) {
          id = this.defaultId[newcode]
        }
        return {
          ...node,
          code: newcode,
          children: children,
          id,
        }
      })
    },

    handleDragStart(node, ev) {
      console.log('drag start', node)
    },
    handleDragEnter(draggingNode, dropNode, ev) {
      console.log('tree drag enter: ', dropNode.label)
    },
    handleDragLeave(draggingNode, dropNode, ev) {
      console.log('tree drag leave: ', dropNode.label)
    },
    handleDragOver(draggingNode, dropNode, ev) {
      console.log('tree drag over: ', dropNode.label)
    },
    handleDragEnd(draggingNode, dropNode, dropType, ev) {
      console.log('tree drag end: ', dropNode && dropNode.label, dropType)
    },
    handleDrop(draggingNode, dropNode, dropType, ev) {
      console.log('tree drop: ', dropNode.label, dropType)
      const getNode = this.findNodeById(this.treeData, draggingNode.data.parentID || this.defaultId[draggingNode.data.code])
      const newSortIds = getNode.children.map(x => {
        return {
          ID: x.labelCategoryID,
        }
      })
      getLabelCategoryRectifyOrder(newSortIds).then(v => {
        this.$message.success('更新成功')
      })
    },
    allowDrop(draggingNode, dropNode, type) {
      return (type == 'prev' || type == 'next') && dropNode.data.code == 'Custom' && dropNode.level > 1 && dropNode.data.parentID == draggingNode.data.parentID
    },
    allowDrag(draggingNode) {
      return draggingNode.data.labelCategoryID
    },
    nodeClick(node) {
      this.$emit('nodeClick', node)
      this.expandedKeys = [node.labelCategoryID]
    },
    findNodeById(tree, id) {
      for (const node of tree) {
        if (node.labelCategoryID === id || node.id === id) {
          return node
        }
        if (node.children && node.children.length > 0) {
          const foundNode = this.findNodeById(node.children, id)
          if (foundNode) {
            return foundNode
          }
        }
      }
      return null // 如果没有找到，返回 null
    },

    edit(item) {
      this.editVisible = true
    },
    add(item) {
      this.addVisible = true
    },
    del(item) {
      this.$confirm(`即将删除标签分类 ${item.labelCategoryName}, 是否继续?`, '确认', {
        dangerouslyUseHTMLString: true,
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      }).then(async () => {
        await deleteTagCategory(item.labelCategoryID)
        this.$message.success('删除成功')
        this.init()
      })
    },
    checkset(e, node, data) {
      const innerHeight = window.innerHeight
      this.setClientY = innerHeight - e.clientY > 110 ? e.clientY + 20 + 'px' : innerHeight - 110 + 'px'
      this.setClientX = e.clientX - 90 + 'px'

      this.$set(data, 'visible', true)
      if (data) {
        this.activeNode = data
      }
    },
    initTreeData(list) {
      return list.map(node => {
        const children = this.initTreeData(node.children)
        this.$set(node, 'visible', false)
        if (this.activeNode.labelCategoryID == node.labelCategoryID && node.code == 'Custom') {
          this.$set(node, 'visible', true)
        }
        return {
          ...node,
          children: children,
        }
      })
    },
    addsubmit() {
      if (!this.addName) {
        this.$message.error('标签名称不能为空')
        return
      }
      const param = {
        nameCN: this.addName,
        labelType: 'Custom',
        actor: this.$route.query.actorCode,
        parentID: this.activeNode.labelCategoryID,
        level: this.activeNode.level + 1,
      }
      postLabelCategory(param).then(v => {
        this.$message.success('添加成功')
        this.addVisible = false
        this.addName = ''
        this.init()
      })
    },
    editsubmit() {
      if (!this.activeNode.labelCategoryName) {
        this.$message.error('标签名称不能为空')
        return
      }
      const param = {
        nameCN: this.activeNode.labelCategoryName,
        labelType: 'Custom',
        id: this.activeNode.labelCategoryID,
      }
      putTagCategory(param).then(v => {
        this.$message.success('编辑成功')
        this.editVisible = false
        this.init()
      })
    },
    findCategoryById(data, targetId) {
      // 遍历当前层级的数据
      for (let item of data) {
        // 检查当前项的 labelCategoryID 是否等于目标ID
        if (item.labelCategoryID == targetId) {
          return item // 找到匹配项，返回它
        }
        // 如果当前项有子项，则递归地在子项中查找
        if (item.children && item.children.length > 0) {
          let result = this.findCategoryById(item.children, targetId)
          if (result) {
            return result // 子项中找到了匹配项，返回结果
          }
        }
      }
      // 如果没有找到匹配项，返回null
      return null
    },
  },
  mounted() {
    const _this = this
    this.init()
    document.addEventListener('click', e => {
      if (this.activeNode) {
        this.$set(this.activeNode, 'visible', false)
      }
    })
  },
  beforeDestroy() {},
}
</script>

<style lang="scss" scoped>
::v-deep .el-tree {
  .el-tree-node__content {
    position: relative;
    height: 36px;
    &:hover {
      .tag-set {
        display: inline-block;
      }
    }
  }
}
.active-node {
  @include high_color1($highcolor-cheng);
}
.tag-set {
  width: 20px;
  height: 20px;
  position: absolute;
  right: 0;
  cursor: pointer;
  display: none;
  font-size: 18px;
  &:hover {
    @include high_color1($highcolor-cheng);
  }
}
.setbox {
  width: 100px;
  position: fixed;
  z-index: 999;

  background: #fff;
  border-radius: 4px;
  border: 1px solid #ebeef5;
  padding: 12px;
}
.tag-set-btns {
  li {
    line-height: 28px;
    cursor: pointer;
    color: #666;
    &:hover {
      @include high_color1($highcolor-cheng);
    }
  }
}
</style>
