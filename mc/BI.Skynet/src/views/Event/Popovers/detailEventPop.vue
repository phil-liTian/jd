<template>
  <div class="enumset">
    <div>
      <el-popover
        placement="left-start"
        ref="popoverRef"
        :virtual-ref="buttonRef"
        virtual-triggering
        :width="350"
        @before-enter="open"
        @after-leave="hide"
        trigger="click">
        <div class="db_pop">
          <div class="search_enum">
            <el-input v-model.trim="input" clearable placeholder="请输入关键字"></el-input>
          </div>
          <div class="list">
            <ul>
              <li v-for="(item, index) in list" :key="index">
                <div :class="{ is_disabled: item.disabled }" @click="onSelected(item)">
                  {{ item.condEvent }}.<span>({{ item.name }})</span>
                </div>
              </li>
            </ul>
          </div>
        </div>
      </el-popover>
    </div>
    <div class="add" ref="buttonRef" v-click-outside="open">+</div>
  </div>
</template>
<script lang="ts">
import { defineComponent, reactive, ref, unref, watch, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { getCondEventDetails, insertBizdbfield } from '@/api/eventfield'
import { ClickOutside as vClickOutside } from 'element-plus'
export default defineComponent({
  name: 'DetailEventPop',
  components: {},
  props: {
    baseEvent: {
      type: Number,
      required: true,
    },
    condEvent: {
      type: Number,
      required: true,
    },
    condField: {
      type: Number,
      required: true,
    },
  },
  setup(props, context) {
    let route = useRoute()
    let input = ref('')
    const buttonRef = ref()
    const popoverRef = ref()
    let source = route.params.source || 'bi'
    let list = reactive([]) as any
    let backup = reactive([]) as any
    let getList = async () => {
      let res = (await getCondEventDetails(props.condEvent)) as any
      list.push(...res)
      backup.push(...res)
    }

    let open = async () => {
      await getList()
      unref(popoverRef).popperRef?.delayHide?.()
    }

    let hide = () => {
      input.value = ''
      list.splice(0)
      backup.splice(0)
    }

    let onSelected = async (item: any) => {
      if (item.disabled) return
      let param = {
        baseEvent: props.baseEvent,
        condEvent: props.condEvent,
        condField: props.condField,
        baseField: item.condEvent,
        dataType: 15,
      }
      await insertBizdbfield(param)
      context.emit('refreshRow', props.condField)
    }

    watch(input, (input, previnput) => {
      list.splice(0)
      if (!input) {
        list.push(...backup)
      } else {
        list.push(...backup.filter((x: any) => x.condEvent.toString().includes(input) || x.name.includes(input)))
      }
    })

    onMounted(() => {})

    return { source, input, list, buttonRef, popoverRef, hide, onSelected, open, getList }
  },
})
</script>
<style scoped lang="scss">
.add {
  cursor: pointer;
  color: #5f99ff;
  text-align: center !important;
}
.db_pop {
  margin-left: 10px;
  .search_enum {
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
        &:hover {
          color: #5f99ff;
        }
      }
    }
  }

  .list {
    margin-top: 10px;
    max-height: 300px;
    overflow-y: scroll;
    color: #244159;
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
      div {
        width: 100%;
      }
      justify-content: space-between;
      &:hover {
        background-color: #ebeef5;
        .editbox {
          display: inline-flex;
        }
      }
    }
  }
}
</style>
