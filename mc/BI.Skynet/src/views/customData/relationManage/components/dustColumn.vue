<template>
  <div class="column-box" :class="{ 'first-column': isfirst }">
    <div class="columns" v-for="(item, index) in list" :key="index">
      <div v-if="list.length > 1" class="left_line" :class="{ top_line: index === 0, bottom_line: index === list.length - 1 }"></div>
      <div class="dust-item" :class="{ 'last-item': item.children.length == 0 }">
        <div class="item">
          <dustbin
            :key="index"
            :accept="item.dust.accepts"
            :last-dropped-item="item.dust.lastDroppedItem"
            :last-dropped="item.dust"
            @drop="handleDrop(index, $event, item)"
            @deldustbin="deldustbin(index, item)"></dustbin>
          <div class="right_line" :class="{ first_right_line: isfirst }" v-if="item.children && item.children.length > 0"></div>
        </div>
        <div class="line" :class="{ else_line: index > 0 }" v-if="!isfirst && item.frontValues">
          <Combine
            :key="item.combinekey || item.value"
            :conditions="item"
            :checkedFields="checkedFields"
            @savecombine="(saveitem) => savecombine(saveitem, index)"
            @cancel="cancelcombine(item)" />
        </div>
      </div>
      <div v-if="item.children && item.children.length > 0">
        <dust-column :dustlist="item.children" :checkedFields="checkedFields" @droped="droped" @savecolumn="(saveitem) => savecolumn(saveitem, index)" />
      </div>
    </div>
  </div>
</template>

<script lang="ts">
import { defineComponent, ref, reactive, onMounted, getCurrentInstance, ComponentInternalInstance } from 'vue'
import _ from 'lodash'
import { useStore } from 'vuex'
import bus from '@/utils/mittbus'
import dustbin from './dustbin.vue'
import Combine from './combine/combine.vue'
import relationJS from '../relation'

export default defineComponent({
  name: 'dustcolumn',
  props: ['dustlist', 'isfirst', 'checkedFields'],
  components: { dustbin, Combine },
  setup(props, context) {
    const { appContext } = getCurrentInstance() as ComponentInternalInstance
    const store = useStore()

    let list: any = ref([])
    list.value = props.dustlist
    let checkedFields: any = ref({})
    checkedFields.value = props.checkedFields

    const handleDrop = (index: number, item: { label: string; value: number; type: string }, item2: any) => {
      const { label, value, type } = item
      // droppedBoxNames.value.push(name)
      // 如果dust没有id 说明是新增 直接更新
      // 如果dust有id 则新建一个 新增到 id 项的children里面

      let oldTables = store.state.allTablesName
      let newsequence = relationJS.getSequence(value)
      const newtable = {
        value,
        label,
        tableJoinSequence: newsequence,
      }
      bus.emit('onDropTable', newtable)
      console.log('ok')
      oldTables.push(newtable)
      store.commit('setAllTables', oldTables)

      if (item2.dust.value) {
        // const newitem = { accepts: [type], lastDroppedItem: name, id: item2.dust.newid }
        const newitem = {
          value: item2.dust.newid,
          type: item.type,
          dust: { accepts: [item.type], lastDroppedItem: label, value: item2.dust.newid },
          children: [],
        }

        list.value[index].children.push(newitem)
      } else {
        list.value[index].dust.value = item2.dust.newid
        list.value[index].dust.lastDroppedItem = label
      }
      // dustbins.value.push(newitem)
      // checksheet.value.push(item2)
      context.emit('droped', list.value)
    }
    const droped = () => {
      context.emit('droped', list.value)
    }

    const deldustbin = (idx: number, item: any) => {
      list.value.splice(idx, 1)
      appContext.config.globalProperties.$bus.emit('deldustbin', item.value)
    }
    const savecombine = (saveitem: any, idx: number) => {
      let newitem = _.cloneDeep(saveitem)
      newitem.children = list.value[idx].children
      list.value[idx] = newitem
      context.emit('savecolumn', list.value)
    }
    const savecolumn = (saveitem: any, idx: number) => {
      list.value[idx].children = saveitem
      context.emit('savecolumn', list.value)
    }
    const cancelcombine = (item: any) => {
      if (item.combinekey) {
        item.combinekey++
      } else {
        item.combinekey = 1
      }
    }

    return {
      list,
      checkedFields,
      droped,
      handleDrop,
      deldustbin,
      savecombine,
      savecolumn,
      cancelcombine,
    }
  },
})
</script>

<style lang="scss" scoped>
.first-column {
  margin: 40px 10px 40px 10px;
}
.column-box {
  position: relative;
}
.columns {
  line-height: 32px;
  display: flex;
  align-items: center;
  position: relative;
  .left_line {
    width: 1px;
    height: 100%;
    background: #e8ecf6;
    position: absolute;
    left: -165px;
    top: 16px;
    &.top_line {
      // height: calc(50% + 26px);
      // top: calc(50% - 10px);
      height: calc(50% + 21px);
      top: calc(50% - 5px);
    }
    &.bottom_line {
      height: calc(50% - 26px);
      bottom: calc(50% - 10px);
    }
  }

  .dust-item {
    width: 200px;
    margin-right: 200px;
    margin-bottom: 10px;
    position: relative;
    &.last-item {
      margin-right: 0;
    }
    .item {
      // margin-bottom: 10px;
      border: 1px solid #e8ecf6;
      position: relative;
      border-radius: 20px;
      .right_line {
        width: 34px;
        height: 1px;
        background: #e8ecf6;
        position: absolute;
        right: -36px;
        top: 15px;
        &.first_right_line {
          top: 14px;
        }
      }
    }
    .line {
      width: 165px;
      height: 1px;
      background: #e8ecf6;
      position: absolute;
      left: -165px;
      top: -16px;
      position: relative;
      &.else_line {
        width: 165px;
        left: -165px;
        .combine {
          left: 40px;
        }
      }
      .combine {
        width: 32px;
        height: 32px;
        position: absolute;
        top: -16px;
        left: 40px;
      }
    }
  }
}
</style>
