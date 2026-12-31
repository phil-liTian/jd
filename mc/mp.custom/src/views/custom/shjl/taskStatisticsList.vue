<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <customTable ref="customTab" v-model="searchData" :SearchFun="qryTaskStatisticsPage">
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
                <el-form-item label="任务名称">
                  <el-input v-model="searchData.taskName" clearable></el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="任务ID">
                  <el-input @keyup.native="UpNumber" @keydown.native="UpNumber"
                            v-model="searchData.taskId" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="任务状态">
                  <el-select v-model="searchData.taskStatus" clearable style="width:100%">
                    <el-option
                        v-for="item in taskStatusAll"
                        :key="item.value"
                        :label="item.label"
                        :value="item.value"
                    >
                    </el-option>
                  </el-select>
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
          <el-table-column prop="clerkName" label="店员姓名"></el-table-column>
          <el-table-column prop="storeName" label="所属商家"></el-table-column>
          <el-table-column prop="taskId" label="任务ID"></el-table-column>
          <el-table-column prop="taskName" label="任务名称"></el-table-column>
          <el-table-column prop="taskTime" width="200" label="任务周期"></el-table-column>
          <el-table-column prop="taskStatusStr" label="任务状态"></el-table-column>
          <el-table-column prop="taskFinishCount" label="任务完成数（个）"></el-table-column>
          <el-table-column prop="rewardGoldCoins" label="奖励金额（金币）"></el-table-column>
          <el-table-column prop="operation" label="操作">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" @click="qryTaskStatisticsDetail(row)" >查看任务详情</el-button>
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
  qryTaskStatisticsPage
} from "@/api/shjl-api";

import { mapGetters } from "vuex";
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
        taskStatus: null
      },
      taskStatusAll: [
        {
          value: 0,
          label: '未开始',
        },
        {
          value: 1,
          label: '进行中',
        },
        {
          value: 2,
          label: '已结束',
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
    UpNumberUserId(e){
      this.searchData.userId = e.target.value.replace(/[^\d]/g, '')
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
      window.location.href = `${process.env.VUE_APP_LOCAL}api/customv3/SHJLMp/downloadTaskStatistics?${parm}`
    },
    qryTaskStatisticsDetail(row){
      this.$router.push(`taskStatisticsDetail?mallID=${this.mallId}&u=${row.userId}&t=${row.taskId}`);
    },
    qryTaskStatisticsPage: qryTaskStatisticsPage
  }
};
</script>
<style scoped>
</style>
