<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="100px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="订单编号：">
                  <el-input placeholder="请输入订单编号" v-model="searchData.OrderNo" clearable>
                  </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="用户ID：">
                  <el-input
                    placeholder="请输入用户ID"
                    v-model="searchData.UserId"
                    clearable
                    @input="handleInput"
                  >
                  </el-input>
                </el-form-item>
              </el-col>

              <el-col :span="8">
                <el-form-item label="会员卡号：">
                  <el-input placeholder="请输入会员卡号" v-model="searchData.CardNo" clearable>
                  </el-input>
                </el-form-item>
              </el-col>
            </el-row>

            <el-row>
              <el-col :span="8">
                <el-form-item label="手机号：">
                  <el-input placeholder="请输入手机号" v-model="searchData.Mobile" clearable>
                  </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="兑换时间">
                  <custom-date-time
                    ref="timeStr"
                    v-model="searchData"
                    beginKey="StartTime"
                    endKey="EndTime"
                  ></custom-date-time>
                </el-form-item>
              </el-col>

              <el-col :span="8">
                <el-form-item label="订单状态">
                  <el-select
                    v-model="searchData.Status"
                    clearable
                    placeholder="请选择"
                    class="wd-400"
                  >
                    <el-option :value="2" label="兑换成功"></el-option>
                    <el-option :value="1" label="兑换失败"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>

            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="getList(1)"
                >查询</el-button
              >
            </el-form-item>
          </el-form>
        </div>

        <div class="mg-operation-box">
          <el-button plain size="small" @click="Export()" type="primary">导出</el-button>
        </div>

        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
            <el-table-column prop="OrderNo" label="订单编号"></el-table-column>
            <el-table-column prop="UserId" label="用户Id" width="140"></el-table-column>
            <el-table-column prop="CardNo" label="会员卡号" width="140"></el-table-column>
            <el-table-column prop="Mobile" label="手机号"></el-table-column>
            <el-table-column prop="Bonus" label="积分(消耗)"></el-table-column>
            <el-table-column prop="ThePoint" label="The Point积分(获得)" width="150">
              <template slot-scope="{ row }">
                {{ "+"+row.ThePoint }}
              </template></el-table-column
            >
            <el-table-column prop="CreateTime" label="兑换时间" width="180"></el-table-column>
            <el-table-column prop="StatusName" label="订单状态" width="180"></el-table-column>
            <el-table-column prop="Remarks" label="说明" width="180">
              <template slot-scope="{ row }">
                {{ row.Status == 1 ? row.Remarks : "" }}
              </template>
            </el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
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
  </div>
</template>

<script>
import Pagination from "@/components/Pagination"; // Secondary package based on el-pagination
import { getExchangeRecordPage, exchangeRecordExport} from "@/api/xhj-api";
import customDateTime from "@/components/customDateTimeV2";
import { mapGetters } from "vuex";
import { MemberCardConfig } from "@/api/common";
import moment from "moment";
export default {
  components: { Pagination, customDateTime },
  data() {
    return {
      searchData: {
        pageIndex: 1,
        pageSize: 10
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 20,
        listLoading: true
      },
      tableData: [],
      dialogOrderVisible: false,
      blackOrders: [],
      currentBlackID: 0,
      memberCardConfigData: []
    };
  },
  mounted() {
    this.getList();
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    handleInput(value) {
      // 使用正则表达式限制输入值只能为正整数
      this.searchData.UserId = value.replace(/[^0-9]/g, "");
    },
    async getList(c) {
      if (c) {
        this.table.pageIndex = 1;
        this.searchData.pageIndex = 1;
        this.searchData.pageSize = 10;
      }
      this.searchData.ReserveTime_Start = null;
      this.searchData.ReserveTime_End = null;
      if (this.searchData.ReserveTime) {
        this.searchData.ReserveTime_Start = this.searchData.ReserveTime[0] + " 00:00:00";
        this.searchData.ReserveTime_End = this.searchData.ReserveTime[1] + " 23:59:59";
      }

      getExchangeRecordPage(this.searchData).then(response => {
        if (response.m == 1) {
          this.tableData = response.d.data.data;
          this.table.total = response.d.data.totalCount;
        }
        this.table.listLoading = false;
      });
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.searchData.pageIndex = this.table.pageIndex;
      this.searchData.pageSize = this.table.pageSize;
      this.getList();
    },
    Export() {
      exchangeRecordExport(this.searchData).then(res => {
        if (res.d && res.d.bizCode == 1) {
          this.$confirm("导出成功是否到下载中心下载?", "提示", {
            confirmButtonText: "确定",
            cancelButtonText: "取消",
            type: "warning"
          })
            .then(() => {
              let gourl = `${process.env.VUE_APP_DownloadCenter}?mallID=${this.mallId}`;
              console.log(gourl);
              window.open(gourl);
            })
            .catch(() => {});
        } else {
          //this.$message.error(response.e);
        }
      });
    }
  }
};
</script>
<style scoped>
.top20 {
  margin-top: 20px;
}
.max {
  width: 100%;
}
.tiaozhengtip {
  margin-top: 10px;
  margin-left: 10px;
}
</style>
