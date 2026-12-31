<script setup lang="ts">
import { getLocales, elementI18n } from '@/i18n'
import BaseLayout from '@/remote-modules/base/Layout'
import LanguageSelector from '@/layouts/LanguageSelector.vue'

const currentLocale = ref({})
const route = useRoute()

watch(
  () => route.fullPath,
  () => {
    currentLocale.value = elementI18n[getLocales()]
  },
  { immediate: true }
)
</script>

<template>
  <el-config-provider :locale="currentLocale">
    <BaseLayout title="CRM配置" menu-identify="/a/clyconfig">
      <template #header>
        <div class="language-wrapper">
          <LanguageSelector />
        </div>
      </template>
      <router-view />
    </BaseLayout>
  </el-config-provider>
</template>

<style scoped lang="scss">
.language-wrapper {
  margin-left: 8px;
}
</style>
