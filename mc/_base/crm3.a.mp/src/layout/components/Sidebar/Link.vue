<template>
  <span>
    <slot />
  </span>
</template>

<script>
import { isStation } from "@/utils/validate";

export default {
  props: {
    to: {
      type: String,
      required: true
    }
  },
  computed: {
    isStation() {
      console.log(this.to, "to");
      return isStation(this.to);
    },
    type() {
      if (this.isStation) {
        console.log(222222222222);
        return "router-link";
      }
      return "a";
    }
  },
  methods: {
    goStationHandle() {
      const { to } = this,
        href = to.split(window.MallcooApi.urlAgent)[1];
      this.$router.push(href);
    },
    linkProps(url) {
      console.log(url, "url");
      if (isStation(url)) {
        console.log(33333333);
        return {
          to: url
        };
      }
      return {
        href: url,
        target: "_blank",
        rel: "noopener",
        class: "a-link"
      };
    }
  }
};
</script>
