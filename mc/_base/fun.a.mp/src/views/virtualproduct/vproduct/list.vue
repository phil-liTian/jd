<template>
  <div class="app-container">
    <div class="pg-tit-bar">
      <h1>{{this.$route.meta.title}}</h1>
    </div>
    <div class="pg-box">
      <div>
        <el-button v-if="checkPermission('VProduct_Add')" class="table-top-btn mg-b-10" type="primary" icon="el-icon-plus" @click="addDialog">添加虚拟商品</el-button>
        <el-table
          v-loading="table.listLoading"
          :data="table.pageData"
          ref="multipleTable"
          border
          style="width: 80%"
        >
          <el-table-column label="序号" width="60" prop="ID">
            <!-- <template slot-scope="scope">{{scope.$index+1}}</template> -->
          </el-table-column>

          <el-table-column prop="CreateTime" label="创建时间" width="140"></el-table-column>
          <el-table-column prop="Code" label="奖品编号" width="100"></el-table-column>
          <el-table-column prop="Name" label="奖品名称" min-width="100"></el-table-column>
          <el-table-column prop="GoodsID" label="资源编号" width="100"></el-table-column>
          <el-table-column prop="VPlatformType" label="平台" width="100">
            <template slot-scope="scope">{{convertVPlatformType(scope.row.VPlatformType)}}</template>
          </el-table-column>
          <el-table-column prop="VCardType" label="卡类型" width="100">
            <template slot-scope="scope">{{scope.row.VCardType==1?"月卡":'季卡'}}</template>
          </el-table-column>
          <el-table-column prop="Remark" label="备注" width="100"></el-table-column>
          <el-table-column prop="Updator" label="操作人" width="100"></el-table-column>
          <el-table-column fixed="right" label="操作" min-width="140">
            <template slot-scope="scope">
              <!-- <el-button v-if="checkPermission('VProduct_Add')" @click="editDialog(scope.row)" type="text" size="small">【编辑】</el-button> -->
              <el-button v-if="checkPermission('VProduct_Add')" @click="del(scope.row)" type="text" size="small">【删除】</el-button>
            </template>
          </el-table-column>
        </el-table>

        <pagination
          v-show="table.total > 0"
          :total="table.total"
          :page.sync="table.pageIndex"
          :limit.sync="table.pageSize"
          @pagination="paginationFunc"
        />
      </div>
      <el-dialog
        :title="formData.FormTitle"
        :visible.sync="dialogVisible3"
        width="60%"
        :before-close="handleClose3"
      >
        <div class>
          <el-form :model="formData" ref="Form" label-width="100px" :rules="formRules">
            <el-form-item label="奖品名称" prop="Name">
              <el-input v-model="formData.Name" style="width: 30%;"></el-input>
            </el-form-item>
            <el-form-item label="奖品编号" prop="Code">
              <el-input v-model="formData.Code" style="width: 30%;"></el-input>
            </el-form-item>
            <el-form-item label="资源编号" prop="GoodsID">
              <el-input v-model="formData.GoodsID" style="width: 30%;"></el-input>
            </el-form-item>
            <el-form-item label="平台" prop="VPlatformType">
              <el-radio-group v-model="formData.VPlatformType">
                <el-radio v-model="formData.VPlatformType" label="1">腾讯</el-radio>
                <el-radio v-model="formData.VPlatformType" label="2">爱奇艺</el-radio>
                <el-radio v-model="formData.VPlatformType" label="3">优酷</el-radio>
              </el-radio-group>
            </el-form-item>
            <el-form-item label="卡类型" prop="VCardType">
              <el-radio-group v-model="formData.VCardType">
                <el-radio :label="'1'">月卡</el-radio>
              </el-radio-group>
            </el-form-item>
            <el-form-item label="备注" prop="Remark">
              <el-input v-model="formData.Remark" style="width: 30%;"></el-input>
            </el-form-item>
          </el-form>
        </div>
        <span slot="footer" class="dialog-footer">
          <el-button @click="handleClose3">取 消</el-button>
          <el-button type="primary" @click="btnSure">确 定</el-button>
        </span>
      </el-dialog>
    </div>
  </div>
</template>

<script>
import Pagination from '@/components/Pagination' // Secondary package based on el-pagination
import { addApi, delApi, updateApi, getByIdApi, getPageListApi } from '@/api/store/vproduct'
export default {
  components: { Pagination },
  data() {
    return {
      searchData: {},
      dialogVisible3: false,
      detailVisible: false,
      formData: {},
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: true,
      },
      formDataCopy: { VPlatformType: '1', VCardType: '1' },
      formRules: {
        Name: [{ required: true, message: ' 必填', trigger: 'blur' }],
      },
    }
  },
  created() {
    this.getList()
  },
  mounted() {},
  methods: {
    convertVPlatformType(state) {
      switch (state) {
        case 1:
          return '腾讯'
        case 2:
          return '爱奇艺'
        default:
          return '优酷'
      }
    },
    async getByIdDialog(e) {
      this.detailVisible = true
      let res = await getByIdApi({ id: e.ID })
      if (res.m == 1) {
        this.formData =res.d
      }
    },
    del(e) {
      this.formData = _.cloneDeep(e)
      this.$confirm('是否要删除?', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      }).then(async () => {
        let res = await delApi(this.formData)
        if (res.m == 1) {
          this.$message.success('删除成功')
          this.getList()
        } else {
          this.$message.error('删除失败')
        }
      })
    },
    btnSure() {
      this.$refs.Form.validate(valid => {
        if (valid) {
          if (this.formData.ID > 0) this.edit()
          else this.add()
          this.getList()
        } else {
          return false
        }
      })
    },
    async edit() {
      this.dialogVisible3 = false
      let res = await updateApi(this.formData)
      if (res.m == 1) {
        this.$message.success('更新成功')
        this.getList()
      }
    },

    editDialog(e) {
      this.dialogVisible3 = true
      this.formData = _.cloneDeep(e)
      this.formData.FormTitle = '编辑'
      this.formData.VPlatformType = '' + this.formData.VPlatformType
      this.formData.VCardType = '' + this.formData.VCardType
    },
    async add() {
      this.dialogVisible3 = false
      let res = await addApi(this.formData)
      if (res.m == 1) {
        this.formData.Content = ''
      }
      this.getList()
    },
    addDialog() {
      this.formData = _.cloneDeep(this.formDataCopy)
      this.formData.FormTitle = '新增'
      this.dialogVisible3 = true
    },
    searchFuc() {
      this.table.pageIndex =1
      this.table.listLoading = true
      this.getList()
    },
    async getList() {
      if (this.searchData.DateTime) {
        this.searchData.CreateStartTime = this.searchData.DateTime[0]
        this.searchData.CreateEndTime = this.searchData.DateTime[1]
      } else {
        this.searchData.CreateStartTime = ''
        this.searchData.CreateEndTime = ''
      }
      this.searchData.pageIndex = this.table.pageIndex
      this.searchData.pageSize = this.table.pageSize
      let res = await getPageListApi(this.searchData)
      if (res.d) {
        this.table.pageData =res.d.DataList
        this.table.total =res.d.TotalCount
      }
      this.table.listLoading = false
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page
      this.table.pageSize = e.limit
      this.table.listLoading = true
      this.getList()
    },
    handleClose3(e) {
      this.$refs['Form'].resetFields()
      this.dialogVisible3 = false
    },
  },
}
</script>
<style scoped>
</style>