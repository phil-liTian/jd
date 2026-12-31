<template>
  <LayComponent :menuidentify="menuidentify" :propOptions="propOptions">
    <app-main />
  </LayComponent>
</template>
<script lang="ts" setup>
import { defineComponent, onMounted, reactive, ref } from 'vue'
import { AppMain } from './components'
import { LayComponent } from 'mp.menu/index'
import config from '@/utils/config'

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
