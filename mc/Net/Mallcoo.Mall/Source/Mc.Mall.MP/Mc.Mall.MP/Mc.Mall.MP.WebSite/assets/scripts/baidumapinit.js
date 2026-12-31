/*
百度官方地图 
*/

var divMapControl = '';//父容器 id
var divLng = '';//经度控件 id
var divLat = ''; //纬度控件
var divZoom = ''; //缩放控件 id
var isPass = "nopass";

var defaultCityName = '';  //默认位置 （市）
var defZoomLevel = 12; //默认级别
var defMarkPointLng = ''; //默认标注 经度
var defMarkPointLat = ''; //默认标注 纬度

var defRectLng1 = ''; //左上经度
var defRectLat1 = ''; //左上纬度
var defRectLng2 = ''; //右下经度
var defRectLat2 = ''; //右下纬度
var overlay_rect = null,
    overlay_mark = null,
    marker = null,
    overRect = null,
    drawingManager = null;

var map = new BMap.Map("baidumapContainer"); // 创建Map实例
var point = new BMap.Point(0, 0);                // 创建点坐标
map.addControl(new BMap.NavigationControl());   //添加导航控件

//map.centerAndZoom(point, defZoomLevel);
map.centerAndZoom(point, defZoomLevel);

map.disableDoubleClickZoom(); //禁止双击放大
map.addEventListener("zoomend", saveZoomLevel); //设置缩放


//回调获得覆盖物信息
var styleOptions = {
    strokeColor: "red",    //边线颜色。
    fillColor: "red",      //填充颜色。当参数为空时，圆形将没有填充效果。
    strokeWeight: 3,       //边线的宽度，以像素为单位。
    strokeOpacity: 0.2,	   //边线透明度，取值范围0 - 1。
    fillOpacity: 0.2,      //填充的透明度，取值范围0 - 1。
    strokeStyle: 'solid' //边线的样式，solid或dashed。
}

//回调获得覆盖物信息
function overlaycomplete(e) {
    if (e.drawingMode == BMAP_DRAWING_MARKER) {
        clearRect(overlay_mark);
        overlay_mark = e.overlay;
    }
    if (e.drawingMode == BMAP_DRAWING_RECTANGLE) {
        clearRect(overlay_rect);
        overlay_rect = e.overlay;
    }
}
// 清除overlay
function clearRect(overlays) {
    map.removeOverlay(overlays);
}

function setDefaultCity() {

    if (defMarkPointLng != '' && defMarkPointLat != '') {
        var points = new BMap.Point(defMarkPointLng, defMarkPointLat);
        map.setCenter(points);
        divZoom.val(defZoomLevel);
    } else {
        map.setCenter(defaultCityName);
    }
    map.setZoom(defZoomLevel);
    map.removeEventListener("tilesloaded", setDefaultCity);
}

function addMap(divControl, divMapData) {
    divSetValue(divControl);
    mapDataSet(divMapData);
    drawingManager && drawingManager.close();
    isPass = divMapData.isPassValue;

    addMapToControl(divControl.divName);

    //实例化鼠标绘制工具
    drawingManager = new BMapLib.DrawingManager(map, {
        isOpen: false, //是否开启绘制模式
        enableDrawingTool: true, //是否显示工具栏
        drawingToolOptions: {
            anchor: BMAP_ANCHOR_TOP_RIGHT, //位置
            offset: new BMap.Size(5, 5), //偏离值
            scale: 0.8, //工具栏缩放比例
            drawingModes: divMapData.mode
        },
        rectangleOptions: styleOptions //矩形的样式
    });
    //添加鼠标绘制工具监听事件，用于获取绘制结果
    drawingManager.addEventListener('overlaycomplete', overlaycomplete);


    if (defaultCityName.length == 0 || defaultCityName == "请选择") {
        defaultCityName = "上海";
    }

    map.addEventListener("tilesloaded", setDefaultCity);
    setLabVal();
    clearOverlay();
    var flag = true;

    if (defMarkPointLng != '' && defMarkPointLat != '') {
        addDefMark(defMarkPointLng, defMarkPointLat);
        divZoom.val(defZoomLevel);
        var points = new BMap.Point(defMarkPointLng, defMarkPointLat);
        map.centerAndZoom(points, divMapData.defZoomLevel);
        overlay_mark = marker;
        flag = false;
    }
    if (drawingManager && defRectLng1 != "" && defRectLat1 != "" && defRectLng2 != "" && defRectLat2 != "") {
        addDefRect(defRectLng1, defRectLat1, defRectLng2, defRectLat2);
        overlay_rect = overRect;
        flag = false;
    }
    if (flag && divMapData["defaultCityName"] != "" && divMapData["address"] != "") {
        var local = new BMap.LocalSearch(map, {
            renderOptions: {
                map: map,
                autoViewport: true,
                selectFirstResult: false
            },
            pageCapacity: 1,
            onSearchComplete: function (results) {
                clearOverlay();
            }
        });
        local.search(divMapData["address"]);
        setTimeout(function () { clearOverlay() }, 500)
    }
}


//重置lab的值
function setLabVal() {

    divLng.val('');
    divLat.val('');
    divZoom.val('');
}

function setDivLng() {
    divLng.val(overlay_mark.getPosition().lng);
    divLat.val(overlay_mark.getPosition().lat);
    divZoom.val(map.getZoom());

    if (!overlay_rect) {
        return false;
    }
    //var pos = overlay_rect.kv
    //$("#leftLongitude").val(pos.$l.lng);
    //$("#leftLatitude").val(pos.$l.lat);
    //$("#rightLongitude").val(pos.Jl.lng);
    //$("#rightLatitude").val(pos.Jl.lat);


    var pos = overlay_rect.pv
    $("#leftLongitude").val(pos.Kl.lng);
    $("#leftLatitude").val(pos.Kl.lat);
    $("#rightLongitude").val(pos.am.lng);
    $("#rightLatitude").val(pos.am.lat);
}


function addDefMark(ptx, pty) {
    divLng.val(ptx);
    divLat.val(pty);
    marker = new BMap.Marker(new BMap.Point(ptx, pty));
    map.addOverlay(marker); //添加标注
}
function addDefRect(pt1x, pt1y, pt2x, pt2y) {
    var pt1 = new BMap.Point(pt1x, pt1y);//西南脚点
    var pt2 = new BMap.Point(pt2x, pt2y);//东北脚点
    var pts = [];
    var leftTop = new BMap.Point(pt1.lng, pt2.lat);
    var rightTop = new BMap.Point(pt2.lng, pt2.lat);
    var leftBottom = new BMap.Point(pt1.lng, pt1.lat);
    var rightBottom = new BMap.Point(pt2.lng, pt1.lat);
    pts.push(leftTop);
    pts.push(rightTop);
    pts.push(rightBottom);
    pts.push(leftBottom);
    overRect = new BMap.Polygon(pts);
    map.addOverlay(overRect);//添加测试矩形
}

//获取地图Zoom级别
function saveZoomLevel() {

    var cuZoom = map.getZoom();
    if (isPass == 'pass') {
        divZoom.val(cuZoom);
    }
}

//添加官方地图到指定控件
function addMapToControl(divName) {
    if (divMapControl.children().length == 0) {
        $("#baidumapContainer").css("display", "block");
        divMapControl.append($("#baidumapContainer"));
    }
}

//删除官方地图的所有标注
function clearOverlay() {
    map.clearOverlays();
}

//需要显示控件集合
function divSetValue(divCollect) {
    divMapControl = $('#' + divCollect.divName);
    divLng = $('#' + divCollect.divLng);
    divLat = $('#' + divCollect.divLat);
    divZoom = $('#' + divCollect.divZoom);
}

//初始值设定
function mapDataSet(divMapData) {
    //循环检测
    defaultCityName = divMapData.defaultCityName;

    if (divMapData.defZoomLevel == '') {
        defZoomLevel = 12;
    } else {
        defZoomLevel = divMapData.defZoomLevel;
    }
    defMarkPointLng = divMapData.defMarkPointLng;
    defMarkPointLat = divMapData.defMarkPointLat;

    defRectLng1 = divMapData.defRectLng1;
    defRectLat1 = divMapData.defRectLat1;
    defRectLng2 = divMapData.defRectLng2;
    defRectLat2 = divMapData.defRectLat2;
}