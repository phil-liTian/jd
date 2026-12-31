<template>
  <div class="node-content">
    <div class="desc">{{ props.modelValue.marketingSceneResource?.joinSegment?.name }}</div>
  </div>
</template>

<script setup lang="ts">
interface Props {
  modelValue: any
}

const props = withDefaults(defineProps<Props>(), {
  modelValue: {},
})
</script>

<style lang="scss" scoped></style>
