<template>
  <filter-com ref="filter" class="filtercontent" :paramfilter="getparamfilter()" @eventchange="eventchange" />
</template>

<script>
import filterCom from '@/components/search/filter'

export default {
  props: ['entity', 'category', 'source'],
  components: { filterCom },
  methods: {
    getFilter() {
      return this.$refs.filter.exportfilter()
    },
    eventchange(item) {
      this.Event.$emit('realtimeEvent', { entity: item })
    },
    getparamfilter() {
      let param = {}
      param.filter = this.entity
      param.source = this.source || 'segmententity'
      param.eventIds = [this.category]
      return param
    },
  },
}
</script>
