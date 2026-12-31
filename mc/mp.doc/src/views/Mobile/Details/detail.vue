<template>
  <div class="detail">
    <div class="mdbox page-component__scroll">
      <v-md-editor ref="previewref" :model-value="mdvalue" mode="preview" />
    </div>
  </div>
</template>

<script lang="ts">
import { defineComponent, reactive, ref, toRefs, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { Getdocdetail } from '@/api/supportapi'

export default defineComponent({
  name: 'detail',
  components: {},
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

<style lang="scss" scoped>
.detail {
  width: 100%;
  .mdbox {
    width: 100%;
    height: 100%;
    overflow-y: auto;
  }
  .v-md-editor {
    width: 100%;
  }
}
</style>
