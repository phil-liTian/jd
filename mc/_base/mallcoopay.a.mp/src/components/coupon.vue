<template>
  <el-dialog
    class="main-dialog"
    :visible.sync="dialogVisible"
    width="1400px"
    title="选择券"
    :before-close="dialoghandleClose"
    :close-on-click-modal="false"
    top="20px"
  >
    <div class="hello">
      <iframe ref="iframe" id="coup-iframe" scrolling = 'no' width="100%" height="900" :src="obj.url + host" frameborder="0"></iframe>
    </div>
  </el-dialog>
</template>

<script>
export default {
  props: {
    obj: Object,
    show: Boolean
  },
  data() {
    return {
      strObj: {},
      host: document.location.origin
    }
  },
  computed: {
    dialogVisible: {
      get() {
        return this.show
      },
      set(val) {
        this.$emit('close', val)
      }
    }
  },
  created() {
    this.init()
  },
  destroyed() {
    
  },
  methods: {
    init() {
      window.addEventListener('message', this.handleMessage, false)
    },
    handleMessage(e) {
      if(e.data && e.data.returnItem) {
        this.$emit('getSelectCoupon', e.data)
        this.dialoghandleClose()
      }else {
        
      }
    },
    dialoghandleClose() {
      this.dialogVisible = false
    },
  }
}
</script>

<!-- Add "scoped" attribute to limit CSS to this component only -->
<style scoped>
h3 {
  margin: 40px 0 0;
}
ul {
  list-style-type: none;
  padding: 0;
}
li {
  display: inline-block;
  margin: 0 10px;
}
a {
  color: #42b983;
}
</style>
