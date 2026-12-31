<template>
  <div v-loading.fullscreen.lock="loading" element-loading-background="rgba(0, 0, 0, 0.8)">
    <div class="mg-box projects">
      <div class="mg-tit-bar">
        <h1>项目组管理</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <div class="page-search">
            <div class="search-r">
              <el-input v-model="searchParam.keyword" clearable size="large" prefix-icon="el-icon-search" placeholder="请输入关键字" @input="onInput" />
              <el-select v-model="searchParam.projectStatus" clearable filterable size="large" placeholder="状态" @change="onSearch()">
                <el-option label="正常" :value="1" />
                <el-option label="冻结" :value="-1" />
              </el-select>
              <el-select v-model="searchParam.projectType" clearable size="large" placeholder="项目类型" @change="onSearch()">
                <el-option v-for="item in projectTypeOptions" :key="item.value" :label="item.label" :value="item.value" />
              </el-select>
            </div>
            <div class="page-btn" style="float: left">
              <el-button v-if="$commJs._point('BIM_F0001')" type="primary" @click="addProject" icon="el-icon-plus">新建项目组</el-button>
            </div>
          </div>
        </div>
        <div class="mg-result-box">
          <el-table :data="projectList" border style="width: 100%" @sort-change="onSort">
            <el-table-column label="项目ID" sortable prop="projectID" width="100" />
            <el-table-column label="项目名称" prop="name" min-width="140">
              <template slot-scope="scope"
                ><span style="cursor: pointer;color: #1373DB;" @click="visit(scope.row)">{{ scope.row.name }}</span></template
              >
            </el-table-column>
            <el-table-column label="所属集团" prop="groupNames" width="140" />
            <el-table-column label="绑定节点" prop="orgName" width="160" />
            <!-- <el-table-column label="绑定节点ID" prop="malls" min-width="160">
              <template slot-scope="scope">
                <div v-if="scope.row.malls">
                  <div v-if="scope.row.malls.length > 50">
                    <div>
                      {{ getMallsShortText(scope.row.malls) }}
                    </div>
                    <el-popover popper-class="malls-popper" placement="top" width="400" trigger="click">
                      <div class="malls-popper-list">{{ scope.row.malls.join('，') }}</div>
                      <el-button slot="reference" type="text" size="small">更多</el-button>
                    </el-popover>
                  </div>
                  <div v-else>
                    {{ scope.row.malls.join('，') }}
                  </div>
                </div>
              </template>
            </el-table-column> -->
            <el-table-column label="项目类型" prop="projectType" width="120">
              <template slot-scope="scope">{{ projectTypeOptions.find(x => x.value == scope.row.projectType).label }}</template>
            </el-table-column>
            <el-table-column label="创建时间" width="120" prop="createDate" />
            <el-table-column label="数据上线日期" width="140" prop="onlineDate" />
            <el-table-column label="更新时间" width="160" prop="updateTime" />
            <el-table-column label="更新人" width="160" prop="updater" />
            <el-table-column prop="order" width="120">
              <template slot="header" slot-scope="scope">
                <span>
                  显示顺序
                  <el-tooltip effect="dark" content="数字越大越靠前" placement="bottom" style="color: #999;margin-left: 3px;">
                    <span><i class="iconfont iconwenhao4"/></span>
                  </el-tooltip>
                </span>
              </template>
              <template slot-scope="scope">
                {{ scope.row.order }}
              </template>
            </el-table-column>
            <el-table-column label="状态" width="90" prop="status">
              <template slot-scope="scope">
                <span v-if="scope.row.status == 1" style="color:#67C23A">正常</span>
                <span v-if="scope.row.status == -1" style="color:#F56C6C">冻结</span>
              </template>
            </el-table-column>
            <el-table-column align="center" fixed="right" label="操作" width="180">
              <template slot-scope="scope">
                <div class="operation">
                  <el-button type="text" style="cursor: pointer;" @click="visit(scope.row)">访问</el-button>
                  <el-button v-if="$commJs._point('BIM_F0002')" type="text" @click="edit(scope.row)">编辑</el-button>
                  <el-button v-if="scope.row.status == 1" type="text" @click="freeze(scope.row)">冻结</el-button>
                  <el-button v-if="scope.row.status == -1" type="text" @click="freeze(scope.row)">解冻</el-button>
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
      <div class="mg-con-box"></div>
    </div>
    <ProjectReset v-if="dialogVisible" :key="dialogKey" :project-i-d="destProjectID" />
  </div>
</template>

<script>
import ProjectReset from './resets/'
import BI_config from '@/utils/config'
import { getProjects, syncproject, getProjectSyncTask } from '@/api/api'
import { putProjectUnfreeze, putProjectFreeze, getPmsnOrganizationGroupList, getPmsnOrganizationProjectList } from '@/api/baseapi'

export default {
  name: 'Projects',
  components: { ProjectReset },
  data() {
    return {
      timer: null,
      timer2: null,
      syncBtnDisabled: false,
      dialogKey: Symbol(),
      dialogVisible: false,
      destProjectID: 0,
      searchParam: {
        keyword: '',
        projectType: '',
        usage: '',
        projectStatus: '',
        groupID: '',
      },
      projectList: [],
      projectGroupOptions: [],
      paging: {
        sizes: [10, 20, 30],
        size: 0,
        index: 1,
        total: 0,
      },
      loading: false,
      projectTypeOptions: [
        {
          label: '单项目',
          value: 'Single',
        },
        {
          label: '项目组',
          value: 'Group',
        },
      ],
      sorting: null,

      originData: [],
    }
  },

  mounted() {},
  beforeDestroy() {
    if (this.timer) clearTimeout(this.timer)
    if (this.timer2) clearTimeout(this.timer2)
  },
  async created() {
    this.loading = true
    this.paging.size = this.paging.sizes[0]
    await this.getGroupList()
    await this.getProjectGroups()
    await this.getProjectList()
    this.loading = false
    this.getLatestTask()
  },
  methods: {
    async getGroupList() {
      const res = await getPmsnOrganizationGroupList()
      this.originData = this.originData.concat(res.d)
      const treedata =
        (res.d &&
          res.d.map(x => {
            return {
              id: x.id,
              code: x.code,
              parentId: null,
              name: x.name,
              children: [],
              leaf: x.leaf,
            }
          })) ||
        []

      const getarrs = treedata.map(x => getPmsnOrganizationProjectList(x.code))
      Promise.all([...getarrs]).then(values => {
        values.forEach((c, i) => {
          this.originData = this.originData.concat(c.d)
        })
        // 根据id去重
        this.originData = this.originData.filter((item, index, arr) => index === arr.findIndex(t => t.id === item.id))
      })
    },
    onInput() {
      if (this.timer != null) clearTimeout(this.timer)
      let self = this
      this.timer = setTimeout(() => {
        self.onSearch()
      }, 1000)
    },

    onSearch() {
      this.paging.index = 1
      this.getProjectList()
    },

    onSort(column) {
      if (column.order) {
        this.sorting = { name: column.prop, hint: column.order == 'ascending' ? 'asc' : 'desc' }
      } else {
        this.sorting = null
      }
      this.onSearch()
    },

    async getProjectGroups() {
      let res = await getPmsnOrganizationGroupList()
      this.projectGroupOptions = res.d.map(x => {
        return {
          id: x.code,
          name: x.name,
        }
      })
      this.projectGroupOptions.forEach(x => {
        x.nameEx = `${x.name}(${x.id})`
      })
    },

    async getProjectList() {
      let keyword = this.searchParam.keyword
      let param = {
        keyword: keyword && keyword.trim(),
        groupID: this.searchParam.groupID,
        projectType: this.searchParam.projectType || null,
        projectStatus: this.searchParam.projectStatus || null,
        usage: this.searchParam.usage,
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
      this.loading = true
      let res = await getProjects(param)
      this.loading = false
      let projectList = res.data.list
      projectList.forEach(x => {
        // if (x.malls) x.malls = x.malls.join('，')
        x.groupIDs = x.groupIDs || []
        x.groupsList = x.groupIDs.join('，')
        let groupNameList = []
        x.groupIDs.forEach(y => {
          let group = this.projectGroupOptions.find(g => g.id == y)
          // if (group) groupNameList.push(`${group.name}(${y})`)
          if (group) groupNameList.push(`${group.name}`)
        })
        x.groupNames = groupNameList.join('，')

        const findOrg = this.originData.find(c => x.orgIDs.includes(c.id))
        x.orgName = findOrg && findOrg.name
      })
      this.projectList = projectList
      this.paging.total = res.data.paging.availCnt
    },

    visit(row) {
      window.open(`${BI_config.mpUrl}${BI_config.dashboardProxy}/Index/${row.projectID}?projectID=${row.projectID}`)
    },

    edit(row) {
      this.$router.push({ path: `${BI_config.manageProxy}/manage/project/edit/${row.projectID}` })
    },
    freeze(row) {
      const text = row.status == 1 ? '冻结' : '解冻'
      this.$confirm(`${text}该项目, 是否继续?`, '确认', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      })
        .then(() => {
          if (row.status == 1) {
            putProjectFreeze(row.projectID).then(v => {
              this.$message.success('冻结成功！')
              row.status = -1
            })
          } else {
            putProjectUnfreeze(row.projectID).then(v => {
              this.$message.success('解冻成功！')
              row.status = 1
            })
          }
        })
        .catch(() => {})
    },

    handleSizeChange(size) {
      this.paging.size = size
      this.paging.index = 1
      this.getProjectList()
    },

    handleCurrentChange(index) {
      this.paging.index = index
      this.getProjectList()
    },

    addProject() {
      this.$router.push({ path: `${BI_config.manageProxy}/manage/project/add` })
    },

    initialToUpperCase(str) {
      if (!str) return null
      let r = str.split('')
      r[0] = r[0].toUpperCase()
      return r.join('')
    },

    getMallsLines(mallsText) {
      if (!mallsText) return 0
      return mallsText.length > 50
    },

    getMallsShortText(mallsText) {
      if (!mallsText) return ''
      const maxChars = 50
      // if (mallsText.length <= maxChars) {
      //   return mallsText.join('，')
      // }
      return mallsText.slice(0, maxChars).join('，') + '...'
    },

    async syncProject() {
      await syncproject()
      this.getLatestTask()
    },

    async getLatestTask() {
      let self = this
      let res = await getProjectSyncTask()
      if (!res.data) return
      if (res.data.status == 'Success') {
        if (self.syncBtnDisabled) {
          self.$message.success('项目刷新已完成！')
          self.syncBtnDisabled = false
        }
        return
      }
      if (res.data.status == 'Failure') {
        if (self.syncBtnDisabled) {
          self.$message.error('项目刷新失败！')
          self.syncBtnDisabled = false
        }
        return
      }
      if (['Queued', 'Executing'].includes(res.data.status)) {
        self.syncBtnDisabled = true
        self.timer2 = setTimeout(() => {
          self.getLatestTask()
        }, 5000)
      }
    },
  },
}
</script>
<style lang="scss" scoped>
.icon_refresh {
  margin-top: 10px;
}
.mg-search-box {
  padding-right: 10px;
}
.page-search {
  margin-left: 20px;
}
</style>

<style lang="scss">
.el-input--prefix .el-input__inner {
  border-radius: 30px;
}
.projects {
  .operation {
    display: flex;
    justify-content: space-evenly;
  }
  .temp-row {
    display: flex;
    align-items: center;
    margin-bottom: 10px;
    .item {
      &:nth-child(1) {
        label {
          width: 100px;
        }
      }
      &:nth-child(2) {
        label {
          width: 98px;
        }
      }
      label {
        text-align: right;
        display: inline-block;
      }
    }
  }
}
.el-popper.malls-popper {
  .malls-popper-list {
    height: calc(100% - 10px);
    max-height: 300px;
    overflow: auto;
  }
}
</style>
