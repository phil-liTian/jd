<template>
  <div class="pageitem">
    <el-select v-model="selectvalue" @visible-change="visibleChange" @change="selectChange">
      <div v-if="visible">
        <div class="search dis_flex">
          <el-input v-model.trim="filterword" clearable size="default"></el-input>
          <el-icon @click.stop="selectevent('add')">
            <Plus />
          </el-icon>
          <el-icon @click.stop="selectevent('refresh')">
            <RefreshRight />
          </el-icon>
        </div>
        <template v-if="options.length === 0">
          <el-option disabled> 无匹配数据 </el-option>
        </template>
        <template v-else>
          <el-option v-for="(item, index) in options" :disabled="item.disabled" :key="item.field + key" :label="item.field" :value="item.field">
            <div class="namebox">
              <span>{{ index + 1 }}.{{ item.field }}</span>
              <span> ({{ item.nameZh }})</span>
            </div>
            <div class="editbox">
              <el-icon>
                <Edit @click.stop="selectevent('edit', item)" />
              </el-icon>
            </div>
          </el-option>
        </template>
      </div>
    </el-select>
  </div>
</template>

<script lang="ts">
import { defineComponent, ref, onMounted, computed } from 'vue'
export default defineComponent({
  name: 'condFieldSelect',
  props: ['fieldList', 'modelval'],
  setup(props, context) {
    let selectvalue = ref('') // 选择值
    let visible = ref(false)
    let filterword = ref('')
    let key = ref(1)
    selectvalue.value = props.modelval

    const selectChange = (code: string) => {
      filterword.value = ''
      context.emit('selectField', code)
    }
    const selectevent = (code: string, item: object) => {
      context.emit('selectevt', { code, item })
    }

    const visibleChange = () => {
      visible.value = true
    }
    const options = computed(() => {
      if (!filterword.value || filterword.value.length == 0) return [...props.fieldList]
      let list = props.fieldList.filter(
        (item: any) => item.id == filterword.value || item.field.includes(filterword.value) || item.nameZh.includes(filterword.value)
      )
      let options = [...list]
      key.value++
      return options
    })
    onMounted(() => {})
    return {
      selectvalue,
      filterword,
      options,
      visible,
      visibleChange,
      selectChange,
      selectevent,
    }
  },
})
</script>

<style scoped lang="scss">
.pageitem {
}
.el-select-dropdown {
  .search {
    padding: 0 15px;
    .el-inpit {
    }
    i {
      margin-left: 10px;
      cursor: pointer;
      &:hover {
        color: #409eff;
      }
    }
  }
  .el-select-dropdown__item {
    display: flex;
    padding: 0 15px 0 15px;
    &:hover {
      .editbox {
        display: block;
      }
    }
    .namebox {
      flex: 1;
    }
    .editbox {
      display: none;
      i {
        margin-left: 5px;
        &:hover {
          color: #409eff;
        }
      }
    }
  }
}
</style>
