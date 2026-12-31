<template>
  <div class="metadata" v-loading.fullscreen.lock="loading" element-loading-background="rgba(0, 0, 0, 0.8)">
    <div class="page-title">
      <h2>元数据管理</h2>
    </div>
    <div class="page-main">
      <div :key="key">
        <div class="tab">
          <el-tabs v-model="tabName">
            <el-tab-pane v-if="$commJs._point('BIM_F0012')" label="实体管理" name="entity" />
            <el-tab-pane v-if="$commJs._point('BIM_F0014')" label="实体属性管理" name="entityProperty" />
            <el-tab-pane v-if="$commJs._point('BIM_F0016')" label="事件管理" name="event" />
            <!-- <el-tab-pane v-if="$commJs._point('BIM_F0020')" label="事件分类管理" name="eventGroup" /> -->
            <el-tab-pane v-if="$commJs._point('BIM_F0045')" label="枚举管理" name="enum" />
          </el-tabs>
        </div>
        <entity v-if="tabName == 'entity'" :categories="metadata.categories" :metaSource="topTabName" @refresh="loadMetadata" />
        <entity-property
          v-if="tabName == 'entityProperty'"
          :entities="metadata.entities"
          :categories="metadata.categories"
          :metaSource="topTabName"
          @refresh="loadMetadata"
        />
        <event v-if="tabName == 'event'" :events="metadata.events" :groups="metadata.eventGroups" :metaSource="topTabName" @refresh="loadMetadata" />
        <event-group v-if="tabName == 'eventGroup'" :groups="metadata.eventGroups" :metaSource="topTabName" @refresh="loadMetadata" />
        <enums v-if="tabName == 'enum'" :enums="enums" :metaSource="topTabName" @refresh="loadEnum" />
      </div>
    </div>
  </div>
</template>

<script>
import entity from './entity'
import entityProperty from './entityProperty'
import event from './event'
import eventGroup from './eventGroup'
import enums from './enum.vue'
import { getMetadata } from './../../api/api'
import { getEnums } from './../../api/api'

export default {
  name: 'MetadataManage',
  components: { entity, entityProperty, event, eventGroup, enums },
  data() {
    return {
      topTabName: 'BI',
      tabName: '',
      metadata: {},
      enums: [],
      key: 1,
      loading: false,
    }
  },
  mounted() {},
  async created() {
    this.loading = true
    await this.loadMetadata()
    await this.loadEnum()
    if (this.$commJs._point('BIM_F0012')) {
      this.tabName = 'entity'
    } else if (this.$commJs._point('BIM_F0014')) {
      this.tabName = 'entityProperty'
    } else if (this.$commJs._point('BIM_F0016')) {
      this.tabName = 'event'
    } else if (this.$commJs._point('BIM_F0020')) {
      this.tabName = 'eventGroup'
    }
    this.loading = false
  },
  methods: {
    async loadMetadata() {
      let self = this
      this.loading = true
      let topTabName = self.topTabName
      let res = await getMetadata(topTabName)
      let categories = res.data.categories || []
      res.data.entities.forEach(entity => {
        let category = categories.find(x => x.code == entity.category)
        if (category) entity.categoryName = category.nameCN
        if (entity.displayType) entity.displayTypeName = this.metaDataDisplayType[entity.displayType]
      })
      let eventGroups = res.data.eventGroups || []
      res.data.events.forEach(event => {
        let group = eventGroups.find(x => x.id == event.groupID)
        if (group) event.groupNameCN = group.nameCN
      })
      self.metadata = res.data
      self.key++
      this.loading = false
    },
    async loadEnum() {
      let self = this
      this.loading = true
      let topTabName = self.topTabName
      let res = await getEnums(topTabName)
      self.enums = res.data
      self.key++
      this.loading = false
    },
    async handleClick(tab, event) {
      await this.loadMetadata()
      await this.loadEnum()
      this.key++
    },
  },
}
</script>
