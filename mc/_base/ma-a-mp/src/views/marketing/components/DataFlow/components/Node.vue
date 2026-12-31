<template>
  <div class="node-container" v-if="props.data.nodeType">
    <div class="node-wrapper">
      <NormalNode v-if="props.data.nodeType === 'normal'" :data="props.data"> </NormalNode>
      <ConditionNode v-else-if="props.data.nodeType === 'condition'" :data="props.data"></ConditionNode>
      <DecisionNode v-else-if="props.data.nodeType === 'decision'" :data="props.data"></DecisionNode>
      <ABNode v-else-if="props.data.nodeType === 'ab'" :data="props.data"></ABNode>
      <EndNode v-else-if="props.data.nodeType === 'end'"></EndNode>
    </div>
  </div>
</template>

<script lang="ts">
export default {
  name: 'Node',
}
</script>

<script setup lang="ts">
import EndNode from './EndNode.vue'
import ConditionNode from './ConditionNode.vue'
import NormalNode from './NormalNode.vue'
import DecisionNode from './DecisionNode.vue'
import ABNode from './ABNode.vue'

interface Props {
  data: any
}
const props = withDefaults(defineProps<Props>(), {
  data: {},
})
</script>

<style lang="scss" scoped></style>
