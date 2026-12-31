<template>
  <div v-loading.fullscreen.lock="loading" :element-loading-text="loadingText" element-loading-background="rgba(0, 0, 0, 0.8)">
    <div class="page-title">
      <h2>业务模块维护（B端）</h2>
    </div>
    <div class="page-main">
      <div class="page-main">
        <div class="page-search">
          <div class="page-btn" v-if="$commJs._point('BIM_F0060')">
            <el-button type="primary" class="addbtn" @click="addModule" size="small">+新增业务模块</el-button>
          </div>
          <div class="search-r">
            <el-input v-model="keyword" size="small" clearable prefix-icon="el-icon-search" @input="onInput" placeholder="请输入关键字" />
          </div>
        </div>

        <el-table :data="tableData" border style="width: 100%">
          <el-table-column label="ID" prop="moduleID" />
          <el-table-column label="业务模块" prop="name" />
          <el-table-column label="更新人" width="160" prop="updater" />
          <el-table-column label="更新时间" width="175" prop="updateTime" />
          <el-table-column align="center" fixed="right" label="操作" v-if="$commJs._point('BIM_F0060')" width="150">
            <template slot-scope="scope">
              <el-button type="text" style="cursor: pointer;" @click="editModule(scope.row)">编辑</el-button>
              <el-button type="text" @click="deleteModule(scope.row)">删除</el-button>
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
    <el-dialog
      key="dialog"
      custom-class="custom_header"
      :close-on-click-modal="false"
      v-if="frommodel.visible"
      :title="frommodel.title"
      :visible.sync="frommodel.visible"
      width="35%"
      class="el-dialog-mini"
      :before-close="handleClose"
    >
      <el-form ref="module" :model="frommodel" :rules="fromrules" label-width="150px">
        <el-form-item label="业务模块" prop="name">
          <el-input v-model="frommodel.name" maxlength="15" clearable size="small" placeholder="15个字以内" autocomplete="off" />
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button size="small" @click="handleClose">取 消</el-button>
        <el-button type="primary" size="small" @click="submit('module')">保 存</el-button>
      </div>
    </el-dialog>
  </div>
</template>
<script>
import { insertBizModule, getBizModule, updateBizModule, deleteBizModule, canDeleteModule } from './../../api/trackApi'

export default {
  name: 'TrackBizModules',
  data() {
    return {
      timer: null,
      keyword: '',
      loading: false,
      loadingText: '',
      tableData: [],
      paging: {
        sizes: [10, 20, 30],
        size: 0,
        index: 1,
        total: 0,
      },
      frommodel: {
        visible: false,
        title: null,
        moduleID: null,
        name: '',
      },
      fromrules: {
        name: [
          {
            validator: async (rule, value, callback) => {
              if (!value || value.trim().length == 0) {
                callback('请输入业务模块')
                return
              }
              callback()
            },
            required: true,
            trigger: 'blur',
          },
        ],
      },
    }
  },
  async created() {
    this.paging.size = this.paging.sizes[0]
    this.loadData()
  },
  methods: {
    onSearch() {
      this.paging.index = 1
      this.loadData()
    },

    onInput() {
      if (this.timer != null) clearTimeout(this.timer)
      let self = this
      this.timer = setTimeout(() => {
        self.onSearch()
      }, 1000)
    },

    async loadData() {
      let self = this
      self.loading = true
      let param = {
        keyword: this.keyword && this.keyword.trim(),
        paging: {
          index: this.paging.index - 1,
          size: this.paging.size,
        },
      }
      let res = await getBizModule(param)
      self.tableData = res.data.list
      self.paging.total = res.data.paging.availCnt
      self.loading = false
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

    addModule() {
      this.frommodel.title = '新增业务模块'
      this.frommodel.visible = true
    },

    editModule(row) {
      this.frommodel.title = '编辑业务模块'
      this.frommodel.name = row.name
      this.frommodel.moduleID = row.moduleID
      this.frommodel.visible = true
    },

    async deleteModule(row) {
      let res = await canDeleteModule(row.moduleID)
      if (!res.data) {
        this.$message.error('该业务模块已绑定页面标识，不能删除')
        return
      }
      this.$confirm(`确定删除该业务模块？`, '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        showClose: false,
        closeOnClickModal: false,
        type: 'warning',
      })
        .then(async () => {
          await deleteBizModule(row.moduleID)
          this.paging.index = 1
          this.loadData()
        })
        .catch(() => {})
    },

    handleClose() {
      this.frommodel = {
        visible: false,
        title: null,
        moduleID: null,
        name: '',
      }
    },

    async submit(formName) {
      this.$refs[formName].validate(async valid => {
        if (valid) {
          let param = { name: this.frommodel.name.trim(), moduleID: this.frommodel.moduleID }
          if (this.frommodel.moduleID) {
            await updateBizModule(param)
          } else {
            await insertBizModule(param)
          }
          this.$message.success('保存成功！')
          this.handleClose()
          this.paging.index = 1
          this.loadData()
        } else {
          console.log('error submit!!')
          return false
        }
      })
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
</style>
<style lang="scss">
.custom_header {
  .el-form-item {
    margin-bottom: 22px;
  }
}
</style>
