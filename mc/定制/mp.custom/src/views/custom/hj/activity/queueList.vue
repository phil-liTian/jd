<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>
          {{ this.$route.meta.title }}
        </h1>
      </div>

      <div class="mg-tit-msg">
        <h2 style="padding-left: 20px;">{{ queueMessage }}</h2>
        <h4 style="padding-right: 40px;">{{ queueDes }}</h4>
      </div>


      <customTable ref="customTab" v-model="searchData" :SearchFun="getQueueList" :hasSearchBtn="true" :PageSize="30">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="手机号">
                  <el-input placeholder="手机号" v-model="searchData.mobile" clearable></el-input>
                </el-form-item>

              </el-col>
              <el-col :span="8">
                <el-form-item label="排队状态">
                  <el-select v-model="searchData.status" clearable style="width:100%">
                    <el-option :label="'已叫号'" :value="1"></el-option>
                    <el-option :label="'排队中'" :value="2"></el-option>
                    <el-option :label="'已过号'" :value="3"></el-option>
                    <el-option :label="'已入场'" :value="4"></el-option>
                    <el-option :label="'已取消'" :value="5"></el-option>
                    <el-option :label="'已关闭'" :value="6"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <div v-if="queueConfig != null">
            <el-button plain size="small" v-if="queueConfig.openQueue == false" @click="openQueueConfig()"
              type="primary">设置并开启排队</el-button>

            <el-button plain size="small" v-if="queueConfig.openQueue == true && queueConfig.endQueue != true"
              @click="changeQueueConfigStatus(queueConfig.id, false)" type="primary">关闭排队</el-button>

            <el-button plain size="small" v-if="queueConfig.openQueue == true && queueConfig.endQueue != true"
              @click="refreshQueueList()" type="primary">刷新排队信息</el-button>

            <!-- <el-button plain size="small" v-if="queueConfig.openQueue == true && queueConfig.endQueue != true"
              @click="openQueueConfig()" type="primary">设置可排队人数</el-button> -->

            <el-button plain size="small"
              v-if="queueConfig.openQueue == true && queueConfig.allowOffline == true && queueConfig.endQueue != true"
              @click="dialogFormVisible = true" type="primary">排队取号</el-button>
          </div>

          <el-button plain style="margin-left: 10px;" size="small" @click="gotoList()" type="primary">历史排号列表</el-button>
          <el-button plain size="small" @click="gotoBlacklist()" type="primary">黑名单列表</el-button>
          <el-button plain size="small" @click="gotoActivityConfig()" type="primary">排号配置</el-button>

        </template>

        <template #TableContent>
          <el-table-column prop="recordNo" width="160" label="排队记录编号"></el-table-column>
          <el-table-column prop="signNo" width="160" label="排队号码"></el-table-column>
          <el-table-column prop="mobile" width="160" label="会员手机号"></el-table-column>
          <el-table-column prop="number" width="160" label="排队人数"></el-table-column>
          <el-table-column prop="sessionTime" width="160" label="场次信息"></el-table-column>
          <el-table-column prop="queueTime" width="160" label="排队时间"></el-table-column>
          <el-table-column prop="status" width="160" label="状态">
            <template slot-scope="{ row }">
              <el-tag v-if="row.status == 3 || row.status == 4 || row.status == 5 || row.status == 6"
                :type="orderStatusCssInit(row.status)">{{ orderStatusInit(row.status) }}</el-tag>
            </template>
          </el-table-column>

          <el-table-column prop="operation" label="操作" fixed="right">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" :disabled="row.status != 2" @click="changeQueueStatus(row.ID, 1)">叫号
              </el-button>
              <el-button type="text" size="small" :disabled="row.status != 1" @click="changeQueueStatus(row.ID, 2)">再次叫号
              </el-button>

              <el-button type="text" size="small" :disabled="row.status != 1" @click="changeQueueStatus(row.ID, 4)">入场核销
              </el-button>
              <el-button type="text" size="small" :disabled="row.status != 1" @click="changeQueueStatus(row.ID, 3)">过号
              </el-button>
              <el-button type="text" size="small" :disabled="row.status != 2" @click="changeQueueStatus(row.ID, 5)">取消排队
              </el-button>

              <el-button type="text" size="small" @click="showLogs(row.ID)">查看日志 </el-button>


              <span v-if="row.status == 1 && row.callWaitTime >= row.callAheadTime"
                style="color:red; padding-left: 100px;"> 已叫号，已等待时间 {{ row.callWaitTime }} 分钟</span>
              <span v-if="row.status == 1 && row.callWaitTime < row.callAheadTime"
                style="color:gray; padding-left: 100px;"> 已叫号，已等待时间 {{ row.callWaitTime }} 分钟</span>
              <!-- <span v-if="row.status != 1 && row.callTime != null"
                style="color:gray; padding-left: 100px;"> 等待时长： {{ row.callWaitTime }} 分钟</span> -->

            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>


    <el-dialog :visible.sync="dialogQueueConfig" title="排队配置">
      <el-form :model="queueConfig" label-position="right" label-width="300px" ref="dialogForm">

        <el-form-item label="设置当前最大活动排队可取号数量：" prop="rate">
          <el-input type="number" min="0" v-model="queueConfig.remainCount" style="width:50%"></el-input>
        </el-form-item>

        <el-form-item>
          <el-button type="primary" @click="saveQueueConfig()">保存</el-button>
          <el-button @click="dialogQueueConfig = false">取消</el-button>
        </el-form-item>
      </el-form>
    </el-dialog>

    <el-dialog :visible.sync="dialogFormVisible" title="员工取号">
      <el-form :model="dialogForm" label-position="right" label-width="190px" ref="dialogForm" :rules="dialogRules">

        <el-form-item label="排队人手机号：" prop="mobile">
          <el-input v-model="dialogForm.mobile" placeholder="排队人手机号" autocomplete="off" style="width: 70%"></el-input>
        </el-form-item>
        <el-form-item label="排队人数：" prop="number">
          <el-input placeholder="排队人数" type="number" min="0" v-model="dialogForm.number" style="width:70%"></el-input>
        </el-form-item>

        <el-form-item>
          <el-button type="primary" @click="offlineQueue()">保存</el-button>
          <el-button @click="dialogFormVisible = false">取消</el-button>
        </el-form-item>
      </el-form>
    </el-dialog>

    <el-dialog title="日志记录" :visible.sync="dialogLogVisible">
      <el-table :data="logsData">
        <el-table-column property="operatorTime" label="操作时间" width="200">
          <template slot-scope="{ row }">
            {{ $moment(row.operatorTime).format("YYYY-MM-DD HH:mm:ss") }}
          </template>
        </el-table-column>
        <el-table-column property="operatorName" label="操作人" width="200"></el-table-column>
        <el-table-column property="remarks" label="操作内容"></el-table-column>
      </el-table>
    </el-dialog>



  </div>
</template>
<script>
import customTable from "@/components/customTableV2";

import { mapGetters } from "vuex";
import {
  GetQueueConfig,
  UpdateQueueConfig,
  ChangeQueueConfigStatus,
  GetQueueList,
  GetQueueLogs,
  ChangeQueueStatus,
  OfflineQueue
} from "@/api/hjactivity-api";

export default {
  components: {
    customTable
  },
  data() {
    return {
      // queueConfig:{
      //   openQueue: false,
      //   endQueue: false,
      //   configNo: null,
      //   queueCount: 0,
      //   remainCount: 0
      // },
      queueMessage: "当前未开启排队，可直接参加活动",
      queueDes: "",
      searchData: {
        mobile: "",
        status: null
      },
      queueConfig: null,
      dialogRules: {
        mobile: [
          {
            required: true,
            message: '请输入排队人手机号',
            trigger: 'blur',
          }
        ],
        number: [
          {
            required: true,
            message: '请输入排队人数',
            trigger: 'blur',
          }
        ]
      },
      dialogQueueConfig: false,
      dialogFormVisible: false,
      dialogForm: {
        mobile: null,
        number: null
      },
      logsData: [],
      dialogLogVisible: false,
      formData: {},
      refreshInterval: null

    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {

    this.getQueueConfig();

    this.refreshInterval = setInterval(() => {
      this.refreshQueueList();
    }, 30000);
  },
  methods: {
    getQueueList: GetQueueList,
    orderStatusInit(status) {
      if (status == 3) return "已过号";
      else if (status == 4) return "已入场";
      else if (status == 5) return "已取消";
      else if (status == 6) return "已关闭";
      else return "";
    },
    orderStatusCssInit(status) {
      if (status == 3) return "danger";
      else if (status == 5) return "warning";
      else if (status == 4) return "success";
      else return "info";
    },
    refreshQueueList() {
      this.getQueueConfig();
      this.$refs.customTab.getList();
    },
    changeQueueConfigStatus(id, status) {

      var self = this;
      self
        .$confirm("此操作将会对今日排号进行 【" +
          (status == false ? "关闭排队" : "") +
          " 】操作, 是否确认?", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning"
        })
        .then(() => {
          ChangeQueueConfigStatus({ id: id, openQueue: status }).then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1 && response.d.data) {
                self.$message({
                  message: "操作成功",
                  type: "success",
                  onClose: () => {
                    self.$refs.customTab.getList();
                    self.getQueueConfig();
                  }
                });
              } else {
                self.$message.error(response.d.msg);
              }
            } else {
              self.$message.error(response.e);
            }
          });
        })
        .catch(() => { });

    },

    changeQueueStatus(cid, status) {

      var self = this;
      self
        .$confirm("此操作将会对该排号进行 【" +
          (status == 1 ? "叫号" : status == 2 ? "再次叫号" : status == 3 ? "过号" : status == 4 ? "入场核销" : "取消排队") +
          " 】操作, 是否确认?", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning"
        })
        .then(() => {
          ChangeQueueStatus({ id: cid, status: status }).then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1 && response.d.data) {
                self.$message({
                  message: "操作成功",
                  type: "success",
                  onClose: () => {
                    self.$refs.customTab.getList();
                    self.getQueueConfig();
                  }
                });
              } else {
                self.$message.error(response.d.msg);
              }
            } else {
              self.$message.error(response.e);
            }
          });
        })
        .catch(() => { });

    },
    offlineQueue() {
      this.$refs.dialogForm.validate(valid => {
        if (valid) {
          // this.$confirm("此操作将会设置发票配置信息, 是否确认?", "提示", {
          //   confirmButtonText: "确定",
          //   cancelButtonText: "取消",
          //   type: "warning"
          // }).then(() => {
          this.dialogForm.mallID = this.mallId;
          OfflineQueue(this.dialogForm).then(res => {
            if (res.m == 1) {
              if (res.d.bizCode == 1) {
                this.$message.success("保存成功");
                this.dialogFormVisible = false;
                this.$refs.customTab.getList();
                this.getQueueConfig();
              } else {
                this.$message.error(res.d.msg);
              }
            } else {
              this.$message.error(res.m);
            }
          })
          // }).catch(() => {
          // });
        } else {
          return false;
        }
      });
    },
    // saveQueueConfig() {
    //   UpdateQueueConfig({ maxQueue: this.queueConfig.remainCount }).then(response => {
    //     if (response.m == 1 && response.d) {
    //       if (response.d.bizCode == 1) {
    //         this.getQueueConfig();
    //         this.dialogQueueConfig = false;
    //       } else {
    //         this.$message.error(response.d.msg || "网络异常，请稍后重试");
    //       }
    //     } else {
    //       this.$message.error(response.e || "网络异常，请稍后重试");
    //     }
    //   });
    // },
    openQueueConfig() {

      var self = this;
      self
        .$confirm("此操作将会开启排号，是否确认?", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning"
        })
        .then(() => {

          UpdateQueueConfig({}).then(response => {
            if (response.m == 1 && response.d) {
              if (response.d.bizCode == 1) {
                self.$message({
                  message: "操作成功",
                  type: "success",
                  onClose: () => {
                    self.$refs.customTab.getList();
                    self.getQueueConfig();
                  }
                });
              } else {
                this.$message.error(response.d.msg || "网络异常，请稍后重试");
              }
            } else {
              this.$message.error(response.e || "网络异常，请稍后重试");
            }
          });

        })
        .catch(() => { });

    },
    getQueueConfig() {
      GetQueueConfig({}).then(response => {
        if (response.m == 1 && response.d) {
          if (response.d.bizCode == 1) {
            this.queueConfig = response.d.data;
            if (this.queueConfig != null) {
              if (this.queueConfig.openQueue == true) {
                this.queueMessage = "排队已开启，用户可直接取号";
                this.queueDes = "设置排队人数 " + this.queueConfig.maxQueue + " 人, 当前排队 " + this.queueConfig.queueCount + " 人, 当前剩余排队名额  " + this.queueConfig.remainCount + " 人";
              }
              if (this.queueConfig.endQueue == true) {
                this.queueMessage = "当前场次时间，入园与排队已停止";//"已到达最晚活动时间 入园与排队已停止";
                this.queueDes = "";
                clearInterval(this.refreshInterval);
              }
            }
          } else {
            this.$message.error(response.d.msg || "网络异常，请稍后重试");
          }
        } else {
          this.$message.error(response.e || "网络异常，请稍后重试");
        }
      });
    },

    showLogs(oid) {
      GetQueueLogs({ id: oid }).then(response => {
        if (response.m == 1 && response.d) {
          if (response.d.bizCode == 1) {
            this.logsData = response.d.data;
            this.dialogLogVisible = true;
          } else {
            this.$message.error(response.d.msg || "网络异常，请稍后重试");
          }
        } else {
          this.$message.error(response.e || "网络异常，请稍后重试");
        }
      });
    },

    gotoList() {
      window.open(
        `${process.env.VUE_APP_LOCAL}a/custom/hj/historyQueueList?mallid=${this.mallId}`
      );
    },

    gotoBlacklist() {
      window.open(
        `${process.env.VUE_APP_LOCAL}a/custom/hj/blacklistPage?mallid=${this.mallId}`
      );
    },
    gotoActivityConfig(){
      window.open(
        `${process.env.VUE_APP_LOCAL}a/custom/hj/activityConfig?mallid=${this.mallId}`
      );
    }



  }
};
</script>
<style lang="scss" scoped>
.portlet-title {
  margin-bottom: 10px;
  padding: 0 10px;
  background: #eee;
  color: #666;
  font-size: 16px;
  line-height: 40px;
}

.mg-tit-msg {
  display: flex;
  justify-content: space-between;
  height: 57px;
  line-height: 57px;
  padding: 0px 20px;
  background-color: #fff;
}
</style>