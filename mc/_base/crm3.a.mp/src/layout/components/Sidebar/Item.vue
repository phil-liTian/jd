<script>
export default {
  name: "MenuItem",
  functional: true,
  props: {
    icon: {
      type: String,
      default: "",
    },
    title: {
      type: String,
      default: "",
    },
  },
  render(h, context) {
    const { icon, title } = context.props;
    const vnodes = [];

    if (icon) {
      vnodes.push(<i class={icon} />);
    }

    if (title) {
      if (icon) {
        vnodes.push(
          <span slot="title" class="a-title">
            {title}
          </span>
        );
      } else {
        vnodes.push(
          <span slot="title" style="display:inline-block;" class="a-title">
            {title}
          </span>
        );
      }
    }
    return vnodes;
  },
};
</script>
