<template>
  <div id="app">

    <router-view/>
    
    <mc-page></mc-page>
  </div>
</template>

<script>
  import mcPage from '@/components/mc-page/index.vue'
  
  export default {
    components: {
      mcPage
    },
    created() {
      this.$store.commit('setCloudPay')
    }
  }
</script>

<style lang="scss">

</style>
