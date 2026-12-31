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
              <el-col :span="8">
                <el-form-item label="支付状态">
                  <el-select
                    v-model="searchData.PayStatus"
                    style="width: 100%"
                    clearable
                    placeholder="请选择状态"
                  >
                    <el-option :value="1" label="待支付"></el-option>
                    <el-option :value="2" label="支付成功"></el-option>
                    <el-option :value="-2" label="支付超时"></el-option>
                    <el-option :value="4" label="退款成功"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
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
                <el-form-item label="购买时间">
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
            <el-table-column prop="OrderNo"  width="160" label="订单编号"></el-table-column>
            <el-table-column
              prop="CollectionName"
              label="藏品名称"
              width="180"
              :show-overflow-tooltip="true"
            ></el-table-column>
            <el-table-column prop="Mobile" label="购买人" width="110" ></el-table-column>
            <el-table-column label="购买时间" prop="CreateTime"  width="160" > </el-table-column>
            <el-table-column label="金额（元）" prop="FormatPrice" width="100"> </el-table-column>
            <el-table-column label="订单状态" prop="OrderStatus">
              <template slot-scope="scope">
                <el-tag :type="orderStatusCssInit(scope.row.OrderStatus)">{{
                  orderStatusInit(scope.row.OrderStatus)
                }}</el-tag>
              </template></el-table-column
            >

            <el-table-column label="支付状态">
              <template slot-scope="scope">
                <el-tag :type="orderPayStatusCssInit(scope.row.PayOrderStatus)">{{
                  orderPayStatusInit(scope.row.PayOrderStatus)
                }}</el-tag>
              </template>
            </el-table-column>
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
                <el-button
                  v-if="scope.row.PayOrderStatus == 2 && scope.row.CastingStatus != 2 && checkPermission('CollectionOrderRefund')" 
                  @click="refundOrder(scope.row.ID)"
                  type="text"
                  size="small"
                  >退款</el-button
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
import { DigitalCollectionOrderList, OrderLogList, OrderRefund } from "@/api/wuyeu-api";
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
      searchData: { Status: "" },
      logDialogVisible: false,
      logList: [],
      collectionID:0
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
      if (status == 0) return "交易中";
      else if (status == 1) return "交易成功";
      else if (status == -1) return "交易失败";
      return "";
    },
    castingStatusCssInit(status) {
      if (status == 1 || status == 0) return "info";
      else if (status == 2) return "success";
      return "danger";
    },
    orderStatusCssInit(status) {
      if (status == 0) return "info";
      else if (status == 1) return "success";
      else if (status == -1) return "danger";
      return "info";
    },
    orderPayStatusInit(status) {
      if (status == 1) return "待支付";
      else if (status == 2) return "已支付";
      else if (status == 4) return "退款成功";
      else if (status == -2) return "支付超时";
      return "退款中";
    },
    orderPayStatusCssInit(status) {
      if (status == 1) return "info";
      else if (status == 2) return "success";
      else if (status == 4) return "success";
      else if (status == -2) return "danger";
      return "error";
    },
    refundOrder(id) {
      this.$confirm("是否执行该订单退款申请?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          OrderRefund({ ID: id }).then(res => {
            if (res.m == 1) {
              this.$message.success("退款申请成功");
              this.search();
            } else {
              this.$message.error("退款申请失败，" + res.e);
            }
          });
        })
        .catch(() => {});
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
       this.searchData.collectionID = this.collectionID;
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
     if (this.$route.query.cid && this.$route.query.cid > 0) {
       this.collectionID = this.$route.query.cid
     }
    this.getList();
  }
};
</script>
<style scoped>
</style>
