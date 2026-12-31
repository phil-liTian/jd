<template>
  <div class="add-behavior" v-if="eventItem">
    <scatter ref="scatterref" :tempitem="tempitem" @temp-change="item => tempchange(item)" />
    <group-com ref="groupref" :key="eventItem.id" class="groupcontent" :importgroup="importgroup" :paramgroup="paramgroup" :sets="groupSetting" />
    <filterCom
      ref="filterref"
      :key="eventItem.id + 1"
      class="filtercontent"
      :importfilter="importfilter"
      :paramfilter="paramfilter"
      :settings="filterSetting"
      filtertype="filter"
    />
    <timePicker ref="timeref" class="timecontent" :tempitem="importtime" />
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import scatter from '@/components/templates/scatter'
import groupCom from '@/components/templates/models/groupCom2'
import filterCom from '@/components/templates/models/filterCom2'
import timePicker from '@/components/templates/timePicker'

export default {
  data() {
    return {
      tempitem: {
        code: 'C100',
        settings: { scatterName: '' },
        type: 'Scatter',
        tempparam: { code: 'C100', type: 'Scatter' },
      },
      importgroup: {},
      paramgroup: [],
      groupSetting: {},
      eventItem: '',

      importfilter: [],
      paramfilter: {},
      filterSetting: {},

      importtime: {},
    }
  },
  components: { scatter, groupCom, filterCom, timePicker },
  computed: {
    ...mapState({
      scatterMeta: state => state.scatterMeta,
      originTempBehaviorMeta: state => state.originTempBehaviorMeta,
    }),
  },
  async created() {
    this.$store.commit('setTempBehaviorMeta', this.originTempBehaviorMeta)
    this.init()
  },
  methods: {
    init() {
      const firstEvent = this.scatterMeta[0].events[0]
      this.eventItem = firstEvent
      this.importgroup = {
        type: 'event',
        eventID: [firstEvent.id],
      }

      this.groupSetting = {
        groupName: '',
        moreGroup: false,
        datasource: 'event',
        choiceEvent: 'event',
        eventCode: ['C100'],
        showType: 'common',
        attrFilterCode: 'all',
        defaultGroup: [],
        isFixed: false,
        showFilter: 'all',
      }

      this.importfilter = {
        type: 'event',
        eventID: [firstEvent.id],
      }
      this.paramfilter = {
        id: [firstEvent.id],
        filter: { operator: 'and', conditions: [] },
      }

      this.filterSetting = {
        filterName: '',
        moreGroup: true,
        datasource: 'event',
        choiceEvent: 'event',
        eventCode: ['C100'],
        showType: 'common',
        attrFilterCode: 'all',
        defaultGroup: [],
        isFixed: false,
      }

      this.importtime = {
        code: 'C104',
        settings: {
          timedateName: '',
          defaultDate: '7',
          interval: '-1',
          timeStyle: 'range',
          dateLimit: '',
          timeRanges: { mode: 'Absolute', start: '2024-12-09', end: '2024-12-16' },
        },
        type: 'TimePicker',
        tempparam: { code: 'C104', type: 'TimePicker', timeRange: { mode: 'Absolute', start: '2024-12-09', end: '2024-12-16' } },
      }
    },
    tempchange(item) {
      this.eventItem = item.events[0]
      this.importgroup = {
        type: 'event',
        eventID: [item.events[0].id],
      }

      this.importfilter = {
        type: 'event',
        eventID: [item.events[0].id],
      }
    },

    exportParam() {
      const Scatter = this.$refs['scatterref'].exportParam()
      const Group = this.$refs['groupref'].exportgroup()
      const Filter = this.$refs['filterref'].exportfilter()
      const TimePicker = this.$refs['timeref'].exportParam()

      let findEvent = ''
      this.scatterMeta.forEach(x => {
        x.events.forEach(y => {
          if (y.id === this.eventItem.id) {
            findEvent = y
          }
        })
      })
      return { Scatter, Group, Filter, TimePicker: TimePicker.timeRange, eventName: findEvent.name }
    },
  },
  mounted() {},
}
</script>

<style lang="scss" scoped>
.groupcontent {
  margin-top: 15px;
  margin-left: 5px;
}
.filtercontent {
  margin-left: 30px;
}
</style>
