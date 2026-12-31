<template>
  <div class="eventinfo" v-if="loadOK">
    <infogroup
      ref="infogroupref"
      :groupdata="groupData"
      :paramgroup="groups"
      :infoparam="infoparam"
      :conditionData="conditionData"
      metaType="behavior"
      @change-group="changeGroup"
    />
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import infogroup from './infogroup'
import metadataJs from '@/script/metadataModules/index.js'

export default {
  name: 'eventinfo',
  props: ['infoparam'],
  data() {
    return {
      groupData: [],
      groups: [],
      allEvents: [],
      conditionData: [],
      loadOK: false,
    }
  },
  components: { infogroup },
  computed: {
    ...mapState({
      closeLeft: state => state.closeLeft,
      behaviorMeta: state => state.behaviorMeta,
    }),
  },
  async created() {
    this.conditionData = [...this.behaviorMeta].filter(x => {
      const events = x.events.filter(c => c.code != 'TargetMeasure')
      return (
        events.length && {
          ...x,
          events,
        }
      )
    })
    this.groups = this.infoparam.eventgroups
    this.init()
  },
  methods: {
    async init() {
      let allEvents = []
      this.conditionData.forEach(x => {
        allEvents = allEvents.concat(x.events)
      })
      // const firstEvent = allEvents.find(x => {
      //   const evt = x.propertyGroups.find(p => p.groupCode == 'event')
      //   return x.id == this.infoparam.events[0].id && evt && evt.properties && evt.properties.length > 0
      // })
      if (allEvents[0]) {
        let firstevt = await metadataJs.ensureHasDetail(allEvents[0], { source: 'behavior' })
        let evt = firstevt.propertyGroups.find(p => p.groupCode == 'event')
        if (!(evt && evt.properties && evt.properties.length > 0)) {
          firstevt = await metadataJs.ensureHasDetail(allEvents[1], { source: 'behavior' })
          evt = firstevt.propertyGroups.find(p => p.groupCode == 'event')
        }
        if (!(evt && evt.properties && evt.properties.length > 0)) {
          firstevt = await metadataJs.ensureHasDetail(allEvents[2], { source: 'behavior' })
          evt = firstevt.propertyGroups.find(p => p.groupCode == 'event')
        }
        if (evt) {
          const eventproperty = firstevt.propertyGroups.find(p => p.groupCode == 'event').properties
          this.groupData = [
            {
              name: firstevt.name,
              id: firstevt.id,
              child: eventproperty,
            },
          ]
          this.loadOK = true
        }
      }
    },
    changeGroup(item) {
      this.$emit('eventGroupChange', item)
    },

    exportParam() {
      const params = this.$refs['infogroupref'].exportParam()
      return params
    },
  },
  mounted() {},
  destroyed() {
    this.allEvents = []
    this.conditionData = []
  },
}
</script>

<style lang="scss" scoped></style>
