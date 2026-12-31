<template>
  <div class="funnelProps">
    <span>按</span>
    <el-popover popper-class="grouppopover" placement="bottom-start" width="660" trigger="click" v-model="popVisible">
      <groupPopper
        v-if="popVisible"
        :groupdata="groupData"
        @change-GroupName="changeGroupName"
        :groupTemp="groupTemp"
        :rowindex="0"
        :timepreset="grouppreset"
        :key="popperkey"
      />
      <el-input
        class="propshowname"
        placeholder="请选择"
        suffix-icon="el-icon-caret-bottom"
        v-model="groupTemp[0].showname"
        readonly
        slot="reference"
        size="small"
      >
      </el-input>
    </el-popover>
    <span>计算</span>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import metadataJs from '@/script/metadataModules/index.js'

export default {
  props: ['paramevent'],
  components: {},
  data() {
    return {
      groupData: [],
      groupTemp: [{}],
      popVisible: false,
      popperkey: 0,
      firstEvent: '',
    }
  },
  computed: {
    ...mapState({
      grouppreset: state => state.grouppreset,
    }),
  },
  async created() {
    this.firstEvent = await metadataJs.ensureHasDetail(this.paramevent.events[0], { source: 'template' })
    this.initGroupData()
    this.initGroupTemp()
  },
  methods: {
    initGroupData() {
      let event = this.firstEvent
      const child =
        event &&
        event.propertyGroups.map(x => {
          const properties = x.properties.filter(p => p.dataType === 'String')
          return {
            groupCode: x.groupCode,
            groupName: x.groupName,
            properties,
          }
        })
      let groupd = [
        {
          groupName: event && event.name,
          child,
        },
      ]
      this.groupData = groupd
    },
    initGroupTemp() {
      const groups = this.paramevent && this.paramevent.groups
      let allProps = []
      let event = this.firstEvent
      event.propertyGroups.forEach(x => {
        const properties = x.properties.filter(p => p.dataType === 'String')
        allProps = allProps.concat(properties)
      })
      if (groups) {
        const findProp = groups[0] && allProps.find(x => x.code === groups[0].code)
        const item = {
          ...groups[0],
          name: findProp && findProp.name,
          showname: findProp && findProp.name,
        }
        this.groupTemp = findProp ? [item] : [{}]
      } else {
        const findusermid = allProps.find(x => x.code === 'user_mid') || allProps[0]
        if (findusermid) {
          this.groupTemp = [
            {
              ...findusermid,
              showname: findusermid.name,
            },
          ]
        }
      }
    },
    changeGroupName(item) {
      this.groupTemp = item
      this.popperkey++
      this.popVisible = false
    },
    exportprop() {
      const item = this.groupTemp && this.groupTemp[0]
      if (item && item.code) {
        return [
          {
            category: item.category,
            code: item.code,
            dataType: item.dataType,
            eventID: item.eventID,
            mode: item.mode,
            preset: item.preset,
          },
        ]
      } else {
        return null
      }
    },
  },
  mounted() {},
}
</script>

<style lang="scss" scoped>
.funnelProps {
  display: inline-block;
  margin-left: 5px;
  > span {
    margin: 0 5px;
  }
  .propshowname {
    width: 200px;
    position: relative;
    font-size: 14px;
  }
}
</style>
