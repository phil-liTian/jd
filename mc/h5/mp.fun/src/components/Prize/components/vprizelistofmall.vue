<template>
  <div class="app-container">
    <div class="pg-box">
      <el-form ref="form" label-width="140px">
        <el-row :gutter="24">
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
          <el-col :span="8">
            <el-form-item label="操作人">
              <el-input v-model="searchData.Updator" placeholder></el-input>
            </el-form-item>
          </el-col>
        </el-row>
        <el-form-item>
          <el-button type="primary" @click="searchFuc" icon="el-icon-search">搜索</el-button>
        </el-form-item>
      </el-form>
      <div>
        <el-table
          v-loading="table.listLoading"
          :data="table.pageData"
          ref="multipleTable"
          border
          style="width: 90%"
          highlight-current-row
          @selection-change="handleSelectionChange"
          @row-click="chooseone"
      >
           <!-- @current-change="handleCurrentChange"
        @row-click="chooseone" -->
       <el-table-column  v-if="isMultipleChoice" prop="CreateTime" label="选择" type="selection" width="60">
          <!-- <template slot-scope="scope">
            <el-radio v-model="radio" :label="scope.row.ID">
              <span class="el-radio__label"></span>
            </el-radio>
          </template> -->
       </el-table-column>
          <el-table-column label="序号" width="60" prop="ID">
            <!-- <template slot-scope="scope">{{scope.$index+1}}</template> -->
          </el-table-column>

          <el-table-column prop="CreateTime" label="创建时间" width="140"></el-table-column>
          <el-table-column prop="Code" label="奖品编号" width="100"></el-table-column>
          <el-table-column prop="Name" label="奖品名称" width="100"></el-table-column>
          <el-table-column prop="VPlatformType" label="平台" width="100">
            <template slot-scope="scope">{{convertVPlatformType(scope.row.VPlatformType)}}</template>
          </el-table-column>
          <el-table-column prop="VCardType" label="卡类型" width="100">
            <template slot-scope="scope">{{scope.row.VCardType==1?"月卡":'季卡'}}</template>
          </el-table-column>
          <!-- <el-table-column prop="MallID" label="商场ID" width="100"></el-table-column>
          <el-table-column prop="MallName" label="商场名" width="100"></el-table-column> -->
          <el-table-column prop="StockCount" label="剩余量" width="100"></el-table-column>
          <el-table-column prop="UsedCount" label="使用量" width="100"></el-table-column>
          <el-table-column prop="Remark" label="备注" width="100"></el-table-column>
        </el-table>

        <pagination
          v-show="table.total > 0"
          :total="table.total"
          :page.sync="table.pageIndex"
          :limit.sync="table.pageSize"
          @pagination="paginationFunc"
        />
      </div>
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
          <el-table-column prop="CreateTime" label="创建时间" width="140"></el-table-column>
          <el-table-column prop="StockEventType" label="方向" width="100">
            <template slot-scope="scope">{{scope.row.StockEventType==3?"减少":"增加"}}</template>
          </el-table-column>
          <el-table-column prop="ChangeCount" label="数量变化" width="100"></el-table-column>
          <el-table-column prop="StockCount" label="剩余量" width="100"></el-table-column>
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
    </div>
  </div>
</template>

<script>
import Pagination from '@/components/Pagination' // Secondary package based on el-pagination
import { addApi, delApi, updateApi, getByIdApi, getPageListApi, updateChangStockApi, getRecordApi } from '@/api/store/vproductmall'
import { getVproductListApi } from '@/api/store/vproduct'
export default {
  components: { Pagination },
  props:{
    isMultipleChoice:{
      type: Boolean,
      default: true,
    }
  },
  data() {
    return {
      dialogRecordVisible: false,
      searchData: { mallID: this.$store.getters.mallInfo.MallID },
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
        Name: [{ required: true, message: ' 必填', trigger: 'blur' }],
      },
      vproductList: [],
      vproductMallID: 0,
      radio:0,
      multipleSelection :[]
    }
  },
  created() {
    
    this.getList()
  },
  mounted() {},
  methods: {
    handleCurrentChange(val) {
      this.$emit('getselectrow',val)
    },
    handleSelectionChange(val){
      this.multipleSelection = val;
      this.$emit('getselectrows', this.multipleSelection)
    },
    chooseone(row){
      this.multipleSelection = row;
      this.$emit('getselectrows', this.multipleSelection)
    },
    handleChange(e) {},
    async getRecord(id) {
      this.vproductMallID = id
      this.dialogRecordVisible = true
      this.tableRecord.listLoading = true
      let res = await getRecordApi({ VProductMallID: id, pageIndex: this.tableRecord.pageIndex, pageSize: this.tableRecord.pageSize })
      if (res.m == 1) {
        this.tableRecord.pageData =res.d.DataList
        this.tableRecord.total =res.d.TotalCount
      } else {
        this.$message.error(res.e)
      }
      this.tableRecord.listLoading = false
      this.radio=0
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
      }else {
        this.table.pageData = []
        this.table.total = 0
      }
      this.table.listLoading = false
      this.radio = 0;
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