<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="任务名称">
                  <el-input v-model="searchData.PlanName" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="手机号">
                  <el-input v-model="searchData.Mobile" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="会员卡号">
                  <el-input v-model="searchData.CardNo" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="奖励时间">
                  <custom-date-time
                    ref="showTimeStr"
                    v-model="searchData"
                    beginKey="CreateTimeStart"
                    endKey="CreateTimeEnd"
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
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
            <el-table-column label="用户信息" align="center">
              <el-table-column prop="Mobile" label="手机号" align="center"></el-table-column>
              <el-table-column prop="CardNo" label="会员卡号"> </el-table-column>
            </el-table-column>
            <el-table-column label="任务信息" align="center">
              <el-table-column prop="QuestId" label="任务ID" align="center"></el-table-column>
              <el-table-column prop="PlanName" label="任务名称"> </el-table-column>
              <el-table-column prop="PlanId" label="IMS规则编号"> </el-table-column>
            </el-table-column>
            <el-table-column label="奖励信息" align="center">
              <el-table-column prop="" label="奖励积分">
                <template slot-scope="{ row }"> 
                   <span v-if="!row.HasRewardBonus">无</span>
                    <span v-else> {{ row.RewardBonus }}积分 </span>
                  </template>
              </el-table-column>
              <el-table-column prop="" label="奖励积分状态">
                <template slot-scope="{ row }">
                    <span v-if="!row.HasRewardBonus">无</span>
                  <span v-else-if="!row.RewardBonusStatus">待处理</span>
                  <span v-else-if="row.RewardBonusStatus == 1">成功</span>
                  <span v-else-if="row.RewardBonusStatus == -2">超时</span>
                  <span v-else-if="row.RewardBonusStatus == -1">{{
                    row.RewardBonusStatusRemarks
                  }}</span>
                </template>
              </el-table-column>
              <el-table-column prop="" label="奖励绿心">
                <template slot-scope="{ row }">
                   <span v-if="!row.HasRewardGreenBonus">无</span>
                    <span v-else>  {{ row.RewardGreenBonus }}绿心 </span>
                </template>
              </el-table-column>
              <el-table-column prop="" label="奖励绿心状态">
                <template slot-scope="{ row }">
                  <span v-if="!row.HasRewardGreenBonus">无</span>
                  <span v-else-if="!row.RewardGreenBonusStatus">待处理</span>
                  <span v-else-if="row.RewardGreenBonusStatus == 1">成功</span>
                  <span v-else-if="row.RewardGreenBonusStatus == -1">{{
                    row.RewardGreenBonusStatusRemarks
                  }}</span>
                </template>
              </el-table-column>
              <el-table-column prop="" label="证书">
                <template slot-scope="{ row }"> 
                     <span v-if="!row.HasCertificate">无</span>
                     <span v-else-if="row.CertificateStatus == 1">颁发成功</span>
                     <span v-else-if="row.CertificateStatus == 0">已颁发过</span>
                </template>
              </el-table-column>
              <el-table-column prop="CreateTime" label="奖励时间">
                <template slot-scope="{ row }">
                  {{ $moment(row.CreateTime).format("YYYY-MM-DD HH:mm:ss") }}
                </template>
              </el-table-column>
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
import Pagination from "@/components/Pagination";
import customDateTime from "@/components/customDateTimeV2";
import { getGreenMemberQuestRecord } from "@/api/xtd-api";
import { mapGetters } from "vuex";
export default {
  components: { Pagination, customDateTime },
  data() {
    return {
      searchData: {
        pageIndex: 1,
        pageSize: 10,
        QuestId: "",
        PlanName: "",
        Mobile: "",
        CardNo: "",
        CreateTimeStart: "",
        CreateTimeEnd: ""
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        listLoading: true
      },
      tableData: []
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.searchData.QuestId = this.$route.query.questId || "";
    this.getList();
  },
  methods: {
    getList(c) {
      if (c) {
        this.searchData.pageIndex = 1;
        this.searchData.pageSize = 10;
      }

      getGreenMemberQuestRecord(this.searchData).then(response => {
        if (response.m == 1 && response.d) {
          if (response.d.bizCode == 1) {
            this.tableData = response.d.data.data;
            this.table.total = response.d.data.totalCount;
            if (c) {
              this.table.pageIndex = 1;
              this.table.pageSize = 10;
            }
          } else {
            this.$message.error(response.d.msg || "网络异常，请稍后重试");
          }
        } else {
          this.$message.error(response.e || "网络异常，请稍后重试");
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
.upload-demo {
  display: inline-block;
  margin-left: 10px;
}
</style>
