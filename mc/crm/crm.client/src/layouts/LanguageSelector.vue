<template>
  <div class="language-selector">
    <el-select v-model="selectedLocale" @change="handleChange">
      <el-option v-for="locale in locales" :key="locale" :label="getLabel(locale)" :value="locale"></el-option>
    </el-select>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { useRouter, useRoute } from 'vue-router'
// @ts-ignore
import { getLocales, SUPPORTED_LOCALES } from '@/i18n'

const router = useRouter()
const route = useRoute()

const currenLocale = getLocales()
const selectedLocale = ref(currenLocale)
const locales = SUPPORTED_LOCALES || []

const languages: any = {
  'en-US': {
    language: 'Language',
    english: 'English',
    chinese: 'Simplified Chinese',
    hk: 'Traditional Chinese'
  },
  'zh-CN': {
    language: '语言',
    english: 'English',
    chinese: '简体中文',
    hk: '繁体中文'
  },
  'zh-HK': {
    language: '語言',
    english: 'English',
    chinese: '簡體中文',
    hk: '繁體中文'
  }
}

const getLabel = (language: string, key?: any): string => {
  if (!key) {
    if (language === 'en-US') {
      key = 'english'
    } else if (language === 'zh-CN') {
      key = 'chinese'
    } else if (language === 'zh-HK') {
      key = 'hk'
    }
  }
  return languages[selectedLocale.value][key]
}

const handleChange = (value: string) => {
  localStorage.setItem('language', value)
  router.replace({ query: { ...route.query, lang: value } })
  setTimeout(() => {
    location.reload()
  }, 150)
}
</script>

<style scoped lang="scss">
.language-selector {
  text-align: left;
  :deep(.el-select) {
    width: 80px;
    .el-select__wrapper {
      box-shadow: none;
      text-align: right;
      padding: 0;
    }
  }
}
</style>
