<template>
  <div class="hello">
    <iframe
      ref="iframe"
      scrolling="no"
      width="100%"
      height="900"
      :src="obj.url + host"
      frameborder="0"
    ></iframe>
  </div>
</template>

<script>
export default {
  props: {
    obj: {
      type: Object,
      default: () => ({})
    },
    tabIndex: {
      type: Number,
      default: 0
    }
  },
  data() {
    return {
      strObj: {},
      host: document.location.origin
    };
  },
  created() {
    this.init();
  },
  destroyed() {},
  methods: {
    init() {
      window.addEventListener("message", this.handleMessage, false);
    },
    handleMessage(e) {
      if (e.data) {
        console.log("组件内部拿到数据", e.data);
        this.$emit("getSelectCoupon", e.data);
      }
    }
  }
};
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
