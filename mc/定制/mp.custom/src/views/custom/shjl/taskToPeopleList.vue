<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <customTable ref="customTab" @selection-change="handleSelectionChange" v-model="searchData"
                   :SearchFun="qryTaskInfoToPeoplePage">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="所属商家">
                  <el-input v-model="searchData.storeName" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="店员姓名">
                  <el-input v-model="searchData.clerkName" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="状态">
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
          <el-button size="small" @click="batchExamineDialog()" type="primary">批量审核</el-button>
          <el-button size="small" @click="Export()" type="primary">导 出</el-button>
        </template>

        <template #TableContent>
          <el-table-column type="selection" width="55" :selectable="selectable"></el-table-column>
          <el-table-column prop="userId" label="店员ID"></el-table-column>
          <el-table-column prop="clerkName" label="店员姓名" show-overflow-tooltip></el-table-column>
          <el-table-column prop="storeName" label="所属商家" show-overflow-tooltip></el-table-column>
          <el-table-column prop="taskId" label="任务ID"></el-table-column>
          <el-table-column prop="taskName" label="任务名称"></el-table-column>
          <el-table-column prop="taskImplementTime" width="180" label="任务执行时间"></el-table-column>
          <el-table-column prop="finishCount" width="140" label="任务完成数（个）"></el-table-column>
          <el-table-column prop="rewardGoldCoins" width="160" label="任务奖励金额（金币）"></el-table-column>
          <el-table-column prop="examineStatusStr" width="80" label="状态"></el-table-column>
          <el-table-column prop="examineResultStr" width="80" label="审批结果"></el-table-column>
          <el-table-column prop="examineName" label="审核人员" show-overflow-tooltip></el-table-column>
          <el-table-column prop="examineTime" width="150" label="审核时间" :formatter='dateFormat'></el-table-column>
          <el-table-column prop="operation" label="操作">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" @click="toExamineDetail(row)" v-if="row.examineStatus === 0">审核
              </el-button>
              <el-button type="text" size="small" @click="toExamineDetail(row)" v-if="row.examineStatus === 1">查看审核详情</el-button>
            </template>
          </el-table-column>
        </template>
      </customTable>
      <el-dialog
          title="批量审批"
          :visible.sync="dialogVisible"
          width="40%"
          :before-close="handleClose"
          center>
        <el-input type="textarea" :rows="6" v-model="batchUpdateForm.content" placeholder="请输入审批建议"
                  style="width:100%"></el-input>
        <span slot="footer" class="dialog-footer">
        <el-button @click="reject()">驳 回</el-button>
        <el-button type="primary" @click="pass()">审 批</el-button>
        </span>
      </el-dialog>

      <el-drawer
          title="审核详情"
          :with-header="false"
          v-if="drawer"
          :visible.sync="drawer"
          :direction="direction"
          size="60%"
          :before-close="handleCloseDetail">
        <el-form ref="detailForm" :model="detailForm" label-width="140px" >
          <div class="portlet-title">任务概况</div>
          <el-form-item label="姓名:" label-width="130px" style="margin-bottom: 0px">
            <span class="spanInput">{{ detailForm.clerkName }}</span>
          </el-form-item>
          <el-form-item label="所属商家:" label-width="130px" style="margin-bottom: 0px">
            <span class="spanInput">{{ detailForm.storeName }}</span>
          </el-form-item>
          <el-form-item label="任务名称:" label-width="130px" style="margin-bottom: 0px">
            <span class="spanInput">{{ detailForm.taskName }}</span>
          </el-form-item>
          <el-form-item label="任务编号:" label-width="130px" style="margin-bottom: 0px">
            <span class="spanInput">{{ detailForm.taskId }}</span>
          </el-form-item>
          <el-form-item label="任务审核周期:" label-width="130px" style="margin-bottom: 0px">
            <span class="spanInput">{{ detailForm.taskImplementTime }}</span>
          </el-form-item>
          <el-form-item label="任务完成情况:" label-width="130px" style="margin-bottom: 0px">
            <span class="spanInput">{{ detailForm.finishContent }}</span>
          </el-form-item>
          <el-form-item label="审批结果:" label-width="130px" style="margin-bottom: 0px">
            <span class="spanInput">{{ detailForm.examineResultStr }}</span>
          </el-form-item>
          <br>
          <div class="portlet-title">任务详情</div>
          <customTable ref="customTab2" v-model="searchDetailData" :SearchFun="qryTaskInfoDetailPage" :hasSearchBtn="false">
            <template #TableContent>
              <el-table-column type="index" label="序号"></el-table-column>
              <el-table-column prop="customerNickName" label="客户昵称" show-overflow-tooltip></el-table-column>
              <el-table-column prop="uId" label="UID" show-overflow-tooltip></el-table-column>
              <el-table-column prop="phone" label="联系方式"></el-table-column>
              <el-table-column prop="taskFinishNodeName" label="完成任务节点" show-overflow-tooltip></el-table-column>
              <el-table-column prop="taskFinishTime" label="任务完成时间" :formatter='dateFormat'></el-table-column>
              <el-table-column prop="rewardGoldCoins" label="奖励金额（金币）"></el-table-column>
            </template>
          </customTable>
          <div style="float: right" v-if="this.detailForm.examineStatus === 0">
            <el-button type="primary" @click="passDetail()">审 核</el-button>
            <el-button type="primary" @click="rejectDialogVisible = true">驳 回</el-button>
            <span>&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp</span>
          </div>
        </el-form>
      </el-drawer>
      <el-dialog
          title="驳回理由"
          :visible.sync="rejectDialogVisible"
          width="40%"
          :before-close="handleCloseReject"
          center>
        <el-input type="textarea" :rows="6" v-model="detailUpdateForm.content" placeholder="请输入驳回理由，不超过100字"
                  style="width:100%"></el-input>
        <span slot="footer" class="dialog-footer">
        <el-button @click="rejectDialogVisible = false">取 消</el-button>
        <el-button type="primary" @click="rejectDetail()">确 定</el-button>
        </span>
      </el-dialog>
    </div>
  </div>
</template>

<script>
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";
import {
  qryTaskInfoToPeoplePage,
  batchExamineTask,
  qryTaskInfoDetailPage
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
      detailForm: {
        clerkName: "",
        storeName: "",
        taskName: "",
        taskId: null,
        taskImplementTime: "",
        finishContent: "",
        examineResultStr: "",
        examineStatus: null,
        id: null
      },
      drawer: false,
      direction: 'rtl',
      searchData: {
        storeName: "",
        clerkName: "",
        examineStatus: null,
        taskId: null,
        taskImplement: ""
      },
      searchDetailData: {
        userId: null,
        taskId: null,
        taskImplement: "",
        examineStatus: null
      },
      multipleSelection: [],
      batchUpdateForm: {
        content: "",
        ids: [],
        updateType: null
      },
      detailUpdateForm: {
        content: "",
        ids: [],
        updateType: null
      },
      dialogVisible: false,
      rejectDialogVisible: false,
      examineStatusAll: [
        {
          value: 0,
          label: '待审核',
        },
        {
          value: 1,
          label: '已审核',
        }
      ],
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    if (this.$route.query.t) {
      this.searchData.taskId = Number(this.$route.query.t)
    }
    if (this.$route.query.date) {
      this.searchData.taskImplement = this.$route.query.date
    }
    if (this.$route.query.status) {
      this.searchData.examineStatus = Number(this.$route.query.status)
    }
  },
  methods: {
    dateFormat(row, column) {
      if (row[column.property] !== null) {
        return moment(row[column.property]).format('YYYY-MM-DD HH:mm:ss')
      } else {
        return null
      }
    },
    //导出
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
      window.location.href = `${process.env.VUE_APP_LOCAL}api/customv3/SHJLMp/downloadTaskInfoToPeople?${parm}`
    },
    //批量勾选
    handleSelectionChange(val) {
      this.multipleSelection = val;
    },
    //置灰
    selectable(row) {
      if (row.examineStatus === 0) {
        return true;
      }
      return false;
    },
    //打开批量审批窗口
    batchExamineDialog() {
      if (this.multipleSelection.length < 1) {
        this.$message.error("未勾选列表选项");
      } else {
        this.dialogVisible = true;
        this.multipleSelection.forEach(e => this.batchUpdateForm.ids.push(e.id));
      }
    },
    //关闭批量审批窗口
    handleClose(done) {
      this.$confirm('确认关闭？')
          .then(_ => {
            done();
            this.batchUpdateForm.ids = [];
          }).catch(_ => {
      });
    },
    //打开详情驳回理由窗口
    handleCloseReject(done) {
      this.$confirm('确认关闭？')
          .then(_ => {
            done();
            this.batchUpdateForm.content = "";
          }).catch(_ => {
      });
    },
    //批量审批驳回
    reject() {
      this.batchUpdateForm.updateType = 2
      if (this.batchUpdateForm.content === "" || this.batchUpdateForm.content === null) {
        this.$message.error("请输入驳回原因");
        return;
      }
      batchExamineTask(this.batchUpdateForm).then(res => {
        if (res.m === 1) {
          if (res.d.bizCode === 1) {
            this.$message.success("审批成功");
            this.dialogVisible = false;
            this.$refs.customTab.getList();
          } else {
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.m);
        }
        this.dialogVisible = false;
        this.batchUpdateForm.ids = [];
        this.batchUpdateForm.content = "";
      })
    },
    //详情审批驳回
    rejectDetail() {
      this.detailUpdateForm.updateType = 2
      this.detailUpdateForm.ids.push(this.detailForm.id)
      if (this.detailUpdateForm.content === "" || this.detailUpdateForm.content === null) {
        this.$message.error("请输入驳回原因");
        return;
      }
      batchExamineTask(this.detailUpdateForm).then(res => {
        if (res.m === 1) {
          if (res.d.bizCode === 1) {
            this.$message.success("审批成功");
            this.rejectDialogVisible = false;
            this.drawer = false;
            this.$refs.customTab.getList();
          } else {
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.m);
        }
        this.detailUpdateForm.ids = [];
        this.detailUpdateForm.content = "";
        this.rejectDialogVisible = false;
      })
    },
    //批量审批通过
    pass() {
      this.batchUpdateForm.updateType = 1
      batchExamineTask(this.batchUpdateForm).then(res => {
        if (res.m === 1) {
          if (res.d.bizCode === 1) {
            this.$message.success("审批成功");
            this.dialogVisible = false;
            this.$refs.customTab.getList();
          } else {
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.m);
        }
        this.dialogVisible = false;
        this.batchUpdateForm.ids = [];
        this.batchUpdateForm.content = "";
      })
    },
    //详情审批通过
    passDetail(){
      this.$confirm("确认审核通过?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      }).then(() => {
        this.detailUpdateForm.updateType = 1
        this.detailUpdateForm.ids.push(this.detailForm.id)
        batchExamineTask(this.detailUpdateForm).then(res => {
          if (res.m === 1) {
            if (res.d.bizCode === 1) {
              this.$message.success("审批成功");
              this.drawer = false;
              this.$refs.customTab.getList();
            } else {
              this.$message.error(res.d.msg);
            }
          } else {
            this.$message.error(res.m);
          }
          this.detailUpdateForm.ids = [];
          this.detailUpdateForm.content = "";
        })
      }).catch(() => {
      });
    },
    //关闭详情抽屉
    handleCloseDetail(done) {
      this.$confirm('确认关闭？')
          .then(_ => {
            done();
            this.searchDetailData = {}
            this.detailForm = {}
            this.detailUpdateForm = {}
          })
          .catch(_ => {
          });
    },
    //打开详情抽屉
    toExamineDetail(row) {
      this.drawer = true;
      this.detailForm = row;
      var finishCount;
      if (row.finishCount === null) {
        finishCount = 0;
      } else {
        finishCount = row.finishCount;
      }
      var finishrRewardAmount;
      if (row.rewardAmount === null) {
        finishrRewardAmount = 0;
      } else {
        finishrRewardAmount = row.rewardAmount;
      }
      this.detailForm.finishContent = "任务完成数" + finishCount + "个；合计奖励金额￥" + finishrRewardAmount;
      if (row.examineResult !== null) {
        if (row.examineResult === 1) {
          this.detailForm.examineResultStr = "驳回"
        } else if (row.examineResult === 2) {
          this.detailForm.examineResultStr = "审核通过"
        }
      }
      this.searchDetailData.userId = row.userId;
      this.searchDetailData.taskId = row.taskId;
      this.searchDetailData.taskImplement = row.taskImplement;
      if (row.examineStatus === 0) {
        this.searchDetailData.examineStatus = 0;
      }
    },
    qryTaskInfoToPeoplePage: qryTaskInfoToPeoplePage,
    qryTaskInfoDetailPage: qryTaskInfoDetailPage
  }
};
</script>
<style scoped>
.portlet-title {
  margin-bottom: 10px;
  padding: 0 30px;
  background: #eee;
  color: #666;
  font-size: 16px;
  line-height: 40px;
  font-weight: bold;
}

.spanInput {
  font-size: 12.5px;
  color: #606266;
}

</style>
