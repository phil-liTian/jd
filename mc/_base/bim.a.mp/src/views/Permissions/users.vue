<template>
  <div @click="isOpen = false" v-loading.fullscreen.lock="loading" element-loading-background="rgba(0, 0, 0, 0.8)">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>用户列表</h1>
      </div>
      <div class="page-main users">
        <div class="rows">
          <div class="search">
            <el-input
              v-model="searchParam.keywords"
              class="keyword"
              clearable
              size="large"
              prefix-icon="el-icon-search"
              placeholder="请输入关键字"
              @input="onInput"
            />
          </div>
          <el-button v-if="$commJs._point('后台_用户管理_新增')" type="primary" class="addbtn" size="large" @click="addUser()">+新增用户</el-button>
          <el-popover v-if="$commJs._point('BIM_F0050')" ref="all" placement="bottom-start" :width="getAllExportPopWidth()" trigger="click">
            <div class="pop_btn">
              <div>
                <el-button type="text" :class="[all_permission_export_status == '' ? 'c_btn' : 'c_d_btn']" @click="onExportAllpermissions"
                  >所有用户权限</el-button
                >
                <span v-if="all_permission_export_status == 'Queued' || all_permission_export_status == 'Executing'" style="color: red;margin-left: 5px;"
                  >(异步执行中)</span
                >
                <span v-if="all_permission_export_status == 'Success'" style="margin-left: 5px;">(</span>
                <span v-if="all_permission_export_status == 'Success'">点击</span>
                <span v-if="all_permission_export_status == 'Success'" style="margin-left: 5px;color: #409eff;cursor: pointer;" @click="downAllPermissionFile()"
                  >下载</span
                >
                <span v-if="all_permission_export_status == 'Success'">)</span>
              </div>
              <div>
                <el-button type="text" :class="[all_dashboard_export_status == '' ? 'c_btn' : 'c_d_btn']" @click="onExportAlldashboard"
                  >所有用户可见报表</el-button
                >
                <span v-if="all_dashboard_export_status == 'Queued' || all_dashboard_export_status == 'Executing'" style="color: red;margin-left: 5px;"
                  >(异步执行中)</span
                >
                <span v-if="all_dashboard_export_status == 'Success'" style="margin-left: 5px;">(</span>
                <span v-if="all_dashboard_export_status == 'Success'">点击</span>
                <span
                  v-if="all_dashboard_export_status == 'Success'"
                  style="margin-left: 5px;color: #409eff;cursor: pointer;"
                  @click="downAllDashboardFileFile()"
                  >下载</span
                >
                <span v-if="all_dashboard_export_status == 'Success'">)</span>
              </div>
            </div>
            <el-button slot="reference" type="text">一键导出</el-button>
          </el-popover>
        </div>
        <el-table :data="userList" style="width: 100%">
          <el-table-column label="用户ID" prop="id" width="200" />
          <el-table-column label="用户账号" prop="name" />
          <el-table-column label="真实姓名" prop="realName" />
          <el-table-column v-if="$EnvIsMallcoo" label="账户类型" prop="userType" />
          <el-table-column label="更新人" width="200" prop="updater" />
          <el-table-column label="更新时间" width="200" prop="updateTime" />
          <el-table-column align="center" fixed="right" label="操作" width="140">
            <template slot-scope="scope">
              <el-button
                v-if="userInfo && scope.row.id != userInfo.id && $commJs._point('后台_用户管理_编辑')"
                class="btns"
                type="text"
                @click="editUser(scope.row)"
                >编辑</el-button
              >
              <el-button
                v-if="userInfo && scope.row.id != userInfo.id && $commJs._point('后台_用户管理_删除')"
                class="btns"
                type="text"
                @click="deleteUser(scope.row)"
                >删除</el-button
              >
              <el-popover
                v-if="$commJs._point('BIM_F0050')"
                :ref="scope.row.id"
                :key="scope.row.id"
                placement="bottom-end"
                :width="getExportRolePopWidth(scope.row)"
                trigger="click"
              >
                <div class="pop_btn">
                  <div>
                    <el-button type="text" :class="[scope.row.permissionExportStatus == '' ? 'c_btn' : 'c_d_btn']" @click="onExportpermissions(scope.row)"
                      >用户权限</el-button
                    >
                    <span
                      v-if="scope.row.permissionExportStatus == 'Queued' || scope.row.permissionExportStatus == 'Executing'"
                      style="color: red;margin-left: 5px;"
                      >(异步执行中)</span
                    >
                    <span v-if="scope.row.permissionExportStatus == 'Success'" style="margin-left: 5px;">(</span>
                    <span v-if="scope.row.permissionExportStatus == 'Success'">点击</span>
                    <span
                      v-if="scope.row.permissionExportStatus == 'Success'"
                      style="margin-left: 5px;color: #409eff;cursor: pointer;"
                      @click="downPermissionFile(scope.row)"
                      >下载</span
                    >
                    <span v-if="scope.row.permissionExportStatus == 'Success'">)</span>
                  </div>
                  <div>
                    <el-button type="text" :class="[scope.row.dashboardExportStatus == '' ? 'c_btn' : 'c_d_btn']" @click="onExportdashboard(scope.row)"
                      >用户可见报表</el-button
                    >
                    <span
                      v-if="scope.row.dashboardExportStatus == 'Queued' || scope.row.dashboardExportStatus == 'Executing'"
                      style="color: red;margin-left: 5px;"
                      >(异步执行中)</span
                    >
                    <span v-if="scope.row.dashboardExportStatus == 'Success'" style="margin-left: 5px;">(</span>
                    <span v-if="scope.row.dashboardExportStatus == 'Success'">点击</span>
                    <span
                      v-if="scope.row.dashboardExportStatus == 'Success'"
                      style="margin-left: 5px;color: #409eff;cursor: pointer;"
                      @click="downDashboardFile(scope.row)"
                      >下载</span
                    >
                    <span v-if="scope.row.dashboardExportStatus == 'Success'">)</span>
                  </div>
                </div>
                <el-button slot="reference" style="margin-left: 8px;" type="text">导出</el-button>
              </el-popover>
            </template>
          </el-table-column>
        </el-table>
        <el-pagination
          small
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
</template>
<script>
import { mapState } from 'vuex'
import moment from 'moment'
import BI_config from '@/utils/config'
import {
  getUserList,
  getAllRoles,
  getAllProject,
  deleteUser,
  exportAllpermissions,
  exportpermissions,
  exportAlldashboard,
  exportdashboard,
  getAllPermissionExportTask,
} from '@/api/api'

export default {
  name: 'UserList',
  data() {
    return {
      searchParam: {
        keywords: '',
      },
      paging: {
        sizes: [10, 20, 30],
        size: 0,
        index: 1,
        total: 0,
      },
      userList: [],
      projects: [],
      roles: [],
      timer: null,
      loading: false,
      all_dashboard_export_status: '',
      all_dashboard_export_id: '',
      all_permission_export_status: '',
      all_permission_export_id: '',
      exportTasks: [],
      queryTaskTimer: null,
    }
  },
  computed: {
    ...mapState({
      userInfo: state => state.userInfo,
    }),
  },
  async created() {
    this.loading = true
    await this.getUsers()
    this.loading = false
  },
  methods: {
    onInput() {
      if (this.timer != null) clearTimeout(this.timer)
      var self = this
      this.timer = setTimeout(() => {
        self.onSearch()
      }, 1000)
    },

    async getExportTasks() {
      if (this.queryTaskTimer) clearTimeout(this.queryTaskTimer)
      let res = await getAllPermissionExportTask()
      if (res == null || res.data == null || res.data.length == 0) return
      this.exportTasks = res.data
      let all_permission_export = this.exportTasks.find(x => x.category == 'Permission' && x.all)
      if (all_permission_export) {
        this.all_permission_export_status = all_permission_export.status
        this.all_permission_export_id = all_permission_export.id
      }

      let all_dashboard_export = this.exportTasks.find(x => x.category == 'Dashboard' && x.all)
      if (all_dashboard_export) {
        this.all_dashboard_export_status = all_dashboard_export.status
        this.all_dashboard_export_id = all_dashboard_export.id
      }
      this.exportTasks
        .filter(x => !x.all)
        .forEach(x => {
          let user = this.userList.find(u => u.id == x.userID)
          if (user && x.category == 'Dashboard') {
            user.dashboardExportStatus = x.status
            user.dashboardExportID = x.id
          }
          if (user && x.category == 'Permission') {
            user.permissionExportStatus = x.status
            user.permissionExportID = x.id
          }
        })
      if (this.exportTasks.some(x => x.status == 'Queued' || x.status == 'Executing')) {
        let _this = this
        this.queryTaskTimer = setTimeout(() => {
          _this.getExportTasks()
        }, 10000)
      }
    },

    downAllPermissionFile() {
      let _this = this
      setTimeout(() => {
        _this.all_permission_export_status = ''
        _this.all_permission_export_id = ''
        _this.$refs['all'].doClose()
      }, 1000)
      let a = document.createElement('a')
      a.href = `${BI_config.bimapi}/user/download?id=` + this.all_permission_export_id
      document.body.appendChild(a)
      a.click()
      document.body.removeChild(a)
    },

    downAllDashboardFileFile() {
      let _this = this
      setTimeout(() => {
        _this.all_dashboard_export_status = ''
        _this.all_dashboard_export_id = ''
        _this.$refs['all'].doClose()
      }, 1000)
      let a = document.createElement('a')
      a.href = `${BI_config.bimapi}/user/download?id=` + this.all_dashboard_export_id
      document.body.appendChild(a)
      a.click()
      document.body.removeChild(a)
    },

    downPermissionFile(row) {
      let _this = this
      setTimeout(() => {
        row.permissionExportStatus = ''
        row.permissionExportID = ''
        _this.$refs[row.id].doClose()
      }, 1000)
      let a = document.createElement('a')
      a.href = `${BI_config.bimapi}/user/download?id=` + row.permissionExportID
      document.body.appendChild(a)
      a.click()
      document.body.removeChild(a)
    },

    downDashboardFile(row) {
      let _this = this
      setTimeout(() => {
        row.dashboardExportStatus = ''
        row.dashboardExportID = ''
        _this.$refs[row.id].doClose()
      }, 1000)
      let a = document.createElement('a')
      a.href = `${BI_config.bimapi}/user/download?id=` + row.dashboardExportID
      document.body.appendChild(a)
      a.click()
      document.body.removeChild(a)
    },

    getAllExportPopWidth() {
      if (['Queued', 'Executing'].includes(this.all_dashboard_export_status)) return 230
      if (['Queued', 'Executing'].includes(this.all_permission_export_status)) return 200
      if (this.all_dashboard_export_status == 'Success') return 220
      if (this.all_permission_export_status == 'Success') return 210

      return 160
    },

    getExportRolePopWidth(row) {
      if (['Queued', 'Executing'].includes(row.dashboardExportStatus)) return 205
      if (['Queued', 'Executing'].includes(row.permissionExportStatus)) return 195
      if (row.dashboardExportStatus == 'Success') return 205
      if (row.permissionExportStatus == 'Success') return 195

      return 150
    },

    async getAllRoles() {
      let res = await getAllRoles()
      this.roles = res.data
    },

    async getProjects() {
      let res = await getAllProject()
      if (!this.userInfo.isSuperAdmin) {
        this.projects = res.data.filter(x => x.id != 1)
      } else {
        this.projects = res.data
      }
    },

    onSearch() {
      this.paging.index = 1
      this.getUsers()
    },

    needRemind(expiryDate) {
      if (!expiryDate) return false

      return moment(expiryDate).add(-30, 'days') < moment()
    },

    async getUsers() {
      this.loading = true
      this.paging.size = this.paging.size || this.paging.sizes[0]
      var { keywords } = this.searchParam
      if (keywords) {
        keywords = keywords.trim()
      }

      var param = {
        keywords: keywords,
        paging: {
          index: this.paging.index - 1,
          size: this.paging.size,
        },
      }
      let res = await getUserList(param)
      res.data.list.forEach(user => {
        user.permissionExportStatus = ''
        user.permissionExportID = ''
        user.dashboardExportStatus = ''
        user.dashboardExportID = ''
        user.roleNames = this.roles.filter(x => user.roles.includes(x.id)).map(x => x.name)
        user.roleNames.sort((a, b) => a.localeCompare(b))
        user.projects = user.projects.filter(x => x.projectID != 1)
        if (user.projects.some(x => x.projectID == -1)) {
          let project = user.projects.find(x => x.projectID == -1)
          user.showProjects = [{ name: '全部项目', expiryDate: project.expiryDate, needRemind: this.needRemind(project.expiryDate) }]
        } else {
          user.showProjects = user.projects.map(x => {
            let project = this.projects.find(y => y.id == x.projectID)
            let projectName = project ? `${project.name}(${project.id})` : ''
            return { name: projectName, expiryDate: x.expiryDate, needRemind: this.needRemind(x.expiryDate) }
          })
        }
        switch (user.cmsUserType) {
          case 'InnerUser':
            user.userType = '集团用户'
            break
          case 'MallUser':
            user.userType = '项目用户'
          default:
            user.userType = ''
            break
        }
      })
      this.userList = res.data.list
      this.paging.total = res.data.paging.availCnt
      this.loading = false
      this.getExportTasks()
    },

    addUser() {
      this.$router.push({ path: `${BI_config.manageProxy}/manage/permissions/users/add` })
    },

    editUser(row) {
      window.open(`${BI_config.manageProxy}/manage/permissions/users/edit/${row.id}`)
    },

    handleSizeChange(size) {
      this.paging.size = size
      this.paging.index = 1
      this.getUsers()
    },

    handleCurrentChange(index) {
      this.paging.index = index
      this.getUsers()
    },

    async onExportAllpermissions() {
      await exportAllpermissions()
      let _this = this
      setTimeout(() => {
        _this.getExportTasks()
      }, 100)
    },

    async onExportAlldashboard() {
      await exportAlldashboard()
      let _this = this
      setTimeout(() => {
        _this.getExportTasks()
      }, 100)
    },

    async onExportdashboard(row) {
      await exportdashboard(row.id)
      let _this = this
      setTimeout(() => {
        _this.getExportTasks()
      }, 100)
    },

    async onExportpermissions(row) {
      await exportpermissions(row.id)
      let _this = this
      setTimeout(() => {
        _this.getExportTasks()
      }, 500)
    },
  },
}
</script>
<style lang="scss" scoped>
.users {
  .addbtn {
    margin-right: 20px;
  }
  .rows {
    display: flex;
    margin-bottom: 10px;
    .search {
      display: flex;
      flex: 1;
      justify-content: flex-start;
      align-items: center;
      .el-input {
        margin-right: 20px;
      }
      .keyword {
        width: 180px;
      }
    }
    .el-dropdown {
      margin-left: 19px !important;
    }
  }
  .opertir {
    margin-left: 6px !important;
  }
}
</style>
<style lang="scss">
.popover_box {
  display: flex;
  flex-wrap: wrap;
  margin-left: 30px;
  margin-bottom: 30px;
  max-height: 500px;
  overflow-y: auto;
  .role {
    width: 200px;
    line-height: 26px;
    margin-right: 34px;
    text-overflow: ellipsis;
    white-space: nowrap;
    overflow: hidden;
  }
}
.pop_btn {
  .c_btn {
    color: #606266 !important;
    &:hover {
      color: #409eff !important;
    }
  }
  .c_d_btn {
    color: #c0c4cc !important;
    cursor: text;
  }
}
</style>
