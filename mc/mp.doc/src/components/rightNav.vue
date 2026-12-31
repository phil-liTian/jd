<template>
  <div class="right-nav">
    <ul class="catalogues">
      <li v-for="(item, index) in anchors" :key="index">
        <span
          :id="item.text + item.lineIndex"
          :title="item.text"
          :style="{ padding: `0 0 0 ${item.indent * 20 + 10}px` }"
          class="link"
          :class="{ active: active === item.text + item.lineIndex }"
          href="javascript:void 0;"
          @click="handleAnchorClick(item)"
        >
          {{ item.text }}
        </span>
      </li>
    </ul>
  </div>
</template>

<script lang="ts">
import { defineComponent, reactive, nextTick, onBeforeUnmount, onMounted, ref, toRefs } from 'vue'
import ResizeObserver from 'resize-observer-polyfill'

export default defineComponent({
  setup(props) {
    let map = new Map()
    let anchors = ref()
    let scrollContainer = ref()
    let active = ref('')
    let resizeObserver = ref()
    let state = reactive({
      isclick: false,
    })

    const handleAnchorClick = (anchor: any) => {
      state.isclick = true
      scrollContainer.value.scrollTop = map.get(anchor.text + anchor.lineIndex) - 10
      active.value = anchor.text + anchor.lineIndex
      setTimeout(() => {
        state.isclick = false
      }, 20)
    }
    onMounted(async () => {
      await nextTick()
      scrollContainer.value = document.querySelector('.mdbox.page-component__scroll')
      const content = document.querySelector('.mdbox')
      if (!content) return
      const Hs = content.querySelectorAll('h1,h2,h3,h4,h5,h6')

      let titles = ref([{}])
      titles.value = Array.from(Hs).filter((title: any) => !!title.innerText.trim())
      if (!titles.value.length) {
        titles.value = []
        return
      }
      const hTags = Array.from(new Set(titles.value.map((title: any) => title.tagName))).sort()

      anchors.value = Array.from(Hs).map((item: any) => {
        const idx = item.getAttribute('data-v-md-line')
        const text = item.childNodes[0] && item.childNodes[0].textContent.trim()
        map.set(text + idx, item.offsetTop)
        return {
          text,
          lineIndex: idx,
          indent: hTags.indexOf(item.tagName),
        }
      })
      let mapValues = Array.from(map.values()).reverse()
      let mapKeys = Array.from(map.keys()).reverse()
      resizeObserver.value = new ResizeObserver(() => {
        Array.from(Hs).forEach((item: any) => {
          const idx = item.getAttribute('data-v-md-line')
          const text = item.childNodes[0] && item.childNodes[0].textContent.trim()
          map.set(text + idx, item.offsetTop)
        })
        mapValues = Array.from(map.values()).reverse()
        mapKeys = Array.from(map.keys()).reverse()
      })
      resizeObserver.value.observe(scrollContainer.value.childNodes[0])
      let cachedIndex = -1
      active.value = anchors.value[0].text + anchors.value[0].lineIndex

      scrollContainer.value.addEventListener('scroll', () => {
        if (state.isclick) return
        const index = mapValues.findIndex((item) => scrollContainer.value.scrollTop > item - 25)
        if (cachedIndex !== index && index !== -1) {
          active.value = mapKeys[index]
          cachedIndex = index
          document.getElementById(active.value)?.focus()
        }
      })
    })

    onBeforeUnmount(() => {
      resizeObserver.value?.disconnect()
    })
    return {
      anchors,
      active,
      handleAnchorClick,
    }
  },
})
</script>
<style lang="scss" scoped>
.right-nav {
  width: 240px;
  max-height: calc(100% - 20px);
  position: absolute;
  top: 20px;
  right: 10px;
  z-index: 3;
  overflow: auto;
  background: #fff;

  &:hover::-webkit-scrollbar-thumb {
    border-radius: 8px;
    background-color: #c2c2c2;
  }
  .catalogues {
    li {
      width: 100%;
      height: 24px;
      span {
        display: inline-block;
        max-width: 100%;
        height: 24px;
        line-height: 24px;
        padding-left: 20px;
        border-left: 4px solid #d8d8d8;
        cursor: pointer;
        overflow: hidden;
        text-overflow: ellipsis;
        white-space: nowrap;
        &:hover {
          color: #3388ff;
        }
        &.active {
          border-left: 4px solid #3388ff;
          color: #3388ff;
        }
      }
    }
  }
}
</style>
