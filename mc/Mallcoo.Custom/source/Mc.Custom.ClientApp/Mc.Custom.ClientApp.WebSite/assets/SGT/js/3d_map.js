var map_config = {
    fmapID: 'sz-sgt',
    key: '00b5e43e6b9b41d460dc7c3278e82822',
    theme: 'sz-sgt',
    appName: '深国投广场',
    res_dir: $SiteDomain + 'assets/SGT/'
};

var mapPage = {
    init: function () {
        this.MoveFirst = true;
        this.getFloorList();
        this.getMapResource();
    },
    getFloorList: function () {
        var _this = this;
        var postData = {
            MallID: $mid
        }
        //获取楼层数据
        invokeAPI($SiteDomain_API + 'SGT/GetFloor', postData, {
            successCallback: function (res) {
                if (res.d) {
                    _this.setListData(res.d);
                }
            },
            errorCallback: function (err) {

            }
        });
    },
    setListData: function(data) {
        var str = '';
        str += '<a>全部</a>';
        for (var i = data.length - 1; i >= 0; i--) {
            str += '<a data-fid="' + data[i].ID + '">' + data[i].Name + '</a>';
        }
        $('#floorList').html(str);
        //var _h = $('#floorList').find('a').outerHeight() + 54;
        //var h = _h * 5 - 54;
        //$('.leftmenu').css({ 'height': h + 'px', 'overflow': 'hidden' });
    },
    siderBarTrans: function () {
        var $this = $('#floorList').find('.cur');
        var len = $('#floorList a').length;
        var currentIdx = $this.index();
        var blockH = $this.outerHeight() + 54;
        var lastTop = blockH * 4;
        var transY,t = 0;

        if (!this.MoveFirst) {
            if ($this.position().top == 0 && currentIdx != 0) {
                transY = - (currentIdx - 1) * blockH;
            }
            if ($this.position().top == lastTop && currentIdx != len - 1) {
                transY = - (currentIdx + 1 - 4) * blockH;
            } 
            t = 0.3;
        } else {
            if (len > 5 && currentIdx >= 4) {
                if (currentIdx <= len - 1 && currentIdx >= len - 4) {
                    transY = -(len - 5) * blockH;
                } else {
                    transY = -(currentIdx - 3) * blockH;
                }
            }
            this.MoveFirst = false;
        }

        if (transY != undefined) {
            $('#floorList').css({ '-webkit-transform': 'translate3D(0,' + transY + 'px,0)', 'transform': 'translate3D(0,' + transY + 'px,0)', '-webkit-transition': 'all ' + t + 's', 'transition': 'all ' + t + 's' })
        }
    },
    getMapResource: function () {
        var _this = this;

        var fmapID = map_config.fmapID, scaleLevel = 20, hasMarkPositon = false, hasMarkFacility = false;

        var map = new fengmap.FMMap({
            container: document.getElementById('screenFengMap'),
            mapThemeURL: 'https://i0.mallcoo.net/public/map/fmap/theme/10919',
            defaultThemeName: map_config.theme,
            defaultMapScaleLevel: 20,
            mapScaleLevelRange: [16, 23],
            viewModeAnimateMode: true,
            focusAlphaMode: false,
            key: map_config.key, 
            appName: map_config.appName,
        });

        map.openMapById(fmapID, function (error) {
            console.log(error);
        });

        //map.on('mapClickNode', function (event) {
        // console.log(event)
        //})

        map.on('mapScaleLevelChanged', function (level) {
            if (scaleLevel < map._minMapScaleLevel) {
                scaleLevel = map._minMapScaleLevel;
            }
            if (scaleLevel > map._maxMapScaleLevel) {
                scaleLevel = map._maxMapScaleLevel;
            }
        });


        //地图加载完成
        map.on('loadComplete', function () {
            var startCoord,
                markerGroup = [],
                fid = decodeURIComponent(util.getQueryString('fid')),
                shopId = decodeURIComponent(util.getQueryString('shopid')),
                deviceCookie = util.getCookie('device_id'),
                deviceId = deviceCookie ? deviceCookie.substring(deviceCookie.length - 10) : '服务中心';   //设备名(如果没有，则默认为服务中心)

            mapEventInit();

            //根据设备名获取当前位置
            findCurrentPosition(deviceId, function (results) {
                if (results) {
                    startCoord = {
                        x: results[0].mapCoord.x,
                        y: results[0].mapCoord.y,
                        fid: results[0].groupID
                    };
                } else {
                    //未查询到，跳转默认位置
                    findCurrentPosition('服务中心', function (results) {
                        startCoord = {
                            x: results[0].mapCoord.x,
                            y: results[0].mapCoord.y,
                            fid: results[0].groupID
                        };
                    })
                }
            })
           
            if (!util.isNullOrEmpty(fid) && !util.isNullOrEmpty(shopId)) {
                getShopInfors(function (result) {
                    if (result.length) {
                        var hasLoaction = false;
                        result.forEach(function (item) {
                            if (item.fid == fid && item.refid == shopId) {
                                var areaid = item.mapAreaId;
                                findCoordination(areaid, function (model) {
                                    var endCoord = {
                                        x: model.mapCoord.x,
                                        y: model.mapCoord.y,
                                        fid: model.groupID
                                    }
                                    drawNavLine(startCoord, endCoord);
                                })
                                hasLoaction = true;
                                return false;
                            }
                        })
                        if (!hasLoaction) {
                            console.log('暂未查询到该商户数据');
                            highCurrentFloor();
                        }
                    }
                });
            } else {
                highCurrentFloor();
            }

            //开启当前单层
            function highCurrentFloor() {
                $('#floorList a').each(function () {
                    if ($(this).data('fid') == startCoord.fid) {
                        $(this).trigger('click');
                        setTimeout(function () {
                            showMap();
                        }, 0)
                    }
                });
            }

            //开启多层
            function highMultiFloor() {
                $('#floorList a').eq(0).trigger('click');
                setTimeout(function () {
                    showMap();
                }, 0)
            }

            //显示地图
            function showMap() {
                clearInterval(timmer);
                $('#proStatus').html('100%')
                setTimeout(function () {
                    ui_ctrl.hideLoading();
                }, 300);
                $('#screenFengMap').css('visibility', 'visible');
            }

            // 画导航线
            function drawNavLine(start, end) {
                if (start.fid == end.fid) {
                    highCurrentFloor();
                } else {
                    highMultiFloor();
                }

                var navi = new fengmap.FMNavigation({
                    locationMarkerUrl: map_config.res_dir + 'images/pointer.png',
                    locationMarkerSize: 40,
                    map: map,
                    followPosition: true,
                    followAngle: true,
                    tiltAngle: 80,
                    scaleLevel: 0,
                    lineStyle: {
                        lineType: fengmap.FMLineType.FMARROW,
                        lineWidth: 6
                    }
                });

                navi.setStartPoint({
                    x: start.x,
                    y: start.y,
                    groupID: start.fid,
                    url: map_config.res_dir + 'images/start.png',
                    size: 32
                })

                navi.setEndPoint({
                    x: end.x,
                    y: end.y,
                    groupID: end.fid,
                    url: map_config.res_dir + 'images/end.png',
                    size: 32
                })
                navi.drawNaviLine();
            }

            // 获取商户落位数据
            function getShopInfors(callback) {
                $.ajax({
                    url: '//mapapi.mallcoo.cn/TP/FP/PositionData?mid='+ $mid,
                    success: function (res) {
                        if (res.m == 1) {
                            callback(res.d)
                        } else {
                            highCurrentFloor();
                            console.log('获取数据失败')
                        }
                    }
                })
            }

            
            // 绑定事件
            function mapEventInit() {
                //放大
                $(document).on('click', '.zoomin_btn', function () {
                    scaleLevel = scaleLevel + 1;
                    map.mapScaleLevel = scaleLevel;
                })

                // 缩小
                $(document).on('click', '.zoomout_btn', function () {
                    scaleLevel = scaleLevel - 1;
                    map.mapScaleLevel = scaleLevel;
                })

                // 重置大小
                $(document).on('click', '.zoomorigion_btn', function () {
                    var level;
                    //B1和全部,默认缩小一级
                    if (map.visibleGroupIDs.length == (map.groupIDs.length - 1) || (map.visibleGroupIDs.length == 1 && map.visibleGroupIDs[0] == 2)) {
                        level = 19;
                    } else {
                        level = 20;
                    }
                    map.mapScaleLevel = level;
                    scaleLevel = level;
                })

                // 楼层切换
                $(document).on('click', '#floorList a', function () {
                    if ($(this).hasClass('cur')) return false;
                    clearMarker();
                    if (hasMarkFacility && !hasMarkPositon) {
                        $('#facilityList a').removeClass('cur');
                        hasMarkFacility = false;
                    }
                    if (hasMarkPositon) {
                        $('#facilityList a').removeClass('cur');
                        hasMarkPositon = false;
                    }
                    $(this).addClass('cur').siblings('a').removeClass('cur');
                    var idx = $(this).index(), fid = $(this).data('fid');
                    if (idx == 0) {
                        changeFid(fid, true);
                    } else {
                        changeFid(fid);
                    }
                })

                //设施切换
                $(document).on('click', '#facilityList a', function () {
                    var typeid = $(this).data('typeid');
                    $(this).addClass('cur').siblings('a').removeClass('cur');
                    if (markerGroup.length) {
                        clearMarker();
                    }
                    if (typeid != undefined) {
                        findFacility(typeid, function (results) {
                            if (results) {
                                for (var i = 0, len = results.length; i < len; i++) {
                                    var obj = {
                                        fid: results[i].groupID,
                                        x: results[i].mapCoord.x,
                                        y: results[i].mapCoord.y,
                                    }
                                    addMarker(obj, 'shop_high', false);
                                }
                            }
                        })
                        hasMarkFacility = true;
                    } else {
                        _this.MoveFirst = true;
                        hasMarkFacility = false;
                        $('#floorList a').each(function () {
                            if ($(this).data('fid') == startCoord.fid) {
                                $(this).trigger('click');
                                _this.MoveFirst = false;
                                hasMarkPositon = true;
                                var obj = {
                                    fid: startCoord.fid,
                                    x: startCoord.x,
                                    y: startCoord.y,
                                }
                                addMarker(obj, 'shop_high', true);
                            }
                        });
                    }
                })

                //输入
                //$('.searchbox input').click(function () {
                //    $('.mask').show();
                //    $('.pop_keypanel').show();
                //})

                ////关闭弹出按钮
                //$('.pop_keypanel .cancel').click(function () {
                //    $('.pop_keypanel').hide();
                //    $('.mask').hide();
                //})

                ////点击键盘
                //$('.pop_keypanel .item a').click(function () {
                //    var val = $(this).text();
                //    $('.searchbox input').val(val);
                //    $('.pop_keypanel').hide();
                //    $('.mask').hide();
                //    $('#facilityList a').removeClass('cur');
                //    map.removeLocationMarker(locationMarker);
                //    if (markerGroup.length) {
                //        clearMarker(); //清空标记点集合
                //    }
                //    findKeyWord(val, function (results) {
                //        var len = results.length;
                //        if (len == 0) return;
                //        for (var i = 0; i < len; i++) {
                //            findCoordination(results[i].FID, function (result) {
                //                var obj = {
                //                    fid: results.groupID,
                //                    x: results.mapCoord.x,
                //                    y: results.mapCoord.y,
                //                }
                //                addMarker(obj, 'shop_high', false);
                //            });
                //        }
                //    })
                //})
            }

            //地图居中
            function mapMoveToCenter(fid) {
                var coord_x, coord_y;

                switch (fid) {
                    case 1:
                        coord_x = 12691152.867621824;
                        coord_y = 2577347.442909251;
                        break;
                    case 2:
                        coord_x = 12691211.913478494;
                        coord_y = 2577385.633264136;
                        break;
                    case 3:
                        coord_x = 12691152.460933566;
                        coord_y = 2577347.832469363;
                        break;
                    case 4:
                        coord_x = 12691149.306037964;
                        coord_y = 2577349.851543081;
                        break;
                    case 5:
                        coord_x = 12691158.584813064;
                        coord_y = 2577351.9925699774;
                        break;
                    default: //多层
                        coord_x = 12691179.19;
                        coord_y = 2577363.24;
                        break;
                }

                map.moveTo({
                    x: coord_x,
                    y: coord_y,
                    groupID: fid || 3  //开启全部，默认聚焦到3楼
                })
            }

            //切换楼层
            function changeFid(fid, more) {
                var visibleAll = more || false;
                var level;

                if (visibleAll) {
                    //map.visibleGroupIDs = map.groupIDs;
                    map.visibleGroupIDs = [2,3,4,5] //B2不可见
                } else {
                    map.visibleGroupIDs = [fid];
                }

                if (fid == 2 || fid == undefined) {
                    level = 19;
                } else {
                    level = 20;
                }

                map.mapScaleLevel = {
                    level: level,
                    duration: 1
                }
                scaleLevel = level;

                map.focusGroupID = fid;
                mapMoveToCenter(fid);
                _this.siderBarTrans();
            }

            //查找关键字
            //function findKeyWord(keyword, callback) {
            //    var request = {
            //        nodeType: fengmap.FMNodeType.MODEL,
            //        keyword: keyword
            //    };
            //    fengmap.MapUtil.search(map, 'all', request, function (results) {
            //        callback(results);
            //    })
            //}

            //查找id
            function findCoordination(areaid, callback) {
                var searchReq = new fengmap.FMSearchRequest(fengmap.FMNodeType.MODEL);
                searchReq.FID(areaid);

                map.searchAnalyser.query(searchReq, function (request, result) {
                    var models = result[0];
                    callback(models);
                });
            }

            // 查询当前位置
            function findCurrentPosition(name, callback) {
                var request = {
                    nodeType: fengmap.FMNodeType.FACILITY,
                    name: name
                };
                map.search('all', request, function (results) {
                    var models = results;
                    if (models != null && models.length > 0) {
                        callback(models);
                    } else {
                        callback(null)
                    }
                });
            }

            // 查询公共设施
            function findFacility(typeId, callback) {
                var request = {
                    nodeType: fengmap.FMNodeType.FACILITY,
                    typeID: typeId
                };

                map.search('all', request, function (results) {
                    var models = results;
                    if (models != null && models.length > 0) {
                        callback(models);
                    } else {
                        callback(null)
                    }
                });
            }

            //清空标记点集合
            function clearMarker() {
                markerGroup.forEach(function (item) {
                    item.removeAll();
                })
            }

            //添加标记点
            function addMarker(obj, type, isJump) {
                var img = '';
                var layer = new fengmap.FMImageMarkerLayer();
                var group = map.getFMGroup(obj.fid);

                if (type == 'shop_high') {
                    img = 'redImageMarker.png';
                } else if (type == 'shop_result') {
                    img = 'blueImageMarker.png';
                }
                group.addLayer(layer);
                markerGroup.push(layer);
                if (obj.x && obj.y) {
                    var im = new fengmap.FMImageMarker({
                        x: obj.x,
                        y: obj.y,
                        height: 2,
                        url: map_config.res_dir + 'images/' + img,
                        size: 32,
                        callback: function () {
                            im.alwaysShow();
                            if (isJump) {
                                im.jump({
                                    times: 0,
                                    duration: 1,
                                    delay: 0.5,
                                    height: 10
                                });
                            }
                        }
                    });
                    layer.addMarker(im);
                }
            }
        })
    }
}