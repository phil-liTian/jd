<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>

      <customTable ref="customTab" v-model="searchData" :SearchFun="getInviteRecordList">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="活动ID">
                  <el-input placeholder="活动ID" v-model="searchData.activityID" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="手机号">
                  <el-input placeholder="手机号" v-model="searchData.mobile" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="参与时间">
                  <custom-date-time
                    ref="custombeginEnd"
                    v-model="searchData"
                    beginKey="timeStart"
                    endKey="timeEnd"
                  ></custom-date-time>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>

        </template>

        <template #TableContent>
          <el-table-column prop="recordNo" width="150" label="记录编号"></el-table-column>
          <el-table-column prop="activityID" width="80" label="活动ID"></el-table-column>
          <el-table-column prop="activityTitle" label="活动标题"></el-table-column>
          <el-table-column prop="userID" width="100" label="用户ID"></el-table-column>
          <el-table-column prop="mobile" width="150" label="手机号"></el-table-column>
          <el-table-column prop="cardTitle" label="参与卡级"></el-table-column>
          <el-table-column prop="cardTitleUP" label="目标卡级"></el-table-column>
          <el-table-column prop="createTime" label="参与时间"></el-table-column>
          <el-table-column prop="type" label="记录类型">
            <template slot-scope="{ row }">
              <el-tag v-if="row.type != null" :type="typeStatusCssInit(row.type)">{{ row.typeStr  }}</el-tag>
            </template>
          </el-table-column>

          <el-table-column prop="rewardStatus" label="奖励状态">
            <template slot-scope="{ row }">
              <el-tag v-if="row.rewardStatus != null" :type="rewardStatusCssInit(row.rewardStatus)">{{ row.rewardStatusStr  }}</el-tag>
            </template>
          </el-table-column>

          <el-table-column prop="operation" width="200" label="操作">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" v-if="row.rewardStatus == 1 || row.rewardStatus == 4" @click="showRewardLogs(row.id)">查看奖励 </el-button>
            </template>
          </el-table-column>
        </template>
      </customTable>


      <el-dialog title="奖励记录" :visible.sync="dialogRewardLogVisible">
      <el-table :data="rewardLogsData">
        <el-table-column property="createTime" label="操作时间" width="200">
          <template slot-scope="{ row }">
            {{ $moment(row.createTime).format("YYYY-MM-DD HH:mm:ss") }}
          </template>
        </el-table-column>
        <el-table-column property="status" label="状态" width="200">
          <template slot-scope="{ row }">
            {{ rewardLogStatusStrInit(row.status) }}
          </template>
        </el-table-column>
        <el-table-column property="remarks" label="奖励内容">
          <template slot-scope="{ row }">
            <span v-if="row.type == 1"> 奖励积分：{{ row.bonus }}</span>
            <span v-if="row.type == 2"> 奖励券：{{ row.name }}</span>
            <span v-if="row.type == 3"> 奖励提货卡ID：{{ row.cardActID }}</span>
          </template>
        </el-table-column>
      </el-table>
    </el-dialog>

      

    </div>
  </div>
</template>
<script>
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";

import { mapGetters } from "vuex";
import {
  GetInviteRecordList,
  GetInviteRecordRewardList
} from "@/api/dfxtd-api";

export default {
  components: {
    customTable,
    customDateTime
  },
  data() {
    return {
      formData: {},
      searchData: {
        mobile: "",
        activityID: null,
        timeStart: "",
        timeEnd: ""
      },
      dialogRewardLogVisible: false,
      rewardLogsData: [],
    
    
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.searchData.activityID = this.$route.query.id || null;
  },
  methods: {
    getInviteRecordList: GetInviteRecordList,
    rewardLogStatusStrInit(status){
      if (status == 1) return "成功";
      else if (status == 2) return "回退成功";
      else if (status == -1) return "失败";
      else if (status == -2) return "回退失败";
      else return "";
    },
    typeStatusCssInit(status) {
      if (status == 1) return "success";
      else if (status == 2) return "warning";
      else return "info";
    },
    rewardStatusCssInit(status) {
      if (status == 1 || status == 4) return "success";
      else if (status == 2 || status == 3) return "warning";
      else if (status == 5) return "danger";
      else return "info";
    },

    showRewardLogs(oid) {
      GetInviteRecordRewardList({ id: oid }).then(response => {
        if (response.m == 1 && response.d) {
          if (response.d.bizCode == 1) {
            this.rewardLogsData = response.d.data;
            this.dialogRewardLogVisible = true;
          } else {
            this.$message.error(response.d.msg || "网络异常，请稍后重试");
          }
        } else {
          this.$message.error(response.e || "网络异常，请稍后重试");
        }
      });
    },




  }
};
</script>
<style lang="scss" scoped>
</style>