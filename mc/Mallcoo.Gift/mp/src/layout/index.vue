<template>
  <LayComponent v-if="!isQiankun" :menuidentify="menuidentify" :propOptions="propOptions">
    <app-main />
  </LayComponent>

  <app-main v-else />
</template>
<script lang="ts" setup>
import { defineComponent, onMounted, reactive, ref } from 'vue'
import { AppMain } from './components'
import { LayComponent } from 'mp.menu/index'
import config from '@/utils/config'
import { qiankunWindow } from '../plugins/helper'

const isQiankun = computed(() => {
  return qiankunWindow.__POWERED_BY_QIANKUN__
})

const menuidentify = '/a/gift/'
const propOptions = {
  baseUrl: config.baseUrl,
  menuApi: config.baseUrl,
  signoutUrl: `${config.baseUrl}/a/passport/loginOut`,
  passwordUrl: `${config.baseUrl}/a/pmsn`,
  imgPath: config.pictureUrl,
}
</script>

<style lang="scss" scoped></style>
