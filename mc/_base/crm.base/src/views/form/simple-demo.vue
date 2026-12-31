<!--
 * @Author: phil
 * @Date: 2025-10-16 10:11:49
-->
<template>
  <div class="form-demo">
    <!-- <div
      class="dynamic-view"
      :style="{ width: dynamicWidth + 'px' }"
    >
      测试内容 我需要动态展示
    </div>
    <div
      class="dynamic-view slow"
      :style="{ width: dynamicWidth + 'px' }"
    >
      测试内容 我需要动态展示
    </div> -->

    <JDForm
      :schemas="fields"
      :form-data="formData"
      :base-col-props="{ span: 8 }"
      :action-col-options="{ span: 8 }"
      @submit="handleSubmit"
      @reset="handleReset"
    />
  </div>
</template>

<script setup>
  import { ref, onMounted, onUnmounted } from 'vue';
  import JDForm from '@c/jd-form/BasicForm.vue';
  import { formFields, defaultFormData } from '@/views/form/data.config';

  const fields = ref(formFields);
  const formData = ref({ ...defaultFormData });
  const dynamicWidth = ref(0);

  let animationInterval = null;

  const handleSubmit = formData => {
    console.log('表单提交数据:', formData);
  };

  const handleReset = () => {
    formData.value = { ...defaultFormData };
    console.log('表单已重置');
  };

  // 启动宽度动画
  const startWidthAnimation = () => {
    let increasing = true;
    animationInterval = setInterval(() => {
      if (increasing) {
        dynamicWidth.value += 5;
        if (dynamicWidth.value >= 300) {
          increasing = false;
        }
      } else {
        dynamicWidth.value -= 5;
        if (dynamicWidth.value <= 0) {
          increasing = true;
        }
      }
    }, 50);
  };

  onMounted(() => {
    startWidthAnimation();
  });

  onUnmounted(() => {
    if (animationInterval) {
      clearInterval(animationInterval);
    }
  });
</script>

<style scoped>
  /* .dynamic-view {
    background-color: #000;
    color: #fff;
    padding: 20px;
    margin-bottom: 20px;
    border-radius: 4px;
    transition: width 0.1s ease-in-out;
    overflow: hidden;
    white-space: nowrap;
  }

  .slow {
    transition: width 0.2s ease-in;
  } */
</style>
