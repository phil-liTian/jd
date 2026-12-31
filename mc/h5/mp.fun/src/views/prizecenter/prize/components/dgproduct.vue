<template>
  <div>
    <el-dialog :visible.sync="dpVisible" width="70%">
      <div class="pg-box">
        <el-form ref="form" label-width="100px">
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="入库时间">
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
              <el-form-item label="操作人">
                <el-input v-model="searchData.Updator" placeholder="操作人账号"></el-input>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24">
            <!-- <el-col :span="8">
              <el-form-item label="状态">
                <el-select v-model="searchData.ShelfStatus" clearable placeholder="请选择">
                  <el-option :value="1" label="下架"></el-option>
                  <el-option :value="2" label="上架"></el-option>
                </el-select>
              </el-form-item>
            </el-col>-->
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
            style="width: 99%"
            highlight-current-row
            @current-change="handleCurrentChange"
          >
            <el-table-column label="序号" width="60" prop="ID">
              <!-- <template slot-scope="scope">{{scope.$index+1}}</template> -->
            </el-table-column>
            <el-table-column prop="CreateTime" label="入库时间" width="140"></el-table-column>
            <el-table-column prop="PrizeType" label="类别" min-width="80">
              <template slot-scope="scope">{{covertPrizeType(scope.row.PrizeType)}}</template>
            </el-table-column>
            <el-table-column prop="Code" label="商品编号" min-width="80"></el-table-column>
            <el-table-column prop="Name" label="名称" min-width="140"></el-table-column>
            <el-table-column prop="Cost" label="成本价" min-width="80"></el-table-column>
            <el-table-column prop="Price" label="零售价" min-width="80"></el-table-column>
            <el-table-column prop="StockCount" label="剩余库存" min-width="100"></el-table-column>
            <el-table-column prop="ShelfStatus" label="状态" width="80">
              <template slot-scope="scope">{{convertShelfStatus(scope.row.ShelfStatus)}}</template>
            </el-table-column>
            <el-table-column prop="Updator" label="操作人" min-width="140"></el-table-column>
          </el-table>

          <pagination
            v-show="table.total > 0"
            :total="table.total"
            :page.sync="table.pageIndex"
            :limit.sync="table.pageSize"
            @pagination="paginationFunc"
          />
        </div>
      </div>
      <div slot="footer" class="dialog-footer">
        <el-button @click="dpVisible = false">取 消</el-button>
        <el-button type="primary" @click="rowSelected">确 定</el-button>
      </div>
    </el-dialog>
  </div>
</template>
<script>
import Pagination from '@/components/Pagination'
import { getPageListApi } from '@/api/store/product'
export default {
  name: 'dgproduct',
  components: { Pagination },
  data() {
    return {
      searchData: { MallID: 10008, ShelfStatus: 2 },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: true,
      },
      dpVisible: false,
      currentRow: {},
    }
  },
  created() {
    this.getList()
  },
  methods: {
    handleCurrentChange(val) {
      this.currentRow = val
    },
    rowSelected() {
      if (this.currentRow) {
        let data = {
          Name: this.currentRow.Name,
          Code: this.currentRow.Code,
          Desc:this.currentRow.Desc,
          //   PrizeID: this.currentRow.ID,
          RefID: this.currentRow.ID,
          PrizeType: this.currentRow.PrizeType,
        }

        if (this.currentRow.Photos) {
          data.Photo = this.currentRow.Photos[0]
        }
         data)
        this.$emit('rowSelected', data)
        this.dpVisible = false
      } else {
        this.$emit('rowSelected', null)
      }
    },
    searchFuc() {
      this.table.pageIndex =1
      this.table.listLoading = true
      this.getList()
    },
    showDialog() {
      this.dpVisible = true
    },
    convertShelfStatus(state) {
      switch (state) {
        case 1:
          return '下架'
        case 2:
          return '上架'
      }
    },
    covertPrizeType(state) {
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
  },
}
</script>