<template>
  <div class="map">
    <div style="display: flex;flex-direction: column;background-color:#b3b3b3">
      <div style="display: flex;flex-direction: row;padding: 20px">
        <el-input v-clearEmoij v-model="searchArea" placeholder="省/市" label="24234" style="width: 120px" />
        <el-input v-clearEmoij v-model="searchName" placeholder="详细名" style="width: 120px;margin-left: 20px" />
        <el-button style="margin-left: 20px" @click="searchApi">搜索</el-button>
        <el-select v-model="searchIndex" style="margin-left: 20px" @change="goPlace">
          <el-option v-for="i in searchList" :key="i.id" :value="i.location" :label="i.title" />
        </el-select>
      </div>
      <div id="map-container" />
    </div>
  </div>
</template>

<script>
import { areaSearch } from '../../api/area';

export default {
  name: 'CustomMap',
  props: {
    value: {
      type: Object,
      default: () => ({ lat: '39.904179', lon: '116.407387' }), // 北京
    },
  },
  data() {
    return {
      searchArea: null,
      searchName: null,
      searchIndex: null,
      searchList: [],
      map: null,
      markerLayer: null,
    };
  },
  watch: {
    'value.id': {
      handler(e) {
        console.log(`监听到了${e}`);
        if (e) {
          this.searchArea = null;
          this.searchName = null;
          this.searchIndex = null;
          this.searchList = [];
          this.goCenter();
        }
      },
      deep: true,
    },
  },
  mounted() {
    console.log('mounted');
    const center = new window.AMap.LngLat(this.value.lon, this.value.lat);
    this.map = new window.AMap.Map(document.getElementById('map-container'), {
      center, // 设置地图中心点坐标
      zoom: 18, // 设置地图缩放级别
      viewMode: '2D',
    });
    const that = this;
    const clickHandler = function (evt) {
      const lat = evt.LngLat.getLat().toFixed(6);
      const lng = evt.LngLat.getLng().toFixed(6);
      that.value.lat = lat;
      that.value.lon = lng;
      that.$emit('input', that.value);
      // that.$emit("input", lng);
      console.log(`您点击的的坐标是：${lat},${lng}`);
      that.goCenter();
    };
    this.markerLayer = new window.AMap.Marker({
      id: '1',
      map: this.map, // 指定地图容器
      position: new window.AMap.LngLat(this.value.lon, this.value.lat),
    });
    this.map.on('click', clickHandler);
  },
  methods: {
    hideModal() {
      this.$emit('hideModal');
    },

    submit() {
      this.$emit('submit');
    },
    goPlace() {
      console.log(this.searchIndex);
      this.value.lon = this.searchIndex.lng;
      this.value.lat = this.searchIndex.lat;
      this.$emit('input', this.value);
      this.goCenter();
    },
    goCenter() {
      console.log(this.searchIndex);
      this.map.setCenter(new window.AMap.LngLat(this.value.lon, this.value.lat));
      this.markerLayer.updateGeometries([{
        id: '1',
        position: new window.AMap.LngLat(this.value.lon, this.value.lat),
      }]);
    },
    searchApi() {
      areaSearch({ area: this.searchArea, name: this.searchName }).then((response) => {
        // console.log(response.data.data)
        this.searchList = response.data.data;
      });
    },
  },
};
</script>

<style scoped>
.map{
  width: 100%;
  height: 520px;
}
#map-container{
  /*地图(容器)显示大小*/
  width:100%;
  height:400px;
}
</style>
