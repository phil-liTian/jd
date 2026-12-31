<template>
  <div class="mg-box" v-loading.fullscreen.lock="loading" element-loading-background="rgba(0, 0, 0, 0.8)">
    <div class="mg-tit-bar">
      <h1>新建项目重置</h1>
    </div>
    <div class="page-main">
      <div class="tab">
        <el-tabs v-model="tabName" @tab-click="handleTabClick">
          <el-tab-pane v-for="tab in tabs" :key="tab.name" :label="tab.label" :name="tab.name" />
        </el-tabs>
        <div class="reset">
          <div class="item_dest_project ">
            <label class="label">重置项目</label>
            <addProjects
              :key="key"
              :projectids="destProjectIds"
              :projects="showDestProjectOptions"
              @addProject="addDestProjectId"
              @delProject="delDestProjectId"
            />
          </div>
          <div class="item item-center item_source_project">
            <label class="label">来源项目</label>
            <el-select v-model="sourceProjectId" @change="onSourceProjectChange" filterable size="small" placeholder="请选择来源项目">
              <el-option v-for="project in showSourceProjectOptions" :key="project.id" :label="project.name" :value="project.id" />
            </el-select>
          </div>
          <div class="item_note">
            注：“来源项目”的相关数据配置（如数据看板、标签等）将会被复制到所选的“重置项目”中
          </div>
          <div class="item" v-if="!(tabName == 'defaultTag' && resetMode == 'Cover')">
            <label class="label">{{ resetCategory }}</label>
            <div class="dataplan">
              <el-checkbox v-model="checkedall" v-if="treeData && treeData.length > 0" :indeterminate="isIndeterminate" @change="handleCheckAllChange()"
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
              <span class="nodata" v-if="!treeData || treeData.length == 0">
                暂无数据
              </span>
            </div>
          </div>
          <div class="item item-center">
            <label class="label">重置方式</label>
            <el-radio-group v-model="resetMode" @input="handleResetModeChange">
              <el-radio label="Cover" v-if="tabName != 'report'">覆盖到本项目</el-radio>
              <el-radio label="Append">添加到本项目</el-radio>
            </el-radio-group>
          </div>
        </div>
        <div class="footer">
          <span>
            <el-button size="mini" @click="close()">取 消</el-button>
            <el-button size="mini" type="primary" @click="save()">保 存</el-button>
          </span>
        </div>
      </div>
    </div>
  </div>
</template>
<script>
import BI_config from '@/utils/config'
import {
  getDashboardTree,
  getPPTlist,
  getCustomLabelTree,
  getDefaultGroupTree,
  getDestProjects,
  getSourceProjects,
  dashboardReset,
  defaultTagReset,
  customTagReset,
  pptReset,
} from '@/api/api'
import addProjects from './addProjects.vue'
export default {
  name: 'ProjectReset',
  components: {
    addProjects,
  },
  data() {
    return {
      tabs: [
        { label: '数据看板', name: 'dashboard', point: 'BIM_F0007', api: getDashboardTree },
        { label: '自定义标签', name: 'customTag', point: 'BIM_F0009', api: getCustomLabelTree },
        { label: '预设标签', name: 'defaultTag', point: 'BIM_F0008', api: getDefaultGroupTree },
      ],
      tabName: '',
      checkedall: '',
      isIndeterminate: false,
      treeData: [],
      defaultProps: {
        children: 'children',
        label: 'name',
      },
      resetMode: 'Append',
      loading: false,
      destProjectOptions: [],
      destProjectIds: [],
      sourceProjectOptions: [],
      sourceProjectId: null,
      key: 1,
    }
  },
  computed: {
    resetCategory: function() {
      return this.tabs.find(x => x.name == this.tabName).label
    },
    showSourceProjectOptions: function() {
      return this.sourceProjectOptions.filter(x => !this.destProjectIds.includes(x.id))
    },
    showDestProjectOptions: function() {
      return this.destProjectOptions.filter(x => x.id != this.sourceProjectId)
    },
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
  async created() {
    this.loading = true
    this.tabs = this.tabs.filter(x => this.$commJs._point(x.point))
    let firsttab = this.tabs.find(x => this.$commJs._point(x.point))
    this.tabName = firsttab && firsttab.name
    await this.getDestProjectOptions()
    await this.getSourceProjectOptions()
    this.loading = false
  },
  methods: {
    handleResetModeChange() {
      if (this.tabName == 'defaultTag' && this.resetMode == 'Append' && this.treeData.length == 0) {
        this.getTreeData()
      }
    },

    handleTabClick() {
      if (this.tabName == 'dashboard' || this.tabName == 'report') {
        this.resetMode = 'Append'
      } else {
        this.resetMode = 'Cover'
      }
      this.getTreeData()
    },

    close() {
      this.$router.push({ path: `${BI_config.manageProxy}/manage/project/resetLogs` })
    },

    async getDestProjectOptions() {
      let res = await getDestProjects()
      let list = res.data.filter(x => x.id != 1)
      list.forEach(x => {
        x.name = `${x.name}(${x.id})`
      })
      this.destProjectOptions = list.sort((a, b) => a.id - b.id)
    },

    async getSourceProjectOptions() {
      let res = await getSourceProjects()
      res.data.forEach(x => {
        x.name = `${x.name}(${x.id})`
      })
      this.sourceProjectOptions = res.data.sort((a, b) => a.id - b.id)
    },

    addDestProjectId(list) {
      this.destProjectIds.splice(0)
      this.destProjectIds.push(...list)
    },

    delDestProjectId(i) {
      this.destProjectIds.splice(i, 1)
    },

    onSourceProjectChange() {
      this.key++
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
      if (!this.sourceProjectId || (this.tabName == 'defaultTag' && this.resetMode == 'Cover')) {
        this.treeData = []
        this.checkedall = false
        this.isIndeterminate = false
        return
      }
      this.loading = true
      let api = this.tabs.find(x => x.name == this.tabName).api
      let res = await api(this.sourceProjectId)
      if (this.tabName == 'defaultTag') {
        res.data.forEach(x => {
          x.children.forEach(c => {
            c.children = null
          })
        })
      }
      if (this.tabName == 'dashboard') {
        res.data.forEach(c => {
          if (c.isFolder) c.id = `${c.id}_f`
        })
      }
      this.treeData = res.data
      this.checkedall = false
      this.isIndeterminate = false
      this.loading = false
    },

    save() {
      if (this.destProjectIds.length == 0) {
        this.$message.info('请选择重置项目!')
        return
      }
      if (!this.sourceProjectId) {
        this.$message.info('请选择来源项目!')
        return
      }
      if (
        this.tabName == 'report' ||
        this.tabName == 'dashboard' ||
        this.tabName == 'customTag' ||
        (this.tabName == 'defaultTag' && this.resetMode == 'Append')
      ) {
        let selectedNodes = (this.$refs['tree'] && this.$refs['tree'].getCheckedNodes(false, true)) || []
        if (selectedNodes.length == 0) {
          this.$message.info(`请选择${this.resetCategory}!`)
          return
        }
      }
      let sourceProjectName = this.sourceProjectOptions.find(x => x.id == this.sourceProjectId).name
      let opertion = this.resetMode == 'Cover' ? '覆盖' : '添加'
      let str = `确认将【${sourceProjectName}】的${this.resetCategory}${opertion}到上述所选项目吗？`
      this.$confirm(str, '确认', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      })
        .then(async () => {
          await this.submit()
        })
        .catch(() => {})
    },

    async submit() {
      this.loading = true
      try {
        let params = {
          destProjectIds: this.destProjectIds,
          sourceProjectId: this.sourceProjectId,
          resetMode: this.resetMode,
          resetCategory: this.tabName,
        }
        if (this.tabName == 'report') {
          let selectedNode = this.$refs['tree'].getCheckedNodes(false, true)
          params.SourceReport = { reports: selectedNode.map(x => x.id) }
          await pptReset(params)
        } else if (this.tabName == 'dashboard') {
          let selectedNode = this.$refs['tree'].getCheckedNodes(false, true)
          params.sourceDashboard = {
            folders: selectedNode.filter(x => x.isFolder).map(x => ((x.id + '').includes('_f') ? x.id.split('_f')[0] : x.id)),
            dashboards: selectedNode.filter(x => !x.isFolder).map(x => x.id),
          }
          await dashboardReset(params)
        } else if (this.tabName == 'customTag') {
          let selectedNodes = this.$refs['tree'].getCheckedNodes(true, false)
          params.sourceCustomTag = { labels: selectedNodes.map(x => x.id) }
          await customTagReset(params)
        } else if (this.tabName == 'defaultTag') {
          if (this.resetMode == 'Append') {
            let selectedNodes = this.$refs['tree'].getCheckedNodes(true, false)
            params.sourceDefaultTag = { categories: selectedNodes.map(x => x.id) }
          }
          await defaultTagReset(params)
        }
        console.log(params)
        this.loading = false
        this.$message.success('保存成功！')
        this.close()
      } catch (error) {
        this.loading = false
      }
    },
  },
  beforeDestroy() {
    this.Event.$off('submitRest')
  },
}
</script>

<style lang="scss" scoped>
.reset {
  margin-top: 20px;
  .item {
    display: flex;
    margin-bottom: 24px;
    & > .label {
      &::after {
        content: ':';
      }
      width: 85px;
      text-align: right;
      display: inline-block;
      margin-right: 7px;
    }
    .nodata {
      margin-left: 11px;
      color: #c0c4cc;
    }
    .el-tree {
      overflow-y: auto;
      max-height: 320px;
      width: 200px;
    }
  }
  .item_dest_project {
    display: -webkit-box;
    margin-bottom: 20px;
    & > .label {
      &::after {
        content: ':';
      }
      width: 85px;
      text-align: right;
      display: inline-block;
      margin-right: 13px;
    }
    .project_list {
      margin-top: -7px;
      padding-right: 100px;
    }
  }
  .item_source_project {
    margin-bottom: 10px !important;
  }
  .item_note {
    color: #c0c4cc;
    margin-left: 103px;
    margin-bottom: 24px;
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
    margin-top: 3px;
  }
}
.footer {
  margin-top: 58px;
  margin-left: 100px;
}
</style>
