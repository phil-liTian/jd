
<script>
export default {
  name: 'statetag',
  props: {
    type: String
  },
  render(h) {
    const { type } = this;
    const classes = [
      'state-tag',
      type ? `state-tag--${type}` : ''
    ];
    const tag = (
      <span class={ classes }>
        { this.$slots.default }
      </span>
    );
    return tag;
  }
}
</script>

<style lang="scss" scoped>
  .state-tag {
    position: relative;
    
    &.state-tag--success {
      color: #67C239;
    }
    &.state-tag--danger {
      color: #F56C6C;
    }
    &.state-tag--info {
      color: #909399;
    }
  }
</style>