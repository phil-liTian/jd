<template>
  <div class="left-cards" v-if="dragList && dragList.length">
    <el-collapse v-model="collapseNames">
      <div class="carditem" v-for="(carditem, cardidx) in dragList" :key="carditem.id">
        <el-collapse-item class="title-collapse" :title="`${carditem.chartSetting.nameCN}`" :name="cardidx">
          <VueDraggable
            v-model="carditem.columns"
            :group="'people' + cardidx"
            :sort="false"
            @start="(elitem) => dragStart(elitem, cardidx)"
            @end="dragEnd"
            item-key="id"
          >
            <div class="fielditem" v-for="item in carditem.columns" :key="item.fullAlias">
              <i class="iconfont" :class="dataTypeIconDicts[item.dataType] || 'iconAa'" />
              <span>
                {{ item.title }}
              </span>
            </div>
          </VueDraggable>
        </el-collapse-item>
      </div>
    </el-collapse>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { VueDraggable } from 'vue-draggable-plus'
import datajs from '@/jsondatas/staticdata'
import storeSheet from '@/stores/sheet'
const sheetStore = storeSheet()
const dataTypeIconDicts = datajs.dataTypeIconDicts

const props = defineProps<{
  cardList?: any
}>()

// 刷新如果有卡片id 则需要请求卡片数据 并存入 store
const collapseNames = ref([])
const dragList: any = ref([])
dragList.value = props.cardList
const init = () => {
  dragList.value.forEach((x, idx) => {
    collapseNames.value.push(idx)
  })
}
const drag = ref(false)
const dragStart = (item: any, cardidx: number) => {
  let dragitem = dragList.value[cardidx].columns[item.oldIndex]
  dragitem.eventName = dragList.value[cardidx].chartSetting.nameCN
  sheetStore.setDragItem(dragitem)
}
const dragEnd = () => {
  setTimeout(() => {
    sheetStore.setDragItem('')
  }, 500)
}

onMounted(() => {
  init()
})
</script>

<style lang="scss" scoped>
.left-cards {
  padding: 15px 0;
  max-height: 100%;
  overflow-y: auto;
  h2 {
    padding: 0 15px;
  }
  h3 {
    font-weight: normal;
    line-height: 30px;
  }
  .fielditem {
    line-height: 20px;
    padding: 3px 0;
    cursor: pointer;
    i {
      font-weight: normal;
      font-size: 12px;
      margin-right: 3px;
      color: #44a0ff;
      &.iconAa {
        color: #44a0ff;
      }
      &.iconshijianzhongbiao {
        color: #44a0ff;
      }
      &.iconhashjinghao {
        color: #fa6400;
      }
    }
  }
  .carditem {
    padding: 8px 15px;
    &:last-of-type {
      border-bottom: 0;
    }
  }
}
:deep(.el-collapse) {
  border: 0;
  .el-collapse-item {
    .el-collapse-item__header {
      display: block;
      width: 100%;
      height: auto;
      line-height: 20px;
      border: 0;
      margin-bottom: 5px;
      font-weight: bold;
      text-align: left;
      // overflow: hidden;
      // text-overflow: ellipsis;
      // white-space: nowrap;
      position: relative;
      i {
        position: absolute;
        right: -10px;
        top: 2px;
      }
      font-size: 14px;
    }
    .el-collapse-item__wrap {
      border: 0;
    }
    .el-collapse-item__content {
      padding-bottom: 0;
    }
  }
}
</style>
