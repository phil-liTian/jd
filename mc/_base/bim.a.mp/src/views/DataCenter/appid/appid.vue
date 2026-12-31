<template>
  <div v-loading.fullscreen.lock="loading" :element-loading-text="loadingText" element-loading-background="rgba(0, 0, 0, 0.8)">
    <div class="page-title">
      <h2>APPID列表</h2>
    </div>
    <div class="page-main appidList">
      <div class="conditions">
        <div class="condition">
          <div class="item">
            <el-input v-model="params.keyword" size="small" clearable prefix-icon="el-icon-search" placeholder="APPID" />
          </div>
          <div class="item">
            <el-select v-model="params.projectID" filterable clearable size="small" placeholder="请选择项目">
              <el-option v-for="(item, index) in projectList" :key="index" :label="item.name" :value="item.id" />
            </el-select>
          </div>
          <div class="item">
            <el-select v-model="params.interfaceID" filterable clearable size="small" placeholder="请选择接口">
              <el-option v-for="(item, index) in apiInterfaceList" :key="index" :label="item.name" :value="item.apiInterfaceID" />
            </el-select>
          </div>
        </div>
        <div>
          <el-button type="primary" :style="{ marginLeft: '2px' }" size="small" @click="onSearch()">查询</el-button>
          <el-button v-if="$commJs._point('BIM_F0046')" type="primary" class="addbtn" size="small" @click="showAddDialog()">+新增APPID</el-button>
        </div>
      </div>

      <el-table :data="appidList" border style="width: 100%">
        <el-table-column label="APPID" prop="appid" />

        <el-table-column min-width="120" label="项目名称（项目ID）" prop="mallList">
          <template slot-scope="scope">
            <ul>
              <li v-for="(mall, pidx) in scope.row.mallList" :key="pidx">{{ mall.name }}（{{ mall.id }}）</li>
            </ul>
          </template>
        </el-table-column>

        <el-table-column min-width="120" label="项目名称（项目ID）" prop="projectList">
          <template slot-scope="scope">
            <ul>
              <li v-for="(project, pidx) in scope.row.projectList" :key="pidx">{{ project.name }}（{{ project.id }}）</li>
            </ul>
          </template>
        </el-table-column>

        <el-table-column min-width="120" label="接口" prop="projectList">
          <template slot-scope="scope">
            <ul>
              <li v-for="(x, pidx) in scope.row.interfaceList" :key="pidx">{{ x.name }}</li>
            </ul>
          </template>
        </el-table-column>
        <el-table-column label="备注" prop="remark" />
        <el-table-column label="更新时间" prop="updateTime" width="110" />
        <el-table-column label="更新人" prop="updater" width="140" />

        <el-table-column align="center" fixed="right" label="操作" width="100">
          <template slot-scope="scope">
            <div class="operation">
              <el-button type="text" v-if="$commJs._point('BIM_F0046')" @click="showEditDialog(scope.row)">编辑</el-button>
              <el-button type="text" v-if="$commJs._point('BIM_F0046')" @click="showDeleteDialog(scope.row)">删除</el-button>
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

    <div v-if="dialogVisible" class="appidDialog">
      <el-dialog :title="dialogTitle" :close-on-click-modal="false" :visible.sync="dialogVisible" width="65%">
        <div class="form_box">
          <el-form ref="appidModel" :model="appidModel" :rules="rules" label-width="120px" size="small">
            <el-form-item label="APPID" prop="appid">
              <el-input v-model="appidModel.appid" size="small" clearable />
            </el-form-item>

            <el-form-item label="项目名称" prop="mallIDs">
              <el-checkbox-group class="mall_box" v-model="appidModel.mallIDs">
                <el-checkbox v-for="(item, index) in mallList" :key="item.id + item.name + index" :label="item.id" :title="item.name">{{
                  item.name
                }}</el-checkbox>
              </el-checkbox-group>
            </el-form-item>

            <el-form-item label="项目名称" prop="projectIDs">
              <el-checkbox-group class="mall_box" v-model="appidModel.projectIDs">
                <el-checkbox v-for="item in projectList" :key="item.id + item.name" :label="item.id" :title="item.name">{{ item.name }}</el-checkbox>
              </el-checkbox-group>
            </el-form-item>
            <el-form-item label="秘钥" prop="secretKey">
              <el-input v-model="appidModel.secretKey" size="small" clearable />
            </el-form-item>
            <el-form-item label="秘钥向量" prop="secretVector">
              <el-input v-model="appidModel.secretVector" size="small" clearable />
            </el-form-item>

            <el-form-item label="接口" prop="interfaceIDs">
              <div class="interface_group mall_box">
                <div v-for="item in showapiInterfaceList" :key="item.interfaceID + item.name" class="interfacelist ">
                  <el-checkbox
                    :label="item.interfaceID"
                    :key="item.interfaceID + item.name + interfaceGroupKey"
                    :title="item.name"
                    @change="incrinterfaceGroupKey"
                    v-model="item.checked"
                    >{{ item.name }}</el-checkbox
                  >
                  <apidata
                    v-if="categoryJson[item.category] && item.checked"
                    :key="item.interfaceID"
                    @updateCodes="values => updateCodes(values, item)"
                    :data="categoryJson[item.category]"
                    :codes="item.datas"
                  ></apidata>
                </div>
              </div>
            </el-form-item>

            <el-form-item label="备注" prop="remark">
              <el-input v-model="appidModel.remark" size="small" placeholder="请输入供应商名称" clearable type="textarea" />
            </el-form-item>
          </el-form>
        </div>
        <span slot="footer" class="dialog-footer">
          <el-button size="small" @click="closeDialog">取 消</el-button>
          <el-button size="small" type="primary" @click="submitForm('appidModel')">保 存</el-button>
        </span>
      </el-dialog>
    </div>
  </div>
</template>

<script>
import apidata from './apidata.vue'
import { getAPPID, updateAPPID, insertAPPID, getProjectList, getAllAPIInterface, getMpMalls, deleteAPPID, getInterfaceCategories } from '../../../api/api'
export default {
  name: 'appid',
  components: { apidata },
  data() {
    let vm = this
    return {
      apiInterfaceList: [],
      showapiInterfaceList: [],
      projectList: [],
      mallList: [],
      loadingText: '',
      loading: false,
      timer: null,
      appidList: [],
      appidModel: {
        remark: '',
        appid: '',
        secretKey: '',
        secretVector: '',
        mallIDs: [],
        projectIDs: [],
        interfaceIDs: [],
        interfaceDatas: [],
      },
      rules: {
        appid: [
          {
            validator: function(rule, value, callback) {
              if (!value || value === '' || value.trim().length == 0) {
                return callback(new Error('请输入APPID'))
              }
              callback()
            },
            required: true,
            trigger: 'blur',
            message: '请输入APPID',
          },
        ],
        secretKey: [
          {
            validator: function(rule, value, callback) {
              if (!value || value === '' || value.trim().length == 0) {
                return callback(new Error('请输入秘钥'))
              }
              callback()
            },
            required: true,
            trigger: 'blur',
            message: '请输入秘钥',
          },
        ],
        secretVector: [
          {
            validator: function(rule, value, callback) {
              if (!value || value === '' || value.trim().length == 0) {
                return callback(new Error('请输入秘钥向量'))
              }
              callback()
            },
            required: true,
            trigger: 'blur',
            message: '请输入秘钥向量',
          },
        ],

        mallIDs: [
          {
            validator: function(rule, value, callback) {
              if (value.length == 0) {
                return callback(new Error('请选择项目'))
              }
              callback()
            },
            required: true,
            trigger: 'blur',
            message: '请选择项目',
          },
        ],
        projectIDs: [
          {
            validator: function(rule, value, callback) {
              if (value.length == 0) {
                return callback(new Error('请选择项目'))
              }
              callback()
            },
            required: true,
            trigger: 'blur',
            message: '请选择项目',
          },
        ],
        interfaceIDs: [
          {
            validator: function(rule, value, callback) {
              if (!vm.showapiInterfaceList.some(x => x.checked)) {
                return callback(new Error('请选择接口'))
              }
              if (vm.showapiInterfaceList.some(x => x.checked && vm.categoryJson[x.category] && x.datas.length == 0)) {
                return callback(new Error('请选择接口接入数据'))
              }
              callback()
            },
            required: true,
            trigger: 'blur',
          },
        ],
      },
      dialogVisible: false,
      dialogTitle: '新建',
      params: {
        keyword: '',
        projectID: '',
        interfaceID: '',
      },
      paging: {
        sizes: [10, 20, 30],
        size: 0,
        index: 1,
        total: 0,
      },
      categoryJson: {},
      interfaceGroupKey: 1,
    }
  },
  mounted() {},
  async created() {
    this.loading = true
    this.paging.size = this.paging.sizes[0]
    await this.getCategories()
    await this.getProjectList()
    await this.getAllAPIInterface()
    await this.getMallList()
    await this.getList()
    this.loading = false
  },

  methods: {
    incrinterfaceGroupKey() {
      this.interfaceGroupKey++
    },
    updateCodes(codes, item) {
      item.datas.splice(0)
      item.datas.push(...codes)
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
      let self = this
      this.loading = true
      let keyword = this.params.keyword
      let projectID = this.params.projectID == '' ? 0 : this.params.projectID
      let interfaceID = this.params.interfaceID == '' ? 0 : this.params.interfaceID

      if (keyword) {
        keyword = keyword.trim()
      }
      let param = {
        name: keyword,
        projectID: projectID,
        interfaceID: interfaceID,
        paging: {
          index: this.paging.index - 1,
          size: this.paging.size,
        },
      }
      let res = await getAPPID(param)
      let appidList = res.data.list

      appidList.map(x => {
        x.projectList = self.projectList.filter(function(item, index, array) {
          return x.projectIDs.indexOf(item.id) != -1
        })

        x.mallList = self.mallList.filter(function(item, index, array) {
          return x.mallIDs.indexOf(item.id) != -1
        })

        x.interfaceList = self.apiInterfaceList.filter(function(item, index, array) {
          return x.interfaceIDs.indexOf(item.apiInterfaceID) != -1
        })

        return x
      })

      this.appidList = appidList

      this.paging.total = res.data.paging.availCnt
      this.loading = false
    },

    async getCategories() {
      let res = await getInterfaceCategories()
      res.data.forEach(x => {
        this.categoryJson[x.category] = x.datasource
      })
    },

    async getAllAPIInterface() {
      let res = await getAllAPIInterface()
      this.apiInterfaceList = res.data
    },

    async getProjectList() {
      let res = await getProjectList()
      this.projectList = res.data
    },

    async getMallList() {
      let res = await getMpMalls()
      this.mallList = res.data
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
      this.dialogTitle = '新增APPID'
      this.showapiInterfaceList.splice(0)
      this.apiInterfaceList.forEach(x => {
        let interfaceData = { interfaceID: x.apiInterfaceID, datas: [], category: x.category, name: x.name, checked: false }
        this.showapiInterfaceList.push(interfaceData)
      })
      this.dialogVisible = true
    },

    async showEditDialog(row) {
      this.dialogTitle = '编辑APPID'
      Object.assign(this.appidModel, row)

      this.showapiInterfaceList.splice(0)
      let interfaceDatas = this.appidModel.interfaceDatas || []

      this.apiInterfaceList.forEach(x => {
        let interfaceData = interfaceDatas.find(y => y.interfaceID == x.apiInterfaceID)
        if (interfaceData == null) {
          interfaceData = { interfaceID: x.apiInterfaceID, datas: [] }
        }
        interfaceData.category = x.category
        interfaceData.name = x.name
        interfaceData.checked = this.appidModel.interfaceIDs.includes(x.apiInterfaceID)
        this.showapiInterfaceList.push(interfaceData)
      })
      this.dialogVisible = true
    },

    async showDeleteDialog(row) {
      this.$confirm(`确定要删除该APPID吗?`, '确认', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      })
        .then(async () => {
          await deleteAPPID(row.id)
          this.getList()

          this.$message({
            type: 'success',
            message: `删除成功!`,
          })
        })
        .catch(() => {})
    },

    async submitForm(formName) {
      let self = this
      await self.$refs[formName].validate(async valid => {
        if (valid) {
          try {
            self.loading = true
            self.appidModel.appid = self.appidModel.appid.trim()
            self.appidModel.secretKey = self.appidModel.secretKey.trim()
            self.appidModel.secretVector = self.appidModel.secretVector.trim()
            self.appidModel.remark = self.appidModel.remark.trim()
            let list = self.showapiInterfaceList.filter(x => x.checked)
            self.appidModel.interfaceIDs = list.map(x => x.interfaceID)
            self.appidModel.interfaceDatas = list.map(x => ({ interfaceID: x.interfaceID, datas: x.datas }))
            if (self.appidModel.id && self.appidModel.id != 0) {
              await updateAPPID(self.appidModel)
              self.$message.success('修改成功！')
            } else {
              await insertAPPID(self.appidModel)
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
      this.appidModel = {
        remark: '',
        appid: '',
        secretKey: '',
        secretVector: '',
        mallIDs: [],
        projectIDs: [],
        interfaceIDs: [],
      }
    },
  },
}
</script>
<style lang="scss">
.appidDialog {
  .display_tip {
    color: red;
  }
  .form_box {
    // max-height: 630px;
    // overflow-y: auto;
  }
  .el-checkbox-group {
    max-height: 110px;
    overflow-y: scroll;
    .el-checkbox {
      margin-left: 0;
      margin-right: 10px;
      width: 200px;
      float: left;
      line-height: 24px;
      .el-checkbox__label {
        width: 180px;
        height: 22px;
        vertical-align: middle;
        overflow: hidden;
        text-overflow: ellipsis;
      }
    }
  }
  .interface_group {
    display: flex;
    flex-wrap: wrap;
    max-height: 120px;
    overflow-y: auto;
    .interfacelist {
      display: flex;
      width: 300px;
      .el-checkbox {
        margin-right: 30px;
        width: 160px;
      }
    }
  }
  .mall_box {
    border: 1px solid #e4e4e4;
    padding: 10px;
    border-radius: 5px;
  }
}
</style>

<style lang="scss" scoped>
.page-main {
  .conditions {
    margin-bottom: 20px;
    .condition {
      display: flex;
      align-items: center;
      line-height: 44px;
      .item {
        margin-right: 50px;
        display: flex;
        align-items: center;
        > .el-range-editor {
          width: 230px;
        }
        > .el-input,
        .el-select {
          width: 230px;
        }
      }
    }
  }
}

.appidList {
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
