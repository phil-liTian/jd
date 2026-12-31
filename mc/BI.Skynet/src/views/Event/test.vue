<template>test</template>
<script lang="ts">
import { defineComponent, reactive, ref, computed, onMounted } from 'vue'
export default defineComponent({
  name: 'test',
  props: {
    id: {
      type: Number,
      required: true,
    },
  },
  setup() {},
})
</script>
