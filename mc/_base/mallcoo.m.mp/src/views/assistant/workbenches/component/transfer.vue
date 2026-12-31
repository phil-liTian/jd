<template>
  <div>
    <el-dialog title="选择转接坐席" :visible.sync="showDialog" width="800px" :before-close="handleClose">
      <div class="transfer_main">
        <div class="transfer_main_left">
          <div class="transfer_main_left_top">
            <el-input @input="getKfList" v-model="ipt" prefix-icon="el-icon-search" placeholder="昵称/标签/账号"></el-input>
          </div>
          <div class="transfer_main_left_content">
            <template v-if="agentList.length > 0">
              <div
                :class="['agent-item', selectedAgentId == agent.id ? 'active' : '']"
                v-for="agent in agentList.filter(agent => agent.id !== kfId)"
                :key="agent.id"
                @click="selectAgent(agent)"
              >
                <div class="agent-radio">
                  <el-radio v-model="selectedAgentId" :label="agent.id" @change="selectAgent(agent)">
                    <span></span>
                  </el-radio>
                </div>
                <div class="agent-avatar">
                  <el-avatar :size="40" :src="formatImgUrl(agent.headImg)"></el-avatar>
                </div>
                <div class="agent-info">
                  <div class="agent-name">{{ agent.name }} ({{ agent.mpUserName }})</div>
                  <div class="agent-tags">
                    <el-tag size="mini" effect="plain" v-for="tag in agent.tags" :key="tag" type="">{{ tag }}</el-tag>
                  </div>
                </div>
                <div class="agent-status">
                  <span :class="['status-dot', 'status-dot' + agent.status]"></span>
                  <span class="status-text">{{ getStatusText(agent.status) }}</span>
                </div>
              </div>
            </template>
            <template v-else>
              <el-empty :image-size="100" description="暂无数据"></el-empty>
            </template>
          </div>
        </div>
        <div class="transfer_main_right">
          <div class="transfer_title">转接给</div>
          <div class="selected_agent_info" v-if="selectedAgent">
            <div class="selected_agent_item">
              <div class="selected_agent_avatar">
                <el-avatar :size="40" :src="formatImgUrl(selectedAgent.headImg)"></el-avatar>
              </div>
              <div class="selected_agent_detail">
                <div class="selected_agent_name">{{ selectedAgent.name }} ({{ selectedAgent.mpUserName }})</div>
                <div class="selected_agent_tags">
                  <el-tag size="mini" v-for="tag in selectedAgent.tags" effect="plain" :key="tag" type="">{{ tag }}</el-tag>
                </div>
              </div>
              <div class="selected_agent_status">
                <span :class="['status-dot', 'status-dot' + selectedAgent.status]"></span>
                <span class="status-text">{{ getStatusText(selectedAgent.status) }}</span>
              </div>
            </div>
          </div>
          <div class="transfer_message" v-if="selectedAgentId">
            <el-input type="textarea" :rows="6" placeholder="留言" v-model="transferMessage" resize="none"> </el-input>
          </div>
        </div>
      </div>
      <span slot="footer" class="dialog-footer">
        <el-button @click="handleClose">取 消</el-button>
        <el-button type="primary" @click="kfTransfer" v-if="!isBatchTransfer" v-loading="transferLoading">转 接</el-button>
        <el-button type="primary" @click="batchKfTransfer" v-if="isBatchTransfer" v-loading="transferLoading">批量转接</el-button>
      </span>
    </el-dialog>
  </div>
</template>
<script>
import { getKfDownListApi, kfTransferApi, kfBatchTransferApi } from "../../../../api/assistant"
export default {
  props: {
    targetId: {
      type: String,
      default: "",
    },
    kfId: {
      type: Number,
      default: 0,
    },
    show: {
      type: Boolean,
      default: false,
    },
    isBatchTransfer: {
      type: Boolean,
      default: false,
    },
  },
  computed: {
    showDialog: {
      get() {
        if (this.show) {
          this.getKfList()
        }
        return this.show
      },
      set(val) {
        this.$emit("update:show", val)
      },
    },
  },
  data() {
    return {
      ipt: "",
      selectedAgent: null,
      selectedAgentId: null,
      transferMessage: "",
      debounceTimer: null,
      agentList: [],
      transferLoading: false,
    }
  },
  created() {
    // this.getKfList()
  },
  beforeDestroy() {
    // 组件销毁前清理定时器
    if (this.debounceTimer) {
      clearTimeout(this.debounceTimer)
      this.debounceTimer = null
    }
  },
  methods: {
    handleClose() {
      this.showDialog = false
      this.transferMessage = ""
      this.selectedAgent = null
      this.selectedAgentId = null
      // 如果是批量转接，通知父组件清空选择
      if (this.isBatchTransfer) {
        this.$emit("clearSelection")
      }
    },
    selectAgent(agent) {
      this.selectedAgent = agent
      this.selectedAgentId = agent.id
    },
    getKfList() {
      // 清除之前的定时器
      if (this.debounceTimer) {
        clearTimeout(this.debounceTimer)
      }
      // 设置新的防抖定时器，延迟500ms执行
      this.debounceTimer = setTimeout(async () => {
        let data = {
          keyword: this.ipt,
          mallId: this.$route.query.mallId,
          pageIndex: 1,
          pageSize: 50,
          scene: 1,
        }
        try {
          let res = await getKfDownListApi(data)
          if (res.m == 1 && res?.d?.bizCode == 1) {
            this.agentList = res.d.data.data
          }
        } catch (error) {
          console.log(error)
        }
      }, 500)
    },
    async batchKfTransfer() {
      if (this.transferLoading || !this.targetId || !this.selectedAgentId) return
      this.transferLoading = true
      let data = {
        mallId: this.$route.query.mallId,
        targetIds: this.targetId?.split(","),
        targetKfId: this.selectedAgentId,
        memo: this.transferMessage,
        kfId: this.kfId,
      }

      try {
        let res = await kfBatchTransferApi(data)
        if (res.m == 1 && res.d.bizCode == 1) {
          this.$message.success("转接成功")
          this.handleClose()
        } else {
          this.$message.error(res?.d?.msg)
        }
      } catch (error) {
        this.$message.error("转接失败")
      } finally {
        this.transferLoading = false
      }
    },
    async kfTransfer() {
      if (this.transferLoading || !this.targetId || !this.selectedAgentId) return
      this.transferLoading = true
      let data = {
        mallId: this.$route.query.mallId,
        targetId: this.targetId,
        targetKfId: this.selectedAgentId,
        memo: this.transferMessage,
        kfId: this.kfId,
      }
      try {
        let res = await kfTransferApi(data)
        if (res.m == 1 && res.d.bizCode == 1) {
          this.$message.success("转接成功")
          this.handleClose()
        } else {
          this.$message.error(res?.d?.msg)
        }
      } catch (error) {
        this.$message.error("转接失败")
      } finally {
        this.transferLoading = false
      }
    },
    getStatusText(status) {
      const statusMap = {
        1: "在线",
        2: "暂停接待",
        3: "停止接待",
      }
      return statusMap[status] || "未知"
    },
  },
}
</script>
<style lang="scss" scoped>
::v-deep .el-radio__label {
  display: none;
}
::v-deep .el-dialog__body {
  padding: 0 10px;
}
::v-deep .el-avatar--circle {
  border-radius: 10px;
  background: transparent;
}
.transfer_main {
  display: flex;
  height: 580px;
  border-top: 1px solid #f2f6fc;

  .transfer_main_left {
    padding-top: 16px;
    width: 50%;
    border-right: 1px solid #f2f6fc;
    padding-right: 15px;
    display: flex;
    flex-direction: column;

    .transfer_main_left_top {
      margin-bottom: 15px;
    }

    .transfer_main_left_content {
      flex: 1;
      overflow-y: auto;

      .agent-item {
        display: flex;
        align-items: center;
        padding: 12px 8px;
        border-radius: 8px;
        cursor: pointer;
        margin-bottom: 8px;
        transition: background-color 0.2s;
        &.active {
          background-color: #f5f7fa;
        }

        &:hover {
          background-color: #f5f7fa;
        }

        .agent-radio {
          margin-right: 12px;
          flex-shrink: 0;
        }

        .agent-avatar {
          margin-right: 12px;
          flex-shrink: 0;
        }

        .agent-info {
          flex: 1;
          min-width: 0;

          .agent-name {
            font-size: 14px;
            color: #303133;
            margin-bottom: 6px;
            font-weight: 500;
          }

          .agent-tags {
            .el-tag {
              margin-right: 6px;
              margin-bottom: 2px;
            }
          }
        }

        .agent-status {
          display: flex;
          align-items: center;

          // flex-direction: column;

          .status-dot {
            width: 8px;
            height: 8px;
            border-radius: 50%;
            // margin-bottom: 4px;
            margin-right: 8px;

            &1 {
              background-color: #67c23a;
            }

            &2 {
              background-color: #e6a23c;
            }

            &3 {
              background-color: #f56c6c;
            }
          }

          .status-text {
            font-size: 12px;
            color: #909399;
          }
        }
      }
    }
  }

  .transfer_main_right {
    width: 50%;
    padding-left: 15px;
    display: flex;
    padding-top: 16px;
    flex-direction: column;

    .transfer_title {
      font-family: PingFangSC-Regular;
      font-size: 14px;
      color: #303133;
      font-weight: 400;
    }

    .selected_agent_info {
      margin-bottom: 20px;

      .selected_agent_item {
        display: flex;
        align-items: center;
        padding: 12px;
        border-bottom: 1px solid #e4e7ed;
        .selected_agent_avatar {
          margin-right: 12px;
          flex-shrink: 0;
        }

        .selected_agent_detail {
          flex: 1;
          min-width: 0;

          .selected_agent_name {
            font-size: 14px;
            color: #303133;
            margin-bottom: 6px;
            font-weight: 500;
          }

          .selected_agent_tags {
            .el-tag {
              margin-right: 6px;
              margin-bottom: 2px;
            }
          }
        }

        .selected_agent_status {
          display: flex;
          align-items: center;

          .status-dot {
            width: 8px;
            height: 8px;
            border-radius: 50%;
            margin-right: 8px;

            &1 {
              background-color: #67c23a;
            }

            &2 {
              background-color: #e6a23c;
            }

            &3 {
              background-color: #f56c6c;
            }
          }

          .status-text {
            font-size: 12px;
            color: #909399;
          }
        }
      }
    }

    .transfer_message {
      flex: 1;
      display: flex;
      flex-direction: column;

      .message_label {
        font-size: 14px;
        color: #606266;
        margin-bottom: 8px;
      }

      .el-textarea {
        flex: 1;
      }
    }
  }
}
</style>
