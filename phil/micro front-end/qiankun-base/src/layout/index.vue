<!--
 * @Author: phil
 * @Date: 2025-07-04 13:45:05
-->
<template>
  <Layout class="micro-layout">
    <Header>Header</Header>
    <Layout>
      <Sider>
        <!-- <router-link to="/app-vue">vue-app</router-link>
        <router-link to="/app-react">react-app</router-link> -->
        <Menu :items="items" @click="handleClick" />
      </Sider>
      <router-view>
        主应用1: {{ message }}
        <Button @click="add">add</Button>
        <div id="subapp-viewport"></div>
      </router-view>
    </Layout>
  </Layout>
</template>

<script setup>
import { ref } from "vue";
import { Layout, Button, Menu } from "ant-design-vue";
import { useRouter } from "vue-router";
import { listenMicroAppStateChange } from "@/utils/microApp";
import { useAppStoreWithOut } from "@/store/modules/app";
const router = useRouter();
const appStore = useAppStoreWithOut();
const { Header, Sider } = Layout;

const items = ref([
  {
    label: "vue-app",
    key: "/app-vue",
  },
  {
    label: "react-app",
    key: "/app-react",
  },
]);

const message = ref("");

const add = () => {
  appStore.increment();
};

const handleClick = (e) => {
  console.log("e", e);
  router.push(e.key);
};

listenMicroAppStateChange((state) => {
  console.log("state", state);
  message.value = state.message;
});
</script>

<style scoped lang="less">
.micro-layout {
  height: 100vh;
  overflow: hidden;

  .ant-layout-has-sider {
    height: 100%;
  }
}
</style>
