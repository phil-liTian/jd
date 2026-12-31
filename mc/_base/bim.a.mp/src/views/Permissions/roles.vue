<template>
  <div v-loading.fullscreen.lock="loading" element-loading-background="rgba(0, 0, 0, 0.8)">
    <div class="page-title">
      <h2>角色列表</h2>
    </div>
    <div class="page-main">
      <div class="page-search">
        <div v-if="$commJs._point('后台_角色管理_新增')" class="page-btn">
          <el-button type="primary" class="addbtn" size="small" @click="addRole()">+新增角色</el-button>
        </div>
        <el-popover
          v-if="$commJs._point('BIM_F0051')"
          ref="all"
          placement="bottom-start"
          :width="['Queued', 'Executing'].includes(all_role_export_status) ? '230px' : '150px'"
          trigger="click"
        >
          <div class="pop_btn">
            <div>
              <el-button type="text" :class="[all_role_export_status == '' ? 'c_btn' : 'c_d_btn']" @click="onExportAllRole">所有角色权限</el-button>
              <span v-if="['Queued', 'Executing'].includes(all_role_export_status)" style="color: red;margin-left: 5px;">(异步执行中)</span>
              <span v-if="all_role_export_status == 'Success'" style="margin-left: 5px;">(</span>
              <span v-if="all_role_export_status == 'Success'">点击</span>
              <span v-if="all_role_export_status == 'Success'" style="margin-left: 5px;color: #409eff;cursor: pointer;" @click="downAllRoleFile()">下载</span>
              <span v-if="all_role_export_status == 'Success'">)</span>
            </div>
          </div>
          <el-button slot="reference" type="text" :style="{ marginLeft: '19px' }">一键导出</el-button>
        </el-popover>
        <div class="search-r">
          <el-select v-model="projectType" clearable size="small" placeholder="适用项目" @change="onSearch()">
            <el-option key="1" label="通用角色" value="1" />
            <el-option key="2" label="项目角色" value="2" />
          </el-select>
          <el-input v-model="keyword" class="keyword" clearable size="small" placeholder="请输入角色、项目关键字" @input="onSearch()" />
        </div>
      </div>

      <el-table :data="roles" border style="width: 100%">
        <el-table-column label="角色ID" min-width="160" prop="id" />
        <el-table-column label="角色名称" min-width="150" prop="name" />
        <el-table-column label="角色描述" min-width="120" prop="desc" />
        <el-table-column label="适用项目" min-width="120" prop="projectName" />
        <el-table-column label="更新人" min-width="120" prop="updater" />
        <el-table-column label="更新时间" width="175" prop="updateTime" />
        <el-table-column align="center" fixed="right" label="操作" min-width="110">
          <template slot-scope="scope">
            <el-button class="btns" type="text" @click="editRole(scope.row)">{{ canEdit(scope.row.projectID) ? '编辑' : '查看' }}</el-button>
            <el-button v-if="canDelete(scope.row.projectID)" class="btns" type="text" @click="deleteRole(scope.row)">删除</el-button>
            <el-popover
              v-if="$commJs._point('BIM_F0051')"
              :ref="scope.row.id"
              :key="scope.row.id"
              placement="bottom-end"
              :popper-class="getExportRolePopClass(scope.row)"
              trigger="click"
            >
              <div class="pop_btn">
                <div>
                  <el-button type="text" :class="[scope.row.exportStatus == '' ? 'c_btn' : 'c_d_btn']" @click="onExportRole(scope.row)">角色权限</el-button>
                  <span v-if="['Queued', 'Executing'].includes(scope.row.exportStatus)" style="color: red;margin-left: 5px;">(异步执行中)</span>
                  <span v-if="scope.row.exportStatus == 'Success'" style="margin-left: 5px;">(</span>
                  <span v-if="scope.row.exportStatus == 'Success'">点击</span>
                  <span v-if="scope.row.exportStatus == 'Success'" style="margin-left: 5px;color: #409eff;cursor: pointer;" @click="downRoleFile(scope.row)"
                    >下载</span
                  >
                  <span v-if="scope.row.exportStatus == 'Success'">)</span>
                </div>
              </div>
              <el-button slot="reference" style="margin-left: 8px;" type="text">导出</el-button>
            </el-popover>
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
</template>
<script>
import { mapState } from 'vuex'
import BI_config from '@/utils/config'
import { getCanAllocateRoles, deleteRole, getProjectList, exportallrolepoint, getAllRoleExportTask, exportrolepoint } from '@/api/api'
export default {
  name: 'RoleList',
  data() {
    return {
      keyword: '',
      paging: {
        sizes: [10, 20, 30],
        size: 0,
        index: 1,
        total: 0,
      },
      projectType: '',
      roles: [],
      originRoles: [],
      projects: [],
      loading: true,
      all_role_export_status: '',
      all_role_export_id: '',
      timer: null,
      exportTasks: [],
    }
  },
  computed: {
    ...mapState({
      userInfo: state => state.userInfo,
    }),
  },
  async created() {
    this.loading = true
    this.paging.size = this.paging.sizes[0]
    await this.getProjects()
    // await this.allRoles()
    await this.getExportTasks()
    this.loading = false
  },
  methods: {
    async onExportAllRole() {
      await exportallrolepoint()
      let _this = this
      setTimeout(() => {
        _this.getExportTasks()
      }, 100)
    },

    async onExportRole(row) {
      await exportrolepoint(row.id)
      let _this = this
      setTimeout(() => {
        _this.getExportTasks()
      }, 100)
    },

    downAllRoleFile() {
      let _this = this
      setTimeout(() => {
        _this.all_role_export_status = ''
        _this.all_role_export_id = ''
        _this.$refs['all'].doClose()
      }, 1000)
      window.location.href = `${BI_config.bimapi}/user/download?id=` + this.all_role_export_id
    },

    downRoleFile(row) {
      let _this = this
      setTimeout(() => {
        row.exportStatus = ''
        row.exportID = ''
        _this.$refs[row.id].doClose()
      }, 1000)
      window.location.href = `${BI_config.bimapi}/user/download?id=` + row.exportID
    },

    async getExportTasks() {
      if (this.timer) clearTimeout(this.timer)
      let res = await getAllRoleExportTask()
      if (res == null || res.data == null || res.data.length == 0) return
      this.exportTasks = res.data
      let all_role_export = this.exportTasks.find(x => x.category == 'Role' && x.all)
      if (all_role_export) {
        this.all_role_export_status = all_role_export.status
        this.all_role_export_id = all_role_export.id
      }
      this.exportTasks
        .filter(x => !x.all)
        .forEach(x => {
          let role = this.originRoles.find(u => u.id == x.roleID)
          if (role) {
            role.exportStatus = x.status
            role.exportID = x.id
          }
        })
      if (this.exportTasks.some(x => x.status == 'Queued' || x.status == 'Executing')) {
        let _this = this
        this.timer = setTimeout(() => {
          _this.getExportTasks()
        }, 10000)
      }
    },

    canEdit(projectID) {
      if (this.userInfo.isSuperAdmin) {
        return true
      }
      if (projectID == -1) {
        return false
      }
      return this.$commJs._point('后台_角色管理_编辑')
    },

    async getProjects() {
      let res = await getProjectList()
      this.projects = res.data
    },

    canDelete(projectID) {
      if (this.userInfo.isSuperAdmin) {
        return true
      }
      if (projectID == -1) {
        return false
      }
      return this.$commJs._point('后台_角色管理_删除')
    },

    addRole() {
      this.$router.push({ path: `${BI_config.manageProxy}/manage/permissions/roles/add` })
    },

    editRole(row) {
      window.open(`${BI_config.manageProxy}/manage/permissions/roles/edit/${row.id}`)
    },

    deleteRole(row) {
      this.$confirm(`确定要删除角色：${row.name} 吗?`, '确认', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      })
        .then(async () => {
          await deleteRole(row.id)
          this.$message.success('删除成功')
          this.paging.index = 1
          // this.allRoles()
        })
        .catch(() => {})
    },

    onSearch() {
      this.paging.index = 1
      this.pagingRoles()
    },

    async allRoles() {
      let res = await getCanAllocateRoles()
      res.data.forEach(role => {
        role.exportStatus = ''
        role.exportID = ''
        if (role.projectID == -1) {
          role.projectName = '通用'
        } else {
          let project = this.projects.find(x => x.id == role.projectID)
          if (project) {
            role.projectName = project.name
          }
        }
      })
      this.originRoles = res.data
      this.originRoles.forEach(role => {
        role.exportStatus = ''
        role.exportID = ''
      })
      this.pagingRoles()
    },

    pagingRoles() {
      let list = this.originRoles
      if (this.keyword) {
        let keyword = this.keyword.trim()
        list = list.filter(x => (x.projectName && x.projectName.includes(keyword)) || (x.name && x.name.includes(keyword)) || x.id == keyword)
      }
      if (this.projectType) {
        if (this.projectType == 1) {
          list = list.filter(x => x.projectID == -1)
        }
        if (this.projectType == 2) {
          list = list.filter(x => x.projectID != -1)
        }
      }
      this.paging.total = list.length
      this.roles = list.slice((this.paging.index - 1) * this.paging.size, this.paging.index * this.paging.size)
    },

    handleSizeChange(size) {
      this.paging.size = size
      this.paging.index = 1
      this.pagingRoles()
    },

    handleCurrentChange(index) {
      this.paging.index = index
      this.pagingRoles()
    },
    getExportRolePopClass(row) {
      if (!row.exportStatus) return 'r_normal'

      if (row.exportStatus == 'Success') return 'r_down'

      return 'r_exe'
    },
  },
}
</script>
<style lang="scss" scoped>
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
<style lang="scss">
.r_down {
  width: 160px !important;
}
.r_exe {
  width: 169px !important;
}
.r_normal {
  min-width: 100px !important;
  width: 100px !important;
}
</style>
