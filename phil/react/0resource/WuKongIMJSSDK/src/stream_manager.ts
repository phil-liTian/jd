import { Stream } from "./model";

// 流消息监听器
export type StreamListener = (stream: Stream) => void;

export class StreamManager {
    private static instance: StreamManager
    private streamListeners: StreamListener[] = new Array()

    public static shared(): StreamManager {
        if (!this.instance) {
            this.instance = new StreamManager()
        }
        return this.instance
    }

    // 添加流消息监听
    public addStreamListener(listener: StreamListener) {
        this.streamListeners.push(listener)
    }

    // 移除流消息监听
    public removeStreamListener(listener: StreamListener) {
        const index = this.streamListeners.indexOf(listener)
        if (index > -1) {
            this.streamListeners.splice(index, 1)
        }
    }

    // 触发流消息
    public emitStream(stream: Stream) {
        for (const listener of this.streamListeners) {
            listener(stream)
        }
    }
}