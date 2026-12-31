type EventType = 'infoWindow';

type Callback = (...args: any[]) => void;

class EventBus {
	private eventList: { [key in EventType]?: Callback[] } = {};

	on(eventName: EventType, cb: Callback) {
		if (!this.eventList[eventName]) {
			this.eventList[eventName] = [];
		}
		this.eventList[eventName]!.push(cb);
	}

	emit(eventName: EventType, ...args: any[]) {
		this.eventList[eventName]?.forEach((cb) => cb(...args));
		console.log(this.eventList[eventName]);
	}

	off(eventName: EventType, cb?: Callback) {
		if (!cb) {
			this.eventList[eventName] = [];
		} else {
			this.eventList[eventName] = (this.eventList[eventName] || []).filter(
				(fn) => fn !== cb
			);
		}
	}
}

export default new EventBus();
