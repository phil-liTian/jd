<template>
  <div>
    <el-popover placement="left-start" :width="350" trigger="click" @before-enter="open" @after-leave="hide">
      <div class="db_pop" v-if="popvisible">
        <div class="search_item">
          <el-input v-model.trim="keywords" clearable placeholder="请输入关键字" @input="input" />
          <!-- <div class="addbox">
            <el-icon class="color_333"><Plus @click="redirect()" /></el-icon>
            <el-icon class="color_333"><RefreshRight @click="getList()" /></el-icon>
          </div> -->
        </div>
        <div class="list">
          <ul>
            <li v-for="(item, index) in showlist" :key="index">
              <div :class="{ is_disabled: item.disabled }" class="field_name" @click="onSelected(item)">
                <DataTypeIcon :type="item.type" />{{ item.id }}.{{ item.field }}
              </div>
            </li>
          </ul>
        </div>
      </div>
      <template #reference>
        <div class="add">+</div>
      </template>
    </el-popover>
  </div>
</template>
<script lang="ts" setup>
import { ref, reactive, onMounted } from 'vue'
import DataTypeIcon from '@/views/Event/dataTypeIcon.vue'
import { getEtlEventdbfields } from '@/api/etl'

const emit = defineEmits(['selectedBaseField'])
let popvisible = ref(false)
let keywords = ref('')
let list = ref([])
let showlist = ref([])
const getList = async () => {
  const res = await getEtlEventdbfields()
  list.value = res
  filterlist()
}
const input = () => {
  filterlist()
}
const filterlist = () => {
  const copylist = _.cloneDeep(list.value)
  if (keywords.value) {
    showlist.value = copylist.filter((x) => {
      return x.field.includes(keywords.value)
    })
  } else {
    showlist.value = copylist
  }
}

const onSelected = (item: any) => {
  emit('selectedBaseField', item.field)
}

const open = () => {
  popvisible.value = true
  getList()
}
const hide = () => {
  popvisible.value = false
}
</script>

<style lang="scss" scoped>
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
      display: flex;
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
