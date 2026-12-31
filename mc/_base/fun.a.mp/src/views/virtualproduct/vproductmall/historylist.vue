<template>
  <div class="app-container">
    <div class="pg-tit-bar">
      <h1>{{ this.$route.meta.title }}</h1>
    </div>
    <div class="pg-box">
      <el-form ref="form" label-width="140px">
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="选择项目">
              <el-select
                v-model="searchData.MallID"
                style="width: 100%"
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
            <el-form-item label="操作时间">
              <el-date-picker
                v-model="searchData.DateTime"
                type="daterange"
                range-separator="至"
                style="width: 100%"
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
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="商品名称">
              <el-input v-model="searchData.Name" placeholder></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="商品编号">
              <el-input v-model="searchData.Code" placeholder></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="事件">
              <el-select
                v-model="searchData.StockEventType"
                clearable
                style="width: 100%"
              >
                <el-option label="商品入库" :value="1"></el-option>
                <el-option label="调整库存" :value="6"></el-option>
                <el-option label="活动库存变更" :value="3"></el-option>
                <el-option label="活动锁定库存" :value="4"></el-option>
                <el-option label="活动退还" :value="5"></el-option>
              </el-select>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="活动类型">
              <el-select v-model="searchData.lotteryType" clearable style="width: 100%">
                <el-option
                  v-for="item in lotteryTypeList"
                  :key="item.value"
                  :label="item.label"
                  :value="item.value"
                ></el-option>
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="活动名称">
              <el-input v-model="searchData.LotteryName" placeholder></el-input>
            </el-form-item>
          </el-col>
        </el-row>
        <el-form-item>
          <el-button type="primary" @click="searchFuc" icon="el-icon-search"
            >搜索</el-button
          >
        </el-form-item>
      </el-form>
      <el-table v-loading="table.listLoading" :data="table.pageData" ref="table" border>
        <el-table-column label="序号" width="60" prop="ID">
          <!-- <template slot-scope="scope">{{scope.$index+1}}</template> -->
        </el-table-column>
        <el-table-column prop="CreateTime" label="操作时间" width="140"></el-table-column>
        <el-table-column prop="Code" label="商品编号" width="150"></el-table-column>
        <el-table-column prop="Name" label="商品名称" min-width="140"></el-table-column>
        <el-table-column
          prop="LotteryName"
          label="活动名称"
          min-width="140"
        ></el-table-column>
        <el-table-column prop="StockEventType" label="方向" width="100">
          <template slot-scope="scope">{{
            scope.row.ChangeCount < 0 ? "减少" : "增加"
          }}</template>
        </el-table-column>
        <el-table-column
          prop="ChangeCount"
          label="数量变化"
          width="100"
        ></el-table-column>
        <el-table-column prop="StockCount" label="剩余量" width="100"></el-table-column>
        <el-table-column
          prop="LotteryTypeName"
          label="活动类型"
          width="100"
        ></el-table-column>
        <el-table-column
          prop="StockEventTypeName"
          label="事件"
          width="100"
        ></el-table-column>
        <el-table-column prop="MallID" label="项目ID" width="100"></el-table-column>
        <el-table-column prop="MallName" label="项目名" width="100">
          <template slot-scope="scope">{{
            getMallName(scope.row)
          }}</template></el-table-column
        >
        <el-table-column prop="Updator" label="操作人" width="100"></el-table-column>
        <el-table-column prop="Remark" label="备注" min-width="150"></el-table-column>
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
import Pagination from "@/components/Pagination";
import { getRecordApi } from "@/api/store/vproductmall";
import { getAllMallListApi, lotteryTypes } from "@/api/common/mall.js";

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
      searchData: {},
      mallOptions: [],
      lotteryTypeList: [],
    };
  },
  mounted() {
    this.getMalls();
    this.getList();
    this.lotteryTypeList = lotteryTypes;
  },
  methods: {
    getMallName(row) {
      if (!row.MallName || row.MallName === null || row.MallName === "") {
        let mall = this.mallOptions.find((it) => it.MallID === row.MallID);
        if (mall) {
          return mall.MallName.replace(mall.MallID,"").replace("(","").replace(")","");
        }
      }
      return row.MallName;
    },
    async getMalls() {
      let res = await getAllMallListApi({});
      res.d.forEach((val) => {
        val.MallName = val.MallName + "(" + val.MallID + ")";
      });
      this.mallOptions = res.d;
    },

    searchFuc() {
      this.table.pageIndex = 1;
      this.table.listLoading = true;
      this.getList();
    },
    paginationRecordFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.getList();
    },
    async getList() {
      if (!this.searchData.MallID) {
        delete this.searchData.MallID;
      }
      if (this.searchData.DateTime) {
        this.searchData.CreateStartTime = this.searchData.DateTime[0];
        this.searchData.CreateEndTime = this.searchData.DateTime[1];
      } else {
        this.searchData.CreateStartTime = "";
        this.searchData.CreateEndTime = "";
      }
      this.searchData.pageIndex = this.table.pageIndex;
      this.searchData.pageSize = this.table.pageSize;
      let res = await getRecordApi(this.searchData);
      if (res.d) {
        this.table.pageData = res.d.DataList;
        this.table.total = res.d.TotalCount;
      } else {
        this.table.pageData = [];
        this.table.total = 0;
      }
      this.table.listLoading = false;
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.getList();
    },
  },
};
</script>
