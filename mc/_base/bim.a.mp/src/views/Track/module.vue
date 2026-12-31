<template>
  <div class="circle-select app-main" v-loading.fullscreen.lock="loading" :element-loading-text="loadingText" element-loading-background="rgba(0, 0, 0, 0.8)">
    <div class="mg-box ">
      <div class="mg-tit-bar">
        <h1>功能模块维护</h1>
      </div>
      <div class="page-main">
        <div class="page-search">
          <div class="page-btn" v-if="$commJs._point('BIM_F0047')">
            <el-button type="primary" class="addbtn" @click="addfirstModule" size="large">+新增一级功能模块</el-button>
            <el-button type="primary" class="addbtn" @click="addsecondModule" size="large" style="margin-left: 16px;">+新增二级功能模块</el-button>
          </div>
          <div class="search-r">
            <el-input class="input_round" v-model="keyword" size="large" clearable prefix-icon="el-icon-search" @input="onSearch" placeholder="请输入关键字" />
            <el-select v-model="scope" size="large" clearable placeholder="模块类型" @change="onSearch" style="margin-left: 16px;">
              <el-option key="COMMON" label="标准" value="COMMON" />
              <el-option key="CUSTOMIZED" label="定制" value="CUSTOMIZED" />
            </el-select>
            <el-cascader
              :options="options"
              @change="onSearch"
              v-model="moduleIds"
              filterable
              :props="{ checkStrictly: true }"
              size="large"
              placeholder="功能模块"
              clearable
              style="margin-left: 16px;"
            ></el-cascader>
          </div>
        </div>

        <el-table v-if="maxHeight" :data="tableData" border style="width: 100%" :max-height="maxHeight" @sort-change="onSort">
          <el-table-column label="模块类型" prop="scope" sortable>
            <template slot-scope="scope">
              {{ scope.row.scope == 'COMMON' ? '标准' : '定制' }}
            </template>
          </el-table-column>
          <el-table-column label="ID" prop="id" sortable />
          <el-table-column label="一级功能模块" sortable prop="firstModuleName" />
          <el-table-column label="二级功能模块" sortable prop="secondModuleName" />
          <el-table-column label="更新人" width="160" prop="updater" />
          <el-table-column label="更新时间" width="175" prop="updateTime" />
          <el-table-column label="创建时间" width="175" prop="createTime" />
          <el-table-column fixed="right" label="操作" width="100">
            <template slot-scope="scope">
              <el-button type="text" style="cursor: pointer;" v-if="$commJs._point('BIM_F0047')" @click="editModule(scope.row)">编辑</el-button>
              <el-button type="text" v-if="!$commJs._point('BIM_F0047') || !scope.row.canDelete" style="opacity: 0;">删除</el-button>
              <el-button type="text" v-if="$commJs._point('BIM_F0047') && scope.row.canDelete" @click="deleteModule(scope.row)" style="cursor: pointer;"
                >删除</el-button
              >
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
      <el-dialog
        key="dialog1"
        custom-class="custom_header"
        :close-on-click-modal="false"
        v-if="frommodel.visible && frommodel.isFirst"
        :title="frommodel.title"
        :visible.sync="frommodel.visible"
        width="35%"
        class="el-dialog-mini"
        :before-close="handleClose"
      >
        <el-form ref="firstModule" :model="frommodel" :rules="fromrules" label-width="150px" status-icon>
          <el-form-item label="模块类型" prop="scope">
            <el-radio v-model="frommodel.scope" label="COMMON">标准</el-radio>
            <el-radio v-model="frommodel.scope" label="CUSTOMIZED">定制</el-radio>
          </el-form-item>
          <el-form-item label="一级功能模块" prop="name">
            <el-input v-model="frommodel.name" maxlength="15" clearable size="small" placeholder="15个字以内" autocomplete="off" />
          </el-form-item>
        </el-form>
        <div slot="footer" class="dialog-footer">
          <el-button size="small" @click="handleClose">取 消</el-button>
          <el-button type="primary" size="small" @click="submit('firstModule')">保 存</el-button>
        </div>
      </el-dialog>
      <el-dialog
        key="dialog2"
        custom-class="custom_header"
        :close-on-click-modal="false"
        v-if="frommodel.visible && !frommodel.isFirst"
        :title="frommodel.title"
        :visible.sync="frommodel.visible"
        width="35%"
        class="el-dialog-mini"
        :before-close="handleClose"
      >
        <el-form ref="secondModule" :model="frommodel" :rules="fromrules" label-width="150px" status-icon>
          <el-form-item label="模块类型" prop="scope">
            <el-radio v-model="frommodel.scope" label="COMMON">标准</el-radio>
            <el-radio v-model="frommodel.scope" label="CUSTOMIZED">定制</el-radio>
          </el-form-item>
          <el-form-item label="一级功能模块" prop="parentID">
            <el-select v-model="frommodel.parentID" :disabled="!!frommodel.id" style="width: 100%;" size="small" filterable clearable placeholder="请选择">
              <el-option v-for="item in firstModuleOptions" :key="item.id" :label="item.name" :value="item.id" />
            </el-select>
          </el-form-item>
          <el-form-item label="二级功能模块" prop="name">
            <el-input v-model="frommodel.name" size="small" maxlength="15" placeholder="15个字以内" clearable autocomplete="off" />
          </el-form-item>
        </el-form>
        <div slot="footer" class="dialog-footer">
          <el-button size="small" @click="handleClose">取 消</el-button>
          <el-button type="primary" size="small" @click="submit('secondModule')">保 存</el-button>
        </div>
      </el-dialog>
    </div>
  </div>
</template>
<script>
import { getModuleCascaderOptions, getModuleoptions, getModules, validatemodule, addmodule, updatemodule, deletemodule } from './../../api/trackApi'

export default {
  name: 'TrackModules',
  data() {
    let vm = this
    return {
      keyword: '',
      moduleIds: [],
      loading: false,
      loadingText: '',
      tableData: [],
      totalData: [],
      paging: {
        sizes: [10, 20, 30],
        size: 0,
        index: 1,
        total: 0,
      },
      scope: '',
      firstModuleOptions: [],
      frommodel: {
        visible: false,
        title: null,
        isFirst: true,
        id: null,
        parentID: null,
        name: '',
        scope: 'COMMON',
      },
      fromrules: {
        parentID: [{ required: true, message: '请选择一级功能模块', trigger: 'change' }],
        name: [
          {
            validator: async (rule, value, callback) => {
              if (!value || value.trim().length == 0) {
                let msg = vm.frommodel.isFirst ? '请输入一级功能模块' : '请输入二级功能模块'
                callback(msg)
                return
              }
              const res = await validatemodule({ moduleID: vm.frommodel.id, name: value })
              if (res.data == false) {
                let msg = vm.frommodel.isFirst ? '一级模块名称已存在！' : '二级模块名称已存在！'
                callback(msg)
              } else {
                callback()
              }
            },
            required: true,
            trigger: 'blur',
          },
        ],
      },
      options: [],
      sorting: null,

      maxHeight: 0,
    }
  },
  async created() {
    this.paging.size = this.paging.sizes[0]
    this.loadData()
    this.getModuleCascaderOptions()
    this.getFirstModuleoptions()
  },
  methods: {
    async getModuleCascaderOptions() {
      let res = await getModuleCascaderOptions()
      this.options = res.data
    },

    async getFirstModuleoptions() {
      let res = await getModuleoptions(0)
      this.firstModuleOptions = res.data
    },

    onSearch() {
      this.paging.index = 1
      this.loadData()
    },

    onSort(column) {
      if (column.order) {
        this.sorting = { name: column.prop, hint: column.order == 'ascending' ? 'asc' : 'desc' }
      } else {
        this.sorting = null
      }
      this.onSearch()
    },

    async loadData() {
      let self = this
      self.loading = true
      let param = {
        keyword: this.keyword && this.keyword.trim(),
        scope: this.scope || null,
      }
      if (this.moduleIds) {
        let modules = [...this.moduleIds]
        modules.push('')
        modules.push('')
        param.firstModule = modules[0]
        param.secondModule = modules[1]
      }
      if (this.sorting) {
        let { hint, name } = this.sorting || {}
        if (name == 'firstModuleName') {
          name = 'FirstModuleID'
        } else if (name == 'secondModuleName') {
          name = 'SecondModuleID'
        } else if (name == 'scope') {
          name = 'ModuleType'
        } else {
          name = 'ID'
        }
        param.Sorting = {
          hint: hint,
          name: name,
        }
      }
      let res = await getModules(param)
      self.totalData = res.data
      self.paging.total = res.data.length
      self.pagingData()
      self.loading = false
    },

    pagingData() {
      this.tableData = this.totalData.slice((this.paging.index - 1) * this.paging.size, this.paging.index * this.paging.size)
    },

    handleSizeChange(size) {
      this.paging.size = size
      this.paging.index = 1
      this.pagingData()
    },

    handleCurrentChange(index) {
      this.paging.index = index
      this.pagingData()
    },

    addfirstModule() {
      this.frommodel.title = '新增一级功能模块'
      this.frommodel.visible = true
      this.frommodel.isFirst = true
    },

    addsecondModule() {
      this.frommodel.title = '新增二级功能模块'
      this.frommodel.visible = true
      this.frommodel.isFirst = false
    },

    editModule(row) {
      if (row.secondModuleID) {
        this.frommodel.isFirst = false
        this.frommodel.title = '编辑二级功能模块'
        this.frommodel.name = row.secondModuleName
        this.frommodel.parentID = row.firstModuleID
        this.frommodel.scope = row.scope
      } else {
        this.frommodel.isFirst = true
        this.frommodel.title = '编辑一级功能模块'
        this.frommodel.name = row.firstModuleName
        this.frommodel.scope = row.scope
      }
      this.frommodel.id = row.id
      this.frommodel.visible = true
    },

    async deleteModule(row) {
      this.$confirm(`确定删除该功能模块？`, '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        showClose: false,
        closeOnClickModal: false,
        type: 'warning',
      })
        .then(async () => {
          await deletemodule(row.id)
          this.onSearch()
        })
        .catch(() => {})
    },

    handleClose() {
      this.frommodel = {
        visible: false,
        title: null,
        isFirst: true,
        id: null,
        parentID: null,
        name: '',
        scope: 'COMMON',
      }
    },

    async submit(formName) {
      this.$refs[formName].validate(async valid => {
        if (valid) {
          let param = { name: this.frommodel.name.trim(), scope: this.frommodel.scope }
          if (this.frommodel.id) {
            param.moduleID = this.frommodel.id
            await updatemodule(param)
          } else {
            param.parentID = this.frommodel.parentID
            await addmodule(param)
          }
          this.$message.success('保存成功！')
          console.log(param)
          this.onSearch()
          this.getModuleCascaderOptions()
          this.getFirstModuleoptions()
          this.handleClose()
        } else {
          console.log('error submit!!')
          return false
        }
      })
    },

    initHeight() {
      let height = document.documentElement.clientHeight
      this.maxHeight = height - 260
    },
  },
  mounted() {
    const _this = this
    _this.initHeight()
    window.onresize = function() {
      _this.initHeight()
    }
  },
}
</script>
<style lang="scss" scoped>
.search-r {
  .el-cascader {
    margin-right: 20px;
  }
}
:deep(.el-button) {
  height: fit-content;
}
</style>
<style lang="scss">
.custom_header {
  .el-form-item {
    margin-bottom: 22px;
  }
}
</style>
