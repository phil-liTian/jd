<template></template>

<script setup lang="ts">
import { useStore } from 'vuex'
import { onBeforeMount } from 'vue'
const store = useStore()
import { useRouter } from 'vue-router'
const router = useRouter()

onBeforeMount(async () => {
  // const list = await store.dispatch('user/getProjectDropdown')
  // if (list?.length) {
  //     const pid = list[0].projectID
  //     router.replace(`/dashboard/index/${pid}?projectID=${pid}`)
  // }
  router.replace(`/org/workbench`)
})
</script>
