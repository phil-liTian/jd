<template>
  <FocusPhotosCommon :focus-photos-type="FocusPhotosType.Index" />
</template>

<script lang="ts" setup>
import FocusPhotosCommon from '../components/FocusPhotosCommon.vue'
import { FocusPhotosType } from './etypes'
</script>