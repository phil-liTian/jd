<template>
  <el-dialog custom-class="detail" :destroy-on-close="true" :before-close="handleClose" v-model="dialogVisible" size="tiny" width="80%">
    <template #header>
      <el-text class="drawer-title">更新详情</el-text>
    </template>
    <div class="container" v-loading.fullscreen.lock="loading" :element-loading-text="loadingText" element-loading-background="rgba(0, 0, 0, 0.8)">
      <el-tabs v-model="activeName" @tab-change="handleClick">
        <el-tab-pane v-for="tab in tabs.filter((x:any) => x.count > 0)" :key="tab.code" :name="tab.code">
          <template #label>
            <el-badge :value="badge[tab.code]" class="item"
              ><span>
                {{ tab.name }}
              </span></el-badge
            >
          </template>
          <div style="display: flex" v-if="entrys.length > 0" :key="key">
            <div class="entry">
              <ul>
                <li v-for="(item, idx) in entrys" :key="idx" :class="{ active: item.id == activeid }" @click="checkentry(item)">
                  {{ item.name }}
                </li>
              </ul>
            </div>
            <div class="log" v-if="logKey">
              <pre :id="'compareLog' + tab.code"></pre>
            </div>
          </div>
        </el-tab-pane>
      </el-tabs>
      <div class="version_desc" v-if="!version">
        <span class="desc_label">版本描述 </span>
        <el-input v-model="description" maxlength="300" type="textarea" :autosize="{ minRows: 4 }" placeholder="300字以内" autocomplete="off" />
        <div class="desc_error" :style="{ display: descIsEmpty ? 'block' : 'none' }">请输入版本描述</div>
      </div>
      <div class="btn" v-if="!version">
        <el-button round @click="handleClose">取消</el-button>
        <el-button type="primary" round @click="submit()">发布</el-button>
      </div>
    </div>
  </el-dialog>
</template>
<script lang="ts">
import { defineComponent, reactive, ref, toRefs, computed, onMounted } from 'vue'
import { ElMessageBox, ElMessage, ElLoading } from 'element-plus'
import { useRoute } from 'vue-router'
import {
  create,
  getLastUpdatedCondEventsupdate,
  getLastUpdatedEnums,
  getLastUpdatedApibizfields,
  getLastUpdatedEventdbfields,
  getLastUpdatedEntities,
  getLastUpdatedEventcategories,
  getLastUpdatedEventbizfields,
  getLastUpdatedEventapifields,
  getPersistentUpdateLog,
  getLastUpdatedCustomdatasettables,
  getLastUpdatedCustomdatasetviews,
  getLastUpdatedBaseEventDts,
  getLastUpdatedEventMeasures,
  getLastUpdatedEntityCategories,
  getLastUpdatedEventFixedMeasures,
  getLastUpdatedEventCustomMeasures,
  getLastUpdatedEventCommonMeasures,
  getLastUpdatedEntityCommonMeasures,
  getBadges,
} from '@/api/version'
const Diff = require('diff')
export default defineComponent({
  name: 'DetailDialog',
  props: {
    version: {
      type: String,
      required: true,
    },
  },
  setup(props, context) {
    const route = useRoute()
    let source = route.params.source || 'bi'
    let state = reactive({
      persistentLog: null as any,
      activeid: '',
      currentVersion: '',
      dialogVisible: true,
      activeName: '',
      entrys: [] as any,
      details: [] as any,
      logKey: 1,
      key: 1,
      badge: {} as any,
      tabs: [] as any,
      count: 0,
      handleClicking: false,
    })
    let loading = ref(false)
    let loadingText = ref('')
    const handleClose = () => {
      context.emit('close')
    }

    const handleClick = async () => {
      state.activeid = ''
      state.entrys = []
      state.details = []
      if (state.handleClicking) return

      state.handleClicking = true
      switch (state.activeName) {
        case 'condEvent':
          await getCondEvent()
          break
        case 'entity':
          await getEntity()
          break
        case 'eventCategory':
          await getEventcategory()
          break
        case 'enum':
          await getEnum()
          break
        case 'apibizfield':
          await getApibizfield()
          break
        case 'eventdbfield':
          await getEventdbfield()
          break
        case 'eventbizfield':
          await getEventbizfield()
          break
        case 'eventapifield':
          await getEventapifield()
          break
        case 'customdatasettable':
          await getCustomdatasettables()
          break
        case 'customdatasetview':
          await getCustomdatasetviews()
          break
        case 'baseeventdt':
          await getBaseEventDts()
          break
        case 'eventMeasures':
          await getEventMeasures()
          break
        case 'entitycategory':
          await getEntityCategories()
          break
        case 'entityCommonMeasure':
          await getEntityCommonMeasures()
          break
        case 'eventCommonMeasure':
          await getEventCommonMeasures()
          break
        case 'eventCustomMeasure':
          await getEventCustomMeasures()
          break
        case 'eventFixedMeasure':
          await getEventFixedMeasures()
          break
      }

      if (state.entrys.length > 0) {
        state.activeid = state.entrys[0].id
        comparelog()
      }
      state.handleClicking = false
      state.key++
    }

    const getEntityCommonMeasures = async () => {
      let res
      if (props.version) {
        res = state.persistentLog[state.activeName]
      } else {
        res = (await getLastUpdatedEntityCommonMeasures()) as any
      }
      let list = res.map((x: any) => ({
        id: x.skynet.entityId,
        name: `${x.skynet.name}`,
      }))
      state.activeid = ''
      state.entrys = []
      state.details = []
      state.entrys.push(...list)
      state.details.push(...res)
    }

    const getEventCommonMeasures = async () => {
      let res
      if (props.version) {
        res = state.persistentLog[state.activeName]
      } else {
        res = (await getLastUpdatedEventCommonMeasures()) as any
      }
      let list = res.map((x: any) => ({
        id: x.skynet.id,
        name: `${x.skynet.name}`,
      }))
      state.activeid = ''
      state.entrys = []
      state.details = []
      state.entrys.push(...list)
      state.details.push(...res)
    }

    const getEventCustomMeasures = async () => {
      let res
      if (props.version) {
        res = state.persistentLog[state.activeName]
      } else {
        res = (await getLastUpdatedEventCustomMeasures()) as any
      }
      let list = res.map((x: any) => ({
        id: x.skynet.condEvent,
        name: `${x.skynet.name}`,
      }))
      state.activeid = ''
      state.entrys = []
      state.details = []
      state.entrys.push(...list)
      state.details.push(...res)
    }

    const getEventFixedMeasures = async () => {
      let res
      if (props.version) {
        res = state.persistentLog[state.activeName]
      } else {
        res = (await getLastUpdatedEventFixedMeasures()) as any
      }
      let list = res.map((x: any) => ({
        id: x.skynet.condEvent,
        name: `${x.skynet.name}`,
      }))
      state.activeid = ''
      state.entrys = []
      state.details = []
      state.entrys.push(...list)
      state.details.push(...res)
    }

    const getCondEvent = async () => {
      let res
      if (props.version) {
        res = state.persistentLog[state.activeName]
      } else {
        res = (await getLastUpdatedCondEventsupdate()) as any
      }
      let list = res.map((x: any) => ({
        id: x.skynet.condEvent.condEvent,
        name: `${x.skynet.condEvent.nameZh}` || `${x.skynet.condEvent.name}`,
      }))
      state.activeid = ''
      state.entrys = []
      state.details = []
      state.entrys.push(...list)
      state.details.push(...res)
    }

    const getEntity = async () => {
      let res
      if (props.version) {
        res = state.persistentLog[state.activeName]
      } else {
        res = (await getLastUpdatedEntities()) as any
      }

      let list = res.map((x: any) => ({
        id: x.skynet.entity.id,
        name: `${x.skynet.entity.nameZh}` || `${x.skynet.entity.entity}`,
      }))
      state.activeid = ''
      state.entrys = []
      state.details = []
      state.entrys.push(...list)
      state.details.push(...res)
    }

    const getEventapifield = async () => {
      let res
      if (props.version) {
        res = state.persistentLog[state.activeName]
      } else {
        res = (await getLastUpdatedEventapifields()) as any
      }

      let list = res.map((x: any) => ({
        id: x.skynet.id,
        name: `${x.skynet.field}`,
      }))
      state.activeid = ''
      state.entrys = []
      state.details = []
      state.entrys.push(...list)
      state.details.push(...res)
    }

    const getCustomdatasettables = async () => {
      let res
      if (props.version) {
        res = state.persistentLog[state.activeName]
      } else {
        res = (await getLastUpdatedCustomdatasettables()) as any
      }
      let list = res.map((x: any) => ({
        id: x.skynet.table.tableId,
        name: `${x.skynet.table.tableName}`,
      }))
      state.activeid = ''
      state.entrys = []
      state.details = []
      state.entrys.push(...list)
      state.details.push(...res)
    }

    const getCustomdatasetviews = async () => {
      let res
      if (props.version) {
        res = state.persistentLog[state.activeName]
      } else {
        res = (await getLastUpdatedCustomdatasetviews()) as any
      }

      let list = res.map((x: any) => ({
        id: x.skynet.view.viewId,
        name: `${x.skynet.view.desc}`,
      }))
      state.activeid = ''
      state.entrys = []
      state.details = []
      state.entrys.push(...list)
      state.details.push(...res)
    }

    const getEventbizfield = async () => {
      let res
      if (props.version) {
        res = state.persistentLog[state.activeName]
      } else {
        res = (await getLastUpdatedEventbizfields()) as any
      }
      let list = res.map((x: any) => ({
        id: x.skynet.id,
        name: `${x.skynet.field}`,
      }))
      state.activeid = ''
      state.entrys = []
      state.details = []
      state.entrys.push(...list)
      state.details.push(...res)
    }

    const getEntityCategories = async () => {
      let res
      if (props.version) {
        res = state.persistentLog[state.activeName]
      } else {
        res = (await getLastUpdatedEntityCategories()) as any
      }
      let list = res.map((x: any) => ({
        id: x.skynet.entity,
        name: `${x.skynet.entity}`,
      }))
      state.activeid = ''
      state.entrys = []
      state.details = []
      state.entrys.push(...list)
      state.details.push(...res)
    }

    const getEventdbfield = async () => {
      let res
      if (props.version) {
        res = state.persistentLog[state.activeName]
      } else {
        res = (await getLastUpdatedEventdbfields()) as any
      }
      let list = res.map((x: any) => ({
        id: x.skynet.id,
        name: `${x.skynet.field}`,
      }))
      state.activeid = ''
      state.entrys = []
      state.details = []
      state.entrys.push(...list)
      state.details.push(...res)
    }

    const getApibizfield = async () => {
      let res
      if (props.version) {
        res = state.persistentLog[state.activeName]
      } else {
        res = (await getLastUpdatedApibizfields()) as any
      }
      let list = res.map((x: any) => ({
        id: x.skynet.id,
        name: `${x.skynet.apiFieldName}`,
      }))
      state.activeid = ''
      state.entrys = []
      state.details = []
      state.entrys.push(...list)
      state.details.push(...res)
    }

    const getEnum = async () => {
      let res
      if (props.version) {
        res = state.persistentLog[state.activeName]
      } else {
        res = (await getLastUpdatedEnums()) as any
      }
      let list = res.map((x: any) => ({
        id: x.skynet.enumm.id,
        name: `${x.skynet.enumm.name}`,
      }))
      state.activeid = ''
      state.entrys = []
      state.details = []
      state.entrys.push(...list)
      state.details.push(...res)
    }

    const getEventcategory = async () => {
      let res
      if (props.version) {
        res = state.persistentLog[state.activeName]
      } else {
        res = (await getLastUpdatedEventcategories()) as any
      }
      let list = res.map((x: any) => ({
        id: x.skynet.id,
        name: `${x.skynet.nameZh}`,
      }))
      state.activeid = ''
      state.entrys = []
      state.details = []
      state.entrys.push(...list)
      state.details.push(...res)
    }

    const getBaseEventDts = async () => {
      let res
      if (props.version) {
        res = state.persistentLog[state.activeName]
      } else {
        res = (await getLastUpdatedBaseEventDts()) as any
      }
      let list = res.map((x: any) => ({
        id: x.skynet.id,
        name: `${x.skynet.id}`,
      }))
      state.entrys.push(...list)
      state.details.push(...res)
    }

    const getEventMeasures = async () => {
      let res
      if (props.version) {
        res = state.persistentLog[state.activeName]
      } else {
        res = (await getLastUpdatedEventMeasures()) as any
      }
      let list = res.map((x: any) => ({
        id: x.skynet.eventID,
        name: `${x.skynet.eventName}`,
      }))
      state.entrys.push(...list)
      state.details.push(...res)
    }

    const comparelog = () => {
      let log
      let logs = state.details
      if (logs == null) {
        state.logKey++
        return
      }
      switch (state.activeName) {
        case 'condEvent':
          log = logs.find((x: any) => x.skynet?.condEvent?.condEvent == state.activeid)
          break
        case 'entity':
          log = logs.find((x: any) => x.skynet?.entity?.id == state.activeid)
          break
        case 'eventapifield':
        case 'apibizfield':
        case 'eventbizfield':
        case 'eventdbfield':
        case 'eventCategory':
        case 'baseeventdt':
          log = logs.find((x: any) => x.skynet?.id == state.activeid)
          break
        case 'eventMeasures':
          log = logs.find((x: any) => x.skynet?.eventID == state.activeid)
          break
        case 'customdatasettable':
          log = logs.find((x: any) => x.skynet?.table?.tableId == state.activeid)
          break
        case 'customdatasetview':
          log = logs.find((x: any) => x.skynet?.view?.viewId == state.activeid)
          break
        case 'enum':
          log = logs.find((x: any) => x.skynet?.enumm?.id == state.activeid)
          break
        case 'entitycategory':
          log = logs.find((x: any) => x.skynet?.entity == state.activeid)
          break
        case 'entityCommonMeasure':
          log = logs.find((x: any) => x.skynet?.entityId == state.activeid)
          break
        case 'eventCommonMeasure':
          log = logs.find((x: any) => x.skynet?.id == state.activeid)
          break
        case 'eventCustomMeasure':
          log = logs.find((x: any) => x.skynet?.condEvent == state.activeid)
          break
        case 'eventFixedMeasure':
          log = logs.find((x: any) => x.skynet?.condEvent == state.activeid)
          break
      }
      state.logKey++
      if (!log) {
        return
      }
      let skynetLog = log.skynet
      let biLog = log.bi
      let logStr = skynetLog && JSON.stringify(skynetLog, null, 2)
      let prevLogStr = biLog && JSON.stringify(biLog, null, 2)
      if (!logStr && !prevLogStr) {
        let timer = setInterval(function () {
          let element = document.getElementById('compareLog' + state.activeName)
          if (element) {
            element.textContent = '暂无数据'
            clearInterval(timer)
          }
        }, 100)
        return
      }
      const diff = Diff.diffLines(logStr || '', prevLogStr || '')
      var fragment = document.createDocumentFragment()
      for (var i = 0; i < diff.length; i++) {
        if (diff[i].added && diff[i + 1] && diff[i + 1].removed) {
          var swap = diff[i]
          diff[i] = diff[i + 1]
          diff[i + 1] = swap
        }
        let value = ''
        if (diff[i].value) {
          value = diff[i].value
            .split(',')
            .filter((x: any) => {
              if (x.trim().endsWith('null')) return false
              return x.trim() != 'null'
            })
            .join(',')
        }
        var node
        if (diff[i].removed) {
          node = document.createElement('del')
          node.appendChild(document.createTextNode(value))
        } else if (diff[i].added) {
          node = document.createElement('ins')
          node.appendChild(document.createTextNode(value))
        } else {
          node = document.createTextNode(diff[i].value)
        }
        fragment.appendChild(node)
      }
      let timer = setInterval(function () {
        let element = document.getElementById('compareLog' + state.activeName)
        if (element) {
          element.textContent = ''
          element.appendChild(fragment)
          clearInterval(timer)
        }
      }, 100)
    }

    const checkentry = (item: any) => {
      state.activeid = item.id
      comparelog()
    }

    const getUpdateBadges = async () => {
      let tabs: any
      if (source == 'bi') {
        tabs = [
          { code: 'condEvent', name: '事件管理', count: 0 },
          { code: 'entity', name: '实体管理', count: 0 },
          { code: 'eventCategory', name: '事件分类管理', count: 0 },
          { code: 'entitycategory', name: '实体属性分类管理', count: 0 },
          { code: 'enum', name: '枚举管理', count: 0 },
          { code: 'apibizfield', name: 'API事件属性管理', count: 0 },
          { code: 'eventdbfield', name: 'DB事件字段管理', count: 0 },
          { code: 'eventbizfield', name: 'BI事件字段管理', count: 0 },
          { code: 'eventapifield', name: 'API事件字段管理', count: 0 },
          { code: 'customdatasettable', name: '自定义数据集业务表', count: 0 },
          { code: 'customdatasetview', name: '自定义数据集', count: 0 },
          { code: 'baseeventdt', name: '时间分区', count: 0 },
          { code: 'eventMeasures', name: '事件指标管理', count: 0 },
          { code: 'entityCommonMeasure', name: '通用实体指标', count: 0 },
          { code: 'eventCommonMeasure', name: '通用事件指标', count: 0 },
          { code: 'eventCustomMeasure', name: '自定义事件指标', count: 0 },
          { code: 'eventFixedMeasure', name: '事件固定指标', count: 0 },
        ]
      } else if (source == 'ob') {
        tabs = [
          { code: 'condEvent', name: '事件管理', count: 0 },
          { code: 'entity', name: '实体管理', count: 0 },
          { code: 'eventCategory', name: '事件分类管理', count: 0 },
          { code: 'entitycategory', name: '实体属性分类管理', count: 0 },
          { code: 'enum', name: '枚举管理', count: 0 },
          { code: 'eventdbfield', name: 'DB事件字段管理', count: 0 },
          { code: 'eventbizfield', name: 'OB事件字段管理', count: 0 },
          { code: 'entityCommonMeasure', name: '通用实体指标', count: 0 },
          { code: 'eventCommonMeasure', name: '通用事件指标', count: 0 },
          { code: 'eventCustomMeasure', name: '自定义事件指标', count: 0 },
          { code: 'eventFixedMeasure', name: '事件固定指标', count: 0 },
        ]
      } else {
        tabs = [
          { code: 'condEvent', name: '事件管理', count: 0 },
          { code: 'entity', name: '实体管理', count: 0 },
          { code: 'eventCategory', name: '事件分类管理', count: 0 },
          { code: 'enum', name: '枚举管理', count: 0 },
          { code: 'apibizfield', name: 'API事件属性管理', count: 0 },
          { code: 'eventdbfield', name: 'DB事件字段管理', count: 0 },
          { code: 'eventbizfield', name: 'BI事件字段管理', count: 0 },
          { code: 'eventapifield', name: 'API事件字段管理', count: 0 },
        ]
      }
      let codes = tabs.map((x: any) => x.code)
      if (props.version) {
        let res = (await getPersistentUpdateLog(props.version)) as string
        if (!res || res.length == 0) {
          state.persistentLog = []
          state.tabs.forEach((tab: any) => {
            state.persistentLog[tab.code] = []
          })
        } else {
          let dict = JSON.parse(res)
          Object.keys(dict)
            .filter((x: any) => codes.includes(x))
            .forEach((key) => {
              dict[key] = JSON.parse(dict[key])
              if (tabs.some((x: any) => x.code == key)) {
                tabs.find((x: any) => x.code == key).count = dict[key].length
                if (dict[key].length) state.badge[key] = dict[key].length
              }
            })
          state.persistentLog = dict
        }
      } else {
        let res = (await getBadges()) as any
        let count = 0
        res
          .filter((x: any) => codes.includes(x.category))
          .forEach((element: any) => {
            let category = element.category as any
            tabs.find((x: any) => x.code == category).count = element?.count
            if (element?.count) {
              state.badge[category] = element?.count
              count += element?.count
            }
          })
        state.count = count
      }
      tabs.sort((a: any, b: any) => b.count - a.count)
      state.tabs.push(...tabs)
    }

    let description = ref('')
    let descIsEmpty = ref(false)

    const submit = async () => {
      if (!description.value || description.value.trim().length == 0) {
        descIsEmpty.value = true
        return
      } else {
        descIsEmpty.value = false
      }
      ElMessageBox.confirm('确认发布该版本？', { roundButton: true })
        .then(async () => {
          loading.value = true
          loadingText.value = '版本正在发布中，请稍后~'
          await create({ description: description.value })
          loading.value = false
          loadingText.value = ''
          context.emit('reload')
          handleClose()
          ElMessage.success('发布成功')
        })
        .catch(() => {
          loading.value = false
          loadingText.value = ''
        })
    }
    onMounted(async () => {
      const loadingInstance = ElLoading.service({
        fullscreen: true,
        background: 'rgba(0, 0, 0, 0.8)',
      })
      await getUpdateBadges()
      state.activeName = state.tabs[0].code
      if (state.tabs[0].count == 0) {
        ElMessage.info('暂无更新')
        loadingInstance.close()
        context.emit('close')
      }
      await handleClick()
      loadingInstance.close()
    })

    return {
      loading,
      loadingText,
      source,
      submit,
      description,
      descIsEmpty,
      ...toRefs(state),
      handleClick,
      handleClose,
      checkentry,
      getUpdateBadges,
    }
  },
})
</script>
<style lang="scss">
del {
  background: #67c23a75;
  color: #333;
  text-decoration: none;
}

ins {
  text-decoration: none;
  color: #b30000;
  background: #fadad7;
}
.container {
  .el-tabs__nav {
    padding-top: 12px;
  }
  .version_desc {
    margin: 20px 0;
    .desc_label {
      color: #244159;
      display: block;
      margin: 8px 0;
    }
  }
  .desc_error {
    color: #f56c6c;
    font-size: 12px;
    line-height: 1;
    padding-top: 5px;
    display: none;
  }
}

.detail .el-dialog__body {
  padding-top: 0;
}
</style>
<style lang="scss" scoped>
.log {
  border: 1px solid #dbd7d7;
  padding: 15px;
  background: #f5f5f5;
  max-height: 400px;
  overflow-y: scroll;
  overflow-x: scroll;
  margin-left: 20px;
  width: 100%;
}
.entry {
  width: 300px;
  border: 1px solid #e6e6e6;
  flex-shrink: 0;
  max-height: 400px;
  overflow-y: auto;
  ul {
    width: 100%;
    li {
      line-height: 30px;
      border-bottom: 1px solid #e6e6e6;
      cursor: pointer;
      width: 100%;
      padding-left: 10px;
      &.active {
        background: #5f99ff;
        color: #fff;
      }
    }
  }
}
.btn {
  margin-top: 20px;
  text-align: right;
}
</style>
