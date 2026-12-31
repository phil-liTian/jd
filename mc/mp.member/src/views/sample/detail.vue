<template>
  <span v-if="checkPermission('SendRecordList', 72)">detail</span>
</template>
<script>
import { defineComponent } from 'vue'
import { useRouter } from 'vue-router'
import { useStore } from 'vuex'

export default defineComponent({
  setup() {
    const router = useRouter()
    const store = useStore()
    return { router, store }
  },
})
</script>
