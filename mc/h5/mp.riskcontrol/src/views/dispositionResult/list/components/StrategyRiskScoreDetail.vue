<template>
  <el-dialog
    v-model="dialogVisible"
    :title="title"
    width="800px"
    :close-on-click-modal="false"
    :close-on-press-escape="false"
    @close="handleClose"
  >
    <div v-loading="loading" class="risk-detail-content">
      <!-- 规则组列表 -->
      <el-table v-if="tableData?.length > 0" :data="tableData" border class="rule-groups-table">
        <el-table-column prop="strategyName" label="策略名称" width="200" />
        <el-table-column prop="groupName" label="规则组名称" width="200" />
        <el-table-column prop="riskScore" label="风险分数" width="100"> </el-table-column>
        <el-table-column prop="hitTime" label="计算时间" width="100" />
        <el-table-column label="操作">
          <template #default="scope">
            <el-link
              type="primary"
              @click="handleModify(scope.row)"
              v-if="
                type === 'PROJECT'
                  ? checkPermission([
                      {
                        appId: '5',
                        permissions: [qyPermisstion.PrjProjectRiskStrategyEdit],
                      },
                      {
                        appId: '4',
                        validate: [qyPermisstion.OpProjectRiskStrategyEdit],
                      },
                    ])
                  : checkPermission([
                      {
                        appId: '4',
                        validate: [qyPermisstion.OpPlatformRiskStrategyEdit],
                      },
                    ])
              "
              >修改风险策略</el-link
            >
          </template>
        </el-table-column>
      </el-table>
      <div v-else-if="!loading" class="empty-data">
        <el-empty description="暂无风险数据" />
      </div>
    </div>

    <template #footer>
      <el-button type="primary" round @click="goToList">前往策略列表</el-button>
      <el-button plain round @click="handleClose">取消</el-button>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
  import { ref, reactive, watch, computed } from 'vue';
  import { ElMessage } from 'element-plus';
  import { useRouter, useRoute } from 'vue-router';
  import { getEventRulesApi } from '@/apis/risk/index';

  interface Props {
    modelValue: boolean;
    // 风险等级类型: PLATFORM-平台风险等级, PROJECT-项目风险等级
    type: 'PLATFORM' | 'PROJECT';
    // 事件ID
    eventId: string;
    // 弹窗标题
    title?: string;
  }

  const props = defineProps<Props>();
  const emit = defineEmits(['update:modelValue']);

  const router = useRouter();
  const route = useRoute();

  const dialogVisible = ref(false);
  const loading = ref(false);

  // 风险数据
  const riskData = reactive({
    riskLevel: 0,
    riskLevelType: '',
    strategies: [] as Array<{
      strategyId: string;
      strategyName: string;
      ruleGroups: Array<{
        groupId: string;
        groupName: string;
        riskScore: number;
        configVersion: number;
        hitTime: string;
      }>;
    }>,
  });

  const tableData = computed(() => {
    let data: any = [];
    riskData.strategies.forEach(item => {
      item.ruleGroups.forEach(item2 => {
        data.push({
          strategyId: item.strategyId,
          strategyName: item.strategyName,
          groupId: item2.groupId,
          groupName: item2.groupName,
          riskScore: item2.riskScore,
          hitTime: item2.hitTime,
        });
      });
    });
    return data;
  });

  // 监听弹窗显示状态
  watch(
    () => props.modelValue,
    val => {
      dialogVisible.value = val;
      if (val) {
        fetchData();
      }
    }
  );

  // 监听事件ID变化
  watch(
    () => props.eventId,
    () => {
      if (dialogVisible.value) {
        fetchData();
      }
    }
  );

  // 获取风险详情
  const fetchData = async () => {
    if (!props.eventId) {
      ElMessage.warning('缺少事件ID');
      return;
    }

    loading.value = true;
    try {
      const res = await getEventRulesApi({
        eventId: props.eventId,
        riskLevelType: props.type,
      });

      if (res.bizCode === 1 && res.data) {
        Object.assign(riskData, res.data);
      } else {
        ElMessage.error(res.msg || '查询风险详情失败');
      }
    } catch (error) {
      console.error('查询风险详情失败:', error);
      ElMessage.error('查询风险详情失败');
    } finally {
      loading.value = false;
    }
  };

  // 修改风险策略
  const handleModify = row => {
    let queryParams: any = {};
    if (route.query.mgroupID) {
      // 集团层
      queryParams = {
        mgroupID: route.query.mgroupID,
      };
    } else if (route.query.mallID) {
      // 项目层
      queryParams = {
        mallID: route.query.mallID,
      };
    }
    // 可跳转修改页面或打开弹窗
    router.push({
      path: '/strategy/edit',
      query: {
        strategyId: row.strategyId,
        ...queryParams,
      },
    });
  };

  // 前往策略列表
  const goToList = () => {
    let queryParams: any = {};
    if (route.query.mgroupID) {
      // 集团层
      queryParams = {
        mgroupID: route.query.mgroupID,
      };
    } else if (route.query.mallID) {
      // 项目层
      queryParams = {
        mallID: route.query.mallID,
      };
    }

    router.push({
      path: '/strategy/list',
      query: {
        ...queryParams,
      },
    });
  };

  // 关闭弹窗
  const handleClose = () => {
    emit('update:modelValue', false);
  };
</script>

<style scoped lang="scss">
  .risk-detail-content {
    padding: 20px 0;
  }

  .risk-level-section {
    margin-bottom: 24px;
    padding: 16px;
    background: #f5f7fa;
    border-radius: 4px;
    display: flex;
    align-items: center;

    .risk-level-label {
      font-size: 16px;
      color: #606266;
      margin-right: 12px;
    }

    .risk-level-value {
      font-size: 18px;
      font-weight: 600;
      padding: 4px 12px;
      border-radius: 4px;

      &.level-1 {
        color: #67c23a;
        background: #f0f9ff;
      }

      &.level-2 {
        color: #67c23a;
        background: #f0f9ff;
      }

      &.level-3 {
        color: #409eff;
        background: #ecf5ff;
      }

      &.level-4 {
        color: #e6a23c;
        background: #fdf6ec;
      }

      &.level-5 {
        color: #f56c6c;
        background: #fef0f0;
      }
    }
  }

  .strategies-section {
    margin-top: 20px;

    .strategy-item {
      margin-bottom: 24px;

      &:last-child {
        margin-bottom: 0;
      }
    }
  }

  .strategy-header {
    margin-bottom: 12px;

    .strategy-name {
      font-size: 16px;
      font-weight: 600;
      color: #303133;
      margin: 0;
    }
  }

  .rule-groups-table {
    width: 100%;
  }

  .empty-data {
    text-align: center;
    padding: 40px 0;
  }
</style>
