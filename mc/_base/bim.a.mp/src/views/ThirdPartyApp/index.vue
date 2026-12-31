<template>
  <div class="third-party-app app-main" v-loading.fullscreen.lock="loading" :element-loading-text="loadingText" element-loading-background="rgba(0, 0, 0, 0.8)">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>第三方应用维护</h1>
      </div>
      <div class="page-main">
        <div class="page-search" style="display: flex;justify-content: space-between;">
          <div class="search-r">
            <el-input class="input_round" v-model="keyword" size="large" clearable prefix-icon="el-icon-search" @input="onSearch" placeholder="请输入关键字" />
          </div>
          <div class="page-btn" v-if="$commJs._point('ThirdPartyAPP_manage')">
            <el-button type="primary" class="addbtn" @click="addThirdParty" size="large">+新增第三方应用</el-button>
          </div>
        </div>

        <el-table v-if="maxHeight" :data="tableData" border style="width: 100%" :max-height="maxHeight" @sort-change="onSort">
          <el-table-column label="第三方应用ID" prop="id" />
          <el-table-column label="第三方应用名称" prop="appName" />
          <el-table-column label="用户标识类型" prop="userIdentityType">
            <template slot-scope="scope">
              {{ userIdentityTypes.find(x => x.code == scope.row.userIdentityType)?.name }}
            </template>
          </el-table-column>
          <el-table-column label="状态" prop="status">
            <template slot-scope="scope">
              <span :style="{ color: scope.row.status === 1 ? '' : '#F56C6C' }"> {{ scope.row.status === 1 ? '启用' : '禁用' }}</span>
            </template>
          </el-table-column>
          <el-table-column label="更新人" width="160" prop="updater" />
          <el-table-column label="更新时间" width="175" prop="updateTime" />
          <el-table-column label="创建时间" width="175" prop="createTime" />
          <el-table-column fixed="right" label="操作" width="150" v-if="$commJs._point('ThirdPartyAPP_manage')">
            <template slot-scope="scope">
              <el-button v-if="$commJs._point('ThirdPartyAPP_manage')" type="text" style="cursor: pointer;" @click="editThirdPartyApp(scope.row)"
                >编辑</el-button
              >
              <el-button
                v-if="$commJs._point('ThirdPartyAPP_manage')"
                type="text"
                :style="{ cursor: 'pointer', color: scope.row.status === 0 ? '' : '#F56C6C' }"
                @click="toggleStatus(scope.row)"
              >
                {{ scope.row.status === 1 ? '禁用' : '启用' }}
              </el-button>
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
        key="dialog"
        custom-class="custom_header"
        :close-on-click-modal="false"
        v-if="formModel.visible"
        :title="formModel.title"
        :visible.sync="formModel.visible"
        width="35%"
        class="el-dialog-mini"
        :before-close="handleClose"
      >
        <el-form ref="thirdPartyAppForm" :model="formModel" :rules="formRules" label-width="150px" status-icon>
          <el-form-item label="第三方应用ID" prop="id" v-if="formModel.id">
            <el-input v-model="formModel.id" size="small" disabled />
          </el-form-item>
          <el-form-item label="第三方应用名称" prop="appName">
            <el-input v-model="formModel.appName" maxlength="15" clearable size="small" placeholder="请输入第三方应用名称（15字以内）" autocomplete="off" />
          </el-form-item>
          <el-form-item label="用户标识类型" prop="userIdentityType">
            <el-select v-model="formModel.userIdentityType" size="small" clearable placeholder="请选择用户标识类型">
              <el-option v-for="item in userIdentityTypes" :key="item.code" :label="item.name" :value="item.code" />
            </el-select>
          </el-form-item>
        </el-form>
        <div slot="footer" class="dialog-footer">
          <el-button size="small" @click="handleClose">取 消</el-button>
          <el-button type="primary" size="small" @click="submit('thirdPartyAppForm')">保 存</el-button>
        </div>
      </el-dialog>
    </div>
  </div>
</template>
<script>
import { debounce } from 'lodash'
import {
  getThirdPartyApps,
  checkThirdPartyAppName,
  addThirdPartyApp,
  updateThirdPartyApp,
  updateThirdPartyAppStatus,
  getUserIdentityTypes,
} from '@/api/thirdPartyApi'

export default {
  name: 'ThirdPartyApp',
  data() {
    let vm = this
    return {
      keyword: '',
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
      formModel: {
        visible: false,
        title: null,
        id: null,
        appName: '',
        userIdentityType: '',
      },
      formRules: {
        appName: [
          {
            validator: async (rule, value, callback) => {
              if (!value || value.trim().length == 0) {
                callback('请输入第三方应用名称')
                return
              }
              if (value.trim().length > 15) {
                callback('第三方应用名称不能超过15个字')
                return
              }
              const res = await checkThirdPartyAppName({
                appName: value,
                excludeId: vm.formModel.id,
              })
              if (res.data == true) {
                callback('第三方应用名称已存在！')
              } else {
                callback()
              }
            },
            required: true,
            trigger: 'blur',
          },
        ],
        userIdentityType: [{ required: true, message: '请选择用户标识类型', trigger: 'change' }],
      },
      sorting: null,
      maxHeight: 0,
      userIdentityTypes: [],
    }
  },
  async created() {
    this.paging.size = this.paging.sizes[0]
    this.loadData()
    this.loadUserIdentityTypes()
  },
  methods: {
    onSearch: debounce(function() {
      this.paging.index = 1
      this.loadData()
    }, 300),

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
        paging: { index: this.paging.index - 1, size: this.paging.size },
      }
      if (this.sorting) {
        let { hint, name } = this.sorting || {}
        param.Sorting = {
          hint: hint,
          name: name,
        }
      }
      let res = await getThirdPartyApps(param)
      self.tableData = res.data.list || []
      self.paging.total = res.data.paging?.availCnt || 0
      self.loading = false
    },

    async loadUserIdentityTypes() {
      try {
        const res = await getUserIdentityTypes()
        this.userIdentityTypes = res.data || []
      } catch (error) {
        console.error('加载用户标识类型失败', error)
      }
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

    addThirdParty() {
      this.resetForm()
      this.formModel.title = '新增第三方应用'
      this.formModel.visible = true
    },

    editThirdPartyApp(row) {
      this.formModel.title = '编辑第三方应用'
      this.formModel.id = row.id
      this.formModel.appName = row.appName
      this.formModel.userIdentityType = row.userIdentityType
      this.formModel.visible = true
    },

    async toggleStatus(row) {
      const action = row.status === 1 ? '禁用' : '启用'
      this.$confirm(`确定${action}该第三方应用？`, '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        showClose: false,
        closeOnClickModal: false,
        type: 'warning',
      })
        .then(async () => {
          await updateThirdPartyAppStatus({
            id: row.id,
            status: row.status === 1 ? 0 : 1,
          })
          this.$message.success(`${action}成功！`)
          this.onSearch()
        })
        .catch(() => {})
    },

    handleClose() {
      this.formModel.visible = false
      this.resetForm()
    },

    resetForm() {
      this.formModel = {
        visible: false,
        title: null,
        id: null,
        appName: '',
        userIdentityType: '',
      }
    },

    async submit(formName) {
      this.$refs[formName].validate(async valid => {
        if (valid) {
          let param = {
            appName: this.formModel.appName.trim(),
            userIdentityType: this.formModel.userIdentityType,
          }

          if (this.formModel.title === '编辑第三方应用') {
            param.id = this.formModel.id
            await updateThirdPartyApp(param)
          } else {
            await addThirdPartyApp(param)
          }
          this.$message.success('保存成功！')
          this.onSearch()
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
