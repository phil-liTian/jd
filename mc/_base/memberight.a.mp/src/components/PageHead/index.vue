<template>
  <div class="mg-tit-bar">
    <h1>{{ title }}</h1>
    <span
      class="text-btn"
      v-if="linkNum"
      @click="linkNum == -1 ? router.go(linkNum) : router.push(linkNum)"
    >
      <el-icon :size="18">
        <Back />
      </el-icon>
      <span>{{ linkText }}</span>
    </span>
  </div>
</template>
<script lang="ts">
import { defineComponent, toRefs } from "vue";
import { useRouter } from "vue-router";
import { Back } from "@element-plus/icons";
export default defineComponent({
  name: "PageHead",
  components: {
    Back,
  },
  props: {
    name: {
      default: "页面标题",
      type: String,
    },
    link: {
      type: [String, Number],
      default: -1,
    },
    linkName: {
      type: String,
      default: "返回上一级",
    },
  },
  setup(props) {
    let { name: title, link: linkNum, linkName: linkText } = toRefs(props);
    const router = useRouter();

    return {
      title,
      linkNum,
      linkText,
      router,
    };
  },
});
</script>
