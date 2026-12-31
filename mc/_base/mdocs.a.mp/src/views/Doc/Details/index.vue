<template>
  <div class="list">
    <leftnav :key="navkey" />
    <!-- 文档或者页面 -->
    <!-- <detail class="detail" :key="detailkey" /> -->
    <div class="navright">
      <detail v-if="!toolType" class="detail" :key="detailkey" />
      <router-view v-if="toolType" :key="detailkey" />
    </div>
  </div>
</template>

<script lang="ts">
import { defineComponent, reactive, toRefs, onMounted, computed, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import leftnav from '@/views/Doc/components/leftnav.vue'
import detail from '@/views/Doc/Details/detail.vue'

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
      toolType: route.query.toolType,
    })

    let routeprojectID = computed(() => route.query.docType)
    let routedocID = computed(() => route.query.docID || route.params.docID)
    let routetoolType = computed(() => route.query.toolType || '')
    watch(routeprojectID, (newValue, oldValue) => {
      state.navkey++
      state.detailkey++
    })
    watch(routedocID, (newValue, oldValue) => {
      state.detailkey++
    })
    watch(routetoolType, (newValue, oldValue) => {
      state.toolType = route.query.toolType ? String(route.query.toolType) : ''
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
  .navright {
    margin-left: 280px;
    width: calc(100% - 280px);
    height: 100%;
  }
}
</style>
