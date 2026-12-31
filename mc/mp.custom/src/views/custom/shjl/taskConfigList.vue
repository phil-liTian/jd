<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <customTable ref="customTab" v-model="searchData" :SearchFun="qryTaskConfigPage">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="任务编号">
                  <el-input @keyup.native="UpNumber" @keydown.native="UpNumber"
                            v-model="searchData.id" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="任务名称">
<!--                  <el-select v-model="searchData.taskNameType" clearable style="width:100%">
                    <el-option
                        v-for="item in taskNameAll"
                        :key="item.value"
                        :label="item.label"
                        :value="item.value"
                    >
                    </el-option>
                  </el-select>-->
                  <el-input v-model="searchData.taskName" clearable></el-input>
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
          <el-button size="small" @click="saveTaskConfig()" type="primary">新增任务</el-button>
          <el-button size="small" @click="openTaskBaseConfig()" type="primary">基础配置</el-button>
        </template>

        <template #TableContent>
          <el-table-column prop="id" label="任务编号"></el-table-column>
          <el-table-column prop="taskName" label="任务名称"></el-table-column>
          <el-table-column prop="taskPriceStr" label="任务奖励"></el-table-column>
          <el-table-column prop="taskQuotaStr" width="90" label="任务额度"></el-table-column>
          <el-table-column prop="taskTime" width="200" label="任务周期"></el-table-column>
          <el-table-column prop="examineMonthDay" width="110" label="任务审核时间">
            <template slot-scope="scope">
              <span>每月{{ scope.row.examineMonthDay }}日</span>
            </template>
          </el-table-column>
          <el-table-column prop="taskEnableStatusStr" label="任务状态">
            <template slot-scope="scope">
              <span v-if="scope.row.taskEnableStatus === 0" style="color: #63a35c">
              正常
              </span>
              <span v-if="scope.row.taskEnableStatus === 2" style="color: #ee9900">
              冻结
              </span>
              <span v-if="scope.row.taskEnableStatus === 1">
              已结束
              </span>
            </template>
          </el-table-column>
          <el-table-column prop="lastUpdate" width="300" label="最后修改"></el-table-column>
          <el-table-column prop="operation" label="操作">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" @click="updateTask(row)" v-if="row.taskEnableStatusStr === '正常'">冻结
              </el-button>
              <el-button type="text" size="small" @click="updateTask(row)" v-if="row.taskEnableStatusStr === '冻结'">恢复
              </el-button>
              <el-button type="text" size="small" @click="updateTaskConfig(row.id)"
                         v-if="row.taskEnableStatusStr !== '已结束'">编辑
              </el-button>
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
  qryTaskConfigPage,
  updateTaskConfig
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
        id: null,
        taskNameType: null,
        taskStatus: null,
        taskName: ""
      },
      updateData: {
        updateType: null,
        id: null
      },
      taskNameAll: [
        {
          value: 1,
          label: '注册开卡',
        },
        {
          value: 2,
          label: '消费积分',
        },
        {
          value: 3,
          label: '电商',
        }
      ],
      taskStatusAll: [
        {
          value: 0,
          label: '正常',
        },
        {
          value: 2,
          label: '冻结',
        },
        {
          value: 1,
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
      this.searchData.id = e.target.value.replace(/[^\d]/g, '')
    },
    saveTaskConfig() {
      this.$router.push(`taskConfigEdit?mallID=${this.mallId}`);
    },
    updateTaskConfig(id) {
      this.$router.push(`taskConfigEdit?mallID=${this.mallId}&id=${id}`);
    },
    openTaskBaseConfig(){
      this.$router.push(`taskBaseConfig?mallID=${this.mallId}`);
    },
    updateTask(row) {
      var message = null;
      if (row.taskEnableStatus === 0) {
        this.updateData.updateType = 2;
        message = "冻结";
      } else if (row.taskEnableStatus === 2){
        this.updateData.updateType = 1;
        message = "恢复";
      }
      this.$confirm("此操作将会" + message + "此任务, 是否确认?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      }).then(() => {
        this.updateData.id = row.id;
        updateTaskConfig(this.updateData).then(res => {
          if (res.m === 1) {
            if (res.d.bizCode === 1) {
              this.$message.success("操作成功");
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
    qryTaskConfigPage: qryTaskConfigPage
  }
};
</script>
<style scoped>
</style>
