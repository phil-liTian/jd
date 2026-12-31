<template>
  <div class="detail">
    <rightNav v-if="mdvalue" />
    <div class="mdbox page-component__scroll">
      <v-md-editor ref="previewref" :model-value="mdvalue" :include-level="[1, 2]" mode="preview" />
    </div>
  </div>
</template>

<script lang="ts">
import { defineComponent, reactive, ref, toRefs, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { Getdocdetail } from '@/api/supportapi'
import rightNav from '../components/rightNav.vue'

export default defineComponent({
  name: 'detail',
  components: { rightNav },
  setup() {
    const route = useRoute()
    const router = useRouter()
    let state = reactive({
      mdvalue: '',
      previewref: null,
      docID: route.query.docID,
    })

    const getDetail = () => {
      if (route.query.docID) {
        Getdocdetail(Number(route.query.docID)).then((res: any) => {
          state.mdvalue = res.content
        })
      }
    }

    onMounted(async () => {
      getDetail()
    })

    return {
      ...toRefs(state),
    }
  },
})
</script>

<style lang="scss">
.mdbox.page-component__scroll {
  .v-md-editor__preview-wrapper {
    .scrollbar {
      .scrollbar__wrap {
        margin-right: 0 !important;
      }
    }
  }
}
</style>
<style lang="scss" scoped>
.detail {
  width: calc(100% - 280px);
  margin-left: 20px;
  .mdbox {
    width: calc(100% - 240px);
    height: 100%;
    overflow-y: auto;
  }
  .v-md-editor {
    width: 94%;
  }
}
</style>
