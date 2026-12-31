<script setup lang="ts">
import { useRouter } from "vue-router";
let router = useRouter();
function gotopage() {
  router.push('/GetOpenId')
}
</script>

<template>
  <h1 @click="gotopage">1asfsfs</h1>
</template>
