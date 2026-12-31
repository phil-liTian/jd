<template>
  <div class="app-box mb-10">
    <div class="app-box-title">待办事项</div>
    <div class="app-box-con" v-bind:class="{ hide: !hasData }">
      <a
        class="app-agent-item"
        v-for="(item, index) in agents"
        :key="index"
        :href="item.Url"
        target="_blank"
      >
        <span class="agent-left"><i class="icon-agent"></i>{{ item.Name }}</span>
        <span class="agent-right">{{ item.Count }}</span>
      </a>
    </div>
    <div class="app-agent-result" v-bind:class="{ hide: hasData }">
      <span class="result-icon"></span>
      <div class="result-text">暂无待办事项</div>
    </div>
  </div>
</template>
<script>
import { getTodoItemList } from "@/api/home/index";
export default {
  name: "Agent",
  props: ["mallid"],
  data() {
    return {
      agents: [
        // { id: 0, Count: 23, Name: "待审核团购退单" },
        // { id: 1, Count: 223, Name: "待审核团购退单" },
        // { id: 2, Count: 3, Name: "待审核团购退单" }
      ],
      hasData: false
    };
  },
  mounted() {
    this.getTodoItemListData();
  },
  methods: {
    getTodoItemListData() {
      let MallID = this.mallid;
      getTodoItemList({ MallID }).then(res => {
        if (res.m == 1) {
          let result = res.d;
          this.agents = result;
          this.hasData = result.length != 0;
        }
      });
    }
  }
};
</script>
<style scoped lang="scss">
.app-box-title {
  font-weight: bold;
}
.app-box-con {
  height: 193px;
  overflow-y: scroll;
  padding: 0 !important;
}
.app-agent-result {
  text-align: center;
  padding: 50px 0px;
  .result-icon {
    display: inline-block;
    background-image: url(https://i1.mallcoo.cn/sp_mall/65w2p5ab-4eb1-4fc9-8f20-5fa8b7fc89c7.png);
    background-size: 49px 56px;
    width: 49px;
    height: 56px;
    margin: 0 auto;
  }
  .result-text {
    color: #909399;
    font-size: 14px;
    margin-top: 5px;
  }
}
.app-agent-item {
  display: flex;
  justify-content: space-between;
  padding: 15px 0px;
  border-bottom: 1px solid #e4e7ed;
  text-decoration: none;
  .agent-left {
    color: #606266;
    font-size: 16px;
    cursor: pointer;
  }
  .agent-right {
    font-size: 12px;
    color: #fff;
    background: #f56c6c;
    border-radius: 95px !important;
    padding: 2px 5px;
    margin-right: 10px;
  }
  .icon-agent {
    margin-right: 10px;
  }
  &:hover {
    background-color: #cceafe;
  }
  &:last-child {
    border-bottom: none;
  }
}
</style>
