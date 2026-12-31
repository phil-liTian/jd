<template>
  <div v-if="editUser" style="z-index:100" v-loading.fullscreen.lock="loading" class="user mg-box" element-loading-background="rgba(0, 0, 0, 0.8)">
    <div class="mg-tit-bar">
      <h1>编辑用户</h1>
    </div>
    <div class="page-main edit">
      <div class="userForm">
        <el-form ref="userForm" :model="editUser">
          <el-form-item label="用户账号" prop="name">
            <el-input v-model="editUser.name" size="small" :disabled="!!userID" />
          </el-form-item>
          <el-form-item label="真实姓名" prop="realName">
            <el-input v-model="editUser.realName" size="small" disabled />
          </el-form-item>
          <el-form-item label="账户类型" prop="userType">
            <el-input v-model="editUser.userType" size="small" disabled />
          </el-form-item>
          <el-form-item label="选择项目" prop="projects" class="projects_item">
            <el-table v-if="loadCompleted" :data="showProjects" v-el-table-infinite-scroll="loadMore" max-height="600" border :key="tableKey">
              <el-table-column label="访问项目" prop="projectName">
                <template slot-scope="scope">{{ scope.row.projectName }} {{ scope.row.projectID > 0 ? `(${scope.row.projectID})` : '' }} </template>
              </el-table-column>
              <el-table-column min-width="120">
                <template slot="header" slot-scope="scope">
                  <span>{{ 'BI 数据看板权限' }}</span>
                </template>
                <template slot-scope="scope">
                  <viewData :view-data.sync="scope.row.pageAccessPermissions" category="dashboard" :projectID="scope.row.projectID" />
                </template>
              </el-table-column>
              <el-table-column min-width="120">
                <template slot="header" slot-scope="scope">
                  <span>
                    BI 数据 (事件) 权限
                  </span>
                </template>
                <template slot-scope="scope">
                  <viewData :view-data.sync="scope.row.behaviorEvents" category="event" :project-i-d="scope.row.projectID" :can-visit="true" />
                </template>
              </el-table-column>
            </el-table>
          </el-form-item>
        </el-form>
      </div>
    </div>
    <div class="footerbtn">
      <el-button size="small" @click="cancel()">返 回</el-button>
      <el-button v-if="!(userInfo.id == userID || editUser.cmsUserType == 'InnerUser')" type="primary" size="small" @click="save('userForm')">保 存</el-button>
    </div>
  </div>
</template>
<script>
import { mapState } from 'vuex'
import viewData from './viewData'
import BI_config from '@/utils/config'
import { getUserDetail, postCanAllocateDashboardAndEvent, updateUser } from './../../api/api'
export default {
  name: 'EditOrAddUser',
  components: { viewData },
  data() {
    return {
      userID: this.$route.params.userID,
      editUser: { cmsUserType: '' },
      showProjects: [],
      tableKey: 0,
      datchChangeView: false, //批量修改概览
      datchradio: '1',
      loadCompleted: false,
      loading: false,
      showViewData: null,
      page: 1,
    }
  },
  computed: {
    ...mapState({
      userInfo: state => state.userInfo,
    }),
    //宽度
    checkbox__label_with: function() {
      let maxWidth = 240
      let list = this.allroles.map(x => {
        let width = this.getWordsWidth(x.name)
        x.isLgMaxWidth = width > maxWidth
        return width
      })
      let max = Math.max(...list)
      return max > maxWidth ? maxWidth + 'px' : max + 'px'
    },
  },
  async created() {
    this.page = 1
    this.loading = true
    await this.getUser()
    await this.getCanAllocateDashboardAndEvent()
    this.loadCompleted = true
    this.loading = false
  },
  methods: {
    loadMore() {
      this.page++
    },
    //获取文字宽度
    getWordsWidth: v => {
      let $span = document.createElement('span')
      document.body.appendChild($span)
      $span.innerText = v
      let w = $span.offsetWidth + 15
      document.body.removeChild($span)
      return w
    },

    async getUser() {
      let res = await getUserDetail(this.userID)
      Object.assign(this.editUser, res.data)
      this.editUser.userType = this.toUserType(res.data.cmsUserType)
      let showProjects = JSON.parse(JSON.stringify(this.editUser.projects))
      showProjects.forEach(x => {
        if (x.projectID == -1) {
          x.projectName = '全部项目'
        }
        x.pageAccessPermissions.tree = []
        x.pageAccessPermissions.ids = []
        x.pageAccessPermissions.checkedall = x.pageAccessPermissions.visitAll
        x.pageAccessPermissions.canVisitAll = x.pageAccessPermissions.visitAll

        x.behaviorEvents = {
          tree: [],
          ids: [],
          checkedall: x.behaviorEvents.visitAll,
          canVisitAll: x.behaviorEvents.visitAll,
          visitAll: x.behaviorEvents.visitAll,
          dashboards: x.behaviorEvents.events,
        }
      })
      this.showProjects = showProjects
    },

    toUserType(cmsUserType) {
      switch (cmsUserType) {
        case 'InnerUser':
          return '集团用户'
        case 'MallUser':
          return '项目用户'
        default:
          return ''
      }
    },

    async getCanAllocateDashboardAndEvent() {
      let self = this
      if (self.editUser.projects.some(x => x.projectID == -1)) return
      let res = await postCanAllocateDashboardAndEvent({ userID: self.userID, projectIDs: this.showProjects.map(x => x.projectID) })
      let projectIDs = res.data.map(x => x.projectID)
      let showProjects = self.showProjects.filter(x => projectIDs.includes(x.projectID))
      showProjects.forEach(x => {
        let item = res.data.find(p => p.projectID == x.projectID)
        x.projectName = item.projectName
        x.pageAccessPermissions.tree = item.allocatePage.tree
        x.pageAccessPermissions.canVisitAll = item.allocatePage.canVisitAll

        x.behaviorEvents.tree = item.allocateEvent.tree.map(x => {
          return {
            id: x.eventGroupID,
            name: x.eventGroupName,
            isFolder: true,
            children: x.events.map(e => {
              return {
                id: e.eventID,
                name: e.eventName,
                isFolder: false,
              }
            }),
          }
        })
        x.behaviorEvents.canVisitAll = item.allocateEvent.canVisitAll
      })
      self.showProjects = showProjects
    },

    cancel() {
      let url = `${BI_config.pmsnUrl}/account/list`
      window.location.href = url
    },

    createViewData(viewData) {
      let new1 = { visitAll: viewData.visitAll, dashboards: viewData.dashboards, folders: viewData.folders }
      let list = []
      viewData.tree.forEach(t => {
        list.push(t)
        if (t.children) list.push(...t.children)
      })
      new1.dashboards = viewData.ids.filter(x => list.some(y => !y.isFolder && y.id == x))
      new1.folders = viewData.ids.filter(x => list.some(y => y.isFolder && y.id == x))
      return new1
    },

    async save(formName) {
      let self = this
      let projects = this.showProjects.map(x => {
        let item = {
          projectID: x.projectID,
          pageAccessPermissions: { visitAll: false, dashboards: [], folders: [] },
          behaviorEvents: { visitAll: false, events: [] },
        }
        if (x.behaviorEvents.visitAll) {
          item.behaviorEvents.visitAll = true
        } else {
          let list = []
          x.behaviorEvents.tree.forEach(t => {
            if (t.children) list.push(...t.children)
          })
          item.behaviorEvents.events = x.behaviorEvents.ids.filter(x => list.some(y => !y.isFolder && y.id == x))
        }
        if (x.pageAccessPermissions.visitAll) {
          item.pageAccessPermissions.visitAll = true
        } else {
          item.pageAccessPermissions = this.createViewData(x.pageAccessPermissions)
        }
        return item
      })
      self.loading = true
      await updateUser({ userID: self.userID, projects })
      this.$message.success('保存成功')
      this.$router.push({ path: `${BI_config.manageProxy}/manage/permissions/users` })
    },
  },
}
</script>
<style lang="scss" scoped>
.page-main {
  margin-bottom: 24px;
}
.footerbtn {
  margin-top: 300px;
  padding-top: 300px;
  width: calc(100% - 280px);
  position: fixed;
  bottom: 0;
  z-index: 99;
  text-align: center;
  padding: 9px 5px;
  background-color: #fff;
  border-top: 1px solid rgba(170, 170, 170, 0.3);
  transition: bottom 0.3s ease 0s;
  box-shadow: 0 0 8px 0 rgb(136 152 170 / 15%);
}
</style>
<style lang="scss">
.userForm {
  .el-form > .el-form-item {
    display: -webkit-box;
    > .el-form-item__label {
      width: 142px;
      &::after {
        content: ':';
      }
    }
    > .el-form-item__content {
      flex: 1;
      .el-input {
        width: 200px;
      }
    }
  }
  .addUser-set {
    display: flex;
    margin-top: 15px;
    line-height: 20px;
    .addbtn {
      margin-right: 15px;
    }
    .set-btn {
      display: inline-block;
      font-size: 14px;
      margin-right: 10px;
      cursor: pointer;
      position: relative;
      .el-button {
        line-height: 20px;
      }
      &.set-time {
        padding-right: 50px;
        &:hover {
          ul {
            display: block;
          }
        }
      }
      ul {
        position: absolute;
        top: 0;
        right: -65px;
        z-index: 22;
        display: none;
        border-bottom: 1px solid #ebeef5;
        background: #fff;
        li {
          border: 1px solid #ebeef5;
          border-bottom: none;
          padding: 0 10px;
          line-height: 30px;
        }
      }
    }
  }
  .rulelist {
    .el-checkbox__label {
      height: 22px;
      vertical-align: middle;
      overflow: hidden;
      text-overflow: ellipsis;
      width: var(--width);
    }
  }
  .projects_item {
    .el-table__body-wrapper {
      max-height: 590px;
      min-height: 60px;
      height: auto !important;
    }
  }
}
.footerbtn {
  display: flex;
  justify-content: center;
}

.popover_400 {
  max-height: 400px;
  overflow-y: scroll;
}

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
