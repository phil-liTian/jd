<!--
 * @Author: phil
 * @Date: 2025-12-01 15:46:27
-->

<template>
  <div class="simple-modal-demo">
    <jd-modal
     v-model:show="showModal"
      showClose
      title="详情"
      width="400px"
      @cancel="handleCancel"
      @ok="handleOk"
    />
  </div>
</template>

<script setup>
  import { ref } from 'vue';
  import JdModal from '@c/jd-modal/BasicModal.vue';
  const showModal = ref(true);
  const handleCancel = () => {
    console.log('handleCancel');
  };

  const handleOk = () => {
    console.log('ok===');
  };
</script>

<style scoped lang="less"></style>
