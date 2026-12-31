<template>
  <div class="app-container">
    <el-row :gutter="24">
      <el-col :span="4">
        <div class="grid-content bg-purple" :style="{ height: treeHeightValue + 'px' }">
          <div class="mg-tit-bar">
            <H1>组织架构</H1>
          </div>
          <el-select
            size="large"
            v-model="value"
            filterable
            clearable
            remote
            reserve-keyword
            placeholder="请输入组织名称"
            :remote-method="remoteMethod"
            :loading="loading"
            @change="pick"
            @clear="clearHandle"
          >
            <el-option v-for="item in options" :key="item.id" :label="item.name" :value="item.id" />
          </el-select>
          <div class="el-treecon" :style="{ height: treeHeightValue - 120 + 'px' }">
            <el-tree
              v-if="groups.length"
              :key="treekey"
              ref="tree"
              class="left-tree"
              :props="props"
              :load="loadNode"
              lazy
              highlight-current
              node-key="id"
              :default-expanded-keys="expandedkeys"
              @node-click="handleNodeClick"
            >
              <span slot-scope="{ node, data }" class="el-tree-node__label" :title="node.label">
                <span v-if="!data.leaf" class="mg-r-8">
                  <svg-icon icon-class="editnode" />
                </span>
                {{ node.label }}
                <span v-if="node.data.childCount" class="node-childcount">{{ node.data.childCount > 99 ? '99+' : node.data.childCount }}</span>
              </span>
            </el-tree>
          </div>
          <div class="add-group-btn">
            <el-button type="text" @click="addGroupDialogVisible = true">+ 新建集团</el-button>
          </div>
        </div>
      </el-col>
      <el-col :span="20" style="padding-left: 0px">
        <div
          ref="rightCon"
          class="mg-box"
          :style="{
            height: table.pageData.length < 10 ? treeHeightValue + 'px' : 'auto',
          }"
        >
          <div class="mg-tit-bar">
            <h1>{{ this.$route.meta.title }}</h1>
          </div>
          <div class="mg-con-box">
            <div class="mg-search-box">
              <el-form ref="form" size="large" class="search-form" :model="searchData" label-width="130px">
                <el-row :gutter="24">
                  <el-col :span="8">
                    <el-form-item label="项目名称">
                      <el-input v-model="searchData.projectName" placeholder="项目名称" clearable />
                    </el-form-item>
                  </el-col>
                  <el-col :span="8">
                    <el-form-item label="项目类型">
                      <el-select v-model="searchData.projectType" style="width: 100%" clearable placeholder="全部">
                        <el-option :value="2" label="项目组" />
                        <el-option :value="3" label="项目" />
                      </el-select>
                    </el-form-item>
                  </el-col>
                </el-row>
                <el-form-item>
                  <el-button icon="el-icon-search" size="small" round @click="searchFuc">搜索</el-button>
                  <!-- <el-button @click="clearSearchFuc" type="text" round
                    >清空</el-button
                  >-->
                </el-form-item>
              </el-form>
            </div>
            <template v-if="checkPermission('OrganizationEdit')">
              <div v-show="isShowBtn" class="mg-operation-box flex-end">
                <el-button type="primary" @click="doAdd">新增组织节点</el-button>
              </div>
            </template>
            <div class="mg-result-box hasloading">
              <LoadingArea v-show="table.listLoading" />
              <transition name="fade">
                <el-table v-if="table.pageData && table.pageData.length" ref="multipleTable" :data="table.pageData" stripe>
                  <el-table-column prop="id" label="编号" min-width="5%" />
                  <el-table-column prop="name" label="项目名称" min-width="15%">
                    <template slot-scope="{ row }">
                      <span v-if="row.type != 3" class="mg-r-8">
                        <svg-icon icon-class="editnode" />
                      </span>
                      <span>{{ row.name }}</span>
                    </template>
                  </el-table-column>

                  <el-table-column prop="type" label="项目类型" min-width="8%">
                    <template slot-scope="scope">
                      {{ convertProjectType(scope.row.type) }}
                    </template>
                  </el-table-column>
                  <el-table-column prop="code" label="项目编号" min-width="8%" />
                  <el-table-column prop="sortNum" label="排序" min-width="5%" />
                  <el-table-column prop="creator" label="创建人" min-width="15%" />
                  <el-table-column prop="createTime" label="创建时间" min-width="15%" />
                  <el-table-column v-if="checkPermission('OrganizationEdit')" prop="operation" label="操作" min-width="10%">
                    <template slot-scope="scope">
                      <el-button type="text" size="small" @click="editPoint(scope.row)">编辑</el-button>
                      <el-button v-if="scope.row.parentId > 0" type="text" @click="delPoint(scope.row)">删除</el-button>
                    </template>
                  </el-table-column>
                </el-table>
              </transition>
              <EmptyArea v-show="!table.listLoading && !table.pageData.length" />
            </div>
            <div class="mg-pagination-box">
              <pagination
                v-show="table.total > 0"
                :total="table.total"
                :page.sync="table.pageIndex"
                :limit.sync="table.pageSize"
                @pagination="paginationFunc"
              />
            </div>
          </div>
        </div>
      </el-col>
    </el-row>
    <el-dialog :title="dialogTitle" :visible.sync="point.dialogVisible" width="600px" :before-close="handleClosePoint" :close-on-click-modal="false">
      <el-form ref="pointForm" :model="point.form" label-width="130px" :rules="pointRules">
        <el-form-item prop="root" label="路径：">
          <label>{{ nodepath }}</label>
        </el-form-item>
        <el-form-item label="类型：" prop="type" :rules="[{ required: true, message: '必填', trigger: 'blur' }]">
          <el-radio-group v-model="point.form.type" :disabled="point.typeDisabled">
            <el-radio :label="2">项目组</el-radio>
            <el-radio :label="3">项目</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item v-if="point.form.type === 2" prop="name" label="项目组名称：">
          <el-input v-model.trim="point.form.name" size="small" maxlength="20" placeholder="请输入" class="wd-300" />
        </el-form-item>

        <el-form-item v-if="point.form.type === 3" prop="mallId" label="项目名称：">
          <el-select
            v-model="point.form.mallId"
            placeholder="请选择"
            size="small"
            style="width: 300px"
            filterable
            clearable
            :disabled="point.mallIdDisabled"
            @change="projectsChanged"
          >
            <el-option v-for="item in projects" :key="item.projectId" :label="item.pjName" :value="item.projectId" />
          </el-select>
        </el-form-item>
        <el-form-item prop="sortNum" label="排序：">
          <el-input v-model="point.form.sortNum" class="wd-300" size="small" placeholder="请输入" type="number" />
        </el-form-item>
      </el-form>
      <span slot="footer" class="dialog-footer">
        <el-button size="small" @click="point.dialogVisible = false">取 消</el-button>
        <el-button type="primary" size="small" @click="confirmAddPoint">确 定</el-button>
      </span>
    </el-dialog>
    <el-dialog title="新增集团" :visible.sync="addGroupDialogVisible" width="600px" :close-on-click-modal="false">
      <el-form ref="addGroupForm" :model="addGroupForm" label-width="130px" :rules="addGroupRules">
        <el-form-item prop="name" label="集团名称：">
          <el-input v-model.trim="addGroupForm.name" size="small" maxlength="50" placeholder="请输入集团名称" />
        </el-form-item>
        <el-form-item prop="name" label="集团名称(英文)：">
          <el-input v-model.trim="addGroupForm.enName" size="small" maxlength="50" placeholder="请输入集团名称(英文)" />
        </el-form-item>
        <el-form-item prop="sortNum" label="排序：">
          <el-input v-model="addGroupForm.sortNum" size="small" placeholder="请输入" type="number" />
        </el-form-item>
      </el-form>
      <span slot="footer" class="dialog-footer">
        <el-button size="small" @click="addGroupDialogVisible = false">取消</el-button>
        <el-button type="primary" size="small" @click="confirmAddGroup">确定</el-button>
      </span>
    </el-dialog>
  </div>
</template>

<script>
import { mapGetters } from 'vuex'
import { Message } from 'element-ui'
import Pagination from '@/components/Pagination' // Secondary package based on el-pagination
import { insertGroup } from '@/api/auth'
import {
  getAllProjectsByProjectId,
  getProjectByGroupIds,
  insertProject,
  updateProject,
  deleteProject,
  getByKeyword,
  getGroups,
  getProjects,
} from '@/api/organization/organization'
import storage from '@/utils/storage'

export default {
  components: { Pagination },
  data() {
    return {
      form: {},
      searchData: {},
      formData: {}, // 表单数据
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: false,
      },
      props: {
        label: 'name',
        children: '',
        isLeaf: 'leaf',
      },
      treekey: 0,
      groups: [],
      groupId: 0,
      groupsCopy: [],
      expandedkeys: [],
      options: [],
      value: [],
      filterValue: '',
      list: [],
      loading: false,
      point: {
        form: {},
        dialogVisible: false,
      },
      pointRules: {
        name: [{ required: true, message: '请选择项目', trigger: 'blur' }],
        type: [{ required: true, message: '请选择项目类型', trigger: 'blur' }],
        mallId: [{ required: true, message: '请选择项目', trigger: 'blur' }],
      },
      projects: [],
      isShowBtn: true,
      cachedata: {}, // 缓存集团项目数据
      nodepath: '', // 项目路径
      isGroup: false,
      treeHeightValue: '',
      dialogTitle: '新增组织节点',
      addGroupDialogVisible: false,
      addGroupForm: {
        name: '',
        enName: '',
        sortNum: '',
      },
      addGroupRules: {
        name: [{ required: true, message: '请输入集团名称', trigger: 'blur' }],
        enName: [{ required: true, message: '请输入集团名称(英文)', trigger: 'blur' }],
      },
    }
  },
  computed: {
    // ...mapGetters(["groupId"]),
    treeStyle: {
      get() {
        return { height: window.innerHeight - 110 + 'px' }
      },
      set(val) {
        this.treeStyleValue = val
      },
    },
    treeHeight: {
      get() {
        return this.$refs.rightCon.offsetHeight
      },
      set(val) {
        this.treeHeightValue = val
      },
    },
  },
  async created() {
    var authUserType = [1, 6, 8]
    if (authUserType.indexOf(this.$store.getters.userType) < 0) {
      this.$router.push({
        path: '/noauth',
      })
      return
    }
    // 判断是否集团层
    if (this.groupId) {
      this.isGroup = true
    }
    const res = await getGroups()
    const data = res.d || []
    this.groups = data
    this.groupsCopy = data
    this.$nextTick(() => {
      if (this.isGroup) {
        let arr = this.groups.filter((item) => item.code === this.groupId)
        arr = arr.length ? arr : [{ id: '' }]
        this.parentId = arr[0].id
        this.nodepath = arr[0].name
        this.expandedkeys = [this.parentId]
        this.getPageList()
      }
      this.treeHeightValue = window.innerHeight - 110
    })
  },
  mounted() {
    this._resizeHandler = () => {
      this.treeHeightValue = window.innerHeight - 110
    }
    window.addEventListener('resize', this._resizeHandler)
  },
  beforeDestroy() {
    window.removeEventListener('resize', this._resizeHandler)
  },
  methods: {
    expendGroup() {
      if (this.$refs.tree && this.$refs.tree.store._getAllNodes().length) {
        for (let i = 0; i < this.$refs.tree.store._getAllNodes().length; i++) {
          this.$refs.tree.store._getAllNodes()[i].expanded = true
        }
      }
    },
    clearHandle() {
      const arr = this.groupsCopy.filter((item) => {
        return !item.parentId
      })
      this.groups = [...arr]
      this.options = []

      this.expandedkeys = []
      this.treekey--
    },
    async pick(id) {
      if (id === '') {
        return
      }
      id = parseInt(id)
      let ids = []
      await this.getParentsId(id).then((res) => {
        ids = res
      })

      for (let i = 0; i < this.$refs.tree.store._getAllNodes().length; i++) {
        this.$refs.tree.store._getAllNodes()[i].expanded = false
      }
      this.expandedkeys = ids

      const arr = this.groupsCopy.filter((item) => {
        return item.id === this.expandedkeys[0]
      })

      this.groups = [...arr]
      this.treekey++
    },
    findItem(id) {
      return this.groups.find((item) => {
        return item.id === id
      })
    },
    async getParentsId(id) {
      const ids = [id]
      // 根据选中id 看是否是集团 不是请求集团数据 并在集团数据中 得到选中的项目高亮
      const list = this.options.find((x) => {
        return x.id === id
      })
      if (list.id !== list.groupId) {
        // 看缓存里是否有集团数据
        const cachelist = this.cachedata[list.groupId]
        if (cachelist) {
          let item = cachelist.find((x) => {
            return x.id === id
          })
          while (item && item.parentId) {
            ids.unshift(item.parentId)
            item = cachelist.find((x) => {
              return x.id === item.parentId
            })
          }
        } else {
          await getProjects(list.groupId).then((res) => {
            let item = res.d.find((x) => {
              return x.id === id
            })
            while (item && item.parentId) {
              ids.unshift(item.parentId)
              item = res.d.find((x) => {
                return x.id === item.parentId
              })
            }
          })
        }
      }
      return ids
    },
    remoteMethod(query) {
      const param = {
        keyword: query,
      }

      if (query !== '') {
        this.loading = true

        getByKeyword(param).then((res) => {
          this.loading = false
          if (this.isGroup) {
            this.options = res.d && res.d.length ? res.d.filter((f) => f.groupId === this.groupId) : []
          } else {
            this.options = res.d
          }
        })
      } else {
        this.options = []
      }
    },
    // 节点单击事件
    handleNodeClick(data, node) {
      this.isShowBtn = data.code > 0 && (data.parentId > 0 || !data.leaf)
      if (!data.leaf) {
        this.nodepath = ''

        this.parentId = data.id
        const id = this.getRootCode(node)
        const arr = this.groups.filter((item) => {
          return item.id === id
        })

        if (arr.length) {
          this.groupId = arr[0].code
        }

        this.getPageList()
        if (this.groupId === data.code) {
          this.getProjectsByGroupId()
        }
      }
    },
    // 找到点击节点的根节点id
    getRootCode(node) {
      if (this.nodepath !== '') {
        this.nodepath = node.label + '/' + this.nodepath
      } else {
        this.nodepath = node.label
      }
      if (node && node.parent.key) {
        const parentnode = node.parent
        return this.getRootCode(parentnode)
      } else {
        return node.key
      }
    },
    topLevel() {
      return this.groups.filter((item) => {
        if (this.isGroup) {
          return item.parentId == null && item.code === this.groupId
        }
        return item.parentId == null
      })
    },
    getChild(id) {
      return this.groups.filter((item) => {
        return item.parentId === id
      })
    },
    loadNode(node, resolve) {
      if (node.level === 0) {
        return resolve(this.topLevel())
      }
      const datacode = node.data.code
      const dataid = node.data.id

      let childList = []
      if (node.level === 1) {
        // 看集团数据是否在缓存里面 若不在请求后存入缓存
        if (this.cachedata[datacode]) {
          childList = this.initChild(this.cachedata[datacode], dataid) || []
          resolve(childList)
        } else {
          getProjects(datacode)
            .then((childres) => {
              this.cachedata[datacode] = childres.d
              childList = childres.d ? this.initChild(childres.d, dataid) : []
              resolve(childList)
            })
            .catch()
        }
      }
      if (node.level > 1) {
        return resolve(node.data.children)
      }
    },
    initChild(res, dataid) {
      const list = this.filterChild(res, dataid)
      if (list && list.length > 0) {
        list.forEach((item) => {
          const filterlist = this.initChild(res, item.id)
          item.children = filterlist
        })
      }
      return list
    },
    filterChild(res, dataid) {
      const list = res.filter((x) => {
        return x.parentId === dataid
      })
      return list
    },
    async getPageList() {
      if (!this.parentId) {
        return
      }
      const requestData = {
        pageIndex: this.table.pageIndex,
        pageSize: this.table.pageSize,
        projectName: this.searchData.projectName,
        projectType: this.searchData.projectType,
      }
      this.table.pageData = []
      this.table.listLoading = true
      try {
        const res = await getAllProjectsByProjectId(this.parentId, requestData)
        if (res.d) {
          this.table.pageData = res.d.data
          this.table.total = res.d.totalCount
        } else {
          this.table.pageData = []
          this.table.total = 0
        }
        this.$nextTick(() => {
          this.treeHeightValue = window.innerHeight - 110
        })
      } catch (e) {
        this.table.listLoading = false
        this.table.pageData = []
        this.table.total = 0
      }
      this.table.listLoading = false
    },
    async searchFuc() {
      this.table.pageIndex = 1
      this.table.pageSize = 10
      this.getPageList()
    },
    async clearSearchFuc() {
      // this.$refs.searchData.resetFields();
      this.searchData = {}
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page
      this.table.pageSize = e.limit
      this.getPageList()
    },
    doAdd() {
      if (!this.parentId) {
        Message({
          message: '请选择集团或项目组！',
          duration: 2 * 1000,
        })
        return
      }
      this.point.form = {}
      this.dialogTitle = '新增组织节点'
      this.point.typeDisabled = false
      this.point.mallIdDisabled = false
      this.point.dialogVisible = true
      this.getProjectsByGroupId()
    },
    convertProjectType(satus) {
      switch (satus) {
        case 1:
          return '集团'
        case 2:
          return '项目组'
        case 3:
          return '项目'
        default:
          return '未知'
      }
    },
    handleClosePoint() {
      this.point.dialogVisible = false
    },
    confirmAddPoint() {
      this.$refs.pointForm.validate(async (val) => {
        if (val) {
          if (!this.point.form.id) {
            const requestform = {
              groupId: this.groupId,
              code: this.point.form.mallId,
              name: this.point.form.name,
              type: this.point.form.type,
              sortNum: this.point.form.sortNum,
              parentId: this.parentId,
            }
            await this.addProject(requestform)
          } else {
            const requestform = {
              groupId: this.groupId,
              name: this.point.form.name,
              sortNum: this.point.form.sortNum,
            }
            await this.updateProjectFunc(this.point.form.id, requestform)
          }
          this.refreshGroup(this.groupId)
        }
      })
    },
    async addProject(data) {
      const res = await insertProject(data)
      if (res.m === 1) {
        Message({
          message: '添加成功',
          type: 'success',
          duration: 2 * 1000,
        })
        this.point.dialogVisible = false
        this.getPageList()
        this.point.form = {}
        this.getProjectsByGroupId()
        // this.refreshGroup(this.groupId);
      }
    },
    async updateProjectFunc(id, data) {
      debugger
      const res = await updateProject(id, data)
      if (res.m === 1) {
        Message({
          message: '修改成功',
          type: 'success',
          duration: 2 * 1000,
        })
        this.getPageList()
        this.refreshGroup(this.groupId)
      } else {
        Message({
          message: '修改失败',
          type: 'fail',
          duration: 2 * 1000,
        })
      }
      this.point.dialogVisible = false
      this.point.form = {}
    },
    refreshGroup(groupId) {
      this.cachedata[groupId] = null
      if (this.treekey > 10) {
        this.treekey--
      } else {
        this.treekey++
      }
      let arr = this.groups.filter((item) => item.code === this.groupId)
      arr = arr.length ? arr : [{ id: '' }]
      this.parentId = arr[0].id
      this.nodepath = arr[0].name
      this.expandedkeys = [this.parentId]
    },
    async getProjectsByGroupId() {
      const requestform = { groupIds: [this.groupId] }
      try {
        const res = await getProjectByGroupIds(requestform)
        if (res.d) {
          this.projects = res.d
        } else {
          this.projects = []
        }
      } catch (e) {
        this.projects = []
      }
    },
    editPoint(row) {
      this.point.form = {
        name: row.name,
        desc: row.desc,
        id: row.id,
        type: row.type,
        mallId: row.name,
        sortNum: row.sortNum,
      }
      this.dialogTitle = '编辑组织节点'
      this.point.typeDisabled = true
      this.point.dialogVisible = true
      this.point.mallIdDisabled = true
    },
    delPoint(row) {
      var msg = '确定删除该项目组吗?'
      if (row.type === 3) {
        msg = '确定将该项目从项目组中删除吗?'
      }
      this.$confirm(msg, '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
      })
        .then(() => {
          this.delProject(row.id)
        })
        .catch(() => {
          this.$message({
            type: 'info',
            message: '已取消删除',
          })
        })
    },
    async delProject(id) {
      const res = await deleteProject(id)
      if (res.m === 1 && res.d === true) {
        Message({
          message: '删除成功',
          type: 'success',
          duration: 2 * 1000,
        })
        this.getProjectsByGroupId()
        this.getPageList()
        this.refreshGroup(this.groupId)
      } else {
        Message({
          message: '删除失败',
          type: 'fail',
          duration: 2 * 1000,
        })
      }
    },
    projectsChanged(id) {
      let selectedProject = {}
      selectedProject = this.projects.find((item) => {
        return item.projectId === id
      })
      this.point.form.name = selectedProject && selectedProject.pjName
    },
    confirmAddGroup() {
      this.$refs.addGroupForm.validate(async (valid) => {
        if (valid) {
          const requestData = {
            name: this.addGroupForm.name,
            enName: this.addGroupForm.enName,
            sortNum: this.addGroupForm.sortNum,
          }
          try {
            const res = await insertGroup(requestData)
            if (res.m === 1) {
              Message({
                message: '新建集团成功',
                type: 'success',
                duration: 2 * 1000,
              })
              this.addGroupDialogVisible = false
              this.addGroupForm = { name: '', enName: '', sortNum: '' }
              // 刷新集团列表
              const groupRes = await getGroups()
              this.groups = groupRes.d || []
              this.groupsCopy = groupRes.d || []
              this.treekey++
            }
          } catch (e) {
            Message({
              message: '新建集团失败',
              type: 'error',
              duration: 2 * 1000,
            })
          }
        }
      })
    },
  },
}
</script>
<style lang="scss" scoped>
.node-childcount {
  font-size: 10px;
  color: #fff;
  background: #f56c6c;
  border-radius: 8px;
  min-width: 23px;
  display: inline-block;
  text-align: center;
  padding: 0px 4px;
}

.gu-con {
  display: flex;

  .gu-left {
    min-width: 225px;
    max-width: 230px;
    background-color: #fff;
    margin-top: 10px;
    margin-bottom: 10px;
  }

  .gu-right {
    width: 100%;
  }

  .mg-box {
    overflow: hidden;
  }
}

.el-treecon {
  overflow: auto;
}

.add-group-btn {
  padding: 10px;
  text-align: center;
  box-shadow: 0 0 8px 0 rgba(136, 152, 170, 0.15);
}

.avatar-uploader .el-upload {
  border: 1px dashed #d9d9d9;
  border-radius: 6px;
  cursor: pointer;
  position: relative;
  overflow: hidden;
}

.avatar-uploader .el-upload:hover {
  border-color: #409eff;
}

.avatar-uploader-icon {
  font-size: 28px;
  color: #8c939d;
  width: 120px;
  height: 120px;
  line-height: 120px;
  text-align: center;
}

.avatar {
  width: 120px;
  height: 120px;
  display: block;
}

.grid-content {
  min-height: 100vh;
  background: #fff;
  overflow-x: auto;
  margin-top: 16px;
  border-radius: 10px 0 0 10px;
  border-right: 1px solid #ecf0f9;

  .el-select,
  .el-input {
    width: 100%;
    padding: 10px;
  }
}

.mg-box {
  margin-left: 0;
  border-radius: 0 10px 10px 0;
}

.left-tree {
  ::v-deep .el-tree-node__content {
    overflow: hidden;
  }

  ::v-deep .el-tree-node__label {
    display: flex;
    align-items: center;
    flex: 1;
    white-space: nowrap;
    text-overflow: ellipsis;
    overflow: hidden;
  }
}
</style>
