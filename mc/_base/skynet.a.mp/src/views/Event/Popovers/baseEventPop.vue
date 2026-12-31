<template>
  <div class="select_pop">
    <el-popover placement="bottom" :width="350" trigger="click" @before-enter="open" @after-leave="hide">
      <div class="db_pop">
        <div class="search_item">
          <el-input v-model.trim="input" clearable placeholder="请输入关键字"></el-input>
          <div class="addbox">
            <el-icon class="color_333">
              <Plus @click="addEvent" />
            </el-icon>
            <el-icon class="color_333">
              <RefreshRight @click="getList" />
            </el-icon>
          </div>
        </div>
        <div class="list">
          <ul>
            <li v-for="(item, index) in list" :key="index">
              <div :class="{ is_disabled: item.disabled }" @click="onSelected(item)">
                {{ item.baseEvent }}.<span>{{ item.nameZh }}</span>
              </div>
            </li>
          </ul>
        </div>
      </div>
      <template #reference>
        <span v-if="$commJS._point('event_manage')" class="add">+DB</span>
        <span v-else></span>
      </template>
    </el-popover>
  </div>
  <BaseEventDrawer :condEvent="condEvent" @close="close" @bindingBaseeventCallback="bindingBaseeventCallback" v-if="drawer"></BaseEventDrawer>
</template>
<script lang="ts">
import { defineComponent, reactive, ref, watch, onMounted } from 'vue'
import BaseEventDrawer from '../Drawers/baseEvent.vue'
import { getBaseEvents, insertCondbaseevent } from '@/api/eventfield'
import { BaseEvent as SelectItem } from '../class'
export default defineComponent({
  name: 'BaseEventPop',
  components: { BaseEventDrawer },
  props: {
    condEvent: {
      type: [Number],
      required: true,
    },
  },
  setup(props, context) {
    let input = ref('')
    let drawer = ref(false)
    let visible = ref(false)
    let list: SelectItem[] = reactive([])
    let backup: SelectItem[] = reactive([])

    let getList = async () => {
      let res = (await getBaseEvents(props.condEvent)) as SelectItem[]
      if (props.condEvent != 1) {
        res = res.filter((x) => x.baseEvent != 1)
      }
      list.splice(0)
      backup.splice(0)
      list.push(...res)
      backup.push(...res)
    }

    let addEvent = () => {
      drawer.value = true
    }

    let open = () => {
      visible.value = true
      getList()
    }

    let close = () => {
      drawer.value = false
    }

    let bindingBaseeventCallback = async () => {
      context.emit('bindingBaseeventCallback')
      drawer.value = false
    }

    let hide = () => {
      list.splice(0)
      backup.splice(0)
    }

    let onSelected = async (item: SelectItem) => {
      if (item.disabled) return
      await insertCondbaseevent({ condEvent: props.condEvent, baseEvent: item.baseEvent })
      context.emit('bindingBaseeventCallback')
      visible.value = false
      drawer.value = false
    }

    watch(input, (input, previnput) => {
      list.splice(0)
      if (!input) {
        list.push(...backup)
      } else {
        list.push(...backup.filter((x) => x.baseEvent.toString().includes(input) || x.name.includes(input)))
      }
    })

    onMounted(() => {})

    return {
      visible,
      input,
      list,
      drawer,
      bindingBaseeventCallback,
      hide,
      close,
      onSelected,
      open,
      addEvent,
      getList,
    }
  },
})
</script>
<style scoped lang="scss">
.add {
  cursor: pointer;
  color: #5f99ff;
  font-weight: normal;
}
.db_pop {
  margin-left: 10px;
  .search_item {
    display: flex;
    justify-content: space-between;
    align-items: center;
    .el-input {
      width: 85%;
    }
    .addbox {
      i {
        margin-left: 8px;
        cursor: pointer;
        color: #5f99ff;
      }
    }
  }

  .list {
    margin-top: 10px;
    height: 300px;
    color: #244159;
    overflow-y: scroll;
    .is_disabled {
      color: #c0c4cc;
      cursor: not-allowed;
    }
    li {
      margin-top: 5px;
      display: flex;
      cursor: pointer;
      line-height: 30px;
      border-radius: 3px;
      justify-content: space-between;
      &:hover {
        background-color: #ebeef5;
      }
      div {
        width: 100%;
      }
    }
  }
}
.delete_enum {
  &:hover {
    i {
      display: inline-flex;
    }
  }
  i {
    display: none;
    margin-left: 4px;
    cursor: pointer;
  }
}
</style>
