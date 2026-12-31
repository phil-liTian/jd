<template>
  <div>
    <el-dialog v-model="dialogVisible" title="选择转接坐席" width="800px" :before-close="handleClose">
      <div class="transfer_main">
        <div class="transfer_main_left">
          <div class="transfer_main_left_top">
            <el-input v-model="searchKeyword" @input="handleSearch" placeholder="昵称/标签/账号">
              <template #prefix>
                <el-icon><Search /></el-icon>
              </template>
            </el-input>
          </div>
          <div class="transfer_main_left_content">
            <template v-if="agentList.length > 0">
              <div v-for="agent in filteredAgentList" :key="agent.id" :class="['agent-item', selectedAgentId === agent.id ? 'active' : '']" @click="selectAgent(agent)">
                <div class="agent-radio">
                  <el-radio v-model="selectedAgentId" :label="agent.id" @change="selectAgent(agent)">
                    <span></span>
                  </el-radio>
                </div>
                <div class="agent-avatar">
                  <el-avatar :size="40" :src="formatImgUrl(agent.headImg, 40, 40, 0, 90, 'jpg', 1)"></el-avatar>
                </div>
                <div class="agent-info">
                  <div class="agent-name">{{ agent.name }} ({{ agent.mpUserName }})</div>
                  <div class="agent-tags">
                    <el-tag v-for="tag in agent.tags" :key="tag" size="small" effect="plain">
                      {{ tag }}
                    </el-tag>
                  </div>
                </div>
                <div class="agent-status">
                  <span :class="['status-dot', `status-dot${agent.status}`]"></span>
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
                <el-avatar :size="40" :src="formatImgUrl(selectedAgent.headImg, 40, 40, 0, 90, 'jpg', 1)"></el-avatar>
              </div>
              <div class="selected_agent_detail">
                <div class="selected_agent_name">{{ selectedAgent.name }} ({{ selectedAgent.mpUserName }})</div>
                <div class="selected_agent_tags">
                  <el-tag v-for="tag in selectedAgent.tags" :key="tag" size="small" effect="plain">
                    {{ tag }}
                  </el-tag>
                </div>
              </div>
              <div class="selected_agent_status">
                <span :class="['status-dot', `status-dot${selectedAgent.status}`]"></span>
                <span class="status-text">{{ getStatusText(selectedAgent.status) }}</span>
              </div>
            </div>
          </div>
          <div class="transfer_message" v-if="selectedAgentId">
            <el-input v-model="transferMessage" type="textarea" :rows="6" placeholder="留言" resize="none" />
          </div>
        </div>
      </div>
      <template #footer>
        <div class="dialog-footer">
          <el-button @click="handleClose">取 消</el-button>
          <el-button type="primary" @click="handleTransfer" :loading="transferLoading"> 转 接 </el-button>
        </div>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, watch, onMounted, onBeforeUnmount } from 'vue'
import { useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import { Search } from '@element-plus/icons-vue'
import { getKfDownListApi, kfTransferApi } from '@/api/assistant'
import { formatImgUrl } from '@/utils/img'
import type { Agent, TransferProps } from '@/api/types/assistant'

// Props定义
const props = withDefaults(defineProps<TransferProps>(), {
  userId: 0,
  show: false,
})

// Emits定义
const emit = defineEmits<{
  'update:show': [value: boolean]
}>()

// 响应式数据
const route = useRoute()
const searchKeyword = ref('')
const selectedAgent = ref<Agent | null>(null)
const selectedAgentId = ref<number>(0)
const transferMessage = ref('')
const agentList = ref<Agent[]>([])
const transferLoading = ref(false)
let debounceTimer: number | null = null

// 计算属性
const dialogVisible = computed({
  get: () => {
    return props.show
  },
  set: (val: boolean) => {
    emit('update:show', val)
  },
})

const filteredAgentList = computed(() => {
  return agentList.value.filter((agent) => agent.id !== props.kfId)
})

// 监听 props.show，从 false 变为 true 时获取列表
watch(
  () => props.show,
  (newVal, oldVal) => {
    if (!oldVal && newVal) {
      getKfList()
    }
  }
)

// 方法
const handleClose = () => {
  dialogVisible.value = false
  transferMessage.value = ''
  selectedAgent.value = null
  selectedAgentId.value = 0
}

const selectAgent = (agent: any) => {
  selectedAgent.value = agent
  selectedAgentId.value = agent.id
}

const handleSearch = () => {
  // 清除之前的定时器
  if (debounceTimer) {
    console.log(5)
    clearTimeout(debounceTimer)
  }
  console.log(2)
  // 设置新的防抖定时器，延迟500ms执行
  debounceTimer = setTimeout(() => {
    console.log(4)
    getKfList()
  }, 500)
}
const kfLoading = ref(false)
const getKfList = async () => {
  // 已在请求中，直接返回，避免重复触发
  if (kfLoading.value) return
  kfLoading.value = true

  const params = {
    name: searchKeyword.value,
    mallId: route.query.mallId as string,
    pageIndex: 1,
    lastId: 0,
    pageSize: 50,
    prePageIndex: 0,
    status: 1,
  }
  console.log(3)
  try {
    const res = await getKfDownListApi<{ data: any }>(params)
    if (Array.isArray(res?.data)) {
      agentList.value = res.data
    }
  } catch (error) {
    console.log(error)
  } finally {
    kfLoading.value = false
  }
}

const handleTransfer = async () => {
  if (transferLoading.value || !props.userId || !selectedAgentId.value) return

  transferLoading.value = true

  const params = {
    mallId: route.query.mallId as string,
    mpUserId: selectedAgent.value?.mpUserId,
    id: selectedAgentId.value,
    name: selectedAgent.value?.name,
    msg: transferMessage.value,
    userId: props.userId,
  }

  try {
    const res = await kfTransferApi(params)
    if (res.m === 1 && res.d.bizCode === 1) {
      ElMessage.success('转接成功')
      handleClose()
    } else {
      ElMessage.error(res?.d?.msg || '转接失败')
    }
  } catch (error) {
    ElMessage.error('转接失败')
  } finally {
    transferLoading.value = false
  }
}

const getStatusText = (status: number): string => {
  const statusMap: Record<number, string> = {
    1: '在线',
    2: '暂停接待',
    3: '停止接待',
  }
  return statusMap[status] || '未知'
}
onMounted(() => {
  getKfList()
})
// 生命周期
onBeforeUnmount(() => {
  // 组件销毁前清理定时器
  if (debounceTimer) {
    clearTimeout(debounceTimer)
    debounceTimer = null
  }
})
</script>

<style lang="scss" scoped>
:deep(.el-radio__label) {
  display: none;
}

:deep(.el-dialog__body) {
  padding: 0 10px;
}

:deep(.el-avatar--circle) {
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
