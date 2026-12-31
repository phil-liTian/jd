<template>
  <!-- <div class="layout">
    <Header id="header">header</Header>
    <div id="container">
      <Nav id="nav">nav</Nav>
      <div id="content" style="min-width:1140px"><router-view /></div>
    </div>
  </div> -->
  <div v-if="userInfo && userInfo.id" id="content" style="min-width:1140px">
    <Header></Header>
    <router-view />
  </div>
</template>

<script>
import { mapState } from 'vuex'
import Header from '@/components/header'
import Nav from '@/components/Nav'
export default {
  components: {
    Header,
    Nav,
  },
  data() {
    return {
      info: null,
    }
  },
  computed: {
    ...mapState({
      userInfo: state => state.userInfo,
    }),
  },
  created() {},
  methods: {},
}
</script>

<style lang="scss">
@import '@/assets/style/css.scss';
</style>
<style lang="scss" scoped>
.layout {
  height: 100%;
  #container {
    padding-top: 60px;
    height: 100%;
    #content {
      height: 100%;
    }
  }
}
#content {
  height: 100%;
  background-color: #f2f6fc;
}
</style>
