<template>
  <div class="node-content">
    <div class="desc">参与过以下任意营销计划，将 <span style="color: #45a697">不可参与</span> 当前营销计划</div>
    <div class="desc" v-html="content"></div>
  </div>
</template>

<script setup lang="ts">
import displayUtil from '../../utils/displayUtil'

interface Props {
  modelValue: any
}

const props = withDefaults(defineProps<Props>(), {
  modelValue: {},
})

const content = computed(() => props.modelValue.planExclusion.map((item) => displayUtil.renderHtml(`${item.planName}（${item.planID}）`, '#E6A23C')).join('，'))
</script>

<style lang="scss" scoped></style>
