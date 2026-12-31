<template>
  <div class="nav">
    <el-menu v-if="system != 'me'" class="el-menu-default" mode="horizontal" :ellipsis="false">
      <template v-for="(item, index) in headdata">
        <el-menu-item
          v-if="item.code !== 'analysis'"
          :index="index + 1 + ''"
          :class="{
            selected: itemKey == index,
          }"
          :key="index"
        >
          <a v-if="itemKey != index" :href="item.href">{{ item.title }}</a>
          <a v-if="itemKey == index">{{ item.title }}</a>
        </el-menu-item>
        <el-sub-menu
          :popper-class="'analysis-popper marginLeft' + item.children.length"
          v-if="item.code === 'analysis'"
          :index="index + 1 + ''"
          :class="{ selected: itemKey == index }"
          :key="index"
        >
          <template #title>
            <a>{{ item.title }}</a>
          </template>
          <headAnalysis :propdata="item" />
          <!-- <div class="el-submenu-list">
            <el-menu-item
              v-for="(c, cidx) in item.children"
              :key="cidx"
              :index="index + 1 + '-' + (cidx + 1)"
              :class="{
                selected: $route.meta.name == c.title,
                unanalysisitem: ['卡片管理', '明细查询', '异步数据'].includes(c.title),
              }"
            >
              <a :href="item.href">{{ c.title }}</a>
            </el-menu-item>
          </div> -->
        </el-sub-menu>
      </template>
    </el-menu>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import BI_config from '@/utils/config'
import headAnalysis from './headAnalysis.vue'
import storGlobal from '@/stores/global'
const globalStore = storGlobal()

const system = computed(() => globalStore.system)
const basicInfo = computed(() => globalStore.basicInfo)
const maintInfo = computed(() => globalStore.maintInfo)
const hrefFilter = (s) => {
  let idx = (s.includes('/v2') && s.indexOf('/v2')) || (s.includes('.com') && s.indexOf('.com/') + 4) || (s.includes('.cn') && s.indexOf('.cn/') + 3)
  return s.substring(idx)
}

const props = defineProps<{
  headdata: any
  menuKey: any
}>()
const emit = defineEmits(['getInfo'])
const headdataInfo = ref(props.headdata)

const itemKey = ref()
const basicdata = ref()

const init = () => {
  itemKey.value = props.menuKey
}

const projectlisturl = () => {
  let path = system.value == 'me' ? 'me' : 'list'
  return `${BI_config.SiteHost}${BI_config.dashboardProxy}/${path}`
}
const openLeft = () => {
  headdataInfo.value['closeLeft'] = !headdataInfo.value['closeLeft']
  emit('getInfo', headdataInfo.value)
}

onMounted(() => {
  basicdata.value = basicInfo.value
  init()
})
</script>

<style lang="scss" scoped>
.nav {
  flex: 1;
  height: 100%;
  margin-left: 1%;
  text-align: left;

  .el-menu-custom {
    vertical-align: top;
    > li {
      > .el-submenu__title {
        font-size: 16px;
      }
    }
  }
  ul {
    li {
      font-size: 16px;
    }
  }
}
</style>
<style lang="scss">
.el-submenu-popper {
  border: 0 !important;
  .el-menu--popup {
    min-width: 126px;
    width: 126px;
    box-shadow: 0 2px 32px 0 rgba(0, 0, 0, 0.08);
    border-radius: 4px;
    .el-submenu-list {
      padding: 10px 0;
      .el-menu-item {
        font-size: 16px;
        justify-content: center;
        padding: 0;
        &:hover {
          background: none;
          a {
            background: none;
            @include high_color1($theme-light);
          }
        }
        a {
          display: block;
          width: 100%;
          text-align: center;
          @include theme_color2($highcolor-cheng);
        }
      }
    }
  }
}
.nav {
  .el-menu {
    width: 100%;
    background: none;
    border: none;
    display: flex;
    // .el-menu-item {
    //   color: #303133;
    //   padding: 0 2%;
    //   a {
    //     padding: 0 15px;
    //     display: block;
    //     width: 100%;
    //     height: 100%;
    //   }
    // }
    .el-menu-item,
    .el-sub-menu {
      @include theme_color2($highcolor-cheng);
      padding: 0 2%;
      position: relative;
      a {
        padding: 0 15px;
        display: block;
        width: 100%;
        height: 100%;
        font-size: 16px;
        @include theme_color2($highcolor-cheng);
      }
      &.selected,
      &:hover {
        background: none;
        a {
          @include high_color1($highcolor-cheng);
        }
        &:after {
          display: block;
          content: '';
          width: 42px;
          height: 6px;
          border-radius: 3px;
          @include high_bg1($highcolor-cheng);
          position: absolute;
          bottom: 0;
          left: 50%;
          margin-left: -21px;
        }
      }
      &.is-active {
        border-bottom: 0;
      }
      .el-sub-menu__title {
        padding: 0 !important;
        border-bottom: none !important;
        &:hover {
          background: none;
        }
      }
      .el-icon {
        display: none;
      }
    }
    .el-sub-menu {
    }
  }
}
.el-popper.analysis-popper {
  width: auto;
  .el-menu--popup {
    min-width: auto;
  }
  &.marginLeft0 {
    margin-left: 0;
  }
  &.marginLeft1 {
    margin-left: -15px;
  }
  &.marginLeft2 {
    margin-left: -60px;
  }
  &.marginLeft3 {
    margin-left: -105px;
  }
  &.marginLeft4 {
    margin-left: -155px;
  }
  &.marginLeft5 {
    margin-left: -200px;
  }
}
</style>
