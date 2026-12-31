<template>
  <div class="app-container">
    <el-dialog :title="'选择奖品'" :visible.sync="dialogVisible" :before-close="handClose" width="70%">
      <el-form ref="form" label-width="100px">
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
            <el-form-item label="商品名称">
              <el-input v-model="searchData.Name" placeholder="商品名称"></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="商品编号">
              <el-input v-model="searchData.Code" placeholder="商品编号"></el-input>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="类别">
              <el-select
                v-model="searchData.PrizeType"
                style="width:100%"
                clearable
                placeholder="请选择"
              >
                <el-option :value="1" label="实物"></el-option>
                <el-option :value="2" label="虚拟商品"></el-option>
                <!-- <el-option :value="3" label="券"></el-option>
                <el-option :value="4" label="积分"></el-option> -->
              </el-select>
            </el-form-item>
          </el-col>
        </el-row>

        <el-form-item>
          <el-button type="primary" @click="searchFuc" icon="el-icon-search">搜索</el-button>
        </el-form-item>
      </el-form>
      <el-table
        v-loading="table.listLoading"
        :data="table.pageData"
        ref="multipleTable"
        border
        style="width: 99%"
        highlight-current-row
        @current-change="handleCurrentChange"
      >
        <!-- <el-table-column label="选择" width="60">
            <template slot-scope="scope">
              <el-radio v-model="scope.row.ID" ></el-radio>
            </template>
        </el-table-column>-->
        <el-table-column label="序号" width="60" prop="ID">
          <!-- <template slot-scope="scope">{{scope.$index+1}}</template> -->
        </el-table-column>
        <el-table-column prop="Name" label="奖品名称" min-width="140"></el-table-column>
        <!-- <el-table-column prop="Code" label="奖品编号" min-width="80"></el-table-column> -->
        <el-table-column prop="PrizeType" label="类别" min-width="140">
          <template slot-scope="scope">{{convertPrizeType(scope.row.PrizeType)}}</template>
        </el-table-column>
        <el-table-column prop="CreateTime" label="创建时间" width="140"></el-table-column>
      </el-table>
      <pagination
        v-show="table.total > 0"
        :total="table.total"
        :page.sync="table.pageIndex"
        :limit.sync="table.pageSize"
        @pagination="paginationFunc"
      />
      <div slot="footer" class="dialog-footer">
        <el-button @click="dialogVisible = false">取 消</el-button>
        <el-button type="primary" @click="rowSelected">确 定</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import Pagination from '@/components/Pagination' // Secondary package based on el-pagination
import { getPageListApi } from '@/api/prizecenter/prize'
import { getProductByIDApi } from '@/api/store/product'
import { getVproductMallByIdApi } from '@/api/store/vproductmall'
export default {
  name: 'prize',
  components: { Pagination },
  data() {
    return {
      searchData: {},
      formData: {}, //表单数据
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: true,
      },
      dialogVisible: false,
      currentRow: {},
    }
  },
  computed: {},
  created() {
    this.getList()
  },

  mounted() {},
  methods: {
   async rowSelected() {
      if (this.currentRow) {
        let prizeType = this.currentRow.PrizeType
        var stockCount = 0
        if (prizeType == 1) {
          let res =await getProductByIDApi({ id: this.currentRow.RefID,ShelfStatus:2 })
          stockCount =res.d.StockCount
        } else if (prizeType == 2) {
          let res =await getVproductMallByIdApi({ id: this.currentRow.RefID,ShelfStatus:2 })
          stockCount =res.d.StockCount
        }
        let data = {
          Name: this.currentRow.Name,
          Code: this.currentRow.Code,
          PrizeID: this.currentRow.ID,
          RefID: this.currentRow.RefID,
          PrizeType: this.currentRow.PrizeType,
          StockCount:stockCount
        }
        this.$emit('rowSelected', data)
        this.dialogVisible = false
      } else {
        this.$emit('rowSelected', null)
      }
    },
    handleCurrentChange(val) {
      this.currentRow = val
    },
    showDialog() {
      this.dialogVisible = true
    },
    convertPrizeType(state) {
      switch (state) {
        case 1:
          return '实物'
        case 2:
          return '虚拟商品'
        case 3:
          return '券'
        default:
          return '积分'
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
      this.getTableData(this.searchData)
    },
    async getTableData(data) {
      let res = await getPageListApi(data)
      if (res.d) {
        this.table.pageData =res.d.DataList
        this.table.total =res.d.TotalCount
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
    handClose() {
      this.dialogVisible = false
    },
  },
}
</script>
<style scoped>
</style>