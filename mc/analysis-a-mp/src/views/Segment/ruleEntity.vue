<template>
  <filter-com
    ref="filter"
    class="filtercontent"
    :paramfilter="getparamfilter()"
    :isGroupProject="isGroupLabel"
    :ignoreFields="ignoreFields"
    @eventchange="eventchange"
  />
</template>

<script>
import filterCom from '@/components/search/filter'

export default {
  props: ['entity', 'category', 'source', 'ignoreFields'],
  components: { filterCom },
  data() {
    return {
      isGroupLabel: this.$route.query.isGroupLabel == 'true', //是否集团
    }
  },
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
