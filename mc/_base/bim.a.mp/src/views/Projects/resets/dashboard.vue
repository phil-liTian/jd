<template>
  <div v-loading.fullscreen.lock="loading" class="page-main" :element-loading-text="loadingText" element-loading-background="rgba(0, 0, 0, 0.8)">
    <div class="resetDashboard">
      <div class="item item-center">
        <label class="label">当前项目</label>
        <span class="projectid">{{ destProject.name }}</span>
      </div>
      <div class="item item-center">
        <label class="label">来源项目</label>
        <el-select v-model="sourceProjectId" @change="onSourceProjectChange" filterable size="small" placeholder="请选择">
          <el-option v-for="project in projects" :key="project.id" :label="project.name" :value="project.id" />
        </el-select>
      </div>
      <div class="item">
        <label class="label">数据看板</label>
        <div class="dataplan">
          <el-checkbox v-if="treeData && treeData.length > 0" v-model="checkedall" :indeterminate="isIndeterminate" @change="handleCheckAllChange()"
            >全选</el-checkbox
          >
          <el-tree
            v-if="treeData && treeData.length > 0"
            ref="tree"
            :data="treeData"
            show-checkbox
            node-key="id"
            :props="defaultProps"
            @check="(a, b) => handleNodeClick(a, b)"
          />
        </div>
      </div>
      <div class="item item-center">
        <label class="label">重置方式</label>
        <el-radio v-model="resetMode" label="Cover">覆盖到本项目</el-radio>
        <el-radio v-model="resetMode" label="Append">添加到本项目</el-radio>
      </div>
    </div>
    <labelRename v-if="visible" resetcategory="数据看板" :labels.sync="labelWithSameNames" @onSave="reset" @onClose="close" />
  </div>
</template>
<script>
import { getDashboardTree, dashboardReset, dashboardResetVerify } from '@/api/api'
import labelRename from './labelRename.vue'
export default {
  name: 'ResetDashboard',
  components: { labelRename },
  props: {
    projects: {
      type: Array,
      default: function() {
        return []
      },
    },
    destProject: {
      type: Object,
      default: function() {
        return {}
      },
    },
  },
  data() {
    return {
      checkedall: '',
      isIndeterminate: false,
      treeData: [],
      defaultProps: {
        children: 'children',
        label: 'name',
      },
      sourceProject: {},
      sourceProjectId: '',
      resetMode: 'Append',
      labelWithSameNames: {},
      visible: false,
      resetParams: {},
      loading: false,
      loadingText: '正在重置中,请稍后',
    }
  },
  computed: {
    allValidIds: function() {
      let ids = []
      this.treeData.forEach(t => {
        if (t.isFolder) {
          if (t.children.length == 0) {
            ids.push(t.id)
          } else {
            ids.push(...t.children.map(y => y.id))
          }
        } else {
          ids.push(t.id)
        }
      })
      return ids
    },
  },
  created() {},
  mounted() {
    this.Event.$on('confirmReset', d => {
      this.confirmReset()
    })
  },
  methods: {
    onSourceProjectChange() {
      this.sourceProject = this.projects.find(x => x.id == this.sourceProjectId)
      this.getTreeData()
    },

    handleNodeClick(a, b) {
      let selectedIds = b.checkedKeys.filter(x => this.allValidIds.includes(x))
      this.checkedall = selectedIds.length == this.allValidIds.length
      this.isIndeterminate = selectedIds.length > 0 && selectedIds.length < this.allValidIds.length
    },

    handleCheckAllChange() {
      if (this.checkedall) {
        this.$refs['tree'].setCheckedKeys(this.treeData.map(x => x.id))
      } else {
        this.$refs['tree'].setCheckedKeys([])
      }
      this.isIndeterminate = false
    },

    async getTreeData() {
      let res = await getDashboardTree(this.sourceProjectId)
      this.treeData = res.data
      this.checkedall = false
      this.isIndeterminate = false
    },

    close() {
      let self = this
      self.labelWithSameNames = {}
      self.resetParams.labelWithSameNames = []
      self.visible = false
    },

    confirmReset() {
      if (this.resetMode == 'Append') {
        if (this.treeData && this.treeData.length == 0) {
          this.$emit('onClose')
          return
        }
        let selectedNodes = this.$refs['tree'].getCheckedNodes(false, true)
        if (selectedNodes.length == 0) {
          this.$emit('onClose')
          return
        }
      }

      let opertion = this.resetMode == 'Cover' ? '覆盖' : '添加'
      let str = `确认将【${this.sourceProject.name}】的数据看板${opertion}到【${this.destProject.name}】吗？`
      this.$confirm(str, '确认', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      })
        .then(async () => {
          await this.reset()
        })
        .catch(() => {})
    },

    async reset() {
      this.loading = true
      try {
        let self = this
        self.resetParams.currentProjectID = self.destProject.id
        self.resetParams.sourceProjectID = self.sourceProject.id
        self.resetParams.resetMode = self.resetMode
        self.resetParams.labelWithSameNames = self.resetParams.labelWithSameNames || []
        if (this.$refs['tree']) {
          let selectedNode = this.$refs['tree'].getCheckedNodes(false, true)
          this.resetParams.folders = selectedNode.filter(x => x.isFolder).map(x => x.id)
          this.resetParams.dashboards = selectedNode.filter(x => !x.isFolder).map(x => x.id)
        }
        let res = await dashboardResetVerify(self.resetParams)
        if (res.code == 200) {
          if (res.data && res.data.hasLabelWithSameName) {
            self.labelWithSameNames = res.data.labelWithSameNames
            self.visible = true
            let labelWithSameNames = []
            self.labelWithSameNames.user && labelWithSameNames.push(...self.labelWithSameNames.user)
            self.labelWithSameNames.shop && labelWithSameNames.push(...self.labelWithSameNames.shop)

            //过滤
            self.resetParams.labelWithSameNames = self.resetParams.labelWithSameNames.filter(
              x => !labelWithSameNames.some(y => y.actor == x.actor && y.name == x.name)
            )
            self.resetParams.labelWithSameNames.push(...labelWithSameNames)
          } else {
            let res = await dashboardReset(self.resetParams)
            if (res.code == 200) {
              self.$message({
                type: 'success',
                message: '重置成功!',
              })
              self.$emit('onClose')
            }
            self.labelWithSameNames = {}
            self.visible = false
            self.resetParams.labelWithSameNames = []
          }
        }
        this.loading = false
      } catch (error) {
        this.loading = false
      }
    },
  },
  watch: {
    projects: {
      handler() {
        this.sourceProject = this.projects[0]
        this.sourceProjectId = this.sourceProject && this.sourceProject.id
        if (this.sourceProjectId) {
          this.getTreeData()
        }
      },
      deep: true,
      immediate: true,
    },
  },

  beforeDestroy() {
    this.Event.$off('confirmReset')
  },
}
</script>
<style lang="scss" scoped>
.resetDashboard {
  .item {
    display: flex;
    margin-bottom: 15px;
    & > .label {
      &::after {
        content: ':';
      }
      width: 85px;
      text-align: right;
      display: inline-block;
      margin-right: 7px;
    }
    .el-tree {
      overflow-y: auto;
      max-height: 320px;
      width: 200px;
    }
  }
  .item-center {
    align-items: baseline;
    .el-select {
      width: 250px;
      margin-left: 10px;
    }
    .projectid {
      margin-left: 6px;
    }
    .el-radio {
      margin-left: 10px;
    }
  }
  .dataplan .el-checkbox {
    margin-left: 11px;
  }
}
</style>
<style>
.dataplan .el-tree-node__content > .el-tree-node__expand-icon {
  padding: 0px !important;
}
</style>
