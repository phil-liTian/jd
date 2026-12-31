const EventMap={};

export default{
	on(name,fun){
		let list=EventMap[name];
		if(!list){
			list=[];
			EventMap[name]=list;
		}
		list.push(fun);
	},
	off(name,fun){
		let list=EventMap[name];
		if(list){
			let index=list.indexOf(fun);
			if(index!=-1){
				list.splice(index,1);
			}
		}
	},
	emit(name,param){
		let list=EventMap[name];
		if(list){
			list.forEach((fun)=>{
				fun(param);
			});
		}
	}
}