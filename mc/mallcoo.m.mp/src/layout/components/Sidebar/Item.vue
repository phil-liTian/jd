<script>
export default {
  name: 'MenuItem',
  functional: true,
  props: {
    icon: {
      type: String,
      default: '',
    },
    title: {
      type: String,
      default: '',
    },
  },
  render(h, context) {
    const { icon, title } = context.props
    const vnodes = []

    if (icon) {
      vnodes.push(<svg-icon icon-class={icon} />)
    }

    if (title) {
      if (icon) {
        vnodes.push(<span slot="title">{title}</span>)
      } else {
        vnodes.push(
          <span slot="title" style="display:inline-block;padding-left:11px;">
            {title}
          </span>,
        )
      }
    }
    return vnodes
  },
}
</script>
