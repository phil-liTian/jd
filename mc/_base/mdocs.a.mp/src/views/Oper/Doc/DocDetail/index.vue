<template>
  <div class="docdetail">
    <v-md-editor ref="previewref" :model-value="mdvalue" mode="preview" />
  </div>
</template>

<script lang="ts">
import { defineComponent, reactive, ref, toRefs, onMounted, computed, watch } from 'vue'
import { useStore } from 'vuex'
import { useRoute, useRouter } from 'vue-router'
import { Getdocdetail } from '@/api/docapi'

export default defineComponent({
  name: 'Layout',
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
      if (state.docID) {
        Getdocdetail(Number(state.docID)).then((res: any) => {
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
.docdetail {
  width: 100%;
  max-width: 1200px;

  height: calc(100% - 10px);
  position: relative;
  display: flex;
  margin: 0 auto 10px;
  padding-top: 10px;
}
</style>
