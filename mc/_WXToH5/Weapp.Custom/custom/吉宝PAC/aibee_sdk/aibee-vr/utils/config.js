export default {
  request_domain: 'https://guide-admin.aibee.cn/vr-conf', // 不用改动此处
  sensor_domain: 'https://sensor-data.aibee.cn/sa',
  vrnav_domain: 'https://vrnav.aibee.cn',
  api_middleware_domain: 'https://api-middleware.aibee.cn',
  nav_test_domain: "wss://nav-test.aibee.cn",
  nav_prod_domain: "wss://nav.aibee.cn",
  group: '${group}', // 必填 定义组，映射商场、停车场 比如AIBEE
  project_id: '${project_id}',
  place_id: '${place_id}', // 必填 int类型 比如69
  join_floor_parking: true, // 拼接楼层和车位号做为目的地名称

  shareTitle: '',
  sharePath: '', 
  shareImageUrl: '',
}
