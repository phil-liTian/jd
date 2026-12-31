<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="searchform" label-width="170px" size="large">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="手机号">
                  <el-input
                    v-model="searchData.Mobile"
                    clearable
                    placeholder="请输入手机号"
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="订单状态">
                  <el-select
                    v-model="searchData.OrderStatus"
                    style="width: 100%"
                    clearable
                    placeholder="请选择状态"
                  >
                    <el-option :value="0" label="交易中"></el-option>
                    <el-option :value="1" label="交易成功"></el-option>
                    <el-option :value="-1" label="交易失败"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="铸造状态">
                  <el-select
                    v-model="searchData.CastingStatus"
                    style="width: 100%"
                    clearable
                    placeholder="请选择状态"
                  >
                    <el-option :value="1" label="铸造中"></el-option>
                    <el-option :value="2" label="已铸造"></el-option>
                    <el-option :value="-2" label="铸造失败"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="兑换时间">
                  <el-date-picker
                    v-model="searchData.SaleTime"
                    type="daterange"
                    range-separator="至"
                    start-placeholder="开始日期"
                    value-format="yyyy-MM-dd"
                    end-placeholder="结束日期"
                    clearable
                  >
                  </el-date-picker>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="search">搜索</el-button>
            </el-form-item>
          </el-form>
        </div>

        <div class="mg-result-box">
          <el-table
            v-loading="table.listLoading"
            :data="this.table.pageData"
            ref="multipleTable"
            stripe
            size="small"
            highlight-current-row
          >
            <el-table-column prop="OrderNo" label="订单编号"></el-table-column>
            <el-table-column prop="Mobile" label="兑换人"></el-table-column>
            <el-table-column label="兑换时间" prop="CreateTime"> </el-table-column>
            <el-table-column label="兑换码" prop="ExchangeCode"> </el-table-column>
            <el-table-column label="订单状态" prop="OrderStatus">
              <template slot-scope="scope">
                <el-tag :type="orderStatusCssInit(scope.row.OrderStatus)">{{
                  orderStatusInit(scope.row.OrderStatus)
                }}</el-tag>
              </template></el-table-column
            >
            <el-table-column label="铸造状态" prop="CastingStatus">
              <template slot-scope="scope">
                <el-tag :type="castingStatusCssInit(scope.row.CastingStatus)">{{
                  castingStatusInit(scope.row.CastingStatus)
                }}</el-tag>
              </template>
            </el-table-column>
            <el-table-column fixed="right" label="操作">
              <template slot-scope="scope">
                <el-button @click="showLogView(scope.row.ID)" type="text" size="small"
                  >查看日志</el-button
                >
              </template>
            </el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <pagination
            v-show="table.totalCount > 0"
            :total="table.totalCount"
            :page.sync="table.pageIndex"
            :limit.sync="table.pageSize"
            @pagination="doPagination"
          />
        </div>
      </div>
    </div>
    <el-dialog title="操作日志" :visible.sync="logDialogVisible" width="36%" center>
      <div style="text-align: center">
        <el-table :data="logList">
          <el-table-column property="CreateTime" label="时间" width="160"></el-table-column>
          <el-table-column property="Message" label="操作"></el-table-column>
        </el-table>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import { DigitalCollectionOrderList, OrderLogList } from "@/api/wuyeu-api";
import { mapGetters } from "vuex";
export default {
  components: {
    Pagination
  },
  data() {
    return {
      table: {
        pageIndex: 1,
        pageSize: 10,
        totalCount: 0,
        pageData: [],
        listLoading: true
      },
      searchData: { Status: "", OrderSource: 2 },
      logDialogVisible: false,
      logList: []
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    castingStatusInit(status) {
      if (status == 0) return "未申请";
      else if (status == 1) return "铸造中";
      else if (status == 2) return "已铸造";
      return "铸造失败";
    },
    orderStatusInit(status) {
      if (status == 0) return "兑换中";
      else if (status == 1) return "兑换成功";
      else if (status == -1) return "兑换失败";
      return "";
    },
    castingStatusCssInit(status) {
      if (status == 1||status == 0) return "info";
      else if (status == 2) return "success";
      return "danger";
    },

    orderStatusCssInit(status) {
      if (status == 0) return "info";
      else if (status == 1) return "success";
      else if (status == -1) return "danger";
      return "";
    },
    showLogView(id) {
      OrderLogList({ ID: id }).then(res => {
        if (res.m == 1) {
          this.logList = res.d;
          this.logDialogVisible = true;
        }
      });
    },
    async search() {
      this.table.pageIndex = 1;
      await this.getList();
    },
    async getList() {
      this.table.listLoading = true;
      this.searchData.pageSize = this.table.pageSize;
      if (this.searchData.SaleTime && this.searchData.SaleTime.length > 0) {
        this.searchData.StartTime = this.searchData.SaleTime[0] + " 00:00:00";
        this.searchData.EndTime = this.searchData.SaleTime[1] + " 23:59:59";
      }
      this.searchData.pageIndex = this.table.pageIndex;
      await DigitalCollectionOrderList(this.searchData)
        .then(res => {
          this.table.listLoading = false;
          if (res != null && res.m == 1) {
            this.table.pageData = res.d;
            this.table.totalCount = res.c;
          } else {
            this.table.pageData = [];
            this.table.totalCount = 0;
          }
        })
        .catch(async () => {
          this.table.listLoading = false;
        });
    },
    doPagination(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.getList();
    }
  },
  mounted() {
    this.getList();
  }
};
</script>
<style scoped>
</style>
