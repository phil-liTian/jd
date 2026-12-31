<template>
  <div class="app-container">
    <div class="pg-tit-bar">
      <h1>{{this.$route.meta.title}}</h1>
    </div>
    <div class="pg-box">
      <el-form ref="form" label-width="140px">
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="选择商场">
              <el-select
                v-model="searchData.MallID"
                style="width:100%"
                filterable
                clearable
                placeholder="请选择"
              >
                <el-option
                  v-for="item in mallOptions"
                  :key="item.MallID"
                  :label="item.MallName"
                  :value="item.MallID"
                ></el-option>
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="创建时间">
              <el-date-picker
                v-model="searchData.DateTime"
                type="daterange"
                range-separator="至"
                style="width:100%"
                value-format="yyyy-MM-dd"
              ></el-date-picker>
            </el-form-item>
          </el-col>
        </el-row>
        <el-form-item>
          <el-button type="primary" @click="searchFuc" icon="el-icon-search">搜索</el-button>
        </el-form-item>
      </el-form>
      <div>
        <el-button
          v-if="checkPermission('VProductMall_Add')"
          type="primary"
          class="table-top-btn mg-b-10"
          icon="el-icon-plus"
          @click="addDialog"
        >添加分配</el-button>
        <el-table
          v-loading="table.listLoading"
          :data="table.pageData"
          ref="multipleTable"
          border
          style="width: 90%"
        >
          <el-table-column label="序号" width="60" prop="ID">
            <!-- <template slot-scope="scope">{{scope.$index+1}}</template> -->
          </el-table-column>

          <el-table-column prop="CreateTime" label="创建时间" width="140"></el-table-column>
          <el-table-column prop="Code" label="奖品编号" width="100"></el-table-column>
          <el-table-column prop="Name" label="奖品名称" min-width="80"></el-table-column>
          <el-table-column prop="VPlatformType" label="平台" width="100">
            <template slot-scope="scope">{{convertVPlatformType(scope.row.VPlatformType)}}</template>
          </el-table-column>
          <el-table-column prop="VCardType" label="卡类型" width="100">
            <template slot-scope="scope">{{scope.row.VCardType==1?"月卡":'季卡'}}</template>
          </el-table-column>
          <el-table-column prop="MallID" label="商场ID" width="100"></el-table-column>
          <el-table-column prop="MallName" label="商场名" min-width="100"></el-table-column>
          <el-table-column prop="TotalStockCount" label="配额总量" width="100"></el-table-column>
          <el-table-column prop="StockCount" label="剩余量" width="100"></el-table-column>
          <el-table-column prop="UsedCount" label="使用量" width="100"></el-table-column>
          <el-table-column fixed="right" label="操作" min-width="140">
            <template slot-scope="scope">
              <el-button
                v-if="checkPermission('VProductMall_UpdateStock')"
                @click="changeStock(scope.row)"
                type="text"
                size="small"
              >【调整额度】</el-button>
              <el-button
                v-if="checkPermission('VProductMall_GetVStockHistoryPageList')"
                @click="getRecord(scope.row.ID)"
                type="text"
                size="small"
              >【调整记录】</el-button>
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
        <div>
          <el-form :model="formData" ref="Form" label-width="100px" :rules="formRules">
            <el-form-item label="选择商场" prop="MallID">
              <el-select v-model="formData.MallID" style="width: 30%;" filterable placeholder="请选择">
                <el-option
                  v-for="item in mallOptions"
                  :key="item.MallID"
                  :label="item.MallName"
                  :value="item.MallID"
                ></el-option>
              </el-select>
            </el-form-item>
            <el-form-item label="虚拟商品" prop="VProductID">
              <el-select
                v-model="formData.VProductID"
                clearable
                placeholder="请选择"
                style="width: 30%;"
              >
                <el-option
                  v-for="item in vproductList"
                  :key="item.ID"
                  :value="item.ID"
                  :label="item.Name"
                ></el-option>
              </el-select>
            </el-form-item>
            <el-form-item label="配额" prop="StockCount">
              <el-input v-model="formData.StockCount" type="number" style="width: 30%;"></el-input>
            </el-form-item>
            <el-form-item label="备注" prop="Remark">
              <el-input maxlength="50" v-model="formData.Remark" style="width: 30%;"></el-input>
            </el-form-item>
          </el-form>
        </div>
        <span slot="footer" class="dialog-footer">
          <el-button @click="handleClose3">取 消</el-button>
          <el-button type="primary" @click="btnSure">确 定</el-button>
        </span>
      </el-dialog>
      <!--调整记录-->
      <el-dialog :title="'调整记录'" :visible.sync="dialogRecordVisible" width="60%">
        <el-table
          v-loading="tableRecord.listLoading"
          :data="tableRecord.pageData"
          ref="tableRecord"
          border
        >
          <el-table-column label="序号" width="60" prop="ID">
            <!-- <template slot-scope="scope">{{scope.$index+1}}</template> -->
          </el-table-column>
          <el-table-column prop="CreateTime" label="操作时间" width="140"></el-table-column>
          <el-table-column prop="Updator" label="操作人" width="100"></el-table-column>
          <el-table-column prop="ChangeCount" label="数量变化" width="100"></el-table-column>
          <el-table-column prop="TotalStockCount" label="配额总量" width="100"></el-table-column>
          <el-table-column prop="Remark" label="备注" width="100"></el-table-column>
        </el-table>

        <pagination
          v-show="tableRecord.total > 0"
          :total="tableRecord.total"
          :page.sync="tableRecord.pageIndex"
          :limit.sync="tableRecord.pageSize"
          @pagination="paginationRecordFunc"
        />
      </el-dialog>

      <div>
        <el-dialog title="调整配额" :visible.sync="dialogStockVisible" style="width:50%;margin:0 auto">
          <el-form :model="formData">
            <el-form-item label="当前配额" label-width="100px">{{formData.StockCount}}</el-form-item>
            <el-form-item label="调整配额" label-width="100px">
              <el-input-number v-model="formData.ChangeCount"></el-input-number>
            </el-form-item>
            <el-form-item label="备注" label-width="100px">
              <el-input type="textarea" maxlength="50" rows="4" v-model="formData.Remark" ></el-input>
            </el-form-item>
          </el-form>
          <div slot="footer" class="dialog-footer">
            <el-button @click="dialogStockVisible = false">取 消</el-button>
            <el-button type="primary" @click="saveChangeStock">确 定</el-button>
          </div>
        </el-dialog>
      </div>
    </div>
  </div>
</template>

<script>
import Pagination from '@/components/Pagination' // Secondary package based on el-pagination
import { addApi, delApi, updateApi, getByIdApi, getPageListApi, updateChangStockApi, getRecordApi } from '@/api/store/vproductmall'
import { getVproductListApi } from '@/api/store/vproduct'
import { getAllMallListApi } from '@/api/common/mall.js'
export default {
  components: { Pagination },
  data() {
    return {
      dialogStockVisible: false,
      dialogRecordVisible: false,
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
      tableRecord: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: true,
      },
      formDataCopy: { VPlatformType: '1', VCardType: '1', VProductID: '' },
      formRules: {
        MallID: [{ required: true, message: ' 必填', trigger: 'change' }],
        StockCount: [{ required: true, message: ' 必填', trigger: 'blur' }],
        Remark: [{ required: true, message: ' 必填', trigger: 'blur' }],
        VProductID: [{ required: true, message: ' 必填', trigger: 'change' }],
      },
      vproductList: [],
      vproductMallID: 0,
      mallOptions: [],
    }
  },
  created() {
    this.getList()
    this.getMalls()
  },
  mounted() {},
  methods: {
    async getMalls() {
      let res = await getAllMallListApi({})
      res.d.forEach(val => {
        val.MallName = val.MallName + '(' + val.MallID + ')'
      })
      this.mallOptions = res.d
    },
    async getRecord(id) {
      this.vproductMallID = id
      this.dialogRecordVisible = true
      this.tableRecord.listLoading = true
      let res = await getRecordApi({ VProductMallID: id, pageIndex: this.tableRecord.pageIndex, pageSize: this.tableRecord.pageSize,IsManager:true })
      if (res.d) {
        this.tableRecord.pageData = res.d.DataList
        this.tableRecord.total = res.d.TotalCount
      } else {
        this.tableRecord.pageData = []
        this.tableRecord.total = 0
      }
      this.tableRecord.listLoading = false
    },
    changeStock(row) {
      this.formData = _.cloneDeep(row)
      this.formData.Remark=""
      this.dialogStockVisible = true
    },
    async saveChangeStock() {
      if(!this.formData.ChangeCount || this.formData.ChangeCount == 0){
        this.$message.error('请输入不为0的配额')
        return
      }
      if(this.formData.Remark == ""){
        this.$message.error('请填写备注')
        return
      }
      let res = await updateChangStockApi(this.formData)
      if (res.m == 1) {
        this.$message.success('更新成功')
        this.dialogStockVisible = false
        this.getList()
      } else if (res.m == 1001) {
        this.$message.error('剩余库存不能小于0')
      } else {
        this.$message.error(res.e)
      }
    },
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
        this.formData = res.d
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
      let mall = this.mallOptions.find(val => val.MallID == this.formData.MallID)
      this.formData.MallName = mall.MallName
      let res = await addApi(this.formData)
      if (res.m == 1) {
        this.formData.Content = ''
      } else {
        this.$message.error(res.e)
      }
      this.getList()
    },
    async addDialog() {
      this.formData = _.cloneDeep(this.formDataCopy)
      this.formData.FormTitle = '新增'
      let res = await getVproductListApi({})
      if (res.m == 1) {
        this.vproductList = res.d
      }
      this.dialogVisible3 = true
    },
    searchFuc() {
      this.table.pageIndex = 1
      this.table.listLoading = true
      this.getList()
    },
    async getList() {
      if (!this.searchData.MallID) {
        delete this.searchData.MallID
      }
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
        this.table.pageData = res.d.DataList
        this.table.total = res.d.TotalCount
      } else {
        this.table.pageData = []
        this.table.total = 0
      }
      this.table.listLoading = false
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page
      this.table.pageSize = e.limit
      this.table.listLoading = true
      this.getList()
    },
    paginationRecordFunc(e) {
      this.tableRecord.pageIndex = e.page
      this.tableRecord.pageSize = e.limit
      this.tableRecord.listLoading = true
      this.getRecord(this.vproductMallID)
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