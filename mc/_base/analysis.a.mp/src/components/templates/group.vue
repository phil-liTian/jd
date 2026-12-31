<template>
  <div class="">
    <div class="role">
      <label v-text="setting.groupName ? setting.groupName + '：' : ''"></label>
      <div class="role-con">
        <group-com
          ref="groupref"
          class="groupcontent"
          :importgroup="importgroup"
          :paramgroup="paramgroup"
          :sets="setting"
          :tempCode="tempCode"
          :key="groupkey"
        />
      </div>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import groupCom from './models/groupCom2'

export default {
  props: ['tempitem', 'alltemp', 'tempCode'],
  components: {
    groupCom,
  },
  data() {
    return {
      setting: null,
      groupkey: 0,
      importgroup: {},
      paramgroup: [],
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
      this.importgroup = {
        type: this.setting.datasource,
        eventID: allids,
      }
      this.paramgroup = this.tempitem.tempparam.groups
    },
    exportParam() {
      let group = {}
      let groups = (this.$refs['groupref'] && this.$refs['groupref'].exportgroup()) || []
      group.groups = groups
      group.source = this.setting.datasource
      let eventIDs = this.importgroup.eventID
      group.eventIDs = this.setting.datasource == 'entity' ? [] : eventIDs
      group.source = this.setting.datasource == 'entity' ? 'Entity' : 'Event'

      return group
    },
  },
  mounted() {},
}
</script>

<style lang="scss" scoped></style>
