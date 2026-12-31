<template>
  <div class="alert" ref="alert" v-if="visible" @touchmove.stop>
    <div class="content">
        <div class="text">{{title}}</div>
        <div><slot></slot></div>
        <div class="btn" @click="_click">{{msg}}</div>
    </div>
  </div>
</template>

<script>
export default {
  props: {
    msg: String,
    title: String,
    visible: Boolean
  },
  data() {
    return {
      
    }
  },
  watch: {
    visible(val) {
      
    }
  },
  mounted() {
    this.click()
  },
  methods: {
    _click() {
      this.$emit('_click')
    },
    close() {
      this.$emit('update:visible', false)
    },
    click(){//点击弹窗
      
    },
    touchStart(event){
      event.preventDefault();
    }
  }
}
</script>

<!-- Add "scoped" attribute to limit CSS to this component only -->
<style scoped lang="scss">
.alert{
  position: fixed;
  left: 0;
  top: 0;
  background: rgba($color: #000000, $alpha: .5);
  width: 100%;
  height: 100%;
  z-index: 9;
  touch-action: none;
  .content{
    padding: .35rem .32rem .48rem .32rem;
    background: #fff;
    position: absolute;
    left: 50%;
    top: 50%;
    transform: translate(-50%, -50%);
    border-radius: .16rem;
    min-width: 5.9rem;
    .text{
      letter-spacing: .0112rem;
      text-align: center;
      width: 4.18rem;
      margin: 0 auto;
      font-family: PingFangSC-Regular;
      font-size: .36rem;
      color: #000000;
      margin-bottom: .36rem;
      text-align: center;
      line-height: .36rem;
    }
    .btn{
      background-image: linear-gradient(90deg, #F5A623 0%, #FF722B 100%);
      border-radius: .4rem;
      padding: .24rem .64rem;
      margin: .64rem auto;
      margin-bottom: 0;
      text-align: center;
      // width: 2.32rem;
      font-family: PingFangSC-Regular;
      font-size: .32rem;
      color: #FFFFFF;
      letter-spacing: 0;
      text-align: center;
      line-height: .32rem;
    }
    .close{
      width: .8rem;
      height: .8rem;
      position: absolute;
      left: 50%;
      transform: translateX(-50%);
      bottom: -1.68rem;
      img{
        width: 100%;
      }
    }
  }
}

</style>
