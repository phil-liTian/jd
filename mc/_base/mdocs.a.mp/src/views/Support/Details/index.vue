<template>
  <div class="list">
    <leftnav :key="navkey" />
    <detail class="detail" :key="detailkey" />
  </div>
</template>

<script lang="ts">
import { defineComponent, reactive, toRefs, onMounted, computed, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import leftnav from '@/views/Support/components/leftnav.vue'
import detail from '@/views/Support/Details/detail.vue'

export default defineComponent({
  name: 'List',
  components: {
    leftnav,
    detail,
  },
  setup() {
    const route = useRoute()
    const router = useRouter()

    let state = reactive({
      navkey: 0,
      detailkey: 0,
    })

    let routeprojectID = computed(() => route.query.docType)
    let routedocID = computed(() => route.query.docID)
    watch(routeprojectID, (newValue, oldValue) => {
      state.navkey++
      state.detailkey++
    })
    watch(routedocID, (newValue, oldValue) => {
      state.detailkey++
    })
    onMounted(async () => {})

    return {
      ...toRefs(state),
    }
  },
})
</script>

<style lang="scss" scoped>
.list {
  height: 100%;
  background: #fff;
  display: flex;
  position: relative;
  .detail {
    margin-left: 280px;
  }
}
</style>
