<template>
  <div class="pageitem">
    <div class="pagebox">
      <div class="page-top-v2 dis_flex">
        <h2>业务表管理</h2>
      </div>
      <div class="page-main">
        <div class="page-search dis_flex"></div>
        <div class="page-content">
          <div class="table-l">
            <leftitem :key="leftkey" v-if="leftdata && leftkey > 0" :item="leftdata" @checktable="checktable" @additem="additem" />
          </div>
          <div class="table-r">
            <rightitem :key="rightkey" v-if="checkTableInfo && checkTableInfo.tableId" :checkTableInfo="checkTableInfo" @changebusiness="changebusiness" />
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script lang="ts">
import { defineComponent, ref, reactive, onMounted } from 'vue'
import { ElLoading } from 'element-plus'
import leftitem from './components/leftitem.vue'
import rightitem from './components/rightitem.vue'
import { getDatasetInstances } from '@/api/dataGather'

export default defineComponent({
  name: 'tablemanage',
  props: [],
  components: { leftitem, rightitem },
  setup(props, context) {
    let leftdata: any = ref([])
    let leftkey = ref(0)
    let rightkey = ref(0)
    const getInstance = async () => {
      const loadingInstance = ElLoading.service({ fullscreen: true, background: 'rgba(0, 0, 0, 0.8)' })
      let instanceRes: any = await getDatasetInstances()
      instanceRes = instanceRes.map((x: any, i: number) => {
        if (!x.value) {
          x.value = -(i + 1)
        }
        if (x.children) {
          x.children = x.children.map((c: any, ci: number) => {
            if (!c.value) {
              c.value = -((i + 1) * 1000 + ci)
            }
            return c
          })
        }
        return x
      })
      leftdata.value = instanceRes
      loadingInstance.close()
      leftkey.value++
    }
    getInstance()

    let checkTableInfo: any = reactive({})
    const checktable = (item: any) => {
      Object.assign(checkTableInfo, item)
      rightkey.value++
    }

    const changebusiness = () => {
      getInstance()
    }
    const additem = () => {
      getInstance()
    }

    return {
      leftdata,
      leftkey,
      checktable,
      checkTableInfo,
      changebusiness,
      additem,
    }
  },
})
</script>

<style lang="scss" scoped>
.pageitem {
  .pagebox {
    background: #fff;
    border: 1px solid rgba(232, 236, 246, 1);
    border-radius: 10px;
    padding-bottom: 10px;
    height: 100%;
  }
  .page-main {
    height: calc(100% - 33px);
    padding: 15px;
    .page-search {
      margin-bottom: 5px;
    }
    .page-content {
      height: calc(100% - 55px);
      display: flex;
      .table-l {
        width: 280px;
        border: 1px solid #ebeef5;
        .item {
          cursor: move;
          &:hover {
            background: #d1d1d1;
          }
        }
      }
      .table-r {
        width: calc(100% - 280px);
        height: 100%;
        margin-left: 10px;
        overflow-y: auto;
      }
    }
  }
}
</style>
