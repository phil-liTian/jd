<template>
  <div class="enumset">
    <div>
      <el-popover placement="left-start" @after-leave="hide" :width="350" trigger="click">
        <div class="db_pop">
          <div class="search_item">
            <el-input v-model.trim="input" clearable placeholder="请输入关键字"></el-input>
            <div class="addbox">
              <el-icon class="color_333" @click="redirect">
                <Plus />
              </el-icon>
              <el-icon class="color_333" @click="getList">
                <RefreshRight />
              </el-icon>
            </div>
          </div>
          <div class="list">
            <ul>
              <li v-for="(item, index) in list" :key="index">
                <div :class="{ is_disabled: item.disabled || !baseField }" class="field_name" @click="onSelected(item)">
                  <DataTypeIcon :type="item.type"></DataTypeIcon>{{ item.id }}.<span v-if="item.nameZh">{{ item.field }} ({{ item.nameZh }})</span>
                  <span v-else>{{ item.field }}</span>
                </div>
                <div class="editbox">
                  <el-icon class="color_333">
                    <Edit @click.stop="edit(item)" />
                  </el-icon>
                  <el-icon class="color_333">
                    <Close @click.stop="delfield(item)" />
                  </el-icon>
                </div>
              </li>
            </ul>
          </div>
        </div>
        <template #reference>
          <div class="add" @click="open">+</div>
        </template>
      </el-popover>
      <ApiEventField
        v-if="drawer.name == 'ApiEventField'"
        :validadteDesc="validadteFieldDesc"
        :field="drawer.param"
        @batchRefreshRowWhenapifieldChange="batchRefreshRowWhenapifieldChange"></ApiEventField>
    </div>
  </div>
</template>
<script lang="ts">
import { defineComponent, reactive, ref, watch, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessageBox, ElMessage } from 'element-plus'
import { insertApidbfield, getApibizfields, deleteApibizfield } from '@/api/eventfield'
import { Apibizfield } from '../class'
import DataTypeIcon from './../dataTypeIcon.vue'
import ApiEventField from '../Drawers/apiEventField.vue'
export default defineComponent({
  name: 'ApiEventFieldPop',
  components: { DataTypeIcon, ApiEventField },
  props: {
    apiEvent: {
      type: Number,
      required: true,
    },
    baseEvent: {
      type: Number,
      required: true,
    },
    baseField: {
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
    let router = useRouter()
    let source = route.params.source || 'bi'
    let input = ref('')
    let list: Apibizfield[] = reactive([])
    let backup: Apibizfield[] = reactive([])
    let drawer = reactive({ name: '', param: null }) as any
    let getList = async () => {
      let res = (await getApibizfields(props.apiEvent, props.baseEvent)) as Apibizfield[]
      list.splice(0)
      backup.splice(0)
      list.push(...res)
      backup.push(...res)
    }

    let redirect = () => {
      router.push({ path: `/${source}/Event/batchAddAPI/` + route.params.eventID + '/' + props.apiEvent })
    }

    let open = async () => {
      if (!props.baseField) {
        ElMessage.info('请先给DB事件表达式设置API映射字段')
      }
      drawer.name = ''
      drawer.param = null
      await getList()
    }

    let onSelected = async (item: Apibizfield) => {
      if (item.disabled) return
      let param = {
        apiEvent: props.apiEvent,
        baseEvent: props.baseEvent,
        baseField: props.baseField,
        apiField: item.id,
      }
      await insertApidbfield(param)
      context.emit('refreshRow', props.condField)
    }

    let hide = () => {
      list.splice(0)
      backup.splice(0)
    }

    let batchRefreshRowWhenapifieldChange = (eventapifieldId: number) => {
      context.emit('batchRefreshRowWhenapifieldChange', eventapifieldId)
    }

    watch(input, (input, previnput) => {
      list.splice(0)
      if (!input) {
        list.push(...backup)
      } else {
        list.push(...backup.filter((x) => x.id.toString().includes(input) || x.field.includes(input)))
      }
    })

    let edit = (item: Apibizfield) => {
      drawer.name = 'ApiEventField'
      drawer.param = item
    }

    let delfield = (item: Apibizfield) => {
      ElMessageBox.confirm('确认要删除吗？', { roundButton: true })
        .then(async () => {
          await deleteApibizfield(item.id)
          getList()
          context.emit('batchRefreshRowWhenapifieldChange', item.apiField)
        })
        .catch(() => {})
    }

    let validadteFieldDesc = (fieldId: any, nameZh: string) => {
      return !list.some((x) => x.id != fieldId && x.nameZh == nameZh)
    }

    onMounted(() => {})

    return {
      input,
      list,
      drawer,
      batchRefreshRowWhenapifieldChange,
      hide,
      edit,
      delfield,
      onSelected,
      open,
      redirect,
      getList,
      validadteFieldDesc,
    }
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
    height: 200px;
    overflow-y: scroll;
    color: #244159;
    .is_disabled {
      color: #c0c4cc;
      cursor: not-allowed;
    }
    li {
      margin-top: 5px;
      display: flex;
      line-height: 30px;
      border-radius: 3px;
      cursor: pointer;
      justify-content: space-between;
      align-items: center;
      &:hover {
        background-color: #ebeef5;
        .editbox {
          display: inline-flex;
        }
      }
      .field_name {
        width: 100%;
      }
      .editbox {
        display: none;
        i {
          margin-left: 5px;
          &:hover {
            color: #5f99ff;
          }
        }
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
