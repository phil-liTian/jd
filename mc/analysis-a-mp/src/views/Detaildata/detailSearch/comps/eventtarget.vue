<template>
  <div class="eventtarget">
    <eventgroup
      ref="eventgroupref"
      :conditionData="conditionData"
      :paramgroup="eventParam.eventstarget"
      :detailType="eventParam.target"
      :eventParam="eventParam"
      @change-group="changeGroup"
    />
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import eventgroup from './eventgroup'

export default {
  name: 'eventtarget',
  props: ['eventParam'],
  data() {
    return {
      conditionData: [],
      eventtargetParam: '',
    }
  },
  components: { eventgroup },
  computed: {
    ...mapState({
      closeLeft: state => state.closeLeft,
      behaviorMeta: state => state.behaviorMeta,
    }),
  },
  async created() {
    this.init()
  },
  methods: {
    init() {
      let copyMeta = []
      const category = this.eventParam.usergroups[0].category
      this.behaviorMeta.forEach(x => {
        const newevents = x.events.filter(evt => {
          return evt.actors.includes(category)
        })
        if (newevents && newevents.length > 0) {
          const newx = {
            ...x,
            events: newevents,
          }
          copyMeta.push(newx)
        }
      })
      this.conditionData = copyMeta
    },
    changeGroup(item) {
      this.$emit('eventTargetChange', item)
    },
    exportParam() {
      const params = this.$refs['eventgroupref'].exportParam()
      return params
    },
  },
  mounted() {},
  destroyed() {
    this.conditionData = []
  },
}
</script>

<style lang="scss" scoped></style>
