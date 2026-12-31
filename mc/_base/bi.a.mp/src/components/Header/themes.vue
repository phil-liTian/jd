<template>
  <div class="themes"></div>
</template>

<script setup lang="ts">
import { ref, computed } from 'vue'
import BI_config from '@/utils/config'
import storGlobal from '@/stores/global'
const globalStore = storGlobal()

const system = computed(() => globalStore.system)

defineProps<{ headdata: any }>()
</script>

<style lang="scss" scoped></style>
