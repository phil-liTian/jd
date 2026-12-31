<template>
  <div>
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
            <el-form-item label="操作人">
              <el-input v-model="searchData.Updator" placeholder></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="商品名称">
              <el-input v-model="searchData.Name" placeholder></el-input>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="商品编号">
              <el-input v-model="searchData.Code" placeholder></el-input>
            </el-form-item>
          </el-col>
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
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="活动名称">
              <el-input v-model="searchData.LotteryName" placeholder></el-input>
            </el-form-item>
          </el-col>
          
        </el-row>
        <el-form-item>
          <el-button type="primary" @click="searchFuc" icon="el-icon-search">搜索</el-button>
        </el-form-item>
      </el-form>
      <el-table v-loading="table.listLoading" :data="table.pageData" ref="table" border>
        <el-table-column label="序号" width="60">
          <template slot-scope="scope">{{scope.$index+1}}</template>
        </el-table-column>
        <el-table-column prop="CreateTime" label="操作时间" width="140"></el-table-column>
        <el-table-column prop="Code" label="商品编号" width="140"></el-table-column>
        <el-table-column prop="Name" label="商品名称" min-width="140"></el-table-column>
        <el-table-column prop="LotteryName" label="活动名称" min-width="140"></el-table-column>
        <el-table-column prop="StockEventType" label="方向" width="100">
          <template slot-scope="scope">{{(scope.row.ChangeCount>0)?"增加":"减少"}}</template>
        </el-table-column>
        <el-table-column prop="ChangeCount" label="数量变化" width="100"></el-table-column>
        <el-table-column prop="StockCount" label="剩余量" width="100"></el-table-column>
        <el-table-column prop="LotteryTypeName" label="活动类型" width="100"></el-table-column>

        <el-table-column prop="StockEventTypeName" label="事件" width="100"></el-table-column>
        <el-table-column prop="Updator" label="操作人" width="100"></el-table-column>
        <el-table-column prop="Remark" label="备注" min-width="100"></el-table-column>
      </el-table>

      <Pagination
        v-show="table.total > 0"
        :total="table.total"
        :page.sync="table.pageIndex"
        :limit.sync="table.pageSize"
        @pagination="paginationRecordFunc"
      />
    </div>
  </div>
</template>
<script>
import Pagination from '@/components/Pagination'
import { getRecordApi } from '@/api/store/vproductmall'
import { GetMarketingPlugInTypeList } from "@/api/lottery/globalconfig";
export default {
  components: { Pagination },
  data() {
    return {
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: true,
      },
      searchData: {
        mallID: this.$store.getters.mallInfo.MallID,
      },
      lotteryTypeList:[]
    }
  },
  mounted() {
    this.initLotteryTypeList();
    this.getList()
  },
  methods: {
           async  initLotteryTypeList() {
      let req = { MallID: this.$route.query.mallID, PubType: 1 };
      let res = await GetMarketingPlugInTypeList(req);
      if (res.d) {
        this.lotteryTypeList = res.d;
      }
    },
    searchFuc() {
      this.table.pageIndex =1
      this.table.listLoading = true
      this.getList()
    },
    paginationRecordFunc(e) {
      this.table.pageIndex = e.page
      this.table.pageSize = e.limit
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
      let res = await getRecordApi(this.searchData)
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