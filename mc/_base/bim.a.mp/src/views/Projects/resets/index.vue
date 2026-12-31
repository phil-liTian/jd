<template>
  <div v-loading.fullscreen.lock="loading" element-loading-background="rgba(0, 0, 0, 0.8)">
    <div class="mg-box resetlogs">
      <div class="mg-tit-bar">
        <h1>项目组重置</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <div class="page-search">
            <div class="search-r">
              <el-input v-model="searchParam.keywords" size="large" prefix-icon="el-icon-search" clearable placeholder="请输入关键字" @input="onInput" />
              <el-select v-model="searchParam.resetCategories" multiple collapse-tags size="large" placeholder="重置内容" @change="onSearch()">
                <el-option v-for="item in resetCategories" :key="item.value" :label="item.label" :value="item.value" />
              </el-select>
            </div>
            <div class="page-btn" style="float: left">
              <el-button type="primary" class="addbtn" size="large" v-if="allowReset" @click="create">+项目重置</el-button>
              <el-button type="text" class="addbtn" v-if="$commJs._point('BIM_F0010') && allowRollback" @click="batchRollback" size="large">批量回滚</el-button>
            </div>
          </div>
        </div>
        <div class="mg-result-box">
          <el-table :data="logs" border style="width: 100%" @sort-change="onSort">
            <el-table-column align="center" v-if="$commJs._point('BIM_F0010') && allowRollback" width="80">
              <template slot="header" slot-scope="scope">
                <el-checkbox v-model="checkAll" :indeterminate="isIndeterminate" @change="checkedAll">全选</el-checkbox>
              </template>
              <template slot-scope="scope">
                <el-checkbox
                  v-if="$commJs._point('BIM_F0010') && scope.row.allowRollback"
                  v-model="scope.row.checked"
                  @change="v => checkedOne(v, scope.row.id)"
                />
              </template>
            </el-table-column>
            <el-table-column label="项目名称" min-width="150" prop="projectName" />
            <el-table-column label="来源项目名称" min-width="150" prop="sourceProjectName" />
            <el-table-column label="重置内容" min-width="80" prop="resetContent" />
            <el-table-column label="重置方式" min-width="80" prop="resetModeStr" />
            <el-table-column label="重置状态" min-width="80" prop="resetStatusStr">
              <template slot-scope="scope">
                <span :style="getStatusColor(scope.row.resetStatus)">{{ scope.row.resetStatusStr }}</span>
              </template>
            </el-table-column>
            <el-table-column label="回滚状态" min-width="80" prop="rollbackStatusStr">
              <template slot-scope="scope">
                <span :style="getStatusColor(scope.row.rollbackStatus)">{{ scope.row.rollbackStatusStr }}</span>
              </template>
            </el-table-column>
            <el-table-column label="更新人" min-width="100" prop="creator" />
            <el-table-column label="更新时间" sortable width="175" prop="createTime" />
            <el-table-column align="center" fixed="right" label="操作" min-width="170">
              <template slot-scope="scope">
                <div class="operation">
                  <el-button type="text" v-if="$commJs._point('BIM_F0010') && scope.row.allowRollback" @click="onRollback(scope.row)">回滚</el-button>
                  <el-button type="text" @click="onBackupDetail(scope.row)">查看备份</el-button>
                  <el-button type="text" @click="onResetDetail(scope.row.id)">重置详情</el-button>
                </div>
              </template>
            </el-table-column>
          </el-table>
          <el-pagination
            :current-page="paging.index"
            :page-sizes="paging.sizes"
            :page-size="paging.size"
            layout="total, sizes, prev, pager, next, jumper"
            :total="paging.total"
            @size-change="handleSizeChange"
            @current-change="handleCurrentChange"
          />
        </div>
      </div>
    </div>
    <el-dialog :close-on-click-modal="false" class="backupLog" :title="dialogData.title" :visible.sync="dialogVisible" :before-close="onClose" width="40%">
      <div v-if="dialogData.resetCategory == 'Dashboard' || dialogData.resetCategory == 'Report'" class="tagItem">
        <el-tree :data="dialogData.dashboardTreeData" default-expand-all :props="defaultProps" />
      </div>
      <div v-if="dialogData.resetCategory == 'CustomTag'" class="tagItem">
        <div class="tagBox">
          <ul style="max-height: 400px; min-height: 180px; overflow-y: auto;">
            <li v-for="item in dialogData.customTagTreeData" :key="item.category" style="list-style:none;display: flex;">
              <label>{{ item.category }}：</label>
              <div class="list-r">
                <span v-for="label in item.labels" :key="label" class="tag">{{ label }}</span>
              </div>
            </li>
          </ul>
        </div>
      </div>
      <div v-if="dialogData.resetCategory == 'DefaultTag'" class="tagItem">
        <div class="tagBox">
          <div v-for="item in dialogData.defaultTagTreeData" :key="item.group" class="tag-list">
            <h4>{{ item.group }}：</h4>
            <ul>
              <li v-for="categoryLabel in item.categories" :key="categoryLabel.category">
                <label>{{ categoryLabel.category }}：</label>
                <div class="list-r">
                  <span v-for="label in categoryLabel.labels" :key="label">{{ label }}</span>
                </div>
              </li>
            </ul>
          </div>
        </div>
      </div>
      <span slot="footer" class="dialog-footer">
        <el-button type="primary" size="small" @click="onClose">关 闭</el-button>
      </span>
    </el-dialog>
  </div>
</template>
<script>
import BI_config from '@/utils/config'
import { getAllProject, getResetLogs, getDashboardResetBackup, getCustomTagBackup, getDefaultTagBackup, getReportBackupDetail, rollback } from '@/api/api'
export default {
  name: 'ResetLogs',
  data() {
    let vm = this
    return {
      searchParam: {
        keywords: '',
        resetCategories: [],
        get projectIDs() {
          let keywords = vm.searchParam.keywords
          if (keywords) {
            keywords = keywords.trim()
            return vm.projects.filter(x => x.id == keywords || x.name.includes(keywords)).map(x => x.id)
          }
          return []
        },
      },
      resetCategories: [
        {
          label: '数据看板',
          value: 'Dashboard',
        },
        {
          label: '预设标签',
          value: 'DefaultTag',
        },
        {
          label: '自定义标签',
          value: 'CustomTag',
        },
      ],
      logs: [],
      paging: {
        sizes: [10, 20, 30],
        size: 0,
        index: 1,
        total: 0,
      },
      timer: null,
      projects: [],
      defaultProps: {
        children: 'children',
        label: 'name',
      },
      loading: false,
      dialogVisible: false,
      checkAll: false,
      isIndeterminate: false,
      dialogData: {
        dashboardTreeData: [],
        defaultTagTreeData: [],
        customTagTreeData: [],
        source: '',
        resetCategory: '',
        title: '',
      },
      allowRollback: false,
      allowReset: false,
    }
  },
  async created() {
    this.allowReset =
      this.$commJs._point('BIM_F0007') || this.$commJs._point('BIM_F0049') || this.$commJs._point('BIM_F0009') || this.$commJs._point('BIM_F0008')
    this.loading = true
    let res = await getAllProject()
    this.projects = res.data
    this.paging.size = this.paging.sizes[0]
    await this.getResetLogs()
    this.loading = false
  },
  methods: {
    getStatusColor(status) {
      if (['Success'].includes(status)) return { color: '#00BC8F' }
      return { color: '#DD4A3A' }
    },

    batchRollback() {
      let ids = this.logs.filter(x => x.checked).map(x => x.id)
      if (ids.length == 0) {
        this.$message.error('请选择回滚任务!')
        return
      }
      this.$confirm(`确认要批量回滚吗？回滚后不可恢复，请谨慎操作！`, '确认', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      })
        .then(async () => {
          this.loading = true
          await rollback({ taskIDs: ids })
          this.getResetLogs()
          this.loading = false
          this.$message({
            type: 'success',
            message: '保存成功！',
          })
        })
        .catch(() => {})
    },
    checkedAll(value) {
      this.logs.forEach(x => {
        if (x.allowRollback) x.checked = value
      })
      this.isIndeterminate = false
      console.log(this.logs)
    },

    checkedOne(value, id) {
      let log = this.logs.find(x => x.id == id)
      log.checked = value
      let checkedCount = this.logs.filter(x => x.checked == true).length
      let allCount = this.logs.filter(x => x.allowRollback).length
      this.checkAll = checkedCount == allCount
      this.isIndeterminate = checkedCount > 0 && checkedCount < allCount
    },

    async onRollback(row) {
      let { id, resetCategory } = row
      let category = this.resetCategories.find(x => x.value == resetCategory).label
      this.$confirm(`确认回滚至当前重置节点前的${category}吗？回滚后不可恢复，请谨慎操作！`, '确认', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      })
        .then(async () => {
          this.loading = true
          await rollback({ taskIDs: [id] })
          this.getResetLogs()
          this.loading = false
          this.$message({
            type: 'success',
            message: '保存成功！',
          })
        })
        .catch(() => {})
    },

    async onBackupDetail(row) {
      let { id, resetCategory } = row
      if (resetCategory == 'DefaultTag') {
        let res = await getDefaultTagBackup(id)
        this.dialogData.defaultTagTreeData = res.data.groups
        this.dialogData.title = '预设标签的备份详情'
      } else if (resetCategory == 'CustomTag') {
        let res = await getCustomTagBackup(id)
        this.dialogData.customTagTreeData = res.data.categories
        this.dialogData.title = '自定义标签的备份详情'
      } else if (resetCategory == 'Dashboard') {
        let res = await getDashboardResetBackup(id)
        this.dialogData.dashboardTreeData = res.data
        this.dialogData.title = '数据看板的备份详情'
      } else if (resetCategory == 'Report') {
        let res = (await getReportBackupDetail(id)) || '[]'
        this.dialogData.dashboardTreeData = JSON.parse(res.data)
        this.dialogData.title = '数据报告的备份详情'
      }

      this.dialogData.source = '备份'
      this.dialogData.resetCategory = resetCategory
      this.dialogVisible = true
    },

    onResetDetail(id) {
      let log = this.logs.find(x => x.id == id)
      if (log.resetCategory == 'DefaultTag') {
        this.dialogData.defaultTagTreeData = log.resetDetail.groups || log.resetDetail
        this.dialogData.title = '预设标签的重置详情'
      } else if (log.resetCategory == 'CustomTag') {
        this.dialogData.customTagTreeData = log.resetDetail.categories || log.resetDetail
        this.dialogData.title = '自定义标签的重置详情'
      } else {
        this.dialogData.dashboardTreeData = log.resetDetail
        this.dialogData.title = '数据看板的重置详情'
      }

      this.dialogData.source = '重置'
      this.dialogData.resetCategory = log.resetCategory
      this.dialogVisible = true
    },

    onClose() {
      this.dialogVisible = false
      this.dialogData = {
        dashboardTreeData: [],
        defaultTagTreeData: [],
        customTagTreeData: [],
        source: '',
        resetCategory: '',
        title: '',
      }
    },

    onInput() {
      if (this.timer != null) clearTimeout(this.timer)
      var self = this
      this.timer = setTimeout(() => {
        self.onSearch()
      }, 1000)
    },

    onSearch() {
      this.paging.index = 1
      this.getResetLogs()
    },

    async getResetLogs() {
      this.loading = true
      let keywords = this.searchParam.keywords
      if (keywords) keywords = keywords.trim()
      let param = {
        projectIDs: this.searchParam.projectIDs,
        keywords: keywords,
        categories: this.searchParam.resetCategories,
        paging: {
          index: this.paging.index - 1,
          size: this.paging.size,
        },
      }
      if (this.sorting) {
        let { hint, name } = this.sorting || {}
        param.sortings = [
          {
            hint: hint,
            name: this.initialToUpperCase(name),
          },
        ]
      }
      let dict = {
        Queued: '待执行',
        Executing: '执行中',
        Success: '已完成',
        Failure: '失败',
      }
      let res = await getResetLogs(param)
      let logs = res.data.list
      logs.forEach(log => {
        log.projectName = this.projects.find(x => x.id == log.projectID).name + '(' + log.projectID + ')'
        log.sourceProjectName = this.projects.find(x => x.id == log.sourceProjectID).name + '(' + log.sourceProjectID + ')'
        log.resetContent = this.resetCategories.find(x => x.value == log.resetCategory).label
        log.resetDetail = JSON.parse(log.resetDetail)
        log.checked = false
        log.resetModeStr = log.resetMode == 'Append' ? '追加' : '覆盖'
        log.resetStatusStr = dict[log.resetStatus]
        if (log.rollbackStatus) {
          log.rollbackStatusStr = dict[log.rollbackStatus]
        }
      })
      this.allowRollback = logs.some(x => x.allowRollback)
      this.loading = false
      this.logs = logs
      this.paging.total = res.data.paging.availCnt
    },

    onSort(column) {
      if (column.order) {
        this.sorting = { name: column.prop, hint: column.order == 'ascending' ? 'asc' : 'desc' }
      } else {
        this.sorting = null
      }
      this.onSearch()
    },

    handleSizeChange(size) {
      this.paging.size = size
      this.paging.index = 1
      this.getResetLogs()
    },

    handleCurrentChange(index) {
      this.paging.index = index
      this.getResetLogs()
    },

    initialToUpperCase(str) {
      if (!str) return null
      let r = str.split('')
      r[0] = r[0].toUpperCase()
      return r.join('')
    },

    create() {
      this.$router.push({ path: `${BI_config.manageProxy}/manage/project/reset` })
    },
  },
}
</script>
<style lang="scss" scoped>
.page-search {
  margin-left: 20px;
}
.operation {
  display: flex;
  justify-content: space-evenly;
}
.el-tree {
  overflow-y: auto;
  max-height: 480px;
  min-height: 180px;
  width: 100%;
}
</style>
<style lang="scss">
.backupLog {
  > .el-dialog > .el-dialog__body {
    padding-top: 0;
  }
  .tagItem {
    h3 {
      font-weight: normal;
      margin-bottom: 10px;
      font-size: 16px;
    }
    .tagBox {
      max-height: 400px;
      min-height: 180px;
      overflow-y: auto;
      .tag-list {
        h4 {
          padding-bottom: 5px;
          margin-bottom: 10px;
          border-bottom: 1px solid #ccc;
        }
      }
      ul {
        li {
          display: flex;

          label {
            width: 100px;
            text-align: right;
          }
          .list-r {
            flex: 1;
            span {
              margin-right: 10px;
              margin-bottom: 10px;
              display: inline-block;
              color: #fff;
              padding: 0 10px;
              line-height: 24px;
              white-space: nowrap;
              border-radius: 20px;
              max-width: 300px;
              overflow: hidden;
              text-overflow: ellipsis;
              background: rgb(132, 192, 133);
            }
          }
        }
      }
    }
  }
}
</style>
