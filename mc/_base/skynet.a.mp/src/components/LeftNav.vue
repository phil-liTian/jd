<template>
  <div class="leftnav">
    <el-menu :default-openeds="['1', '2', '3']" :default-active="activeidx" class="el-menu-vertical-demo" @open="handleOpen" @close="handleClose">
      <el-sub-menu :index="String(idx + 1)" v-for="(item, idx) in menu" :key="idx">
        <template #title>
          <span>{{ item.title }}</span>
        </template>
        <el-menu-item :index="idx + 1 + '-' + (idx2 + 1)" v-for="(child, idx2) in item.children" @click="topath(child.href)" :key="idx2">
          <router-link :to="hrefFilter(child.href)">{{ child.title }}</router-link>
        </el-menu-item>
      </el-sub-menu>
    </el-menu>
  </div>
</template>

<script lang="ts">
import { defineComponent, ref, onMounted, computed } from 'vue'
import { useRouter, useRoute } from 'vue-router'

export default defineComponent({
  name: 'leftNav',
  props: ['menu'],
  data() {
    return {
      activeidx: '1-1',
    }
  },
  setup() {
    const menuList = ref([{}])
    const router = useRouter()

    const getmenuList = () => {
      const res: {}[] = []
      menuList.value = res
    }

    const handleOpen = () => {}
    const handleClose = () => {}
    const topath = (url: string) => {}
    const tolink = (s: string) => {
      if (s) {
        let idx = 0
        if (s.includes('.cn/')) {
          idx = s.indexOf('.cn/')
          const path = s.substring(idx + 3)
          router.push({ path: path })
        } else if (s.includes('.net/')) {
          idx = s.indexOf('.net/')
          const path = s.substring(idx + 4)
          router.push({ path: path })
        } else {
          router.push({ path: s })
        }
      }
    }

    onMounted(() => {
      getmenuList()
    })

    const hrefFilter = (s: string) => {
      if (s) {
        return `${s.split('a/skynet')[1]}`
      }
    }

    return {
      menuList,

      handleOpen,
      handleClose,
      topath,

      hrefFilter,
    }
  },

  methods: {
    initHight() {
      let pathCode = this.$route.meta.code
      this.menu.forEach((m: any, midx: number) => {
        if (m.children) {
          m.children.forEach((c: any, cidx: number) => {
            if (c.code == pathCode) {
              this.activeidx = midx + 1 + '-' + (cidx + 1)
            }
          })
        }
      })
    },
  },
  mounted() {
    this.initHight()
  },
})
</script>

<style scoped lang="scss">
.leftnav {
  overflow: auto;
  .el-menu {
    height: 100%;
    padding-top: 10px;
    > .el-sub-menu {
      :deep(.el-sub-menu__title) {
        height: 34px;
        line-height: 34px;
        color: #333;
        font-size: 14px;
        font-weight: 700;
      }
      .el-menu {
        > .el-menu-item {
          height: 34px;
          line-height: 34px;
          padding: 0 25px 0 40px;
          a {
            display: block;
            width: 100%;
            color: #333;
            font-size: 14px;
            font-weight: 700;
          }
          &.is-active {
            a {
              color: #5f99ff;
            }
          }
        }
      }
    }
  }
}
</style>
