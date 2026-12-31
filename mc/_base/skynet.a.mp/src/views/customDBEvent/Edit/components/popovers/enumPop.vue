<template>
  <div class="enumset">
    <div>
      <el-popover placement="left-start" :width="350" trigger="click" @after-leave="hide">
        <div class="db_pop">
          <div class="search_enum">
            <el-input v-model.trim="input" clearable placeholder="请输入关键字"></el-input>
            <div class="addbox">
              <el-icon class="color_333">
                <Plus @click="addEnum" />
              </el-icon>
              <el-icon class="color_333">
                <RefreshRight @click="getList" />
              </el-icon>
            </div>
          </div>
          <div class="list">
            <ul>
              <li v-for="(item, index) in list" :key="index">
                <div @click="onSelected(item)">
                  {{ item.id }}.{{ item.code }}<span>({{ item.name }})</span>
                </div>
              </li>
            </ul>
          </div>
        </div>
        <template #reference>
          <div class="add" @click="open">配置枚举</div>
        </template>
      </el-popover>
    </div>
  </div>
</template>
<script lang="ts">
import { defineComponent, reactive, ref, watch, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { getEnums } from '@/api/eventfield'
interface Enum {
  id: number
  code: string
  name: string
  disabled?: boolean
}
export default defineComponent({
  name: 'EnumPop',
  components: {},
  setup(props, context) {
    let router = useRouter()
    let route = useRoute()
    let input = ref('')
    let source = route.params.source || 'bi'
    let list: Enum[] = reactive([])
    let backup: Enum[] = reactive([])
    let getList = async () => {
      let res = (await getEnums('')) as Enum[]
      list.splice(0)
      backup.splice(0)
      res.forEach((element) => {
        list.push({ id: element.id, code: element.code, name: element.name })
      })
      backup.push(...list)
    }

    let addEnum = () => {
      let { href } = router.resolve({
        path: `/${source}/Enumeration`,
        query: {},
      })
      window.open(href, '_blank')
    }

    let open = () => {
      getList()
    }

    let hide = () => {
      list.splice(0)
      backup.splice(0)
    }

    let onSelected = async (item: Enum) => {
      context.emit('onSelected', item.code)
    }

    watch(input, (input, previnput) => {
      list.splice(0)
      if (!input) {
        list.push(...backup)
      } else {
        list.push(...backup.filter((x) => x.code.includes(input) || x.name.includes(input)))
      }
    })

    onMounted(() => {})

    return { source, input, list, hide, onSelected, open, addEnum, getList }
  },
})
</script>
<style scoped lang="scss">
.add {
  cursor: pointer;
  text-align: center;
  color: white;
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
    height: 300px;
    overflow-y: scroll;
    color: #244159;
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
