//(function($){
	/*
	@ paper : 纸模型
	@ scale : 盒子比例
	@ setText : 是否输入文字
	@ setLogo : 是否上传logo
	@ setBg : 是否上传背景
	*/
	var config = {
		paper:[
			{
				name:'A4',
				unit:'mm',
				scale:{w:210,h:297},
				QRscale:{w:28,h:28},
				LOGOscale:{w:28,h:10},
				TEXTscale:{w:35,h:15},
				times:1.3,
				templateTimes:5,
				template:[
					{
						name:'模板一',scale:{w:50,h:70,s:3},
						QRtop:14,
						TEXTtop:47,
						type:[
							{setText:true,setLogo:false,setBg:false}
						],
					},
					{
						name:'模板二',scale:{w:50,h:90,s:3},
						LOGOtop:10,
						QRtop:30,
						TEXTtop:67,
						BGurl:'tem3.png',
						type:[
							{setText:true,setLogo:true,setBg:false},
							{setText:false,setLogo:false,setBg:true}
						],
					},
					{
						name:'模板三',scale:{w:68,h:140,s:3},
						QRtop:36.6,
						BGurl:'tem4.png',
						type:[
							{setText:false,setLogo:false,setBg:true}
						],
					}
				]
			}
		],
		path:'',
		selected:null,
		option:null,
		setTextTip:'不超过30字，居中显示',
		json:{
			setText:null,
			setLogo:null,
			setBg:null
		}
	};

	var tools = {
		paper:config.paper[0], //暂时不考虑不同类型的纸
		init:function(){//初始化
			this.getTemplate();
			var stage1After = $('#print-stage1After'),
				stage2After = $('#print-stage2After'),
				stage3After = $('#print-stage3After'),
				tab = $('.print-tab'),
				content = $('.print-content'),
				className = 'active',
				that = this;
				
			$('.print-stage1').on('click',' .print-templateContent',function(){
				$('.print-stage1 .print-templateContent').removeClass(className);
				$(this).addClass(className);
				config.selected = $(this).attr('data-count');
				stage1After.addClass(className);
			});
			
			$('.print-stage2').on('click',' .print-templateContent',function(){
				$('.print-stage2 .print-templateContent').removeClass(className);
				$(this).addClass(className);
				config.option = $(this).attr('data-count');
				stage2After.addClass(className);
			});
			
			stage1After.click(function(){//选择纸张样式 下一步
				if($(this).hasClass('active')){
					tab.removeClass(className).eq(1).addClass(className);
					content.hide().eq(1).show();
					that.getTemplateDetail('.print-stage2');
				}
			});
			
			$('#print-stage2Before').click(function(){//选择模版 上一步
				tab.removeClass(className).eq(0).addClass(className);
				content.hide().eq(0).show();
			});
			
			stage2After.click(function(){//选择模版 下一步
				if($(this).hasClass('active')){
					tab.removeClass(className).eq(2).addClass(className);
					content.hide().eq(2).show();
					that.getTemplateDetail('.print-stage3',config.option);
				}
			});
			
			$('#print-stage3Before').click(function(){//设置模板内容 上一步
				tab.removeClass(className).eq(1).addClass(className);
				content.hide().eq(1).show();
				config.json = {setText:null,setLogo:null,setBg:null};
				that.submitCheck();
			});
			
			$('.print-stage3').on('focus',' .setText textarea',function(){
				$(this).css('display','block');
			}).on('blur',' .setText textarea',function(){
				var val = $.trim($(this).val());
				$(this).next().text(val||config.setTextTip);
				$(this).val(val);
				$(this).css('display','');
				config.json.setText = val || null;
				that.submitCheck();
			});
			
			$('.print-stage3').on('change',' input[name="filePhotoBox"]',function(e){
				e = e || window.event;
				var files = this.files;
				var img = $(this).next();
				var has = $(this).hasClass('fileBg');
				var thats = $(this);
				if(files[0].type.indexOf('image') == -1){alert('上传格式有误');return false;}
				for(var i = 0, f; f = files[i]; i++) {
					var reader = new FileReader();
					reader.onload = (function(file) {
						return function(e) {
							if(has){
								thats.parent().css({'background':'url('+this.result+')','background-size':'100% 100%'}); config.json.setBg = this.result;
							}else{
								img.attr('src',this.result); config.json.setLogo = this.result;
							}
							that.submitCheck();
						};
					})(f);
					//读取文件内容
					reader.readAsDataURL(f);
				}
			});
			
			$('#print-template').click(function(){//预览
				if(!$(this).hasClass('active')){return false;}
				$('body').addClass('showTemplate');
				that.setTemplate();
			});
			
			$('#template').on('click',' #template_close',function(){//关闭预览
				$('body').removeClass('showTemplate');
			});
			
			$('#print-submit').click(function(){//提交
				if($(this).hasClass('active')){
					//console.log(config.paper[0].template[config.selected])
					//console.log(config.paper[0].template[config.selected].type[config.option])
					//console.log(config.json)
				}
			});
		},
		getTemplate:function(){//获取纸张模板
			for(var key in this.paper.template){
				var boxW = this.paper.scale.w,
					boxH = this.paper.scale.h,
					unit = this.paper.unit,
					times = this.paper.times,
					inBoxW = this.paper.template[key].scale.w,
					inBoxH = this.paper.template[key].scale.h,
					inBoxS = this.paper.template[key].scale.s,
					width = inBoxW / boxW * 100,
					height = inBoxH / boxH * 100,
					mr = inBoxS / boxW * 100,
					mb = inBoxS / boxH * 100,
					xLen = parseInt((boxW+3) / inBoxW,10),
					yLen = parseInt((boxH+3) / inBoxH,10),
					str = '<div class="print-template">' +
					'<div class="print-templateTitle">'+inBoxW+'*'+inBoxH+unit+'</div>' +
					'<div class="print-templateContent" data-count="'+key+'">' +
					'<div style="display:inline-block;width:'+boxW*times+'px;height:'+boxH*times+'px;">';
				for(var i=0 , len = xLen * yLen ; i<len ; i++){
					str += '<div style="width:'+width+'%;height:'+height+'%;'+((i+1)%xLen == 0 ? 'margin:0 0 '+mb+'% 0;' : 'margin:0 '+mr+'% '+mb+'% 0;')+'"></div>';
				}
				str += '</div></div></div>';
				$('.print-stage1').append(str)
			}
		},
		getTemplateDetail:function(stageName,option){
			$(stageName).html('')
			var QRscale = this.paper.QRscale,
				LOGOscale = this.paper.LOGOscale,
				TEXTscale = this.paper.TEXTscale,
				templateTimes = this.paper.templateTimes,
				unit = this.paper.unit,
				template =  this.paper.template[config.selected],
				type =  template.type,
				inBoxW =  template.scale.w,
				inBoxH =  template.scale.h,
				QRtop =  template.QRtop,
				QRwidth = QRscale.w/inBoxW*100,
				QRheight = QRscale.h/inBoxH*100,
				LOGOtop =  template.LOGOtop,
				LOGOwidth = LOGOscale.w/inBoxW*100,
				LOGOheight = LOGOscale.h/inBoxH*100,
				TEXTtop =  template.TEXTtop,
				TEXTwidth = TEXTscale.w/inBoxW*100,
				TEXTheight = TEXTscale.h/inBoxH*100,
				str = '';
				if(option){type = [type[option]];}
				
			for(var key in type){
				str += '<div class="print-template">' +
				'<div class="print-templateTitle">'+inBoxW+'*'+inBoxH+unit+'</div>' +
				'<div class="print-templateContent '+(!option && type.length == 1 ? 'active' : '')+' '+(option? 'setObject' : '')+'" data-count="'+key+'">' +
				'<div style="display:inline-block;width:'+inBoxW*templateTimes+'px;height:'+inBoxH*templateTimes+'px;'+(type[key].setBg ? ('background:url('+(config.json.setBg||template.BGurl)+');background-size: 100% 100%;') : '')+'" '+(config.json.setBg ? 'data-myTip="点击上传图片"' : '')+'>' +
				'<div style="position:absolute;top:'+QRtop/inBoxH*100+'%;left:50%;width:'+QRwidth+'%;height:'+QRheight+'%;margin-left:-'+QRwidth/2+'%;"><img src="'+config.path+'qr.png" width="100%" alt="" /></div>';
				if(type[key].setText){
					str += '<div class="setText" data-myTip="点击输入文字" style="position:absolute;top:'+TEXTtop/inBoxH*100+'%;left:50%;width:'+TEXTwidth+'%;height:'+TEXTheight+'%;margin-left:-'+TEXTwidth/2+'%">' +
					'<textarea name="" id="" cols="3" rows="10" maxlength="30" placeholder="点击录入文本" value="'+(config.json.setText ? config.json.setText : '')+'"></textarea>' +
					'<span>'+(config.json.setText ? config.json.setText : config.setTextTip)+'</span></div>';
				}
				if(type[key].setLogo){
					str += '<div class="setLogo"  data-myTip="点击上传图片"  style="position:absolute;top:'+LOGOtop/inBoxH*100+'%;left:50%;width:'+LOGOwidth+'%;height:'+LOGOheight+'%;margin-left:-'+LOGOwidth/2+'%;">' +
					'<input type="file" name="filePhotoBox" class="" accept="image/*">' +
					'<img src="'+(config.json.setLogo ? config.json.setLogo : config.path+'logo.png')+'" width="100%" height="100%" alt="" />' +
					'</div>';
				}
				
				if(type[key].setBg){ str += '<input type="file" name="filePhotoBox" class="fileBg" accept="image/*">'; }
				str += '</div></div></div>';
			}
			if(option){
				str += '<div class="templateTimes-tip">' +
					'<h3>设置模板内容规则</h3>' +
						'<h4>二维码</h4>' +
						'<p>二维码系统自动生成，无需上传</p>' +
						'<p>二维码比例：<span class="theme">'+QRscale.w+'*'+QRscale.h+'</span>，二维码坐标：<span class="theme"> X ：居中 , Y ：'+template.QRtop+'</span></p>';
					if(type[key].setText){
						str += '<h4>输入文本内容</h4>' +
							'<p>在左侧文本框区域，输入文字</p>' +
							'<p>文本内容：<span class="theme">不超过30字，居中显示</span>，文本区域：<span class="theme">'+TEXTscale.w+'*'+TEXTscale.h+'</span>，文本坐标：<span class="theme"> X ：居中 , Y ：'+template.TEXTtop+'</span></p>';
					}
					if(type[key].setLogo){
						str += '<h4>上传图片</h4>' +
							'<p>在左侧灰色区域，点击上传图片</p>' +
							'<p>图片比例：<span class="theme">'+LOGOscale.w+'*'+LOGOscale.h+'</span>，图片坐标：<span class="theme"> X ：居中 , Y ：'+template.LOGOtop+'</span></p>';
					}
					if(type[key].setBg){
						str += '<h4>上传图片</h4>' +
							'<p>在左侧除二维码以外的区域，可点击上传图片</p>' +
							'<p>图片比例：<span class="theme">'+inBoxW+'*'+inBoxH+'</span></p>';
					}
				str +='</div>';
			}
			
			$(stageName).append(str);
			if(!option && type.length == 1){ 
				$('#print-stage2After').addClass('active');
				config.option = '0';
			}
		},
		setTemplate:function(){//添加预览效果
			var selected =config.selected,
				option =config.option,
				json =config.json,
				boxW = this.paper.scale.w,
				boxH = this.paper.scale.h,
				unit = this.paper.unit,
				times = this.paper.times,
				inBoxW = this.paper.template[selected].scale.w,
				inBoxH = this.paper.template[selected].scale.h,
				inBoxS = this.paper.template[selected].scale.s,
				width = inBoxW / boxW * 100,
				height = inBoxH / boxH * 100,
				mr = inBoxS / boxW * 100,
				mb = inBoxS / boxH * 100,
				xLen = parseInt((boxW+3) / inBoxW,10),
				yLen = parseInt((boxH+3) / inBoxH,10),

				QRscale = this.paper.QRscale,
				LOGOscale = this.paper.LOGOscale,
				TEXTscale = this.paper.TEXTscale,
				template =  this.paper.template[selected],
				type =  template.type[option],
				QRtop =  template.QRtop,
				LOGOtop =  template.LOGOtop,
				TEXTtop =  template.TEXTtop,
				str = '<div style="width:'+(boxW+inBoxS)+unit+';height:'+(boxH+inBoxS)+unit+';font-family:\'Microsoft Yahei\',Arial,sans-serif;font-size:12px;text-align:center;">';
				
				for(var i=0 , len = xLen * yLen ; i<len ; i++){
					str += '<div style="float:left;position:relative;width:'+inBoxW+unit+';height:'+inBoxH+unit+';'+(type.setBg ? 'background:url('+config.json.setBg+');background-size:100% 100%;' : '')+'">' +
								(type.setLogo ? '<div style="position:absolute;top:'+LOGOtop+unit+';left:50%;width:'+LOGOscale.w+unit+';height:'+LOGOscale.h+unit+';margin-left:-'+LOGOscale.w/2+unit+';"><img src="'+config.json.setLogo+'" width="100%" height="100%" alt="" /></div>' : '') +
								'<div style="position:absolute;top:'+QRtop+unit+';left:50%;width:'+QRscale.w+unit+';height:'+QRscale.h+unit+';margin-left:-'+QRscale.w/2+unit+';"><img src="'+config.path+'qr.png" width="100%" alt="" /></div>' +
								(type.setText ? '<div style="position:absolute;top:'+TEXTtop+unit+';left:50%;width:'+TEXTscale.w+unit+';height:'+TEXTscale.h+unit+';margin-left:-'+TEXTscale.w/2+unit+';word-break: break-all;">'+config.json.setText+'</div>' : '') +
								'<div style="position:absolute;bottom:1%;left:50%;width: 120%;margin-left: -60%;transform: scale(0.8);">券打印，猫酷商场大门口，12345678901</div>' +
							'</div>' +
							'<div style="float:left;position:relative;width:'+inBoxS+unit+';height:'+(inBoxH+inBoxS)+unit+';text-align:center;"><div style="display:inline-block;width:0;height:100%;border-right:1px dashed #f1f1f1;"></div></div>' +
							((i+1)%xLen == 0 ? '<div style="float:left;position:relative;width:100%;height:'+inBoxS+unit+';margin-top:-'+inBoxS+unit+';font-size:0;line-height:'+inBoxS+unit+';"><div style="display:inline-block;width:100%;height:0;border-bottom:1px dashed #f1f1f1;"></div></div>' : '');
				}
				str += '</div><i class="glyphicon glyphicon-remove" id="template_close"></i>';
			$('#template').html(str);
		},
		submitCheck:function(){//提交数据验证
			var errorCount = 0;
			if(config.paper[0].template[config.selected].type[config.option].setText && config.json.setText == null){ errorCount++; }
			if(config.paper[0].template[config.selected].type[config.option].setLogo && config.json.setLogo == null){ errorCount++; }
			if(config.paper[0].template[config.selected].type[config.option].setBg && config.json.setBg == null){ errorCount++; }
			if(errorCount == 0){
				$('#print-submit,#print-template').addClass('active');
			}else{
				$('#print-submit,#print-template').removeClass('active');
			}
		}
	};

	
//})(window.jQuery);