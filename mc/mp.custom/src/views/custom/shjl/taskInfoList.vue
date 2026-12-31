<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <customTable ref="customTab" v-model="searchData" :SearchFun="qryTaskInfoPage">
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
                <el-form-item label="任务状态">
                  <el-select v-model="searchData.examineStatus" clearable style="width:100%">
                    <el-option
                        v-for="item in examineStatusAll"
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
          <el-table-column prop="taskId" label="任务ID"></el-table-column>
          <el-table-column prop="taskName" label="任务名称"></el-table-column>
          <el-table-column prop="taskImplementTime" width="180" label="任务执行时间"></el-table-column>
          <el-table-column prop="finishCount" label="任务完成数（个）"></el-table-column>
          <el-table-column prop="rewardGoldCoins" width="180" label="任务奖励金额（金币）"></el-table-column>
          <el-table-column prop="examineStatusStr" label="状态"></el-table-column>
          <el-table-column prop="examineName" label="审批人" show-overflow-tooltip></el-table-column>
          <el-table-column prop="examineTime" label="审批完成时间" :formatter='dateFormat'></el-table-column>
          <el-table-column prop="operation" label="操作">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" @click="toPeopleList(row)"
                         v-if="row.examineStatus === 0 || row.examineStatus === 2">审核
              </el-button>
              <el-button type="text" size="small" @click="toPeopleList2(row)" v-if="row.examineStatus === 1">查看审核明细</el-button>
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
  qryTaskInfoPage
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
        examineStatus: null
      },
      examineStatusAll: [
        {
          value: 0,
          label: '待审核',
        },
        {
          value: 1,
          label: '已审核',
        },
        {
          value: 2,
          label: '审核中',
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
      window.location.href = `${process.env.VUE_APP_LOCAL}api/customv3/SHJLMp/downloadTaskInfo?${parm}`
    },
    toPeopleList(row){
        this.$router.push(`taskToPeopleList?mallID=${this.mallId}&date=${row.taskImplement}&t=${row.taskId}&status=0`);
    },
    toPeopleList2(row){
      this.$router.push(`taskToPeopleList?mallID=${this.mallId}&date=${row.taskImplement}&t=${row.taskId}`);
    },
    qryTaskInfoPage: qryTaskInfoPage
  }
};
</script>
<style scoped>
</style>
