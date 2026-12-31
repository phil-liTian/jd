<template>
  <div style="display: flex; align-items: center">
    <el-popover :content="content" placement="top">
      <template #reference>
        <el-icon style="margin-right: 5px; margin-top: -3px" :size="18" color="#4fb0ff">
          <QuestionFilled />
        </el-icon>
      </template>
    </el-popover>
    {{ title }}
  </div>
</template>
<script setup lang="ts">
const { title, content } = defineProps<{
  title: string
  content: string
}>()
</script>
