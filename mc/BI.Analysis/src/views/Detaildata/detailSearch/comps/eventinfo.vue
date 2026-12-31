<template>
  <div class="eventinfo">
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

export default {
  name: 'eventinfo',
  props: ['infoparam'],
  data() {
    return {
      groupData: [],
      groups: [],
      allEvents: [],
      conditionData: [],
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
    this.conditionData = [...this.behaviorMeta]
    this.groups = this.infoparam.eventgroups
    this.init()
  },
  methods: {
    init() {
      let allEvents = []
      this.conditionData.forEach(x => {
        allEvents = allEvents.concat(x.events)
      })
      const firstEvent = allEvents.find(x => {
        const evt = x.propertyGroups.find(p => p.groupCode == 'event')
        return x.id == this.infoparam.events[0].id && evt && evt.properties && evt.properties.length > 0
      })
      const eventproperty = firstEvent.propertyGroups.find(p => p.groupCode == 'event').properties
      this.groupData = [
        {
          name: firstEvent.name,
          id: firstEvent.id,
          child: eventproperty,
        },
      ]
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
