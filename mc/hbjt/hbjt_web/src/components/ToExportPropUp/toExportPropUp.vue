<template>
  <div class="to-export-prop-up-body" v-if="dialogVisibles">
    <el-icon :size="30" style="margin-right: 10px;">
      <CircleCheck color="#67C23A" />
    </el-icon>
    <div class="text">
      导出任务已建立，请点击
    </div>
    <div class="go-export-page" @click="goExportPage">导出记录</div>
    <div class="text">
      查看结果
    </div>
  </div>
</template>

<script lang="ts" setup>
// import { onMounted, ref, reactive } from 'vue';
import { computed } from 'vue';
import router from '@/router';

const emit = defineEmits(['update:dialogVisible']);

const props = defineProps({
  dialogVisible: {
    type: Boolean,
    default: false,
  },
});
const dialogVisibles = computed({
  get() {
    return props.dialogVisible;
  },
  set(val: boolean) {
    emit('update:dialogVisible', val);
  },
});

const goExportPage = () => {
  router.push('/exportManager/exportLists');
};
</script>

<style scoped lang="scss">
.to-export-prop-up-body {
  display: flex;
  align-items: center;
  margin-left: 20px;
  width: 400px;
  padding: 20px;
  background: var(--el-color-primary-light-9);
  position: fixed;
  top: 100px;
  left: calc(50% - 150px);
  z-index: 9999;
  box-shadow: 0px 0px 5px 0px var(--el-bg-color) ;
  animation-name: motion;
  animation-duration: 0.3s;
}

.go-export-page {
  color: var(--el-color-warning);
  cursor: pointer;
}
.text {
  color: var(--el-text-color-regular);
}

@keyframes motion{
  from {
    transform: translateY(-30%);
  }
  to {
    transform: translateY(0%);
  }
}
</style>
