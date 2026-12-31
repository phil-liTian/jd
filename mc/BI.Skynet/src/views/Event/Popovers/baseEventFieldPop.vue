<template>
  <div>
    <el-popover placement="left-start" :width="350" v-if="visible" trigger="click" @before-enter="open" @after-leave="hide">
      <div class="db_pop">
        <el-tabs v-if="activeName" v-model="activeName" @tab-change="handleClick">
          <el-tab-pane label="添加基础事件字段_DB" name="first"></el-tab-pane>
          <el-tab-pane label="添加表达式" name="second"></el-tab-pane>
        </el-tabs>
        <div class="db_pop" v-if="activeName == 'first'">
          <div class="search_item">
            <el-input v-model.trim="input" clearable placeholder="请输入关键字"></el-input>
            <div class="addbox">
              <el-icon class="color_333">
                <Plus @click="redirect()" />
              </el-icon>
              <el-icon class="color_333">
                <RefreshRight @click="getList()" />
              </el-icon>
            </div>
          </div>
          <div class="list">
            <ul>
              <li v-for="(item, index) in list" :key="index">
                <div :class="{ is_disabled: item.disabled }" class="field_name" @click="onSelected(item)">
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
      </div>
      <template #reference>
        <div class="add">+</div>
      </template>
    </el-popover>
    <EventdbField
      @batchRefreshRowWhendbfieldChange="batchRefreshRowWhendbfieldChange"
      :field="drawer.param"
      v-if="drawer.name == 'EventdbField'"></EventdbField>
    <BizdbExpressionField
      v-if="drawer.name == 'BizdbExpressionField'"
      :baseEvent="baseEvent"
      :condField="condField"
      :condEvent="condEvent"
      :edit="false"
      @refreshRow="refreshRow"></BizdbExpressionField>
  </div>
</template>
<script lang="ts">
import { ElMessageBox } from 'element-plus'
import { defineComponent, reactive, ref, watch, onMounted } from 'vue'
import BizdbExpressionField from '../Drawers/BizdbExpressionField.vue'
import EventdbField from '../Drawers/eventdbField.vue'
import DataTypeIcon from './../dataTypeIcon.vue'
import { EventdbField as SelectItem } from '../class'
import { getEventdbfields, insertBizdbfield, deleteEventdbfield } from '@/api/eventfield'
export default defineComponent({
  name: 'BaseEventFieldPop',
  components: { BizdbExpressionField, EventdbField, DataTypeIcon },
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
    let input = ref('')
    let visible = ref(true)
    let activeName = ref('')
    let list: SelectItem[] = reactive([])
    let backup: SelectItem[] = reactive([])
    let drawer = reactive({ name: '', param: null }) as any
    let handleClick = () => {
      if (activeName.value == 'second') {
        visible.value = false
        setTimeout(() => {
          drawer.name = 'BizdbExpressionField'
          visible.value = true
        }, 200)
      }
    }

    let redirect = () => {}

    let getList = async () => {
      let res = (await getEventdbfields(props.baseEvent, props.condEvent)) as SelectItem[]
      list.splice(0)
      backup.splice(0)
      list.push(...res)
      backup.push(...res)
    }

    let hide = () => {
      activeName.value = 'first'
      input.value = ''
      list.splice(0)
      backup.splice(0)
    }

    let open = () => {
      drawer.name = ''
      drawer.param = null
      activeName.value = 'first'
      getList()
    }

    let edit = (item: SelectItem) => {
      drawer.name = 'EventdbField'
      drawer.param = item
    }

    let delfield = (item: SelectItem) => {
      ElMessageBox.confirm('确认要删除吗？')
        .then(async () => {
          await deleteEventdbfield(item.id)
          await getList()
          context.emit('batchRefreshRowWhendbfieldChange', item.id)
        })
        .catch(() => {})
    }

    let onSelected = async (item: SelectItem) => {
      if (item.disabled) return
      let param = {
        baseEvent: props.baseEvent,
        condEvent: props.condEvent,
        condField: props.condField,
        baseField: item.id,
        dataType: item.type,
      }
      await insertBizdbfield(param)
      context.emit('refreshRow', props.condField)
    }

    let refreshRow = () => {
      context.emit('refreshRow', props.condField)
    }

    let batchRefreshRowWhendbfieldChange = (eventdbfieldId: number) => {
      context.emit('batchRefreshRowWhendbfieldChange', eventdbfieldId)
      drawer.name = ''
      drawer.param = null
    }

    watch(input, (input, previnput) => {
      list.splice(0)
      if (!input) {
        list.push(...backup)
      } else {
        list.push(...backup.filter((x) => x.id.toString().includes(input) || x.field.includes(input)))
      }
    })

    onMounted(() => {})
    return {
      input,
      list,
      activeName,
      drawer,
      visible,
      delfield,
      open,
      edit,
      getList,
      redirect,
      onSelected,
      handleClick,
      hide,
      refreshRow,
      batchRefreshRowWhendbfieldChange,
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
      width: 100%;
    }
    .addbox {
      display: none;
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
    height: 300px;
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
      .enum_name {
        margin-left: 10px;
      }
      .field_name {
        width: 100%;
      }
      &:hover {
        background-color: #ebeef5;
        .editbox {
          display: inline-flex;
        }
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
</style>
