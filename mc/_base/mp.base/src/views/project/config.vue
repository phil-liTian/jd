<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <Base />
    </div>
  </div>
</template>

<script lang="ts">
import { defineComponent, ref } from 'vue'
import { useStore } from 'vuex'
import { useRouter } from 'vue-router'
import Base from './base.vue'
import UserAgreement from './userAgreement.vue'
export default defineComponent({
  components: { Base, UserAgreement },
  setup() {
    const store = useStore()
    const router = useRouter()

    return {
      activeName: ref('first'),
    }
  },
})
</script>
<style lang="scss">
.tab-tip {
  color: #909294;
}
</style>
