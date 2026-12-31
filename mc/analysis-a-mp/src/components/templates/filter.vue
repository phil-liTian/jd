<template>
  <div class="">
    <div class="role">
      <label v-text="setting.filterName ? setting.filterName + '：' : ''"></label>
      <div class="role-con">
        <filterCom ref="filterref" :importfilter="importfilter" :paramfilter="paramfilter" :settings="setting" :tempCode="tempCode" filtertype="filter" />
      </div>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import filterCom from './models/filterCom2'
export default {
  components: {
    filterCom,
  },
  props: ['tempitem', 'alltemp', 'tempCode'],
  data() {
    return {
      setting: null,
      tempparam: null,
      importfilter: [],
      paramfilter: {},
    }
  },
  computed: {
    ...mapState({
      scatterMeta: state => state.scatterMeta,
    }),
  },
  created() {
    this.setting = this.tempitem.settings
    this.init()
  },
  methods: {
    init() {
      let allids = []
      // 分组组件 根据事件的选择事件是 组件 或者指定事件来拿到事件id
      //指定事件
      if (this.setting.choiceEvent == 'appoint') {
        allids = this.setting.eventCode
      } else {
        let alltemp = this.alltemp.filter(x => {
          return this.setting.eventCode.includes(x.code)
        })
        alltemp.forEach(x => {
          // allids = allids.concat(x.settings.event.eventsCode)
          if (x.tempparam && x.tempparam.events && x.tempparam.events.length > 0) {
            let ids = []
            x.tempparam.events.forEach(ev => {
              if (Array.isArray(ev.id)) {
                ids = ids.concat(ev.id)
              } else {
                ids.push(ev.id)
              }
            })
            allids = allids.concat(ids)
          } else if (x.settings.event) {
            allids = allids.concat(x.settings.event.eventsCode)
          } else if (x.type == 'Scatter') {
            let first = this.scatterMeta[0] && this.scatterMeta[0].events[0] && this.scatterMeta[0].events[0].id
            if (first) {
              allids.push(first)
            }
          }
        })
      }
      allids = allids.filter(x => x)
      this.importfilter = {
        type: this.setting.datasource,
        eventID: allids,
      }
      this.tempparam = this.tempitem.tempparam.filter
      this.paramfilter = {
        id: allids,
        filter: this.tempparam,
      }
    },
    exportParam() {
      let param = {
        filter: null,
      }
      let exportfilter = this.$refs['filterref'].exportfilter() ? this.$refs['filterref'].exportfilter() : null
      param.filter = exportfilter
      let eventIDs = this.importfilter.eventID
      param.eventIDs = this.setting.datasource == 'entity' ? [] : eventIDs
      param.source = this.setting.datasource == 'entity' ? 'Entity' : 'Event'
      return param
    },
  },
  mounted() {},
}
</script>

<style lang="scss" scoped></style>
