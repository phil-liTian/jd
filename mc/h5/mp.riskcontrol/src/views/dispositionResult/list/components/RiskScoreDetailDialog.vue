<template>
  <el-dialog
    v-model="dialogVisible"
    :title="title"
    width="500px"
    :close-on-click-modal="false"
    :close-on-press-escape="false"
    @close="handleClose"
  >
    <div class="risk-detail-content">
      <div class="risk-message">{{ message }}</div>
    </div>
    <template #footer>
      <!-- 项目层黑名单：显示加入白名单和移除按钮 -->
      <template v-if="isProjectLevel && type === 'black'">
        <el-button
          v-if="
            checkPermission([
              {
                appId: '5',
                permissions: [qyPermisstion.PrjWhitelistAdd],
              },
            ])
          "
          type="primary"
          @click="handleAddToWhite"
          >加入白名单</el-button
        >
        <el-button
          v-if="
            checkPermission([
              {
                appId: '5',
                permissions: [qyPermisstion.PrjBlacklistRemove],
              },
            ])
          "
          type="primary"
          @click="handleRemove"
          >移除</el-button
        >
      </template>
      <!-- 项目层白名单：显示移除按钮 -->
      <template v-else-if="isProjectLevel && type === 'white'">
        <el-button
          v-if="
            checkPermission([
              {
                appId: '5',
                permissions: [qyPermisstion.PrjWhitelistRemove],
              },
            ])
          "
          type="primary"
          @click="handleRemove"
          >移除</el-button
        >
      </template>
      <!-- 其他情况：只显示取消按钮 -->
      <template v-else>
        <el-button plain @click="handleClose">取消</el-button>
      </template>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
  import { ref, watch } from 'vue';

  interface Props {
    modelValue: boolean;
    type: 'black' | 'white';
    // 弹窗标题
    title?: string;
    // 是否是项目层
    isProjectLevel?: boolean;
    // 风险等级
    riskLevel?: number;
  }

  const props = defineProps<Props>();
  const emit = defineEmits(['update:modelValue', 'add-to-white', 'remove']);

  const dialogVisible = ref(false);
  const message = ref('');

  // 监听弹窗显示状态
  watch(
    () => props.modelValue,
    val => {
      dialogVisible.value = val;
    }
  );

  // 监听类型和风险等级变化，更新显示消息
  watch(
    () => [props.type],
    ([type]) => {
      const level = props.riskLevel ? props.riskLevel : type === 'black' ? 5 : 1;
      if (type === 'black') {
        message.value = `黑名单用户，风险等级为 ${level}`;
      } else {
        message.value = `白名单用户，风险等级为 ${level}`;
      }
    },
    { immediate: true }
  );

  // 关闭弹窗
  const handleClose = () => {
    emit('update:modelValue', false);
  };

  // 加入白名单
  const handleAddToWhite = () => {
    emit('add-to-white');
    emit('update:modelValue', false);
  };

  // 移除
  const handleRemove = () => {
    emit('remove');
    emit('update:modelValue', false);
  };
</script>

<style scoped lang="less">
  .risk-detail-content {
    padding: 20px 0;
  }

  .risk-message {
    font-size: 16px;
    color: #303133;
    line-height: 1.6;
  }
</style>
