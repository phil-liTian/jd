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
                <el-form-item label="用户ID">
                  <el-input placeholder="请输入用户ID" v-model="searchData.UserID" clearable>
                  </el-input>
                </el-form-item>
              </el-col>

              <el-col :span="8">
                <el-form-item label="会员卡号">
                  <el-input placeholder="请输入会员卡号" v-model="searchData.CardNo" clearable>
                  </el-input>
                </el-form-item>
              </el-col>

              <el-col :span="8">
                <el-form-item label="手机号">
                  <el-input placeholder="请输入手机号" v-model="searchData.Mobile" clearable>
                  </el-input>
                </el-form-item>
              </el-col>
            </el-row>

            <el-row>
              <el-col :span="8">
                <el-form-item label="姓名">
                  <el-input placeholder="请输入姓名" v-model="searchData.UserName" clearable>
                  </el-input>
                </el-form-item>
              </el-col>

              <el-col :span="8">
                <el-form-item label="退货渠道">
                  <el-select
                    v-model="searchData.Channel"
                    clearable
                    placeholder="请选择"
                    class="wd-400"
                  >
                    <el-option :value="1" label="后台"></el-option>
                    <el-option :value="2" label="开放接口"></el-option>
                    <el-option :value="3" label="支付宝口碑"></el-option>
                    <el-option :value="4" label="积分商城"></el-option>
                    <el-option :value="5" label="天猫云Mall"></el-option>
                    <el-option :value="6" label="微信商圈"></el-option>
                    <el-option :value="7" label="买单"></el-option>
                    <el-option :value="8" label="云闪付商圈"></el-option>
                    <el-option :value="9" label="AI识别拍照积分"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="客户经理账号">
                  <el-input
                    placeholder="请输入客户经理账号"
                    v-model="searchData.CmsUserName"
                    clearable
                  >
                  </el-input>
                </el-form-item>
              </el-col>
            </el-row>

            <el-row>
              <el-col :span="8">
                <el-form-item label="消费时间">
                  <custom-date-time
                    ref="tradeTimeStr"
                    v-model="searchData"
                    beginKey="TradeStartTime"
                    endKey="TradeEndTime"
                  ></custom-date-time>
                </el-form-item>
              </el-col>

              <el-col :span="8">
                <el-form-item label="消费金额">
                  <el-input
                    placeholder="最小值"
                    v-model="searchData.ConsumeMinAmount"
                    class="wd-100"
                  >
                  </el-input
                  >至
                  <el-input
                    size="medium"
                    placeholder="最大值"
                    v-model="searchData.ConsumeMaxAmount"
                    class="wd-100"
                  >
                  </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="退积分时间">
                  <custom-date-time
                    ref="refundEndTimeStr"
                    v-model="searchData"
                    beginKey="RefundStartTime"
                    endKey="RefundEndTime"
                    :disabled="true"
                  ></custom-date-time>
                </el-form-item>
              </el-col>
            </el-row>

            <el-row>
              <el-col :span="8">
                <el-form-item label="退货金额">
                  <el-input
                    placeholder="最小值"
                    v-model="searchData.ReturnMinAmount"
                    class="wd-100"
                  >
                  </el-input
                  >至
                  <el-input
                    size="medium"
                    placeholder="最大值"
                    v-model="searchData.ReturnMaxAmount"
                    class="wd-100"
                  >
                  </el-input>
                </el-form-item>
              </el-col>
            </el-row>

            <el-row> </el-row>

            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="getList(1)"
                >查询</el-button
              >
            </el-form-item>
          </el-form>
        </div>

        <div class="mg-operation-box"></div>

        <div class="mg-result-box">
          <el-table
            v-loading="table.listLoading"
            :data="tableData"
            ref="multipleTable"
            stripe
            @sort-change="tabSort"
          >
            <el-table-column prop="RefundNo" label="退积分编号" width="120"></el-table-column>
            <el-table-column prop="UserID" label="用户ID" ></el-table-column>
            <el-table-column prop="CardNo" label="会员卡号" width="140"></el-table-column>
            <el-table-column prop="Mobile" label="用户手机" width="140"></el-table-column>
            <el-table-column prop="UserName" label="姓名"></el-table-column>
            <el-table-column prop="CmsUserName" label="客户经理账号" width="150"></el-table-column>
            <el-table-column prop="ManagerRealName" label="客户经理姓名" width="150"></el-table-column>
            <el-table-column prop="MallName" label="项目" width="150"></el-table-column>
            <el-table-column prop="ShopName" label="商户"></el-table-column>
            <el-table-column prop="TradeTime" label="消费时间" width="180"></el-table-column>
            <el-table-column prop="TradeSerialNo" label="消费单号" width="160"></el-table-column>
            <el-table-column prop="ConsumeAmount" label="消费金额" sortable width="140"></el-table-column>
            <el-table-column prop="RefundTime" label="退积分时间" width="180"></el-table-column>
            <el-table-column prop="ReturnAmount" label="退货金额"></el-table-column>
            <el-table-column prop="ComsumeBonus" label="应退积分"></el-table-column>
            <el-table-column prop="RealBonus" label="实退积分"></el-table-column>
            <el-table-column prop="ChannelStr" label="退款渠道"></el-table-column>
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
import { getRefundConsumeBonus } from "@/api/ifs-api";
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
        pageSize: 10,
        RefundStartTime: moment(new Date()).format("YYYY-MM-DD 00:00:00"),
        RefundEndTime: moment(new Date())
          .add(1, "days")
          .format("YYYY-MM-DD 00:00:00")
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
    this.getMemberCardConfig();
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    tabSort(v1) {
      let sorttype = null;
      if (v1.order == "descending") {
        sorttype = 1;
      }else if(v1.order == "ascending"){
        sorttype = 2;
      }
      this.searchData.Sort = sorttype;
      this.getList(1);
    },
    getMemberCardConfig() {
      MemberCardConfig({}).then(res => {
        if (res.m == 1 && res.d && res.d.bizCode == 1 && res.d.data) {
          this.memberCardConfigData = res.d.data.sort((a, b) => {
            return a.CardLevel - b.CardLevel;
          });
        }
      });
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

      getRefundConsumeBonus(this.searchData).then(response => {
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
