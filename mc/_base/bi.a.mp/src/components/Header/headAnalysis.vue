<template>
  <div class="analysis-menu">
    <div class="menu-list" v-for="(list, listidx) in analysisList" :key="listidx">
      <h3>{{ list.title }}</h3>
      <div class="list">
        <div class="list-item" v-for="(item, itemidx) in list.children" :key="itemidx">
          <a :href="item.href">{{ item.title }}</a>
        </div>
        <div class="more-children" v-if="list.moreChildren">
          <div class="more-btn" @click="popVisible = !popVisible">
            <span v-text="popVisible ? '收起' : '更多'"></span>
            <el-icon>
              <arrow-down v-if="!popVisible" />
              <arrow-up v-if="popVisible" />
            </el-icon>
          </div>
          <el-collapse-transition>
            <div class="more-list" v-if="popVisible">
              <div class="list-item" v-for="(item, itemidx) in list.moreChildren" :key="itemidx">
                <a :href="item.href">{{ item.title }}</a>
              </div>
            </div>
          </el-collapse-transition>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted, computed, watch } from 'vue'
import _ from 'lodash'

const props = defineProps<{
  propdata: any
}>()

const analysisList = ref([])
const popVisible = ref(false)

const init = () => {
  analysisList.value = props.propdata.children.map((x) => {
    let newx = _.cloneDeep(x)
    if (newx.code == 'AttributeAnanalysis') {
      const moreChildren = newx.children.slice(5)
      newx.moreChildren = moreChildren
      newx.children = newx.children.slice(0, 5)
    }

    return newx
  })
}

onMounted(() => {
  init()
})
</script>

<style lang="scss" scoped>
.analysis-menu {
  padding: 10px 20px;
  display: flex;
  .menu-list {
    text-align: left;
    &:last-of-type .list {
      border: none;
    }
    h3 {
      font-size: 14px;
      margin-bottom: 10px;
      padding-left: 20px;
      @include theme_color2($highcolor-cheng);
      white-space: nowrap;
    }
    .list {
      height: calc(100% - 30px);
      padding-right: 20px;
      @include theme_border_color($theme-border-light);
      border-top: none !important;
      border-left: none !important;
      border-bottom: none !important;
    }
    .list-item {
      line-height: 30px;
      font-size: 14px;
      padding-left: 20px;
      cursor: pointer;
      a {
        display: block;
        @include theme_color2($highcolor-cheng);
        white-space: nowrap;
      }
      &:hover a {
        @include high_color1($highcolor-cheng);
      }
    }
    .more-children {
      position: relative;
      .more-btn {
        color: #999;
        cursor: pointer;
        margin-top: 5px;
        margin-left: 20px;
        span {
          margin-right: 3px;
        }
      }
      .more-list {
        position: absolute;
        top: 25px;
        padding: 10px 15px 10px 0;
        box-shadow: 0px 2px 32px 0px rgba(0, 0, 0, 0.08);
        border-radius: 4px;
        @include theme_bg1($theme-light);
      }
      .list-item {
        word-break: keep-all;
      }
    }
  }
}
</style>
