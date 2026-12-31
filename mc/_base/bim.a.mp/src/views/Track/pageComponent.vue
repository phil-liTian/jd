<template>
  <div v-loading.fullscreen.lock="loading" :element-loading-text="loadingText" element-loading-background="rgba(0, 0, 0, 0.8)">
    <div class="page-title">
      <h2>自定义页面组件维护</h2>
    </div>
    <div class="page-main">
      <el-tabs v-model="tabName" @tab-click="tabChange">
        <el-tab-pane label="自定义页面" name="Page" />
        <el-tab-pane label="自定义页面组件" name="PageComponent" />
      </el-tabs>
      <div class="page-main">
        <div class="page-search">
          <div class="page-btn">
            <el-button type="primary" class="addbtn" v-if="$commJs._point('BIM_F0048') && tabName == 'Page'" @click="addCustomPage()" size="small"
              >+新增自定义页面</el-button
            >
            <el-button type="primary" class="addbtn" v-if="$commJs._point('BIM_F0048') && tabName == 'PageComponent'" @click="addCustomComponent()" size="small"
              >+新增自定义页面组件</el-button
            >
          </div>
          <div class="search-r">
            <el-select v-model="scope" clearable size="small" :placeholder="tabName == 'Page' ? '页面类型' : '页面组件类型'" @change="onSearch">
              <el-option key="COMMON" label="标准" value="COMMON" />
              <el-option key="CUSTOMIZED" label="定制" value="CUSTOMIZED" />
            </el-select>
            <el-input v-model="keyword" size="small" clearable prefix-icon="el-icon-search" @input="onSearch" placeholder="请输入关键字" />
          </div>
        </div>

        <el-table :data="tableData" border style="width: 100%">
          <el-table-column :label="tabName == 'Page' ? '自定义页面code' : '自定义页面组件code'" prop="code" />
          <el-table-column :label="tabName == 'Page' ? '自定义页面名称' : '自定义页面组件名称'" prop="name" />
          <el-table-column :label="tabName == 'Page' ? '页面类型' : '页面组件类型'" prop="scope">
            <template slot-scope="scope">
              {{ scope.row.scope == 'COMMON' ? '标准' : '定制' }}
            </template>
          </el-table-column>
          <el-table-column prop="projects" v-if="tabName == 'Page'" label="适用项目">
            <template #default="scope">
              <span v-if="scope.row.projects.length == 0">全部项目</span>
              <span v-else>
                <span>指定项目</span>
                <el-popover placement="top-start" trigger="click" @show="() => showProjectlist(scope.row.projects)" :width="450">
                  <ul style="max-height: 300px;overflow-y: scroll;" v-infinite-scroll="() => load(scope.row.projects)">
                    <li style="line-height: 25px;" v-for="(item, index) in showlist" :key="index">{{ projectJson[item] }}</li>
                  </ul>
                  <i slot="reference" class="iconfont iconchakan"></i>
                </el-popover>
              </span>
            </template>
          </el-table-column>
          <el-table-column align="center" v-if="$commJs._point('BIM_F0048')" fixed="right" label="操作" width="150">
            <template slot-scope="scope">
              <el-button type="text" style="cursor: pointer;" @click="editCode(scope.row)">编辑</el-button>
              <el-button type="text" style="cursor: pointer;" @click="deleteCode(scope.row)">删除</el-button>
            </template>
          </el-table-column>
        </el-table>
        <el-pagination
          :key="paginationKey"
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
    <el-dialog
      custom-class="custom_header"
      :close-on-click-modal="false"
      v-if="dialogVisible"
      :title="frommodel.title"
      :visible.sync="dialogVisible"
      width="30%"
      class="el-dialog-mini"
      :before-close="handleClose"
    >
      <el-form ref="pagemark" :model="frommodel" :rules="fromrules" label-width="160px">
        <el-form-item :label="tabName == 'Page' ? '自定义页面code' : '自定义页面组件code'" prop="code">
          <el-input :disabled="isEdit" v-model="frommodel.code" size="small" placeholder="15个字以内" maxlength="15" clearable autocomplete="off" />
        </el-form-item>
        <el-form-item :label="tabName == 'Page' ? '自定义页面名称' : '自定义页面组件名称'" prop="name">
          <el-input v-model="frommodel.name" size="small" placeholder="15个字以内" maxlength="15" clearable autocomplete="off" />
        </el-form-item>
        <el-form-item :label="tabName == 'Page' ? '页面类型' : '页面组件类型'" prop="scope">
          <el-radio v-model="frommodel.scope" label="COMMON">标准</el-radio>
          <el-radio v-model="frommodel.scope" label="CUSTOMIZED">定制</el-radio>
        </el-form-item>
        <el-form-item v-show="frommodel.scope == 'CUSTOMIZED' && tabName == 'Page'" label="适用项目" prop="projects">
          <addProjects :projectids="frommodel.projects" :projects="projects" :projectJson="projectJson" @addProject="addProject" @delProject="delProject" />
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button size="small" @click="handleClose">取 消</el-button>
        <el-button type="primary" size="small" @click="submit('pagemark')">保 存</el-button>
      </div>
    </el-dialog>
  </div>
</template>
<script>
import { getComponents, addComponent, updateComponent, deleteComponent, validateComponentCode, validateComponentName } from './../../api/trackApi'
import { getMpMalls } from './../../api/api'
import addProjects from './addProjects.vue'
export default {
  name: 'TrackMarks',
  components: {
    addProjects,
  },
  data() {
    let vm = this
    return {
      tabName: 'Page',
      loading: false,
      loadingText: '',
      tableData: [],
      keyword: '',
      scope: null,
      paginationKey: 1,
      projects: [],
      paging: {
        sizes: [10, 20, 30],
        size: 0,
        index: 1,
        total: 0,
      },
      dialogVisible: false,
      isEdit: false,
      frommodel: {
        code: '',
        name: '',
        title: '',
        scope: 'COMMON',
        projects: [],
      },
      fromrules: {
        code: [
          {
            validator: async (rule, value, callback) => {
              if (vm.isEdit) {
                callback()
                return
              }
              let label = vm.tabName == 'Page' ? '自定义页面code' : '自定义页面组件code'
              if (!value || value.trim().length == 0) {
                callback(`请输入${label}`)
                return
              }
              if (!/^[\dA-Za-z]+$/.test(value)) {
                callback('仅支持字母、数字')
                return
              }
              const res = await validateComponentCode(value.trim())
              if (res.data == false) {
                callback(`${label}已存在！`)
              } else {
                callback()
              }
            },
            required: true,
            trigger: 'blur',
          },
        ],
        name: [
          {
            validator: async (rule, value, callback) => {
              let label = vm.tabName == 'Page' ? '自定义页面名称' : '自定义页面组件名称'
              if (!value || value.trim().length == 0) {
                callback(`请输入${label}`)
                return
              }
              let param = { name: vm.frommodel.name.trim(), componentType: vm.tabName }
              if (vm.isEdit) {
                param.code = vm.frommodel.code.trim()
              }
              const res = await validateComponentName(param)
              if (res.data == false) {
                callback(`${label}已存在！`)
              } else {
                callback()
              }
            },
            required: true,
            trigger: 'blur',
          },
        ],
        scope: [{ required: true, message: '请选择页面类型', trigger: 'change' }],
        projects: [{ required: false, message: '请选择适用项目', trigger: 'change' }],
      },
      loadpage: 1,
      showlist: [],
      projectJson: {},
    }
  },
  async created() {
    this.paging.size = this.paging.sizes[0]
    await this.getProjects()
    this.loadData()
  },
  methods: {
    addProject(list) {
      this.frommodel.projects.splice(0)
      this.frommodel.projects.push(...list)
    },
    delProject(i) {
      this.frommodel.projects.splice(i, 1)
    },
    async getProjects() {
      let res = await getMpMalls()
      res.data.forEach(x => {
        x.pname = x.name
        x.name = `${x.name}(${x.id})`
        this.projectJson[x.id] = x.name
      })
      this.projects = res.data
    },
    load(list) {
      this.loadpage++
      this.showlist = list.slice(0, this.loadpage * 100)
    },
    showProjectlist(list) {
      this.loadpage = 1
      this.showlist = list.slice(0, this.loadpage * 100)
    },
    addCustomPage() {
      this.isEdit = false
      this.dialogVisible = true
      this.frommodel.title = '新增自定义页面'
    },
    addCustomComponent() {
      this.isEdit = false
      this.dialogVisible = true
      this.frommodel.title = '新增自定义页面组件'
    },
    onSearch() {
      this.paging.index = 1
      this.loadData()
    },

    async loadData() {
      let self = this
      self.loading = true
      let param = {
        scope: this.scope,
        keyword: this.keyword && this.keyword.trim(),
        componentType: this.tabName,
        paging: {
          index: self.paging.index - 1,
          size: self.paging.size,
        },
      }
      let res = await getComponents(param)
      self.tableData = res.data.list
      self.paging.total = res.data.paging.availCnt
      self.loading = false
    },

    tabChange(tab, event) {
      this.tabName = tab.name
      this.paginationKey++
      this.onSearch()
    },

    handleSizeChange(size) {
      this.paging.size = size
      this.paging.index = 1
      this.loadData()
    },

    handleCurrentChange(index) {
      this.paging.index = index
      this.loadData()
    },

    editCode(row) {
      this.isEdit = true
      this.dialogVisible = true
      this.frommodel.title = this.tabName == 'Page' ? '编辑自定义页面' : '编辑自定义页面组件'
      this.frommodel.code = row.code
      this.frommodel.name = row.name
      this.frommodel.scope = row.scope
      this.frommodel.projects = row.projects || []
    },

    async deleteCode(row) {
      let msg = this.tabName == 'Page' ? '确定删除该页面？' : '确定删除该页面组件？'
      this.$confirm(msg, '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        showClose: false,
        closeOnClickModal: false,
        type: 'warning',
      })
        .then(async () => {
          await deleteComponent(row.code)
          this.onSearch()
        })
        .catch(() => {})
    },

    handleClose() {
      this.isEdit = false
      this.dialogVisible = false
      this.frommodel.title = ''
      this.frommodel.code = ''
      this.frommodel.name = ''
      this.frommodel.scope = 'COMMON'
      this.frommodel.projects = []
    },

    async submit(formName) {
      let self = this
      self.$refs[formName].validate(async valid => {
        if (valid) {
          let param = {
            code: self.frommodel.code.trim(),
            name: self.frommodel.name.trim(),
            componentType: self.tabName,
            scope: self.frommodel.scope,
            projects: self.frommodel.projects,
          }
          if (param.scope == 'COMMON') {
            param.projects = []
          }
          if (self.isEdit) {
            await updateComponent(param)
          } else {
            await addComponent(param)
          }
          self.$message.success('保存成功！')
          self.handleClose()
          self.onSearch()
        } else {
          console.log('error submit!!')
          return false
        }
      })
    },
  },
  watch: {
    'frommodel.scope': {
      handler(newV, oldV) {
        if (this.tabName == 'Page') this.fromrules['projects'][0].required = newV == 'CUSTOMIZED'
      },
      deep: true,
      immediate: true,
    },
  },
}
</script>
<style lang="scss" scoped>
.search-r {
  .el-cascader {
    margin-right: 20px;
  }
}
.toopltip {
  span {
    display: block;
    color: red;
    margin-bottom: 5px;
    i {
      margin-right: 5px;
    }
    &:last-child {
      margin-bottom: 20px;
    }
  }
}
.iconchakan {
  cursor: pointer;
  color: #409eff;
  margin-left: 5px;
}
</style>
<style lang="scss">
.custom_header {
  // > .el-dialog__header {
  //   border-bottom: 1px solid #c0c4cc;
  // }
  .el-form-item {
    margin-bottom: 22px;
  }
}
</style>
