// code: icon编号
// url: 图标地址
// type: 1: 晴 2: 多云 3: 阴天 4: 雨天 5: 雪天 6: 其他
// isBad: 是否为恶劣天气

export const weatherMap = {
	晴天: {
		code: 1,
		url: 'https://i1.mallcoo.cn/sp_mall/8807c840-b295-4cf8-8809-b0df4d324908.png',
		url1: 'https://i1.mallcoo.cn/sp_mall/8907kd9c-f42f-41eb-b335-fdf3bcdabb6e.png',
		type: 1
	},
	多云: {
		code: 2,
		url: 'https://i1.mallcoo.cn/sp_mall/8d0dc7c0-387e-4341-961b-f8464801aee4.png',
		url1: 'https://i1.mallcoo.cn/sp_mall/8007k89b-1634-468b-a6d4-a1f35bc57c92.png',
		type: 2
	},
	阴: {
		code: 3,
		url: 'https://i1.mallcoo.cn/sp_mall/810dc236-c154-4f8d-9610-2a74cd627a94.png',
		url1: 'https://i1.mallcoo.cn/sp_mall/880bk87c-2712-42c4-9d13-5f5b2c123df5.png',
		type: 3
	},
	小雨: {
		code: 4,
		url: 'https://i1.mallcoo.cn/sp_mall/8a01cf97-5bb7-4539-8da0-2314ff7fe1b1.png',
		url1: 'https://i1.mallcoo.cn/sp_mall/870akdef-0fd3-4e0e-b125-22c82759b710.png',
		type: 4
	},
	雨: {
		code: 5,
		url: 'https://i1.mallcoo.cn/sp_mall/8509cc38-2363-4fbe-b03f-da84c97d59c0.png',
		url1: 'https://i1.mallcoo.cn/sp_mall/890bkff1-df1d-400a-b8f6-073a0ea7ab0c.png',
		type: 4
	},
	中雨: {
		code: 5,
		url: 'https://i1.mallcoo.cn/sp_mall/8509cc38-2363-4fbe-b03f-da84c97d59c0.png',
		url1: 'https://i1.mallcoo.cn/sp_mall/890bkff1-df1d-400a-b8f6-073a0ea7ab0c.png',
		type: 4
	},
	小到中雨: {
		code: 5,
		url: 'https://i1.mallcoo.cn/sp_mall/8509cc38-2363-4fbe-b03f-da84c97d59c0.png',
		url1: 'https://i1.mallcoo.cn/sp_mall/890bkff1-df1d-400a-b8f6-073a0ea7ab0c.png',
		type: 4
	},
	大雨: {
		code: 6,
		url: 'https://i1.mallcoo.cn/sp_mall/8e03ce07-d11c-4592-8f49-6fbf714d3a1a.png',
		url1: 'https://i1.mallcoo.cn/sp_mall/8a08k093-2157-4dff-91b6-05c60196e5e0.png',
		type: 4,
		isBad: 1
	},
	暴雨: {
		code: 6,
		url: 'https://i1.mallcoo.cn/sp_mall/8e03ce07-d11c-4592-8f49-6fbf714d3a1a.png',
		url1: 'https://i1.mallcoo.cn/sp_mall/8a08k093-2157-4dff-91b6-05c60196e5e0.png',
		type: 4,
		isBad: 1
	},
	大暴雨: {
		code: 6,
		url: 'https://i1.mallcoo.cn/sp_mall/8e03ce07-d11c-4592-8f49-6fbf714d3a1a.png',
		url1: 'https://i1.mallcoo.cn/sp_mall/8a08k093-2157-4dff-91b6-05c60196e5e0.png',
		type: 4,
		isBad: 1
	},
	中到大雨: {
		code: 6,
		url: 'https://i1.mallcoo.cn/sp_mall/8e03ce07-d11c-4592-8f49-6fbf714d3a1a.png',
		url1: 'https://i1.mallcoo.cn/sp_mall/8a08k093-2157-4dff-91b6-05c60196e5e0.png',
		type: 4
	},
	大到暴雨: {
		code: 6,
		url: 'https://i1.mallcoo.cn/sp_mall/8e03ce07-d11c-4592-8f49-6fbf714d3a1a.png',
		url1: 'https://i1.mallcoo.cn/sp_mall/8a08k093-2157-4dff-91b6-05c60196e5e0.png',
		type: 4,
		isBad: 1
	},
	暴雨到大暴雨: {
		code: 6,
		url: 'https://i1.mallcoo.cn/sp_mall/8e03ce07-d11c-4592-8f49-6fbf714d3a1a.png',
		url1: 'https://i1.mallcoo.cn/sp_mall/8a08k093-2157-4dff-91b6-05c60196e5e0.png',
		type: 4,
		isBad: 1
	},
	大暴雨到特大暴雨: {
		code: 6,
		url: 'https://i1.mallcoo.cn/sp_mall/8e03ce07-d11c-4592-8f49-6fbf714d3a1a.png',
		url1: 'https://i1.mallcoo.cn/sp_mall/8a08k093-2157-4dff-91b6-05c60196e5e0.png',
		type: 4,
		isBad: 1
	},
	雷阵雨: {
		code: 7,
		url: 'https://i1.mallcoo.cn/sp_mall/8606c2ea-a3f5-400c-8fe2-3283fb1421ff.png',
		url1: 'https://i1.mallcoo.cn/sp_mall/8b02k569-10d6-4a5c-addb-5cd8a48d5c12.png',
		type: 4,
		isBad: 1
	},
	雨夹雪: {
		code: 8,
		url: 'https://i1.mallcoo.cn/sp_mall/8404cdaf-de54-4ab6-ab86-69b87a09357f.png',
		url1: 'https://i1.mallcoo.cn/sp_mall/8b0ckbf7-bd5f-40ac-957d-fef25339a6a1.png',
		type: 4
	},
	特大暴雨阵雪: {
		code: 8,
		url: 'https://i1.mallcoo.cn/sp_mall/8404cdaf-de54-4ab6-ab86-69b87a09357f.png',
		url1: 'https://i1.mallcoo.cn/sp_mall/8b0ckbf7-bd5f-40ac-957d-fef25339a6a1.png',
		type: 4,
		isBad: 1
	},
	雷阵雨伴有冰雹: {
		code: 9,
		url: 'https://i1.mallcoo.cn/sp_mall/840bc10c-7952-4d02-97e7-cf257db48397.png',
		url1: 'https://i1.mallcoo.cn/sp_mall/8e09ke9b-bc42-403f-9c45-394e395e68c8.png',
		type: 4,
		isBad: 1
	},
	阵雨: {
		code: 10,
		url: 'https://i1.mallcoo.cn/sp_mall/8801c0ee-17f1-4f56-9493-6984841c8248.png',
		url1: 'https://i1.mallcoo.cn/sp_mall/820dk111-81c1-49e2-8517-f3e4cd94d725.png',
		type: 4,
		isBad: 1
	},
	雪: {
		code: 11,
		url: 'https://i1.mallcoo.cn/sp_mall/8200c6e6-4ddb-476d-b4d7-21c96b2498e7.png',
		url1: 'https://i1.mallcoo.cn/sp_mall/8a06k1da-c537-47e5-a89c-210538d8c1d1.png',
		type: 5,
		isBad: 1
	},
	小雪: {
		code: 11,
		url: 'https://i1.mallcoo.cn/sp_mall/8200c6e6-4ddb-476d-b4d7-21c96b2498e7.png',
		url1: 'https://i1.mallcoo.cn/sp_mall/8a06k1da-c537-47e5-a89c-210538d8c1d1.png',
		type: 5,
		isBad: 1
	},
	阵雪: {
		code: 12,
		url: 'https://i1.mallcoo.cn/sp_mall/890fc7b9-b19f-414e-8afc-c85ea522710a.png',
		url1: 'https://i1.mallcoo.cn/sp_mall/8a0dk641-77c5-48d0-8ae5-588cbdf939b6.png',
		type: 5,
		isBad: 1
	},
	中雪: {
		code: 13,
		url: 'https://i1.mallcoo.cn/sp_mall/8808ca2a-7e7c-4039-90fc-7dc439bcefad.png',
		url1: 'https://i1.mallcoo.cn/sp_mall/8501k137-7681-4622-9d86-3054b5cde9ef.png',
		type: 5,
		isBad: 1
	},
	大雪: {
		code: 13,
		url: 'https://i1.mallcoo.cn/sp_mall/8808ca2a-7e7c-4039-90fc-7dc439bcefad.png',
		url1: 'https://i1.mallcoo.cn/sp_mall/8501k137-7681-4622-9d86-3054b5cde9ef.png',
		type: 5,
		isBad: 1
	},
	暴雪: {
		code: 13,
		url: 'https://i1.mallcoo.cn/sp_mall/8808ca2a-7e7c-4039-90fc-7dc439bcefad.png',
		url1: 'https://i1.mallcoo.cn/sp_mall/8501k137-7681-4622-9d86-3054b5cde9ef.png',
		type: 5,
		isBad: 1
	},
	小到中雪: {
		code: 13,
		url: 'https://i1.mallcoo.cn/sp_mall/8808ca2a-7e7c-4039-90fc-7dc439bcefad.png',
		url1: 'https://i1.mallcoo.cn/sp_mall/8501k137-7681-4622-9d86-3054b5cde9ef.png',
		type: 5,
		isBad: 1
	},
	中到大雪: {
		code: 13,
		url: 'https://i1.mallcoo.cn/sp_mall/8808ca2a-7e7c-4039-90fc-7dc439bcefad.png',
		url1: 'https://i1.mallcoo.cn/sp_mall/8501k137-7681-4622-9d86-3054b5cde9ef.png',
		type: 5,
		isBad: 1
	},
	大到暴雪: {
		code: 13,
		url: 'https://i1.mallcoo.cn/sp_mall/8808ca2a-7e7c-4039-90fc-7dc439bcefad.png',
		url1: 'https://i1.mallcoo.cn/sp_mall/8501k137-7681-4622-9d86-3054b5cde9ef.png',
		type: 5,
		isBad: 1
	},
	雾: {
		code: 14,
		url: 'https://i1.mallcoo.cn/sp_mall/8705cef5-7007-4773-ab54-ca6e0cd103e2.png',
		url1: 'https://i1.mallcoo.cn/sp_mall/8100k2d2-77af-479b-b04a-4e7b88a6ed29.png',
		type: 6,
		isBad: 1
	},
	大雾: {
		code: 14,
		url: 'https://i1.mallcoo.cn/sp_mall/8705cef5-7007-4773-ab54-ca6e0cd103e2.png',
		url1: 'https://i1.mallcoo.cn/sp_mall/8100k2d2-77af-479b-b04a-4e7b88a6ed29.png',
		type: 6,
		isBad: 1
	},
	浓雾: {
		code: 14,
		url: 'https://i1.mallcoo.cn/sp_mall/8705cef5-7007-4773-ab54-ca6e0cd103e2.png',
		url1: 'https://i1.mallcoo.cn/sp_mall/8100k2d2-77af-479b-b04a-4e7b88a6ed29.png',
		type: 6,
		isBad: 1
	},
	强浓雾: {
		code: 14,
		url: 'https://i1.mallcoo.cn/sp_mall/8705cef5-7007-4773-ab54-ca6e0cd103e2.png',
		url1: 'https://i1.mallcoo.cn/sp_mall/8100k2d2-77af-479b-b04a-4e7b88a6ed29.png',
		type: 6,
		isBad: 1
	},
	特强浓雾: {
		code: 14,
		url: 'https://i1.mallcoo.cn/sp_mall/8705cef5-7007-4773-ab54-ca6e0cd103e2.png',
		url1: 'https://i1.mallcoo.cn/sp_mall/8100k2d2-77af-479b-b04a-4e7b88a6ed29.png',
		type: 6,
		isBad: 1
	},
	霾: {
		code: 15,
		url: 'https://i1.mallcoo.cn/sp_mall/8f08c869-0d18-494d-a34d-a43bcdfddf62.png',
		url1: 'https://i1.mallcoo.cn/sp_mall/8306kf6a-1e0e-4391-a365-52683e58361f.png',
		type: 6,
		isBad: 1
	},
	中度霾: {
		code: 15,
		url: 'https://i1.mallcoo.cn/sp_mall/8f08c869-0d18-494d-a34d-a43bcdfddf62.png',
		url1: 'https://i1.mallcoo.cn/sp_mall/8306kf6a-1e0e-4391-a365-52683e58361f.png',
		type: 6,
		isBad: 1
	},
	重度霾: {
		code: 15,
		url: 'https://i1.mallcoo.cn/sp_mall/8f08c869-0d18-494d-a34d-a43bcdfddf62.png',
		url1: 'https://i1.mallcoo.cn/sp_mall/8306kf6a-1e0e-4391-a365-52683e58361f.png',
		type: 6,
		isBad: 1
	},
	严重霾: {
		code: 15,
		url: 'https://i1.mallcoo.cn/sp_mall/8f08c869-0d18-494d-a34d-a43bcdfddf62.png',
		url1: 'https://i1.mallcoo.cn/sp_mall/8306kf6a-1e0e-4391-a365-52683e58361f.png',
		type: 6,
		isBad: 1
	},
	沙尘暴: {
		code: 16,
		url: 'https://i1.mallcoo.cn/sp_mall/8708c65b-3444-42b5-9dfd-c73fca1740ea.png',
		url1: 'https://i1.mallcoo.cn/sp_mall/8706k43a-f661-44ac-8dcd-5ecdf83a5e99.png',
		type: 6,
		isBad: 1
	},
	强沙尘暴: {
		code: 16,
		url: 'https://i1.mallcoo.cn/sp_mall/8708c65b-3444-42b5-9dfd-c73fca1740ea.png',
		url1: 'https://i1.mallcoo.cn/sp_mall/8706k43a-f661-44ac-8dcd-5ecdf83a5e99.png',
		type: 6,
		isBad: 1
	},
	浮尘: {
		code: 17,
		url: 'https://i1.mallcoo.cn/sp_mall/8b0bc64b-5d1c-40f6-a0fa-f22ac4022108.png',
		url1: 'https://i1.mallcoo.cn/sp_mall/8a01k099-e0a2-4fe8-ae75-452d80f5965e.png',
		type: 6,
		isBad: 1
	},
	扬沙: {
		code: 17,
		url: 'https://i1.mallcoo.cn/sp_mall/8b0bc64b-5d1c-40f6-a0fa-f22ac4022108.png',
		url1: 'https://i1.mallcoo.cn/sp_mall/8a01k099-e0a2-4fe8-ae75-452d80f5965e.png',
		type: 6,
		isBad: 1
	},
	冻雨: {
		code: 18,
		url: 'https://i1.mallcoo.cn/sp_mall/8708c6e0-07e5-4208-b246-e106edfe725a.png',
		url1: 'https://i1.mallcoo.cn/sp_mall/8406k440-e1ce-437f-aa7a-73c2ffadbc99.png',
		type: 6,
		isBad: 1
	},
	微风: {
		code: 19,
		url: 'https://i1.mallcoo.cn/sp_mall/8809cae5-59d9-4c3a-a4dc-85d6a950bef3.png',
		type: 6
	},
	'3-4级': {
		code: 19,
		url: 'https://i1.mallcoo.cn/sp_mall/8809cae5-59d9-4c3a-a4dc-85d6a950bef3.png',
		type: 6
	},
	'4-5级': {
		code: 19,
		url: 'https://i1.mallcoo.cn/sp_mall/8809cae5-59d9-4c3a-a4dc-85d6a950bef3.png',
		type: 6
	},
	'5-6级': {
		code: 19,
		url: 'https://i1.mallcoo.cn/sp_mall/8809cae5-59d9-4c3a-a4dc-85d6a950bef3.png',
		type: 6
	},
	'6-7级': {
		code: 19,
		url: 'https://i1.mallcoo.cn/sp_mall/8809cae5-59d9-4c3a-a4dc-85d6a950bef3.png',
		type: 6,
		isBad: 1
	},
	'7-8级': {
		code: 19,
		url: 'https://i1.mallcoo.cn/sp_mall/8809cae5-59d9-4c3a-a4dc-85d6a950bef3.png',
		type: 6,
		isBad: 1
	},
	'8-9级': {
		code: 19,
		url: 'https://i1.mallcoo.cn/sp_mall/8809cae5-59d9-4c3a-a4dc-85d6a950bef3.png',
		type: 6,
		isBad: 1
	},
	'9-10级': {
		code: 19,
		url: 'https://i1.mallcoo.cn/sp_mall/8809cae5-59d9-4c3a-a4dc-85d6a950bef3.png',
		type: 6,
		isBad: 1
	},
	'10-11级': {
		code: 19,
		url: 'https://i1.mallcoo.cn/sp_mall/8809cae5-59d9-4c3a-a4dc-85d6a950bef3.png',
		type: 6,
		isBad: 1
	},
	'11-12级': {
		code: 19,
		url: 'https://i1.mallcoo.cn/sp_mall/8809cae5-59d9-4c3a-a4dc-85d6a950bef3.png',
		type: 6,
		isBad: 1
	}
};
