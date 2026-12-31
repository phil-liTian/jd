var infoLoad = {
	element:undefined, //容器
	ajaxUrl:'', //接口地址
	maxPage:0, //最大页码
	pageSize:5, //每页请求数量
	currentPage:1, //当前页
	loading:true, //是否可以加载 , true 可加载 , fasle 不可加载
	data:new Array(), //存放JSON 数据
	advance:100, //提前加载区域
	init:function(){ //初始化
		//this.getMaxPage();
		this.getJson();
		this.scrollEvent();
	},
	getMaxPage:function(){
		//ajax start
		
			//请求成功
			var data = {"maxPage":"10"};
			if(data.maxPage <= 0){
				//暂无数据
			}else{
				this.maxPage = data.maxPage;
				this.getJson();
			};
			
			//请求失败
			
			//网络异常
			
		//ajax end
	},
	getJson:function(){
		if(!this.loading){ return false; }; //表示之前请求未完成
		//进入方法设置不可加载防止二次请求
		this.loading = false;
		$('.loadon').html('<span></span>');
		
		// ajax start
		
			//this.ajaxUrl
			// 使用ajax替换 params 当作参数使用
			var params = {
				pageSize:this.pageSize,
				currentPage:this.currentPage
			};
			
			//请求成功
			this.data = [
				{
					"title":"橘子停车场",
					"url":"#1",
					"item1":"1天23小时45分钟",
					"item2":"20元",
					"item3":"2016-3-1  15:36",
					"status":"1" // 2 成功 1失败
				},
				{"title":"橘子停车场","url":"#1","item1":"1天23小时45分钟","item2":"20元","item3":"2016-3-1 15:36","status":"1"},
				{"title":"橘子停车场","url":"#1","item1":"1天23小时45分钟","item2":"20元","item3":"2016-3-1 15:36","status":"1"},
				{"title":"橘子停车场","url":"#1","item1":"1天23小时45分钟","item2":"20元","item3":"2016-3-1 15:36","status":"1"},
				{"title":"橘子停车场","url":"#1","item1":"1天23小时45分钟","item2":"20元","item3":"2016-3-1 15:36","status":"1"}
			];
			this.append();
			
			//请求失败
			
			//网络异常
			
		// ajax end
		
	},
	append:function(){//添加数据
		var html = '';
		for(var i=0;i<this.data.length;i++){
			html += '<div class="list-wrapper">';
				html += '<div class="list-title"><i class="icon-radio"></i>'+this.data[i].title+'</div>';
					html += '<div class="list-contents newList">';
						html += '<a href="'+this.data[i].url+'">';
							html += '<div class="list-cell-info">';
								html += '<p>停车时长：<strong>'+this.data[i].item1+'</strong></p>';
								html += '<p>停车费用：<strong>'+this.data[i].item2+'</strong></p>';
								html += '<p>支付时间：<strong>'+this.data[i].item3+'</strong></p>';
							html += '</div>';
							html += '<div class="list-cell-icon"><i class="icon-result '+(this.data[i].status == 1 ? 'item-1' : 'item-2')+'"></i></div>';
						html += '</a>';
					html += '</div>';
				html += '</div>';
			html += '</div>';
		};
		this.element.append(html);
		if(this.pageSize == this.data.length){ 
			this.currentPage++; this.loading = true; $('.loadon').html('');
			if(!(document.documentElement.clientHeight < document.body.offsetHeight-100)){
				this.getJson();
			};
		}else{
			$('.loadon').html('以上为全部');
		};

	},
	getPageHeight:function(){//获取页面总高度（总高度 = 卷去高度 + 可视区域高度）
		return document.documentElement.scrollHeight || document.body.scrollHeight ;
	},
	getScrollTop:function(){// 获取页面卷去的高度
		return document.documentElement.scrollTop || document.body.scrollTop;
	},
	getClientHeigth:function(){// 获取页面可视区域宽度
		return document.documentElement.clientHeight || document.body.clientHeight;
	},
	scrollEvent:function(){
		var that = this;
		window.addEventListener('scroll',function(){
			if(that.loading && that.getPageHeight() <= that.getClientHeigth()+that.getScrollTop()+that.advance){
				that.getJson();
			};
		},false);
	}
};