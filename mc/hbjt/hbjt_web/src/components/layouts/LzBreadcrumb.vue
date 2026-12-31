<template>
  <el-breadcrumb separator-icon="ArrowRight">
    <el-breadcrumb-item v-for="(item, index) in breadcrumbs" :key="index">
      {{ item }}
    </el-breadcrumb-item>
  </el-breadcrumb>
</template>

<script lang="ts" setup>
const route = useRoute();

const breadcrumbs = computed(() => {
  const result = route.matched.map((e) => e.name).filter((e) => e);
  return new Set(result);
});
</script>

<style lang="scss" scoped>
:deep(.el-breadcrumb__inner) {
  white-space: nowrap;
}

</style>
