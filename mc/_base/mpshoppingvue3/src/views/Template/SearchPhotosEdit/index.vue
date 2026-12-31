<template>
  <FocusPhotosCommon :focus-photos-type="FocusPhotosType.Search" />
</template>

<script lang="ts" setup>
import FocusPhotosCommon from '../components/FocusPhotosCommon.vue'
import { FocusPhotosType } from '../FocusPhotosEdit/etypes'
</script>