<template>
  <el-dialog
    v-model="visible"
    title="日志详情"
    width="1000px"
    :append-to-body="true"
    :destroy-on-close="true"
    :close-on-click-modal="false"
    @close="handleClose"
    class="el-dialog-detail"
  >
    <el-form v-if="value">
      <el-row class="mg-b-20">
        <el-col :span="12">
          <span class="el-coltitle">操作人：</span>
          <span>{{ value.operator }}</span>
        </el-col>
        <el-col :span="12">
          <span class="el-coltitle">IP地址：</span>
          <span>{{ value.ipAddress }}</span>
        </el-col>
      </el-row>
      <el-row class="mg-b-20">
        <el-col :span="12">
          <span class="el-coltitle">操作类型：</span>
          <span>{{ operationTypeMap[value.operationType] }}</span>
        </el-col>
        <el-col :span="12">
          <span class="el-coltitle">操作模块：</span>
          <span>{{ operationModuleMap[value.operationModule] }}</span>
        </el-col>
      </el-row>
      <el-row class="mg-b-20">
        <el-col :span="24">
          <span class="el-coltitle">操作对象ID：</span>
          <span>{{ value.targetId }}</span>
        </el-col>
      </el-row>
      <el-row class="mg-b-20">
        <el-col :span="24">
          <span class="el-coltitle">操作描述：</span>
          <span>{{ value.operationDesc }}</span>
        </el-col>
      </el-row>
      <el-row class="mg-b-20">
        <el-col :span="24">
          <span class="el-coltitle">创建时间：</span>
          <span>{{ value.createTime }}</span>
        </el-col>
      </el-row>
      <div class="split-line"></div>
      <el-row class="mg-b-20">
        <el-col :span="24">
          <pre class="line-numbers"><code class="language-json">{{ JSON.stringify(JSON.parse(value.newValue || '{}'), null, 4) }}</code></pre>
        </el-col>
      </el-row>
    </el-form>

    <template #footer>
      <el-button round @click="handleClose">关闭</el-button>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
  import { ref, nextTick } from 'vue';
  import Prism from 'prismjs';

  /**
   * 操作日志详情接口
   */
  interface OperationDetail {
    operator?: string;
    operationType?: string;
    operationModule?: string;
    targetId?: string;
    operationDesc?: string;
    ipAddress?: string;
    createTime?: string;
    newValue?: string;
  }

  // 操作类型映射
  const operationTypeMap: Record<string, string> = {
    CREATE: '创建',
    UPDATE: '更新',
    DELETE: '删除',
    EXPORT: '导出',
  };

  // 操作模块映射
  const operationModuleMap: Record<string, string> = {
    STRATEGY: '策略',
    RULE_GROUP: '规则组',
    PROJECT_CONFIG: '项目配置',
    EXTERNAL_CALL_RULE: '外部调用规则',
    DISPOSITION_RESULT: '处置结果',
    USER_PROFILE: '用户画像',
  };

  defineOptions({
    name: 'OplogDetail',
  });

  // 弹窗显示状态
  const visible = ref(false);

  // 日志数据
  const value = ref<OperationDetail | null>(null);

  // 显示弹窗
  const show = (data: OperationDetail) => {
    value.value = data;
    visible.value = true;

    nextTick(() => {
      Prism.highlightAll();
    });
  };

  // 关闭弹窗
  const handleClose = () => {
    visible.value = false;
    value.value = null;
  };

  // 暴露方法
  defineExpose({
    show,
  });
</script>

<style lang="scss">
  .el-dialog {
    &.el-dialog-detail {
      .el-dialog__body {
        max-height: 70vh;
        overflow-y: auto;
      }
    }
  }
</style>

<style scoped lang="scss">
  .el-coltitle {
    color: #666;
    font-size: 14px;
    font-weight: 700;
    text-align: left;
    line-height: 20px;
  }

  .split-line {
    margin: 0px 0px 5px 0px;
    padding-top: 20px;
    border-top: 1px solid #e4e7ed;
  }

  .mg-b-20 {
    margin-bottom: 20px;
  }
</style>
