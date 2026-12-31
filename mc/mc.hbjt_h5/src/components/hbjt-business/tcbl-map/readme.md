<!--
 * @Author: phil
 * @Date: 2025-05-06 17:59:57
-->

### 目的 实现一个湖北交投高度定制化的 tcbl-map 组件

1. 顶部途经点组件, tcbl-way-point
2. 侧边栏组件, tcbl-sider-bar
   2.1 目前规划, 侧边栏对应的组件整理成一个, 使用 sider-type 区分:
   服务区/service、收费站/tollbooth、加油站/gasStation、充电站/chargingStation、省内天气/weather、省内景区/scenicSpots
3. 方案标签, tcbl-way-plan

tips:

1.  infoWindow 不支持碰撞检测, multiMarker 支持碰撞检测但不支持复杂样式, 考虑过使用 dom 实现 infowindow 的碰撞效果，但实际效果会比较差，页面渲染较卡，js 计算量较大，故舍弃当前方案
2.  改用自定义覆盖物 DomOverlay 实现碰撞效果
