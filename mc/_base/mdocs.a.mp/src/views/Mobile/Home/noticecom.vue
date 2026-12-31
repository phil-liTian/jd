<template>
  <div class="notice">
    <h2>最新公告</h2>
    <ul>
      <li v-for="(item, index) in noticelist" :key="index">
        <template v-if="item.isCurMonth">
          <i class="iconnew">最新</i>
        </template>
        <template v-else>
          <i>{{ majors[item.majorType] }}</i>
        </template>
        <span class="link" @click="jumpto(item)">{{ item.title }}</span>
        <span>{{ item.updateTime }}</span>
      </li>
    </ul>
  </div>
</template>

<script lang="ts">
import { defineComponent, reactive, inject, toRefs, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { GetNoticeList } from '@/api/docapi'
import config from '@/utils/config'

export default defineComponent({
  name: 'notice',
  components: {},
  setup() {
    const router = useRouter()
    const dayjs: any = inject('$dayjs')
    let state = reactive({
      noticelist: [],
      majors: {
        1: '更新',
        2: '公告',
        3: '案例',
      },
    })

    const jumpto = (item: any) => {
      router.push({ path: '/a/mdocs/mobile/detail', query: { docType: item.majorType, docID: item.id } })
    }

    const initnoticelist = async () => {
      const res: any = await GetNoticeList({})
      state.noticelist = res.map((x: any) => {
        x.updateTime = dayjs(x.updateTime).format('YYYY-MM-DD')
        x.isCurMonth = dayjs().format('YYYY-MM') === dayjs(x.updateTime).format('YYYY-MM')
        return x
      })
    }

    onMounted(async () => {
      initnoticelist()
    })

    return {
      ...toRefs(state),
      jumpto,
    }
  },
})
</script>
<style lang="scss" scoped>
.notice {
  h2 {
    color: #303133;
    font-size: 16px;
    padding-left: 10px;
    margin-bottom: 10px;
    position: relative;
    &::before {
      content: '';
      display: block;
      width: 3px;
      height: 12px;
      background-image: linear-gradient(135deg, #409eff 0%, #095cff 100%);
      border-radius: 2px;
      position: absolute;
      left: 0;
      top: 6px;
    }
  }
  ul {
    li {
      display: flex;
      align-items: center;
      line-height: 32px;
      margin-bottom: 5px;
      i {
        flex-shrink: 0;
        display: flex;
        align-items: center;
        justify-content: center;
        width: 38px;
        height: 18px;
        border-radius: 2px;
        font-size: 12px;
        margin-right: 5px;
        background: rgba(51, 112, 255, 0.1);
        color: #3388ff;
        &.iconnew {
          background: rgba(245, 108, 108, 0.2);
          color: #f56c6c;
        }
      }
      .link {
        flex: 1;
        font-size: 14px;
        margin-right: 5px;
        color: #303133;
        cursor: pointer;
        overflow: hidden;
        text-overflow: ellipsis;
        white-space: nowrap;
        &:hover {
          color: #3388ff;
        }
      }
      span {
        flex-shrink: 0;
        font-size: 14px;
        color: #606266;
      }
    }
  }
}
</style>
