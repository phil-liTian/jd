<template>
  <div v-loading.fullscreen.lock="loading" class="page-main resetLabel" :element-loading-text="loadingText" element-loading-background="rgba(0, 0, 0, 0.8)">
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
    <div class="item" v-if="resetMode == 'Append' || labelType == 'custom'">
      <label class="label">{{ title }}</label>
      <div class="dataplan">
        <el-checkbox v-if="treeData && treeData.length > 0" v-model="checkedall" :indeterminate="isIndeterminate" @change="handleCheckAllChange()"
          >全选</el-checkbox
        >
        <el-tree
          :default-expand-all="false"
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
      <el-radio v-model="resetMode" label="Cover" @change="resetState()">覆盖到本项目</el-radio>
      <el-popover
        v-if="labelType == 'default'"
        popper-class="wenhao-pop"
        placement="bottom-start"
        title=""
        width="300"
        trigger="hover"
        content="来源项目中选中的预设标签将会重置到当前项目中，当前项目中原有的所有预设标签将被自动清空。"
      >
        <i slot="reference" :style="{ marginLeft: '-25px', cursor: 'pointer' }" class="wenhao iconfont iconwenhao" />
      </el-popover>
      <el-radio
        v-model="resetMode"
        label="Append"
        @change="
          () => {
            isDefaultType && getTreeData()
          }
        "
        >添加到本项目</el-radio
      >
      <el-popover v-if="labelType == 'default'" width="300" popper-class="wenhao-pop" placement="bottom-start" title="" trigger="hover">
        <p>来源项目中选中的预设标签将添加到当前项目中，分以下三种场景：</p>
        <p>1）来源项目与当前项目原有预设标签名称若不重复，则当前项目原有的预设标签不会被覆盖；</p>
        <p>2) 来源项目与当前项目原有预设标签名称若有重复，则当前项目原有相同名称的预设标签被清空；</p>
        <p>
          3)
          来源项目与当前项目原有预设标签二级分类若有重复，则当前项目原有相同名称的预设标签分类及分类下的预设标签被清空，来源项目中相同的预设标签二级分类及分类下的预设标签将会添加进来。
        </p>
        <i slot="reference" :style="{ marginLeft: '-25px', cursor: 'pointer' }" class="wenhao iconfont iconwenhao" />
      </el-popover>
    </div>

    <labelRename v-if="visible" :resetcategory="title" :labels.sync="labelWithSameNames" @onSave="reset" @onClose="close" />
  </div>
</template>
<script>
import labelRename from './labelRename.vue'
import { defaultTagReset, defaultLabelResetVerify, getDefaultGroupTree, getCustomLabelTree, customTagReset, customLabelResetVerify } from '@/api/api'

export default {
  name: 'ResetLabel',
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
    labelType: {
      type: String,
      default: function() {
        return 'default'
      },
    },
  },
  data() {
    return {
      resetMode: 'Cover',
      sourceProject: {},
      sourceProjectId: '',
      labelWithSameNames: {},
      visible: false,
      checkedall: '',
      isIndeterminate: false,
      resetParams: {
        labelWithSameNames: [],
        currentProjectID: 0,
        sourceProjectID: 0,
      },
      treeData: [],
      defaultProps: {
        children: 'children',
        label: 'name',
      },
      loading: false,
      loadingText: '正在重置中,请稍后',
    }
  },

  created() {},
  computed: {
    allValidIds: function() {
      let ids = []
      this.treeData.forEach(t => {
        ids.push(...t.children.map(y => y.id))
      })
      return ids
    },
    title: function() {
      return this.labelType == 'default' ? '预设标签' : '自定义标签'
    },
    isDefaultType: function() {
      return this.labelType == 'default'
    },
  },
  mounted() {
    this.Event.$on('confirmReset', d => {
      this.confirmReset()
    })
    this.getTreeData()
  },
  methods: {
    handleNodeClick(a, b) {
      let self = this
      let selectedIds = b.checkedKeys.filter(x => self.allValidIds.includes(x))
      self.checkedall = selectedIds.length == self.allValidIds.length
      self.isIndeterminate = selectedIds.length > 0 && selectedIds.length < self.allValidIds.length
    },

    handleCheckAllChange() {
      let self = this
      if (self.checkedall) {
        self.$refs['tree'].setCheckedKeys(self.treeData.map(x => x.id))
      } else {
        self.$refs['tree'].setCheckedKeys([])
      }
      self.isIndeterminate = false
    },

    onSourceProjectChange() {
      let self = this
      self.sourceProject = self.projects.find(x => x.id == self.sourceProjectId)
      if (self.resetMode == 'Append' || self.labelType == 'custom') {
        self.getTreeData()
      }
    },

    async confirmReset() {
      let self = this
      if (self.resetMode == 'Append') {
        if (!self.$refs['tree']) {
          self.$emit('onClose')
          return
        }
        let selectedNodes = self.$refs['tree'].getCheckedNodes(true, false)
        if (selectedNodes.length == 0) {
          self.$emit('onClose')
          return
        }
      }
      let opertion = self.resetMode == 'Cover' ? '覆盖' : '添加'
      let confirmText = `确认将【${self.sourceProject.name}】的${self.title}${opertion}到【${self.destProject.name}】吗？`
      self
        .$confirm(confirmText, '确认', {
          confirmButtonText: '确定',
          cancelButtonText: '取消',
          type: 'warning',
        })
        .then(async () => {
          await self.reset()
        })
        .catch(() => {})
    },

    close() {
      let self = this
      self.labelWithSameNames = {}
      self.visible = false
      self.resetParams = {
        currentProjectID: self.destProject.id,
        sourceProjectID: self.sourceProject.id,
        resetMode: self.resetMode,
        labelWithSameNames: [],
        categories: [],
        labels: [],
      }
    },

    async reset() {
      let self = this
      self.loading = true
      try {
        self.resetParams.currentProjectID = self.destProject.id
        self.resetParams.sourceProjectID = self.sourceProject.id
        self.resetParams.resetMode = self.resetMode
        self.resetParams.labelWithSameNames = self.resetParams.labelWithSameNames || []
        if (self.resetMode == 'Append' || self.labelType == 'custom') {
          if (self.$refs['tree']) {
            let selectedNodes = self.$refs['tree'].getCheckedNodes(true, false)
            self.resetParams.categories = selectedNodes.map(x => x.id)
            self.resetParams.labels = selectedNodes.map(x => x.id)
          }
        }
        let res = self.isDefaultType ? await defaultLabelResetVerify(self.resetParams) : await customLabelResetVerify(self.resetParams)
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
            let res = self.isDefaultType ? await defaultTagReset(self.resetParams) : await customTagReset(self.resetParams)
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
        self.loading = false
      } catch (error) {
        self.loading = false
      }
    },

    resetState() {
      if (this.isDefaultType) {
        this.treeData = []
        this.checkedall = false
        this.isIndeterminate = false
      }
    },

    async getTreeData() {
      let self = this
      let res = self.isDefaultType ? await getDefaultGroupTree(self.sourceProject.id) : await getCustomLabelTree(self.sourceProject.id)
      self.treeData = res.data
      self.checkedall = false
      self.isIndeterminate = false
    },
  },
  watch: {
    projects: {
      handler() {
        let self = this
        self.sourceProject = self.projects[0]
        self.sourceProjectId = self.sourceProject && self.sourceProject.id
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
.resetLabel {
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
