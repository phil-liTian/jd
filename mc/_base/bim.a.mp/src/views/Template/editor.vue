<template>
  <div class="editJson">
    <vue-json-editor v-model="codeEditor" :showBtns='true' lang="zh" @json-change="onJsonChange" @json-save="onJsonSave" />
  </div>
</template>

<script>
import vueJsonEditor from 'vue-json-editor'
export default {
  components: {vueJsonEditor},
  props: {
    jsoncontent: {
      type: Object,
      default: function() {
        return {}
      },
    },
  },
  data() {
    return {
      codeEditor: null,
    }
  },
  created() {
    this.codeEditor = this.jsoncontent
  },
  mounted() {
  },
  methods: {
    onJsonChange() {
      
    },
    onJsonSave(val) {
      this.$emit('changeEdit', val)
    },
  },
}
</script>

<style lang="scss">
.editJson {
  .jsoneditor {
    font: inherit !important;
    height: 400px;
  }
}
</style>
