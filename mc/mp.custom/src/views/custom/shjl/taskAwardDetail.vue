<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <customTable ref="customTab" v-model="searchData" :SearchFun="qryAwardToPeoplePage">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="用户ID">
                  <el-input @keyup.native="UpNumberUserId" @keydown.native="UpNumberUserId"
                            v-model="searchData.userId" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="店员姓名">
                  <el-input v-model="searchData.clerkName" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
              <el-form-item label="任务ID">
                <el-input @keyup.native="UpNumber" @keydown.native="UpNumber"
                          v-model="searchData.taskId" clearable></el-input>
              </el-form-item>
              </el-col>
            </el-row>
            <el-row>
<!--              <el-col :span="8">-->
<!--                <el-form-item label="任务名称">-->
<!--                  <el-input v-model="searchData.taskName" clearable></el-input>-->
<!--                </el-form-item>-->
<!--              </el-col>-->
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
        </template>

        <template #TableContent>
          <el-table-column prop="userId" label="用户ID"></el-table-column>
          <el-table-column prop="clerkName" label="店员姓名" show-overflow-tooltip></el-table-column>
          <el-table-column prop="storeName" label="所属商家" show-overflow-tooltip></el-table-column>
          <el-table-column prop="taskId" label="任务ID"></el-table-column>
          <el-table-column prop="taskName" label="任务名称"></el-table-column>
          <el-table-column prop="taskImplementTime" width="180" label="任务执行周期"></el-table-column>
          <el-table-column prop="finishCount" width="140" label="任务完成数">
            <template slot-scope="scope">
              <span>
                {{scope.row.finishCount}}个
              </span>
            </template>
          </el-table-column>
          <el-table-column prop="rewardAmount" width="140" label="任务奖励">
            <template slot-scope="scope">
              <span>
                {{scope.row.rewardAmount}}元
              </span>
            </template>
          </el-table-column>
          <el-table-column prop="examineStatusStr" width="80" label="是否审核"></el-table-column>
          <el-table-column prop="examineResultStr" width="80" label="审批结果"></el-table-column>
          <el-table-column prop="examineName" label="审核人" show-overflow-tooltip></el-table-column>
          <el-table-column prop="examineTime" width="150" label="审核时间" :formatter='dateFormat'></el-table-column>
          <el-table-column prop="settlementStatusStr" width="80" label="是否结算"></el-table-column>
          <el-table-column prop="settlementName" width="150" label="结算人员" show-overflow-tooltip></el-table-column>
          <el-table-column prop="settlementTime" width="150" label="结算时间" :formatter='dateFormat'></el-table-column>
        </template>
      </customTable>
    </div>
  </div>
</template>

<script>
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";
import {
  qryAwardToPeoplePage
} from "@/api/shjl-api";

import { mapGetters } from "vuex";
import moment from "moment";
export default {
  components: {
    customTable,
    customDateTime
  },
  data() {
    return {
      searchData: {
        userId: null,
        clerkName: "",
        taskName: "",
        taskId: null,
        settlementStatus: null,
        settlementName: "",
        taskImplement: ""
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
  mounted() {
    if (this.$route.query.t){
      this.searchData.taskId = Number(this.$route.query.t)
    }
    if (this.$route.query.date) {
      this.searchData.taskImplement = this.$route.query.date
    }
  },
  methods: {
    UpNumber(e){
      this.searchData.taskId = e.target.value.replace(/[^\d]/g, '')
    },
    UpNumberUserId(e){
      this.searchData.userId = e.target.value.replace(/[^\d]/g, '')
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
      window.location.href = `${process.env.VUE_APP_LOCAL}api/customv3/SHJLMp/downloadAwardToPeople?${parm}`
    },
    qryAwardToPeoplePage: qryAwardToPeoplePage
  }
};
</script>
<style scoped>
</style>
