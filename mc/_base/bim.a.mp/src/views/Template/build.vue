<template>
  <div id="build" class="build">
    <div v-if="metadata" :key="buildkey" class="build-main">
      <!-- 组件设置改变会影响其他组件 因此每个组件改变的时候 执行 reload() 重新加载整个组件列表-->
      <component
        :is="temp.type + 'Temp'"
        v-for="(temp, i) in showTemp"
        :key="i"
        :ref="'temp' + i"
        :tempidx="i"
        :showtemp="showTemp"
        :metadatas="metadata"
        :templateusage="usage"
        class="temp"
        :class="{ active: activeTemp == i }"
        @click.stop.native="checkTemp(i)"
        @changeTemp="reload"
      />
      <div class="add-btn">
        <el-dropdown trigger="click" @command="addCommand">
          <el-button type="text">+ 添加组件</el-button>
          <el-dropdown-menu slot="dropdown">
            <el-dropdown-item v-for="(ad, i) in addNames" :key="i" :command="ad.type">{{ ad.label }}</el-dropdown-item>
          </el-dropdown-menu>
        </el-dropdown>
      </div>
    </div>
  </div>
</template>

<script>
import { getBeMetadata, getAttrMetadata, getScatterMetadata } from '@/api/biapi'
import { buildData, addModules } from '../../datas/buildData'

import { EventTemp, GroupTemp, FilterTemp, TimePickerTemp, NumberPickerTemp, WindowTemp, FunnelTemp, ScatterTemp, PathTemp } from '@/components/buildModules'

export default {
  components: { EventTemp, GroupTemp, FilterTemp, TimePickerTemp, NumberPickerTemp, WindowTemp, FunnelTemp, ScatterTemp, PathTemp },
  props: {
    usage: {
      type: String,
      default: function() {
        return ''
      },
    },
    tempbuild: {
      type: Object,
      default: function() {
        return []
      },
    },
  },
  data() {
    return {
      buildkey: 0,
      // buildHeight: '10px',
      addNames: addModules,
      showTemp: [],
      activeTemp: -1,
      metadata: null,
    }
  },
  watch: {},
  created() {
    this.showTemp = this.tempbuild.components

    this.showTemp.forEach(x => {
      if (x.type == 'TimePicker') {
        x.settings.interval = x.settings.interval || '-1'
      }
    })
    this.getBeMeta()
  },
  mounted() {
    this.globalClick(this.showSet)
  },
  methods: {
    showSet(e) {
      let set = document.getElementById('build')
      if (set && set.contains(e.target)) {
        //点击范围在组件上
      } else {
        this.activeTemp = -1
      }
    },
    getBeMeta() {
      let list = {
        beMetadata: null,
        attrMetadata: null,
      }
      Promise.all([getBeMetadata(), getAttrMetadata(), getScatterMetadata()]).then(values => {
        list.beMetadata = values[0].data
        list.attrMetadata = values[1].data
        list.scatterMetadata = values[2].data

        this.$store.commit('setBehaviorMetadata', list.beMetadata)
        this.$store.commit('setAttrMetadata', list.attrMetadata)
        this.$store.commit('setScatterMetadata', list.scatterMetadata)

        this.metadata = list
        if (this.showTemp.length > 0) {
          this.checkTemp('-1')
        } else {
          this.checkTemp('-1')
        }
      })
    },
    addCommand(item) {
      let list = JSON.parse(JSON.stringify(buildData[item]))
      list.code = this.showTemp.length > 0 ? 'C' + (parseInt(this.showTemp.slice(-1)[0].code.slice(1, 4)) + 1) : 'C100'

      this.showTemp.push(list)
      this.activeTemp = this.showTemp.length - 1
      this.reload()
    },
    checkTemp(i) {
      this.activeTemp = i
    },
    delTemp(i, name) {
      this.$confirm(`即将删除组件 ${name}, 是否继续?`, '确认', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      })
        .then(() => {
          this.showTemp.splice(i, 1)
          if (this.showTemp.length > 0) {
            this.activeTemp = 0
          } else {
            this.activeTemp = -1
          }
          this.reload()
        })
        .catch(() => {})
    },
    reload(item) {
      this.showTemp = item || this.showTemp
      this.buildkey++
    },
  },
}
</script>

<style lang="scss" scoped>
.build {
  margin: 10px 0 0;
}
</style>
