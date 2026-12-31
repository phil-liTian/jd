<template>
  <canvas class="cas" ref="cvs" :width="w" :height="h" />
</template>

<script>
export default {
  name: 'PicCanvas',
  props: ['w', 'h'],
  created() {
    this.$nextTick(() => {
      let ctx = this.$refs['cvs'].getContext('2d')
      ctx.strokeStyle = '#ddd'
      ctx.moveTo(0, 0)
      ctx.lineTo(this.w, this.h)
      ctx.moveTo(this.w, 0)
      ctx.lineTo(0, this.h)
      ctx.stroke()
    })
  },
}
</script>

<style lang="scss" scoped>
  .cas {
    background: #f4f4f4;
    border: 1px solid #ddd;
  }
</style>
