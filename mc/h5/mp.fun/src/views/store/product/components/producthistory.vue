<template>
  <div class="app-container">
    <div class="pg-box">
      <el-form ref="form" label-width="140px">
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="操作时间">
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
            <el-form-item label="方向">
              <el-select
                v-model="searchData.IsIncrease"
                style="width:100%"
                clearable
                placeholder="请选择"
              >
                <el-option :value="1" label="增加"></el-option>
                <el-option :value="0" label="减少"></el-option>
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="操作人">
              <el-input v-model="searchData.Updator" placeholder="操作人账号"></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="活动名称">
              <el-input v-model="searchData.LotteryName" placeholder="活动名称"></el-input>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="事件">
              <el-select v-model="searchData.StockEventType" clearable style="width:100%">
                <el-option label="商品入库" :value="1"></el-option>
                <el-option label="调整库存" :value="6"></el-option>
                <el-option label="活动库存变更" :value="3"></el-option>
                <el-option label="活动锁定库存" :value="4"></el-option>
                <el-option label="活动退还" :value="5"></el-option>
              </el-select>
            </el-form-item>
          </el-col>

          <el-col :span="8">
            <el-form-item label="活动类型">
              <el-select v-model="searchData.lotteryType" clearable style="width:100%">
                <el-option
                  v-for="item in lotteryTypeList"
                   :key="item.TypeID"
                  :label="item.TypeName"
                  :value="item.TypeID"
                ></el-option>
              </el-select>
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
          style="width: 99%"
        >
          <el-table-column label="序号" width="60" prop="ID">
            <!-- <template slot-scope="scope">{{scope.$index+1}}</template> -->
          </el-table-column>
          <el-table-column prop="CreateTime" label="操作时间" width="140"></el-table-column>
          <el-table-column prop="Code" label="商品编号" min-width="80"></el-table-column>
          <el-table-column prop="Name" label="商品名称" min-width="140"></el-table-column>
          <el-table-column prop="LotteryName" label="活动名称" min-width="140"></el-table-column>
          <el-table-column prop="StockEventType" label="方向" min-width="140">
            <template slot-scope="scope">{{convertStockEventType(scope.row.ChangeCount)}}</template>
          </el-table-column>
          <el-table-column prop="ChangeCount" label="数量" min-width="80"></el-table-column>
          <el-table-column prop="StockCount" label="库存" min-width="100"></el-table-column>
          <el-table-column prop="LotteryTypeName" label="活动类型" width="100"></el-table-column>

          <el-table-column prop="StockEventTypeName" label="事件" min-width="100"></el-table-column>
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
  </div>
</template>

<script>
import Pagination from '@/components/Pagination' // Secondary package based on el-pagination
import { getPageHistoryListApi } from '@/api/store/product'
import { GetMarketingPlugInTypeList } from "@/api/lottery/globalconfig";

export default {
  components: { Pagination },
  data() {
    return {
      searchData: {
        mallID: this.$store.getters.mallInfo.MallID,
      },
      formData: {}, //表单数据
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: true,
      },
      formRules: {
        Content: [{ required: true, message: '请输入内容', trigger: 'blur' }],
      },
      dialogVisible: false,
      lotteryTypeList: [],
    }
  },
  created() {
    var productID = this.$route.query.productID
    this.initLotteryTypeList();
    if (productID) {
      this.getTableData({ productID: productID })
    } else {
      this.getList()
    }
  },
  mounted() {},
  methods: {
       async  initLotteryTypeList() {
      let req = { MallID: this.$route.query.mallID, PubType: 1 };
      let res = await GetMarketingPlugInTypeList(req);
      if (res.d) {
        this.lotteryTypeList = res.d;
      }
    },
    convertStockEventType(changecount) {
      if (changecount > 0) {
        return '增加'
      } else {
        return '减少'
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
      let res = await getPageHistoryListApi(data)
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
  },
}
</script>
<style scoped>
</style>