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
                <el-form-item label="会员卡等级">
                  <el-select
                    v-model="searchData.CardTypeID"
                    clearable
                    placeholder="请输入会员卡等级"
                    class="wd-400"
                  >
                    <el-option
                      :value="memberData.ID"
                      :label="memberData.Title"
                      v-for="memberData in memberCardConfigData"
                      :key="memberData.ID"
                    ></el-option>
                  </el-select>
                </el-form-item>
              </el-col>

              <el-col :span="8">
                <el-form-item label="录入渠道">
                  <el-select
                    v-model="searchData.ConsBonusOrigin"
                    clearable
                    placeholder="请选择"
                    class="wd-400"
                  >
                    <el-option :value="1" label="posbox"></el-option>
                    <el-option :value="2" label="扫码积分"></el-option>
                    <el-option :value="3" label="客服台积分"></el-option>
                    <el-option :value="4" label="拍照积分"></el-option>
                    <el-option :value="5" label="pos机"></el-option>
                    <el-option :value="6" label="线下CRM"></el-option>
                    <el-option :value="7" label="口碑"></el-option>
                    <el-option :value="8" label="平安付"></el-option>
                    <el-option :value="9" label="点评"></el-option>
                    <el-option :value="10" label="天猫云Mall"></el-option>
                    <el-option :value="11" label="微信商圈"></el-option>
                    <el-option :value="12" label="积分商城"></el-option>
                    <el-option :value="13" label="买单"></el-option>
                    <el-option :value="14" label="云闪付商圈"></el-option>
                    <el-option :value="15" label="AI识别拍照积分"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>

            <el-row>
              <el-col :span="8">
                <el-form-item label="客户经理">
                  <el-input placeholder="请输入客户经理" v-model="searchData.CmsUserName" clearable>
                  </el-input>
                </el-form-item>
              </el-col>

              <el-col :span="8">
                <el-form-item label="消费时间">
                  <custom-date-time
                    ref="tradeTimeStr"
                    v-model="searchData"
                    beginKey="TradeStartTime"
                    endKey="TradeEndTime"
                    :disabled="true"
                  ></custom-date-time>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="录入时间">
                  <custom-date-time
                    ref="enterTimeStr"
                    v-model="searchData"
                    beginKey="EnterStartTime"
                    endKey="EnterEndTime"
                  ></custom-date-time>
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

        <div class="mg-operation-box"></div>

        <div class="mg-result-box">
          <el-table
            v-loading="table.listLoading"
            :data="tableData"
            ref="multipleTable"
            stripe
            @sort-change="tabSort"
          >
            <el-table-column prop="userId" label="用户ID"></el-table-column>
            <el-table-column prop="cardNo" label="会员卡号" width="140"></el-table-column>
            <el-table-column prop="mobile" label="手机号" width="140"></el-table-column>
            <el-table-column prop="userName" label="姓名"></el-table-column>
            <el-table-column prop="cardTypeName" label="会员等级"></el-table-column>
            <el-table-column prop="cmsUserName" label="客户经理账号" width="150"></el-table-column>
            <el-table-column prop="managerRealName" label="客户经理姓名" width="150"></el-table-column>
            <el-table-column prop="mallName" label="项目" width="150"></el-table-column>
            <el-table-column prop="shopName" label="商户"></el-table-column>
            <el-table-column prop="commercialTypeName" label="业态"></el-table-column>
            <el-table-column prop="tradeTime" label="消费时间" width="180"></el-table-column>
            <el-table-column
              prop="amount"
              label="积分金额"
              sortable="custom"
              width="140"
            ></el-table-column>
            <el-table-column prop="bonus" label="积分"></el-table-column>
            <!-- <el-table-column prop="consBonusOrigin" label="录入渠道"></el-table-column> -->
            <el-table-column prop="consBonusOriginStr" label="录入渠道" width="140"></el-table-column>
            <el-table-column prop="enterTime" label="录入时间" width="180"></el-table-column>
            <el-table-column prop="tradeSerialNo" label="交易流水号" width="180"></el-table-column>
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
import { getConsumeBonus } from "@/api/ifs-api";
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
        TradeStartTime: moment(new Date()).format("YYYY-MM-DD 00:00:00"),
        TradeEndTime: moment(new Date())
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
    getMemberCardConfig() {
      MemberCardConfig({}).then(res => {
        if (res.m == 1 && res.d && res.d.bizCode == 1 && res.d.data) {
          this.memberCardConfigData = res.d.data.sort((a, b) => {
            return a.CardLevel - b.CardLevel;
          });
        }
      });
    },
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

      getConsumeBonus(this.searchData).then(response => {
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
