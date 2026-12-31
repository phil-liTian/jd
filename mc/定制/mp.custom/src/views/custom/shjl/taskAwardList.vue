<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <customTable ref="customTab" v-model="searchData" :SearchFun="qryAwardInfoPage">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="任务ID">
                  <el-input @keyup.native="UpNumber" @keydown.native="UpNumber"
                            v-model="searchData.taskId" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="任务名称">
                  <el-input v-model="searchData.taskName" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="是否结算">
                  <el-select v-model="searchData.settlementStatus" clearable style="width:100%">
                    <el-option
                        v-for="item in settlementStatusAll"
                        :key="item.value"
                        :label="item.label"
                        :value="item.value"
                    >
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="结算人员">
                  <el-input v-model="searchData.settlementName" clearable></el-input>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button size="small" @click="Export()" type="primary">导 出</el-button>
          <el-button size="small" @click="toAwardDetail2()" type="primary">查看结算明细</el-button>
        </template>

        <template #TableContent>
          <el-table-column prop="taskId" label="任务ID"></el-table-column>
          <el-table-column prop="taskName" label="任务名称"></el-table-column>
          <el-table-column prop="taskImplementTime" width="180" label="任务执行时间"></el-table-column>
          <el-table-column prop="finishCount" label="任务完成数（个）"></el-table-column>
          <el-table-column prop="rewardGoldCoins" width="180" label="任务奖励金额（金币）"></el-table-column>
          <el-table-column prop="examineStatusStr" label="是否审核"></el-table-column>
          <el-table-column prop="settlementStatusStr" label="是否结算"></el-table-column>
          <el-table-column prop="settlementName" label="结算人员"></el-table-column>
          <el-table-column prop="settlementTime" label="结算时间" :formatter='dateFormat'></el-table-column>
          <el-table-column prop="operation" label="操作">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" @click="updateAwardInfo(row)"
                         v-if="row.examineStatus === 1 && row.settlementStatus === 0">结算
              </el-button>
              <el-button type="text" size="small" @click="toAwardDetail(row)">查看明细</el-button>
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>
  </div>
</template>

<script>
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";
import {
  qryAwardInfoPage,
  updateAwardInfo
} from "@/api/shjl-api";

import {mapGetters} from "vuex";
import moment from "moment";

export default {
  components: {
    customTable,
    customDateTime
  },
  data() {
    return {
      searchData: {
        taskId: null,
        taskName: "",
        settlementStatus: "",
        settlementName: ""
      },
      updateData: {
        updateType: null,
        id: null
      },
      settlementStatusAll: [
        {
          value: 0,
          label: '待结算',
        },
        {
          value: 1,
          label: '已结算',
        }
      ],
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    UpNumber(e){
      this.searchData.taskId = e.target.value.replace(/[^\d]/g, '')
    },
    dateFormat(row, column) {
      if (row[column.property] !== null) {
        return moment(row[column.property]).format('YYYY-MM-DD HH:mm:ss')
      } else {
        return null
      }
    },
    Export() {
      let data = {...this.searchData}
      let dataList = Object.entries(data)
      let _resResult = dataList.map((item) => {
        if (item[1] || item[1] === 0) {
          return item[0] + '=' + item[1]
        } else {
          return ''
        }
      })
      _resResult = _resResult.filter((item) => item)
      let parm = _resResult.join('&')
      window.location.href = `${process.env.VUE_APP_LOCAL}api/customv3/SHJLMp/downloadAwardInfo?${parm}`
    },
    updateAwardInfo(row) {
      var message1 = row.taskImplementTime;
      var message2 = row.taskName;
      this.$confirm("确认是否对" + message1 + "执行的" + message2 + "任务进行结算?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      }).then(() => {
        this.updateData.id = row.id;
        this.updateData.updateType = 1;
        updateAwardInfo(this.updateData).then(res => {
          if (res.m === 1) {
            if (res.d.bizCode === 1) {
              this.$message.success("结算成功");
              this.$refs.customTab.getList();
            } else {
              this.$message.error(res.d.msg);
            }
          } else {
            this.$message.error(res.m);
          }
        })
      }).catch(() => {
      });
    },
    toAwardDetail(row){
        this.$router.push(`taskAwardDetail?mallID=${this.mallId}&date=${row.taskImplement}&t=${row.taskId}`);
    },
    toAwardDetail2(){
      this.$router.push(`taskAwardDetail?mallID=${this.mallId}`);
    },
    qryAwardInfoPage: qryAwardInfoPage
  }
};
</script>
<style scoped>
</style>
