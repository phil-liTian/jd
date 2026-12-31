<template>
  <div class="bi-container">
    <el-table
      v-if="loadCompleted"
      :data="projectShowList"
      :infinite-scroll-distance="infinitescroll"
      v-el-table-infinite-scroll="loadMore"
      max-height="600"
      class="my-custom-table"
      border
      :key="tableKey"
    >
      <el-table-column label="访问项目" prop="name">
        <template slot-scope="scope">{{ scope.row.name }} {{ scope.row.projectID > 0 ? `(${scope.row.projectID})` : '' }} </template>
      </el-table-column>
      <el-table-column min-width="120">
        <template slot="header" slot-scope="scope">
          <span>{{ 'BI 数据面板权限' }}</span>
        </template>
        <template slot-scope="scope">
          <viewData :key="scope.row.key" :view-data.sync="scope.row.pageAccessPermissions" category="dashboard" :projectID="scope.row.projectID" />
        </template>
      </el-table-column>
      <el-table-column min-width="120">
        <template slot="header" slot-scope="scope">
          <span>
            BI 数据 (事件) 权限
          </span>
        </template>
        <template slot-scope="scope">
          <viewData :key="scope.row.key" :view-data.sync="scope.row.behaviorEvents" category="event" :project-i-d="scope.row.projectID" :can-visit="true" />
        </template>
      </el-table-column>
      <el-table-column align="center" fixed="right" label="操作" min-width="60">
        <template slot-scope="scope">
          <el-button class="btns" type="text" @click="deleteProject(scope.row)">删除</el-button>
        </template>
      </el-table-column>
    </el-table>
    <div v-if="!isSuperAdmin" class="addUser-set">
      <addProjects
        :projects="projects"
        :checkedids="showProjects.map((x) => x.projectID)"
        :can-visit-all-project="canVisitAllProject"
        class="addbtn"
        @addProject="addProject"
      />
      <div
        v-if="showProjects.length > 0 && showProjects[0].projectID != -1 && showProjects.some((x) => x.pageAccessPermissions.canVisitAll)"
        class="set-btn set-time"
      >
        <el-button type="text" @click="datchChangeView = true">+批量修改</el-button>
      </div>
    </div>

    <!-- 批量修改 -->
    <el-dialog :close-on-click-modal="false" class="datch-alert" title="批量修改" append-to-body :visible.sync="datchChangeView">
      <div class="datch-main">
        <label>数据面板权限</label>
        <div class="datch-radio">
          <el-radio v-model="datchradio" label="1">全部数据面板（包括后续新增数据面板）</el-radio>
          <el-radio v-model="datchradio" label="2">部分数据面板</el-radio>
        </div>
      </div>
      <div slot="footer" class="dialog-footer">
        <el-button size="small" @click="datchChangeView = false">取 消</el-button>
        <el-button type="primary" size="small" @click="datchChange">确 定</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import _ from 'lodash'
import addProjects from './components/addProjects'
import viewData from './components/viewData'
import {
  getCanAllocateRoles,
  getUserDetail,
  postProjectList,
  postCanAllocateDashboardAndEvent,
  updateUser,
  addUser,
  getUserFromMp,
} from '@/api/mdmproject/index'
import { mapState } from 'vuex'

export default {
  name: 'BiView',
  components: {
    // 在这里注册需要的组件
    addProjects,
    viewData,
  },
  props: {
    userData: {
      type: Object,
      default() {
        return {}
      },
    },
    authSwitch: {
      type: Boolean,
      default: false,
    },
  },
  async created() {
    await this.init()
  },
  data() {
    return {
      editUser: { roles: [], name: '', realName: '', userType: '' },
      editUserID: this.$route.params.userID,
      roles: [],
      allroles: [],
      rules: {
        name: [
          {
            validator: function(rule, value, callback) {
              if (!value || value === '' || value.trim().length == 0) {
                return callback(new Error('请输入用户名称'))
              }
              callback()
            },
            required: true,
            message: '请输入用户名称',
            trigger: 'blur',
          },
        ],
      },
      defaultProps: {
        children: 'children',
        label: 'name',
      },
      canAssignedRoles: {
        commonRoles: [],
        projectRoles: [],
      },
      projects: [],
      showProjects: [],
      timer: null,
      key: 0,
      tableKey: 0,
      datchChangeView: false, //批量修改概览
      datchradio: '1',
      datchTime: '',
      loadCompleted: false,
      loading: false,
      showViewData: null,
      page: 1,
      loadmoreing: false,
      pageSize: 200,
      infinitescroll: 200,
    }
  },
  watch: {
    'userData.id': function() {
      console.log(this.userData.id)
      debugger
      this.init()
    },
    'userData.mallIdList': _.debounce(function() {
      this.getOwnProjects()
    }, 2000), // 2000毫秒即2秒
  },
  computed: {
    isSuperAdmin: function() {
      // if (this.canAssignedRoles && this.canAssignedRoles.commonRoles && this.editUser && this.editUser.roles) {
      //   var superAdmin = this.canAssignedRoles.commonRoles.find(x => x.name == 'SuperAdmin')
      //   if (superAdmin) {
      //     return this.editUser.roles.some(x => x == superAdmin.id)
      //   }
      // }
      return false
    },
    //宽度
    checkbox__label_with: function() {
      let maxWidth = 240
      let list = this.allroles.map((x) => {
        let width = this.getWordsWidth(x.name)
        x.isLgMaxWidth = width > maxWidth
        return width
      })
      let max = Math.max(...list)
      return max > maxWidth ? maxWidth + 'px' : max + 'px'
    },
    projectShowList: function() {
      return this.showProjects.slice(0, this.page * this.pageSize)
    },
    ...mapState({
      userInfo: (state) => state.userInfo,
      canVisitAllProject: (state) => state.userInfo && (state.userInfo.isSuperAdmin || (state.userInfo.projectIDs || []).includes(-1)),
    }),
  },
  methods: {
    clearList() {
      this.showProjects = []
    },
    testSaveData() {
      console.log(this.showProjects, '>>>>>>')
    },
    _click() {
      this.init()
    },
    async init() {
      if (this.userData.id) {
        this.editUserID = this.userData.id
      }
      this.loading = true
      try {
        await this.initdata()
        await this.getOwnProjects()
        if (this.editUserID) {
          console.log(111)
          await this.getCanAllocateDashboardAndEvent()
        }
        this.loadCompleted = true
        this.getCanAllocateRoles()
      } finally {
        this.loading = false
      }
    },

    async loadMore() {
      if (this.loadmoreing) return
      console.log('loadMore')
      await this.getCanAllocateDashboardAndEvent()
      this.infinitescroll = this.infinitescroll + 50
      this.page++
    },
    //获取文字宽度
    getWordsWidth: (v) => {
      let $span = document.createElement('span')
      document.body.appendChild($span)
      $span.innerText = v
      let w = $span.offsetWidth + 15
      document.body.removeChild($span)
      return w
    },

    async getUser() {
      this.editUser.realName = ''
      console.log(this.userData)
      // if (this.editUser.name) {
      //   let res = await getUserFromMp(this.editUser.name)
      //   if (res.data == null || res.data.userID == 0) {
      //     this.$message.error('用户账号不存在')
      //     return
      //   }
      //   this.editUser.userID = res.data.userID
      //   this.editUser.realName = res.data.realName
      //   this.editUser.userType = this.toUserType(res.data.cmsUserType)
      //   this.editUser.cmsUserType = res.data.cmsUserType
      // }
      this.editUser.userID = this.userData.id
      this.editUser.realName = this.userData.realName
      this.editUser.userType = this.toUserType(this.userData.userType)
      this.editUser.cmsUserType = this.userData.userType
    },

    toUserType(cmsUserType) {
      switch (cmsUserType) {
        case 'InnerUser':
          return '内部用户'
        case 'MallUser':
          return '单项目用户'
        case 'ShopUser':
          return '单商户用户'
        case 'GroupMallUser':
          return '多项目用户'
        case 'GroupShopUser':
          return '连锁商户用户'
        case 'OperatingUser':
          return '运营用户'
        case 'SupplierUser':
          return '供应商'
        case 'MallGroupUser':
          return '集团用户'
        default:
          return ''
      }
    },

    async initdata() {
      let self = this
      if (self.editUserID) {
        let res = await getUserDetail(self.editUserID)
        self.editUser = res.data
        self.$emit('user-detail-change', self.editUser)
        let res2 = await getUserFromMp(self.editUser.name)
        self.editUser.realName = res2.data.realName
        self.editUser.userType = self.toUserType(res2.data.cmsUserType)
        self.editUser.cmsUserType = res2.data.cmsUserType
      }
    },

    async getOwnProjects() {
      let self = this
      let res = await postProjectList(self.userData.mallIdList)
      self.projects = res.data.filter((x) => x.id != 1)

      if (!this.editUserID) return
      var showProjects = JSON.parse(JSON.stringify(self.editUser.projects)).filter((x) => self.projects.some((y) => y.id == x.projectID) || x.projectID == -1)
      showProjects.forEach((x) => {
        x.key = 0
        x.pageAccessPermissions.tree = []
        x.pageAccessPermissions.ids = []
        x.pageAccessPermissions.checkedall = x.pageAccessPermissions.visitAll
        x.pageAccessPermissions.canVisitAll = x.pageAccessPermissions.visitAll

        x.name = self.projects.find((p) => p.id == x.projectID)?.name || ''

        x.behaviorEvents = {
          tree: [],
          ids: [],
          checkedall: x.behaviorEvents.visitAll,
          canVisitAll: x.behaviorEvents.visitAll,
          visitAll: x.behaviorEvents.visitAll,
          dashboards: x.behaviorEvents.events,
        }
      })
      self.showProjects = showProjects
    },

    async getCanAllocateDashboardAndEvent() {
      let self = this
      let params = {
        UserID: self.editUserID,
        ProjectIDs: self.showProjects
          .filter((x) => !x.loaded)
          .map((x) => x.projectID)
          .slice(0, self.pageSize),
      }
      if (params.ProjectIDs.length == 0) return
      self.loadmoreing = true
      let res = await postCanAllocateDashboardAndEvent(params)
      let showProjects = self.showProjects

      for (let i = 0; i < showProjects.length; i++) {
        let x = showProjects[i]
        if (x.loaded) continue

        x.key = x.key + 1
        x.name = x.projectID == -1 ? '全部项目' : self.projects.find((p) => p.id == x.projectID).name
        if (x.projectID == -1) {
          x.loaded = true
          x.pageAccessPermissions.visitAll = true
          x.pageAccessPermissions.canVisitAll = true
          x.pageAccessPermissions.checkedall = true
          x.pageAccessPermissions.ids = []

          x.behaviorEvents.visitAll = true
          x.behaviorEvents.canVisitAll = true
          x.behaviorEvents.checkedall = true
          x.behaviorEvents.ids = []
        } else {
          let item = res.data.find((p) => p.projectID == x.projectID)
          if (!item) continue
          if (x.isNew) {
            //新增项目默认可选择全部
            x.pageAccessPermissions.visitAll = item.allocatePage.canVisitAll
            x.behaviorEvents.visitAll = item.allocateEvent.canVisitAll
          }
          x.loaded = true
          x.pageAccessPermissions.tree = item.allocatePage.tree
          x.pageAccessPermissions.canVisitAll = item.allocatePage.canVisitAll

          x.behaviorEvents.canVisitAll = item.allocateEvent.canVisitAll
          x.behaviorEvents.tree = item.allocateEvent.tree.map((x) => {
            return {
              id: x.eventGroupID,
              name: x.eventGroupName,
              isFolder: true,
              children: x.events.map((e) => {
                return {
                  id: e.eventID,
                  name: e.eventName,
                  isFolder: false,
                }
              }),
            }
          })
        }
      }
      self.showProjects = showProjects
      self.loadmoreing = true
    },

    async getCanAllocateRoles() {
      let self = this
      let res = await getCanAllocateRoles()
      let roleList = res.data
      roleList.sort((a, b) => a.name.localeCompare(b.name))
      self.allroles.push(...roleList)
      let projectRoles = roleList.filter((x) => x.projectID != -1 && x.projectID != 1) || []
      self.canAssignedRoles.commonRoles = roleList.filter((x) => x.projectID == -1) || []
      let projectIds = new Set(projectRoles.map((x) => x.projectID))
      let arr = []
      projectIds.forEach((x) => {
        let roles = projectRoles.filter((p) => p.projectID == x)
        arr.push({ projectID: x, roles: roles })
      })
      self.canAssignedRoles.projectRoles = arr
      self.initRoles()
    },

    onChangeRole(row) {
      if (row.checked) {
        this.editUser.roles.push(row.id)
      } else {
        let i = this.editUser.roles.findIndex((x) => x == row.id)
        if (i > -1) this.editUser.roles.splice(i, 1)
      }
      if (this.isSuperAdmin) {
        this.showProjects = []
      }
    },

    async addProject(idlist) {
      this.loading = true
      this.showProjects = this.showProjects.filter((x) => idlist.some((y) => y == x.projectID))
      let newIds = idlist.filter((x) => !this.showProjects.some((y) => y.projectID == x))
      let projects = newIds.map((x) => {
        let project = {
          projectID: x,
          pageAccessPermissions: {
            visitAll: true,
            canVisitAll: true,
            checkedall: true,
            ids: [],
          },
          behaviorEvents: {
            visitAll: true,
            canVisitAll: true,
            checkedall: true,
            ids: [],
          },
          loaded: false,
          isNew: true,
          key: 1,
        }
        project.name = x == -1 ? '全部项目' : this.projects.find((p) => p.id == x).name
        return project
      })
      this.showProjects.push(...projects)
      await this.getCanAllocateDashboardAndEvent()
      this.page = 1
      this.infinitescroll = 200
      if (newIds.length > 0) {
        this.initRoles()
      }
      this.loading = false
    },

    deleteProject(row) {
      this.$confirm(`确定要删除项目：${row.name} 吗?`, '确认', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      })
        .then(async () => {
          let i = this.showProjects.findIndex((x) => x.projectID == row.projectID)
          if (i > -1) {
            this.showProjects.splice(i, 1)
          }
          this.initRoles()
          this.tableKey += 1
        })
        .catch(() => {})
    },

    initRoles() {
      let roles = []
      if (this.canAssignedRoles.commonRoles.length > 0) {
        roles.push({
          projectID: -1,
          projectName: '全部项目(包括后续新增项目)',
          list: this.canAssignedRoles.commonRoles,
        })
      }
      if (this.showProjects.some((x) => x.projectID == -1)) {
        this.canAssignedRoles.projectRoles.forEach((item) => {
          var project = this.projects.find((p) => p.id == item.projectID)
          roles.push({
            projectID: item.projectID,
            projectName: project.name + '(' + item.projectID + ')',
            list: item.roles,
          })
        })
      } else {
        this.showProjects.forEach((x) => {
          var item = this.canAssignedRoles.projectRoles.find((p) => p.projectID == x.projectID)
          if (item) {
            var project = this.projects.find((p) => p.id == x.projectID)
            roles.push({
              projectID: x.projectID,
              projectName: project.name + '(' + x.projectID + ')',
              list: item.roles,
            })
          }
        })
      }
      if (this.editUser && this.editUser.roles) {
        roles.forEach((role) => {
          role.list.forEach((x) => {
            let checked = this.editUser.roles.some((y) => y == x.id)
            this.$set(x, 'checked', checked)
          })
        })
      }
      this.roles = roles
    },

    cancel() {
      this.$router.push({ path: `${BI_config.manageProxy}/manage/permissions/users` })
    },

    createViewData(viewData) {
      let new1 = { visitAll: viewData.visitAll, dashboards: viewData.dashboards, folders: viewData.folders }
      let list = []
      if (viewData.tree) {
        viewData.tree.forEach((t) => {
          list.push(t)
          if (t.children) list.push(...t.children)
        })
      }
      new1.dashboards = viewData.ids.filter((x) => list.some((y) => !y.isFolder && y.id == x))
      new1.folders = viewData.ids.filter((x) => list.some((y) => y.isFolder && y.id == x))
      return new1
    },

    datchChange() {
      this.showProjects.forEach((x) => {
        x.pageAccessPermissions.visitAll = this.datchradio == 1 && x.pageAccessPermissions.canVisitAll
      })
      this.showProjects = JSON.parse(JSON.stringify(this.showProjects))
      this.datchChangeView = false
    },

    async save(formName) {
      let self = this

      if (!this.authSwitch) {
        this.showProjects = []
      }

      self.editUser.roles = this.roles
        .map((x) => x.list)
        .flat()
        .filter((x) => x.checked)
        .map((x) => x.id)
      self.editUser.projects = this.showProjects.map((x) => {
        let item = {
          needRemedies: !x.loaded,
          projectID: x.projectID,
          pageAccessPermissions: { visitAll: false, dashboards: [], folders: [] },
          behaviorEvents: { visitAll: false, events: [] },
        }
        if (x.behaviorEvents.visitAll) {
          item.behaviorEvents.visitAll = true
        } else {
          let list = []
          x.behaviorEvents.tree.forEach((t) => {
            if (t.children) list.push(...t.children)
          })
          item.behaviorEvents.events = x.behaviorEvents.ids.filter((x) => list.some((y) => !y.isFolder && y.id == x))
        }
        if (x.pageAccessPermissions.visitAll) {
          item.pageAccessPermissions.visitAll = true
        } else {
          item.pageAccessPermissions = this.createViewData(x.pageAccessPermissions)
        }
        return item
      })
      self.editUser.name = self.editUser.name.trim()
      if (!self.editUser.userID) {
        this.$message.error('用户账号不存在')
        return
      }
      self.loading = true
      try {
        if (this.editUserID) {
          await updateUser(self.editUser)
        } else {
          await addUser(self.editUser)
        }
      } finally {
        self.loading = false
      }
      // this.$message.success('保存成功')
      console.log('bi save ok')
    },
  },
  mounted() {},
}
</script>

<style lang="scss" scoped>
.addUser-set {
  display: flex;
  align-items: center;

  .set-btn {
    margin-left: 10px;
  }
}
::v-deep .my-custom-table {
  /* 设置最小高度和最大高度 */
  min-height: 250px;
  .el-table__body-wrapper {
    height: auto !important;
  }
}
</style>
<style lang="scss">
//批量弹框
.datch-alert {
  .el-dialog {
    width: 600px;
    .datch-main {
      > label {
        float: left;
        line-height: 30px;
      }
      .el-date-editor {
        margin-left: 10px;
      }
      .datch-radio {
        display: inline-block;
        width: 300px;
        margin-left: 20px;
        .el-radio {
          display: block;
          margin-left: 0;
          line-height: 30px;
        }
      }
    }
  }
}
</style>
