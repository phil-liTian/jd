<template>
  <div class="bg"></div>
  <div class="mlist">
    <div class="item" v-for="(item, index) in list" :key="item.name" @click="handleGopage(item.urlName)">
      <img class="img" :src="item.icon" />
      <div class="item-rig">
        <div class="rig-tit">{{ item.name }}</div>
        <div class="rig-sub">{{ item.sub }}</div>
      </div>
    </div>
  </div>
</template>
<script lang="ts" setup>
const use_Router = useRouter()
const list = ref([{
  icon: 'https://i1.mallcoo.cn/sp_mall/75i1fdbe-39ab-4fca-826a-02ef911ea246.png',
  name: '店铺秒杀',
  sub: '快速抢购引导更多消费',
  urlName: 'seckill-list',
},]
)
function handleGopage(urlName: string) {
  use_Router.push({
    name: urlName,
    query: {},
  })
}
</script>

<style lang="scss" scoped>
.mlist {
  margin: 12px;

  .item {
    background: #fff;
    box-shadow: 0px 0px 10px 0px rgba(204, 204, 204, 0.3);
    border-radius: 8px;
    padding: 16px 12px;
    margin-bottom: 12px;
    display: flex;

    .img {
      width: 40px;
      height: 40px;
      margin-right: 12px;
      border-radius: 6px;
    }

    .item-rig {
      display: flex;
      flex-direction: column;

      .rig-tit {
        font-size: 16px;
        color: #333;
        margin-bottom: 4px;
      }

      .rig-sub {
        font-size: 12px;
        color: #666;
      }
    }
  }
}
</style>
