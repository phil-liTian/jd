# 项目楼层平面图
FloorPlan =
    #操作模式 1: 商铺位置编辑  2：铺位门口编辑 3：铺位号编辑 4：cxy中心点标注
    mode: 1
    doorNoColor: 'green'
    #当前操作地图区域ID
    mapAreaID: 0
    #当前操作商家ID
    shopID: 0
    #地图区域列表
    mapAreaList:[]
    #入驻商家列表
    shopList:[]
    #停车场车位列表
    parkingList:[]
    #iframe文档元素
    iframe: $('#iframeSVG')[0].contentDocument
    #iframe中svg比例
    level: 1
    #项目ID
    mallID: $('#mallID').val()
    #初始化方法
    init: -> 
        @getFloorPlan()

        $('#mode a').click (e)=>
            @mode = parseInt($(e.target).closest('li').attr('data-mode'))
            @initMarker()

        $('#floor a').click (e)=>
            @getFloorPlan(e.target)

        $('#iframeSVG').on 'load', =>
            @iframe = $('#iframeSVG')[0].contentDocument
            @setIcons()
            @initMarker()

        $('#btnShopDetails').click =>
            window.open '/Shop/EditBasicInfo?shopID='+@shopID

        $('#btnEditShop').click => 
            @showModal1()
        $('#btnDelShop').click => 
            @delShop()
        $('#btnSaveShop').click => 
            @saveShop()
        $('#btnSaveDoorNo').click => 
            @saveDoorNo()
        $('#btnSaveParkingNo').click => 
            @saveParkingNo()

        $("#shopID1").select2
            placeholder: "请选择商户"
            minimumInputLength: 1
            ajax: 
                type: "POST"
                url:SiteDomain_Current+ "/MallFP/GetShopList"
                dataType: 'json'
                data: (term, page)=>
                    mallid: @mallID
                    name: term
                    limit: 10
                    isNormal: false
                results: (data, page) ->
                    results: data.shops
            id: (obj) -> obj.ID
            formatResult: (shop) -> 
                folder = "mc"
                markup = "<table class='movie-result'><tr>
                    <td valign='top'><h5 style='margin-left:5px;'>" + '['+shop.Floor+'层] '+shop.Name + "</h5>
                    </td></tr></table>"
                markup
            formatSelection: (shop) => 
                App.blockUI $('.modal-content'), false
                $.ajax
                    type: "POST"
                    data: 'shopid':shop.ID, 'mallID': @mallID
                    url: SiteDomain_Current+ "/MallFP/CheckShopLoc"
                    success: (res) ->
                        App.unblockUI $('.modal-content')
                        if res? and res.success
                            $('#shopExist').val res.isExist
                        else
                            App.showTips "操作失败，请重试!"
                    error: (res) ->
                        App.showTips "操作失败，请重试!"
                        App.unblockUI $('.modal-content')
                        
                $('#shopName1').val shop.Name
                '['+shop.Floor+'层] '+shop.Name
            dropdownCssClass: "bigdrop"
            escapeMarkup: (m) -> m

        #$(window).on 'beforeunload', (e)->
        #    msg = '确定要离开当前页面？请确保数据保存以免发生数据丢失'

        window.fp = FloorPlan
    

    #获取项目楼层平面图
    getFloorPlan: (e)->
        floorID = if e? then $(e).closest('li').attr('data-id') else $("#floor > .active").attr('data-id')
        if floorID?
            App.blockUI $('.portlet-body'), false
            $('#iframeSVG').attr 'src', '/mall/GetFloorPlan?mallid='+@mallID+'&floorid='+floorID


    #在平面图上标注商家
    initMarker: ->
        App.blockUI $('.portlet-body'), false

        floorID = $("#floor > .active").attr('data-id')
        @level = $('#iframeSVG')[0].contentWindow.level
        $('text,.doorno', @iframe).remove()

        $.ajax 
            type: "POST"
            data:
                'mallID': @mallID
                'floorID': floorID
            url: SiteDomain_Current+ "/MallFP/GetFloorData"
            success: (res) =>
                App.unblockUI $('.portlet-body')

                if res? and res.success
                    @shopList = res.shopList
                    @mapAreaList = res.mapAreaList
                    @parkingList = res.parkingList

                    for area in $('._area_merchant', @iframe)
                        $area = $(area)
                        shop = null
                        for d in @shopList when d.MapAreaID is $area.attr 'id'
                            shop = d
                            break

                        for d in @mapAreaList when d.ID is $area.attr 'id'
                            doorNo = d.DoorNo
                            doorLoc = d.DoorLoc
                            break

                        if shop?
                            if @mode is 3
                                @setText $area, shop.ID, doorNo, null, @doorNoColor
                            else 
                                @setText $area, shop.ID, shop.Name
                        else
                            @setText $area, null, doorNo, null, @doorNoColor
                        
                        if @mode is 2
                            @setDoorLoc $area.attr('id'), doorLoc

                    if @mode is 3
                        for area in $('._area_parking', @iframe)
                            $area = $(area)
                            for d in @parkingList when d.MapAreaID is $area.attr 'id'
                                @setText $area, null, d.ParkingNo, null
                                break

                    if @mode is 4
                        for area in $('._area_parking,._area_merchant', @iframe)
                            $area = $(area)
                            scxy = $area.attr('cxy')
                            if scxy?
                                cxy = {X: parseFloat(scxy.split(',')[0]), Y: parseFloat(scxy.split(',')[1])}
                                @setMapAreaCxy $area.attr('id'), cxy

                    $('#iframeSVG')[0].contentWindow.showAllMarkers(@iframe)
            
            error: (res) ->
                App.showTips "数据获取失败，请重试!"
                App.unblockUI $('.portlet-body')     
    

    #标注地图区域门口位置                
    setDoorLoc: (mapareaid, loc)->
        if loc? and loc.X isnt 0 and loc.Y isnt 0
            zoom = $('#iframeSVG')[0].contentWindow.zoomvalue

            circle = @iframe.createElementNS 'http://www.w3.org/2000/svg', 'circle'
            $circle = $(circle)   
            $circle.attr 'cx', loc.X
            $circle.attr 'cy', loc.Y
            $circle.attr 'r', 6 * @level / zoom
            $circle.attr 'fill', 'yellow'  
            $circle.attr 'stroke', '#333333'  
            $circle.attr 'stroke-width', 1 * @level / zoom
            $circle.attr 'cursor', 'pointer'  
            $circle.attr 'mapareaid', mapareaid 
            $circle.attr 'class', 'doorno'
        
            $('#viewport', @iframe).append $circle    
                           

    #清理铺位门口位置            
    clearDoorLoc: (mapareaid)->
        circle = $('.doorno[mapareaid="'+mapareaid+'"]', @iframe)
        if circle[0]?
            circle.remove()


    #标注地图区域cxy中心点位置                
    setMapAreaCxy: (mapareaid, loc)->
        if loc? and loc.X isnt 0 and loc.Y isnt 0
            zoom = $('#iframeSVG')[0].contentWindow.zoomvalue

            circle = @iframe.createElementNS 'http://www.w3.org/2000/svg', 'circle'
            $circle = $(circle)   
            $circle.attr 'cx', loc.X
            $circle.attr 'cy', loc.Y
            $circle.attr 'r', 6 * @level / zoom
            $circle.attr 'fill', 'yellow'  
            $circle.attr 'stroke', '#333333'  
            $circle.attr 'stroke-width', 1 * @level / zoom
            #$circle.attr 'cursor', 'pointer'  
            $circle.attr 'mapareaid', mapareaid 
            $circle.attr 'class', 'doorno'
        
            $('#viewport', @iframe).append $circle    
     

    #清理地图区域cxy中心点位置            
    clearMapAreaCxy: (mapareaid)->
        circle = $('.doorno[mapareaid="'+mapareaid+'"]', @iframe)
        if circle[0]?
            circle.remove()                      


    #标注地图公共区域图标
    setIcons: ()->
        index = 0
        for area in $('g[class^="_area_"][class!="_area_merchant"][class!="_area_parking"][class!="_area_blocked"][class!="_area_background"][class!="_area_unaccessible"]', @iframe)
            index++
            area = $(area)
            area.attr('id', 'icon_'+index)

            icon = area.attr('class').replace '_area_', ''
            {x, y} = @getAreaCenter(area)
            img = @iframe.createElementNS 'http://www.w3.org/2000/svg', 'image'
            img.setAttributeNS 'http://www.w3.org/1999/xlink', 'href', '/assets/img/svg/'+icon+'.png'
            $img = $(img)
            $img.attr 'x', x - (20/2) * @level
            $img.attr 'y', y - (20/2) * @level
            $img.attr 'cx', x
            $img.attr 'cy', y
            $img.attr 'mapareaid', area.attr('id')
            $img.css 'visibility', 'hidden' 

            $('#viewport', @iframe).append $img


    #标注地图区域文本
    setText: ($area, shopID, shopName, bgColor, txtColor)->
        if $area[0]?
            if @mode isnt 4
                $('text[mapareaid="'+$area.attr('id')+'"]', @iframe).remove()

                {x, y} = @getAreaCenter($area)
                text = @iframe.createElementNS 'http://www.w3.org/2000/svg', 'text'
                $text = $(text)
                $text.attr 'x', x
                $text.attr 'y', y + (6 / 2) * @level
                $text.attr 'mapareaid', $area.attr 'id'  
                $text.attr 'shopid', shopID
                $text.attr 'length', shopName.getBytesLength()
                $text.attr 'text-anchor', 'middle' 
                $text.text shopName
                #$text.css 'filter', 'url(#shadow)'
                $text.attr 'class', 'link' if @mode isnt 2
            
                if txtColor?
                    $text.attr 'fill', txtColor  
            
                tspan = @iframe.createElementNS 'http://www.w3.org/2000/svg', 'tspan'
                $tspan = $(tspan)
                $tspan.attr 'class', 'dot'
                $tspan.text '.'
                $text.prepend $tspan
                $('#viewport', @iframe).append $text
                  
            $areaChild = $area.children().eq(0)
            if bgColor?
                $areaChild.attr('fill', bgColor)  

            if @mode is 2
                $areaChild.unbind()
                $areaChild.hover(
                    (e)=> 
                        $areaChild.attr('class', 'shadow')
                    (e)=> 
                        $areaChild.removeAttr('class')
                ).click (e)=>
                    if $('#iframeSVG')[0].contentWindow.moveflag is false
                        App.blockUI $('.portlet-body'), false

                        mapareaid = $areaChild.parent().attr('id')
                        {x, y} = $('#iframeSVG')[0].contentWindow.getSVGPoint(e.clientX, e.clientY)

                        for d in @mapAreaList when d.ID is mapareaid
                            doorNo = d.DoorNo

                        $.ajax 
                            type: "POST"
                            data:
                                'mallID': @mallID
                                'floorID': $("#floor > .active").attr('data-id')
                                'shopID': shopID
                                'mapAreaID': mapareaid
                                'doorNo': doorNo
                                'x': x
                                'y': y
                            url: SiteDomain_Current+ "/MallFP/SaveDoorLoc"
                            success: (res) =>
                                App.unblockUI $('.portlet-body')

                                if res? and res.success
                                    @clearDoorLoc mapareaid
                                    @setDoorLoc(mapareaid, {X:x, Y:y})                           
                                else
                                    App.showTips "操作失败，请重试!"  
                            error: (res) ->
                                App.showTips "操作失败，请重试!"
                                App.unblockUI $('.modal-content')
            else if @mode is 4
                $areaChild.unbind()
                $areaChild.hover(
                    (e)=> 
                        $areaChild.attr('class', 'shadow')
                    (e)=> 
                        $areaChild.removeAttr('class')
                ).click (e)=>
                    if $('#iframeSVG')[0].contentWindow.moveflag is false 
                        App.blockUI $('.portlet-body'), false

                        mapareaid = $areaChild.parent().attr('id')
                        {x, y} = $('#iframeSVG')[0].contentWindow.getSVGPoint(e.clientX, e.clientY)

                        $.ajax 
                            type: "POST"
                            data:
                                'mallID': @mallID
                                'floorID': $("#floor > .active").attr('data-id')
                                'mapAreaID': mapareaid
                                'x': x
                                'y': y
                            url: SiteDomain_Current+ "/MallFP/SaveMapAreaCxy"
                            success: (res) =>
                                App.unblockUI $('.portlet-body')

                                if res? and res.success
                                    @clearMapAreaCxy mapareaid
                                    @setMapAreaCxy(mapareaid, {X:x, Y:y})     
                                    $('#'+mapareaid, @iframe).attr("cxy", x+","+y)                      
                                else
                                    App.showTips "操作失败，请重试!"  
                            error: (res) ->
                                App.showTips "操作失败，请重试!"
                                App.unblockUI $('.modal-content')
            else
                $areaChild.unbind()

            if @mode is 1
                $text.click =>
                    if $('#iframeSVG')[0].contentWindow.moveflag is true
                        return

                    @shopID = $text.attr 'shopid'
                    @mapAreaID = $text.attr 'mapareaid'

                    if @shopID?
                        $.ajax 
                            type: "POST"
                            data:
                                'id': @shopID
                            url:SiteDomain_Current+ "/MallFP/GetShop"
                            success: (res) =>
                                App.unblockUI $('.portlet-body')
                                if res? and res.success
                                    @showModal res.data    
                                else
                                    App.showTips "操作失败，请重试!"    
                            error: (res) ->
                                App.showTips "操作失败，请重试!"
                                App.unblockUI $('.portlet-body')
                    else
                        @showModal1()     
            else if @mode is 3
                $text.click =>
                    if $('#iframeSVG')[0].contentWindow.moveflag is true
                        return

                    @shopID = $text.attr 'shopid'
                    @mapAreaID = $text.attr 'mapareaid'

                    #商铺铺位
                    if $('#'+@mapAreaID, @iframe).attr('class') is '_area_merchant'   
                        for d in @mapAreaList when d.ID is @mapAreaID
                            $('#doorNo1').val(d.DoorNo)
                            break
                        @showModal2()   
                    #停车场车位
                    if $('#'+@mapAreaID, @iframe).attr('class') is '_area_parking'
                        for d in @parkingList when d.MapAreaID is @mapAreaID
                            $('#area').val(d.Area)
                            $('#parkingNo').val(d.ParkingNo)
                            break
                        @showModal3()                                               


    #清理对应的地图区域            
    clearMapArea: (mapAreaID)->
        area = $('#'+mapAreaID, @iframe)
        if area?
            area.children().eq(0).attr('fill', '#ffffff')
            $('text[mapareaid="'+mapAreaID+'"]', @iframe).remove()

            for d in @mapAreaList when d.ID is mapAreaID
                @setText area, null, d.DoorNo, null, @doorNoColor
                break


    #得到区域中心点
    getAreaCenter: ($area)->
        if $area.attr('cxy')? and $area.attr('cxy') isnt ''
            [cx, cy] = $area.attr('cxy').split ','
        else if $area.attr('textBox')? and $area.attr('textBox') isnt ''
            [x1, y1, x2, y2] = $area.attr('textBox').split ' '
            cx = (parseFloat(x1)+parseFloat(x2))/2
            cy = (parseFloat(y1)+parseFloat(y2))/2
        else if $area.attr('textbox')? and $area.attr('textbox') isnt ''
            [x1, y1, x2, y2] = $area.attr('textbox').split ' '
            cx = (parseFloat(x1)+parseFloat(x2))/2
            cy = (parseFloat(y1)+parseFloat(y2))/2
        else 
            rect = $area.find('rect')
            if rect[0]?
                [x1, y1, x2, y2] = 
                    [rect.attr('x'), 
                    rect.attr('y'),
                    parseFloat(rect.attr('x'))+parseFloat(rect.attr('width')), 
                    parseFloat(rect.attr('y'))+parseFloat(rect.attr('height'))]
                cx = (parseFloat(x1)+parseFloat(x2))/2
                cy = (parseFloat(y1)+parseFloat(y2))/2
            else
                {x, y, width, height} = $area.children().eq(0)[0].getBBox()
                cx = x + width / 2
                cy = y+ height / 2

        x:parseFloat(cx), y:parseFloat(cy)


    #显示弹窗(商户信息)
    showModal:(shop) ->
        $('#doorNo').html shop.doorNo
        $('#shopName').html shop.name
        $('#opStatus').html shop.opStatus
        $('#status').html shop.status
        
        $('#shopModal').modal 'show'


    #显示弹窗1(变更商户)
    showModal1: ->
        $('#shopModal').modal 'hide'
        $('#shopModal1').modal 'show'
        $('#shopID1').select2('val', '')
        $('#shopExist').val(null)


    #显示弹窗2(修改铺位号)
    showModal2: ->
        $('#shopModal2').modal 'show'
    
    #显示弹窗3(修改车位编号)
    showModal3: ->
        $('#shopModal3').modal 'show'


    #保存变更入驻商户
    saveShop: ->
        if $('#shopID1').val() is ''
            alert '请先选择待入驻商户'
            return

        removeLoc = $('#ckbRemove').attr('checked')?

        if ($('#shopExist').val() is 'true' and (!removeLoc or  confirm '商户【'+$('#shopName1').val()+'】在本项目中已落位,确认继续变更？')) or $('#shopExist').val() isnt 'true'
            App.blockUI $('.modal-content'), false

            for d in @mapAreaList when d.ID is @mapAreaID
                doorNo = d.DoorNo
                break

            $.ajax 
                type: "POST"
                data:
                    'mallID': @mallID
                    'floorID': $("#floor > .active").attr('data-id')
                    'floor': $("#floor > .active").attr('data-text')
                    'mapAreaID': @mapAreaID
                    'doorNo': doorNo
                    'oshopid': @shopID
                    'shopid': $('#shopID1').val()
                    'shopname': $('#shopName1').val()
                    'removeOldLoc': removeLoc
                url: SiteDomain_Current+ "/MallFP//SaveShopLoc"
                success: (res) =>
                    App.unblockUI $('.modal-content')

                    if res? and res.success
                        $('#shopModal1').modal 'hide'
                        shopID1 = $('#shopID1').val()
                        @setText $('#'+@mapAreaID, @iframe), shopID1, $('#shopName1').val(), res.color
                        #@clearMapArea(@mapAreaID) if removeLoc 
                        $('#iframeSVG')[0].contentWindow.showAllMarkers(@iframe)
                        
                    else
                        App.showTips "操作失败，请重试!"  
                error: (res) ->
                    App.showTips "操作失败，请重试!"
                    App.unblockUI $('.modal-content')
    
               
    #删除入驻商户
    delShop: ->
        if confirm '确认移除入驻商户【'+$("#shopName").html()+'】?'
            App.blockUI $('.modal-content'), false

            $.ajax 
                type: "POST"
                data:
                    'mallID': @mallID
                    'floorID': $("#floor > .active").attr('data-id')
                    'mapAreaID': @mapAreaID
                    'shopID': @shopID
                url: SiteDomain_Current+ "/MallFP/DelShopLoc"
                success: (res) =>
                    App.unblockUI $('.modal-content')
                    if res? and res.success
                        $('#shopModal').modal 'hide'
                        @clearMapArea(@mapAreaID)
                        $('#iframeSVG')[0].contentWindow.showAllMarkers(@iframe)
                    else
                        App.showTips "操作失败，请重试!"  
                error: (res) ->
                    App.showTips "操作失败，请重试!"
                    App.unblockUI $('.modal-content')                        


    #保存铺位号
    saveDoorNo: ->
        if $('#doorNo1').val() is ''
            alert '请填写铺位号'
            return

        App.blockUI $('.modal-content'), false

        $.ajax 
            type: "POST"
            data:
                'mallID': @mallID
                'floorID': $("#floor > .active").attr('data-id')
                'mapAreaID': @mapAreaID
                'doorNo': $('#doorNo1').val()
                'shopOrginId': @shopID
            url: SiteDomain_Current+ "/MallFP/SaveDoorNo"
            success: (res) =>
                App.unblockUI $('.modal-content')

                if res? and res.success
                    $('#shopModal2').modal 'hide'
                    @setText $('#'+@mapAreaID, @iframe), @shopID, $('#doorNo1').val(), null, @doorNoColor                             
                    $('#iframeSVG')[0].contentWindow.showAllMarkers(@iframe)
                else
                    App.showTips "操作失败，请重试!"  
            error: (res) ->
                App.showTips "操作失败，请重试!"
                App.unblockUI $('.modal-content')  

                
    #保存停车场车位号
    saveParkingNo: ->
        if $('#parkingNo').val() is ''
            alert '请填写停车场车位编号'
            return

        App.blockUI $('.modal-content'), false

        $.ajax 
            type: "POST"
            data:
                'mallID': @mallID
                'floorID': $("#floor > .active").attr('data-id')
                'mapAreaID': @mapAreaID
                'parkingNo': $('#parkingNo').val()
                'area': $('#area').val()
            url: SiteDomain_Current+ "/MallFP/SaveParkingNo"
            success: (res) =>
                App.unblockUI $('.modal-content')

                if res? and res.success
                    $('#shopModal3').modal 'hide'
                    @setText $('#'+@mapAreaID, @iframe), null, $('#parkingNo').val()                             
                    $('#iframeSVG')[0].contentWindow.showAllMarkers(@iframe)
                else
                    App.showTips "操作失败，请重试!"  
            error: (res) ->
                App.showTips "操作失败，请重试!"
                App.unblockUI $('.modal-content')  
     

FloorPlan.init()