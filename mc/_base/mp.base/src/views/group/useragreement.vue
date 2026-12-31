<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <UserAgreement type="group" />
    </div>
  </div>
</template>

<script lang="ts">
import { defineComponent, ref } from 'vue'
import UserAgreement from '../project/userAgreement.vue'
export default defineComponent({
  components: { UserAgreement },
})
</script>
