<template>
  <div class="tab-content">
    <div class="info-section">
      <div class="table-section">
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, watch, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import ElInputI18n from '@/components/ElInputI18n.vue'
import { ElMessage } from 'element-plus'
import { getLocalesKey } from '@/i18n'

interface I18nValue {
  zh_CN: string
  zh_HK: string
  en_US: string
}

const route = useRoute()
const router = useRouter()

const props = defineProps<{
}>()
</script>

<style scoped>

</style>
