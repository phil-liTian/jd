<template>
  <div v-loading.fullscreen.lock="loading" :element-loading-text="loadingText" element-loading-background="rgba(0, 0, 0, 0.8)">
    <div class="page-title">
      <h2>接口列表</h2>
    </div>
    <div class="page-main interfaceList">
      <div class="page-search">
        <div v-if="$commJs._point('BIM_F0046')" class="page-btn">
          <el-button type="primary" class="addbtn" size="small" @click="showAddDialog()">+新增接口</el-button>
        </div>
        <div class="search-r">
          <el-input v-model="params.keyword" size="small" clearable prefix-icon="el-icon-search" placeholder="请输入关键字" @input="onInput" />
        </div>
      </div>

      <el-table :data="interfaceList" border style="width: 100%">
        <el-table-column label="接口ID" prop="apiInterfaceID" />
        <el-table-column label="Code" width="220" prop="code" />
        <el-table-column label="接口名称" width="230" prop="name" />
        <el-table-column label="接入数据类型" width="230" prop="category">
          <template slot-scope="scope">
            {{ Object.keys(categoryJson).includes(scope.row.category) ? categoryJson[scope.row.category] : '' }}
          </template>
        </el-table-column>
        <el-table-column label="更新时间" prop="updateTime" />
        <el-table-column label="更新人" prop="updater" />

        <el-table-column align="center" fixed="right" label="操作" width="180">
          <template slot-scope="scope">
            <div class="operation">
              <el-button type="text" v-if="$commJs._point('BIM_F0046')" @click="showEditDialog(scope.row)">编辑</el-button>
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

    <div v-if="dialogVisible" class="targetDialog">
      <el-dialog :title="dialogTitle" :close-on-click-modal="false" :visible.sync="dialogVisible" width="35%">
        <el-form ref="interfaceModel" :model="interfaceModel" :rules="rules" label-width="120px" size="small">
          <el-form-item label="Code" prop="code">
            <el-input v-model="interfaceModel.code" size="small" clearable />
          </el-form-item>
          <el-form-item label="接口名称" prop="name">
            <el-input v-model="interfaceModel.name" size="small" clearable />
          </el-form-item>
          <el-form-item label="接入数据类型" prop="category">
            <el-select v-model="interfaceModel.category" clearable style="width: 100%;" size="small" placeholder="接入数据类型">
              <el-option v-for="(item, index) in categories" :key="index" :label="item.name" :value="item.category" />
            </el-select>
          </el-form-item>
        </el-form>
        <span slot="footer" class="dialog-footer">
          <el-button size="small" @click="closeDialog">取 消</el-button>
          <el-button size="small" type="primary" @click="submitForm('interfaceModel')">保 存</el-button>
        </span>
      </el-dialog>
    </div>
  </div>
</template>

<script>
import { getAPIInterface, updateAPIInterface, insertAPIInterface, getInterfaceCategories } from '../../../api/api'
export default {
  name: 'apiinterface',
  components: {},
  data() {
    let vm = this
    return {
      loadingText: '',
      loading: false,
      timer: null,
      interfaceList: [],
      interfaceModel: {
        code: null,
        name: null,
        apiInterfaceID: 0,
        category: '',
      },
      rules: {
        code: [
          {
            validator: function(rule, value, callback) {
              if (!value || value === '' || value.trim().length == 0) {
                return callback(new Error('请输入Code'))
              }
              callback()
            },
            required: true,
            trigger: 'blur',
            message: '请输入Code',
          },
        ],
        name: [
          {
            validator: function(rule, value, callback) {
              if (!value || value === '' || value.trim().length == 0) {
                return callback(new Error('请输入接口名称'))
              }
              callback()
            },
            required: true,
            trigger: 'blur',
            message: '请输入接口名称',
          },
        ],
      },
      dialogVisible: false,
      dialogTitle: '新建',
      params: {
        keyword: '',
      },
      paging: {
        sizes: [10, 20, 30],
        size: 0,
        index: 1,
        total: 0,
      },
      categories: [],
      categoryJson: {},
    }
  },

  mounted() {},
  async created() {
    this.loading = true
    this.paging.size = this.paging.sizes[0]
    await this.getCategories()
    await this.getList()
    this.loading = false
  },

  methods: {
    async getCategories() {
      let res = await getInterfaceCategories()
      this.categories = res.data.map(x => ({ category: x.category, name: x.name }))
      res.data.forEach(x => {
        this.categoryJson[x.category] = x.name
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
      this.getList()
    },

    async getList() {
      this.loading = true
      let keyword = this.params.keyword
      if (keyword) {
        keyword = keyword.trim()
      }
      let param = {
        name: keyword,
        paging: {
          index: this.paging.index - 1,
          size: this.paging.size,
        },
      }
      let res = await getAPIInterface(param)
      let interfaceList = res.data.list

      this.interfaceList = interfaceList
      this.paging.total = res.data.paging.availCnt
      this.loading = false
    },

    handleSizeChange(size) {
      this.paging.size = size
      this.paging.index = 1
      this.getList()
    },

    handleCurrentChange(index) {
      this.paging.index = index
      this.getList()
    },

    async showAddDialog() {
      this.dialogTitle = '新增接口'
      this.dialogVisible = true
    },

    async showEditDialog(row) {
      this.dialogTitle = '编辑接口'
      Object.assign(this.interfaceModel, row)
      this.dialogVisible = true
    },

    async submitForm(formName) {
      let self = this
      await self.$refs[formName].validate(async valid => {
        if (valid) {
          try {
            self.loading = true
            self.interfaceModel.code = self.interfaceModel.code.trim()
            self.interfaceModel.name = self.interfaceModel.name.trim()

            if (self.interfaceModel.apiInterfaceID != 0) {
              await updateAPIInterface(self.interfaceModel)
              self.$message.success('修改成功！')
            } else {
              await insertAPIInterface(self.interfaceModel)
              self.$message.success('新增成功！')
            }
            self.onSearch()
            self.closeDialog()
            self.loading = false
          } catch (error) {
            self.loading = false
          }
        } else {
          console.log('error submit!!')
          return false
        }
      })
    },

    closeDialog() {
      this.dialogVisible = false
      this.interfaceModel = {
        code: '',
        name: '',
        apiInterfaceID: 0,
        category: '',
      }
    },
  },
}
</script>
<style lang="scss">
.targetDialog {
  .display_tip {
    color: red;
  }
}
</style>

<style lang="scss" scoped>
.interfaceList {
  .div_col {
    display: inline-block;
    &:nth-child(1) {
      margin-right: 300px;
    }
    .item {
      display: flex;
      line-height: 20px;
      &:nth-child(1) {
        margin-bottom: 8px;
        label {
          margin-top: 5px;
        }
      }
      label {
        width: 80px;
        text-align: right;
        color: #999999;
      }
    }
    .event_list {
      display: flex;
      div {
        span {
          display: inline-block;
          border: solid 1px #e7e1cd;
          background-color: #ecf5ff;
          border-radius: 16px;
          text-align: center;
          margin-right: 10px;
          padding: 3px 5px;
        }
      }
    }
  }

  .operation {
    display: flex;
    justify-content: space-evenly;
  }
}
</style>
