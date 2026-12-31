<template>
  <div class="events">
    <eventDim
      ref="eventref"
      v-if="tempparam.events"
      :sets="settings.event"
      :tempparam="tempparam.events"
      @temp-change="tempchange"
      :tempCode="tempCode"
      class="role"
    />
    <groupDim
      ref="groupref"
      v-if="settings.group.openGroup"
      :sets="settings.group"
      :tempparam="tempparam.groups"
      :tempCode="tempCode"
      @temp-change="tempchange"
      class="role"
    />
    <filterDim ref="filterref" v-if="settings.filter.openFilter" :sets="settings.filter" :tempparam="tempparam.filter" :tempCode="tempCode" class="role" />
  </div>
</template>

<script>
import eventDim from './models/eventDim'
import groupDim from './models/groupDim'
import filterDim from './models/filterDim'
export default {
  props: {
    tempitem: {
      type: Object,
    },
    tempCode: {
      type: String,
    },
  },
  data() {
    return {
      settings: {},
      tempparam: null,
    }
  },
  components: {
    eventDim,
    groupDim,
    filterDim,
  },
  created() {
    this.settings = this.tempitem.settings
    this.tempparam = this.tempitem.tempparam
    this.init()
  },
  methods: {
    init() {
      let eventCode = this.tempparam.events[0].id
      this.settings.group.eventCode = [eventCode]
      this.settings.filter.eventCode = [eventCode]
    },
    tempchange(item) {
      setTimeout(() => {
        this.$emit('temp-change', this.exportParam())
      }, 10)
    },
    exportParam() {
      let param = {
        events: null,
        groups: [],
        filter: null,
      }
      if (this.settings.event) {
        let event = this.$refs['eventref'].exportevent()
        param.events = event
      }
      if (this.settings.group.openGroup) {
        let group = this.$refs['groupref'].exportgroup()
        param.groups = group
      }
      if (this.settings.filter.openFilter) {
        let filter = this.$refs['filterref'].exportfilter()
        param.filter = filter
      }
      return param
    },
  },
}
</script>

<style lang="scss">
.events {
  .role {
  }
}
</style>
