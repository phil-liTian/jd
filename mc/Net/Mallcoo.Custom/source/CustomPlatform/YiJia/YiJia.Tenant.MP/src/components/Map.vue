<template>
  <div :id="id" :class="className" :style="{height:height,width:width}"/>
</template>

<script type='text/javascript' src='http://api.map.baidu.com/api?v=2.0&ak=pgXjzL6eGbfwGkaQwqIKfv5c2tEWygw5'></script>
<script>
import echarts from 'echarts'
import 'echarts/extension/bmap/bmap'
import resize from './mixins/resize'
import { allparklist } from '@/api/park'

export default {
  components: {
  },
  mixins: [resize],
  props: {
    className: {
      type: String,
      default: 'map'
    },
    id: {
      type: String,
      default: 'map'
    },
    width: {
      type: String,
      default: '1000px'
    },
    height: {
      type: String,
      default: '500px'
    }
  },
  data() {
    return {
      chart: null,
      parks: [],
      total: 0,
    };
  },
  mounted() {
    //this.load();
    this.loadBMap(this.initChart);
    //this.initChart()
  },
  beforeDestroy() {
    if (!this.chart) {
      return;
    }
    this.chart.dispose();
    this.chart = null;
  },
  watch: {
    parks: function () {
      //console.log(this.parks);
      this.chart.setOption({
        series: [{
          data: this.parks
        }]
      })
    }
  },
  methods: {
    async load() {
      let res = await allparklist()
      var _temps = [];
      res.d.Items.forEach(function (o) {
        _temps.push([o.ParkName, o.Location.Longitude, o.Location.Latitude, o.TotalCount, o.SupplierName, o.IsFree ? "否" : "是", o.EmptyCount]);
      })
      this.parks = _temps
      this.total = res.d.Count
    },
    initChart() {
      this.chart = echarts.init(document.getElementById(this.id));

      this.chart.setOption({
        // dataset: {
        //   source: [
        //     ['停车场名称', 'x', 'y', '车位数'],
        //     ['上海青浦吾悦', 121.101679, 31.150523, 120],
        //     ['新城吾悦广场', 120.549392, 31.843567, 100],
        //     // ['平湖吾悦广场', 121.032928, 30.685285, 60],
        //     ['桐乡新城吾悦广场', 120.5967, 30.634472, 50],
        //     ['海盐吾悦广场', 120.93408, 30.534298, 70]
        //   ]
        // },
        title: {
          text: '停车场信息',
          //subtext: 'data from PM25.in',
          //sublink: 'http://www.pm25.in',
          left: 'center',
          textStyle: {
            color: 'purple'
          }
        },
        tooltip: {
          trigger: 'item',
          renderMode: 'html',
          //formatter:'{a}<br />{c0}',
          formatter: function (val) {
            //console.log(val);
            return '<div style="max-width:240px;padding:0;margin:0;overflow: hidden;white-space: nowrap;text-overflow: ellipsis;">车场名称：' + val.data[0] + '</div>车场供应商：' + val.data[4] + '<br />是否收费：' + val.data[5] + '<br />剩余车位数：' + val.data[6] + '<br />总车位数：' + val.data[3];
          }
        },

        series: [
          {
            name: '停车场信息',
            type: 'scatter',
            coordinateSystem: 'bmap',
            //data: convertData(data),
            //data: this.parks,
            symbolSize: function (val) {
              //console.log(val);
              return val[3] / 75;
            },
            encode: {
              lng: 1,
              lat: 2,
              label: 0,
              tooltip: ['停车场名称', '车位数']
            },
            // label: {
            //   normal: {
            //     //formatter: '{@[0]}',
            //     position: 'right',
            //     show: true
            //   }
            //   // emphasis: {
            //   //     //formatter: '',
            //   //     show: true
            //   // }
            // },
            itemStyle: {
              normal: {
                color: 'purple'
              }
            }
          }
        ],
        bmap: {
          center: [105, 35],
          zoom: 6,
          roam: true,
          mapStyle: {
            styleJson: [
              {
                featureType: 'water',
                elementType: 'all',
                stylers: {
                  color: '#d1d1d1'
                }
              },
              {
                featureType: 'land',
                elementType: 'all',
                stylers: {
                  color: '#f3f3f3'
                }
              },
              {
                featureType: 'railway',
                elementType: 'all',
                stylers: {
                  visibility: 'off'
                }
              },
              {
                featureType: 'highway',
                elementType: 'all',
                stylers: {
                  color: '#fdfdfd'
                }
              },
              {
                featureType: 'highway',
                elementType: 'labels',
                stylers: {
                  visibility: 'off'
                }
              },
              {
                featureType: 'arterial',
                elementType: 'geometry',
                stylers: {
                  color: '#fefefe'
                }
              },
              {
                featureType: 'arterial',
                elementType: 'geometry.fill',
                stylers: {
                  color: '#fefefe'
                }
              },
              {
                featureType: 'poi',
                elementType: 'all',
                stylers: {
                  visibility: 'off'
                }
              },
              {
                featureType: 'green',
                elementType: 'all',
                stylers: {
                  color: '#f3f3f3'
                }
              },
              {
                featureType: 'subway',
                elementType: 'all',
                stylers: {
                  visibility: 'off'
                }
              },
              {
                featureType: 'manmade',
                elementType: 'all',
                stylers: {
                  color: '#d1d1d1'
                }
              },
              {
                featureType: 'local',
                elementType: 'all',
                stylers: {
                  color: '#d1d1d1'
                }
              },
              {
                featureType: 'arterial',
                elementType: 'labels',
                stylers: {
                  visibility: 'off'
                }
              },
              {
                featureType: 'boundary',
                elementType: 'all',
                stylers: {
                  color: '#fefefe'
                }
              },
              {
                featureType: 'building',
                elementType: 'all',
                stylers: {
                  color: '#d1d1d1'
                }
              },
              {
                featureType: 'label',
                elementType: 'labels.text.fill',
                stylers: {
                  color: '#999999'
                }
              },
              {
                featureType: 'road',
                elementType: 'geometry',
                stylers: {
                  visibility: 'on'
                }
              },
              {
                featureType: 'road',
                elementType: 'labels',
                stylers: {
                  visibility: 'off'
                }
              },
              {
                featureType: 'water',
                elementType: 'geometry',
                stylers: {
                  color: '#d1d1d1ff'
                }
              },
              {
                featureType: 'background',
                elementType: 'geometry',
                stylers: {
                  visibility: 'on'
                }
              },
              {
                featureType: 'land',
                elementType: 'geometry',
                stylers: {
                  color: '#f3f3f3ff'
                }
              },
              {
                featureType: 'manmade',
                elementType: 'labels',
                stylers: {
                  visibility: 'off'
                }
              },
              {
                featureType: 'districtlabel',
                elementType: 'labels',
                stylers: {
                  visibility: 'on'
                }
              },
              {
                featureType: 'districtlabel',
                elementType: 'labels.text.fill',
                stylers: {
                  color: '#999999ff'
                }
              },
              {
                featureType: 'road',
                elementType: 'geometry.fill',
                stylers: {
                  color: '#ffffffff'
                }
              },
              {
                featureType: 'road',
                elementType: 'geometry.stroke',
                stylers: {
                  color: '#ffffffff'
                }
              },
              {
                featureType: 'road',
                elementType: 'labels.text.stroke',
                stylers: {
                  color: '#ffffffff'
                }
              },
              {
                featureType: 'road',
                elementType: 'labels.text.fill',
                stylers: {
                  color: '#ffffffff'
                }
              },
              {
                featureType: 'highway',
                elementType: 'geometry',
                stylers: {
                  visibility: 'on'
                }
              },
              {
                featureType: 'poilabel',
                elementType: 'labels',
                stylers: {
                  visibility: 'off'
                }
              },
              {
                featureType: 'poilabel',
                elementType: 'labels.icon',
                stylers: {
                  visibility: 'off'
                }
              },
              {
                featureType: 'transportation',
                elementType: 'geometry',
                stylers: {
                  visibility: 'on'
                }
              },
              {
                featureType: 'transportation',
                elementType: 'labels',
                stylers: {
                  visibility: 'on'
                }
              },
              {
                featureType: 'subwaylabel',
                elementType: 'labels',
                stylers: {
                  visibility: 'off'
                }
              },
              {
                featureType: 'subwaylabel',
                elementType: 'labels.icon',
                stylers: {
                  visibility: 'off'
                }
              },
              {
                featureType: 'provincialwaysign',
                elementType: 'labels',
                stylers: {
                  visibility: 'off'
                }
              },
              {
                featureType: 'provincialwaysign',
                elementType: 'labels.icon',
                stylers: {
                  visibility: 'off'
                }
              },
              {
                featureType: 'nationalwaysign',
                elementType: 'labels',
                stylers: {
                  visibility: 'off'
                }
              },
              {
                featureType: 'nationalwaysign',
                elementType: 'labels.icon',
                stylers: {
                  visibility: 'off'
                }
              },
              {
                featureType: 'tertiarywaysign',
                elementType: 'labels',
                stylers: {
                  visibility: 'off'
                }
              },
              {
                featureType: 'tertiarywaysign',
                elementType: 'labels.icon',
                stylers: {
                  visibility: 'off'
                }
              },
              {
                featureType: 'highwaysign',
                elementType: 'labels',
                stylers: {
                  visibility: 'off'
                }
              },
              {
                featureType: 'highwaysign',
                elementType: 'labels.icon',
                stylers: {
                  visibility: 'off'
                }
              },
              {
                featureType: 'subway',
                elementType: 'geometry',
                stylers: {
                  visibility: 'off'
                }
              },
              {
                featureType: 'roadarrow',
                elementType: 'labels.icon',
                stylers: {
                  visibility: 'off'
                }
              },
              {
                featureType: 'district',
                elementType: 'labels',
                stylers: {
                  visibility: 'off'
                }
              }
            ]
          }
        }
      });

      this.load();
    },
    loadBMap(callback) {
      //console.log('初始化百度地图脚本...');
      const AK = 'pgXjzL6eGbfwGkaQwqIKfv5c2tEWygw5';
      const BMap_URL =
        'https://api.map.baidu.com/api?v=2.0&ak=' +
        AK +
        '&s=1&callback=onBMapCallback';
      return new Promise((resolve, reject) => {
        // 如果已加载直接返回
        if (typeof BMap !== 'undefined') {
          resolve(BMap);
          callback();
          return true;
        }
        // 百度地图异步加载回调处理
        window.onBMapCallback = function () {
          console.log('百度地图脚本初始化成功...');
          resolve(BMap);
          callback();
        };

        // 插入script脚本
        const scriptNode = document.createElement('script');
        scriptNode.setAttribute('type', 'text/javascript');
        scriptNode.setAttribute('src', BMap_URL);
        document.body.appendChild(scriptNode);
      });
    },
  }
};
</script>
