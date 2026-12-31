<script setup lang="ts">

</script>

<template>
  <div>asd
    <!-- <div id="subapp-container"></div> -->
     <WujieVue width="100%" height="100%" name="vue3" url="http://localhost:5175" :sync="true"></WujieVue>

     <!-- <wujie-app width="100%" height="100%" name="vue3" url="http://localhost:5175" :sync="true"></wujie-app> -->
  </div>
</template>

<style scoped>
.logo {
  height: 6em;
  padding: 1.5em;
  will-change: filter;
  transition: filter 300ms;
}
.logo:hover {
  filter: drop-shadow(0 0 2em #646cffaa);
}
.logo.vue:hover {
  filter: drop-shadow(0 0 2em #42b883aa);
}
</style>
