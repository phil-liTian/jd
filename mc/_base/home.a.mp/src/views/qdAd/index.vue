<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <!-- Tab标签 -->
      <el-tabs v-model="activeTab" @tab-click="handleTabClick">
        <el-tab-pane label="项目管理" name="project" v-if="checkPermission('AdvertiseProjectManagementView')">
          <customTable ref="customTab" v-model="queryForm" :SearchFun="fetchData" :ResetFun="handleReset">
            <template #SearchContent>
              <el-form ref="form" label-width="120px" size="large">
                <el-row>
                  <el-col :span="8">
                    <el-form-item label="项目">
                      <select-project v-model="queryForm.project" @change-complete="handleProjectChange" />
                    </el-form-item>
                  </el-col>
                  <el-col :span="8">
                    <el-form-item label="小程序名称">
                      <el-input v-model="queryForm.miniProgramName" placeholder="请输入小程序名称" clearable />
                    </el-form-item>
                  </el-col>
                  <el-col :span="8">
                    <el-form-item label="小程序APPID">
                      <el-input v-model="queryForm.appId" placeholder="请输入小程序APPID" clearable />
                    </el-form-item>
                  </el-col>
                  <el-col :span="8">
                    <el-form-item label="接入状态">
                      <el-select v-model="queryForm.status" placeholder="请选择状态" clearable>
                        <el-option label="启用" value="enabled" />
                        <el-option label="禁用" value="disabled" />
                      </el-select>
                    </el-form-item>
                  </el-col>
                </el-row>
              </el-form>
            </template>

            <template #ActionBtn>
              <el-button type="primary" @click="handleAdd" v-if="checkPermission('AdvertiseProjectManagement')">新增项目</el-button>
            </template>

            <template #TableContent>
              <el-table-column prop="MallID" label="项目ID" width="80" />
              <el-table-column prop="mallName" label="项目名称" width="120" />
              <el-table-column prop="channel" label="广告渠道" width="100">
                <template slot-scope="scope">
                  {{ getChannelName(scope.row.channel) }}
                </template>
              </el-table-column>
              <el-table-column prop="cType" label="C端类型" width="100">
                <template slot-scope="scope">
                  {{ getClientTypeName(scope.row.cType) }}
                </template>
              </el-table-column>
              <el-table-column prop="miniProgramName" label="小程序名称" width="120" />
              <el-table-column prop="miniProgramAppId" label="小程序APPID" width="150" />
              <el-table-column prop="status" label="接入状态" width="80">
                <template slot-scope="scope">
                  <el-tag :type="scope.row.enableStatus === 1 ? 'success' : 'danger'">
                    {{ scope.row.enableStatus === 1 ? '启用' : '禁用' }}
                  </el-tag>
                </template>
              </el-table-column>
              <el-table-column prop="profitRatio" label="项目分成比例" width="120">
                <template slot-scope="scope">
                  {{ scope.row.projectSharingRatio }}%
                </template>
              </el-table-column>
              <el-table-column prop="createTime" label="添加时间" width="200" />
              <el-table-column prop="updateTime" label="最后操作时间" width="200" />
              <el-table-column prop="updator" label="操作人" width="150" />
              <el-table-column label="操作" width="200" fixed="right">
               <template slot-scope="scope">
                 <el-button type="text" @click="handleEdit(scope.row)" v-if="checkPermission('AdvertiseProjectManagement')">编辑</el-button>
                 <el-button type="text" @click="handleToggleStatus(scope.row)" v-if="checkPermission('AdvertiseProjectManagement')">
                   {{ scope.row.enableStatus === 1 ? '禁用' : '启用' }}
                 </el-button>
                 <el-button type="text" @click="handleViewLogs(scope.row)">查看日志</el-button>
               </template>
              </el-table-column>
            </template>
          </customTable>
        </el-tab-pane>

        <el-tab-pane label="数据看板" name="dashboard" v-if="checkPermission('AdvertiseYyDataBoardView')">
          <Dashboard v-if="activeTab === 'dashboard'" mode="admin" />
        </el-tab-pane>
      </el-tabs>

      <!-- 新增/编辑项目弹窗 -->
      <project-dialog :visible.sync="dialogVisible" :type="dialogType" :project-id="currentProjectId"
        @success="handleDialogSuccess" />

      <!-- 项目日志弹窗 -->
      <logs-dialog :visible.sync="logsDialogVisible" :project-id="currentProjectId"
        :project-name="currentProjectName" />
    </div>
  </div>
</template>

<script>
import { queryAdvertiseProjectList, enableAdvertiseProject, disableAdvertiseProject } from '@/api/qdAd'
import customTable from '@/components/customTableV2'
import ProjectDialog from './components/ProjectDialog.vue'
import LogsDialog from './components/LogsDialog.vue'
import Dashboard from './components/Dashboard.vue'
import selectProject from '@/components/selectProject'
import { mapGetters } from 'vuex'

export default {
  name: 'QdAd',
  components: {
    customTable,
    ProjectDialog,
    LogsDialog,
    Dashboard,
    selectProject
  },
  data() {
    return {
      activeTab: 'project',
      loading: false,
      queryForm: {
        project: '',
        miniProgramName: '',
        appId: '',
        status: '',
        pageIndex: 1,
        pageSize: 10
      },
      miniProgramOptions: [],
      dialogVisible: false,
      dialogType: 'add',
      currentProjectId: null,
      logsDialogVisible: false,
      currentProjectName: ''
    }
  },
  computed: {
    ...mapGetters('qdAd', ['adChannelOptions', 'clientTypeOptions', 'isBasicDataLoaded'])
  },
  created() {
    this.loadOptions()
  },
  methods: {
    // 加载下拉选项
    async loadOptions() {
      // 预加载基础数据到store中
      if (!this.isBasicDataLoaded) {
        await this.$store.dispatch('qdAd/getBasicData')
      }
    },
    
    // 获取渠道名称
    getChannelName(channelCode) {
      if (!this.adChannelOptions || this.adChannelOptions.length === 0) {
        return channelCode
      }
      const channel = this.adChannelOptions.find(item => item.code === channelCode)
      return channel ? channel.name : channelCode
    },
    
    // 获取C端类型名称
    getClientTypeName(clientTypeCode) {
      if (!this.clientTypeOptions || this.clientTypeOptions.length === 0) {
        return clientTypeCode
      }
      const clientType = this.clientTypeOptions.find(item => item.code === clientTypeCode)
      return clientType ? clientType.name : clientTypeCode
    },

    // 获取表格数据 - 适配customTableV2组件
    async fetchData(searchData = {}) {
   
      const params = {
        pageIndex: searchData.pageIndex || 1,
        pageSize: searchData.pageSize || 10,
        mallID	: searchData.project,
        miniProgramAppName: searchData.miniProgramName,
        miniProgramAppId: searchData.appId,
        enableStatus: searchData.status === 'enabled' ? 1 : searchData.status === 'disabled' ? 0 : null
      }
      
  
      
      const response = await queryAdvertiseProjectList(params)
      return response
    },

    // 重置
    handleReset() {
      this.queryForm = {
        project: '',
        miniProgramName: '',
        appId: '',
        status: '',
        pageIndex: 1,
        pageSize: 10
      }
    },

    // 新增项目
    handleAdd() {
      this.dialogType = 'add'
      this.currentProjectId = null
      this.dialogVisible = true
    },

    // 编辑项目
    handleEdit(row) {
      this.dialogType = 'edit'
      this.currentProjectId = row.id
      this.dialogVisible = true
    },

    // 启用/禁用项目
    async handleToggleStatus(row) {
      const action = row.enableStatus === 1 ? '禁用' : '启用'
      const message = `确认要${action}项目"${row.mallName}"吗？`

      try {
        await this.$confirm(message, '提示', {
          confirmButtonText: '确定',
          cancelButtonText: '取消',
          type: 'warning'
        })

        if (row.enableStatus === 1) {
          const res = await disableAdvertiseProject({ id: row.id })
          if(res.d.bizCode !== 1) {
             this.$message.error(res.d.msg)
             return
          }
        } else {
          const res = await enableAdvertiseProject({ id: row.id })
          if(res.d.bizCode !== 1) {
             this.$message.error(res.d.msg)
             return
          }
        }
        this.$refs.customTab.getList(true)
        this.$message.success(`${action}成功`)
      } catch (error) {
        if (error !== 'cancel') {
          this.$message.error(`${action}失败`)
        }
      }
    },

    // 查看日志
    handleViewLogs(row) {
      this.currentProjectId = row.id
      this.currentProjectName = row.projectName
      this.logsDialogVisible = true
    },


    // Tab切换
    handleTabClick(tab) {
      if (tab.name === 'dashboard') {
        // 这里可以加载数据看板数据
      }
    },

    // 弹窗成功回调
    handleDialogSuccess() {
      this.dialogVisible = false
      // 刷新表格数据
      if (this.$refs.customTab) {
        this.$refs.customTab.getList(1)
      }
    },

    // 处理项目选择变化
    handleProjectChange(data) {
      // 可以在这里进行额外的处理，比如更新查询参数
      this.queryForm.mallName = data.label
    }
  }
}
</script>

<style lang="scss" scoped>


/* 搜索表单容器样式 - 参考ReservationList.vue */
.filter-container {
  padding: 20px;
  border-radius: 4px;
  margin-bottom: 20px;

  .el-form-item__label {
    font-weight: 500;
    color: #606266;
  }
}

/* 操作按钮工具栏样式 */
.table-toolbar {
  margin-bottom: 20px;

  .el-button {
    margin-right: 10px;

    &:last-child {
      margin-right: 0;
    }
  }
}

/* 表格样式优化 - 参考ReservationList.vue */
.el-table {
  border: 1px solid #ebeef5;
  border-radius: 4px;

  th {
    background-color: #f5f7fa;
    color: #606266;
    font-weight: 600;
  }

  td {
    border-bottom: 1px solid #ebeef5;
  }

  &--striped .el-table__body tr.el-table__row--striped td {
    background-color: #fafafa;
  }
}

/* 操作按钮样式 - 参考ReservationList.vue */
.el-table .el-button--text {
  padding: 0;
  margin-right: 8px;

  &:last-child {
    margin-right: 0;
  }
}

/* 分页样式 */
.el-pagination {
  margin-top: 20px;
  text-align: right;
}

/* Tab样式优化 - 参考ReservationList.vue */
.el-tabs {
  &__header {
    margin-bottom: 20px;
  }

  &__item {
    font-weight: 500;
    color: #606266;

    &.is-active {
      font-weight: 600;
      color: #409eff;
    }

    &:hover {
      color: #409eff;
    }
  }
}
/* 数据看板容器 - 参考ReservationList.vue */
.dashboard-container {
}

/* 标签样式优化 - 参考ReservationList.vue */
.el-tag {
  border-radius: 4px;
}

/* 加载状态样式 */
.el-loading-mask {
  background-color: rgba(255, 255, 255, 0.9);
}
.el-select{
  width: 100%;
}
</style>